using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace OpusNova.Data;

/* This is used if database provider does't define
 * IOpusNovaDbSchemaMigrator implementation.
 */
public class NullOpusNovaDbSchemaMigrator : IOpusNovaDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
