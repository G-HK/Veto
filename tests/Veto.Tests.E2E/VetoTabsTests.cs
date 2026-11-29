using Microsoft.Playwright;
using Veto.Tests.E2E.Infrastructure;
using Xunit;

namespace Veto.Tests.E2E;

/// <summary>End-to-end specs for <c>VetoTabs</c>, driven against /docs/components/tabs.</summary>
public class VetoTabsTests ( BlazorAppFixture app ) : VetoPageTest(app)
{
    private const string Route = "docs/components/tabs";

    [Fact]
    public async Task Tabs_and_panels_carry_the_aria_tabs_pattern ()
    {
        await GotoComponentAsync(Route);

        var list = Component("basic-list");
        await Expect(list).ToHaveAttributeAsync("role", "tablist");
        await Expect(list).ToHaveAttributeAsync("aria-label", "Account settings");
        await Expect(list).ToHaveAttributeAsync("aria-orientation", "horizontal");

        var profile = Component("basic-tab-Profile");
        await Expect(profile).ToHaveAttributeAsync("role", "tab");
        await Expect(profile).ToHaveAttributeAsync("aria-selected", "true");
        await Expect(Component("basic-tab-Notifications")).ToHaveAttributeAsync("aria-selected", "false");

        // One Tab stop for the whole list: the open tab.
        await Expect(list.Locator("[role=tab][tabindex='0']")).ToHaveCountAsync(1);

        var panel = Component("basic-panel-Profile");
        await Expect(panel).ToHaveAttributeAsync("role", "tabpanel");
        Assert.Equal(await panel.GetAttributeAsync("id"), await profile.GetAttributeAsync("aria-controls"));
        Assert.Equal(await profile.GetAttributeAsync("id"), await panel.GetAttributeAsync("aria-labelledby"));
    }

    [Fact]
    public async Task Clicking_a_tab_opens_it_and_reports_its_key ()
    {
        await GotoComponentAsync(Route);

        await Component("basic-tab-Notifications").ClickAsync();
        await Expect(Component("basic-tab-Notifications")).ToHaveAttributeAsync("aria-selected", "true");
        await Expect(Component("basic-panel-Notifications")).ToBeVisibleAsync();
        await Expect(Component("basic-panel-Profile")).ToBeHiddenAsync();
        await Expect(Page.GetByTestId("basic-value")).ToHaveTextAsync("Notifications");

        // A disabled tab cannot be opened.
        await Expect(Component("basic-tab-Billing")).ToBeDisabledAsync();
    }

