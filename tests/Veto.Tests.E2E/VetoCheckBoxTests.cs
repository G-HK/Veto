using Microsoft.Playwright;
using Veto.Tests.E2E.Infrastructure;
using Xunit;

namespace Veto.Tests.E2E;

/// <summary>End-to-end specs for <c>VetoCheckBox</c>, driven against /docs/components/check-box.</summary>
public class VetoCheckBoxTests ( BlazorAppFixture app ) : VetoPageTest(app)
{
    private const string Route = "docs/components/check-box";

    private ILocator Box ( string testId ) => Component(testId).Locator("button.veto-checkbox__button");

    [Fact]
    public async Task Renders_as_a_checkbox_with_a_label_bound_to_the_control ()
    {
        await GotoComponentAsync(Route);

        var id = await Box("basic").GetAttributeAsync("id");
        await Expect(Box("basic")).ToHaveAttributeAsync("role", "checkbox");
        await Expect(Box("basic")).ToHaveAttributeAsync("aria-checked", "true");
        await Expect(Component("basic").Locator("label")).ToHaveAttributeAsync("for", id!);
        await Expect(Box("basic")).ToHaveAccessibleNameAsync("Remember me");
    }

    [Fact]
    public async Task Clicking_the_box_or_its_label_toggles_the_bound_value ()
    {
        await GotoComponentAsync(Route);

        await Box("basic").ClickAsync();
        await Expect(Page.GetByTestId("basic-value")).ToHaveTextAsync("False");
        await Expect(Component("basic")).ToHaveAttributeAsync("data-state", "off");

        await Component("basic").Locator("label").ClickAsync();
        await Expect(Page.GetByTestId("basic-value")).ToHaveTextAsync("True");
    }

    [Fact]
    public async Task Space_toggles_it_from_the_keyboard ()
    {
        await GotoComponentAsync(Route);

        await Box("basic").FocusAsync();
        await Page.Keyboard.PressAsync("Space");
        await Expect(Box("basic")).ToHaveAttributeAsync("aria-checked", "false");
    }

    [Fact]
    public async Task Three_state_cycles_and_reports_mixed ()
    {
        await GotoComponentAsync(Route);

        // Starts indeterminate (null): aria-checked="mixed".
        await Expect(Box("tri")).ToHaveAttributeAsync("aria-checked", "mixed");
        await Expect(Page.GetByTestId("tri-state")).ToHaveTextAsync("Indeterminate");

        await Box("tri").ClickAsync();
        await Expect(Box("tri")).ToHaveAttributeAsync("aria-checked", "false");
        await Box("tri").ClickAsync();
        await Expect(Box("tri")).ToHaveAttributeAsync("aria-checked", "true");
        await Box("tri").ClickAsync();
        await Expect(Box("tri")).ToHaveAttributeAsync("aria-checked", "mixed");
    }

    [Fact]
    public async Task Order_changes_the_cycle_like_the_switch ()
    {
        await GotoComponentAsync(Route);

        // OffIndeterminateOn from null goes to on.
        await Box("tri-middle").ClickAsync();
        await Expect(Page.GetByTestId("tri-middle-state")).ToHaveTextAsync("Include");
        await Box("tri-middle").ClickAsync();
        await Expect(Page.GetByTestId("tri-middle-state")).ToHaveTextAsync("Exclude");
        await Box("tri-middle").ClickAsync();
        await Expect(Page.GetByTestId("tri-middle-state")).ToHaveTextAsync("Any");
    }

    [Fact]
    public async Task Select_all_goes_indeterminate_and_checks_every_child ()
    {
        await GotoComponentAsync(Route);

        await Expect(Box("all")).ToHaveAttributeAsync("aria-checked", "mixed");

        await Box("all").ClickAsync();
        foreach (var topping in new[] { "Cheese", "Olives", "Basil" })
        {
            await Expect(Box($"topping-{topping}")).ToHaveAttributeAsync("aria-checked", "true");
        }
        await Expect(Box("all")).ToHaveAttributeAsync("aria-checked", "true");

        await Box("topping-Olives").ClickAsync();
        await Expect(Box("all")).ToHaveAttributeAsync("aria-checked", "mixed");
    }

    [Fact]
    public async Task Border_can_be_removed_or_restyled_and_background_changed ()
    {
        await GotoComponentAsync(Route);

        Task<string> Css ( string testId, string property )
            => Component(testId).Locator(".veto-checkbox__box").First.EvaluateAsync<string>($"el => getComputedStyle(el)['{property}']");

        Assert.Equal("rgba(0, 0, 0, 0)", await Css("borderless", "borderTopColor"));

        var primary = await Page.EvaluateAsync<string>("() => { const p = document.createElement('i'); p.style.color = 'var(--veto-color-primary)'; document.body.append(p); const c = getComputedStyle(p).color; p.remove(); return c; }");
        Assert.Equal("dashed", await Css("dashed", "borderTopStyle"));
        Assert.Equal("2px", await Css("dashed", "borderTopWidth"));
        Assert.Equal(primary, await Css("dashed", "borderTopColor"));

        Assert.NotEqual(await Css("dashed", "backgroundColor"), await Css("tinted", "backgroundColor"));
    }

    [Fact]
    public async Task Disabled_and_read_only_do_not_change ()
    {
        await GotoComponentAsync(Route);

        await Expect(Box("disabled")).ToBeDisabledAsync();

        await Box("readonly").ClickAsync();
        await Expect(Box("readonly")).ToHaveAttributeAsync("aria-checked", "true");
        await Expect(Box("readonly")).ToHaveAttributeAsync("aria-readonly", "true");
    }

    [Fact]
    public async Task Without_a_label_the_state_text_names_it ()
    {
        await GotoComponentAsync(Route);

        await Expect(Box("unlabelled")).ToHaveAccessibleNameAsync("Not selected");
    }

    [Fact]
    public async Task Validates_inside_an_edit_form ()
    {
        await GotoComponentAsync(Route);

        await Page.GetByTestId("terms-submit").ClickAsync();
        await Expect(Box("terms")).ToHaveAttributeAsync("aria-invalid", "true");
        await Expect(Component("terms").GetByRole(AriaRole.Alert)).ToHaveTextAsync("Please accept the terms.");

        await Box("terms").ClickAsync();
        await Page.GetByTestId("terms-submit").ClickAsync();
        await Expect(Page.GetByTestId("terms-accepted")).ToBeVisibleAsync();
    }
}
