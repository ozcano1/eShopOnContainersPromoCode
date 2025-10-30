namespace Microsoft.eShopOnContainers.Services.Promocode.API;

internal class TestHttpResponseTrailersFeature : IHttpResponseTrailersFeature
{
    public IHeaderDictionary Trailers { get; set; }
}
