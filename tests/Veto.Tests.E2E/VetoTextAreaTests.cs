using Microsoft.Playwright;
using Veto.Tests.E2E.Infrastructure;
using Xunit;

namespace Veto.Tests.E2E;

/// <summary>End-to-end specs for <c>VetoTextArea</c>, driven against /docs/components/text-area.</summary>
public class VetoTextAreaTests ( BlazorAppFixture app ) : VetoPageTest(app)
{
    private const string Route = "docs/components/text-area";

    private ILocator Area ( string testId ) => Component(testId).Locator("textarea");

    private Task<double> HeightAsync ( string testId )
        => Area(testId).EvaluateAsync<double>("el => el.getBoundingClientRect().height");

    [Fact]
    public async Task Renders_a_labelled_textarea ()
    {
        await GotoComponentAsync(Route);

        var id = await Area("autogrow").GetAttributeAsync("id");
        await Expect(Component("autogrow").Locator("label")).ToHaveAttributeAsync("for", id!);
        await Expect(Area("autogrow")).ToHaveAttributeAsync("placeholder", "Tell us about the project");
    }

    [Fact]
    public async Task Grows_with_its_content_and_stops_at_max_rows ()
    {
        await GotoComponentAsync(Route);
        var start = await HeightAsync("autogrow");

        await Area("autogrow").FillAsync("one\ntwo\nthree\nfour");
        var grown = await HeightAsync("autogrow");
        Assert.True(grown > start + 10, $"Four lines should be taller than two: {grown} vs {start}.");

        await Area("autogrow").FillAsync(string.Join("\n", Enumerable.Range(1, 20)));
        var capped = await HeightAsync("autogrow");
        var scrolls = await Area("autogrow").EvaluateAsync<bool>("el => el.scrollHeight > el.clientHeight");
        Assert.True(capped < grown * 2, $"Twenty lines should stop at MaxRows (6): {capped} vs {grown} for four.");
        Assert.True(scrolls, "Past MaxRows the textarea should scroll.");

        await Area("autogrow").FillAsync("");
        Assert.Equal(start, await HeightAsync("autogrow"), 0);
    }

    [Fact]
    public async Task Counts_characters_with_and_without_a_maximum ()
    {
        await GotoComponentAsync(Route);

        await Expect(Page.GetByTestId("limited-counter")).ToHaveTextAsync("25 / 160");
        await Area("limited").FillAsync("Hello");
        await Expect(Page.GetByTestId("limited-counter")).ToHaveTextAsync("5 / 160");
        await Expect(Area("limited")).ToHaveAttributeAsync("maxlength", "160");

        await Expect(Page.GetByTestId("counted-counter")).ToHaveTextAsync("0");
        await Area("counted").PressSequentiallyAsync("abc");
        await Expect(Page.GetByTestId("counted-counter")).ToHaveTextAsync("3");
    }

    [Fact]
    public async Task Binds_its_value_as_the_user_types ()
    {
        await GotoComponentAsync(Route);

        await Area("autogrow").PressSequentiallyAsync("Veto");
        await Expect(Page.GetByTestId("autogrow-value")).ToHaveTextAsync("4 characters");
    }

    [Fact]
    public async Task Resize_sets_the_drag_handle_and_auto_grow_removes_it ()
    {
        await GotoComponentAsync(Route);

        Assert.Equal("both", await Area("fixed").EvaluateAsync<string>("el => getComputedStyle(el).resize"));
        Assert.Equal("none", await Area("no-resize").EvaluateAsync<string>("el => getComputedStyle(el).resize"));
        Assert.Equal("none", await Area("autogrow").EvaluateAsync<string>("el => getComputedStyle(el).resize"));
        await Expect(Area("fixed")).ToHaveAttributeAsync("rows", "3");
    }

