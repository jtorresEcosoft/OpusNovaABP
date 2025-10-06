using Volo.Abp.AspNetCore.Mvc.UI.Bundling;

namespace OpusNova.Blazor;

public class OpusNovaStyleBundleContributor : BundleContributor
{
    public override void ConfigureBundle(BundleConfigurationContext context)
    {
        context.Files.Add(new BundleFile("main.css", true));
    }
}
