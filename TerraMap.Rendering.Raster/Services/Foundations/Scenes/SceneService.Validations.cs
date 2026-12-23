// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Raster.Geometries;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes.Exceptions;

namespace TerraMap.Rendering.Raster.Services.Foundations.Scenes
{
    internal partial class SceneService
    {
        private static void ValidateMapStateOnAdd(MapState mapState)
        {
            ValidateIsNotNull(mapState, name: "Map state");
            ValidateIsNotNull(mapState.Viewport, name: "Map viewport");
            ValidateMapCamera(mapState.Camera);
            ValidateMapViewport(mapState.Viewport);

            if (mapState.Constraints is not null)
            {
                Validate(
                    (Rule: IsInvalidRange(mapState.Constraints.MinimumZoom, mapState.Constraints.MaximumZoom),
                    Parameter: nameof(CameraConstraints.MaximumZoom)),

                    (Rule: IsInvalidBounds(mapState.Constraints.Bounds),
                    Parameter: nameof(CameraConstraints.Bounds)));
            }
        }

        private static void ValidateMapViewportOnModify(MapViewport mapViewport)
        {
            ValidateIsNotNull(mapViewport, name: "Map viewport");
            ValidateMapViewport(mapViewport);
        }

        private static void ValidateMapViewport(MapViewport mapViewport)
        {
            Validate(
                (Rule: IsInvalidSize(mapViewport.Width), Parameter: nameof(MapViewport.Width)),
                (Rule: IsInvalidSize(mapViewport.Height), Parameter: nameof(MapViewport.Height)),
                (Rule: IsNotPositive(mapViewport.PixelRatio), Parameter: nameof(MapViewport.PixelRatio)));
        }

        private static void ValidateMapCameraOnModify(MapCamera mapCamera, CameraTransition cameraTransition)
        {
            ValidateMapCamera(mapCamera);

            if (cameraTransition is not null && cameraTransition.Type is not CameraTransitionType.Jump)
            {
                throw new NotSupportedSceneException(
                    message: $"Camera transition {cameraTransition.Type} is not supported, use Jump.");
            }
        }

        private static void ValidateMapCamera(MapCamera mapCamera)
        {
            ValidateIsNotNull(mapCamera, name: "Map camera");

            Validate(
                (Rule: IsInvalid(mapCamera.Center), Parameter: nameof(MapCamera.Center)),
                (Rule: IsInvalidSize(mapCamera.Zoom), Parameter: nameof(MapCamera.Zoom)),
                (Rule: IsNotFinite(mapCamera.Bearing), Parameter: nameof(MapCamera.Bearing)));

            if (mapCamera.Pitch != 0)
            {
                throw new NotSupportedSceneException(
                    message: "Pitch is not supported, set it to 0.");
            }
        }

        private static void ValidateMapStateExists(MapState maybeMapState)
        {
            if (maybeMapState is null)
            {
                throw new NotFoundSceneException(message: "Could not find the map, initialize the renderer first.");
            }
        }

        private static void ValidateNumbers(params (double Number, string Parameter)[] numbers)
        {
            Validate(numbers.Select(number =>
                (Rule: IsNotFinite(number.Number), number.Parameter)).ToArray());
        }

        private static void ValidateMapAnchor(MapAnchor mapAnchor)
        {
            ValidateIsNotNull(mapAnchor, name: "Map anchor");
            Validate((Rule: IsInvalid(mapAnchor), Parameter: nameof(MapAnchor)));
        }

        private static void ValidateId(string id) =>
            Validate((Rule: IsInvalid(id), Parameter: "Id"));

