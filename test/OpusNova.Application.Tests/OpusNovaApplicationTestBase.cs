using Volo.Abp.Modularity;

namespace OpusNova;

public abstract class OpusNovaApplicationTestBase<TStartupModule> : OpusNovaTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
