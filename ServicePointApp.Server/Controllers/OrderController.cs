using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServicePoint.DTOs;
using ServicePoint.Services.Interfaces;
using System.Security.Claims;

namespace ServicePoint.Controllers
{
    /// <summary>
    /// Контроллер заказов.
    /// Все маршруты требуют аутентификации ([Authorize]).
    /// userId всегда берётся из JWT-токена, а не из тела запроса — это защита от подмены.
    /// </summary>
    [ApiController]
    [Route("api/orders")]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        /// <summary>
        /// POST api/orders/available-slots
        /// Возвращает список доступных временных слотов для бронирования.
        /// Учитывает: рабочий график мастера, уже существующие заказы, время в пути
        /// (для выездных мастеров — фиксированные 29 мин между точками).
        /// </summary>
        [HttpPost("available-slots")]
        public async Task<IActionResult> GetAvailableSlots(AvailableSlotsRequest request)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var slots = await _orderService.GetAvailableSlotsAsync(userId, request);
            return Ok(slots);
        }

        /// <summary>
        /// POST api/orders/create
        /// Создаёт новый заказ. После создания:
        ///   - отправляет email-подтверждение клиенту;
        ///   - автоматически добавляет сообщение в чат заказа с деталями записи.
        /// </summary>
        [HttpPost("create")]
        public async Task<IActionResult> Create(CreateOrderRequest request)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var result = await _orderService.CreateOrderAsync(userId, request);
            return Ok(result);
        }

        /// <summary>
        /// GET api/orders/my
        /// Возвращает активные заказы текущего клиента (статус Created или InProgress).
        /// </summary>
        [HttpGet("my")]
        public async Task<IActionResult> MyOrders()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var result = await _orderService.GetMyOrdersAsync(userId);
            return Ok(result);
        }

        /// <summary>
        /// PUT api/orders/{id}/cancel
        /// Клиент отменяет свой заказ. Проверяется, что заказ принадлежит этому клиенту.
        /// </summary>
        [HttpPut("{id}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var success = await _orderService.CancelOrderAsync(id, userId);
            if (!success) return NotFound();
            return Ok();
        }

        /// <summary>
        /// PUT api/orders/{id}/reschedule
        /// Клиент переносит заказ на другое время. Проверяются:
        ///   - новое время не в прошлом;
        ///   - мастер работает в новый день;
        ///   - нет пересечений с другими заказами (с учётом времени в пути).
        /// </summary>
        [HttpPut("{id}/reschedule")]
        public async Task<IActionResult> Reschedule(int id, RescheduleOrderRequest request)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            try
            {
                var success = await _orderService.RescheduleOrderAsync(id, userId, request);
                if (!success) return NotFound();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET api/orders/performer/month?year=2026&month=5
        /// Возвращает все заказы мастера за указанный месяц (для отображения в календаре).
        /// Доступно только мастерам.
        /// </summary>
        [HttpGet("performer/month")]
        public async Task<IActionResult> GetPerformerOrdersForMonth([FromQuery] int year, [FromQuery] int month)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var orders = await _orderService.GetPerformerOrdersForMonthAsync(userId, year, month);
            return Ok(orders);
        }

        /// <summary>
        /// GET api/orders/performer?date=2026-05-16
        /// Возвращает заказы мастера на конкретную дату. Используется для показа рабочего дня.
        /// </summary>
        [HttpGet("performer")]
        public async Task<IActionResult> GetPerformerOrders([FromQuery] DateTime date)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            date = DateTime.SpecifyKind(date, DateTimeKind.Utc);
            var orders = await _orderService.GetPerformerOrdersAsync(userId, date);
            return Ok(orders);
        }

        /// <summary>
        /// PUT api/orders/{id}/cancel-by-performer
        /// Мастер отменяет заказ с указанием причины. После отмены клиент получает email.
        /// </summary>
        [HttpPut("{id}/cancel-by-performer")]
        public async Task<IActionResult> CancelByPerformer(int id, PerformerCancelOrderRequest request)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var success = await _orderService.PerformerCancelOrderAsync(id, userId, request.Reason);
            if (!success) return BadRequest("Не удалось отменить заказ");
            return Ok();
        }

        /// <summary>
        /// GET api/orders/performer/completed
        /// История завершённых заказов мастера (для отображения портфолио/статистики).
        /// </summary>
        [HttpGet("performer/completed")]
        public async Task<IActionResult> GetCompletedOrders()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var orders = await _orderService.GetCompletedOrdersAsync(userId);
            return Ok(orders);
        }

        /// <summary>
        /// PUT api/orders/{id}/request-completion
        /// Мастер нажимает «Завершить» — переводит заказ в статус PendingCompletion.
        /// </summary>
        [HttpPut("{id}/request-completion")]
        public async Task<IActionResult> RequestCompletion(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var success = await _orderService.RequestCompletionByPerformerAsync(id, userId);
            if (!success) return BadRequest("Не удалось запросить завершение заказа");
            return Ok();
        }

        /// <summary>
        /// PUT api/orders/{id}/complete
        /// Клиент подтверждает завершение заказа (статус PendingCompletion → Completed).
        /// Счётчик выполненных заказов мастера увеличивается.
        /// </summary>
        [HttpPut("{id}/complete")]
        public async Task<IActionResult> CompleteOrder(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var success = await _orderService.CompleteOrderByCustomerAsync(id, userId);
            if (!success) return BadRequest("Заказ не может быть завершён");
            return Ok();
        }

        /// <summary>
        /// PUT api/orders/{id}/reject-completion
        /// Клиент отказывает в завершении — статус возвращается в Created.
        /// </summary>
        [HttpPut("{id}/reject-completion")]
        public async Task<IActionResult> RejectCompletion(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var success = await _orderService.RejectCompletionByCustomerAsync(id, userId);
            if (!success) return BadRequest("Не удалось отклонить завершение заказа");
            return Ok();
        }

        /// <summary>
        /// GET api/orders/history/customer
        /// Полная история заказов клиента (все статусы: Created, Completed, Cancelled).
        /// </summary>
        [HttpGet("history/customer")]
        public async Task<IActionResult> GetCustomerHistory()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var orders = await _orderService.GetCustomerHistoryAsync(userId);
            return Ok(orders);
        }

        /// <summary>
        /// GET api/orders/history/performer
        /// Полная история заказов мастера (все статусы).
        /// </summary>
        [HttpGet("history/performer")]
        public async Task<IActionResult> GetPerformerHistory()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var orders = await _orderService.GetPerformerHistoryAsync(userId);
            return Ok(orders);
        }
    }
}