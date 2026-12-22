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
using TerraMap.Blazor.Models.Renderers;
using TerraMap.Rendering.MapLibre.Styles;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Brokers.MapLibres
{
    internal partial class MapLibreBroker : IMapLibreBroker
    {
        private const string BridgePath = "./_content/TerraMap.Blazor/maplibre-bridge.js";
        private readonly MapLibreWebMapRendererConfiguration mapLibreWebMapRendererConfiguration;
        private readonly IJSRuntime jsRuntime;
        private Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> tileRequestHandler;
        private Action<MapCamera> cameraChangeHandler;
        private Func<ScreenPoint, ValueTask> tapHandler;
        private DotNetObjectReference<MapLibreBroker> brokerReference;
        private ElementReference mapElement;
        private IJSObjectReference bridge;
        private IJSObjectReference map;

        public MapLibreBroker(
            MapLibreWebMapRendererConfiguration mapLibreWebMapRendererConfiguration,
            IJSRuntime jsRuntime)
        {
            this.mapLibreWebMapRendererConfiguration = mapLibreWebMapRendererConfiguration;
            this.jsRuntime = jsRuntime;
        }

        public async ValueTask ListenToTileRequestsAsync(
            Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> tileRequestHandler) =>
            this.tileRequestHandler = tileRequestHandler;

        public async ValueTask ListenToCameraChangesAsync(Action<MapCamera> cameraChangeHandler) =>
            this.cameraChangeHandler = cameraChangeHandler;

        public async ValueTask ListenToTapsAsync(Func<ScreenPoint, ValueTask> tapHandler) =>
            this.tapHandler = tapHandler;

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
                StyleUrl = this.mapLibreWebMapRendererConfiguration.StyleUrl,
                StyleJson = this.mapLibreWebMapRendererConfiguration.StyleJson,
                Camera = CreateWebCamera(mapCamera),
                MinimumZoom = ZoomScale.ToNative(cameraConstraints.MinimumZoom),
                MaximumZoom = Math.Min(ZoomScale.ToNative(cameraConstraints.MaximumZoom), MaximumNativeZoom),
                MaximumPitch = cameraConstraints.MaximumPitch,
                Bounds = cameraConstraints.Bounds,
                Padding = mapPadding
            };

            this.bridge ??=
                await this.jsRuntime.InvokeAsync<IJSObjectReference>("import", cancellationToken, BridgePath);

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
