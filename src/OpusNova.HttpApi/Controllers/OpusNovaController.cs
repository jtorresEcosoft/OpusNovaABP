using OpusNova.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace OpusNova.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class OpusNovaController : AbpControllerBase
{
    protected OpusNovaController()
    {
        LocalizationResource = typeof(OpusNovaResource);
    }
}
