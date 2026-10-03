using Microsoft.AspNetCore.Components;

namespace TabBlazor.Tests;

internal sealed class TestModalContent : ComponentBase
{
    [Parameter]
    public string? ReportName { get; set; }

    [CascadingParameter]
    public bool CascadingParameter { get; set; }
}
