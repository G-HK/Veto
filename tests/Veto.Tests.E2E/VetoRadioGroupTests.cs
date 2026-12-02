using Microsoft.Playwright;
using Veto.Tests.E2E.Infrastructure;
using Xunit;

namespace Veto.Tests.E2E;

/// <summary>End-to-end specs for <c>VetoRadioGroup</c>, driven against /docs/components/radio-group.</summary>
public class VetoRadioGroupTests ( BlazorAppFixture app ) : VetoPageTest(app)
{
    private const string Route = "docs/components/radio-group";

    private ILocator Radio ( string testId ) => Page.GetByTestId($"{testId}-input");

    [Fact]
    public async Task Is_a_named_radiogroup_of_native_radios ()
    {
        await GotoComponentAsync(Route);

        var group = Component("plan");
        await Expect(group).ToHaveAttributeAsync("role", "radiogroup");
        await Expect(group).ToHaveAccessibleNameAsync("Plan");
        await Expect(group.GetByRole(AriaRole.Radio)).ToHaveCountAsync(4);

        // One shared name is what makes the browser treat them as a group.
        var names = await group.Locator("input[type=radio]").EvaluateAllAsync<string[]>("els => [...new Set(els.map(e => e.name))]");
        Assert.Single(names);

        await Expect(Radio("plan-pro")).ToBeCheckedAsync();
        await Expect(Radio("plan-enterprise")).ToBeDisabledAsync();
    }

    [Fact]
    public async Task Multiple_is_a_named_group_of_check_boxes_bound_to_a_list ()
    {
        await GotoComponentAsync(Route);

        var group = Component("toppings");
        await Expect(group).ToHaveAttributeAsync("role", "group");
        await Expect(group).ToHaveAccessibleNameAsync("Toppings (up to 3)");
        await Expect(group.GetByRole(AriaRole.Checkbox)).ToHaveCountAsync(6);
        await Expect(group.GetByRole(AriaRole.Radio)).ToHaveCountAsync(0);

        // Several stay chosen together, in the order they were picked; a second click unchecks.
        var value = Page.GetByTestId("toppings-value");
        await Expect(value).ToHaveTextAsync("Olives");
        await group.GetByRole(AriaRole.Checkbox, new() { Name = "Peppers" }).CheckAsync();
        await group.GetByRole(AriaRole.Checkbox, new() { Name = "Mushrooms" }).CheckAsync();
        await Expect(value).ToHaveTextAsync("Olives, Peppers, Mushrooms");

        await group.GetByRole(AriaRole.Checkbox, new() { Name = "Olives" }).UncheckAsync();
        await Expect(value).ToHaveTextAsync("Peppers, Mushrooms");

        // Space toggles the focused box, as on any check box.
        await group.GetByRole(AriaRole.Checkbox, new() { Name = "Peppers" }).FocusAsync();
        await Page.Keyboard.PressAsync("Space");
        await Expect(value).ToHaveTextAsync("Mushrooms");
    }

    [Fact]
    public async Task Multiple_disables_the_rest_at_MaxSelected_and_skips_disabled_options ()
    {
        await GotoComponentAsync(Route);

        var group = Component("toppings");
        await Expect(group.GetByRole(AriaRole.Checkbox, new() { Name = "Anchovies" })).ToBeDisabledAsync();

        // Olives is preset; two more reach the limit of three.
        await group.GetByRole(AriaRole.Checkbox, new() { Name = "Peppers" }).CheckAsync();
        await group.GetByRole(AriaRole.Checkbox, new() { Name = "Onions" }).CheckAsync();
        await Expect(group.GetByRole(AriaRole.Checkbox, new() { Name = "Mushrooms" })).ToBeDisabledAsync();
        await Expect(group.GetByRole(AriaRole.Checkbox, new() { Name = "Pineapple" })).ToBeDisabledAsync();
        await Expect(group.GetByRole(AriaRole.Checkbox, new() { Name = "Onions" })).ToBeEnabledAsync();

        // Unchecking one frees the rest again.
        await group.GetByRole(AriaRole.Checkbox, new() { Name = "Onions" }).UncheckAsync();
        await Expect(group.GetByRole(AriaRole.Checkbox, new() { Name = "Mushrooms" })).ToBeEnabledAsync();
        await Expect(Page.GetByTestId("toppings-value")).ToHaveTextAsync("Olives, Peppers");
    }

