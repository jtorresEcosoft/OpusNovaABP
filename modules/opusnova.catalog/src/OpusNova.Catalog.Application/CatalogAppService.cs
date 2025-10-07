using OpusNova.Catalog.Localization;
using Volo.Abp.Application.Services;

namespace OpusNova.Catalog;

public abstract class CatalogAppService : ApplicationService
{
    protected CatalogAppService()
    {
        LocalizationResource = typeof(CatalogResource);
        ObjectMapperContext = typeof(CatalogApplicationModule);
    }
}
