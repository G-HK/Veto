using Veto.Tests.E2E.Infrastructure;
using Xunit;

namespace Veto.Tests.E2E;

/// <summary>End-to-end specs for <c>VetoBreakpointProvider</c>, driven against /docs/components/breakpoint-provider.</summary>
public class VetoBreakpointProviderTests(BlazorAppFixture app) : VetoPageTest(app)
{
    private const string Route = "docs/components/breakpoint-provider";

    [Theory]
    [InlineData(420, "ExtraSmall")]
    [InlineData(700, "Small")]
    [InlineData(1000, "Medium")]
    [InlineData(1400, "Large")]
    public async Task Children_receive_the_breakpoint_for_the_viewport(int width, string expected)
    {
        await Page.SetViewportSizeAsync(width, 900);
        await GotoComponentAsync(Route);

        await Expect(Page.GetByTestId("cascaded-breakpoint")).ToHaveTextAsync(expected);
        await Expect(Page.GetByTestId("changed-value")).ToHaveTextAsync(expected);
    }

    [Fact]
    public async Task Crossing_a_breakpoint_re_renders_the_children()
    {
        await Page.SetViewportSizeAsync(1400, 900);
        await GotoComponentAsync(Route);
        await Expect(Page.GetByTestId("layout-wide")).ToBeVisibleAsync();

        await Page.SetViewportSizeAsync(500, 900);

        await Expect(Page.GetByTestId("cascaded-breakpoint")).ToHaveTextAsync("ExtraSmall");
        await Expect(Page.GetByTestId("layout-narrow")).ToBeVisibleAsync();
        await Expect(Page.GetByTestId("layout-wide")).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Resizing_within_a_breakpoint_raises_nothing()
    {
        await Page.SetViewportSizeAsync(1000, 900);
        await GotoComponentAsync(Route);
        await Expect(Page.GetByTestId("changed-count")).ToHaveTextAsync("1");

        // Still Medium (960 - 1279) the whole way.
        foreach (var width in new[] { 1050, 1100, 1200, 1270 })
        {
            await Page.SetViewportSizeAsync(width, 900);
        }

        // Then one crossing, which must be the only extra event.
        await Page.SetViewportSizeAsync(1300, 900);
        await Expect(Page.GetByTestId("changed-value")).ToHaveTextAsync("Large");
        await Expect(Page.GetByTestId("changed-count")).ToHaveTextAsync("2");
    }
}