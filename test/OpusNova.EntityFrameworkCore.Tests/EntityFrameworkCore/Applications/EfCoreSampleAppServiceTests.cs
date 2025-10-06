using OpusNova.Samples;
using Xunit;

namespace OpusNova.EntityFrameworkCore.Applications;

[Collection(OpusNovaTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<OpusNovaEntityFrameworkCoreTestModule>
{

}
