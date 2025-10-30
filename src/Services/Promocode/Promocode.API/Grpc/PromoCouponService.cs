namespace GrpcPromocode;

public class PromoCouponService : CouponProtoService.CouponProtoServiceBase
{
    private readonly ICouponRepository _repository;
    private readonly ILogger<PromoCouponService> _logger;

    public PromoCouponService(ICouponRepository repository, ILogger<PromoCouponService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    [Microsoft.AspNetCore.Authorization.AllowAnonymous]
    public override async Task<CouponResponse> GetPromoCouponByCode(CouponRequest request, ServerCallContext context)
    {
        _logger.LogInformation("Begin grpc call from method {Method} for Coupon id {Id}", context.Method, request.Couponcodereq);

        var data = await _repository.FindCouponByCodeAsync(request.Couponcodereq);

        if (data != null)
        {
            context.Status = new Status(StatusCode.OK, $"Coupon with id {request.Couponcodereq} do exist");

            return MapToCouponResponse(data);
        }
        else
        {
            context.Status = new Status(StatusCode.NotFound, $"Coupon with id {request.Couponcodereq} do not exist");
        }

        return new CouponResponse();
    }


    private CouponResponse MapToCouponResponse(CouponModel customerCoupon)
    {
        var response = new CouponResponse
        {
            Couponcoderesp = customerCoupon.Code,
            Discountresp = customerCoupon.Discount
        };



        return response;
    }
}
