using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using OrdersApi.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace OrdersAPI_Tests;

public class OrdersApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public OrdersApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PostOrder_ShouldCreateAndReturnOrder()
    {
        var req = new CreateOrderRequest(new List<CreateOrderItem>
        {
            new("Keyboard", 1, 50)
        });

        var response = await _client.PostAsJsonAsync("/orders", req);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var order = await response.Content.ReadFromJsonAsync<OrderResponse>();

        order.Should().NotBeNull();
        order!.Items.Should().ContainSingle().Which.ProductName.Should().Be("Keyboard");
    }

    [Fact]
    public async Task GetOrder_ShouldReturnNotFound_WhenMissing()
    {
        var response = await _client.GetAsync("/orders/9999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ListOrders_ShouldReturnList()
    {
        var response = await _client.GetAsync("/orders");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var list = await response.Content.ReadFromJsonAsync<List<OrderResponse>>();

        list.Should().NotBeNull();
        list.Should().NotBeEmpty();
    }
}

