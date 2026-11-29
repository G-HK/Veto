using Microsoft.AspNetCore.Components;
using Veto.Core;

namespace Veto.Components.Menu;

/// <summary>
/// A horizontal menu bar - the desktop File / Edit / View row. Its children are ordinary
/// <see cref="VetoMenu"/>s, which inside a bar draw as flat text buttons and behave as one bar.
/// </summary>
/// <remarks>
/// <para>
/// Follows the WAI-ARIA menubar pattern: one Tab stop for the whole bar, Left and Right move
/// between menus - carrying an open menu along - Down or Enter opens one, Escape closes it and
/// returns to its title. With the pointer, once one menu is open, moving onto another title
/// opens that one instead, as on Windows and macOS; <see cref="HoverSwitch"/> turns that off.
/// </para>
/// <para>
/// Menus nest one level. Submenus need the positioning engine the roadmap lists as VetoPopover.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VetoAppBarMenu Label="Main menu"&gt;
///     &lt;VetoMenu Label="File"&gt;
///         &lt;VetoMenuItem Text="New" Shortcut="Ctrl+N" OnClick="New" /&gt;
///         &lt;VetoMenuItem Text="Save" Shortcut="Ctrl+S" OnClick="Save" /&gt;
///     &lt;/VetoMenu&gt;
///     &lt;VetoMenu Label="Edit"&gt;…&lt;/VetoMenu&gt;
/// &lt;/VetoAppBarMenu&gt;
/// </code>
/// </example>
public partial class VetoAppBarMenu : VetoComponentBase
{
    private readonly List<VetoMenu> _menus = [];
    private VetoMenu? _open;
    private VetoMenu? _tabStop;

    /// <inheritdoc />
    protected override string RootClass => "veto-app-bar-menu";

    /// <summary>The <see cref="VetoMenu"/>s, left to right.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>The bar's accessible name, for a page with more than one menu bar.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>
    /// While one menu is open, moving the pointer onto another menu's title opens that one. Off
    /// leaves every menu to its own click.
    /// </summary>
    [Parameter]
    public bool HoverSwitch { get; set; } = true;

    internal void Register ( VetoMenu menu ) => _menus.Add(menu);

    internal void Unregister ( VetoMenu menu )
    {
        _menus.Remove(menu);

        if (_open == menu || _tabStop == menu)
        {
            _open = _open == menu ? null : _open;
            _tabStop = _tabStop == menu ? null : _tabStop;
            StateHasChanged();
        }
    }

    /// <summary>The one title the Tab key reaches: the last one used, else the first enabled.</summary>
    internal bool IsTabStop ( VetoMenu menu ) =>
        menu == (_tabStop is { Disabled: false } ? _tabStop : _menus.FirstOrDefault(m => !m.Disabled));

    internal void Focused ( VetoMenu menu )
    {
        if (_tabStop != menu)
        {
            _tabStop = menu;
            StateHasChanged();
        }
    }

    /// <summary>A menu opened or closed. Only one is open at a time.</summary>
    internal async Task OpenChangedAsync ( VetoMenu menu, bool open )
    {
        if (open)
        {
            var previous = _open;
            _open = menu;
            _tabStop = menu;

            if (previous is not null && previous != menu)
            {
                await previous.CloseAsync();
            }
        }
        else if (_open == menu)
        {
            _open = null;
        }

        StateHasChanged();
    }

    /// <summary>The pointer reached a menu's title: switch to it if another menu is open.</summary>
    internal Task PointerEnteredAsync ( VetoMenu menu ) =>
        HoverSwitch && _open is not null && _open != menu && !menu.Disabled
            ? menu.OpenFromHoverAsync()
            : Task.CompletedTask;

    /// <summary>Left or Right from a menu: on to the neighbouring title, wrapping at the ends.</summary>
    internal async Task MoveAsync ( VetoMenu from, int delta )
    {
        var enabled = _menus.Where(m => !m.Disabled).ToList();
        var at = enabled.IndexOf(from);

        if (at < 0 || enabled.Count < 2)
        {
            return;
        }

        var target = enabled[(at + delta + enabled.Count) % enabled.Count];

        if (from.Open)
        {
            // Carries the open menu along, focused on its first item, as a desktop bar does.
            await target.OpenFromKeyboardAsync();
        }
        else
        {
            await target.FocusTriggerAsync();
        }
    }

    private Task CloseOpenAsync () => _open?.CloseAsync() ?? Task.CompletedTask;
}