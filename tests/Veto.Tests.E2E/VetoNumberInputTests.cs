using Microsoft.Playwright;
using Veto.Tests.E2E.Infrastructure;
using Xunit;

namespace Veto.Tests.E2E;

/// <summary>End-to-end specs for <c>VetoNumberInput</c>, driven against /docs/components/number-input.</summary>
public class VetoNumberInputTests ( BlazorAppFixture app ) : VetoPageTest(app)
{
    private const string Route = "docs/components/number-input";

    private ILocator Spin ( string testId ) => Component(testId).GetByRole(AriaRole.Spinbutton);

    [Fact]
    public async Task Is_a_labelled_spinbutton_reporting_its_range ()
    {
        await GotoComponentAsync(Route);

        var spin = Spin("qty");
        await Expect(spin).ToHaveAccessibleNameAsync("Quantity");
        await Expect(spin).ToHaveAttributeAsync("aria-valuenow", "2");
        await Expect(spin).ToHaveAttributeAsync("aria-valuemin", "1");
        await Expect(spin).ToHaveAttributeAsync("aria-valuemax", "10");

        // The steppers are buttons, but not tab stops.
        await Expect(Page.GetByTestId("qty-increase")).ToHaveAttributeAsync("tabindex", "-1");
    }

    [Fact]
    public async Task Steppers_move_by_step_and_disable_at_the_ends ()
    {
        await GotoComponentAsync(Route);

        await Page.GetByTestId("qty-increase").ClickAsync();
        await Expect(Page.GetByTestId("qty-value")).ToHaveTextAsync("3");

        await Page.GetByTestId("qty-decrease").ClickAsync();
        await Page.GetByTestId("qty-decrease").ClickAsync();
        await Expect(Page.GetByTestId("qty-value")).ToHaveTextAsync("1");
        await Expect(Page.GetByTestId("qty-decrease")).ToBeDisabledAsync();
    }

    [Fact]
    public async Task Keyboard_steps_small_and_large_and_stops_at_max ()
    {
        await GotoComponentAsync(Route);

        await Spin("qty").FocusAsync();
        await Page.Keyboard.PressAsync("ArrowUp");
        await Expect(Page.GetByTestId("qty-value")).ToHaveTextAsync("3");

        await Page.Keyboard.PressAsync("PageUp");
        await Expect(Page.GetByTestId("qty-value")).ToHaveTextAsync("10");
        await Expect(Spin("qty")).ToHaveValueAsync("10");
        await Expect(Page.GetByTestId("qty-increase")).ToBeDisabledAsync();

        await Page.Keyboard.PressAsync("Shift+ArrowDown");
        await Expect(Page.GetByTestId("qty-value")).ToHaveTextAsync("1");
    }

    [Fact]
    public async Task A_typed_value_out_of_range_is_clamped_even_onto_the_current_value ()
    {
        await GotoComponentAsync(Route);

        await Spin("qty").FillAsync("99");
        await Spin("qty").PressAsync("Enter");
        await Expect(Page.GetByTestId("qty-value")).ToHaveTextAsync("10");
        await Expect(Spin("qty")).ToHaveValueAsync("10");

        // Clamped again onto the value it already has: the box must still be rewritten.
        await Spin("qty").FillAsync("500");
        await Spin("qty").PressAsync("Enter");
        await Expect(Spin("qty")).ToHaveValueAsync("10");
    }

    [Fact]
    public async Task Decimals_step_by_fractions_and_show_the_format ()
    {
        await GotoComponentAsync(Route);

        await Expect(Spin("price")).ToHaveValueAsync("12.50");
        await Page.GetByTestId("price-increase").ClickAsync();
        await Expect(Spin("price")).ToHaveValueAsync("13.00");
        await Expect(Page.GetByTestId("price-value")).ToHaveTextAsync("13.0");

        // Typed with its prefix, read back without it.
        await Spin("price").FillAsync("$7.25");
        await Spin("price").BlurAsync();
        await Expect(Page.GetByTestId("price-value")).ToHaveTextAsync("7.25");
    }

    [Fact]
    public async Task Snap_to_step_rounds_a_typed_value ()
    {
        await GotoComponentAsync(Route);

        await Spin("weight").FillAsync("70.26");
        await Spin("weight").PressAsync("Enter");
        await Expect(Spin("weight")).ToHaveValueAsync("70.3");
    }

