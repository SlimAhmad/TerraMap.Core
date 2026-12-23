// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using SkiaSharp;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Blazor.Models.Renderers.Exceptions;
using TerraMap.Markers.Clients.Markers;
using TerraMap.Markers.Models.Routes;
using Xunit;

namespace TerraMap.Blazor.Tests.Acceptance
{
    public abstract partial class WebMapRendererTests
    {
        [Fact]
        public async Task ShouldTrimLineSmoothlyAsync()
        {
            RequireDrawing();

            // given
            var firstPoint = new ScreenPoint(X: 29, Y: 150);
            var middlePoint = new ScreenPoint(X: 257, Y: 150);
            var lastPoint = new ScreenPoint(X: 371, Y: 150);
            await AddLinesAsync();
            await WaitForColorsAsync(SKColors.Red, firstPoint, middlePoint, lastPoint);

            // when
            await TrimLineAsync(mapFeatureId: "remaining", fraction: 0.75, TimeSpan.FromSeconds(4));

            // then
            await WaitForColorsAsync(SKColors.Red, middlePoint, lastPoint);
            await WaitForColorsAsync(SKColors.Blue, firstPoint);
            await WaitForColorsAsync(SKColors.Red, middlePoint);
            await WaitForColorsAsync(SKColors.Blue, firstPoint, middlePoint);
            await WaitForColorsAsync(SKColors.Red, lastPoint);

            // The line can show its first part again.
            await TrimLineAsync(mapFeatureId: "remaining", fraction: 0, TimeSpan.Zero);
            await WaitForColorsAsync(SKColors.Red, firstPoint, middlePoint, lastPoint);
        }

        [Fact]
        public async Task ShouldDrawTravelledPartOfRouteAsync()
        {
            RequireDrawing();

            // given
            var travelledPoint = new ScreenPoint(X: 143, Y: 150);
            var remainingPoint = new ScreenPoint(X: 257, Y: 150);
            await using MarkerClient markerClient = await CreateMarkerClientAsync();

            var markerRoute = new MarkerRoute
            {
                MarkerId = "car",

                Coordinates =
                [
                    CreateCoordinate(latitude: 0, longitude: -15),
                    CreateCoordinate(latitude: 0, longitude: 15)
                ],

                RemainingColor = "#FF0000",
                TravelledColor = "#0000FF",
                Width = 12
            };

            // when
            await markerClient.AddOrModifyRouteAsync(markerRoute, TestContext.Current.CancellationToken);
            await WaitForColorsAsync(SKColors.Red, travelledPoint, remainingPoint);
            await MoveCarAsync(markerClient, longitude: 0);

            // then
            await WaitForColorsAsync(SKColors.Blue, travelledPoint);
            await WaitForColorsAsync(SKColors.Red, remainingPoint);
            await MoveCarAsync(markerClient, longitude: 14);
            await WaitForColorsAsync(SKColors.Blue, travelledPoint, remainingPoint);
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnTrimLineIfFeatureIsNotLineAsync()
        {
            // given
            await AddFeaturesAsync();

            // when
            ValueTask trimLineTask = TrimLineAsync(mapFeatureId: "marker", fraction: 0.5, TimeSpan.Zero);

            // then
            await Assert.ThrowsAsync<WebMapRendererValidationException>(trimLineTask.AsTask);
        }

        private static async ValueTask MoveCarAsync(MarkerClient markerClient, double longitude)
        {
            var marker = new MarkerAnnotation
            {
                Id = "car",
                Coordinate = CreateCoordinate(latitude: 0, longitude),
                ImageId = CarImageId
            };

            await markerClient.AddOrModifyMarkersAsync([marker], TestContext.Current.CancellationToken);
        }

        private async ValueTask TrimLineAsync(string mapFeatureId, double fraction, TimeSpan duration)
        {
            await this.webMapRenderer.TrimLineAsync(
                FeatureSourceId,
                mapFeatureId,
                fraction,
                duration,
                TestContext.Current.CancellationToken);
        }

        private async ValueTask AddLinesAsync()
        {
            var line = new LineString
            {
                Coordinates =
                [
                    CreateCoordinate(latitude: 0, longitude: -20),
                    CreateCoordinate(latitude: 0, longitude: -10),
                    CreateCoordinate(latitude: 0, longitude: 20)
                ]
            };

            await AddLineAsync(FeatureSourceId + "Whole", mapFeatureId: "whole", line, order: 1, color: "#0000FF");
            await AddLineAsync(FeatureSourceId, mapFeatureId: "remaining", line, order: 2, color: "#FF0000");
        }

        private async ValueTask AddLineAsync(
            string mapSourceId,
            string mapFeatureId,
            LineString line,
            int order,
            string color)
        {
            await this.webMapRenderer.AddOrUpdateSourceAsync(
                new MapSource
                {
                    Id = mapSourceId,
                    Type = MapSourceType.Features,
                    Features = [new MapFeature { Id = mapFeatureId, Geometry = line }]
                },
                TestContext.Current.CancellationToken);

            await this.webMapRenderer.AddOrUpdateLayerAsync(
                CreateMapLayer(
                    mapFeatureId,
                    mapSourceId,
                    MapLayerType.Line,
                    order,
                    (MapStyleProperties.LineColor, color),
                    (MapStyleProperties.LineWidth, 12)),
                TestContext.Current.CancellationToken);
        }
    }
}
