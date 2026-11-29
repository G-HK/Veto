namespace Veto.Components.Table;

/// <summary>Whether, and how, the rows of a <see cref="VetoTable{TItem}"/> can be selected.</summary>
public enum VetoTableSelection
{
    /// <summary>No selection column.</summary>
    None,

    /// <summary>One row at a time, with a radio button per row. Choosing another row replaces it.</summary>
    Single,

    /// <summary>
    /// Any number of rows, with a checkbox per row and one in the header that selects or clears
    /// every row in view - the current page, the rows scrolled in so far, or all Items when
    /// virtualized. An ItemsProvider table has no header checkbox: its rows are never all in hand.
    /// </summary>
    Multiple
}