using Microsoft.Playwright;
using Veto.Tests.E2E.Infrastructure;
using Xunit;

namespace Veto.Tests.E2E;

/// <summary>End-to-end specs for <c>VetoMultiSelect</c>, driven against /docs/components/multi-select.</summary>
public class VetoMultiSelectTests ( BlazorAppFixture app ) : VetoPageTest(app)
{
    private const string Route = "docs/components/multi-select";

    private ILocator Combo ( string testId ) => Component(testId).GetByRole(AriaRole.Combobox);

    private ILocator List ( string testId ) => Page.GetByTestId($"{testId}-list");

    private ILocator Option ( string testId, string name )
        => List(testId).GetByRole(AriaRole.Option, new() { Name = name, Exact = true });

    [Fact]
    public async Task Is_a_multiselectable_listbox_that_stays_open_while_toggling ()
    {
        await GotoComponentAsync(Route);

        await Combo("tags").ClickAsync();
        await Expect(List("tags")).ToHaveAttributeAsync("aria-multiselectable", "true");
        await Expect(Option("tags", "Bug")).ToHaveAttributeAsync("aria-selected", "true");

        await Option("tags", "Docs").ClickAsync();
        await Option("tags", "Security").ClickAsync();
        await Expect(Page.GetByTestId("tags-value")).ToHaveTextAsync("Bug, Docs, Security");
        await Expect(List("tags")).ToBeVisibleAsync();

        await Option("tags", "Bug").ClickAsync();
        await Expect(Page.GetByTestId("tags-value")).ToHaveTextAsync("Docs, Security");
        await Expect(Page.GetByTestId("tags-chip")).ToHaveCountAsync(2);
    }

    [Fact]
    public async Task Keyboard_toggles_selects_all_and_backspace_removes_the_last ()
    {
        await GotoComponentAsync(Route);

        await Combo("tags").FocusAsync();
        await Page.Keyboard.PressAsync("ArrowDown");
        await Page.Keyboard.PressAsync("ArrowDown");
        await Page.Keyboard.PressAsync("Enter");
        await Expect(Page.GetByTestId("tags-value")).ToHaveTextAsync("Bug, Feature");

        await Page.Keyboard.PressAsync("Control+a");
        await Expect(Page.GetByTestId("tags-value")).ToHaveTextAsync("Bug, Feature, Docs, Performance, Security, Design");

        await Page.Keyboard.PressAsync("Escape");
        await Page.Keyboard.PressAsync("Backspace");
        await Expect(Page.GetByTestId("tags-value")).ToHaveTextAsync("Bug, Feature, Docs, Performance, Security");
    }

    [Fact]
    public async Task Chip_remove_and_clear ()
    {
        await GotoComponentAsync(Route);

        await Component("tags").GetByRole(AriaRole.Button, new() { Name = "Remove Bug" }).ClickAsync();
        await Expect(Page.GetByTestId("tags-value")).ToHaveTextAsync("none");

        await Combo("tags").ClickAsync();
        await Option("tags", "Design").ClickAsync();
        await Page.GetByTestId("tags-clear").ClickAsync();
        await Expect(Page.GetByTestId("tags-value")).ToHaveTextAsync("none");
    }

    [Fact]
    public async Task Select_all_row_is_tri_state_and_toggles ()
    {
        await GotoComponentAsync(Route);

        await Combo("tags").ClickAsync();
        var all = Page.GetByTestId("tags-all");
        await Expect(all).ToHaveAttributeAsync("aria-pressed", "mixed");

        await all.ClickAsync();
        await Expect(all).ToHaveAttributeAsync("aria-pressed", "true");
        await Expect(Page.GetByTestId("tags-chip")).ToHaveCountAsync(6);

        await all.ClickAsync();
        await Expect(Page.GetByTestId("tags-value")).ToHaveTextAsync("none");
    }

    [Fact]
    public async Task Search_filters_and_max_selected_disables_the_rest ()
    {
        await GotoComponentAsync(Route);

        await Combo("langs").PressSequentiallyAsync("script");
        await Expect(List("langs").GetByRole(AriaRole.Option)).ToHaveCountAsync(2);
        await Page.Keyboard.PressAsync("Enter");
        await Expect(Page.GetByTestId("langs-value")).ToHaveTextAsync("TypeScript");

        // The pick clears the search, so the whole list is back.
        await Expect(Combo("langs")).ToHaveValueAsync("");
        await Option("langs", "Rust").ClickAsync();
        await Option("langs", "Go").ClickAsync();
        await Expect(Page.GetByTestId("langs-value")).ToHaveTextAsync("TypeScript, Rust, Go");

        await Expect(Option("langs", "Python")).ToHaveAttributeAsync("aria-disabled", "true");
        // Forced: Playwright will not click an aria-disabled option, and the point is that it does nothing.
        await Option("langs", "Python").ClickAsync(new() { Force = true });
        await Expect(Page.GetByTestId("langs-value")).ToHaveTextAsync("TypeScript, Rust, Go");

        // MaxChips 2: the third collapses into +1.
        await Expect(Page.GetByTestId("langs-chip")).ToHaveCountAsync(2);
        await Expect(Page.GetByTestId("langs-more")).ToHaveTextAsync("+1");
    }

