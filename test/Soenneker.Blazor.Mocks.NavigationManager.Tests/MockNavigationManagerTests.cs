using Microsoft.AspNetCore.Components;
using Soenneker.Tests.HostedUnit;
using Microsoft.AspNetCore.Components.Routing;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.Blazor.Mocks.NavigationManager.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public class MockNavigationManagerTests : HostedUnitTest
{
    private readonly Microsoft.AspNetCore.Components.NavigationManager _util;

    public MockNavigationManagerTests(Host host) : base(host)
    {
        _util = Resolve<Microsoft.AspNetCore.Components.NavigationManager>(true);
    }

    [Test]
    public async ValueTask Default(CancellationToken cancellationToken)
    {
        await Assert.That(_util.BaseUri).IsEqualTo("http://localhost/");
        await Assert.That(_util.Uri).IsEqualTo("http://localhost/");
    }

    [Test]
    public async ValueTask NavigateTo_ResolvesRelativeUri_AndRaisesLocationChanged(CancellationToken cancellationToken)
    {
        LocationChangedEventArgs? observed = null;
        _util.LocationChanged += (_, args) => observed = args;

        _util.NavigateTo("orders/42?tab=items#summary");

        await Assert.That(_util.Uri).IsEqualTo("http://localhost/orders/42?tab=items#summary");
        await Assert.That(observed).IsNotNull();
        await Assert.That(observed!.Location).IsEqualTo(_util.Uri);
        await Assert.That(observed.IsNavigationIntercepted).IsFalse();
    }

    [Test]
    public async ValueTask Navigation_options_propagate_history_state_and_plain_navigation_clears_it()
    {
        var manager = new MockNavigationManager();
        LocationChangedEventArgs? observed = null;
        manager.LocationChanged += (_, args) => observed = args;

        manager.NavigateTo("orders", new NavigationOptions { ReplaceHistoryEntry = true, HistoryEntryState = "page=3" });
        await Assert.That(observed!.Location).IsEqualTo("http://localhost/orders");
        await Assert.That(observed.HistoryEntryState).IsEqualTo("page=3");

        manager.NavigateTo("next");
        await Assert.That(observed.HistoryEntryState).IsNull();
    }
}
