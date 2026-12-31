namespace TabBlazor.Components.QuickTables;

/// <summary>
/// A <see cref="QuickTable{TGridItem}"/> column bound to a property of the row via an expression. Derives the
/// cell text, default title and sort order from <see cref="Property"/>. <typeparamref name="TProp"/> is the
/// property type.
/// </summary>
public class PropertyColumn<TGridItem, TProp> : ColumnBase<TGridItem>, ISortBuilderColumn<TGridItem>
{
    private Func<TGridItem, string> _cellTextFunc;
    private Expression<Func<TGridItem, TProp>> _lastAssignedProperty;
    private GridSort<TGridItem> _sortBuilder;
    private Func<TGridItem, TProp> _getPropertyValue;
    private string _lastFormat;

    /// <summary>The property expression to display and sort by, e.g. <c>@(p => p.Name)</c>. Required.</summary>
    [Parameter] [EditorRequired] public Expression<Func<TGridItem, TProp>> Property { get; set; } = default!;
    /// <summary>Optional format string applied when the property type implements <see cref="IFormattable"/>.</summary>
    [Parameter] public string Format { get; set; }

    GridSort<TGridItem> ISortBuilderColumn<TGridItem>.SortBuilder => _sortBuilder;

    protected override void OnParametersSet()
    {
        // We have to do a bit of pre-processing on the lambda expression. Only do that if it's new or changed.
        var propertyChanged = !ReferenceEquals(_lastAssignedProperty, Property);
        if (propertyChanged)
        {
            _getPropertyValue = Property.Compile();
            _sortBuilder = GridSort<TGridItem>.ByAscending(Property);
            _lastAssignedProperty = Property;
        }

        if (_cellTextFunc == null || propertyChanged || !string.Equals(_lastFormat, Format, StringComparison.Ordinal))
        {
            var getValue = _getPropertyValue;
            var format = Format;
            if (!string.IsNullOrEmpty(format))
            {
                // TODO: Consider using reflection to avoid having to box every value just to call IFormattable.ToString
                // For example, define a method "string Format<U>(Func<TGridItem, U> property) where U: IFormattable", and
                // then construct the closed type here with U=TProp when we know TProp implements IFormattable

                // If the type is nullable, we're interested in formatting the underlying type
                var nullableUnderlyingTypeOrNull = Nullable.GetUnderlyingType(typeof(TProp));
                if (!typeof(IFormattable).IsAssignableFrom(nullableUnderlyingTypeOrNull ?? typeof(TProp)))
                {
                    throw new InvalidOperationException(
                        $"A '{nameof(Format)}' parameter was supplied, but the type '{typeof(TProp)}' does not implement '{typeof(IFormattable)}'.");
                }

                _cellTextFunc = item => ((IFormattable)getValue(item))?.ToString(format, null);
            }
            else
            {
                _cellTextFunc = item => getValue(item)?.ToString();
            }

            _lastFormat = format;
        }

        if (Title is null && Property.Body is MemberExpression memberExpression)
        {
            Title = memberExpression.Member.Name;
        }
    }

    protected internal override void CellContent(RenderTreeBuilder builder, TGridItem item)
    {
        builder.AddContent(0, _cellTextFunc!(item));
    }
}