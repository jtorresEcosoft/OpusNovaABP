using System.Threading.Tasks;

namespace OpusNova.Data;

public interface IOpusNovaDbSchemaMigrator
{
    Task MigrateAsync();
}
