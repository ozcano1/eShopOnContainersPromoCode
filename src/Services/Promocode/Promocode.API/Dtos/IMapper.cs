namespace Microsoft.eShopOnContainers.Services.Promocode.API.Dtos;

    public interface IMapper<TResult, TEntity>
    {
        TResult Translate(TEntity entity);
    }

