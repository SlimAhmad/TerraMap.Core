// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Renderers;
using TerraMap.Views.Models.Components;
using TerraMap.Views.Models.Views.MapViews;

namespace TerraMap.Avalonia.Views.Components
{
    public partial class MapComponent
    {
        private IMapRenderer startedRenderer;
        private MapView shownMapView;
        private Task tileChange = Task.CompletedTask;
        private CancellationTokenSource tileChangeTokenSource = new CancellationTokenSource();

        private async void ShowTiles()
        {
            IMapRenderer mapRenderer = this.startedRenderer;

            if (mapRenderer is null)
            {
                return;
            }

            await this.tileChangeTokenSource.CancelAsync();
            this.tileChangeTokenSource = new CancellationTokenSource();
            CancellationToken cancellationToken = this.tileChangeTokenSource.Token;
            Task previousTileChange = this.tileChange;

            try
            {
                this.tileChange = ChangeTilesAsync(previousTileChange, mapRenderer, cancellationToken);
                await this.tileChange;
                FinishLoading();
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // A newer change replaces this one.
            }
            catch (Exception exception)
            {
                ReportFailure(exception);
            }
        }

        private async Task ChangeTilesAsync(
            Task previousTileChange,
            IMapRenderer mapRenderer,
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

        private void FinishLoading()
        {
            if (State is not ComponentState.Content)
            {
                State = ComponentState.Content;
                Ready?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}
