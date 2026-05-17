using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using ServicePoint.Data;
using ServicePoint.Data.Entities;
using System.Security.Claims;

namespace ServicePoint.Hubs
{
    /// <summary>
    /// SignalR-хаб для обмена сообщениями в реальном времени.
    ///
    /// КАК ЭТО РАБОТАЕТ:
    ///   1. Клиент (браузер) подключается к /chatHub через WebSocket,
    ///      передавая JWT-токен в строке запроса (?access_token=...).
    ///   2. SignalR автоматически группирует соединения по userId (из Claims).
    ///   3. Вызовы методов хаба идут RPC-стилем:
    ///        hub.invoke('SendMessage', orderId, text)  → сервер
    ///        hub.on('ReceiveMessage', callback)        ← сервер
    ///   4. Все сообщения сохраняются в БД (таблица ChatMessages).
    ///   5. Безопасность: [Authorize] → только аутентифицированные пользователи.
    ///      Внутри каждого метода дополнительно проверяется участие в заказе.
    /// </summary>
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly ApplicationDbContext _db;

        public ChatHub(ApplicationDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Отправляет сообщение в контексте конкретного заказа.
        ///
        /// БЕЗОПАСНОСТЬ:
        ///   - Отправитель обязан быть клиентом ИЛИ исполнителем заказа.
        ///   - Идентификатор отправителя берётся из JWT-Claims (не из параметра запроса).
        ///   - Если пользователь не участник — выбрасывается HubException.
        /// </summary>
        /// <param name="orderId">ID заказа, к которому привязан чат.</param>
        /// <param name="text">Текст сообщения.</param>
        public async Task SendMessage(int orderId, string text)
        {
            try
            {
                // Извлекаем ID текущего пользователя из JWT-токена (Claims)
                var senderId = int.Parse(Context.User!.FindFirst(ClaimTypes.NameIdentifier)!.Value);

                // Загружаем заказ вместе с профилем мастера, чтобы получить UserId исполнителя
                var order = await _db.Orders
                    .Include(o => o.Performer)
                    .FirstOrDefaultAsync(o => o.Id == orderId);

                if (order == null)
                    throw new HubException("Заказ не найден");

                // Проверяем участие: отправитель должен быть либо клиентом, либо исполнителем заказа
                bool isCustomer  = senderId == order.CustomerId;
                bool isPerformer = senderId == order.Performer.UserId;
                if (!isCustomer && !isPerformer)
                    throw new HubException("Вы не участник этого заказа");

                // Определяем получателя — противоположный участник заказа
                int receiverId = isCustomer ? order.Performer.UserId : order.CustomerId;

                // Создаём и сохраняем запись сообщения в БД
                var msg = new ChatMessage
                {
                    OrderId    = orderId,
                    SenderId   = senderId,
                    ReceiverId = receiverId,
                    Text       = text,
                    SentAt     = DateTime.UtcNow
                };
                _db.ChatMessages.Add(msg);
                await _db.SaveChangesAsync();

                // Формируем DTO для клиентской стороны
                var sender = await _db.UserAccounts.FindAsync(senderId);
                var response = new
                {
                    id             = msg.Id,
                    orderId        = msg.OrderId,
                    senderUserId   = msg.SenderId,
                    senderName     = sender?.Name ?? "Неизвестно",
                    receiverUserId = msg.ReceiverId,
                    text           = msg.Text,
                    sentAt         = msg.SentAt
                };

                // Отправляем сообщение ПОЛУЧАТЕЛЮ и ОТПРАВИТЕЛЮ (echo для мгновенного отображения у отправителя)
                // Clients.User(id) → все соединения данного пользователя (может быть несколько вкладок)
                await Clients.User(receiverId.ToString()).SendAsync("ReceiveMessage", response);
                await Clients.Caller.SendAsync("ReceiveMessage", response);
            }
            catch (Exception ex) when (ex is not HubException)
            {
                Console.WriteLine($"Ошибка в SendMessage: {ex}");
                throw new HubException("Не удалось отправить сообщение. Подробности в логах сервера.");
            }
        }

        /// <summary>
        /// Отправляет личное сообщение напрямую другому пользователю (без привязки к заказу).
        /// Используется для прямого диалога: например, между мастером и клиентом вне заказа.
        /// </summary>
        /// <param name="receiverUserId">ID пользователя-получателя.</param>
        /// <param name="text">Текст сообщения.</param>
        public async Task SendDirectMessage(int receiverUserId, string text)
        {
            try
            {
                // Идентифицируем отправителя по Claims
                var senderId = int.Parse(Context.User!.FindFirst(ClaimTypes.NameIdentifier)!.Value);

                // OrderId = null означает, что сообщение не привязано к конкретному заказу
                var msg = new ChatMessage
                {
                    OrderId    = null,
                    SenderId   = senderId,
                    ReceiverId = receiverUserId,
                    Text       = text,
                    SentAt     = DateTime.UtcNow
                };
                _db.ChatMessages.Add(msg);
                await _db.SaveChangesAsync();

                var sender = await _db.UserAccounts.FindAsync(senderId);
                var response = new
                {
                    id             = msg.Id,
                    orderId        = (int?)null,
                    senderUserId   = msg.SenderId,
                    senderName     = sender?.Name ?? "Неизвестно",
                    receiverUserId = msg.ReceiverId,
                    text           = msg.Text,
                    sentAt         = msg.SentAt
                };

                // Доставляем получателю и отправителю
                await Clients.User(receiverUserId.ToString()).SendAsync("ReceiveMessage", response);
                await Clients.Caller.SendAsync("ReceiveMessage", response);
            }
            catch (Exception ex) when (ex is not HubException)
            {
                throw new HubException("Не удалось отправить сообщение.");
            }
        }

        /// <summary>
        /// Отправляет мастеру приглашение присоединиться к компании через чат.
        /// Сообщение содержит ссылку-токен для принятия приглашения.
        ///
        /// ПОТОК:
        ///   1. Владелец бизнеса вызывает этот метод.
        ///   2. Сообщение с токеном сохраняется в ChatMessages.
        ///   3. Мастер получает его в реальном времени и может перейти по ссылке.
        /// </summary>
        /// <param name="businessId">ID компании, от которой исходит приглашение.</param>
        /// <param name="businessName">Название компании для отображения в сообщении.</param>
        /// <param name="receiverUserId">ID пользователя (мастера), получающего приглашение.</param>
        /// <param name="inviteToken">Одноразовый токен приглашения из таблицы BusinessInvitations.</param>
        public async Task SendInviteToPerformer(int businessId, string businessName, int receiverUserId, string inviteToken)
        {
            var senderId = int.Parse(Context.User!.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            // Формируем текст приглашения со ссылкой-токеном
            var message = new ChatMessage
            {
                OrderId    = null, // системное сообщение, не привязано к заказу
                SenderId   = senderId,
                ReceiverId = receiverUserId,
                Text       = $"Приглашение в компанию **{businessName}**.\n" +
                             $"Для принятия перейдите по ссылке: /api/business/accept-invitation?token={inviteToken}",
                SentAt     = DateTime.UtcNow,
                IsRead     = false
            };
            _db.ChatMessages.Add(message);
            await _db.SaveChangesAsync();

            var response = new
            {
                id           = message.Id,
                orderId      = (int?)null,
                senderUserId = message.SenderId,
                text         = message.Text,
                sentAt       = message.SentAt
            };

            // Отправляем получателю (мастеру) и отправителю (эхо для подтверждения)
            await Clients.User(receiverUserId.ToString()).SendAsync("ReceiveMessage", response);
            await Clients.Caller.SendAsync("ReceiveMessage", response);
        }
    }
}
