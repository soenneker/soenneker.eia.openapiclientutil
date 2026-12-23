using Soenneker.Eia.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Eia.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class EiaOpenApiClientUtilTests : HostedUnitTest
{
    private readonly IEiaOpenApiClientUtil _openapiclientutil;

    public EiaOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<IEiaOpenApiClientUtil>(true);
    }

    [Test]
    public async System.Threading.Tasks.Task ReusesConfiguredClient()
    {
        var client = await _openapiclientutil.Get();
        await Assert.That(ReferenceEquals(client, await _openapiclientutil.Get())).IsTrue();
    }
}


