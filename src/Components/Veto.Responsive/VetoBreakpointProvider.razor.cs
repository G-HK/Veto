using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Veto.Core;

namespace Veto.Components.Responsive;

/// <summary>
/// Measures the viewport and cascades the current <see cref="VetoBreakpoint"/> to everything inside
/// it, read with <c>[CascadingParameter] public VetoBreakpoint? Breakpoint { get; set; }</c>. The
/// value is null until measured (while prerendering). Renders no element of its own.
/// </summary>
public partial class VetoBreakpointProvider : ComponentBase
{
    // Where each breakpoint above ExtraSmall starts; JS reports how many of these the viewport has reached.
    private static readonly int[] Widths = Enum.GetValues<VetoBreakpoint>().Skip(1).Select(b => b.ToPixels()).ToArray();

    private IJSObjectReference? _module;
    private IJSObjectReference? _listener;
    private DotNetObjectReference<VetoBreakpointProvider>? _self;

    [Inject]
    private IJSRuntime JS { get; set; } = default!;

    /// <summary>The components that read the breakpoint.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>Raised when the breakpoint is first measured and whenever it changes after that.</summary>
    [Parameter]
    public EventCallback<VetoBreakpoint> BreakpointChanged { get; set; }

    /// <summary>The current breakpoint, or null before it has been measured.</summary>
    public VetoBreakpoint? Breakpoint { get; private set; }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync ( bool firstRender )
    {
        if (!firstRender)
        {
            return;
        }

        try
        {
            _module = await JS.InvokeAsync<IJSObjectReference>("import", "./_content/Veto.Responsive/veto-breakpoint.js");
            _self = DotNetObjectReference.Create(this);
            _listener = await _module.InvokeAsync<IJSObjectReference>("observe", _self, Widths);
        }
        catch (Exception ex) when (ex is JSException or InvalidOperationException or JSDisconnectedException)
        {
            // Prerendering or a dead page: the breakpoint stays unknown (null).
        }
    }

    /// <summary>Called from JavaScript on first measurement and when the viewport crosses a breakpoint.</summary>
    [JSInvokable]
    public async Task OnBreakpointChanged ( int index )
    {
        var breakpoint = (VetoBreakpoint)index;

        if (breakpoint == Breakpoint)
        {
            return;
        }

        Breakpoint = breakpoint;
        await InvokeAsync(StateHasChanged);
        await BreakpointChanged.InvokeAsync(breakpoint);
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync ()
    {
        try
        {
            if (_listener is not null)
            {
                await _listener.InvokeVoidAsync("dispose");
                await _listener.DisposeAsync();
            }

            if (_module is not null)
            {
                await _module.DisposeAsync();
            }
        }
        catch (JSDisconnectedException)
        {
            // The page is gone, and its listeners with it.
        }

        _self?.Dispose();
        GC.SuppressFinalize(this);
    }
}