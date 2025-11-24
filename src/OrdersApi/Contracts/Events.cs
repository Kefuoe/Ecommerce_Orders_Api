using OrdersApi.Models;

namespace OrdersApi.Contracts;

public record OrderStateChangedEvent(int OrderId, int OrderNumber, OrderState OldState, OrderState NewState, DateTime ChangedAtUtc);
