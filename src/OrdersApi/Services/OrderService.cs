using MassTransit;
using Microsoft.EntityFrameworkCore;
using OrdersApi.Contracts;
using OrdersApi.Data;
using OrdersApi.interfaces;
using OrdersApi.Models;

namespace OrdersApi.Services
{
    public class OrderService : IOrderService
    {
        private readonly OrdersDbContext _db;
        private readonly IBus _bus;
        private readonly ICache _cache;

        private static string OrderKey(int id) => $"order:{id}";
        private const string OrdersListKey = "orders:all";

        public OrderService(OrdersDbContext db, IBus bus, ICache cache)
        {
            _db = db;
            _bus = bus;
            _cache = cache;
        }

        public async Task<OrderResponse> CreateOrderAsync(CreateOrderRequest req, CancellationToken ct = default)
        {
            if (req.Items == null || !req.Items.Any())
                throw new InvalidOperationException("An order must have at least one item.");

            var entity = req.ToEntity();
            _db.Orders.Add(entity);
            await _db.SaveChangesAsync(ct);

            await _cache.RemoveAsync(OrdersListKey, ct); 
            return entity.ToDto();
        }

        public async Task<OrderResponse?> GetOrderAsync(int id, CancellationToken ct = default)
        {
            var cached = await _cache.GetAsync<OrderResponse>(OrderKey(id), ct);
            if (cached is not null) return cached;

            var entity = await _db.Orders.AsNoTracking()
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id, ct);

            if (entity is null) return null;

            var dto = entity.ToDto();
            await _cache.SetAsync(OrderKey(id), dto, TimeSpan.FromMinutes(5), ct);
            return dto;
        }

        public async Task<List<OrderResponse>> ListOrdersAsync(CancellationToken ct = default)
        {
            var cached = await _cache.GetAsync<List<OrderResponse>>(OrdersListKey, ct);
            if (cached is not null) return cached;

            var list = await _db.Orders.AsNoTracking().Include(o => o.Items).ToListAsync(ct);
            var dtos = list.Select(o => o.ToDto()).ToList();

            await _cache.SetAsync(OrdersListKey, dtos, TimeSpan.FromMinutes(2), ct);
            return dtos;
        }

        public async Task<OrderResponse?> UpdateOrderAsync(int id, UpdateOrderRequest req, CancellationToken ct = default)
        {
            var entity = await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id, ct);
            if (entity is null) return null;

            if (req.Items == null || !req.Items.Any())
                throw new InvalidOperationException("An order must have at least one item.");

            var oldState = entity.State;
            entity.Items.Clear();
            foreach (var i in req.Items)
                entity.Items.Add(new OrderItem { ProductName = i.ProductName, Quantity = i.Quantity, Price = i.Price });

            entity.State = req.State;
            await _db.SaveChangesAsync(ct);

            await _cache.RemoveAsync(OrderKey(id), ct);
            await _cache.RemoveAsync(OrdersListKey, ct);

            if (oldState != entity.State)
            {
                await _bus.Publish(new OrderStateChangedEvent(entity.Id, entity.OrderNumber, oldState, entity.State, DateTime.UtcNow), ct);
            }

            return entity.ToDto();
        }

        public async Task<bool> DeleteOrderAsync(int id, CancellationToken ct = default)
        {
            var entity = await _db.Orders.FindAsync(new object[] { id }, ct);
            if (entity is null) return false;

            _db.Orders.Remove(entity);
            await _db.SaveChangesAsync(ct);

            await _cache.RemoveAsync(OrderKey(id), ct);
            await _cache.RemoveAsync(OrdersListKey, ct);

            return true;
        }
    }
}
