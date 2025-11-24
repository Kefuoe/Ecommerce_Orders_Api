namespace OrdersApi.Models;

public enum OrderState { Draft, Submitted, Completed }

public class Order
{
    public int Id { get; set; }
    public int OrderNumber { get; set; }
    public OrderState State { get; set; } = OrderState.Draft;
    public List<OrderItem> Items { get; set; } = new();
}

public class OrderItem
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}
