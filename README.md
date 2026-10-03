# TahaBazar TabBlazor package

TahaBazar-maintained NuGet distribution of the
[TabBlazor](https://github.com/TabBlazor/TabBlazor) component library. It keeps the
upstream `TabBlazor` namespace while publishing under the `tbptabblazor` package ID
so TahaBazar applications can adopt and validate upstream releases independently.

## Included capabilities

- 90+ Razor components for forms, tables, modals, navigation and dashboards
- QuickTable virtual scrolling, sorting, filtering and grouping
- dark/light themes based on Tabler 1.6
- modal and offcanvas services with safe overlay stacking
- navbar folding, active-route expansion and viewport-safe flyouts
- tab preload, keep-alive, activation callbacks and URL deep links
- Sparkline, Signal and Confetti components

## Install

```powershell
dotnet add package tbptabblazor --version 0.14.268
```

Register the complete service set:

```csharp
builder.Services.AddTabBlazor(options =>
{
    options.EnablePopper = true;
});
```

Reference Tabler 1.6 and the package assets:

```html
<link rel="stylesheet" href="https://unpkg.com/@tabler/core@1.6.0/dist/css/tabler.min.css" />
<link rel="stylesheet" href="_content/tbptabblazor/css/tabblazor.min.css" />
<script src="_content/tbptabblazor/js/tabblazor.js"></script>
```

The upstream revision and synchronization policy are recorded in
[`UPSTREAM.md`](UPSTREAM.md).

## Build and test

```powershell
dotnet test TabBlazor.sln -c Release
dotnet pack src\TabBlazor\TabBlazor.csproj -c Release
```

## License

MIT. See [`LICENSE`](LICENSE).
