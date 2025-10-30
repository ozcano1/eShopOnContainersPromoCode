namespace Microsoft.eShopOnContainers.Services.Promocode.API.IntegrationEvents.EventHandlers;

    public class OrderStatusChangedToAwaitingCouponValidationIntegrationEventHandler : IIntegrationEventHandler<OrderStatusChangedToAwaitingCouponValidationIntegrationEvent>
    {
        private readonly ICouponRepository _couponRepository;
        private readonly IEventBus _eventBus;
		private readonly ILogger<OrderStatusChangedToAwaitingCouponValidationIntegrationEventHandler> _logger;

        public OrderStatusChangedToAwaitingCouponValidationIntegrationEventHandler(ICouponRepository couponRepository, IEventBus eventBus, ILogger<OrderStatusChangedToAwaitingCouponValidationIntegrationEventHandler> logger)
        {
            _couponRepository = couponRepository;
            _eventBus = eventBus;
			_logger = logger ?? throw new System.ArgumentNullException(nameof(logger));
			
			_logger.LogTrace("Promo OrderStatusChangedToAwaitingCouponValidationIntegrationEventHandler Construct");
        }

        public async Task Handle(OrderStatusChangedToAwaitingCouponValidationIntegrationEvent @event)
        {
            await Task.Delay(3000);
			
			_logger.LogInformation("----- Handling integration event: {IntegrationEventId} at {AppName} - ({@IntegrationEvent})", @event.Id, Program.AppName, @event);

            using (LogContext.PushProperty("IntegrationEventContext", $"{@event.Id}-Promocode.API"))
            {
                Log.Information("----- Handling integration event: {IntegrationEventId} at {AppName} - ({@IntegrationEvent})", @event.Id, "Promocode.API", @event);

                var couponIntegrationEvent = await ProcessIntegrationEventAsync(@event);

                Log.Information("----- Publishing integration event: {IntegrationEventId} from {AppName} - ({@IntegrationEvent})", couponIntegrationEvent.Id, "Promocode.API", couponIntegrationEvent);

                _eventBus.Publish(couponIntegrationEvent);
            }
        }

        private async Task<IntegrationEvent> ProcessIntegrationEventAsync(OrderStatusChangedToAwaitingCouponValidationIntegrationEvent integrationEvent)
        {
            var coupon = await _couponRepository.FindCouponByCodeAsync(integrationEvent.Code);

            Log.Information("----- Coupon \"{CouponCode}\": {@Coupon}", integrationEvent.Code, coupon);

            if (coupon == null || coupon.Consumed)
            {
                return new OrderCouponRejectedIntegrationEvent(integrationEvent.OrderId, coupon.Code);
            }

            Log.Information("Consumed coupon: {DiscountCode}", integrationEvent.Code);

            await _couponRepository.UpdateCouponConsumedByCodeAsync(integrationEvent.Code, integrationEvent.OrderId);

            return new OrderCouponConfirmedIntegrationEvent(integrationEvent.OrderId, coupon.Discount);
        }
    }

