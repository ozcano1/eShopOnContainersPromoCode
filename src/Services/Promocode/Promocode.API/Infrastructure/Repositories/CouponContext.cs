namespace Microsoft.eShopOnContainers.Services.Promocode.API.Infrastructure.Repositories;


    public class CouponContext
    {
        private readonly IMongoDatabase _database = null;

        public CouponContext(IOptions<CouponSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString2);

            if (client is null)
            {
                throw new MongoConfigurationException("Cannot connect to the database. The connection string is not valid or the database is not accessible");
            }

            _database = client.GetDatabase(settings.Value.CouponMongoDatabase);
        }

        public IMongoCollection<CouponModel> Coupons => _database.GetCollection<CouponModel>("CouponCollection");
    }

