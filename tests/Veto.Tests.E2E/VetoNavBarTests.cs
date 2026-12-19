using Veto.Tests.E2E.Infrastructure;
using Xunit;

namespace Veto.Tests.E2E;

/// <summary>
/// End-to-end specs for VetoNavBar and section links, driven against /docs/components/nav-bar.
/// The demo feeds one list to a VetoNavBar (<c>bar</c>) and a VetoNavMenu (<c>drawer</c>).
/// </summary>
public class VetoNavBarTests(BlazorAppFixture app) : VetoPageTest(app)
{
    private const string Route = "docs/components/nav-bar";

    private Task ScrollToAsync(string section)
        => Component($"section-{section}").EvaluateAsync("el => el.scrollIntoView({ block: 'start' })");

    [Fact]
    public async Task Only_the_section_on_screen_is_marked_and_scrolling_moves_the_mark()
    {
        await Page.SetViewportSizeAsync(1400, 1000);
        await GotoComponentAsync(Route);

        // Above the sections, none is current - they used to all be, matched as "this page".
        foreach (var section in new[] { "services", "about", "contact" })
        {
            await Expect(Component($"bar-{section}")).Not.ToHaveAttributeAsync("aria-current", new Regex(".+"));
        }

        await Expect(Component("bar-overview")).ToHaveAttributeAsync("aria-current", "page");

        await ScrollToAsync("about");
        await Expect(Component("bar-about")).ToHaveAttributeAsync("aria-current", "true");
        await Expect(Component("drawer-about")).ToHaveAttributeAsync("aria-current", "true");
        await Expect(Component("bar-services")).Not.ToHaveAttributeAsync("aria-current", "true");

        await ScrollToAsync("services");
        await Expect(Component("bar-services")).ToHaveAttributeAsync("aria-current", "true");
        await Expect(Component("drawer-services")).ToHaveAttributeAsync("aria-current", "true");
        await Expect(Component("bar-about")).Not.ToHaveAttributeAsync("aria-current", "true");
        await Expect(Component("drawer-about")).Not.ToHaveAttributeAsync("aria-current", "true");
    }

    [Fact]
    public async Task Following_a_section_link_lands_on_it_and_marks_it()
    {
        await Page.SetViewportSizeAsync(1400, 1000);
        await GotoComponentAsync(Route);

        await Component("bar-contact").ClickAsync();

        await Expect(Page).ToHaveURLAsync(new Regex("#contact$"));
        await Expect(Component("bar-contact")).ToHaveAttributeAsync("aria-current", "true");
        await Expect(Component("bar-contact")).ToHaveClassAsync(new Regex(@"\bveto-nav-bar__link--active\b"));
    }

