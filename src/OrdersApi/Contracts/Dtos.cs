using OrdersApi.Models;

namespace OrdersApi.Contracts;

public record CreateOrderRequest(List<CreateOrderItem> Items);
public record CreateOrderItem(string ProductName, int Quantity, decimal Price);
public record UpdateOrderRequest(OrderState State, List<CreateOrderItem> Items);
public record OrderResponse(int Id, int OrderNumber, OrderState State, List<OrderItemResponse> Items);
public record OrderItemResponse(int Id, string ProductName, int Quantity, decimal Price);

public static class DtoMapping
{
    public static Models.Order ToEntity(this CreateOrderRequest req) => 
        new()
        {
            Items = req.Items.Select(i => new Models.OrderItem
            {
                ProductName = i.ProductName,
                Quantity = i.Quantity,
                Price = i.Price
            }).ToList()
        };

    public static OrderResponse ToDto(this Models.Order o) => 
        new(o.Id, o.OrderNumber, o.State,
            o.Items.Select(i => new OrderItemResponse(i.Id, i.ProductName, i.Quantity, i.Price)).ToList());
}
