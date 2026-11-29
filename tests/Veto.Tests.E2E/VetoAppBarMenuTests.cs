using Microsoft.Playwright;
using Veto.Tests.E2E.Infrastructure;
using Xunit;

namespace Veto.Tests.E2E;

/// <summary>End-to-end specs for <c>VetoAppBarMenu</c>, driven against /docs/components/app-bar-menu.</summary>
public class VetoAppBarMenuTests(BlazorAppFixture app) : VetoPageTest(app)
{
    private const string Route = "docs/components/app-bar-menu";

    [Fact]
    public async Task The_bar_carries_the_menubar_pattern()
    {
        await GotoComponentAsync(Route);

        var bar = Component("bar");
        await Expect(bar).ToHaveAttributeAsync("role", "menubar");
        await Expect(bar).ToHaveAttributeAsync("aria-label", "Main menu");

        var file = Component("file-trigger");
        await Expect(file).ToHaveAttributeAsync("role", "menuitem");
        await Expect(file).ToHaveAttributeAsync("aria-haspopup", "menu");

        // One Tab stop for the whole bar.
        await Expect(bar.Locator("[role=menuitem][tabindex='0']")).ToHaveCountAsync(1);
        await Expect(file).ToHaveAttributeAsync("tabindex", "0");
        await Expect(Component("tools-trigger")).ToBeDisabledAsync();
    }

