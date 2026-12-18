using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Veto.Components.Navigation;

/// <summary>
/// The <see cref="VetoNavItem"/> and <see cref="VetoNavGroup"/> children of a menu, a bar or a
/// group, in markup order. The host's own list is the root; each group keeps the next level.
/// </summary>
internal sealed class VetoNavChildren
{
    /// <summary>What the markers carry, for <see cref="VetoChildOrder"/> to find them.</summary>
    internal const string MarkerAttribute = "data-veto-nav";

    private readonly List<VetoNavChild> _children = [];
    private readonly VetoNavChildren? _parent;
    private Action? _render;
    private bool _rendered;
    private bool _unsorted;

    /// <summary>The root, owned by a menu or a bar; <paramref name="render"/> redraws it.</summary>
    internal VetoNavChildren ( Action render ) => _render = render;

    /// <summary>A group's children, one level below <paramref name="parent"/>.</summary>
    internal VetoNavChildren ( VetoNavChildren parent ) => _parent = parent;

    private VetoNavChildren Root => _parent?.Root ?? this;

    internal bool IsEmpty => _children.Count == 0;

    internal void Add ( VetoNavChild child )
    {
        _children.Add(child);

        // A child that arrives after the first render may belong anywhere but the end.
        var root = Root;
        root._unsorted |= root._rendered;
        Changed();
    }

    internal void Remove ( VetoNavChild child )
    {
        if (_children.Remove(child))
        {
            Changed();
        }
    }

    /// <summary>Redraws the host. Children call this straight away, so they are in the prerendered HTML.</summary>
    internal void Changed () => Root._render?.Invoke();

    /// <summary>Stops redrawing a host that has been disposed.</summary>
    internal void Close () => _render = null;

    internal IReadOnlyList<VetoNavEntry> Entries () => [.. _children.Select(child => child.ToEntry())];

    /// <summary>
    /// Called by the host after each render: once a child has arrived late, reads the markers'
    /// order and sorts every level by it. True if anything moved, so the host draws again.
    /// </summary>
    internal async Task<bool> AfterRenderAsync ( IJSRuntime js, ElementReference root )
    {
        _rendered = true;

        if (!_unsorted)
        {
            return false;
        }

        _unsorted = false;
        return await VetoChildOrder.IdsAsync(js, root, $"[{MarkerAttribute}]") is { } ids && Sort(ids);
    }

    private bool Sort ( string[] ids )
    {
        var moved = VetoChildOrder.Sort(_children, child => child.MarkerId, ids);

        foreach (var group in _children.OfType<VetoNavGroup>())
        {
            moved |= group.Children.Sort(ids);
        }

        return moved;
    }
}