    [Fact]
    public async Task Multiple_validates_the_bound_list_in_a_form ()
    {
        await GotoComponentAsync(Route);

        var group = Component("topics");
        await Page.GetByTestId("topics-submit").ClickAsync();
        await Expect(group.GetByRole(AriaRole.Alert)).ToHaveTextAsync("Pick at least one.");
        await Expect(group).ToHaveAttributeAsync("aria-invalid", "true");
        await Expect(Page.GetByTestId("topics-sent")).ToHaveCountAsync(0);

        // Choosing one clears the error at once; then the form submits.
        await Radio("topics-releases").CheckAsync();
        await Expect(group.GetByRole(AriaRole.Alert)).ToHaveCountAsync(0);
        await Page.GetByTestId("topics-submit").ClickAsync();
        await Expect(Page.GetByTestId("topics-sent")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Clicking_an_option_or_its_label_selects_it ()
    {
        await GotoComponentAsync(Route);

        await Radio("plan-team").ClickAsync();
        await Expect(Page.GetByTestId("plan-value")).ToHaveTextAsync("Team");
        await Expect(Radio("plan-pro")).Not.ToBeCheckedAsync();

        await Component("plan-free").GetByText("Free").ClickAsync();
        await Expect(Page.GetByTestId("plan-value")).ToHaveTextAsync("Free");
        await Expect(Radio("plan-free")).ToBeCheckedAsync();
    }

    [Fact]
    public async Task Arrow_keys_move_the_selection_and_skip_disabled_options ()
    {
        await GotoComponentAsync(Route);

        await Radio("plan-pro").FocusAsync();
        await Page.Keyboard.PressAsync("ArrowDown");
        await Expect(Page.GetByTestId("plan-value")).ToHaveTextAsync("Team");

        // Enterprise is disabled, so the next step wraps to Free.
        await Page.Keyboard.PressAsync("ArrowDown");
        await Expect(Page.GetByTestId("plan-value")).ToHaveTextAsync("Free");
    }

    [Fact]
    public async Task Items_generate_labelled_options_in_a_row ()
    {
        await GotoComponentAsync(Route);

        var group = Component("size");
        await Expect(group.GetByRole(AriaRole.Radio)).ToHaveCountAsync(5);
        await Expect(group.GetByRole(AriaRole.Radio, new() { Name = "XXL" })).ToBeDisabledAsync();

        await group.GetByRole(AriaRole.Radio, new() { Name = "XL", Exact = true }).CheckAsync();
        await Expect(Page.GetByTestId("size-value")).ToHaveTextAsync("xl");

        var direction = await group.Locator(".veto-radio-group__options").EvaluateAsync<string>("el => getComputedStyle(el).flexDirection");
        Assert.Equal("row", direction);
    }

    [Fact]
    public async Task Border_can_be_removed_or_restyled_and_background_changed ()
    {
        await GotoComponentAsync(Route);

        Task<string> Css ( string testId, string property )
            => Component(testId).Locator("input[value]:not(:checked), input:not(:checked)").First.EvaluateAsync<string>($"el => getComputedStyle(el)['{property}']");

        Assert.Equal("rgba(0, 0, 0, 0)", await Css("borderless", "borderTopColor"));

        var primary = await Page.EvaluateAsync<string>("() => { const p = document.createElement('i'); p.style.color = 'var(--veto-color-primary)'; document.body.append(p); const c = getComputedStyle(p).color; p.remove(); return c; }");
        Assert.Equal("dashed", await Css("dashed", "borderTopStyle"));
        Assert.Equal("2px", await Css("dashed", "borderTopWidth"));
        Assert.Equal(primary, await Css("dashed", "borderTopColor"));

        Assert.NotEqual(await Css("dashed", "backgroundColor"), await Css("tinted", "backgroundColor"));
    }

    [Fact]
    public async Task Read_only_keeps_its_value ()
    {
        await GotoComponentAsync(Route);

        var group = Component("readonly");
        await Expect(group).ToHaveAttributeAsync("aria-readonly", "true");
        await group.GetByRole(AriaRole.Radio, new() { Name = "Yes" }).ClickAsync();
        await Expect(group.GetByRole(AriaRole.Radio, new() { Name = "No" })).ToBeCheckedAsync();

        await Expect(Component("disabled").GetByRole(AriaRole.Radio, new() { Name = "Yes" })).ToBeDisabledAsync();
    }

    [Fact]
    public async Task Validates_inside_an_edit_form ()
    {
        await GotoComponentAsync(Route);

        await Page.GetByTestId("contact-submit").ClickAsync();
        await Expect(Component("contact")).ToHaveAttributeAsync("aria-invalid", "true");
        await Expect(Component("contact").GetByRole(AriaRole.Alert)).ToHaveTextAsync("Pick one.");

        await Radio("contact-phone").ClickAsync();
        await Page.GetByTestId("contact-submit").ClickAsync();
        await Expect(Page.GetByTestId("contact-sent")).ToBeVisibleAsync();
    }
}