    [Fact]
    public async Task Copy_puts_the_text_on_the_clipboard_and_confirms ()
    {
        await Context.GrantPermissionsAsync(["clipboard-read", "clipboard-write"]);
        await GotoComponentAsync(Route);

        var copy = Page.GetByTestId("snippet-copy");
        await Expect(copy).ToHaveAccessibleNameAsync("Copy to clipboard");
        await copy.ClickAsync();

        await Expect(copy).ToHaveAccessibleNameAsync("Copied");
        var clipboard = await Page.EvaluateAsync<string>("() => navigator.clipboard.readText()");
        Assert.StartsWith("Veto 2.0.1", clipboard);
        // Windows' clipboard stores line breaks as CRLF; the text is otherwise the field's own.
        Assert.Equal(await Area("snippet").InputValueAsync(), clipboard.Replace("\r\n", "\n"));

        // The confirmation is brief.
        await Expect(copy).ToHaveAccessibleNameAsync("Copy to clipboard", new() { Timeout = 4000 });
    }

    [Fact]
    public async Task Collapse_folds_the_field_and_expand_restores_it ()
    {
        await GotoComponentAsync(Route);

        var toggle = Page.GetByTestId("snippet-toggle");
        var open = await HeightAsync("snippet");
        await Expect(toggle).ToHaveAttributeAsync("aria-expanded", "true");
        await Expect(toggle).ToHaveAttributeAsync("aria-controls", (await Area("snippet").GetAttributeAsync("id"))!);

        await toggle.ClickAsync();
        await Page.WaitForTimeoutAsync(400); // past the 250ms slide
        await Expect(toggle).ToHaveAttributeAsync("aria-expanded", "false");
        await Expect(toggle).ToHaveAccessibleNameAsync("Expand");
        await Expect(Page.GetByTestId("snippet-collapsed")).ToHaveTextAsync("Collapsed");

        var folded = await HeightAsync("snippet");
        Assert.True(folded < open - 20, $"Collapsed to two rows should be shorter: {folded} vs {open}.");
        Assert.True(await Area("snippet").EvaluateAsync<bool>("el => el.scrollHeight > el.clientHeight"), "Collapsed text should scroll.");

        await toggle.ClickAsync();
        await Page.WaitForTimeoutAsync(400);
        await Expect(Page.GetByTestId("snippet-collapsed")).ToHaveTextAsync("Expanded");
        Assert.Equal(open, await HeightAsync("snippet"), 0);
    }

    [Fact]
    public async Task The_buttons_sit_top_right_by_default_and_top_left_on_request ()
    {
        await GotoComponentAsync(Route);

        async Task<(double Left, double Right, double Buttons)> Measure ( string testId )
        {
            var field = (await Area(testId).BoundingBoxAsync())!;
            var copy = (await Page.GetByTestId($"{testId}-copy").BoundingBoxAsync())!;
            return (copy.X - field.X, field.X + field.Width - (copy.X + copy.Width), copy.Y - field.Y);
        }

        var end = await Measure("snippet");
        Assert.True(end.Right < end.Left, $"Default: the buttons hug the right edge ({end.Right} from right, {end.Left} from left).");
        Assert.True(end.Buttons < 12, $"Top corner: {end.Buttons}px from the top.");

        var start = await Measure("snippet-start");
        Assert.True(start.Left < start.Right, $"TopStart: the buttons hug the left edge ({start.Left} from left, {start.Right} from right).");

        // The text keeps clear of them: padding on the buttons' side.
        var padStart = await Area("snippet-start").EvaluateAsync<double>("el => parseFloat(getComputedStyle(el).paddingLeft)");
        var padEnd = await Area("snippet").EvaluateAsync<double>("el => parseFloat(getComputedStyle(el).paddingRight)");
        Assert.True(padStart > 40 && padEnd > 40, $"Padding beside the buttons: {padStart} / {padEnd}.");
    }

