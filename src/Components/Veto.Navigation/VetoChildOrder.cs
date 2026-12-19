using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Veto.Components.Navigation;

/// <summary>
/// Puts registered children back in markup order. A child registers when it first renders, which
/// is markup order on the first render only: one an <c>@if</c> adds later registers last. Each
/// child leaves a hidden marker, and the DOM knows where that marker sits.
/// </summary>
internal static class VetoChildOrder
{
    /// <summary>
    /// The ids of the markers under <paramref name="root"/>, in document order; null when the
    /// page has gone, in which case the children keep the order they registered in.
    /// </summary>
    internal static async Task<string[]?> IdsAsync ( IJSRuntime js, ElementReference root, string selector )
    {
        try
        {
            await using var module = await js.InvokeAsync<IJSObjectReference>("import", "./_content/Veto.Navigation/veto-scroll-spy.js");
            return await module.InvokeAsync<string[]>("idsInOrder", root, selector);
        }
        catch (Exception ex) when (ex is JSException or InvalidOperationException or JSDisconnectedException or TaskCanceledException)
        {
            return null;
        }
    }

    /// <summary>Orders <paramref name="items"/> as their markers appear in <paramref name="ids"/>. True if any moved.</summary>
    internal static bool Sort<T> ( List<T> items, Func<T, string> markerId, string[] ids )
    {
        if (items.Count < 2)
        {
            return false;
        }

        var sorted = items.OrderBy(item => Array.IndexOf(ids, markerId(item)) is var i and >= 0 ? i : int.MaxValue).ToList();

        if (sorted.SequenceEqual(items))
        {
            return false;
        }

        items.Clear();
        items.AddRange(sorted);
        return true;
    }

    /// <summary>A fresh id for a child's marker.</summary>
    internal static string NewMarkerId () => $"veto-child-{Guid.NewGuid():N}";
}
