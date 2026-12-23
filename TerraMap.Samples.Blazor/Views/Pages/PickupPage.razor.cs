// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Blazor;
using TerraMap.Samples.Blazor.Brokers.Maps;
using TerraMap.Views.Services.Views.MapViews;

namespace TerraMap.Samples.Blazor.Views.Pages
{
    /// <summary>
    /// Lets the user choose a pickup point, and asks for a confirmation in a popup with its own
    /// content and colors.
    /// </summary>
    public partial class PickupPage : ComponentBase, IAsyncDisposable
    {
        private IWebMapRenderer webMapRenderer;
        private IMapViewService mapViewService;
        private MapCamera mapCamera;
        private string mapSourceId;
        private Coordinate pickupCoordinate;
        private bool isAsking;
        private string status = "No pickup point yet";

        [Inject]
        public MapBroker MapBroker { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        public ValueTask DisposeAsync() =>
            this.webMapRenderer.DisposeAsync();

        protected override void OnInitialized()
        {
            this.mapCamera = new MapCamera
            {
                Center = new Coordinate { Latitude = 6.440, Longitude = 3.411 },
                Zoom = 14
            };

            this.webMapRenderer = MapBroker.CreateWebMapRenderer(JSRuntime);
            this.mapViewService = MapBroker.CreateMapViewService(MapBroker.StreetSourceId);
            this.mapSourceId = MapBroker.StyleUrl is null ? MapBroker.StreetSourceId : null;
        }

        private void MovePickup(Coordinate coordinate)
        {
            this.pickupCoordinate = coordinate;
            this.isAsking = false;
        }

        // An app would look up the address of the coordinate here.
        private void AskToConfirm(Coordinate coordinate)
        {
            this.isAsking = true;
            this.status = $"Chosen: {coordinate.Latitude:F5}, {coordinate.Longitude:F5}";
        }

        private void Confirm()
        {
            this.isAsking = false;

            this.status =
                $"Confirmed: {this.pickupCoordinate.Latitude:F5}, {this.pickupCoordinate.Longitude:F5}";
        }

        private void ShowFailure(Exception exception) =>
            this.status = (exception.InnerException ?? exception).Message;
    }
}
