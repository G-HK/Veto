using Microsoft.Playwright;
using Veto.Tests.E2E.Infrastructure;
using Xunit;

namespace Veto.Tests.E2E;

/// <summary>End-to-end specs for <c>VetoIcon</c>, driven against /docs/components/icon.</summary>
public class VetoIconTests ( BlazorAppFixture app ) : VetoPageTest(app)
{
    private const string Route = "docs/components/icon";

    [Fact]
    public async Task Icons_are_decorative_unless_titled ()
    {
        await GotoComponentAsync(Route);

        await Expect(Component("decorative")).ToHaveAttributeAsync("aria-hidden", "true");
        await Expect(Component("named")).ToHaveAttributeAsync("role", "img");
        await Expect(Component("named")).ToHaveAccessibleNameAsync("Delete");
    }

    [Fact]
    public async Task Color_uses_the_theme_token ()
    {
        await GotoComponentAsync(Route);

        var expected = await Page.EvaluateAsync<string>(
            "() => { const probe = document.createElement('span'); probe.style.color = 'var(--veto-color-danger)'; document.body.append(probe); const c = getComputedStyle(probe).color; probe.remove(); return c; }");

        await Expect(Component("color-danger")).ToHaveCSSAsync("color", expected);
    }

    [Fact]
    public async Task Huge_and_giant_go_past_extra_large ()
    {
        await GotoComponentAsync(Route);

        // 3rem and 4rem at the 16px root size.
        await Expect(Component("huge")).ToHaveCSSAsync("width", "48px");
        await Expect(Component("giant")).ToHaveCSSAsync("width", "64px");
    }

    [Fact]
    public async Task Custom_size_takes_any_css_length ()
    {
        await GotoComponentAsync(Route);

        await Expect(Component("custom-size")).ToHaveCSSAsync("width", "80px");
        await Expect(Component("custom-size")).ToHaveCSSAsync("height", "80px");
    }

    [Fact]
    public async Task Flip_mirrors_the_icon ()
    {
        await GotoComponentAsync(Route);

        await Expect(Component("flipped")).ToHaveCSSAsync("scale", "-1 1");
    }

    [Fact]
    public async Task Clicking_an_icon_opens_its_markup_in_the_side_panel ()
    {
        await GotoComponentAsync(Route);

        await Component("icon-Search").ClickAsync();

        await Expect(Component("icon-panel")).ToHaveAttributeAsync("data-open", "true");
        await Expect(Component("icon-code-default")).ToContainTextAsync("<VetoIcon Icon=\"@VetoIcons.Search\" />");
        await Expect(Component("icon-code-button")).ToContainTextAsync("<VetoIconButton Icon=\"@VetoIcons.Search\" Label=\"Search\" />");

        await Component("icon-panel-close").ClickAsync();

        await Expect(Component("icon-panel")).ToHaveAttributeAsync("data-open", "false");
    }

    [Fact]
    public async Task Light_and_bold_scale_the_stroke ()
    {
        await GotoComponentAsync(Route);

        await Expect(Component("variant-light")).ToHaveAttributeAsync("stroke-width", "1.25");
        await Expect(Component("variant-bold")).ToHaveAttributeAsync("stroke-width", "2.75");
    }

    [Fact]
    public async Task Duotone_adds_a_soft_fill ()
    {
        await GotoComponentAsync(Route);

        var opacity = await Component("variant-duotone").Locator("path").First
            .EvaluateAsync<string>("p => getComputedStyle(p).fillOpacity");

        Assert.Equal("0.2", opacity);
    }

    [Fact]
    public async Task Other_versions_show_in_the_panel_not_the_grid ()
    {
        await GotoComponentAsync(Route);

        await Expect(Component("icon-HeartFilled")).ToHaveCountAsync(0);

        await Component("icon-Heart").ClickAsync();
        await Expect(Component("icon-alt-HeartFilled")).ToContainTextAsync("<VetoIcon Icon=\"@VetoIcons.Alt.HeartFilled\" />");
        await Expect(Component("icon-alt-HeartPulse")).ToBeVisibleAsync();

        // Users is a longer match than User, so its filled twin belongs to Users alone.
        await Component("icon-panel-close").ClickAsync();
        await Component("icon-User").ClickAsync();
        await Expect(Component("icon-alt-UserFilled")).ToBeVisibleAsync();
        await Expect(Component("icon-alt-UsersFilled")).ToHaveCountAsync(0);

        await Component("icon-panel-close").ClickAsync();
        await Component("icon-Menu").ClickAsync();
        await Expect(Component("icon-code-default")).ToContainTextAsync("@VetoIcons.Menu");
        await Expect(Page.Locator("[data-testid^='icon-alt-']")).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Themed_groups_are_reached_through_their_class ()
    {
        await GotoComponentAsync(Route);

        await Expect(Component("icon-set-Navy")).ToBeVisibleAsync();

        await Component("icon-Navy.Ship").ClickAsync();
        await Expect(Component("icon-code-default")).ToContainTextAsync("<VetoIcon Icon=\"@VetoIcons.Navy.Ship\" />");
        await Expect(Component("icon-alt-ShipFilled")).ToContainTextAsync("<VetoIcon Icon=\"@VetoIcons.Navy.Alt.ShipFilled\" />");

        await Component("icon-panel-close").ClickAsync();
        await Component("icon-Bell").ClickAsync();
        await Expect(Component("icon-alt-BellSnooze")).ToContainTextAsync("@VetoIcons.Alt.BellSnooze");
    }

    [Fact]
    public async Task Stroke_width_is_written_as_a_number ()
    {
        await GotoComponentAsync(Route);

        await Expect(Component("thin")).ToHaveAttributeAsync("stroke-width", "1.5");
    }
}

/// <summary>
/// The same page under a German browser. Blazor WebAssembly takes its culture from the browser,
/// so this is where a number formatted with the current culture shows up as "1,5".
/// </summary>
public class VetoIconCultureTests ( BlazorAppFixture app ) : VetoPageTest(app)
{
    public override BrowserNewContextOptions ContextOptions () => new() { Locale = "de-DE" };

    [Fact]
    public async Task Stroke_width_ignores_a_comma_decimal_culture ()
    {
        await GotoComponentAsync("docs/components/icon");

        await Expect(Component("thin")).ToHaveAttributeAsync("stroke-width", "1.5");
    }
}
