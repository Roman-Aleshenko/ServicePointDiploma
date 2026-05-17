using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServicePoint.Data;
using ServicePoint.Data.Entities;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOnly")]
public class AdminController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public AdminController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET /api/Admin/stats
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var totalUsers      = await _db.UserAccounts.CountAsync();
        var totalPerformers = await _db.Performers.CountAsync();
        var totalBusinesses = await _db.Businesses.CountAsync();
        var totalOrders     = await _db.Orders.CountAsync();
        var activeOrders    = await _db.Orders.CountAsync(o => o.Status == OrderStatus.Created || o.Status == OrderStatus.InProgress);
        var totalRevenue    = await _db.Orders.Where(o => o.Status == OrderStatus.Completed).SumAsync(o => o.TotalPrice);
        var totalServices   = await _db.Services.CountAsync();
        var totalReviews    = await _db.Reviews.CountAsync();

        return Ok(new { totalUsers, totalPerformers, totalBusinesses, totalOrders, activeOrders, totalRevenue, totalServices, totalReviews });
    }

    // GET /api/Admin/users?search=&page=1&pageSize=20
    [HttpGet("users")]
    public async Task<IActionResult> GetUsers([FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var query = _db.UserAccounts.Include(u => u.PerformerProfile).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(u =>
                (u.Name != null && u.Name.ToLower().Contains(search.ToLower())) ||
                (u.Email != null && u.Email.ToLower().Contains(search.ToLower())));

        var total = await query.CountAsync();
        var users = await query
            .OrderByDescending(u => u.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new
            {
                u.Id,
                u.Name,
                u.Email,
                u.PhoneNumber,
                u.City,
                u.IsVerified,
                Role = u.Role.ToString(),
                u.CreatedAt,
                IsPerformer = u.PerformerProfile != null
            })
            .ToListAsync();

        return Ok(new { total, items = users });
    }

    // PATCH /api/Admin/users/{id}/role
    [HttpPatch("users/{id}/role")]
    public async Task<IActionResult> ChangeUserRole(int id, [FromBody] string role)
    {
        var user = await _db.UserAccounts.FindAsync(id);
        if (user == null) return NotFound("Пользователь не найден");

        if (!Enum.TryParse<UserRole>(role, true, out var newRole))
            return BadRequest("Неверная роль. Доступные значения: User, Admin");

        user.Role = newRole;
        await _db.SaveChangesAsync();
        return Ok("Роль обновлена");
    }

    // DELETE /api/Admin/users/{id}
    [HttpDelete("users/{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        if (id == currentUserId) return BadRequest("Нельзя удалить свой аккаунт");

        var user = await _db.UserAccounts.FindAsync(id);
        if (user == null) return NotFound("Пользователь не найден");

        _db.UserAccounts.Remove(user);
        await _db.SaveChangesAsync();
        return Ok("Пользователь удалён");
    }

    // GET /api/Admin/orders?status=&page=1&pageSize=20
    [HttpGet("orders")]
    public async Task<IActionResult> GetOrders([FromQuery] string? status, [FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var query = _db.Orders
            .Include(o => o.Customer)
            .Include(o => o.Performer).ThenInclude(p => p.User)
            .Include(o => o.Items).ThenInclude(i => i.Service)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<OrderStatus>(status, true, out var orderStatus))
            query = query.Where(o => o.Status == orderStatus);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(o =>
                (o.Customer.Name != null && o.Customer.Name.ToLower().Contains(search.ToLower())) ||
                (o.Customer.Email != null && o.Customer.Email.ToLower().Contains(search.ToLower())));

        var total = await query.CountAsync();
        var orders = await query
            .OrderByDescending(o => o.StartTime)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(o => new
            {
                o.Id,
                CustomerName  = o.Customer.Name,
                CustomerEmail = o.Customer.Email,
                PerformerName = o.Performer.User.Name,
                Status        = o.Status.ToString(),
                o.TotalPrice,
                o.StartTime,
                o.CreatedAt,
                o.AddressText,
                o.CancellationReason,
                Services = o.Items.Select(i => i.Service != null ? i.Service.Title : "—").ToList()
            })
            .ToListAsync();

        return Ok(new { total, items = orders });
    }

    // PATCH /api/Admin/orders/{id}/cancel
    [HttpPatch("orders/{id}/cancel")]
    public async Task<IActionResult> CancelOrder(int id)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order == null) return NotFound("Заказ не найден");
        if (order.Status == OrderStatus.Completed) return BadRequest("Нельзя отменить завершённый заказ");
        if (order.Status == OrderStatus.Cancelled)  return BadRequest("Заказ уже отменён");

        order.Status = OrderStatus.Cancelled;
        order.CancellationReason = "Отменено администратором";
        await _db.SaveChangesAsync();
        return Ok("Заказ отменён");
    }

    // DELETE /api/Admin/orders/{id}
    [HttpDelete("orders/{id}")]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order == null) return NotFound("Заказ не найден");

        _db.Orders.Remove(order);
        await _db.SaveChangesAsync();
        return Ok("Заказ удалён");
    }

    // GET /api/Admin/performers?page=1&pageSize=20
    [HttpGet("performers")]
    public async Task<IActionResult> GetPerformers([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var total = await _db.Performers.CountAsync();
        var performers = await _db.Performers
            .Include(p => p.User)
            .OrderByDescending(p => p.CompletedOrdersCount)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new
            {
                p.Id,
                p.UserId,
                Name    = p.User.Name,
                Email   = p.User.Email,
                p.Rating,
                p.RatingCount,
                p.CompletedOrdersCount,
                p.IsRemoteWorker,
                p.Description
            })
            .ToListAsync();

        return Ok(new { total, items = performers });
    }

    // DELETE /api/Admin/performers/{id}
    [HttpDelete("performers/{id}")]
    public async Task<IActionResult> DeletePerformer(int id)
    {
        var performer = await _db.Performers.FindAsync(id);
        if (performer == null) return NotFound("Мастер не найден");

        _db.Performers.Remove(performer);
        await _db.SaveChangesAsync();
        return Ok("Профиль мастера удалён");
    }

    // GET /api/Admin/businesses?page=1&pageSize=20
    [HttpGet("businesses")]
    public async Task<IActionResult> GetBusinesses([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var total = await _db.Businesses.CountAsync();
        var businesses = await _db.Businesses
            .Include(b => b.Owner)
            .Include(b => b.Performers)
            .OrderByDescending(b => b.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new
            {
                b.Id,
                b.Name,
                b.Description,
                OwnerName   = b.Owner.Name,
                OwnerEmail  = b.Owner.Email,
                b.AddressText,
                MemberCount = b.Performers.Count,
                b.CreatedAt
            })
            .ToListAsync();

        return Ok(new { total, items = businesses });
    }

    // DELETE /api/Admin/businesses/{id}
    [HttpDelete("businesses/{id}")]
    public async Task<IActionResult> DeleteBusiness(int id)
    {
        var business = await _db.Businesses.FindAsync(id);
        if (business == null) return NotFound("Компания не найдена");

        _db.Businesses.Remove(business);
        await _db.SaveChangesAsync();
        return Ok("Компания удалена");
    }

    // GET /api/Admin/reviews?page=1&pageSize=20
    [HttpGet("reviews")]
    public async Task<IActionResult> GetReviews([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var total = await _db.Reviews.CountAsync();
        var reviews = await _db.Reviews
            .Include(r => r.FromUser)
            .Include(r => r.ToPerformer).ThenInclude(p => p.User)
            .OrderByDescending(r => r.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new
            {
                r.Id,
                FromUserName      = r.FromUser != null ? r.FromUser.Name : "—",
                FromUserEmail     = r.FromUser != null ? r.FromUser.Email : "—",
                PerformerName     = r.ToPerformer != null && r.ToPerformer.User != null ? r.ToPerformer.User.Name : "—",
                r.Rating,
                Comment           = r.Comment,
                r.CreatedAt
            })
            .ToListAsync();

        return Ok(new { total, items = reviews });
    }

    // DELETE /api/Admin/reviews/{id}
    [HttpDelete("reviews/{id}")]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var review = await _db.Reviews.FindAsync(id);
        if (review == null) return NotFound("Отзыв не найден");

        _db.Reviews.Remove(review);
        await _db.SaveChangesAsync();
        return Ok("Отзыв удалён");
    }

    // GET /api/Admin/services?page=1&pageSize=20
    [HttpGet("services")]
    public async Task<IActionResult> GetServices([FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var query = _db.Services
            .Include(s => s.Performer).ThenInclude(p => p.User)
            .Include(s => s.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(s => s.Title.ToLower().Contains(search.ToLower()));

        var total = await query.CountAsync();
        var services = await query
            .OrderByDescending(s => s.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new
            {
                s.Id,
                s.Title,
                s.Price,
                s.IsActive,
                s.IsRemote,
                PerformerName = s.Performer != null && s.Performer.User != null ? s.Performer.User.Name : "—",
                CategoryName  = s.Category != null ? s.Category.Name : "—",
                s.CreatedAt
            })
            .ToListAsync();

        return Ok(new { total, items = services });
    }

    // PATCH /api/Admin/services/{id}/toggle
    [HttpPatch("services/{id}/toggle")]
    public async Task<IActionResult> ToggleService(int id)
    {
        var service = await _db.Services.FindAsync(id);
        if (service == null) return NotFound("Услуга не найдена");

        service.IsActive = !service.IsActive;
        await _db.SaveChangesAsync();
        return Ok(new { isActive = service.IsActive });
    }

    // DELETE /api/Admin/services/{id}
    [HttpDelete("services/{id}")]
    public async Task<IActionResult> DeleteService(int id)
    {
        var service = await _db.Services.FindAsync(id);
        if (service == null) return NotFound("Услуга не найдена");

        _db.Services.Remove(service);
        await _db.SaveChangesAsync();
        return Ok("Услуга удалена");
    }
}
