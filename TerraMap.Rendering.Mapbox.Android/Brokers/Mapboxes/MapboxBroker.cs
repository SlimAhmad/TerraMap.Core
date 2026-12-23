// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Android.Content;
using Android.Net;
using Android.OS;
using Com.Mapbox.Bindgen;
using Com.Mapbox.Common;
using Com.Mapbox.Maps;
using Com.Mapbox.Maps.Plugins.Compass;
using Com.Mapbox.Maps.Plugins.Gestures;
using Com.Mapbox.Maps.Plugins.Scalebar;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Mapbox.Brokers.Mapboxes;
using TerraMap.Rendering.Mapbox.Models.Brokers.Mapboxes.Exceptions;
using TerraMap.Rendering.Mapbox.Models.Renderers;
using TerraMap.Rendering.MapLibre.Styles;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.Mapbox.Android.Brokers.Mapboxes
{
    internal partial class MapboxBroker : IMapboxBroker
    {
        private const double MaximumNativeZoom = 22;
        private readonly MapboxMapRendererConfiguration mapboxMapRendererConfiguration;
        private readonly Handler mainHandler = new Handler(Looper.MainLooper);
        private readonly string mapId = Guid.NewGuid().ToString("N");
        private readonly float density;
        private Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> tileRequestHandler;
        private Action<MapCamera> cameraChangeHandler;
        private Func<ScreenPoint, ValueTask> tapHandler;
        private Action gestureHandler;
        private Action<MapTileFailure> tileFailureHandler;
        private ICancelable cameraSubscription;
        private ICancelable tileFailureSubscription;
        private MapClickListener mapClickListener;
        private GestureListener gestureListener;
        private bool isMapCreated;

        public MapboxBroker(
            MapboxMapRendererConfiguration mapboxMapRendererConfiguration,
            Context context)
        {
            this.mapboxMapRendererConfiguration = mapboxMapRendererConfiguration;
            this.currentSceneStyle = CreateSceneStyle(mapboxMapRendererConfiguration);
            this.styleOptions = MapboxStyleOptions.Create(
                mapboxMapRendererConfiguration.StyleOptions ?? new MapStyleOptions());

            this.density = context.Resources.DisplayMetrics.Density;
            MapboxOptions.AccessToken = mapboxMapRendererConfiguration.AccessToken;

            this.MapView = new MapView(
                context,
                new MapInitOptions(
                    context,
                    MapInitOptions.CompanionField.GetDefaultMapOptions(context),
                    MapInitOptions.CompanionField.DefaultPluginList,
                    cameraOptions: null,
                    textureView: false,
                    styleUri: null));

            // Android draws these above the controls that an app puts over the map. The logo and the
            // attribution stay, because Mapbox's terms require them.
            ScaleBarUtils.GetScaleBar(this.MapView).Enabled = false;
            CompassUtils.GetCompass(this.MapView).Enabled = false;
        }

        internal MapView MapView { get; }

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

        public async ValueTask<bool> SelectIsMapCreatedAsync() =>
            this.isMapCreated;

        public async ValueTask InsertMapAsync(
            MapCamera mapCamera,
            CameraConstraints cameraConstraints,
            MapPadding mapPadding,
            CancellationToken cancellationToken = default)
        {
            TileInterceptor.Add(this.mapId, this.tileRequestHandler);

            // The first tiles can already fail while the style loads.
            await RunAsync(map =>
            {
                this.tileFailureSubscription?.Cancel();

                this.tileFailureSubscription = map.SubscribeMapLoadingError(
                    new TileFailureCallback(mapTileFailure => this.tileFailureHandler?.Invoke(mapTileFailure)));
            },
            cancellationToken);

            await UpdateStyleAsync(this.currentSceneStyle, cancellationToken);

            await RunAsync(map =>
            {
                Check(map.SetBounds(CreateBoundsOptions(cameraConstraints)));
                map.SetCamera(CreateCameraOptions(mapCamera, CreateEdgeInsets(mapPadding)));

                this.cameraSubscription = map.SubscribeCameraChanged(
                    new CameraChangedCallback(() =>
                        this.cameraChangeHandler?.Invoke(CreateMapCamera(map.CameraState))));

                this.mapClickListener = new MapClickListener(point => ReportTap(map.PixelForCoordinate(point)));
                GesturesUtils.AddOnMapClickListener(map, this.mapClickListener);
                this.gestureListener = new GestureListener(() => this.gestureHandler?.Invoke());
                GesturesUtils.AddOnMoveListener(map, this.gestureListener);
                GesturesUtils.AddOnScaleListener(map, this.gestureListener);
                GesturesUtils.AddOnRotateListener(map, this.gestureListener);
                GesturesUtils.AddOnShoveListener(map, this.gestureListener);
            },
            cancellationToken);

            this.isMapCreated = true;
        }

        public async ValueTask DeleteMapAsync(CancellationToken cancellationToken = default)
        {
            this.isMapCreated = false;
            TileInterceptor.Remove(this.mapId);

            await RunAsync(map =>
            {
                this.cameraSubscription?.Cancel();
                this.tileFailureSubscription?.Cancel();
                GesturesUtils.RemoveOnMapClickListener(map, this.mapClickListener);
                GesturesUtils.RemoveOnMoveListener(map, this.gestureListener);
                GesturesUtils.RemoveOnScaleListener(map, this.gestureListener);
                GesturesUtils.RemoveOnRotateListener(map, this.gestureListener);
                GesturesUtils.RemoveOnShoveListener(map, this.gestureListener);
            },
            cancellationToken);
        }

        private async ValueTask LoadStyleAsync(string style, CancellationToken cancellationToken)
        {
            var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            ICancelable errorSubscription = null;

            await RunAsync(map =>
            {
                errorSubscription = map.SubscribeMapLoadingError(
                    new MapLoadingErrorCallback(completion, IsConnected));

                map.LoadStyle(style, new StyleLoadedCallback(completion));
            },
            cancellationToken);

            try
            {
                await completion.Task.WaitAsync(cancellationToken);
            }
            finally
            {
                await RunAsync(_ => errorSubscription.Cancel(), CancellationToken.None);
            }

            await RunAsync(
                map =>
                {
                    Check(map.SetStyleProjection(ParseValue("""{"name":"mercator"}""")));
                    ApplyStyleOptions(map, this.styleOptions);
                },
                cancellationToken);
        }

        // The Mapbox SDK adds the permission that this needs to the app.
        private bool IsConnected()
        {
            var connectivityManager =
                (ConnectivityManager)this.MapView.Context.GetSystemService(Context.ConnectivityService);

            NetworkCapabilities networkCapabilities =
                connectivityManager.GetNetworkCapabilities(connectivityManager.ActiveNetwork);

            return networkCapabilities?.HasCapability(NetCapability.Validated) is true;
        }

        private void ReportTap(ScreenCoordinate screenCoordinate)
        {
            _ = this.tapHandler?.Invoke(new ScreenPoint(
                X: screenCoordinate.GetX() / this.density,
                Y: screenCoordinate.GetY() / this.density));
        }

        // Mapbox only accepts calls from the main thread of the app.
        private async ValueTask RunAsync(Action<MapboxMap> action, CancellationToken cancellationToken)
        {
            await RunAsync(
                map =>
                {
                    action(map);

                    return true;
                },
                cancellationToken);
        }

        private async ValueTask<T> RunAsync<T>(Func<MapboxMap, T> function, CancellationToken cancellationToken)
        {
            if (Looper.MainLooper.IsCurrentThread)
            {
                return function(this.MapView.MapboxMap);
            }

            var completion = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);

            this.mainHandler.Post(() =>
            {
                try
                {
                    completion.SetResult(function(this.MapView.MapboxMap));
                }
                catch (Exception exception)
                {
                    completion.SetException(exception);
                }
            });

            return await completion.Task.WaitAsync(cancellationToken);
        }

        private static Value ParseValue(string json) =>
            (Value)Check(Value.FromJson(json)).Value;

        private static Expected Check(Expected expected)
        {
            return expected.IsError
                ? throw new MapboxRejectionException(expected.Error.ToString())
                : expected;
        }
    }
}