    [Fact]
    public async Task Binds_objects ()
    {
        await GotoComponentAsync(Route);

        await Combo("people").ClickAsync();
        await List("people").GetByRole(AriaRole.Option, new() { Name = "Alan Turing Research" }).ClickAsync();
        await Expect(Page.GetByTestId("people-chip")).ToHaveTextAsync("Alan Turing");
    }

    [Fact]
    public async Task Border_can_be_removed_or_restyled_and_background_changed ()
    {
        await GotoComponentAsync(Route);

        Task<string> Css ( string testId, string property )
            => Component(testId).Locator(".veto-select-field").EvaluateAsync<string>($"el => getComputedStyle(el)['{property}']");

        Assert.Equal("rgba(0, 0, 0, 0)", await Css("borderless", "borderTopColor"));
        await Combo("borderless").FocusAsync();
        Assert.Equal("rgba(0, 0, 0, 0)", await Css("borderless", "borderTopColor"));
        Assert.NotEqual("none", await Css("borderless", "boxShadow"));

        var primary = await Page.EvaluateAsync<string>("() => { const p = document.createElement('i'); p.style.color = 'var(--veto-color-primary)'; document.body.append(p); const c = getComputedStyle(p).color; p.remove(); return c; }");
        Assert.Equal("dashed", await Css("dashed", "borderTopStyle"));
        Assert.Equal("2px", await Css("dashed", "borderTopWidth"));
        Assert.Equal(primary, await Css("dashed", "borderTopColor"));

        Assert.NotEqual(await Css("dashed", "backgroundColor"), await Css("tinted", "backgroundColor"));
    }

    [Fact]
    public async Task Validates_inside_an_edit_form ()
    {
        await GotoComponentAsync(Route);

        await Page.GetByTestId("days-submit").ClickAsync();
        await Expect(Combo("days")).ToHaveAttributeAsync("aria-invalid", "true");
        await Expect(Component("days").GetByRole(AriaRole.Alert)).ToHaveTextAsync("Pick at least one day.");

        await Combo("days").ClickAsync();
        await Option("days", "Friday").ClickAsync();
        await Page.Keyboard.PressAsync("Escape");
        await Page.GetByTestId("days-submit").ClickAsync();
        await Expect(Page.GetByTestId("days-saved")).ToBeVisibleAsync();
    }

    // The "Options as children" demo: Toppings (toppings) written as VetoSelectOption children -
    // Cheese, Basil (with a row of its own), Truffle behind an @if, Anchovies disabled, Olives.

    [Fact]
    public async Task Options_written_as_children_toggle_and_chip_by_their_text ()
    {
        await GotoComponentAsync(Route);

        await Expect(Page.GetByTestId("toppings-chip")).ToHaveCountAsync(1);
        await Expect(Page.GetByTestId("toppings-chip")).ToContainTextAsync("Cheese");

        await Combo("toppings").ClickAsync();
        await Option("toppings", "Olives").ClickAsync();

        await Expect(Page.GetByTestId("toppings-value")).ToHaveTextAsync("cheese, olives");
        await Expect(Page.GetByTestId("toppings-chip").Nth(1)).ToContainTextAsync("Olives");
    }

    [Fact]
    public async Task A_child_option_behind_an_if_takes_its_place_in_the_list ()
    {
        await GotoComponentAsync(Route);

        await Page.GetByTestId("opt-truffle").ClickAsync();
        await Combo("toppings").ClickAsync();

        // Third, where it is written - not last, where it registered.
        await Expect(List("toppings").GetByRole(AriaRole.Option))
            .ToHaveTextAsync([new Regex("Cheese"), new Regex("Basil"), new Regex("Truffle"), new Regex("Anchovies"), new Regex("Olives")]);
    }

    [Fact]
    public async Task A_disabled_child_option_cannot_be_picked ()
    {
        await GotoComponentAsync(Route);

        await Combo("toppings").ClickAsync();
        await Expect(Option("toppings", "Anchovies")).ToHaveAttributeAsync("aria-disabled", "true");

        await Option("toppings", "Anchovies").ClickAsync(new() { Force = true });
        await Expect(Page.GetByTestId("toppings-value")).ToHaveTextAsync("cheese");
    }

    [Fact]
    public async Task A_child_option_draws_its_own_row_and_its_chip_shows_its_text ()
    {
        await GotoComponentAsync(Route);

        await Combo("toppings").ClickAsync();
        await Expect(Page.GetByTestId("toppings-tag")).ToHaveTextAsync("fresh");

        await Page.GetByTestId("toppings-tag").ClickAsync();
        await Expect(Page.GetByTestId("toppings-value")).ToHaveTextAsync("cheese, basil");
        await Expect(Page.GetByTestId("toppings-chip").Nth(1)).ToContainTextAsync("Basil");
        await Expect(Page.GetByTestId("toppings-chip").Nth(1)).Not.ToContainTextAsync("fresh");
    }
}
