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
    public async Task The_list_is_never_clipped_or_covered_by_its_container ()
    {
        await GotoComponentAsync(Route);

        // The worst container: it clips, and it is a stacking context of its own. Only the top layer escapes both.
        await Component("country").EvaluateAsync("e => e.closest('.demo-block').style.cssText = 'overflow: hidden; transform: translateZ(0)'");
        await Combo("country").ClickAsync();
        await Expect(List("country")).ToBeVisibleAsync();

        // The last visible option is hit by a click at its own centre, not by whatever is under the list.
        var hit = await List("country").EvaluateAsync<bool>(@"l => {
            const b = l.getBoundingClientRect();
            return l.contains(document.elementFromPoint(b.left + b.width / 2, b.bottom - 8));
        }");
        Assert.True(hit);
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
    public async Task Keyed_select_shows_the_preset_key_as_its_car_with_the_custom_text ()
    {
        await GotoComponentAsync(Route);

        // The bound value is the key 2; the field finds that car and shows ValueText, not ItemText.
        await Expect(Page.GetByTestId("car-value")).ToHaveTextAsync("2");
        await Expect(Combo("car")).ToHaveTextAsync("Toyota Corolla · 1.8 Hybrid · 140 hp");

        await Combo("car").ClickAsync();
        var toyota = List("car").GetByRole(AriaRole.Option, new() { Name = "Toyota Corolla" });
        await Expect(toyota).ToHaveAttributeAsync("aria-selected", "true");
    }

    [Fact]
    public async Task Keyed_select_writes_the_picked_cars_key ()
    {
        await GotoComponentAsync(Route);

        await Combo("car").ClickAsync();
        await List("car").GetByRole(AriaRole.Option, new() { Name = "BMW 320d" }).ClickAsync();

        await Expect(Page.GetByTestId("car-value")).ToHaveTextAsync("3");
        await Expect(Combo("car")).ToHaveTextAsync("BMW 320d · 2.0 Diesel · 190 hp");

        await Component("car").GetByRole(AriaRole.Button, new() { Name = "Clear" }).ClickAsync();
        await Expect(Page.GetByTestId("car-value")).ToHaveTextAsync("none");
        await Expect(Combo("car")).ToHaveTextAsync("Choose a car");
    }

    [Fact]
    public async Task Keyed_select_disabled_cars_cannot_be_picked_or_highlighted ()
    {
        await GotoComponentAsync(Route);

        await Combo("car").ClickAsync();
        var ford = List("car").GetByRole(AriaRole.Option, new() { Name = "Ford Focus RS" });
        await Expect(ford).ToHaveAttributeAsync("aria-disabled", "true");

        // A click on a discontinued car changes nothing, and the list stays open.
        await ford.ClickAsync(new() { Force = true });
        await Expect(Page.GetByTestId("car-value")).ToHaveTextAsync("2");
        await Expect(Combo("car")).ToHaveAttributeAsync("aria-expanded", "true");

        // From the Toyota, two steps down skip the Ford and land on the Tesla.
        await Expect(ActiveOption("car")).ToContainTextAsync("Toyota Corolla");
        await Page.Keyboard.PressAsync("ArrowDown");
        await Page.Keyboard.PressAsync("ArrowDown");
        await Expect(ActiveOption("car")).ToContainTextAsync("Tesla Model 3");

        await Page.Keyboard.PressAsync("Enter");
        await Expect(Page.GetByTestId("car-value")).ToHaveTextAsync("5");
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

    // The "Options as children" demo: a Priority select (level) written as VetoSelectOption
    // children - Low, Normal, High (with a row of its own), Urgent behind an @if, Someday disabled.

    [Fact]
    public async Task Options_written_as_children_list_and_pick_by_their_text ()
    {
        await GotoComponentAsync(Route);

        await Expect(Combo("level")).ToHaveTextAsync("Normal");

        await Combo("level").ClickAsync();
        await Expect(List("level").GetByRole(AriaRole.Option))
            .ToHaveTextAsync([new Regex("^Low$"), new Regex("^Normal$"), new Regex("High"), new Regex("^Someday$")]);

        await List("level").GetByRole(AriaRole.Option, new() { Name = "Low", Exact = true }).ClickAsync();
        await Expect(Page.GetByTestId("level-value")).ToHaveTextAsync("low");
        await Expect(Combo("level")).ToHaveTextAsync("Low");
    }

    [Fact]
    public async Task A_child_option_behind_an_if_takes_its_place_in_the_list ()
    {
        await GotoComponentAsync(Route);

        await Page.GetByTestId("opt-urgent").ClickAsync();
        await Combo("level").ClickAsync();

        // Fourth, where it is written - not last, where it registered.
        await Expect(List("level").GetByRole(AriaRole.Option))
            .ToHaveTextAsync([new Regex("^Low$"), new Regex("^Normal$"), new Regex("High"), new Regex("^Urgent$"), new Regex("^Someday$")]);

        await List("level").GetByRole(AriaRole.Option, new() { Name = "Urgent" }).ClickAsync();
        await Expect(Page.GetByTestId("level-value")).ToHaveTextAsync("urgent");

        await Page.GetByTestId("opt-urgent").ClickAsync();
        await Combo("level").ClickAsync();
        await Expect(List("level").GetByRole(AriaRole.Option)).ToHaveCountAsync(4);
    }

    [Fact]
    public async Task A_disabled_child_option_is_skipped_and_cannot_be_picked ()
    {
        await GotoComponentAsync(Route);

        // Type-ahead reads the option's Text; End skips the disabled last option.
        await Combo("level").FocusAsync();
        await Page.Keyboard.PressAsync("h");
        await Expect(ActiveOption("level")).ToContainTextAsync("High");

        await Page.Keyboard.PressAsync("End");
        await Expect(ActiveOption("level")).ToContainTextAsync("High");

        var someday = List("level").GetByRole(AriaRole.Option, new() { Name = "Someday" });
        await Expect(someday).ToHaveAttributeAsync("aria-disabled", "true");
        await someday.ClickAsync(new() { Force = true });   // Playwright will not click an aria-disabled option
        await Expect(Page.GetByTestId("level-value")).ToHaveTextAsync("normal");
    }

    [Fact]
    public async Task A_child_option_draws_its_own_row_and_the_field_shows_its_text ()
    {
        await GotoComponentAsync(Route);

        await Combo("level").ClickAsync();
        await Expect(Page.GetByTestId("level-tag")).ToHaveTextAsync("recommended");
        await Expect(List("level").Locator(".select-demo__tag")).ToHaveCountAsync(1);

        await Page.GetByTestId("level-tag").ClickAsync();
        await Expect(Page.GetByTestId("level-value")).ToHaveTextAsync("high");
        await Expect(Combo("level")).ToHaveTextAsync("High");
    }

    [Fact]
    public async Task A_child_options_text_is_in_the_prerendered_field ()
    {
        // The HTML the server sends, before WebAssembly starts: options register while the select
        // renders, so the field only shows "Normal" rather than "normal" if it redraws there and then.
        var response = await Page.APIRequest.GetAsync($"{App.BaseUrl}/{Route}");
        var html = await response.TextAsync();

        Assert.Matches(new Regex("""data-testid="level"[\s\S]*?veto-select__value[^>]*>\s*Normal\s*<"""), html);
    }
}
