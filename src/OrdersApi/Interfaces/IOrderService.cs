using OrdersApi.Contracts;

namespace OrdersApi.interfaces
{
    public interface IOrderService
    {
        Task<OrderResponse> CreateOrderAsync(CreateOrderRequest req, CancellationToken ct = default);
        Task<OrderResponse?> GetOrderAsync(int id, CancellationToken ct = default);
        Task<List<OrderResponse>> ListOrdersAsync(CancellationToken ct = default);
        Task<OrderResponse?> UpdateOrderAsync(int id, UpdateOrderRequest req, CancellationToken ct = default);
        Task<bool> DeleteOrderAsync(int id, CancellationToken ct = default);
    }
}

