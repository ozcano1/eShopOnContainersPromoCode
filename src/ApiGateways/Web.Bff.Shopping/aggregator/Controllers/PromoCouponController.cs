namespace Microsoft.eShopOnContainers.Web.Shopping.HttpAggregator.Controllers;

[Route("api/v1/[controller]")]
[Authorize]
[ApiController]
public class PromoCouponController : ControllerBase
{

    private readonly IPromocodeService _PromoCouponingService;

    public PromoCouponController(IPromocodeService PromoCouponingService)
    {

        _PromoCouponingService = PromoCouponingService;
    }

    [Route("coupon/{code}")]
    [HttpGet]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(CouponDto), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<CouponDto>> GetPromoCouponAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return BadRequest("Need a valid code");
        }

        var coupon = await _PromoCouponingService.GetPromoCouponByCode(code);

        if (coupon == null)
        {
            return BadRequest($"No coupon found for code {code}");
        }

        return coupon;
    }
}
