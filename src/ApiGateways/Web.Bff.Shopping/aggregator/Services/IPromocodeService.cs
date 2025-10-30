namespace Microsoft.eShopOnContainers.Web.Shopping.HttpAggregator.Services;

public interface IPromocodeService
{
    Task<CouponDto> GetPromoCouponByCode(string pcouponcodereq);
}