    [Fact]
    public async Task Setting_ActiveKey_from_outside_opens_that_tab ()
    {
        await GotoComponentAsync(Route);

        await Page.GetByTestId("basic-set-security").ClickAsync();
        await Expect(Component("basic-tab-Security")).ToHaveAttributeAsync("aria-selected", "true");
        await Expect(Component("basic-panel-Security")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Arrow_keys_move_between_tabs_skipping_disabled_and_wrapping ()
    {
        await GotoComponentAsync(Route);

        await Component("basic-tab-Profile").FocusAsync();
        await Page.Keyboard.PressAsync("ArrowRight");
        await Expect(Component("basic-tab-Notifications")).ToBeFocusedAsync();
        await Expect(Component("basic-tab-Notifications")).ToHaveAttributeAsync("aria-selected", "true");

        // Billing is disabled, so the next stop is Security; then it wraps to the first.
        await Page.Keyboard.PressAsync("ArrowRight");
        await Expect(Component("basic-tab-Security")).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("ArrowRight");
        await Expect(Component("basic-tab-Profile")).ToBeFocusedAsync();

        await Page.Keyboard.PressAsync("ArrowLeft");
        await Expect(Component("basic-tab-Security")).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("Home");
        await Expect(Component("basic-tab-Profile")).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("End");
        await Expect(Component("basic-tab-Security")).ToBeFocusedAsync();
        await Expect(Page.GetByTestId("basic-value")).ToHaveTextAsync("Security");
    }

    [Fact]
    public async Task Vertical_tabs_use_up_and_down ()
    {
        await GotoComponentAsync(Route);

        await Expect(Component("vertical-list")).ToHaveAttributeAsync("aria-orientation", "vertical");
        await Component("vertical-tab-General").FocusAsync();
        await Page.Keyboard.PressAsync("ArrowDown");
        await Expect(Component("vertical-tab-Members")).ToBeFocusedAsync();
        await Expect(Component("vertical-tab-Members")).ToHaveAttributeAsync("aria-selected", "true");

        // Left and Right do nothing in a vertical list.
        await Page.Keyboard.PressAsync("ArrowRight");
        await Expect(Component("vertical-tab-Members")).ToBeFocusedAsync();
    }

    [Fact]
    public async Task Manual_activation_moves_focus_and_opens_on_enter ()
    {
        await GotoComponentAsync(Route);

        await Component("manual-tab-Daily").FocusAsync();
        await Page.Keyboard.PressAsync("ArrowRight");
        await Expect(Component("manual-tab-Weekly")).ToBeFocusedAsync();
        await Expect(Component("manual-tab-Daily")).ToHaveAttributeAsync("aria-selected", "true");

        await Page.Keyboard.PressAsync("Enter");
        await Expect(Component("manual-tab-Weekly")).ToHaveAttributeAsync("aria-selected", "true");
        await Expect(Component("manual-panel-Weekly")).ToBeVisibleAsync();
    }

    [Theory]
    [InlineData("lazy", true)]
    [InlineData("active", false)]
    [InlineData("eager", true)]
    public async Task Panel_rendering_decides_what_survives_switching_away ( string rendering, bool keeps )
    {
        await GotoComponentAsync(Route);

        // Eager has the second panel before it is ever opened; the others do not.
        await Expect(Component($"panels-{rendering}-panel-Preview")).ToHaveCountAsync(rendering == "eager" ? 1 : 0);

        await Page.GetByTestId($"panels-{rendering}-input").FillAsync("half a sentence");
        await Component($"panels-{rendering}-tab-Preview").ClickAsync();
        await Expect(Component($"panels-{rendering}-panel-Preview")).ToBeVisibleAsync();
        await Expect(Component($"panels-{rendering}-panel-Draft")).ToHaveCountAsync(keeps ? 1 : 0);

        await Component($"panels-{rendering}-tab-Draft").ClickAsync();
        await Expect(Page.GetByTestId($"panels-{rendering}-input")).ToHaveValueAsync(keeps ? "half a sentence" : "");
    }

    [Fact]
    public async Task A_failed_submit_puts_each_tabs_error_count_on_its_header ()
    {
        await GotoComponentAsync(Route);

        await Expect(Component("form-badge-Account")).ToHaveCountAsync(0);

        // The Address tab was never opened, but its fields are counted all the same.
        await Page.GetByTestId("form-submit").ClickAsync();
        await Expect(Component("form-badge-Account")).ToHaveTextAsync("2");
        await Expect(Component("form-badge-Address")).ToHaveTextAsync("2");

        // The badge is part of the tab's accessible name.
        await Expect(Component("form-tab-Account")).ToHaveAccessibleNameAsync("Account 2");

        await Input("form-name").FillAsync("Ada Lovelace");
        await Input("form-email").FillAsync("ada@example.com");

        // Commit the field first: the messages under it vanish on blur, and the button moves up
        // under a pointer that is mid-click.
        await Input("form-email").BlurAsync();
        await Page.GetByTestId("form-submit").ClickAsync();
        await Expect(Component("form-badge-Account")).ToHaveCountAsync(0);
        await Expect(Component("form-badge-Address")).ToHaveTextAsync("2");
    }

    [Fact]
    public async Task A_dot_is_announced_and_a_custom_header_replaces_the_title ()
    {
        await GotoComponentAsync(Route);

        await Expect(Component("form-dot-Updates")).ToBeVisibleAsync();
        await Expect(Component("form-tab-Updates")).ToHaveAccessibleNameAsync("Updates new messages");

        // HeaderContent stands in for the title; the tab keeps its role and keys.
        var owner = Component("form-tab-owner");
        await Expect(owner.GetByTestId("form-owner-header")).ToContainTextAsync("Ada Lovelace");
        await Expect(owner).ToHaveAttributeAsync("role", "tab");
        await owner.ClickAsync();
        await Expect(Component("form-panel-owner")).ToBeVisibleAsync();
    }

    [Theory]
    [InlineData("underlined")]
    [InlineData("filled")]
    [InlineData("soft")]
    [InlineData("outlined")]
    public async Task Each_variant_sets_its_modifier ( string variant )
    {
        await GotoComponentAsync(Route);

        await Expect(Component($"variant-{variant}")).ToHaveClassAsync(new System.Text.RegularExpressions.Regex($@"\bveto-tabs--{variant}\b"));
        await Component($"variant-{variant}-tab-Activity").ClickAsync();
        await Expect(Component($"variant-{variant}-tab-Activity")).ToHaveClassAsync(new System.Text.RegularExpressions.Regex(@"\bveto-tabs__tab--active\b"));
    }
}
