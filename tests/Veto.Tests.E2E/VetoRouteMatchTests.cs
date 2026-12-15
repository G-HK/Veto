using Veto.Components.Navigation;
using Xunit;

namespace Veto.Tests.E2E;

/// <summary>
/// The rules that decide which link is "here", tested without a browser. Shared by VetoLink,
/// VetoNavMenu and VetoNavBar.
/// </summary>
public class VetoRouteMatchTests
{
    [Theory]
    [InlineData("/", "/#services")]
    [InlineData("/", "/#about")]
    [InlineData("/nl", "/nl#services")]
    [InlineData("/docs", "/docs?tab=2#usage")]
    [InlineData("/", "#services")]
    public void A_link_with_a_fragment_is_never_the_current_page(string currentPath, string href)
    {
        // Stripped of the fragment, /#services, /#about and /#contact all read as "/" and lit up
        // together on the home page.
        Assert.False(VetoRouteMatch.IsActive(currentPath, href, exact: false));
        Assert.False(VetoRouteMatch.IsActive(currentPath, href, exact: true));
    }

    [Theory]
    [InlineData("/", "/", true, true)]
    [InlineData("/tools", "/tools", false, true)]
    [InlineData("/docs/installation", "/docs", false, true)]
    [InlineData("/docs/button-group", "/docs/button", false, false)]
    [InlineData("/tools", "/", true, false)]
    public void A_page_link_still_matches_by_its_path(string currentPath, string href, bool exact, bool expected) =>
        Assert.Equal(expected, VetoRouteMatch.IsActive(currentPath, href, exact));

    [Theory]
    [InlineData("/", "/#services", "services")]
    [InlineData("/", "#services", null)]                    // bare: not this page's to claim
    [InlineData("/tools", "/#services", null)]               // a section of another page
    [InlineData("/nl", "/nl#services", "services")]          // a language prefix is just the path
    [InlineData("/nl/tools", "/nl#services", null)]          // exact, never a prefix
    [InlineData("/NL", "/nl/#Services", "Services")]
    [InlineData("/", "/?ref=x#contact", "contact")]
    [InlineData("/", "/#", null)]
    [InlineData("/", "/tools", null)]
    [InlineData("/", "https://example.com/#services", null)]
    [InlineData("/", null, null)]
    public void A_section_link_names_its_section_only_on_its_own_page(string currentPath, string? href, string? expected) =>
        Assert.Equal(expected, VetoRouteMatch.SectionOn(currentPath, href));
}