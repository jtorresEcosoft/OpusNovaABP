using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace OpusNova.Catalog;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(CatalogDomainSharedModule)
)]
public class CatalogDomainModule : AbpModule
{

}
