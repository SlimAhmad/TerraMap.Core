// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Components;
using Microsoft.Playwright;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Blazor.Views.Components;

namespace TerraMap.Blazor.Tests.Acceptance
{
    /// <summary>
    /// Popups and pins are elements of the page, so these tests also run where the library can't draw.
    /// </summary>
    public abstract partial class WebMapRendererTests
    {
        private const double PixelsPerDegree = 256 * 16 / 360.0;
        private const string PopupSelector = ".terramap-popup";
        private const string PinSelector = ".terramap-pin-content";

        [Fact]
        public async Task ShouldKeepPopupAboveMovingVehicleAsync()
        {
            // given
            await AddFeaturesAsync();
            var featureTransition = new FeatureTransition();
            featureTransition.Duration = TimeSpan.FromSeconds(2);

            this.mapTestSession.ShowMapContent<PopupComponent>(
                (nameof(PopupComponent.MarkerId), "marker"),
                (nameof(PopupComponent.MarkerSourceId), FeatureSourceId),
                (nameof(PopupComponent.Title), "Your driver"),
                (nameof(PopupComponent.Text), "Two minutes away"),
                (nameof(PopupComponent.Distance), 20.0));

            await WaitForPlaceAsync(PopupSelector, x => IsNear(x, center.X), bottom: center.Y - 20);
            double endX = center.X + 10 * PixelsPerDegree;

            // when
            await this.webMapRenderer.MoveFeaturesAsync(
                FeatureSourceId,
                [new MapFeature { Id = "marker", Geometry = CreateCoordinate(latitude: 0, longitude: 10) }],
                featureTransition,
                TestContext.Current.CancellationToken);

            // then
            await WaitForPlaceAsync(
                PopupSelector,
                x => x > center.X + 10 && x < endX - 10,
                bottom: center.Y - 20);

            await WaitForPlaceAsync(PopupSelector, x => IsNear(x, endX), bottom: center.Y - 20);
            await SetCameraAsync(longitude: 10);
            await WaitForPlaceAsync(PopupSelector, x => IsNear(x, center.X), bottom: center.Y - 20);
        }

        [Fact]
        public async Task ShouldHidePopupWithoutItsVehicleAsync()
        {
            // given
            await AddFeaturesAsync();

            this.mapTestSession.ShowMapContent<PopupComponent>(
                (nameof(PopupComponent.MarkerId), "marker"),
                (nameof(PopupComponent.MarkerSourceId), FeatureSourceId),
                (nameof(PopupComponent.Title), "Your driver"));

            await Assertions.Expect(this.page.Locator(PopupSelector)).ToBeVisibleAsync();

            // when
            await this.webMapRenderer.RemoveFeaturesByIdsAsync(
                FeatureSourceId,
                ["marker"],
                TestContext.Current.CancellationToken);

            // then
            await Assertions.Expect(this.page.Locator(PopupSelector)).ToBeHiddenAsync();
        }

        [Fact]
        public async Task ShouldUseOwnPopupWithoutTappingMapAsync()
        {
            // given
            var tappedCoordinates = new ConcurrentQueue<Coordinate>();
            this.webMapRenderer.MapTapped += (_, arguments) => tappedCoordinates.Enqueue(arguments.Coordinate);
            RenderFragment content = builder => builder.AddMarkupContent(sequence: 0, "<b id='driver'>Ada, 4.9</b>");

            this.mapTestSession.ShowMapContent<PopupComponent>(
                (nameof(PopupComponent.Coordinate), CreateCoordinate(latitude: 0, longitude: 0)),
                (nameof(PopupComponent.ChildContent), content));

            ILocator popup = this.page.Locator(PopupSelector);
            await Assertions.Expect(popup).ToBeVisibleAsync();

            // when
            await this.page.Locator("#driver").ClickAsync();
            await popup.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Close" }).ClickAsync();

            // then
            await Assertions.Expect(popup).ToHaveCountAsync(0);
            await TapAsync(new ScreenPoint(X: center.X + 5 * PixelsPerDegree, Y: center.Y));
            await WaitUntilAsync(() => tappedCoordinates.IsEmpty is false);
            tappedCoordinates.Should().ContainSingle();
            VerifyCoordinate(tappedCoordinates.Single(), latitude: 0, longitude: 5);
        }

