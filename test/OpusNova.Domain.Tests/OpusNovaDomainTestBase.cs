using Volo.Abp.Modularity;

namespace OpusNova;

/* Inherit from this class for your domain layer tests. */
public abstract class OpusNovaDomainTestBase<TStartupModule> : OpusNovaTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
