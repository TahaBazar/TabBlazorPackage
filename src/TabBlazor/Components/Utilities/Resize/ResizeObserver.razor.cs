using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace TabBlazor
{
    public partial class ResizeObserver : TablerBaseComponent, IAsyncDisposable
    {
        [Inject] private IJSRuntime jSRuntime { get; set; }
        [Parameter] public string Tag { get; set; } = "div";
         [Parameter] public EventCallback<ResizeObserverEntry> OnResized { get; set; }
        [Parameter] public EventCallback<ResizeObserverEntry> OnWidthResized { get; set; }
        [Parameter] public EventCallback<ResizeObserverEntry> OnHeightResized { get; set; }


        private ElementReference elementRef;
        private readonly string _observerId = Guid.NewGuid().ToString();
        private DotNetObjectReference<ResizeObserver> _dotNetReference;
        private bool _disposed;
        private ResizeObserverEntry currentEntry;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender && !_disposed)
            {
                _dotNetReference = DotNetObjectReference.Create(this);
                await jSRuntime.InvokeVoidAsync("tabBlazor.addResizeObserver", elementRef, _dotNetReference, _observerId);
            }
        }

        protected override string ClassNames => ClassBuilder
            .Add(BackgroundColor.GetColorClass("bg"))
            .Add(TextColor.GetColorClass("text"))
            .ToString();

        public async ValueTask DisposeAsync()
        {
            if (_disposed) return;

            _disposed = true;
            if (_dotNetReference == null) return;

            try
            {
                await jSRuntime.InvokeVoidAsync("tabBlazor.removeResizeObserver", _observerId);
            }
            catch (JSDisconnectedException)
            {
            }
            finally
            {
                _dotNetReference.Dispose();
            }
        }

        [JSInvokable]
        public async Task ElementResized(ResizeObserverEntry resizeObserverEntry)
        {
            await OnResized.InvokeAsync(resizeObserverEntry);
            if (currentEntry?.ContentRect?.Width != resizeObserverEntry?.ContentRect?.Width)
            {
                await OnWidthResized.InvokeAsync(resizeObserverEntry);
            }
           
            if (currentEntry?.ContentRect?.Height != resizeObserverEntry?.ContentRect?.Height)
            {
                await OnHeightResized.InvokeAsync(resizeObserverEntry);
            }

            currentEntry = resizeObserverEntry;
        }
    }
}