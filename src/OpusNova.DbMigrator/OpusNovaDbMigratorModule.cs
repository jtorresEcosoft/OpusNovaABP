using OpusNova.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace OpusNova.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(OpusNovaEntityFrameworkCoreModule),
    typeof(OpusNovaApplicationContractsModule)
)]
public class OpusNovaDbMigratorModule : AbpModule
{
}
