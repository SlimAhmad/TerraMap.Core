// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using TerraMap.Abstractions.Maps;
using TerraMap.Blazor.Models.Brokers.WebMaps;
using TerraMap.Rendering.MapLibre.Styles;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Brokers.WebMaps
{
    internal partial class WebMapBroker : IWebMapBroker
    {
        private readonly WebMapConfiguration webMapConfiguration;
        private readonly IJSRuntime jsRuntime;
        private Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> tileRequestHandler;
        private Action<MapCamera> cameraChangeHandler;
        private Func<ScreenPoint, ValueTask> tapHandler;
        private Action gestureHandler;
        private Action<MapTileFailure> tileFailureHandler;
        private DotNetObjectReference<WebMapBroker> brokerReference;
        private ElementReference mapElement;
        private IJSObjectReference bridge;
        private IJSObjectReference map;

        public WebMapBroker(WebMapConfiguration webMapConfiguration, IJSRuntime jsRuntime)
        {
            this.webMapConfiguration = webMapConfiguration;
            this.jsRuntime = jsRuntime;
            this.styleUrl = webMapConfiguration.StyleUrl;
            this.styleJson = webMapConfiguration.StyleJson;
            this.styleOptions = CreateStyleOptions(webMapConfiguration.StyleOptions);
        }

        public async ValueTask ListenToTileRequestsAsync(
            Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> tileRequestHandler) =>
            this.tileRequestHandler = tileRequestHandler;

        public async ValueTask ListenToCameraChangesAsync(Action<MapCamera> cameraChangeHandler) =>
            this.cameraChangeHandler = cameraChangeHandler;

        public async ValueTask ListenToTapsAsync(Func<ScreenPoint, ValueTask> tapHandler) =>
            this.tapHandler = tapHandler;

        public async ValueTask ListenToGesturesAsync(Action gestureHandler) =>
            this.gestureHandler = gestureHandler;

        public async ValueTask ListenToTileFailuresAsync(Action<MapTileFailure> tileFailureHandler) =>
            this.tileFailureHandler = tileFailureHandler;

        public async ValueTask UpdateElementAsync(ElementReference mapElement) =>
            this.mapElement = mapElement;

        public async ValueTask<bool> SelectIsMapCreatedAsync() =>
            this.map is not null;

        public async ValueTask InsertMapAsync(
            MapCamera mapCamera,
            CameraConstraints cameraConstraints,
            MapPadding mapPadding,
            CancellationToken cancellationToken = default)
        {
            var options = new
            {
                LibraryUrl = this.webMapConfiguration.LibraryUrl,
                AccessToken = this.webMapConfiguration.AccessToken,
                StyleUrl = this.styleUrl,
                StyleJson = this.styleJson,
                StyleOptions = this.styleOptions,
                Camera = CreateWebCamera(mapCamera),
                MinimumZoom = ZoomScale.ToNative(cameraConstraints.MinimumZoom),
                MaximumZoom = Math.Min(ZoomScale.ToNative(cameraConstraints.MaximumZoom), MaximumNativeZoom),
                MaximumPitch = cameraConstraints.MaximumPitch,
                Bounds = cameraConstraints.Bounds,
                Padding = mapPadding
            };

            this.bridge ??=
                await this.jsRuntime.InvokeAsync<IJSObjectReference>(
                    "import",
                    cancellationToken,
                    this.webMapConfiguration.BridgePath);

            this.brokerReference ??= DotNetObjectReference.Create(this);

            this.map = await this.bridge.InvokeAsync<IJSObjectReference>(
                "createMap",
                cancellationToken,
                this.mapElement,
                options,
                this.brokerReference);

            this.sceneSources.Clear();
            this.mapLayers.Clear();
        }

        public ValueTask UpdateSizeAsync(CancellationToken cancellationToken = default) =>
            this.map.InvokeVoidAsync("updateSize", cancellationToken);

        public async ValueTask DeleteMapAsync(CancellationToken cancellationToken = default)
        {
            IJSObjectReference deletedMap = this.map;
            this.map = null;
            await deletedMap.InvokeVoidAsync("remove", cancellationToken);
            await deletedMap.DisposeAsync();
            this.brokerReference.Dispose();
            this.brokerReference = null;
        }
    }
}
