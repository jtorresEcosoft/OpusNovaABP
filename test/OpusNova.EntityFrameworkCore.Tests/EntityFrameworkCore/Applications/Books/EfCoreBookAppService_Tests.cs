using OpusNova.Books;
using Xunit;

namespace OpusNova.EntityFrameworkCore.Applications.Books;

[Collection(OpusNovaTestConsts.CollectionDefinitionName)]
public class EfCoreBookAppService_Tests : BookAppService_Tests<OpusNovaEntityFrameworkCoreTestModule>
{

}