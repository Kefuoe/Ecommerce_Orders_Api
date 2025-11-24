using OrdersApi.Models;

namespace OrdersApi.Data
{
    public static class OrderDbContextSeeder
    {
        public static void SeedSampleData(this OrdersDbContext db)
        {
            var sampleOrders = new List<Order>
        {
            new Order
            {
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductName = "Laptop", Quantity = 1, Price = 1200 },
                    new OrderItem { ProductName = "Mouse", Quantity = 2, Price = 25 }
                },
                State = OrderState.Draft
            },
            new Order
            {
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductName = "Desk", Quantity = 1, Price = 350 }
                },
                State = OrderState.Submitted
            },
            new Order
            {
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductName = "Chair", Quantity = 4, Price = 90 }
                },
                State = OrderState.Completed
            }
        };

            db.Orders.AddRange(sampleOrders);
            db.SaveChanges();
        }
    
    }
}
