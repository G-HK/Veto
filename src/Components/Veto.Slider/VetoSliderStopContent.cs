using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Veto.Components.Slider;

/// <summary>Draws a <see cref="VetoSliderStop"/>'s current child content under its notch.</summary>
internal sealed class VetoSliderStopContent : ComponentBase, IDisposable
{
    [Parameter]
    public VetoSliderStop? Stop { get; set; }

    /// <inheritdoc />
    protected override void OnParametersSet () => Stop?.Attach(this);

    internal void Refresh () => StateHasChanged();

    /// <inheritdoc />
    protected override void BuildRenderTree ( RenderTreeBuilder builder ) => builder.AddContent(0, Stop?.ChildContent);

    /// <inheritdoc />
    public void Dispose () => Stop?.Attach(null);
}
