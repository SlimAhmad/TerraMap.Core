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
        private IWebMapRenderer webMapRenderer;

        [Inject]
        public MapTestSession MapTestSession { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        public ValueTask DisposeAsync() =>
            this.webMapRenderer.DisposeAsync();

        protected override void OnInitialized() =>
            this.webMapRenderer = MapTestSession.CreateRenderer(JSRuntime);

        private void CompleteStart() =>
            MapTestSession.Start.TrySetResult(this.webMapRenderer);

        private void FailStart(Exception exception) =>
            MapTestSession.Start.TrySetException(exception);
    }
}
