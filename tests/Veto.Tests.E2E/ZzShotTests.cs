using Veto.Tests.E2E.Infrastructure;
using Xunit;
namespace Veto.Tests.E2E;
public class ZzShotTests ( BlazorAppFixture app ) : VetoPageTest(app)
{
    [Fact]
    public async Task Shots()
    {
        await Page.SetViewportSizeAsync(1400, 1000);
        await GotoComponentAsync("docs/components/nav-bar");
        await Component("branded").ScreenshotAsync(new() { Path = "C:/Users/h_kad/AppData/Local/Temp/claude/s/438813616179/scratchpad/branded.png" });
        await Component("look-variant").GetByText("Filled", new() { Exact = true }).ClickAsync();
        await Component("looks").ScreenshotAsync(new() { Path = "C:/Users/h_kad/AppData/Local/Temp/claude/s/438813616179/scratchpad/looks-filled2.png" });
    }
}
