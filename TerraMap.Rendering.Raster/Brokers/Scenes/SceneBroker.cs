// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.Raster.Brokers.Scenes
{
    internal class SceneBroker : ISceneBroker
    {
        private readonly RasterMapRendererConfiguration rasterMapRendererConfiguration;
        private readonly ConcurrentDictionary<string, SceneSource> sources;
        private readonly ConcurrentDictionary<string, MapLayer> layers;
        private volatile MapState state;
        private volatile SceneStyle style;

        public SceneBroker(RasterMapRendererConfiguration rasterMapRendererConfiguration)
        {
            this.rasterMapRendererConfiguration = rasterMapRendererConfiguration;
            this.sources = new ConcurrentDictionary<string, SceneSource>();
            this.layers = new ConcurrentDictionary<string, MapLayer>();
        }

        public async ValueTask UpdateStateAsync(MapState mapState) =>
            this.state = mapState;

        public async ValueTask<MapState> SelectStateAsync() =>
            this.state;

        public async ValueTask<List<MapStyle>> SelectAllStylesAsync() =>
            this.rasterMapRendererConfiguration.MapStyles;

        public async ValueTask UpdateStyleAsync(SceneStyle sceneStyle) =>
            this.style = sceneStyle;

        public async ValueTask<SceneStyle> SelectStyleAsync() =>
            this.style;

        public async ValueTask UpsertSourceAsync(SceneSource sceneSource) =>
            this.sources[sceneSource.Source.Id] = sceneSource;

        public async ValueTask<Dictionary<string, SceneSource>> SelectAllSourcesAsync() =>
            new Dictionary<string, SceneSource>(this.sources.ToArray());

        public async ValueTask DeleteSourceByIdAsync(string mapSourceId) =>
            this.sources.TryRemove(mapSourceId, out _);

        public async ValueTask UpsertLayerAsync(MapLayer mapLayer) =>
            this.layers[mapLayer.Id] = mapLayer;

        public async ValueTask<List<MapLayer>> SelectAllLayersAsync() =>
            this.layers.Values.ToList();

        public async ValueTask DeleteLayerByIdAsync(string mapLayerId) =>
            this.layers.TryRemove(mapLayerId, out _);
    }
}
