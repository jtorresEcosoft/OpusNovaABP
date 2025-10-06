using Volo.Abp.Modularity;

namespace OpusNova;

[DependsOn(
    typeof(OpusNovaApplicationModule),
    typeof(OpusNovaDomainTestModule)
)]
public class OpusNovaApplicationTestModule : AbpModule
{

}