    [Fact]
    public async Task Below_the_breakpoint_the_links_fold_into_a_menu()
    {
        await Page.SetViewportSizeAsync(700, 900);
        await GotoComponentAsync(Route);

        await Expect(Component("bar-services")).Not.ToBeVisibleAsync();
        await Expect(Component("bar-menu-trigger")).ToBeVisibleAsync();
        await Expect(Component("bar-menu-trigger")).ToHaveAccessibleNameAsync("Menu");

        await Component("bar-menu-trigger").ClickAsync();

        // The same list: pages, sections and the group's children, current page marked.
        await Expect(Component("bar-menu-services")).ToHaveAttributeAsync("href", "/docs/components/nav-bar#services");
        await Expect(Component("bar-menu-overview")).ToHaveAttributeAsync("aria-current", "page");
        await Expect(Component("bar-menu-link")).ToHaveAttributeAsync("href", "/docs/components/link");

        await Page.SetViewportSizeAsync(1400, 900);
        await Expect(Component("bar-menu-trigger")).Not.ToBeVisibleAsync();
        await Expect(Component("bar-services")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task A_group_opens_as_a_dropdown()
    {
        await Page.SetViewportSizeAsync(1400, 1000);
        await GotoComponentAsync(Route);

        await Component("bar-more-trigger").ClickAsync();

        await Expect(Component("bar-breadcrumbs")).ToBeVisibleAsync();
        await Expect(Component("bar-breadcrumbs")).ToHaveAttributeAsync("href", "/docs/components/breadcrumbs");
    }

    [Fact]
    public async Task Smooth_scrolls_to_a_section_and_instant_jumps()
    {
        await Page.SetViewportSizeAsync(1400, 1000);
        await GotoComponentAsync(Route);

        // Smooth, the default: just after the click the section is still on its way up. Had
        // Blazor's own link handling run as well, it would already be there.
        await Component("bar-contact").ClickAsync();
        var top = await Component("section-contact").EvaluateAsync<double>("el => el.getBoundingClientRect().top");
        Assert.True(top > 400, $"Expected the smooth scroll to be under way, but the section's top was already at {top}px.");
        await Expect(Component("bar-contact")).ToHaveAttributeAsync("aria-current", "true");

        // Instant: there by the time the click returns.
        await Component("scroll-instant").ClickAsync();
        await Component("bar-services").ClickAsync();
        top = await Component("section-services").EvaluateAsync<double>("el => el.getBoundingClientRect().top");
        Assert.True(top < 300, $"Expected an instant jump, but the section's top was at {top}px.");
        await Expect(Page).ToHaveURLAsync(new Regex("#services$"));
    }

    [Fact]
    public async Task A_scroll_duration_slows_the_scroll_down()
    {
        await Page.SetViewportSizeAsync(1400, 1000);
        await GotoComponentAsync(Route);

        await Component("scroll-duration").Locator("input[type=range]").First.FillAsync("2000");
        await Expect(Component("scroll-duration-value")).ToContainTextAsync("2000");

        // Eased in and out over two seconds, it has covered about a quarter of the way after
        // 0.8s - well short of where the browser's own smooth scroll would be by then.
        await Component("bar-contact").ClickAsync();
        await Page.WaitForTimeoutAsync(800);
        var top = await Component("section-contact").EvaluateAsync<double>("el => el.getBoundingClientRect().top");
        Assert.True(top > 400, $"Expected the scroll to be still under way, but the section's top was at {top}px.");

        // And it still lands on the section.
        await Expect(Component("bar-contact")).ToHaveAttributeAsync("aria-current", "true");
        top = await Component("section-contact").EvaluateAsync<double>("el => el.getBoundingClientRect().top");
        Assert.True(top < 300, $"Expected the scroll to land on the section, but its top was at {top}px.");
    }

    [Fact]
    public async Task Variant_color_and_size_restyle_the_bar()
    {
        await Page.SetViewportSizeAsync(1400, 1000);
        await GotoComponentAsync(Route);

        var current = Component("looks-overview");
        await Expect(current).ToHaveCSSAsync("background-color", "rgba(0, 0, 0, 0)");

        // Filled: the current page sits on a solid pill.
        await Component("look-variant").GetByText("Filled", new() { Exact = true }).ClickAsync();
        await Expect(current).Not.ToHaveCSSAsync("background-color", "rgba(0, 0, 0, 0)");

        // Color changes the pill's colour.
        var primary = await current.EvaluateAsync<string>("el => getComputedStyle(el).backgroundColor");
        await Component("look-color").GetByText("Danger", new() { Exact = true }).ClickAsync();
        await Expect(current).Not.ToHaveCSSAsync("background-color", primary);

        // Size changes the text.
        var medium = await current.EvaluateAsync<string>("el => getComputedStyle(el).fontSize");
        await Component("look-size").GetByText("ExtraLarge", new() { Exact = true }).ClickAsync();
        await Expect(current).Not.ToHaveCSSAsync("font-size", medium);
    }

    [Fact]
    public async Task Colour_and_border_can_be_set_for_the_bar_and_per_item()
    {
        await Page.SetViewportSizeAsync(1400, 1000);
        await GotoComponentAsync(Route);

        // The bar's TextColor reaches every link; MarkColor marks the current page.
        await Expect(Component("branded-pricing")).ToHaveCSSAsync("color", "rgb(209, 213, 219)");
        await Expect(Component("branded-overview")).ToHaveCSSAsync("color", "rgb(250, 204, 21)");
        await Expect(Component("branded-pricing")).ToHaveCSSAsync("border-top-width", "0px");

        // An entry's own colour wins for that entry alone.
        await Expect(Component("branded-status")).Not.ToHaveCSSAsync("color", "rgb(209, 213, 219)");

        // A border colour on its own gives a 1px border, with the entry's radius.
        await Expect(Component("branded-sign-up")).ToHaveCSSAsync("border-top-width", "1px");
        await Expect(Component("branded-sign-up")).ToHaveCSSAsync("border-top-color", "rgb(250, 204, 21)");
        await Expect(Component("branded-sign-up")).ToHaveCSSAsync("border-top-left-radius", "999px");

        // A width on its own draws it in the text colour, in the entry's style.
        await Expect(Component("branded-old-docs")).ToHaveCSSAsync("border-top-style", "dashed");
        await Expect(Component("branded-old-docs")).ToHaveCSSAsync("border-top-color", "rgb(209, 213, 219)");
    }

    [Fact]
    public async Task Colour_and_border_per_item_reach_the_nav_menu_too()
    {
        await Page.SetViewportSizeAsync(1400, 1000);
        await GotoComponentAsync(Route);

        // The menu's own variables, set through Style, reach every row.
        await Expect(Component("branded-drawer-pricing")).ToHaveCSSAsync("color", "rgb(209, 213, 219)");
        await Expect(Component("branded-drawer-overview")).ToHaveCSSAsync("color", "rgb(250, 204, 21)");
        await Expect(Component("branded-drawer-pricing")).ToHaveCSSAsync("border-top-width", "0px");

        // An entry's own colour and border win for that row alone.
        await Expect(Component("branded-drawer-status")).Not.ToHaveCSSAsync("color", "rgb(209, 213, 219)");
        await Expect(Component("branded-drawer-sign-up")).ToHaveCSSAsync("border-top-width", "1px");
        await Expect(Component("branded-drawer-sign-up")).ToHaveCSSAsync("border-top-color", "rgb(250, 204, 21)");
        await Expect(Component("branded-drawer-sign-up")).ToHaveCSSAsync("border-top-left-radius", "999px");
        await Expect(Component("branded-drawer-old-docs")).ToHaveCSSAsync("border-top-style", "dashed");
        await Expect(Component("branded-drawer-old-docs")).ToHaveCSSAsync("border-top-color", "rgb(209, 213, 219)");
    }

    [Fact]
    public async Task An_item_template_replaces_the_contents_and_keeps_the_link()
    {
        await Page.SetViewportSizeAsync(1400, 1000);
        await GotoComponentAsync(Route);

        await Expect(Component("shop-count-cart")).ToHaveTextAsync("3");
        await Expect(Component("shop-cart").Locator(".veto-nav-bar__badge")).ToHaveCountAsync(0);
        await Expect(Component("shop-cart")).ToHaveAttributeAsync("href", "/docs/components/card");
        await Expect(Component("shop-home")).ToHaveAttributeAsync("aria-current", "page");
    }

    // The "Entries as children" demo: one fragment of VetoNavItem / VetoNavGroup children drawn by a
    // bar (kids) and a drawer (kids-drawer), with an Admin item behind an @if (opt-admin).

    [Fact]
    public async Task Entries_written_as_children_draw_like_the_list()
    {
        await Page.SetViewportSizeAsync(1400, 1000);
        await GotoComponentAsync(Route);

        await Expect(Component("kids-overview")).ToHaveAttributeAsync("href", "/docs/components/nav-bar");
        await Expect(Component("kids-overview")).ToHaveAttributeAsync("aria-current", "page");
        await Expect(Component("kids-drawer-overview")).ToHaveAttributeAsync("aria-current", "page");
        await Expect(Component("kids-status")).ToHaveAttributeAsync("href", "/docs/components/gauge");

        await Component("kids-more-trigger").ClickAsync();
        await Expect(Component("kids-link")).ToBeVisibleAsync();
        await Expect(Component("kids-link")).ToHaveAttributeAsync("href", "/docs/components/link");
    }

    [Fact]
    public async Task An_entry_behind_an_if_takes_its_place_in_the_markup()
    {
        await Page.SetViewportSizeAsync(1400, 1000);
        await GotoComponentAsync(Route);

        await Expect(Component("kids-admin")).ToHaveCountAsync(0);
        await Component("opt-admin").ClickAsync();

        // Second, where it is written - not last, where it registered.
        await Expect(Component("kids").Locator(".veto-nav-bar__list > li"))
            .ToHaveTextAsync([new Regex("Overview"), new Regex("Admin"), new Regex("Status"), new Regex("More")]);
        await Expect(Component("kids-drawer").Locator(":scope > ul > li"))
            .ToHaveTextAsync([new Regex("Overview"), new Regex("Admin"), new Regex("Status"), new Regex("More"), new Regex("Inputs")]);
        await Expect(Component("kids-admin")).ToHaveAttributeAsync("href", "/docs/components/table");

        await Component("opt-admin").ClickAsync();
        await Expect(Component("kids-admin")).ToHaveCountAsync(0);
        await Expect(Component("kids-drawer-admin")).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task A_group_keeps_its_open_state_when_an_entry_before_it_comes_and_goes()
    {
        // Open/closed state used to be kept under the group's position, so Admin appearing in
        // front of Inputs moved it from slot 3 to 4 and it read slot 4's state - collapsed.
        await Page.SetViewportSizeAsync(1400, 1000);
        await GotoComponentAsync(Route);

        var inputs = Component("kids-drawer-inputs");
        await inputs.ClickAsync();
        await Expect(inputs).ToHaveAttributeAsync("aria-expanded", "true");

        await Component("opt-admin").ClickAsync();
        await Expect(Component("kids-drawer-admin")).ToHaveCountAsync(1);

        await Expect(inputs).ToHaveAttributeAsync("aria-expanded", "true");
        await Expect(Component("kids-drawer-more")).ToHaveAttributeAsync("aria-expanded", "true");
    }

    [Fact]
    public async Task An_item_with_content_of_its_own_keeps_the_link()
    {
        await Page.SetViewportSizeAsync(1400, 1000);
        await GotoComponentAsync(Route);

        await Expect(Component("kids-status").GetByTestId("status-dot")).ToHaveCountAsync(1);
        await Expect(Component("kids-status").Locator(".veto-nav-bar__label")).ToHaveCountAsync(0);
        await Expect(Component("kids-status")).ToHaveAttributeAsync("href", "/docs/components/gauge");
        await Expect(Component("kids-drawer-status").GetByTestId("status-dot")).ToHaveCountAsync(1);
        await Expect(Component("kids-drawer-status").Locator(".veto-nav-menu__label")).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Groups_written_as_children_nest_in_the_drawer()
    {
        await Page.SetViewportSizeAsync(1400, 1000);
        await GotoComponentAsync(Route);

        await Expect(Component("kids-drawer-inputs")).ToHaveAttributeAsync("aria-expanded", "false");
        await Expect(Component("kids-drawer-text-box")).ToHaveCountAsync(0);

        await Component("kids-drawer-inputs").ClickAsync();

        await Expect(Component("kids-drawer-text-box")).ToHaveAttributeAsync("href", "/docs/components/text-box");
        await Expect(Component("kids-drawer-choice")).ToHaveAttributeAsync("aria-expanded", "true");
        await Expect(Component("kids-drawer-select")).ToHaveAttributeAsync("href", "/docs/components/select");
    }

    [Fact]
    public async Task Child_entries_are_in_the_prerendered_html()
    {
        // The HTML the server sends, before WebAssembly starts: children register while the bar
        // renders, so they only show if it redraws there and then.
        var response = await Page.APIRequest.GetAsync($"{App.BaseUrl}/{Route}");
        var html = await response.TextAsync();

        Assert.Contains("data-testid=\"kids-overview\"", html);
        Assert.Contains("data-testid=\"kids-drawer-more\"", html);
        Assert.DoesNotContain("data-testid=\"kids-admin\"", html);
    }
}