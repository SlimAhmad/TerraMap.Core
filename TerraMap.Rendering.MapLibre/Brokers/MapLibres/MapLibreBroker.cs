// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Models.Renderers;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.MapLibre.Styles;
using TerraMap.Rendering.MapLibre.Styles.Models;
using Native = Maplibre.NativeFfi;

namespace TerraMap.Rendering.MapLibre.Brokers.MapLibres
{
    internal partial class MapLibreBroker : IMapLibreBroker
    {
        private readonly MapLibreMapRendererConfiguration mapLibreMapRendererConfiguration;
        private readonly SemaphoreSlim frameSemaphore = new SemaphoreSlim(initialCount: 0);
        private Action redrawHandler;
        private Action<MapTileFailure> tileFailureHandler;
        private Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> tileRequestHandler;
        private Native.GpuDeviceHandle gpuDevice;
        private Native.RuntimeHandle runtime;
        private Native.MapHandle map;
        private double pixelRatio;

        public MapLibreBroker(MapLibreMapRendererConfiguration mapLibreMapRendererConfiguration)
        {
            this.mapLibreMapRendererConfiguration = mapLibreMapRendererConfiguration;
            this.currentSceneStyle = CreateSceneStyle(mapLibreMapRendererConfiguration);
        }

        public async ValueTask ListenToRedrawsAsync(Action redrawHandler) =>
            this.redrawHandler = redrawHandler;

        public async ValueTask ListenToTileFailuresAsync(Action<MapTileFailure> tileFailureHandler) =>
            this.tileFailureHandler = tileFailureHandler;

        public async ValueTask ListenToTileRequestsAsync(
            Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> tileRequestHandler) =>
            this.tileRequestHandler = tileRequestHandler;

        public async ValueTask<bool> SelectIsMapCreatedAsync() =>
            this.map is not null;

        public async ValueTask InsertMapAsync(MapViewport mapViewport)
        {
            Native.LogicalExtent extent = CreateExtent(mapViewport);

            var runtimeOptions = new Native.RuntimeOptions
            {
                UserAgent = this.mapLibreMapRendererConfiguration.UserAgent ?? string.Empty
            };

            var renderAttachOptions = new Native.RenderAttachOptions
            {
                Driver = Native.RenderDriverKind.CoreWorker,
                FrameWake = new Native.Wake(() => this.frameSemaphore.Release()),
                RedrawWake = new Native.Wake(() => this.redrawHandler())
            };

            this.gpuDevice = Native.GpuDeviceHandle.Create();
            this.runtime = Native.RuntimeHandle.Create(runtimeOptions);
            await this.runtime.SetResourceProviderAsync(CreateResourceProvider());
            await this.runtime.SetEventHandlerAsync(new Native.RuntimeEventHandler(ReportTileFailures));

            Native.MapHandle newMap = this.runtime.CreateMap(
                new Native.MapCreateOptions
                {
                    InitialExtent = extent,
                    MapMode = Native.MapMode.Continuous,
                    EventMask = Native.RuntimeEventFlag.MapTileAction
                });

            await newMap.Ready;

            await newMap.AttachTargetAsync(
                new Native.RenderTarget.Offscreen(
                    new Native.OffscreenTarget(new Native.LogicalSize(extent.Width, extent.Height))),
                this.gpuDevice,
                renderAttachOptions);

            this.map = newMap;
            this.pixelRatio = mapViewport.PixelRatio;
        }

        public async ValueTask UpdateLimitsAsync(CameraConstraints cameraConstraints, MapPadding mapPadding)
        {
            var mapOptions = new Native.MapOptions
            {
                Padding = new Native.EdgeInsets(
                    mapPadding.Top,
                    mapPadding.Left,
                    mapPadding.Bottom,
                    mapPadding.Right),

                Bounds = CreateBounds(cameraConstraints.Bounds),
                Unbounded = cameraConstraints.Bounds is null,
                MinZoom = ZoomScale.ToNative(cameraConstraints.MinimumZoom),
                MaxZoom = ZoomScale.ToNative(cameraConstraints.MaximumZoom),
                MaxPitch = new Native.PitchLimit.Fixed(cameraConstraints.MaximumPitch),
                BearingLimit = new Native.BearingLimit.Free()
            };

            await this.map.SetOptionsAsync(mapOptions);
        }

        public async ValueTask UpdateViewportAsync(MapViewport mapViewport)
        {
            await this.map.ResizeAsync(CreateExtent(mapViewport));
            this.pixelRatio = mapViewport.PixelRatio;
        }

        public async ValueTask<SceneImage> SelectFrameAsync(CancellationToken cancellationToken = default)
        {
            this.map.DemandFrame(new Native.FrameDemand());
            await this.frameSemaphore.WaitAsync(cancellationToken);
            this.map.DrainFrameResults();
            Native.TextureReadbackResult frame = await this.map.ReadTextureAsync();

            return new SceneImage
            {
                Width = (int)frame.Info.Width,
                Height = (int)frame.Info.Height,
                RowLength = (int)frame.Info.Stride,
                Pixels = ImmutableCollectionsMarshal.AsArray(frame.Data),
                PixelRatio = this.pixelRatio
            };
        }

        public async ValueTask DeleteMapAsync()
        {
            await (this.map?.ReleaseAsync() ?? Task.CompletedTask);
            await (this.runtime?.ReleaseAsync() ?? Task.CompletedTask);
            this.gpuDevice?.Dispose();
            this.map = null;
            this.runtime = null;
            this.gpuDevice = null;
        }

        // MapLibre writes the status of the answer only to its log.
        private void ReportTileFailures(Native.RuntimeEvent[] runtimeEvents)
        {
            foreach (Native.RuntimeEvent runtimeEvent in runtimeEvents)
            {
                if (runtimeEvent.Payload is Native.RuntimeEvent.PayloadValue.TileAction tileAction
                    && tileAction.Value.Operation is Native.TileOperation.Error)
                {
                    var mapTileFailure = new MapTileFailure();
                    mapTileFailure.SourceId = tileAction.Value.SourceId;
                    this.tileFailureHandler?.Invoke(mapTileFailure);
                }
            }
        }

        private static Native.LogicalExtent CreateExtent(MapViewport mapViewport)
        {
            return new Native.LogicalExtent(
                Width: (uint)mapViewport.Width,
                Height: (uint)mapViewport.Height,
                ScaleFactor: mapViewport.PixelRatio);
        }
    }
}
