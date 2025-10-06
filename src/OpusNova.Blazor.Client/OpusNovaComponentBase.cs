using OpusNova.Localization;
using Volo.Abp.AspNetCore.Components;

namespace OpusNova.Blazor.Client;

public abstract class OpusNovaComponentBase : AbpComponentBase
{
    protected OpusNovaComponentBase()
    {
        LocalizationResource = typeof(OpusNovaResource);
    }
}
