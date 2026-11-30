using Microsoft.Playwright;
using Veto.Tests.E2E.Infrastructure;
using Xunit;

namespace Veto.Tests.E2E;

/// <summary>End-to-end specs for <c>VetoSelect</c>, driven against /docs/components/select.</summary>
public class VetoSelectTests ( BlazorAppFixture app ) : VetoPageTest(app)
{
    private const string Route = "docs/components/select";

    private ILocator Combo ( string testId ) => Component(testId).GetByRole(AriaRole.Combobox);

    private ILocator List ( string testId ) => Page.GetByTestId($"{testId}-list");

    private ILocator ActiveOption ( string testId ) => List(testId).Locator(".veto-select-panel__option--active");

    [Fact]
    public async Task Is_a_labelled_combobox_that_opens_a_listbox ()
    {
        await GotoComponentAsync(Route);

        var combo = Combo("country");
        await Expect(combo).ToHaveAccessibleNameAsync("Country");
        await Expect(combo).ToHaveAttributeAsync("aria-expanded", "false");
        await Expect(combo).ToHaveTextAsync("Belgium");

        await combo.ClickAsync();
        await Expect(combo).ToHaveAttributeAsync("aria-expanded", "true");
        await Expect(List("country")).ToHaveAttributeAsync("role", "listbox");
        await Expect(List("country").GetByRole(AriaRole.Option)).ToHaveCountAsync(15);

        // The chosen option is selected and highlighted, and the combobox points at it.
        var selected = List("country").GetByRole(AriaRole.Option, new() { Name = "Belgium" });
        await Expect(selected).ToHaveAttributeAsync("aria-selected", "true");
        Assert.Equal(await selected.GetAttributeAsync("id"), await combo.GetAttributeAsync("aria-activedescendant"));
    }

    [Fact]
    public async Task Clicking_an_option_picks_it_and_closes ()
    {
        await GotoComponentAsync(Route);

        await Combo("country").ClickAsync();
        await List("country").GetByRole(AriaRole.Option, new() { Name = "France" }).ClickAsync();

        await Expect(Page.GetByTestId("country-value")).ToHaveTextAsync("France");
        await Expect(List("country")).ToHaveCountAsync(0);
        await Expect(Combo("country")).ToBeFocusedAsync();
    }

    [Fact]
    public async Task Keyboard_opens_moves_skips_disabled_and_picks ()
    {
        await GotoComponentAsync(Route);

        await Combo("country").FocusAsync();
        await Page.Keyboard.PressAsync("ArrowDown");
        await Expect(ActiveOption("country")).ToHaveTextAsync("Belgium");

        await Page.Keyboard.PressAsync("ArrowDown");
        await Page.Keyboard.PressAsync("ArrowDown");
        await Expect(ActiveOption("country")).ToHaveTextAsync("Croatia");

        // Denmark is disabled, so the next step lands on Estonia.
        await Page.Keyboard.PressAsync("ArrowDown");
        await Expect(ActiveOption("country")).ToHaveTextAsync("Estonia");

        await Page.Keyboard.PressAsync("End");
        await Expect(ActiveOption("country")).ToHaveTextAsync("Sweden");

        await Page.Keyboard.PressAsync("Enter");
        await Expect(Page.GetByTestId("country-value")).ToHaveTextAsync("Sweden");
        await Expect(Combo("country")).ToHaveAttributeAsync("aria-expanded", "false");
    }

    [Fact]
    public async Task Typing_letters_jumps_to_a_matching_option ()
    {
        await GotoComponentAsync(Route);

        await Combo("country").FocusAsync();
        await Page.Keyboard.PressAsync("g");
        await Expect(ActiveOption("country")).ToHaveTextAsync("Germany");

        // Again within half a second: the next match for "g".
        await Page.Keyboard.PressAsync("g");
        await Expect(ActiveOption("country")).ToHaveTextAsync("Greece");

        await Page.Keyboard.PressAsync("Escape");
        await Expect(Combo("country")).ToHaveAttributeAsync("aria-expanded", "false");
        await Expect(Page.GetByTestId("country-value")).ToHaveTextAsync("Belgium");
    }

    [Fact]
    public async Task Clicking_outside_closes_without_picking ()
    {
        await GotoComponentAsync(Route);

        await Combo("country").ClickAsync();
        await Expect(List("country")).ToBeVisibleAsync();

        await Page.Mouse.ClickAsync(5, 5);
        await Expect(List("country")).ToHaveCountAsync(0);
        await Expect(Page.GetByTestId("country-value")).ToHaveTextAsync("Belgium");
    }

    [Fact]
    public async Task Clear_empties_the_value ()
    {
        await GotoComponentAsync(Route);

        await Page.GetByTestId("country-clear").ClickAsync();
        await Expect(Page.GetByTestId("country-value")).ToHaveTextAsync("none");
        await Expect(Combo("country")).ToHaveTextAsync("Choose a country");
        await Expect(Page.GetByTestId("country-clear")).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Search_filters_and_enter_picks_the_first_match ()
    {
        await GotoComponentAsync(Route);

        var search = Combo("search");
        await search.PressSequentiallyAsync("america");
        await Expect(List("search").GetByRole(AriaRole.Option)).ToHaveCountAsync(3);
        await Expect(ActiveOption("search")).ToHaveTextAsync("America/New_York");

        await Page.Keyboard.PressAsync("ArrowDown");
        await Page.Keyboard.PressAsync("Enter");
        await Expect(Page.GetByTestId("search-value")).ToHaveTextAsync("America/Chicago");
        await Expect(search).ToHaveValueAsync("America/Chicago");

        await search.FillAsync("zzz");
        await Expect(List("search")).ToContainTextAsync("No matches");
    }

    [Fact]
    public async Task Binds_objects_with_templates ()
    {
        await GotoComponentAsync(Route);

        await Combo("person").ClickAsync();
        await List("person").GetByRole(AriaRole.Option, new() { Name = "Grace Hopper Compilers" }).ClickAsync();

        await Expect(Page.GetByTestId("person-value")).ToHaveTextAsync("Grace Hopper");
        await Expect(Combo("person")).ToHaveTextAsync("Grace Hopper · Compilers");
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
    public async Task Disabled_and_read_only_never_open ()
    {
        await GotoComponentAsync(Route);

        await Component("disabled").Locator(".veto-select-field").ClickAsync(new() { Force = true });
        await Expect(Combo("disabled")).ToHaveAttributeAsync("aria-expanded", "false");
        await Expect(Combo("disabled")).ToHaveAttributeAsync("tabindex", "-1");

        await Combo("readonly").ClickAsync();
        await Expect(Combo("readonly")).ToHaveAttributeAsync("aria-expanded", "false");
        await Page.Keyboard.PressAsync("ArrowDown");
        await Expect(Combo("readonly")).ToHaveAttributeAsync("aria-expanded", "false");
    }

    [Fact]
    public async Task Validates_inside_an_edit_form ()
    {
        await GotoComponentAsync(Route);

        await Page.GetByTestId("priority-submit").ClickAsync();
        await Expect(Combo("priority")).ToHaveAttributeAsync("aria-invalid", "true");
        await Expect(Component("priority").GetByRole(AriaRole.Alert)).ToHaveTextAsync("Choose a priority.");

        await Combo("priority").ClickAsync();
        await List("priority").GetByRole(AriaRole.Option, new() { Name = "High" }).ClickAsync();
        await Page.GetByTestId("priority-submit").ClickAsync();
        await Expect(Page.GetByTestId("priority-saved")).ToBeVisibleAsync();
    }
}