    [Fact]
    public async Task Clicking_a_title_opens_its_menu_and_an_item_runs_and_closes()
    {
        await GotoComponentAsync(Route);

        await Component("file-trigger").ClickAsync();
        await Expect(Component("file-panel")).ToBeVisibleAsync();

        await Component("file-save").ClickAsync();
        await Expect(Page.GetByTestId("bar-value")).ToHaveTextAsync("Save");
        await Expect(Component("file-panel")).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Only_one_menu_is_open_and_a_click_outside_closes_it()
    {
        await GotoComponentAsync(Route);

        await Component("file-trigger").ClickAsync();
        await Component("edit-trigger").ClickAsync();
        await Expect(Component("edit-panel")).ToBeVisibleAsync();
        await Expect(Component("file-panel")).ToHaveCountAsync(0);

        await Component("bar-scrim").ClickAsync(new() { Position = new() { X = 5, Y = 5 } });
        await Expect(Component("edit-panel")).ToHaveCountAsync(0);
        await Expect(Component("bar-scrim")).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task With_a_menu_open_the_pointer_switches_menus()
    {
        await GotoComponentAsync(Route);

        // Nothing open: hovering a title opens nothing.
        await Component("edit-trigger").HoverAsync();
        await Expect(Component("edit-panel")).ToHaveCountAsync(0);

        await Component("file-trigger").ClickAsync();
        await Component("view-trigger").HoverAsync();
        await Expect(Component("view-panel")).ToBeVisibleAsync();
        await Expect(Component("file-panel")).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task HoverSwitch_off_leaves_each_menu_to_its_click()
    {
        await GotoComponentAsync(Route);

        await Component("click-file-trigger").ClickAsync();
        await Component("click-edit-trigger").HoverAsync();
        await Expect(Component("click-file-panel")).ToBeVisibleAsync();
        await Expect(Component("click-edit-panel")).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Left_and_right_move_between_titles_skipping_disabled_and_wrapping()
    {
        await GotoComponentAsync(Route);

        await Component("file-trigger").FocusAsync();
        await Page.Keyboard.PressAsync("ArrowRight");
        await Expect(Component("edit-trigger")).ToBeFocusedAsync();
        await Expect(Component("edit-trigger")).ToHaveAttributeAsync("tabindex", "0");
        await Expect(Component("file-trigger")).ToHaveAttributeAsync("tabindex", "-1");

        // Tools is disabled, so View goes straight to Help; then it wraps to File.
        await Page.Keyboard.PressAsync("ArrowRight");
        await Expect(Component("view-trigger")).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("ArrowRight");
        await Expect(Component("help-trigger")).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("ArrowRight");
        await Expect(Component("file-trigger")).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("ArrowLeft");
        await Expect(Component("help-trigger")).ToBeFocusedAsync();
    }

    [Fact]
    public async Task An_open_menu_travels_with_the_arrows_and_escape_returns_to_its_title()
    {
        await GotoComponentAsync(Route);

        await Component("file-trigger").FocusAsync();
        await Page.Keyboard.PressAsync("ArrowDown");
        await Expect(Component("file-new")).ToBeFocusedAsync();

        await Page.Keyboard.PressAsync("ArrowRight");
        await Expect(Component("edit-panel")).ToBeVisibleAsync();
        await Expect(Component("file-panel")).ToHaveCountAsync(0);
        await Expect(Component("edit-undo")).ToBeFocusedAsync();

        await Page.Keyboard.PressAsync("Escape");
        await Expect(Component("edit-panel")).ToHaveCountAsync(0);
        await Expect(Component("edit-trigger")).ToBeFocusedAsync();
    }

    private const string Transparent = "rgba(0, 0, 0, 0)";

    private Task<string> StyleAsync(ILocator element, string property) =>
        element.EvaluateAsync<string>($"el => getComputedStyle(el).{property}");

    [Fact]
    public async Task Text_blends_in_while_the_other_variants_draw_a_surface()
    {
        await GotoComponentAsync(Route);

        // Text, the default: no border, no background, no shadow.
        var text = Component("variant-text");
        Assert.Equal("0px", await StyleAsync(text, "borderTopWidth"));
        Assert.Equal(Transparent, await StyleAsync(text, "backgroundColor"));
        Assert.Equal("none", await StyleAsync(text, "boxShadow"));

        Assert.Equal("1px", await StyleAsync(Component("variant-outlined"), "borderTopWidth"));
        Assert.NotEqual(Transparent, await StyleAsync(Component("variant-filled"), "backgroundColor"));
        Assert.NotEqual("none", await StyleAsync(Component("variant-elevated"), "boxShadow"));
    }

    [Fact]
    public async Task Align_places_the_titles_across_the_full_width()
    {
        await GotoComponentAsync(Route);

        async Task<(double BarLeft, double BarRight, double FirstLeft, double LastRight)> MeasureAsync(string testId)
        {
            var bar = (await Component(testId).BoundingBoxAsync())!;
            var titles = Component(testId).Locator(".veto-menu__trigger");
            var first = (await titles.First.BoundingBoxAsync())!;
            var last = (await titles.Last.BoundingBoxAsync())!;
            return (bar.X, bar.X + bar.Width, first.X, last.X + last.Width);
        }

        var start = await MeasureAsync("align-start");
        var center = await MeasureAsync("align-center");
        var end = await MeasureAsync("align-end");
        var stretch = await MeasureAsync("align-stretch");

        // Start hugs its titles; the others take the row's full width.
        Assert.True(center.BarRight - center.BarLeft > start.BarRight - start.BarLeft + 100);

        // Centre leaves equal room either side; End pushes the titles to the right edge.
        Assert.Equal(center.FirstLeft - center.BarLeft, center.BarRight - center.LastRight, 2.0);
        Assert.True(end.FirstLeft - end.BarLeft > 100);
        Assert.True(end.BarRight - end.LastRight < 12);

        // Stretch shares the width: the titles fill the bar edge to edge.
        Assert.True(stretch.FirstLeft - stretch.BarLeft < 12);
        Assert.True(stretch.BarRight - stretch.LastRight < 12);
    }

    [Fact]
    public async Task Plain_titles_drop_the_shade_behind_an_open_title()
    {
        await GotoComponentAsync(Route);

        var plain = Component("plain").Locator(".veto-menu__trigger").First;
        await plain.ClickAsync();
        await Expect(Component("plain").Locator(".veto-menu__panel")).ToBeVisibleAsync();
        await Expect(plain).ToHaveCSSAsync("background-color", Transparent);

        // The default keeps it.
        await Page.Keyboard.PressAsync("Escape");
        var shaded = Component("variant-text").Locator(".veto-menu__trigger").First;
        await shaded.ClickAsync();
        await Expect(Component("variant-text").Locator(".veto-menu__panel")).ToBeVisibleAsync();
        // The shade fades in, so poll rather than read it the instant the menu opens.
        await Expect(shaded).Not.ToHaveCSSAsync("background-color", Transparent);
    }

    [Fact]
    public async Task A_spacer_splits_the_bar_and_the_keyboard_crosses_it ()
    {
        await GotoComponentAsync(Route);

        var bar = (await Component("split").BoundingBoxAsync())!;
        var view = (await Component("split-view-trigger").BoundingBoxAsync())!;
        var help = (await Component("split-help-trigger").BoundingBoxAsync())!;
        var about = (await Component("split-about-trigger").BoundingBoxAsync())!;

        // Help and About sit at the far end, well clear of View.
        Assert.True(bar.X + bar.Width - (about.X + about.Width) < 12);
        Assert.True(help.X - (view.X + view.Width) > 100);
        await Expect(Component("split-spacer")).ToHaveAttributeAsync("role", "none");

        // The spacer is not a stop: Right from View lands on Help.
        await Component("split-view-trigger").FocusAsync();
        await Page.Keyboard.PressAsync("ArrowRight");
        await Expect(Component("split-help-trigger")).ToBeFocusedAsync();

        // Without the spacer the bar is one group again.
        await Page.GetByTestId("split-toggle").ClickAsync();
        await Expect(Component("split-spacer")).ToHaveCountAsync(0);
        view = (await Component("split-view-trigger").BoundingBoxAsync())!;
        help = (await Component("split-help-trigger").BoundingBoxAsync())!;
        Assert.True(help.X - (view.X + view.Width) < 12);
    }
}