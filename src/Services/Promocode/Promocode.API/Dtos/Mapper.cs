namespace Microsoft.eShopOnContainers.Services.Promocode.API.Dtos;

public class Mapper : IMapper<CouponDto, CouponModel>
{
    public CouponDto Translate(CouponModel entity)
    {
        return new CouponDto
        {
            Code = entity.Code,
            Discount = entity.Discount
        };
    }
}
