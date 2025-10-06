using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OpusNova.Data;
using Volo.Abp.DependencyInjection;

namespace OpusNova.EntityFrameworkCore;

public class EntityFrameworkCoreOpusNovaDbSchemaMigrator
    : IOpusNovaDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreOpusNovaDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolving the OpusNovaDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<OpusNovaDbContext>()
            .Database
            .MigrateAsync();
    }
}
