// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;

namespace TerraMap.Blazor.Tests.Acceptance
{
    public abstract partial class WebMapRendererTests
    {
        private const string FollowedFeatureId = "marker";

        [Fact]
        public async Task ShouldFollowFeatureUntilUserMovesMapAsync()
        {
            // given
            int gestureCount = 0;
            MapCamera actualMapCamera = CreateMapCamera(longitude: 0);
            var middleLongitudes = new List<double>();
            this.webMapRenderer.MapGestured += (_, _) => Interlocked.Increment(ref gestureCount);

            this.webMapRenderer.CameraChanged += (_, arguments) =>
            {
                actualMapCamera = arguments.Camera;
                double longitude = arguments.Camera.Center.Longitude;

                if (longitude is > 11 and < 19)
                {
                    middleLongitudes.Add(longitude);
                }
            };

            // when
            await FollowFeatureAsync();
            await AddFeaturesAsync();
            await WaitUntilAsync(() => actualMapCamera.Zoom is > 4.99 and < 5.01);
            await MoveFollowedFeatureAsync(longitude: 10, rotation: 90, TimeSpan.Zero);
            await WaitUntilAsync(() => IsAt(longitude: 10) && actualMapCamera.Bearing is > 89.9 and < 90.1);
            await MoveFollowedFeatureAsync(longitude: 20, rotation: 90, TimeSpan.FromSeconds(1));
            await WaitUntilAsync(() => IsAt(longitude: 20));
            int gestureCountWhileFollowing = gestureCount;
            await DragMapAsync(moveX: 60);
            await WaitUntilAsync(() => gestureCount > 0);

            // The map glides on for a moment.
            await Task.Delay(millisecondsDelay: 1500, TestContext.Current.CancellationToken);
            await MoveFollowedFeatureAsync(longitude: 40, rotation: 90, TimeSpan.Zero);
            await Task.Delay(millisecondsDelay: 500, TestContext.Current.CancellationToken);

            // then
            middleLongitudes.Should().NotBeEmpty();
            gestureCountWhileFollowing.Should().Be(0);
            actualMapCamera.Center.Longitude.Should().BeInRange(minimumValue: 10, maximumValue: 30);

            bool IsAt(double longitude) =>
                Math.Abs(actualMapCamera.Center.Longitude - longitude) < 0.001;
        }

        [Fact]
        public async Task ShouldStopFollowingFeatureAsync()
        {
            // given
            MapCamera actualMapCamera = CreateMapCamera(longitude: 0);
            this.webMapRenderer.CameraChanged += (_, arguments) => actualMapCamera = arguments.Camera;
            await AddFeaturesAsync();
            await FollowFeatureAsync();
            await WaitUntilAsync(() => actualMapCamera.Zoom is > 4.99 and < 5.01);

            // when
            await this.webMapRenderer.StopFollowingAsync(TestContext.Current.CancellationToken);
            await MoveFollowedFeatureAsync(longitude: 10, rotation: 0, TimeSpan.Zero);
            await Task.Delay(millisecondsDelay: 500, TestContext.Current.CancellationToken);

            // then
            actualMapCamera.Center.Longitude.Should().BeApproximately(expectedValue: 0, precision: 0.001);
        }

        private async ValueTask FollowFeatureAsync()
        {
            await this.webMapRenderer.FollowFeatureAsync(
                FeatureSourceId,
                FollowedFeatureId,
                new FeatureCamera { Zoom = 5, Pitch = 30, BearingPropertyName = "rotation" },
                TestContext.Current.CancellationToken);
        }

        private async ValueTask MoveFollowedFeatureAsync(double longitude, double rotation, TimeSpan duration)
        {
            var mapFeature = new MapFeature
            {
                Id = FollowedFeatureId,
                Geometry = CreateCoordinate(latitude: 0, longitude),
                Properties = new Dictionary<string, object> { ["rotation"] = rotation }
            };

            var featureTransition = new FeatureTransition
            {
                Duration = duration,
                RotationPropertyName = "rotation"
            };

            await this.webMapRenderer.MoveFeaturesAsync(
                FeatureSourceId,
                [mapFeature],
                featureTransition,
                TestContext.Current.CancellationToken);
        }
    }
}
