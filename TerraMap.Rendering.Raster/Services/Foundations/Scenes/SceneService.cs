// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Raster.Brokers.Geometries;
using TerraMap.Rendering.Raster.Brokers.Loggings;
using TerraMap.Rendering.Raster.Brokers.Scenes;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.Raster.Services.Foundations.Scenes
{
    internal partial class SceneService : ISceneService
    {
        private const double MaximumLatitude = 85.0511287798066;
        private const double DefaultMaximumZoom = 22;
        private readonly ISceneBroker sceneBroker;
        private readonly IGeometryBroker geometryBroker;
        private readonly ILoggingBroker loggingBroker;

        public SceneService(
            ISceneBroker sceneBroker,
            IGeometryBroker geometryBroker,
            ILoggingBroker loggingBroker)
        {
            this.sceneBroker = sceneBroker;
            this.geometryBroker = geometryBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask AddStateAsync(MapState mapState, CancellationToken cancellationToken = default) =>
            throw new System.NotImplementedException();
    }
}
