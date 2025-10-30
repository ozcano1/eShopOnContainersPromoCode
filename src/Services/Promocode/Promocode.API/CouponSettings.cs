namespace Microsoft.eShopOnContainers.Services.Promocode.API;

public class CouponSettings
    {
        public string ConnectionString2 { get; set; }

        public string CouponMongoDatabase { get; set; }

        public string EventBusConnection { get; set; }

        public bool UseCustomizationData { get; set; }

        public bool AzureStorageEnabled { get; set; }
    }