        private static void ValidateSceneSourceOnAddOrModify(SceneSource sceneSource)
        {
            ValidateIsNotNull(sceneSource, name: "Map source");
            ValidateIsNotNull(sceneSource.Source, name: "Map source");
            MapSource mapSource = sceneSource.Source;
            ValidateId(mapSource.Id);

            if (mapSource.Type is not (MapSourceType.RasterTiles or MapSourceType.Features))
            {
                throw new NotSupportedSceneException(
                    message: $"Source type {mapSource.Type} is not supported by the raster renderer.");
            }

            if (mapSource.Clustering is not null)
            {
                throw new NotSupportedSceneException(
                    message: "Clustering is not supported by the raster renderer.");
            }

            if (mapSource.Type is MapSourceType.RasterTiles && sceneSource.TileCapabilities is null)
            {
                throw new NotSupportedSceneException(
                    message: "Raster tiles are not supported, the client of the source has no tile provider.");
            }

            if (mapSource.Type is MapSourceType.Features)
            {
                Validate((Rule: IsInvalid(mapSource.Features), Parameter: nameof(MapSource.Features)));
            }
        }

        private static void ValidateSourceTypeIsUnchanged(
            Dictionary<string, SceneSource> sceneSources,
            MapSource mapSource)
        {
            if (sceneSources.TryGetValue(mapSource.Id, out SceneSource maybeSceneSource)
                && maybeSceneSource.Source.Type != mapSource.Type)
            {
                throw new InvalidSceneException(
                    message: $"Source {mapSource.Id} has type {maybeSceneSource.Source.Type}, " +
                        "remove it before adding it with another type.");
            }
        }

        private static void ValidateMapLayerOnAddOrModify(MapLayer mapLayer)
        {
            ValidateIsNotNull(mapLayer, name: "Map layer");

            Validate(
                (Rule: IsInvalid(mapLayer.Id), Parameter: nameof(MapLayer.Id)),
                (Rule: IsInvalid(mapLayer.SourceId), Parameter: nameof(MapLayer.SourceId)),

                (Rule: IsInvalidRange(mapLayer.MinimumZoom, mapLayer.MaximumZoom),
                Parameter: nameof(MapLayer.MaximumZoom)));

            Dictionary<string, object> styleProperties = mapLayer.StyleProperties ?? [];

            foreach (string name in styleProperties.Keys)
            {
                if (LayerStyle.IsSupported(mapLayer.Type, name) is false)
                {
                    throw new NotSupportedSceneException(
                        message: $"Style property {name} is not supported on {mapLayer.Type} layers.");
                }
            }

            Validate(styleProperties.Select(property =>
                (Rule: IsInvalidStyle(property.Key, property.Value), Parameter: property.Key)).ToArray());
        }

        private static void ValidateLayerFitsSource(MapLayer mapLayer, SceneSource sceneSource)
        {
            bool isRasterLayer = mapLayer.Type is MapLayerType.Raster;
            bool isRasterSource = sceneSource.Source.Type is MapSourceType.RasterTiles;

            if (isRasterLayer != isRasterSource)
            {
                throw new NotSupportedSceneException(
                    message: $"{mapLayer.Type} layers can't draw a source of type {sceneSource.Source.Type}.");
            }
        }

        private static void ValidateSourceExists(Dictionary<string, SceneSource> sceneSources, string mapSourceId)
        {
            if (sceneSources.ContainsKey(mapSourceId) is false)
            {
                throw new NotFoundSceneException(message: $"Could not find source with id: {mapSourceId}.");
            }
        }

        private static void ValidateSourceIsNotUsed(List<MapLayer> mapLayers, string mapSourceId)
        {
            MapLayer maybeMapLayer = mapLayers.Find(layer => layer.SourceId == mapSourceId);

            if (maybeMapLayer is not null)
            {
                throw new InvalidSceneException(
                    message: $"Source {mapSourceId} is used by layer {maybeMapLayer.Id}, remove the layer first.");
            }
        }

        private static void ValidateLayerExists(List<MapLayer> mapLayers, string mapLayerId)
        {
            if (mapLayers.Exists(layer => layer.Id == mapLayerId) is false)
            {
                throw new NotFoundSceneException(message: $"Could not find layer with id: {mapLayerId}.");
            }
        }

