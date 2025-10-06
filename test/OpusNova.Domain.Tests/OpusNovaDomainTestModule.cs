using Volo.Abp.Modularity;

namespace OpusNova;

[DependsOn(
    typeof(OpusNovaDomainModule),
    typeof(OpusNovaTestBaseModule)
)]
public class OpusNovaDomainTestModule : AbpModule
{

}
