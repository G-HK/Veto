using Microsoft.Playwright;
using Veto.Tests.E2E.Infrastructure;
using Xunit;

namespace Veto.Tests.E2E;

/// <summary>End-to-end specs for <c>VetoAppBarMenu</c>, driven against /docs/components/app-bar-menu.</summary>
public class VetoAppBarMenuTests ( BlazorAppFixture app ) : VetoPageTest(app)
{
    private const string Route = "docs/components/app-bar-menu";

    [Fact]
    public async Task The_bar_carries_the_menubar_pattern ()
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
    public async Task Clicking_a_title_opens_its_menu_and_an_item_runs_and_closes ()
    {
        await GotoComponentAsync(Route);

        await Component("file-trigger").ClickAsync();
        await Expect(Component("file-panel")).ToBeVisibleAsync();

        await Component("file-save").ClickAsync();
        await Expect(Page.GetByTestId("bar-value")).ToHaveTextAsync("Save");
        await Expect(Component("file-panel")).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Only_one_menu_is_open_and_a_click_outside_closes_it ()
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
    public async Task With_a_menu_open_the_pointer_switches_menus ()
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
    public async Task HoverSwitch_off_leaves_each_menu_to_its_click ()
    {
        await GotoComponentAsync(Route);

        await Component("click-file-trigger").ClickAsync();
        await Component("click-edit-trigger").HoverAsync();
        await Expect(Component("click-file-panel")).ToBeVisibleAsync();
        await Expect(Component("click-edit-panel")).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Left_and_right_move_between_titles_skipping_disabled_and_wrapping ()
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
    public async Task An_open_menu_travels_with_the_arrows_and_escape_returns_to_its_title ()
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
}