        private static void ValidateIsNotNull(object value, string name)
        {
            if (value is null)
            {
                throw new NullSceneException(message: $"{name} is null.");
            }
        }

        private static dynamic IsInvalid(string text) => new
        {
            Condition = string.IsNullOrWhiteSpace(text),
            Message = "Text is required"
        };

        private static dynamic IsInvalid(MapAnchor mapAnchor) => new
        {
            Condition = mapAnchor.Coordinate is null
                ? string.IsNullOrWhiteSpace(mapAnchor.SourceId) || string.IsNullOrWhiteSpace(mapAnchor.FeatureId)
                : IsValidCoordinate(mapAnchor.Coordinate) is false,

            Message = "Valid coordinate, or ids of a source and a feature, are required"
        };

        private static dynamic IsInvalid(Coordinate coordinate) => new
        {
            Condition = IsValidCoordinate(coordinate) is false,
            Message = "Latitude must be between -90 and 90, and longitude between -180 and 180"
        };

        private static dynamic IsInvalid(List<MapFeature> mapFeatures) => new
        {
            Condition = mapFeatures is null
                || mapFeatures.Exists(feature => feature is null
                    || string.IsNullOrWhiteSpace(feature.Id)
                    || IsValidGeometry(feature.Geometry) is false),

            Message = "Every feature must have an id and a valid geometry"
        };

        private static dynamic IsInvalidSize(double number) => new
        {
            Condition = double.IsFinite(number) is false || number < 0,
            Message = "Value must be 0 or more"
        };

        private static dynamic IsNotPositive(double number) => new
        {
            Condition = double.IsFinite(number) is false || number <= 0,
            Message = "Value must be more than 0"
        };

        private static dynamic IsNotFinite(double number) => new
        {
            Condition = double.IsFinite(number) is false,
            Message = "Value must be a finite number"
        };

        private static dynamic IsInvalidRange(double minimum, double maximum) => new
        {
            Condition = double.IsFinite(minimum) is false || double.IsFinite(maximum) is false
                || minimum < 0 || maximum <= minimum,

            Message = "Value must be more than the minimum zoom, and the minimum zoom must be 0 or more"
        };

        private static dynamic IsInvalidBounds(CoordinateBounds bounds) => new
        {
            Condition = bounds is not null
                && (!(bounds.South < bounds.North) || !(bounds.West < bounds.East)
                    || bounds.South >= MaximumLatitude || bounds.North <= -MaximumLatitude),

            Message = "South must be below north, and west must be below east"
        };

        private static dynamic IsInvalidStyle(string name, object value) => new
        {
            Condition = LayerStyle.IsValid(name, value) is false,
            Message = "Value is not valid for this style property"
        };

        private static bool IsValidGeometry(IGeometry geometry)
        {
            return geometry switch
            {
                Coordinate coordinate => IsValidCoordinate(coordinate),
                LineString lineString => AreValidCoordinates(lineString.Coordinates, minimumCount: 2),
                Polygon polygon => IsValidPolygon(polygon),

                MultiPolygon multiPolygon =>
                    multiPolygon.Polygons is not null && multiPolygon.Polygons.TrueForAll(IsValidPolygon),

                _ => false
            };
        }

        private static bool IsValidPolygon(Polygon polygon)
        {
            return polygon is not null
                && polygon.GetRings().All(ring => AreValidCoordinates(ring, minimumCount: 3));
        }

        private static bool AreValidCoordinates(List<Coordinate> coordinates, int minimumCount)
        {
            return coordinates is not null
                && coordinates.Count >= minimumCount
                && coordinates.TrueForAll(IsValidCoordinate);
        }

        private static bool IsValidCoordinate(Coordinate coordinate)
        {
            return coordinate is not null
                && coordinate.Latitude is >= -90 and <= 90
                && coordinate.Longitude is >= -180 and <= 180;
        }

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidSceneException =
                new InvalidSceneException(
                    message: "Map is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSceneException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSceneException.ThrowIfContainsErrors();
        }
    }
}