    [Fact]
    public async Task Nullable_empties_to_null_and_without_clamp_rejects_out_of_range ()
    {
        await GotoComponentAsync(Route);

        await Spin("age").FillAsync("42");
        await Spin("age").BlurAsync();
        await Expect(Page.GetByTestId("age-value")).ToHaveTextAsync("42");

        await Spin("age").FillAsync("");
        await Spin("age").BlurAsync();
        await Expect(Page.GetByTestId("age-value")).ToHaveTextAsync("null");

        await Spin("age").FillAsync("200");
        await Spin("age").BlurAsync();
        await Expect(Spin("age")).ToHaveAttributeAsync("aria-invalid", "true");
        await Expect(Component("age").GetByRole(AriaRole.Alert)).ToContainTextAsync("between 0 and 130");
        await Expect(Page.GetByTestId("age-value")).ToHaveTextAsync("null");

        await Spin("age").FillAsync("abc");
        await Spin("age").BlurAsync();
        await Expect(Component("age").GetByRole(AriaRole.Alert)).ToContainTextAsync("must be a number");
    }

    [Fact]
    public async Task Border_can_be_removed_or_restyled_and_background_changed ()
    {
        await GotoComponentAsync(Route);

        Task<string> Css ( string testId, string part, string property )
            => Component(testId).Locator(part).First.EvaluateAsync<string>($"el => getComputedStyle(el)['{property}']");

        Assert.Equal("rgba(0, 0, 0, 0)", await Css("borderless", ".veto-number-input__box", "borderTopColor"));
        Assert.Equal("rgba(0, 0, 0, 0)", await Css("borderless", ".veto-number-input__stepper", "borderTopColor"));
        await Spin("borderless").FocusAsync();
        Assert.Equal("rgba(0, 0, 0, 0)", await Css("borderless", ".veto-number-input__box", "borderTopColor"));
        Assert.NotEqual("none", await Css("borderless", ".veto-number-input__box", "boxShadow"));

        var primary = await Page.EvaluateAsync<string>("() => { const p = document.createElement('i'); p.style.color = 'var(--veto-color-primary)'; document.body.append(p); const c = getComputedStyle(p).color; p.remove(); return c; }");
        Assert.Equal("dashed", await Css("dashed", ".veto-number-input__box", "borderTopStyle"));
        Assert.Equal("2px", await Css("dashed", ".veto-number-input__box", "borderTopWidth"));
        Assert.Equal(primary, await Css("dashed", ".veto-number-input__box", "borderTopColor"));
        Assert.Equal("dashed", await Css("dashed", ".veto-number-input__stepper", "borderTopStyle"));

        Assert.NotEqual(await Css("dashed", ".veto-number-input__box", "backgroundColor"), await Css("tinted", ".veto-number-input__box", "backgroundColor"));
    }

    [Fact]
    public async Task No_border_and_no_background_clears_the_whole_control_steppers_included ()
    {
        await GotoComponentAsync(Route);

        Task<string[]> All ( string testId, string part, string property )
            => Component(testId).Locator(part).EvaluateAllAsync<string[]>($"els => els.map(el => getComputedStyle(el)['{property}'])");

        const string clear = "rgba(0, 0, 0, 0)";

        // Split: the box and both stepper buttons, borders and backgrounds alike.
        Assert.All(await All("bare", ".veto-number-input__box, .veto-number-input__stepper", "backgroundColor"), c => Assert.Equal(clear, c));
        Assert.All(await All("bare", ".veto-number-input__box, .veto-number-input__stepper", "borderTopColor"), c => Assert.Equal(clear, c));

        // Stacked: the dividers between the field and its buttons go too.
        Assert.All(await All("bare-stacked", ".veto-number-input__box", "backgroundColor"), c => Assert.Equal(clear, c));
        Assert.All(await All("bare-stacked", ".veto-number-input__stack", "borderInlineStartColor"), c => Assert.Equal(clear, c));
        Assert.All(await All("bare-stacked", ".veto-number-input__stepper--decrease", "borderTopColor"), c => Assert.Equal(clear, c));

        // Focus still shows as a ring, so the bare field stays visible to the keyboard.
        await Spin("bare").FocusAsync();
        Assert.NotEqual("none", (await All("bare", ".veto-number-input__box", "boxShadow"))[0]);
    }

    [Fact]
    public async Task Disabled_and_read_only_cannot_step ()
    {
        await GotoComponentAsync(Route);

        await Expect(Spin("disabled")).ToBeDisabledAsync();
        await Expect(Page.GetByTestId("disabled-increase")).ToBeDisabledAsync();

        await Expect(Page.GetByTestId("readonly-increase")).ToBeDisabledAsync();
        await Spin("readonly").FocusAsync();
        await Page.Keyboard.PressAsync("ArrowUp");
        await Expect(Spin("readonly")).ToHaveValueAsync("5");
    }
}
