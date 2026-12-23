// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Renderers;
using TerraMap.Markers.Models.Configurations;
using TerraMap.Markers.Services.Orchestrations.Markers;

namespace TerraMap.Markers.Clients.Markers
{
    /// <summary>
    /// Shows markers on one map, and moves them smoothly. The app adds the images of the markers to
    /// the renderer. Dispose the client before the renderer.
    /// </summary>
    public partial class MarkerClient : IMarkerClient
    {
        private const int MaximumFramesPerSecond = 120;
        private readonly IMarkerOrchestrationService markerOrchestrationService;
        private readonly TimeSpan frameDuration;
        private readonly SemaphoreSlim markerSemaphore = new SemaphoreSlim(initialCount: 1, maxCount: 1);
        private readonly CancellationTokenSource movementCancellationTokenSource = new CancellationTokenSource();
        private Task movementTask = Task.CompletedTask;
        private bool isMoving;

        public MarkerClient(IMapRenderer mapRenderer, MarkerConfiguration markerConfiguration = null)
            : this(
                ConfigureDependencies(mapRenderer, markerConfiguration ?? new MarkerConfiguration())
                    .GetRequiredService<IMarkerOrchestrationService>(),
                markerConfiguration ?? new MarkerConfiguration())
        { }

        internal MarkerClient(
            IMarkerOrchestrationService markerOrchestrationService,
            MarkerConfiguration markerConfiguration)
        {
            this.markerOrchestrationService = markerOrchestrationService;

            int framesPerSecond =
                Math.Clamp(markerConfiguration.FramesPerSecond, min: 1, max: MaximumFramesPerSecond);

            this.frameDuration = TimeSpan.FromSeconds(1.0 / framesPerSecond);
        }

        public ValueTask AddOrModifyMarkersAsync(
            List<MarkerAnnotation> markers,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask RemoveMarkerByIdAsync(string markerId, CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask DisposeAsync() =>
            throw new NotImplementedException();
    }
}
