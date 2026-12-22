// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Views.Models.Components;
using TerraMap.Views.Models.Views.MapViews;
using TerraMap.Views.Services.Views.MapViews;

namespace TerraMap.Blazor.Views.Components
{
    public partial class MapComponent
    {
        private IWebMapRenderer shownRenderer;
        private IWebMapRenderer startedRenderer;
        private IMapViewService shownMapViewService;
        private string shownMapSourceId;
        private MapView shownMapView;
        private Task tileChange = Task.CompletedTask;
        private CancellationTokenSource tileChangeTokenSource = new CancellationTokenSource();

        private async Task ShowTilesAsync()
        {
            IWebMapRenderer mapRenderer = this.startedRenderer;

            if (mapRenderer is null)
            {
                return;
            }

            this.shownMapViewService = MapViewService;
            this.shownMapSourceId = MapSourceId;
            CancellationTokenSource previousTokenSource = this.tileChangeTokenSource;
            this.tileChangeTokenSource = new CancellationTokenSource();
            CancellationToken cancellationToken = this.tileChangeTokenSource.Token;

            try
            {
                Task newTileChange = ChangeTilesAsync(this.tileChange, mapRenderer, cancellationToken);
                this.tileChange = newTileChange;
                await previousTokenSource.CancelAsync();
                await newTileChange;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // A newer change replaces this one.
                return;
            }
            catch (Exception exception)
            {
                await ReportFailureAsync(exception);

                return;
            }

            await FinishLoadingAsync();
        }

        private async Task ChangeTilesAsync(
            Task previousTileChange,
            IWebMapRenderer mapRenderer,
            CancellationToken cancellationToken)
        {
            await previousTileChange.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing
                | ConfigureAwaitOptions.ContinueOnCapturedContext);

            cancellationToken.ThrowIfCancellationRequested();
            MapView newMapView = await RetrieveMapViewAsync(cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();

            if (newMapView is not null)
            {
                await mapRenderer.AddOrUpdateSourceAsync(newMapView.Source);
                await mapRenderer.AddOrUpdateLayerAsync(newMapView.Layer);
            }

            if (mapRenderer == this.startedRenderer)
            {
                MapView oldMapView = this.shownMapView;
                this.shownMapView = newMapView;

                if (oldMapView is not null && oldMapView.Source.Id != newMapView?.Source.Id)
                {
                    await mapRenderer.RemoveLayerByIdAsync(oldMapView.Layer.Id);
                    await mapRenderer.RemoveSourceByIdAsync(oldMapView.Source.Id);
                }
            }
        }

        private async ValueTask<MapView> RetrieveMapViewAsync(CancellationToken cancellationToken)
        {
            return MapViewService is null || MapSourceId is null
                ? null
                : await MapViewService.RetrieveMapViewAsync(MapSourceId, cancellationToken);
        }

        private async ValueTask FinishLoadingAsync()
        {
            if (State is not ComponentState.Content)
            {
                State = ComponentState.Content;
                await Ready.InvokeAsync();
            }
        }
    }
}
