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
