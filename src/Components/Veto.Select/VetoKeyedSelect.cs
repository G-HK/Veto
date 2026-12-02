using Microsoft.AspNetCore.Components;
using System.Diagnostics.CodeAnalysis;

namespace Veto.Components.Select;

/// <summary>
/// A <see cref="VetoSelect{TValue}"/> over model objects that binds one of their keys - an id -
/// instead of the object: <c>Items</c> are cars, <c>@bind-Value</c> is the chosen car's id.
/// </summary>
/// <remarks>
/// Use a nullable key (<c>int?</c>, <c>Guid?</c>) so "nothing chosen" is null; a non-nullable
/// key's default (<c>0</c>) also reads as nothing chosen. A value that matches no option shows
/// the placeholder. Everything else - keyboard, search, templates - is <c>VetoSelect</c>'s.
/// </remarks>
/// <typeparam name="TItem">The type of each option.</typeparam>
/// <typeparam name="TKey">The type of the key bound as the value.</typeparam>
public class VetoKeyedSelect<TItem, TKey> : VetoSingleSelectBase<TItem, TKey>
{
    /// <summary>An option's key: what picking it writes to the value.</summary>
    [Parameter, EditorRequired]
    public Func<TItem, TKey> ItemKey { get; set; } = default!;

    /// <inheritdoc />
    protected override bool HasValue => CurrentValue is not null && !EqualityComparer<TKey>.Default.Equals(CurrentValue, default);

    /// <inheritdoc />
    protected override TItem? SelectedItem => HasValue ? (Items ?? []).FirstOrDefault(IsSelected) : default;

    /// <inheritdoc />
    protected override TKey EmptyValue => default!;

    /// <inheritdoc />
    protected internal override bool IsSelected ( TItem item ) =>
        HasValue && EqualityComparer<TKey>.Default.Equals(ItemKey(item), CurrentValue);

    /// <inheritdoc />
    protected override Task ApplyPickAsync ( TItem item )
    {
        CurrentValue = ItemKey(item);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    protected override string? FormatValueAsString ( TKey? value ) => value?.ToString();

    /// <inheritdoc />
    protected override bool TryParseValueFromString (
        string? value,
        [MaybeNullWhen(false)] out TKey result,
        [NotNullWhen(false)] out string? validationErrorMessage )
    {
        // A posted form names the option by its key.
        foreach (var item in Items ?? [])
        {
            var key = ItemKey(item);
            if (string.Equals(key?.ToString(), value, StringComparison.Ordinal))
            {
                result = key;
                validationErrorMessage = null;
                return true;
            }
        }

        result = default;
        validationErrorMessage = $"The {DisplayName ?? FieldIdentifier.FieldName} field is not one of the options.";
        return false;
    }
}