    [Fact]
    public async Task Collapsing_slides_rather_than_jumping ()
    {
        await GotoComponentAsync(Route);
        var open = await HeightAsync("snippet");

        await Page.GetByTestId("snippet-toggle").ClickAsync();

        // Part-way through the 250ms slide the field is between its two heights.
        await Page.WaitForTimeoutAsync(60);
        var midway = await HeightAsync("snippet");
        await Page.WaitForTimeoutAsync(400);
        var folded = await HeightAsync("snippet");

        Assert.True(midway < open - 1 && midway > folded + 1, $"Mid-slide height should be between {folded} and {open}, was {midway}.");

        // Once it ends the inline styles are gone and the stylesheet holds the collapsed height.
        Assert.Equal("", await Area("snippet").EvaluateAsync<string>("el => el.style.height"));
    }

    [Fact]
    public async Task Hover_reveal_shows_the_buttons_on_hover_and_focus ()
    {
        await GotoComponentAsync(Route);

        var actions = Component("snippet-hover").Locator(".veto-textbox__actions");
        async Task<double> OpacityAsync () => await actions.EvaluateAsync<double>("el => +getComputedStyle(el).opacity");

        await Page.Mouse.MoveAsync(1, 1);
        await Expect(actions).ToHaveCSSAsync("opacity", "0");

        await Area("snippet-hover").HoverAsync();
        await Expect(actions).ToHaveCSSAsync("opacity", "1");

        await Page.Mouse.MoveAsync(1, 1);
        await Expect(actions).ToHaveCSSAsync("opacity", "0");

        // Keyboard focus reveals them too.
        await Area("snippet-hover").FocusAsync();
        await Expect(actions).ToHaveCSSAsync("opacity", "1");
        Assert.Equal(1, await OpacityAsync());

        // The always-visible default is unaffected.
        await Expect(Component("snippet").Locator(".veto-textbox__actions")).ToHaveCSSAsync("opacity", "1");
    }

    [Fact]
    public async Task Border_can_be_removed_or_restyled_and_background_changed ()
    {
        await GotoComponentAsync(Route);

        Task<string> Css ( string testId, string property )
            => Area(testId).EvaluateAsync<string>($"el => getComputedStyle(el)['{property}']");

        // Borderless: the border is transparent even when focused, and the focus ring remains.
        Assert.Equal("rgba(0, 0, 0, 0)", await Css("borderless", "borderTopColor"));
        await Area("borderless").FocusAsync();
        Assert.Equal("rgba(0, 0, 0, 0)", await Css("borderless", "borderTopColor"));
        Assert.NotEqual("none", await Css("borderless", "boxShadow"));

        // Restyled border, compared with the token it was given rather than a literal colour.
        Assert.Equal("dashed", await Css("dashed", "borderTopStyle"));
        Assert.Equal("2px", await Css("dashed", "borderTopWidth"));
        var primary = await Page.EvaluateAsync<string>(
            "() => { const p = document.createElement('i'); p.style.color = 'var(--veto-color-primary)'; document.body.append(p); const c = getComputedStyle(p).color; p.remove(); return c; }");
        Assert.Equal(primary, await Css("dashed", "borderTopColor"));
        Assert.Equal("dotted", await Css("dotted", "borderTopStyle"));

        // Background differs from the default field's.
        Assert.NotEqual(await Css("dotted", "backgroundColor"), await Css("tinted", "backgroundColor"));
    }

    [Fact]
    public async Task Validates_inside_an_edit_form ()
    {
        await GotoComponentAsync(Route);

        await Page.GetByTestId("feedback-submit").ClickAsync();
        await Expect(Area("feedback")).ToHaveAttributeAsync("aria-invalid", "true");
        await Expect(Component("feedback").GetByRole(AriaRole.Alert)).ToHaveTextAsync("Please write something.");

        await Area("feedback").FillAsync("This library is great.");
        await Area("feedback").BlurAsync();
        await Page.GetByTestId("feedback-submit").ClickAsync();
        await Expect(Page.GetByTestId("feedback-sent")).ToBeVisibleAsync();
    }
}
