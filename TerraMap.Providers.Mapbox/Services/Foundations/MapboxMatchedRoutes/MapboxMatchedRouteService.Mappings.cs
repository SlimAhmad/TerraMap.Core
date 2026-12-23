// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxMatchedRoutes
{
    internal partial class MapboxMatchedRouteService
    {
        private const string SuccessCode = "Ok";
        private const string NoMatchCode = "NoMatch";
        private const string NoSegmentCode = "NoSegment";
        private const double DefaultRadiusInMeters = 5;
        private const double MaximumRadiusInMeters = 50;

        private static string MapToMapboxCoordinates(IEnumerable<Coordinate> coordinates)
        {
            return string.Join(";", coordinates.Select(coordinate =>
                string.Create(
                    CultureInfo.InvariantCulture,
                    $"{coordinate.Longitude:0.#######},{coordinate.Latitude:0.#######}")));
        }

        // Mapbox needs a rising time in whole seconds for each point, or none at all.
        private static string MapToMapboxTimestamps(List<TracePoint> tracePoints)
        {
            List<long?> timestamps =
                tracePoints.Select(point => point.RecordedAt?.ToUnixTimeSeconds()).ToList();

            bool isRising = timestamps.Zip(timestamps.Skip(1)).All(pair => pair.First < pair.Second);

            return isRising ? string.Join(";", timestamps) : null;
        }

        private static string MapToMapboxRadiuses(List<TracePoint> tracePoints)
        {
            return tracePoints.TrueForAll(point => point.AccuracyInMeters is null)
                ? null
                : string.Join(";", tracePoints.Select(point =>
                    Math.Min(point.AccuracyInMeters ?? DefaultRadiusInMeters, MaximumRadiusInMeters)
                        .ToString("0.##", CultureInfo.InvariantCulture)));
        }

        // Mapbox says that the trace matches no roads with a code instead of a match.
        private static List<MatchedRoute> MapToMatchedRoutes(MapboxMatchResponse mapboxMatchResponse)
        {
            return mapboxMatchResponse.Code is SuccessCode
                ? mapboxMatchResponse.Matchings.Select((mapboxMatching, index) =>
                    MapToMatchedRoute(mapboxMatching, index, mapboxMatchResponse.Tracepoints)).ToList()
                : [];
        }

        private static MatchedRoute MapToMatchedRoute(
            MapboxMatching mapboxMatching,
            int matchingIndex,
            List<MapboxTracepoint> mapboxTracepoints)
        {
            return new MatchedRoute
            {
                Path = MapToLineString(mapboxMatching.Geometry),
                DistanceInMeters = mapboxMatching.Distance,
                Duration = TimeSpan.FromSeconds(mapboxMatching.Duration),
                Confidence = mapboxMatching.Confidence,
                Points = MapToMatchedPoints(mapboxTracepoints, matchingIndex)
            };
        }

        // A point that Mapbox left out as an outlier is null.
        private static List<MatchedPoint> MapToMatchedPoints(
            List<MapboxTracepoint> mapboxTracepoints,
            int matchingIndex)
        {
            return mapboxTracepoints.Index()
                .Where(point => point.Item is not null && point.Item.MatchingsIndex == matchingIndex)
                    .Select(point => MapToMatchedPoint(point.Item, point.Index))
                        .ToList();
        }

        private static MatchedPoint MapToMatchedPoint(MapboxTracepoint mapboxTracepoint, int traceIndex)
        {
            return new MatchedPoint
            {
                TraceIndex = traceIndex,
                Coordinate = MapToCoordinate(mapboxTracepoint.Location),
                RoadName = string.IsNullOrWhiteSpace(mapboxTracepoint.Name) ? null : mapboxTracepoint.Name
            };
        }

        private static LineString MapToLineString(MapboxGeometry mapboxGeometry) =>
            new LineString { Coordinates = mapboxGeometry.Coordinates.Select(MapToCoordinate).ToList() };

        private static Coordinate MapToCoordinate(double[] position) =>
            new Coordinate { Latitude = position[1], Longitude = position[0] };
    }
}
