using Veto.Tests.E2E.Infrastructure;
using Xunit;

namespace Veto.Tests.E2E;

/// <summary>End-to-end specs for <c>VetoAspectRatio</c>, driven against /docs/components/aspect-ratio.</summary>
public class VetoAspectRatioTests(BlazorAppFixture app) : VetoPageTest(app)
{
    private const string Route = "docs/components/aspect-ratio";

    private Task<double> RatioAsync(string testId) =>
        Component(testId).EvaluateAsync<double>("el => { const r = el.getBoundingClientRect(); return r.width / r.height; }");

    [Theory]
    [InlineData("wide", 16d / 9)]
    [InlineData("classic", 4d / 3)]
    [InlineData("square", 1d)]
    public async Task The_box_holds_its_ratio(string testId, double expected)
    {
        await GotoComponentAsync(Route);

        Assert.Equal(expected, await RatioAsync(testId), 2);
    }

    [Fact]
    public async Task The_ratio_holds_as_the_width_changes()
    {
        await Page.SetViewportSizeAsync(1400, 900);
        await GotoComponentAsync(Route);
        var wideWidth = await Component("wide").EvaluateAsync<double>("el => el.getBoundingClientRect().width");

        await Page.SetViewportSizeAsync(420, 900);
        var narrowWidth = await Component("wide").EvaluateAsync<double>("el => el.getBoundingClientRect().width");

        Assert.NotEqual(wideWidth, narrowWidth, 0);
        Assert.Equal(16d / 9, await RatioAsync("wide"), 2);
    }

    [Fact]
    public async Task Content_taller_than_the_box_does_not_stretch_it()
    {
        await GotoComponentAsync(Route);

        Assert.Equal(3d, await RatioAsync("overflow"), 2);

        // The caption is layered over the box, inside its bounds.
        var box = await Component("overflow").BoundingBoxAsync();
        var caption = await Page.GetByTestId("overflow-caption").BoundingBoxAsync();
        Assert.NotNull(box);
        Assert.NotNull(caption);
        Assert.True(caption!.Y + caption.Height <= box!.Y + box.Height + 1, "The caption should sit inside the box.");
        // A plain consumer class overrides the stretch: the caption keeps its own height.
        Assert.True(caption.Height < box.Height / 2, $"The caption should not be stretched: {caption.Height} of {box.Height}.");
    }

    [Theory]
    [InlineData("fit-cover", "cover")]
    [InlineData("fit-contain", "contain")]
    [InlineData("fit-fill", "fill")]
    public async Task Media_fills_the_box_with_the_chosen_fit(string testId, string objectFit)
    {
        await GotoComponentAsync(Route);

        var image = Component(testId).Locator("img");
        Assert.Equal(objectFit, await image.EvaluateAsync<string>("el => getComputedStyle(el).objectFit"));

        var box = await Component(testId).BoundingBoxAsync();
        var img = await image.BoundingBoxAsync();
        Assert.Equal(box!.Width, img!.Width, 0);
        Assert.Equal(box.Height, img.Height, 0);
    }
}