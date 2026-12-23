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
using TerraMap.Providers.Osrm.Models.Brokers.Osrms;

namespace TerraMap.Providers.Osrm.Services.Foundations.OsrmMatchedRoutes
{
    internal partial class OsrmMatchedRouteService
    {
        private const string SuccessCode = "Ok";
        private const string NoMatchCode = "NoMatch";
        private const string NoSegmentCode = "NoSegment";
        private const double DefaultRadiusInMeters = 5;

        private static string MapToOsrmCoordinates(IEnumerable<Coordinate> coordinates)
        {
            return string.Join(";", coordinates.Select(coordinate =>
                string.Create(
                    CultureInfo.InvariantCulture,
                    $"{coordinate.Longitude:0.#######},{coordinate.Latitude:0.#######}")));
        }

        // OSRM needs a rising time in whole seconds for each point, or none at all.
        private static string MapToOsrmTimestamps(List<TracePoint> tracePoints)
        {
            List<long?> timestamps =
                tracePoints.Select(point => point.RecordedAt?.ToUnixTimeSeconds()).ToList();

            bool isRising = timestamps.Zip(timestamps.Skip(1)).All(pair => pair.First < pair.Second);

            return isRising ? string.Join(";", timestamps) : null;
        }

        private static string MapToOsrmRadiuses(List<TracePoint> tracePoints)
        {
            return tracePoints.TrueForAll(point => point.AccuracyInMeters is null)
                ? null
                : string.Join(";", tracePoints.Select(point =>
                    (point.AccuracyInMeters ?? DefaultRadiusInMeters)
                        .ToString("0.##", CultureInfo.InvariantCulture)));
        }

        // OSRM says that the trace matches no roads with a code instead of a match.
        private static List<MatchedRoute> MapToMatchedRoutes(OsrmMatchResponse osrmMatchResponse)
        {
            return osrmMatchResponse.Code is SuccessCode
                ? osrmMatchResponse.Matchings.Select((osrmMatching, index) =>
                    MapToMatchedRoute(osrmMatching, index, osrmMatchResponse.Tracepoints)).ToList()
                : [];
        }

        private static MatchedRoute MapToMatchedRoute(
            OsrmMatching osrmMatching,
            int matchingIndex,
            List<OsrmTracepoint> osrmTracepoints)
        {
            return new MatchedRoute
            {
                Path = MapToLineString(osrmMatching.Geometry),
                DistanceInMeters = osrmMatching.Distance,
                Duration = TimeSpan.FromSeconds(osrmMatching.Duration),
                Confidence = osrmMatching.Confidence,
                Points = MapToMatchedPoints(osrmTracepoints, matchingIndex)
            };
        }

        // A point that OSRM left out as an outlier is null.
        private static List<MatchedPoint> MapToMatchedPoints(
            List<OsrmTracepoint> osrmTracepoints,
            int matchingIndex)
        {
            return osrmTracepoints.Index()
                .Where(point => point.Item is not null && point.Item.MatchingsIndex == matchingIndex)
                    .Select(point => MapToMatchedPoint(point.Item, point.Index))
                        .ToList();
        }

        private static MatchedPoint MapToMatchedPoint(OsrmTracepoint osrmTracepoint, int traceIndex)
        {
            return new MatchedPoint
            {
                TraceIndex = traceIndex,
                Coordinate = MapToCoordinate(osrmTracepoint.Location),
                RoadName = string.IsNullOrWhiteSpace(osrmTracepoint.Name) ? null : osrmTracepoint.Name
            };
        }

        private static LineString MapToLineString(OsrmGeometry osrmGeometry) =>
            new LineString { Coordinates = osrmGeometry.Coordinates.Select(MapToCoordinate).ToList() };

        private static Coordinate MapToCoordinate(double[] position) =>
            new Coordinate { Latitude = position[1], Longitude = position[0] };
    }
}
