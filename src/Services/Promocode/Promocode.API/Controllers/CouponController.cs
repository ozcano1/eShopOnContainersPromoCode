namespace Microsoft.eShopOnContainers.Services.Promocode.API.Controllers;

    [Authorize]
    [ApiController]
    [Route("api/v1/[controller]")]
    public class CouponController : ControllerBase
    {
        private readonly ICouponRepository _couponRepository;
        private readonly IMapper<CouponDto, CouponModel> _mapper;

        public CouponController(ICouponRepository couponRepository, IMapper<CouponDto, CouponModel> mapper)
        {
            _couponRepository = couponRepository;
            _mapper = mapper;
        }

        // Add the GetCouponByCodeAsync method
		[HttpGet("{code}")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<CouponDto>> GetCouponByCodeAsync(string code)
		{
			var coupon = await _couponRepository.FindCouponByCodeAsync(code);

			if (coupon is null || coupon.Consumed)
			{
				return NotFound();
			}

			var couponDto = _mapper.Translate(coupon);

			return couponDto;
		}
	}
