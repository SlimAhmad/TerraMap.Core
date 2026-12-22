// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using TerraMap.Blazor.Tests.Acceptance.Models.MapTestSessions;

namespace TerraMap.Blazor.Tests.Acceptance.Views.Pages
{
    public partial class MapTestPage : ComponentBase, IAsyncDisposable
    {
        private MapLibreWebMapRenderer mapLibreWebMapRenderer;

        [Inject]
        public MapTestSession MapTestSession { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        public ValueTask DisposeAsync() =>
            this.mapLibreWebMapRenderer.DisposeAsync();

        protected override void OnInitialized()
        {
            this.mapLibreWebMapRenderer =
                new MapLibreWebMapRenderer(MapTestSession.RendererConfiguration, JSRuntime);
        }

        private void CompleteStart() =>
            MapTestSession.Start.TrySetResult(this.mapLibreWebMapRenderer);

        private void FailStart(Exception exception) =>
            MapTestSession.Start.TrySetException(exception);
    }
}
