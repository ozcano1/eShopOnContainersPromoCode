namespace Microsoft.eShopOnContainers.Services.Promocode.API.Infrastructure.Repositories;

    public interface ICouponRepository
    {
        Task<CouponModel> FindCouponByCodeAsync(string code);

        Task UpdateCouponConsumedByCodeAsync(string code, int orderId);

        Task UpdateCouponReleasedByOrderIdAsync(int orderId);
    }
