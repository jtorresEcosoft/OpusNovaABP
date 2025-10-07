using OpusNova.Catalog.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace OpusNova.Catalog;

public abstract class CatalogController : AbpControllerBase
{
    protected CatalogController()
    {
        LocalizationResource = typeof(CatalogResource);
    }
}
