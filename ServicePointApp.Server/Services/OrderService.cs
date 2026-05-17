using Microsoft.EntityFrameworkCore;
using ServicePoint.Data.Entities;
using ServicePoint.DTOs;
using ServicePoint.Services.Interfaces;

namespace ServicePoint.Services
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;

        public OrderService(ApplicationDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // -----------------------------------------------------------
        // ПОЛУЧЕНИЕ ДОСТУПНЫХ ВРЕМЕННЫХ СЛОТОВ НА ВЫБРАННЫЙ ДЕНЬ
        //
        // АЛГОРИТМ (для выездного мастера):
        //   1. Определяем суммарную длительность всех выбранных услуг.
        //   2. Загружаем рабочий график на нужный день (StartTime/EndTime).
        //   3. Загружаем все не-отменённые заказы мастера на этот день.
        //   4. Проходим по «окнам» между заказами, вычитая время в пути (29 мин).
        //   5. Внутри каждого окна генерируем слоты с шагом = длительность услуги.
        //   6. Слоты округляются вверх до ближайших 10 минут (для красивого UI).
        //
        // ДЛЯ СТАЦИОНАРНОГО МАСТЕРА:
        //   Время в пути = 0. Координаты фиксированы — адрес компании/салона.
        //
        // КООРДИНАТЫ И РАСПОЛОЖЕНИЕ:
        //   - Стационарный: lat/lng берётся из Performer.BusinessLatitude/Longitude.
        //   - Выездной: lat/lng берётся из запроса (адрес клиента), обязателен.
        //   - Координаты используются для расчёта времени в пути (GetTravelTime).
        // -----------------------------------------------------------
        public async Task<List<AvailableSlotResponse>> GetAvailableSlotsAsync(int userId, AvailableSlotsRequest request)
        {
            request.Date = DateTime.SpecifyKind(request.Date, DateTimeKind.Utc);

            // Дату в прошлом не обрабатываем — слотов нет
            if (request.Date.Date < DateTime.UtcNow.Date)
                return new List<AvailableSlotResponse>();

            var services = await _context.Services
                .Where(s => request.ServiceIds.Contains(s.Id) && s.IsActive)
                .ToListAsync();

            if (!services.Any())
                throw new Exception("Услуги не найдены или неактивны");

            int performerId;
            bool isPerformerRemote;
            double? newLat, newLng;

            bool isBusinessService = services.Any(s => s.BusinessId.HasValue);
            if (isBusinessService)
            {
                if (services.Any(s => s.BusinessId != services.First().BusinessId))
                    throw new Exception("Все услуги должны принадлежать одной компании");
                int businessId = services.First().BusinessId!.Value;
                if (!request.PerformerId.HasValue)
                    throw new Exception("Необходимо указать мастера, оказывающего услугу");

                var bp = await _context.BusinessPerformers
                    .FirstOrDefaultAsync(bp => bp.BusinessId == businessId && bp.PerformerId == request.PerformerId.Value && bp.IsActive);
                if (bp == null)
                    throw new Exception("Мастер не работает в данной компании");

                var business = await _context.Businesses.FindAsync(businessId);
                performerId = request.PerformerId.Value;
                isPerformerRemote = false;   // бизнес-услуги всегда стационарны
                newLat = business.Latitude;
                newLng = business.Longitude;
            }
            else
            {
                if (services.Select(s => s.PerformerId).Distinct().Count() > 1)
                    throw new Exception("Все услуги должны принадлежать одному мастеру");

                var performer = await _context.Performers.FindAsync(services.First().PerformerId);
                performerId = services.First().PerformerId;
                isPerformerRemote = performer?.IsRemoteWorker ?? true;

                if (!isPerformerRemote) // стационарный
                {
                    if (!performer.BusinessLatitude.HasValue || !performer.BusinessLongitude.HasValue)
                        throw new Exception("У мастера не указан адрес оказания услуг");
                    newLat = performer.BusinessLatitude;
                    newLng = performer.BusinessLongitude;
                }
                else // выездной
                {
                    if (!request.Latitude.HasValue || !request.Longitude.HasValue)
                        throw new Exception("Для выездного мастера необходимо указать координаты");
                    newLat = request.Latitude.Value;
                    newLng = request.Longitude.Value;
                }
            }

            // Общая часть расчёта слотов
            int totalDuration = services.Sum(s => s.DurationMinutes + s.BufferMinutes);

            DayOfWeek dayOfWeek = request.Date.DayOfWeek;
            var schedule = await _context.WorkSchedules
                .FirstOrDefaultAsync(ws => ws.PerformerId == performerId && ws.DayOfWeek == dayOfWeek);
            if (schedule == null) return new List<AvailableSlotResponse>();

            DateTime workStart = DateTime.SpecifyKind(request.Date.Date + schedule.StartTime, DateTimeKind.Utc);
            DateTime workEnd = DateTime.SpecifyKind(request.Date.Date + schedule.EndTime, DateTimeKind.Utc);

            var existingOrders = await _context.Orders
                .Where(o => o.PerformerId == performerId
                            && o.Status != OrderStatus.Cancelled
                            && o.StartTime.Date == request.Date.Date)
                .OrderBy(o => o.StartTime)
                .ToListAsync();

            var slots = new List<AvailableSlotResponse>();
            DateTime nowUtc = DateTime.UtcNow;

            double? prevLat = null, prevLng = null;
            bool prevHasLocation = false;
            DateTime gapStart = workStart;

            foreach (var order in existingOrders)
            {
                DateTime orderStart = order.StartTime;
                DateTime orderEnd = order.StartTime.AddMinutes(order.TotalDurationMinutes);
                bool orderHasLoc = order.Latitude.HasValue && order.Longitude.HasValue;

                if (gapStart < orderStart)
                {
                    int travelBefore = GetTravelTime(prevHasLocation ? prevLat : null, prevHasLocation ? prevLng : null,
                                                     newLat, newLng, isPerformerRemote);
                    int travelAfter = GetTravelTime(newLat, newLng,
                                                    orderHasLoc ? order.Latitude : null, orderHasLoc ? order.Longitude : null,
                                                    isPerformerRemote);

                    DateTime earliestStart = gapStart.AddMinutes(travelBefore);
                    DateTime latestStart = orderStart.AddMinutes(-totalDuration - travelAfter);
                    earliestStart = MaxIfToday(earliestStart, nowUtc);
                    FillSlots(slots, earliestStart, latestStart, totalDuration);
                }

                gapStart = orderEnd;
                if (orderHasLoc)
                {
                    prevLat = order.Latitude;
                    prevLng = order.Longitude;
                    prevHasLocation = true;
                }
                else
                {
                    prevHasLocation = false;
                }
            }

            if (gapStart < workEnd)
            {
                int travelBefore = GetTravelTime(prevHasLocation ? prevLat : null, prevHasLocation ? prevLng : null,
                                                 newLat, newLng, isPerformerRemote);
                DateTime earliestStart = gapStart.AddMinutes(travelBefore);
                DateTime latestStart = workEnd.AddMinutes(-totalDuration);
                earliestStart = MaxIfToday(earliestStart, nowUtc);
                FillSlots(slots, earliestStart, latestStart, totalDuration);
            }

            return slots;
        }




        // Вспомогательный метод: если дата сегодня, то earliestStart не раньше now
        private DateTime MaxIfToday(DateTime earliest, DateTime now)
        {
            if (earliest.Date == now.Date)
                return earliest > now ? earliest : now;
            return earliest;
        }

        // Генерация слотов с шагом totalDuration внутри промежутка
        private void FillSlots(List<AvailableSlotResponse> slots, DateTime earliestStart, DateTime latestStart, int duration)
        {
            // Округляем earliestStart вверх до красивых 10 минут
            DateTime current = RoundUpToNext10Minutes(earliestStart);
            if (current > latestStart)
                return;

            while (current <= latestStart)
            {
                slots.Add(new AvailableSlotResponse
                {
                    Start = DateTime.SpecifyKind(current, DateTimeKind.Utc),
                    End = DateTime.SpecifyKind(current.AddMinutes(duration), DateTimeKind.Utc),
                    EarliestStart = DateTime.SpecifyKind(earliestStart, DateTimeKind.Utc),
                    LatestStart = DateTime.SpecifyKind(latestStart, DateTimeKind.Utc)
                });
                current = current.AddMinutes(duration);
            }
        }

        // -----------------------------------------------------------
        // СОЗДАНИЕ ЗАКАЗА
        // -----------------------------------------------------------
        public async Task<OrderResponse> CreateOrderAsync(int userId, CreateOrderRequest request)
        {
            request.StartTime = DateTime.SpecifyKind(request.StartTime, DateTimeKind.Utc);

            var user = await _context.UserAccounts.FindAsync(userId);
            if (user == null) throw new Exception("Пользователь не найден");

            var services = await _context.Services
                .Where(s => request.ServiceIds.Contains(s.Id) && s.IsActive)
                .ToListAsync();

            if (!services.Any()) throw new Exception("Услуги не найдены или неактивны");
            if (services.Select(s => s.PerformerId).Distinct().Count() > 1)
                throw new Exception("Все услуги должны принадлежать одному мастеру");

            int performerId = services.First().PerformerId;
            var performer = await _context.Performers.FindAsync(performerId);
            bool isPerformerRemote = performer?.IsRemoteWorker ?? true;

            int totalDuration = services.Sum(s => s.DurationMinutes + s.BufferMinutes);
            DateTime endTime = request.StartTime.AddMinutes(totalDuration);

            if (request.StartTime < DateTime.UtcNow)
                throw new Exception("Нельзя создать заказ в прошлом");

            DayOfWeek dayOfWeek = request.StartTime.DayOfWeek;
            var schedule = await _context.WorkSchedules
                .FirstOrDefaultAsync(ws => ws.PerformerId == performerId && ws.DayOfWeek == dayOfWeek);
            if (schedule == null) throw new Exception("Мастер не работает в этот день");

            DateTime workStart = DateTime.SpecifyKind(request.StartTime.Date + schedule.StartTime, DateTimeKind.Utc);
            DateTime workEnd = DateTime.SpecifyKind(request.StartTime.Date + schedule.EndTime, DateTimeKind.Utc);
            if (request.StartTime < workStart || endTime > workEnd)
                throw new Exception("Время заказа вне рабочего графика");

            var existingOrders = await _context.Orders
                .Where(o => o.PerformerId == performerId
                            && o.Status != OrderStatus.Cancelled
                            && o.StartTime.Date == request.StartTime.Date)
                .OrderBy(o => o.StartTime)
                .ToListAsync();

            // Определяем итоговые координаты и адрес
            string finalAddressText;
            double? finalLat, finalLng;

            if (!isPerformerRemote) // стационарный – используем адрес мастера
            {
                if (string.IsNullOrWhiteSpace(performer?.BusinessAddressText))
                    throw new Exception("У мастера не указан адрес оказания услуг");
                finalAddressText = performer.BusinessAddressText;
                finalLat = performer.BusinessLatitude;
                finalLng = performer.BusinessLongitude;
            }
            else // выездной – координаты клиента обязательны
            {
                if (string.IsNullOrWhiteSpace(request.AddressText) || !request.Latitude.HasValue || !request.Longitude.HasValue)
                    throw new Exception("Для выездного мастера необходимо указать адрес и координаты");
                finalAddressText = request.AddressText;
                finalLat = request.Latitude.Value;
                finalLng = request.Longitude.Value;
            }

            // Проверка пересечений с учётом дороги
            var prevOrder = existingOrders.LastOrDefault(o => o.StartTime < request.StartTime);
            if (prevOrder != null)
            {
                DateTime prevEnd = prevOrder.StartTime.AddMinutes(prevOrder.TotalDurationMinutes);
                bool prevHasLoc = prevOrder.Latitude.HasValue && prevOrder.Longitude.HasValue;
                int travel = GetTravelTime(prevHasLoc ? prevOrder.Latitude : null, prevHasLoc ? prevOrder.Longitude : null,
                                           finalLat, finalLng, isPerformerRemote);
                if (request.StartTime < prevEnd.AddMinutes(travel))
                    throw new Exception("Время занято (не хватает времени на дорогу)");
            }

            var nextOrder = existingOrders.FirstOrDefault(o => o.StartTime > request.StartTime);
            if (nextOrder != null)
            {
                bool nextHasLoc = nextOrder.Latitude.HasValue && nextOrder.Longitude.HasValue;
                int travel = GetTravelTime(finalLat, finalLng,
                                           nextHasLoc ? nextOrder.Latitude : null, nextHasLoc ? nextOrder.Longitude : null,
                                           isPerformerRemote);
                if (endTime.AddMinutes(travel) > nextOrder.StartTime)
                    throw new Exception("Время занято (не хватает времени на дорогу)");
            }

            var order = new Order
            {
                CustomerId = userId,
                PerformerId = performerId,
                StartTime = request.StartTime,
                Status = OrderStatus.Created,
                TotalDurationMinutes = totalDuration,
                TotalPrice = services.Sum(s => s.Price),
                AddressText = finalAddressText,
                Latitude = finalLat,
                Longitude = finalLng,
                CreatedAt = DateTime.UtcNow
            };

            foreach (var service in services)
            {
                order.Items.Add(new OrderItem
                {
                    ServiceId = service.Id,
                    Price = service.Price,
                    DurationMinutes = service.DurationMinutes
                });
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Send automatic chat message with booking details
            string chatServiceList = string.Join(", ", services.Select(s => s.Title));
            _context.ChatMessages.Add(new ChatMessage
            {
                OrderId = order.Id,
                SenderId = userId,
                ReceiverId = performer!.UserId,
                Text = $"Запись оформлена!\n" +
                       $"Услуга: {chatServiceList}\n" +
                       $"Дата и время: {order.StartTime:dd.MM.yyyy HH:mm}\n" +
                       $"Адрес: {order.AddressText}\n" +
                       $"Длительность: {order.TotalDurationMinutes} мин.\n" +
                       $"Стоимость: {order.TotalPrice}",
                SentAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();

            await SendOrderConfirmationEmail(user.Email, order, services);

            return new OrderResponse
            {
                Id = order.Id,
                StartTime = order.StartTime,
                TotalPrice = order.TotalPrice,
                TotalDurationMinutes = order.TotalDurationMinutes,
                Status = order.Status.ToString()
            };
        }

        // -----------------------------------------------------------
        // МОИ ЗАКАЗЫ
        // -----------------------------------------------------------
        public async Task<List<CustomerOrderResponse>> GetMyOrdersAsync(int userId)
        {
            return await _context.Orders
                .Include(o => o.Items).ThenInclude(i => i.Service)
                .Include(o => o.Performer).ThenInclude(p => p.User)
                .Where(o => o.CustomerId == userId && (o.Status == OrderStatus.Created || o.Status == OrderStatus.InProgress || o.Status == OrderStatus.PendingCompletion))
                .OrderByDescending(o => o.StartTime)
                .Select(o => new CustomerOrderResponse
                {
                    Id = o.Id,
                    StartTime = o.StartTime,
                    TotalPrice = o.TotalPrice,
                    TotalDurationMinutes = o.TotalDurationMinutes,
                    Status = o.Status.ToString(),
                    AddressText = o.AddressText,
                    Latitude = o.Latitude,
                    Longitude = o.Longitude,
                    PerformerId = o.PerformerId,
                    PerformerName = o.Performer.User.Name ?? string.Empty,
                    CancellationReason = o.CancellationReason,
                    CancelledByPerformer = o.CancelledByPerformer,
                    CreatedAt = o.CreatedAt,
                    Services = o.Items.Select(i => new ServiceShortDto
                    {
                        Id = i.ServiceId,
                        Title = i.Service.Title,
                        Price = i.Price,
                        DurationMinutes = i.DurationMinutes
                    }).ToList()
                })
                .ToListAsync();
        }

        // -----------------------------------------------------------
        // ЗАКАЗЫ МАСТЕРА
        // -----------------------------------------------------------

        public async Task<List<PerformerOrderResponse>> GetPerformerOrdersAsync(int userId, DateTime date)
        {
            // Проверяем, что пользователь — мастер
            var performer = await _context.Performers
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (performer == null)
                return new List<PerformerOrderResponse>(); // или можно бросить исключение

            // Используем performer.Id для выборки заказов
            return await _context.Orders
                .Include(o => o.Items).ThenInclude(i => i.Service)
                .Include(o => o.Customer)
                .Where(o => o.PerformerId == performer.Id
                            && o.StartTime.Date == date.Date
                            && o.Status != OrderStatus.Cancelled)
                .OrderBy(o => o.StartTime)
                .Select(o => new PerformerOrderResponse
                {
                    Id = o.Id,
                    StartTime = o.StartTime,
                    TotalPrice = o.TotalPrice,
                    TotalDurationMinutes = o.TotalDurationMinutes,
                    Status = o.Status.ToString(),
                    AddressText = o.AddressText,
                    Latitude = o.Latitude,
                    Longitude = o.Longitude,
                    CustomerName = o.Customer.Name,
                    CustomerPhone = o.Customer.PhoneNumber,
                    CancellationReason = o.CancellationReason,
                    CancelledByPerformer = o.CancelledByPerformer,
                    Services = o.Items.Select(i => new ServiceShortDto
                    {
                        Id = i.ServiceId,
                        Title = i.Service.Title,
                        Price = i.Price,
                        DurationMinutes = i.DurationMinutes
                    }).ToList()
                })
                .ToListAsync();
        }

        public async Task<List<PerformerOrderResponse>> GetPerformerOrdersForMonthAsync(int userId, int year, int month)
        {
            var performer = await _context.Performers.FirstOrDefaultAsync(p => p.UserId == userId);
            if (performer == null) return new List<PerformerOrderResponse>();

            var startDate = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
            var endDate = startDate.AddMonths(1);

            return await _context.Orders
                .Include(o => o.Items).ThenInclude(i => i.Service)
                .Include(o => o.Customer)
                .Where(o => o.PerformerId == performer.Id
                            && o.StartTime >= startDate
                            && o.StartTime < endDate
                            && o.Status != OrderStatus.Cancelled)
                .OrderBy(o => o.StartTime)
                .Select(o => new PerformerOrderResponse
                {
                    Id = o.Id,
                    StartTime = o.StartTime,
                    TotalPrice = o.TotalPrice,
                    TotalDurationMinutes = o.TotalDurationMinutes,
                    Status = o.Status.ToString(),
                    AddressText = o.AddressText,
                    Latitude = o.Latitude,
                    Longitude = o.Longitude,
                    CustomerName = o.Customer.Name,
                    CustomerPhone = o.Customer.PhoneNumber,
                    CancellationReason = o.CancellationReason,
                    CancelledByPerformer = o.CancelledByPerformer,
                    Services = o.Items.Select(i => new ServiceShortDto
                    {
                        Id = i.ServiceId,
                        Title = i.Service.Title,
                        Price = i.Price,
                        DurationMinutes = i.DurationMinutes
                    }).ToList()
                })
                .ToListAsync();
        }

        // -----------------------------------------------------------
        // ОТМЕНА ЗАКАЗА
        // -----------------------------------------------------------
        public async Task<bool> CancelOrderAsync(int orderId, int userId)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
            if (order == null) return false;
            if (order.CustomerId != userId) return false;
            // Нельзя отменять заказ, ожидающий подтверждения завершения — нужно использовать reject-completion
            if (order.Status == OrderStatus.PendingCompletion) return false;
            if (order.Status == OrderStatus.Cancelled || order.Status == OrderStatus.Completed) return false;
            order.Status = OrderStatus.Cancelled;

            await _context.SaveChangesAsync();
            return true;
        }

        // -----------------------------------------------------------
        // ОТМЕНА МАСТЕРОМ
        // -----------------------------------------------------------
        public async Task<bool> PerformerCancelOrderAsync(int orderId, int userId, string reason)
        {
            // Проверяем мастера
            var performer = await _context.Performers
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (performer == null)
                return false;

            var order = await _context.Orders
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.PerformerId == performer.Id);

            if (order == null || order.Status == OrderStatus.Cancelled || order.Status == OrderStatus.Completed)
                return false;

            order.Status = OrderStatus.Cancelled;
            order.CancellationReason = reason;
            order.CancelledByPerformer = true;

            await _context.SaveChangesAsync();

            // Отправка email
            if (order.Customer != null)
            {
                string body = $@"
            <h2>Ваш заказ №{order.Id} отменён мастером</h2>
            <p><b>Причина:</b> {reason}</p>
            <p><b>Дата и время:</b> {order.StartTime:yyyy-MM-dd HH:mm}</p>
            <p>Вы можете записаться на другое время.</p>
        ";
                await _emailService.SendAsync(order.Customer.Email, "Заказ отменён мастером", body);
            }

            // Сообщение в чат клиенту
            _context.ChatMessages.Add(new ChatMessage
            {
                OrderId = orderId,
                SenderId = userId,
                ReceiverId = order.CustomerId,
                Text = $"Ваш заказ №{order.Id} отменён мастером.\nПричина: {reason}\nВы можете записаться на другое время.",
                SentAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();

            return true;
        }

        // -----------------------------------------------------------
        // ПЕРЕНОС ЗАКАЗА
        // -----------------------------------------------------------
        public async Task<bool> RescheduleOrderAsync(int orderId, int userId, RescheduleOrderRequest request)
        {
            var order = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null) return false;
            if (order.CustomerId != userId) return false;
            if (order.Status == OrderStatus.Cancelled || order.Status == OrderStatus.Completed)
                return false;

            int totalDuration = order.TotalDurationMinutes;
            DateTime newEnd = request.NewStartTime.AddMinutes(totalDuration);

            if (request.NewStartTime < DateTime.UtcNow)
                throw new Exception("Новое время не может быть в прошлом");

            DayOfWeek dayOfWeek = request.NewStartTime.DayOfWeek;
            var schedule = await _context.WorkSchedules
                .FirstOrDefaultAsync(ws => ws.PerformerId == order.PerformerId && ws.DayOfWeek == dayOfWeek);

            if (schedule == null)
                throw new Exception("Мастер не работает в выбранный день");

            DateTime workStart = request.NewStartTime.Date + schedule.StartTime;
            DateTime workEnd = request.NewStartTime.Date + schedule.EndTime;
            if (request.NewStartTime < workStart || newEnd > workEnd)
                throw new Exception("Новое время вне рабочего графика");

            // Получаем информацию о мастере (выездной или нет)
            var performer = await _context.Performers.FindAsync(order.PerformerId);
            bool isPerformerRemote = performer?.IsRemoteWorker ?? true;

            var existingOrders = await _context.Orders
                .Where(o => o.PerformerId == order.PerformerId
                            && o.Id != orderId
                            && o.Status != OrderStatus.Cancelled
                            && o.StartTime.Date == request.NewStartTime.Date)
                .OrderBy(o => o.StartTime)
                .ToListAsync();

            double? newLat = order.Latitude;
            double? newLng = order.Longitude;

            var prevOrder = existingOrders.LastOrDefault(o => o.StartTime < request.NewStartTime);
            if (prevOrder != null)
            {
                DateTime prevEnd = prevOrder.StartTime.AddMinutes(prevOrder.TotalDurationMinutes);
                bool prevHasLoc = prevOrder.Latitude.HasValue && prevOrder.Longitude.HasValue;
                int travel = GetTravelTime(prevHasLoc ? prevOrder.Latitude : null,
                                          prevHasLoc ? prevOrder.Longitude : null,
                                          newLat, newLng, isPerformerRemote); // добавлен флаг
                if (request.NewStartTime < prevEnd.AddMinutes(travel))
                    throw new Exception("Новое время пересекается с предыдущим заказом");
            }

            var nextOrder = existingOrders.FirstOrDefault(o => o.StartTime > request.NewStartTime);
            if (nextOrder != null)
            {
                bool nextHasLoc = nextOrder.Latitude.HasValue && nextOrder.Longitude.HasValue;
                int travel = GetTravelTime(newLat, newLng,
                                          nextHasLoc ? nextOrder.Latitude : null,
                                          nextHasLoc ? nextOrder.Longitude : null, isPerformerRemote); // добавлен флаг
                if (newEnd.AddMinutes(travel) > nextOrder.StartTime)
                    throw new Exception("Новое время пересекается со следующим заказом");
            }

            order.StartTime = request.NewStartTime;
            await _context.SaveChangesAsync();
            return true;
        }

        // -----------------------------------------------------------
        // ЗАВЕРШЁННЫЕ ЗАКАЗЫ МАСТЕРА
        // -----------------------------------------------------------
        public async Task<List<PerformerOrderResponse>> GetCompletedOrdersAsync(int userId)
        {
            var performer = await _context.Performers
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (performer == null)
                return new List<PerformerOrderResponse>();

            return await _context.Orders
                .Include(o => o.Items).ThenInclude(i => i.Service)
                .Include(o => o.Customer)
                .Where(o => o.PerformerId == performer.Id && o.Status == OrderStatus.Completed)
                .OrderByDescending(o => o.CompletedAt)
                .Select(o => new PerformerOrderResponse
                {
                    Id = o.Id,
                    StartTime = o.StartTime,
                    TotalPrice = o.TotalPrice,
                    TotalDurationMinutes = o.TotalDurationMinutes,
                    Status = o.Status.ToString(),
                    AddressText = o.AddressText,
                    Latitude = o.Latitude,
                    Longitude = o.Longitude,
                    CustomerName = o.Customer.Name,
                    CustomerPhone = o.Customer.PhoneNumber,
                    CancellationReason = o.CancellationReason,
                    CancelledByPerformer = o.CancelledByPerformer,
                    Services = o.Items.Select(i => new ServiceShortDto
                    {
                        Id = i.ServiceId,
                        Title = i.Service.Title,
                        Price = i.Price,
                        DurationMinutes = i.DurationMinutes
                    }).ToList()
                })
                .ToListAsync();
        }
        // -----------------------------------------------------------
        // ЗАПРОС ЗАВЕРШЕНИЯ МАСТЕРОМ (Created/InProgress → PendingCompletion)
        // -----------------------------------------------------------
        public async Task<bool> RequestCompletionByPerformerAsync(int orderId, int userId)
        {
            var performer = await _context.Performers.FirstOrDefaultAsync(p => p.UserId == userId);
            if (performer == null) return false;

            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == orderId && o.PerformerId == performer.Id);

            if (order == null) return false;
            if (order.Status != OrderStatus.Created && order.Status != OrderStatus.InProgress)
                return false;

            order.Status = OrderStatus.PendingCompletion;
            await _context.SaveChangesAsync();
            return true;
        }

        // -----------------------------------------------------------
        // ПОДТВЕРЖДЕНИЕ ЗАВЕРШЕНИЯ КЛИЕНТОМ (PendingCompletion → Completed)
        // -----------------------------------------------------------
        public async Task<bool> CompleteOrderByCustomerAsync(int orderId, int customerId)
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == orderId && o.CustomerId == customerId);

            if (order == null || order.Status != OrderStatus.PendingCompletion)
                return false;

            order.Status = OrderStatus.Completed;
            order.CompletedAt = DateTime.UtcNow;

            var performer = await _context.Performers.FindAsync(order.PerformerId);
            if (performer != null)
                performer.CompletedOrdersCount++;

            await _context.SaveChangesAsync();
            return true;
        }

        // -----------------------------------------------------------
        // ОТКАЗ ОТ ЗАВЕРШЕНИЯ КЛИЕНТОМ (PendingCompletion → Created)
        // -----------------------------------------------------------
        public async Task<bool> RejectCompletionByCustomerAsync(int orderId, int customerId)
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == orderId && o.CustomerId == customerId);

            if (order == null || order.Status != OrderStatus.PendingCompletion)
                return false;

            order.Status = OrderStatus.Created;
            await _context.SaveChangesAsync();
            return true;
        }


        // ===========================================================
        // ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ
        // ===========================================================

        /// <summary>
        /// Возвращает приблизительное время в пути (в минутах) между двумя точками.
        ///
        /// ТЕКУЩАЯ РЕАЛИЗАЦИЯ: заглушка, возвращает фиксированные 29 минут.
        /// Стационарный мастер никуда не едет → всегда 0.
        /// Выездной без координат (старый заказ) → 0 (не блокируем расписание).
        ///
        /// TODO: заменить на реальный вызов API Яндекс.Карт (матрица расстояний):
        ///   GET https://api.routing.yandex.net/v2/distancematrix?...
        ///   Ответ содержит duration_in_traffic для каждой пары точек.
        ///
        /// ПОЧЕМУ 29 МИН: среднее время проезда между районами Москвы в дневное время.
        /// </summary>
        private int GetTravelTime(double? lat1, double? lng1, double? lat2, double? lng2, bool isRemoteWorker)
        {
            // Стационарный мастер работает на одном месте — дороги нет
            if (!isRemoteWorker) return 0;

            // Если координаты не заданы — не можем рассчитать, возвращаем 0
            if (lat1 == null || lng1 == null || lat2 == null || lng2 == null)
                return 0;

            return 29; // фиксированная заглушка — TODO: реальный API
        }

        // округление в большую сторону до первой десятки минут
        private DateTime RoundUpToNext10Minutes(DateTime dt)
        {
            int minute = dt.Minute;
            int remainder = minute % 10;
            if (remainder == 0 && dt.Second == 0 && dt.Millisecond == 0)
                return new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, minute, 0, dt.Kind);

            int addMinutes = 10 - remainder;
            DateTime rounded = new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, minute, 0, dt.Kind).AddMinutes(addMinutes);
            return rounded;
        }

        private async Task SendOrderConfirmationEmail(string email, Order order, List<Service> services)
        {
            string serviceList = string.Join(", ", services.Select(s => s.Title));
            string dateFormatted = order.StartTime.ToString("dd MMMM yyyy HH:mm");

            // Определяем режим работы мастера
            var performer = await _context.Performers.FindAsync(order.PerformerId);
            bool isRemote = performer?.IsRemoteWorker ?? true;

            string locationBlock;
            if (isRemote)
            {
                locationBlock = $"<p><b>Мастер приедет на указанный адрес:</b> {order.AddressText ?? "не указан"}</p>";
            }
            else
            {
                locationBlock = $"<p><b>Место оказания услуги:</b> {order.AddressText ?? "не указан"}</p>";
            }

            string body = $@"
                <h2>Заказ №{order.Id} создан</h2>
                <p><b>Услуги:</b> {serviceList}</p>
                <p><b>Дата и время начала:</b> {dateFormatted}</p>
                <p><b>Длительность:</b> {order.TotalDurationMinutes} мин.</p>
                <p><b>Стоимость:</b> {order.TotalPrice} PLN</p>
                {locationBlock}
            ";

            await _emailService.SendAsync(email, "Подтверждение заказа", body);
        }

        public async Task<List<CustomerOrderResponse>> GetCustomerHistoryAsync(int userId)
        {
            return await _context.Orders
            .Include(o => o.Items).ThenInclude(i => i.Service)
            .Include(o => o.Performer).ThenInclude(p => p.User)
            .Where(o => o.CustomerId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new CustomerOrderResponse
            {
                Id = o.Id,
                StartTime = o.StartTime,
                TotalPrice = o.TotalPrice,
                TotalDurationMinutes = o.TotalDurationMinutes,
                Status = o.Status.ToString(),
                AddressText = o.AddressText,
                Latitude = o.Latitude,
                Longitude = o.Longitude,
                PerformerId = o.PerformerId,
                PerformerName = o.Performer.User.Name,
                CancellationReason = o.CancellationReason,
                CancelledByPerformer = o.CancelledByPerformer,
                CreatedAt = o.CreatedAt,
                Services = o.Items.Select(i => new ServiceShortDto
                {
                    Id = i.ServiceId,
                    Title = i.Service.Title,
                    Price = i.Price,
                    DurationMinutes = i.DurationMinutes
                }).ToList()
            })
            .ToListAsync();
        }

        public async Task<List<PerformerOrderResponse>> GetPerformerHistoryAsync(int userId)
        {
            var performer = await _context.Performers
            .FirstOrDefaultAsync(p => p.UserId == userId);
            if (performer == null) return new List<PerformerOrderResponse>();
            return await _context.Orders
            .Include(o => o.Items).ThenInclude(i => i.Service)
            .Include(o => o.Customer)
            .Where(o => o.PerformerId == performer.Id)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new PerformerOrderResponse
            {
                Id = o.Id,
                StartTime = o.StartTime,
                TotalPrice = o.TotalPrice,
                TotalDurationMinutes = o.TotalDurationMinutes,
                Status = o.Status.ToString(),
                AddressText = o.AddressText,
                Latitude = o.Latitude,
                Longitude = o.Longitude,
                CustomerName = o.Customer.Name,
                CustomerPhone = o.Customer.PhoneNumber,
                CancellationReason = o.CancellationReason,
                CancelledByPerformer = o.CancelledByPerformer,
                Services = o.Items.Select(i => new ServiceShortDto
                {
                    Id = i.ServiceId,
                    Title = i.Service.Title,
                    Price = i.Price,
                    DurationMinutes = i.DurationMinutes
                }).ToList()
            }).ToListAsync();
        }

    }
}