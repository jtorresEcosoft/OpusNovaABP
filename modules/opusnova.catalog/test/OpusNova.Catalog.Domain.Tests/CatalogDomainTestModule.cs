using Volo.Abp.Modularity;

namespace OpusNova.Catalog;

[DependsOn(
    typeof(CatalogDomainModule),
    typeof(CatalogTestBaseModule)
)]
public class CatalogDomainTestModule : AbpModule
{

}
