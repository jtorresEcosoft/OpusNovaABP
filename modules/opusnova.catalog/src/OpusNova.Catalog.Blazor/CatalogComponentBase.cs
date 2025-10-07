using OpusNova.Catalog.Localization;
using Volo.Abp.AspNetCore.Components;

namespace OpusNova.Catalog.Blazor;

public abstract class CatalogComponentBase : AbpComponentBase
{
    protected CatalogComponentBase()
    {
        LocalizationResource = typeof(CatalogResource);
    }
}