        [Fact]
        public async Task ShouldChoosePickupPointByTapDragAndKeysAsync()
        {
            // given
            int cameraChangeCount = 0;
            var chosenCoordinates = new ConcurrentQueue<Coordinate>();
            this.webMapRenderer.CameraChanged += (_, _) => cameraChangeCount++;

            this.mapTestSession.ShowMapContent<PinComponent>(
                (nameof(PinComponent.IsMovedByTap), true),
                (nameof(PinComponent.Label), "Pickup point"),
                (nameof(PinComponent.Chosen), EventCallback.Factory.Create<Coordinate>(
                    receiver: this,
                    chosenCoordinates.Enqueue)));

            ILocator pin = this.page.GetByRole(
                AriaRole.Group,
                new PageGetByRoleOptions { Name = "Pickup point" });

            // when
            await WaitForTapAsync(center, chosenCoordinates);
            await WaitForPlaceAsync(PinSelector, x => IsNear(x, center.X), bottom: center.Y);
            await DragPinAsync(moveX: 5 * PixelsPerDegree);
            await WaitUntilAsync(() => chosenCoordinates.Count == 2);

            await WaitForPlaceAsync(
                PinSelector,
                x => IsNear(x, center.X + 5 * PixelsPerDegree),
                bottom: center.Y);

            await pin.FocusAsync();
            await this.page.Keyboard.PressAsync("ArrowLeft");
            await WaitUntilAsync(() => chosenCoordinates.Count == 3);

            // then
            Coordinate[] coordinates = chosenCoordinates.ToArray();
            VerifyCoordinate(coordinates[0], latitude: 0, longitude: 0);
            VerifyCoordinate(coordinates[1], latitude: 0, longitude: 5);
            VerifyCoordinate(coordinates[2], latitude: 0, longitude: 5 - 10 / PixelsPerDegree);
            cameraChangeCount.Should().Be(0);
        }

        private async ValueTask WaitForTapAsync(ScreenPoint screenPoint, ConcurrentQueue<Coordinate> coordinates)
        {
            DateTimeOffset endDate = DateTimeOffset.UtcNow.AddSeconds(10);

            // The page takes a moment to show the pin, and only then does the pin listen to taps.
            while (coordinates.IsEmpty && DateTimeOffset.UtcNow < endDate)
            {
                await TapAsync(screenPoint);
                await Task.Delay(millisecondsDelay: 500, TestContext.Current.CancellationToken);
            }

            coordinates.Should().ContainSingle();
        }

        private async ValueTask DragPinAsync(double moveX)
        {
            LocatorBoundingBoxResult box = await this.page.Locator(PinSelector).BoundingBoxAsync();
            float startX = box.X + box.Width / 2;
            float y = box.Y + box.Height / 2;
            await this.page.Mouse.MoveAsync(startX, y);
            await this.page.Mouse.DownAsync();
            await this.page.Mouse.MoveAsync(startX + (float)moveX, y, new MouseMoveOptions { Steps = 5 });
            await this.page.Mouse.UpAsync();
        }

        private async ValueTask WaitForPlaceAsync(string selector, Func<double, bool> isExpectedX, double bottom)
        {
            DateTimeOffset endDate = DateTimeOffset.UtcNow.AddSeconds(10);
            LocatorBoundingBoxResult box;
            bool isExpected;

            do
            {
                box = await this.page.Locator(selector).BoundingBoxAsync();
                isExpected = isExpectedX(box.X + box.Width / 2) && IsNear(box.Y + box.Height, bottom);
            }
            while (isExpected is false && DateTimeOffset.UtcNow < endDate);

            isExpected.Should().BeTrue($"the element is at {box.X}, {box.Y} with size {box.Width} x {box.Height}");
        }

        private static bool IsNear(double actual, double expected) =>
            Math.Abs(actual - expected) <= 1.5;

        private static void VerifyCoordinate(Coordinate actualCoordinate, double latitude, double longitude)
        {
            actualCoordinate.Latitude.Should().BeApproximately(latitude, precision: 0.15);
            actualCoordinate.Longitude.Should().BeApproximately(longitude, precision: 0.15);
        }
    }
}
