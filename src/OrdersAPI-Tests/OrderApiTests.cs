using FluentAssertions;
using MassTransit;
using MassTransit.Caching;
using MassTransit.Internals.Caching;
using MassTransit.Testing;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using Moq;
using OrdersApi.Contracts;
using OrdersApi.Data;
using OrdersApi.interfaces;
using OrdersApi.Models;
using OrdersApi.Services;
using System.Net;
using System.Net.Http.Json;
using Xunit;


public class OrderApiTests
{
    private readonly Mock<IBus> _bus;
    private readonly Mock<ICache> _cache;
    private readonly OrderService _orderService;
    private readonly OrdersDbContext db;

public OrderApiTests()
    {
        _bus = new Mock<IBus>();
        _cache = new Mock<ICache>();
        db = CreateInMemoryDb();
    _orderService = new OrderService(db, _bus.Object, _cache.Object);
    }

    private OrdersDbContext CreateInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<OrdersDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new OrdersDbContext(options);
    }

    [Fact]
    public async Task CreateOrder_WithItems_ShouldSaveAndInvalidateCache()
    {
        var req = new CreateOrderRequest(new List<CreateOrderItem> { new("Book", 1, 10) });

        var result = await _orderService.CreateOrderAsync(req);

        result.Id.Should().BeGreaterThan(0);
        result.Items.Should().ContainSingle().Which.ProductName.Should().Be("Book");

        _cache.Verify(c => c.RemoveAsync("orders:all", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateOrder_WithoutItems_ShouldThrow()
    {
        var req = new CreateOrderRequest(new List<CreateOrderItem>());

        Func<Task> act = async () => await _orderService.CreateOrderAsync(req);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("An order must have at least one item.");
    }

    [Fact]
    public async Task UpdateOrder_StateChange_ShouldPublishEvent()
    {
        var order = new Order
        {
            State = OrderState.Draft,
            Items = new List<OrderItem> { new() { ProductName = "Pen", Quantity = 1, Price = 2 } }
        };
        db.Orders.Add(order);
        await db.SaveChangesAsync();

        var req = new UpdateOrderRequest(
    OrderState.Submitted,
    new List<CreateOrderItem> { new("Pen", 2, 2) }
);

        await _orderService.UpdateOrderAsync(order.Id, req);

        _bus.Verify(b => b.Publish(It.Is<OrderStateChangedEvent>(e =>
            e.OrderId == order.Id &&
            e.OldState == OrderState.Draft &&
            e.NewState == OrderState.Submitted),
            It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DeleteOrder_ShouldRemoveOrderAndClearCache()
    {
        // Arrange
        var order = new Order
        {
            State = OrderState.Draft,
            Items = new List<OrderItem>
        {
            new() { ProductName = "Notebook", Quantity = 1, Price = 15 }
        }
        };
        db.Orders.Add(order);
        await db.SaveChangesAsync();

        // Act
        var deleted = await _orderService.DeleteOrderAsync(order.Id);

        // Assert
        deleted.Should().BeTrue("the order should be deleted");

        var orderInDb = await db.Orders.FindAsync(order.Id);
        orderInDb.Should().BeNull("the order should no longer exist in the database");

        _cache.Verify(c => c.RemoveAsync($"order:{order.Id}", It.IsAny<CancellationToken>()), Times.Once);
        _cache.Verify(c => c.RemoveAsync("orders:all", It.IsAny<CancellationToken>()), Times.Once);
    }

}