// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Com.Mapbox.Android.Gestures;
using Com.Mapbox.Bindgen;
using Com.Mapbox.Geojson;
using Com.Mapbox.Maps;
using Com.Mapbox.Maps.Plugins.Gestures;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Mapbox.Models.Brokers.Mapboxes.Exceptions;

namespace TerraMap.Rendering.Mapbox.Android.Brokers.Mapboxes
{
    internal partial class MapboxBroker
    {
        private sealed class CameraChangedCallback(Action action) : Java.Lang.Object, ICameraChangedCallback
        {
            public void Run(CameraChanged cameraChanged) =>
                action();
        }

        private sealed class MapClickListener(Action<Point> action) : Java.Lang.Object, IOnMapClickListener
        {
            public bool OnMapClick(Point point)
            {
                action(point);

                return false;
            }
        }

        private sealed class GestureListener(Action action)
            : Java.Lang.Object, IOnMoveListener, IOnScaleListener, IOnRotateListener, IOnShoveListener
        {
            public void OnMoveBegin(MoveGestureDetector detector) =>
                action();

            public bool OnMove(MoveGestureDetector detector) =>
                false;

            public void OnMoveEnd(MoveGestureDetector detector)
            { }

            public void OnScaleBegin(StandardScaleGestureDetector detector) =>
                action();

            public void OnScale(StandardScaleGestureDetector detector)
            { }

            public void OnScaleEnd(StandardScaleGestureDetector detector)
            { }

            public void OnRotateBegin(RotateGestureDetector detector) =>
                action();

            public void OnRotate(RotateGestureDetector detector)
            { }

            public void OnRotateEnd(RotateGestureDetector detector)
            { }

            public void OnShoveBegin(ShoveGestureDetector detector) =>
                action();

            public void OnShove(ShoveGestureDetector detector)
            { }

            public void OnShoveEnd(ShoveGestureDetector detector)
            { }
        }

        private sealed class StyleLoadedCallback(TaskCompletionSource completion)
            : Java.Lang.Object, Style.IOnStyleLoaded
        {
            public void OnStyleLoaded(Style style) =>
                completion.TrySetResult();
        }

        private sealed class MapLoadingErrorCallback(TaskCompletionSource completion, Func<bool> isConnected)
            : Java.Lang.Object, IMapLoadingErrorCallback
        {
            public void Run(MapLoadingError mapLoadingError)
            {
                // The map still works when a tile, a sprite or a glyph can't be loaded.
                if (mapLoadingError.Type.Equals(MapLoadingErrorType.Style))
                {
                    completion.TrySetException(isConnected()
                        ? new MapboxException(mapLoadingError.Message)
                        : new MapboxConnectionException(mapLoadingError.Message));
                }
            }
        }

        private sealed class TileFailureCallback(Action<MapTileFailure> action)
            : Java.Lang.Object, IMapLoadingErrorCallback
        {
            public void Run(MapLoadingError mapLoadingError)
            {
                if (mapLoadingError.Type.Equals(MapLoadingErrorType.Tile)
                    || mapLoadingError.Type.Equals(MapLoadingErrorType.Source))
                {
                    var mapTileFailure = new MapTileFailure();
                    mapTileFailure.SourceId = mapLoadingError.SourceId;
                    action(mapTileFailure);
                }
            }
        }

        private sealed class FeaturesCallback(TaskCompletionSource<Expected> completion)
            : Java.Lang.Object, IQueryRenderedFeaturesCallback
        {
            public void Run(Expected features) =>
                completion.TrySetResult(features);
        }
    }
}
