# TabBlazor

Blazor component library built on the [Tabler](https://tabler.io/) UI framework.

This package is maintained by TahaBazar as a fork of the original
[TabBlazor](https://github.com/TabBlazor/TabBlazor) project. The component
namespace remains `TabBlazor`, but the NuGet package ID for this fork is
`tbptabblazor`.

- 90+ Razor components: forms, tables, modals, dashboards, navigation
- **QuickTable** with virtual scrolling, sort, filter, group
- Pluggable form validation (DataAnnotations by default)
- Modal and offcanvas services with async result patterns
- Dark/light theme switch
- Navbar folding, active-route expansion and viewport-safe flyouts
- Tab preload, keep-alive, activation callbacks and URL deep links
- Sparkline, Signal and Confetti components
- Minimal JavaScript interop

**[Original TabBlazor docs](https://tabblazor.com)** - **[This fork](https://github.com/TahaBazar/TabBlazorPackage)** - **[Upstream](https://github.com/TabBlazor/TabBlazor)**

## Install

```bash
dotnet add package tbptabblazor
```

Register services in `Program.cs`:

```csharp
builder.Services.AddTabBlazor(options =>
{
    options.EnablePopper = true; // optional, dynamic tooltip/dropdown positioning
});
```

Add to `_Imports.razor`:

```razor
@using TabBlazor
```

Reference styles and scripts in `App.razor` (or `index.html` for WebAssembly):

```html
<link rel="stylesheet" href="https://unpkg.com/@tabler/core@1.6.0/dist/css/tabler.min.css" />
<link rel="stylesheet" href="_content/tbptabblazor/css/tabblazor.min.css" />
<script src="_content/tbptabblazor/js/tabblazor.js"></script>
```

## Quick example

```razor
<Card>
    <CardHeader>
        <CardTitle>Hello, TabBlazor</CardTitle>
    </CardHeader>
    <CardBody>
        <Button BackgroundColor="TablerColor.Primary" OnClick="Save">Save</Button>
    </CardBody>
</Card>
```

## Related packages

- `TabBlazor.QuickTable.EntityFramework` - EF Core async query provider for QuickTable

## Templates

Project templates: [TabBlazor.Templates](https://github.com/TabBlazor/TabBlazor.Templates).

## License

MIT
