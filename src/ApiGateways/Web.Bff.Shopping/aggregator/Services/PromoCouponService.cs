using GrpcPromocode;

namespace Microsoft.eShopOnContainers.Web.Shopping.HttpAggregator.Services;

public class PromoCouponService : IPromocodeService
{
    private readonly CouponProtoService.CouponProtoServiceClient _PromocodeClient;
    private readonly ILogger<PromoCouponService> _logger;

    public PromoCouponService(CouponProtoService.CouponProtoServiceClient PromocodeClient, ILogger<PromoCouponService> logger)
    {
        _PromocodeClient = PromocodeClient;
        _logger = logger;
    }

    public async Task<CouponDto> GetPromoCouponByCode(string pcouponcodereq)
    {
        _logger.LogDebug("grpc client promo created, request = {@id}", pcouponcodereq);
        var response = await _PromocodeClient.GetPromoCouponByCodeAsync(new GrpcPromocode.CouponRequest { Couponcodereq = pcouponcodereq });
        _logger.LogDebug("grpc promo response {@response}", response);

        return MapToPromocodeData(response);
    }

    private CouponDto MapToPromocodeData(GrpcPromocode.CouponResponse customerCoupon)
    {
        var response = new CouponDto();

        response.Code = customerCoupon.Couponcoderesp;
        response.Discount = customerCoupon.Discountresp;
        
        return response;
    }
}
