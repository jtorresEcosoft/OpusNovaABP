using OpusNova.Localization;
using Volo.Abp.Application.Services;

namespace OpusNova;

/* Inherit your application services from this class.
 */
public abstract class OpusNovaAppService : ApplicationService
{
    protected OpusNovaAppService()
    {
        LocalizationResource = typeof(OpusNovaResource);
    }
}
