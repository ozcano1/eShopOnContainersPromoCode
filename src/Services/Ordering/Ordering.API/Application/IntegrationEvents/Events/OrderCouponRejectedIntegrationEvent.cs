namespace Microsoft.eShopOnContainers.Services.Ordering.API.Application.IntegrationEvents.Events;    

public record OrderCouponRejectedIntegrationEvent : IntegrationEvent
{
    public int OrderId { get; }

    public string Code { get; }

    public OrderCouponRejectedIntegrationEvent(int orderId, string code)
    {
        OrderId = orderId;
        Code = code;
    }
}

