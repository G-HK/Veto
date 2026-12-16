using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.JSInterop;

namespace Veto.Components.Navigation;

/// <summary>
/// Knows which of a list of <see cref="VetoNavEntry"/> is "here": the page being shown, or the
/// section of it being read. Shared by <see cref="VetoNavMenu"/> and <see cref="VetoNavBar"/>,
/// so one list marks the same entry wherever it is rendered.
/// </summary>
/// <remarks>
/// A page link is current by its path (<see cref="VetoRouteMatch.IsActive"/>). A section link -
/// <c>/#services</c> - is current only on its own page and only while its section is the one on
/// screen, which the scroll-spy script reports. Until the script has reported - prerendering, or
/// the first moments after load - the URL's fragment stands in for it.
/// </remarks>
internal sealed class VetoNavTracker : IAsyncDisposable
{
    private readonly NavigationManager _navigation;
    private readonly IJSRuntime _js;
    private readonly Func<Task> _changed;
    private string _path;
    private string? _spied;
    private bool _reported;
    private string? _key;
    private ElementReference _root;
    private IJSObjectReference? _module;
    private DotNetObjectReference<VetoNavTracker>? _self;

    public VetoNavTracker ( NavigationManager navigation, IJSRuntime js, Func<Task> changed )
    {
        _navigation = navigation;
        _js = js;
        _changed = changed;
        _path = VetoRouteMatch.CurrentPath(navigation);
        navigation.LocationChanged += OnLocationChanged;
    }

    /// <summary>The entry points at the page being shown.</summary>
    private bool IsPage ( VetoNavEntry entry ) =>
        VetoRouteMatch.IsActive(_path, entry.Href, entry.MatchExact);

    /// <summary>The entry points at the section of this page being read.</summary>
    private bool IsSection ( VetoNavEntry entry ) =>
        VetoRouteMatch.SectionOn(_path, entry.Href) is { } section
            && string.Equals(section, CurrentSection, StringComparison.OrdinalIgnoreCase);

    /// <summary>The entry is the page being shown or the section being read.</summary>
    public bool IsCurrent ( VetoNavEntry entry ) => AriaCurrent(entry) is not null;

    /// <summary><c>page</c> for the current page, <c>true</c> for the current section.</summary>
    public string? AriaCurrent ( VetoNavEntry entry )
        => IsPage(entry) ? "page" : IsSection(entry) ? "true" : null;

    private string? CurrentSection
    {
        get
        {
            if (_reported)
            {
                return _spied;
            }

            var hash = _navigation.Uri.IndexOf('#');
            return hash < 0 ? null : _navigation.Uri[(hash + 1)..];
        }
    }

    /// <summary>
    /// Starts, moves or stops the scroll-spy so it watches the sections <paramref name="items"/>
    /// link to on this page, and makes those links scroll the way <paramref name="scroll"/> and <paramref name="duration"/> say.
    /// Call after every render; it only talks to the script when that set of sections changes.
    /// </summary>
    public async Task WatchAsync ( ElementReference root, IReadOnlyList<VetoNavEntry> items, int offset, VetoScrollBehavior scroll, int duration )
    {
        var ids = Flatten(items)
            .Select(entry => VetoRouteMatch.SectionOn(_path, entry.Href))
            .OfType<string>()
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var behavior = scroll.ToString().ToLowerInvariant();
        duration = Math.Max(0, duration);
        var key = ids.Length == 0 ? null : $"{offset}|{behavior}|{duration}|{string.Join('|', ids)}";

        if (key == _key)
        {
            return;
        }

        // Recorded before the call: observe() reports at once, and the render that report causes
        // must see this key or it would observe again, for ever. See VetoHandbookToc.
        _key = key;
        _root = root;

        try
        {
            if (key is null)
            {
                _reported = false;

                if (_module is not null)
                {
                    await _module.InvokeVoidAsync("unobserve", root);
                }

                return;
            }

            _module ??= await _js.InvokeAsync<IJSObjectReference>("import", "./_content/Veto.Navigation/veto-scroll-spy.js");
            _self ??= DotNetObjectReference.Create(this);
            await _module.InvokeVoidAsync("observe", root, _self, ids, offset, behavior, duration);
        }
        catch (Exception ex) when (ex is JSException or InvalidOperationException or JSDisconnectedException)
        {
            // Prerendering, or the page has gone. Section links fall back to the URL's fragment.
            _key = null;
        }
    }

    /// <summary>Called by the scroll-spy script when the reader moves into another section.</summary>
    [JSInvokable]
    public Task OnSpiedSection ( string? sectionId )
    {
        _spied = sectionId;
        _reported = true;
        return _changed();
    }

    private static IEnumerable<VetoNavEntry> Flatten ( IEnumerable<VetoNavEntry> items )
        => items.SelectMany(entry => Flatten(entry.Children).Prepend(entry));

    private void OnLocationChanged ( object? sender, LocationChangedEventArgs args )
    {
        _path = VetoRouteMatch.CurrentPath(_navigation);
        _ = _changed();
    }

    public async ValueTask DisposeAsync ()
    {
        _navigation.LocationChanged -= OnLocationChanged;

        if (_module is not null)
        {
            try
            {
                await _module.InvokeVoidAsync("unobserve", _root);
                await _module.DisposeAsync();
            }
            catch (JSDisconnectedException)
            {
                // The page is already gone.
            }
        }

        _self?.Dispose();
    }
}