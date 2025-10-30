
namespace Microsoft.eShopOnContainers.Services.Promocode.API.IntegrationEvents.EventHandlers;

    public class OrderStatusChangedToCancelledIntegrationEventHandler : IIntegrationEventHandler<OrderStatusChangedToCancelledIntegrationEvent>
    {
        private readonly ICouponRepository _couponRepository;

        public OrderStatusChangedToCancelledIntegrationEventHandler(ICouponRepository couponRepository)
        {
            _couponRepository = couponRepository;
        }

        public async Task Handle(OrderStatusChangedToCancelledIntegrationEvent @event)
        {
            await _couponRepository.UpdateCouponReleasedByOrderIdAsync(@event.OrderId);
        }
    }
