using Microsoft.Extensions.Localization;
using OpusNova.Localization;
using Microsoft.Extensions.Localization;
using OpusNova.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace OpusNova.Blazor.Client;

[Dependency(ReplaceServices = true)]
public class OpusNovaBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<OpusNovaResource> _localizer;

    public OpusNovaBrandingProvider(IStringLocalizer<OpusNovaResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
