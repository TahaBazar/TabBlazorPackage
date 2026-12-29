using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Components.Rendering;
using Xunit;

namespace TabBlazor.Tests.Components;

public sealed class Phase03ColumnTests
{
    [Fact]
    public void Table_cell_values_follow_expression_changes_and_null_paths()
    {
        var column = new TableProbe();
        var row = new Row(12.5m, new Details("مالک"));
        Expression<Func<Row, object>> getName = value => value.Detail.Name;
        column.Bind(getName);
        Assert.Equal("مالک", column.GetValue(row));
        Assert.Null(column.GetValue(new Row(12.5m, null!)));

        var lastExpression = column.PropertyNullSafe;
        column.Bind(getName);
        Assert.Same(lastExpression, column.PropertyNullSafe);
        column.Bind(value => value.Amount);
        Assert.Equal(12.5m, column.GetValue(row));
        column.Bind(null!);
        Assert.Null(column.GetValue(row));
    }

    [Fact]
    public void QuickTable_applies_format_changes_without_replacing_the_property_expression()
    {
        var column = new QuickProbe();
        Expression<Func<Row, decimal>> property = row => row.Amount;
        var row = new Row(12.5m, null!);
        var defaultText = 12.5m.ToString(CultureInfo.CurrentCulture);
        var formatted = 12.5m.ToString("0.000", CultureInfo.CurrentCulture);
        Assert.Equal(defaultText, column.Render(property, null!, row));
        Assert.Equal(formatted, column.Render(property, "0.000", row));
        Assert.Equal(defaultText, column.Render(property, null!, row));
    }

    public sealed record Details(string Name);
    public sealed record Row(decimal Amount, Details Detail);

    private sealed class TableProbe : TabBlazor.ColumnBase<Row>
    {
        public void Bind(Expression<Func<Row, object>> property)
        {
            Title = "Value";
            Property = property;
            OnParametersSet();
        }
    }

    private sealed class QuickProbe : TabBlazor.Components.QuickTables.PropertyColumn<Row, decimal>
    {
        public string? Render(Expression<Func<Row, decimal>> property, string format, Row row)
        {
            Property = property;
            Format = format;
            OnParametersSet();
            using var builder = new RenderTreeBuilder();
            CellContent(builder, row);
            return builder.GetFrames().Array[0].TextContent;
        }
    }
}
