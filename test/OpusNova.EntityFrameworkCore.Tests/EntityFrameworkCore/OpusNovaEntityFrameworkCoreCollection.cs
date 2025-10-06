using Xunit;

namespace OpusNova.EntityFrameworkCore;

[CollectionDefinition(OpusNovaTestConsts.CollectionDefinitionName)]
public class OpusNovaEntityFrameworkCoreCollection : ICollectionFixture<OpusNovaEntityFrameworkCoreFixture>
{

}
