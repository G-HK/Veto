using Veto.Core;

namespace Veto.Components.Menu;

/// <summary>
/// Splits a <see cref="VetoAppBarMenu"/> in two: the menus after it move to the far end of the
/// bar - a Help or About menu on the right, say. Leave it out, or render it conditionally, for
/// one group. The bar takes the full width it is given whenever it holds a spacer.
/// </summary>
/// <example>
/// <code>
/// &lt;VetoAppBarMenu&gt;
///     &lt;VetoMenu Label="File"&gt;…&lt;/VetoMenu&gt;
///     &lt;VetoMenu Label="Edit"&gt;…&lt;/VetoMenu&gt;
///     &lt;VetoAppBarMenuSpacer /&gt;
///     &lt;VetoMenu Label="Help"&gt;…&lt;/VetoMenu&gt;
/// &lt;/VetoAppBarMenu&gt;
/// </code>
/// </example>
public partial class VetoAppBarMenuSpacer : VetoComponentBase
{
    /// <inheritdoc />
    protected override string RootClass => "veto-app-bar-menu-spacer";
}