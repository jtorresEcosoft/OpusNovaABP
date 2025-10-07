using Volo.Abp.AspNetCore.Components.WebAssembly.Theming;
using Volo.Abp.Modularity;

namespace OpusNova.Catalog.Blazor.WebAssembly;

[DependsOn(
    typeof(CatalogBlazorModule),
    typeof(CatalogHttpApiClientModule),
    typeof(AbpAspNetCoreComponentsWebAssemblyThemingModule)
    )]
public class CatalogBlazorWebAssemblyModule : AbpModule
{

}
