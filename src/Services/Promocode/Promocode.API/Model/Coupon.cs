namespace Microsoft.eShopOnContainers.Services.Promocode.API.Model;

    public class CouponModel
    {
        [BsonIgnoreIfDefault]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public int Discount { get; set; }

        public string Code { get; set; }

        public bool Consumed { get; set; }

        public int OrderId { get; set; }
    }
