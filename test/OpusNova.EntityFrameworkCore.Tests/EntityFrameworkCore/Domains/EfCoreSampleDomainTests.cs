using OpusNova.Samples;
using Xunit;

namespace OpusNova.EntityFrameworkCore.Domains;

[Collection(OpusNovaTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<OpusNovaEntityFrameworkCoreTestModule>
{

}
