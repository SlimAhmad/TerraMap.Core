// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.MapLibre.Styles;
using Native = Maplibre.NativeFfi;

namespace TerraMap.Rendering.MapLibre.Brokers.MapLibres
{
    internal partial class MapLibreBroker
    {
        private readonly ConcurrentDictionary<string, SceneSource> sceneSources =
            new ConcurrentDictionary<string, SceneSource>();

        public async ValueTask InsertSourceAsync(SceneSource sceneSource)
        {
            await this.map.AddStyleSourceJsonAsync(
                sceneSource.Source.Id,
                SourceDocument.Create(sceneSource));

            await UpdateSourceAsync(sceneSource);
        }

        public async ValueTask<Dictionary<string, SceneSource>> SelectAllSourcesAsync() =>
            new Dictionary<string, SceneSource>(this.sceneSources);

        public async ValueTask<List<string>> SelectStyleAttributionsAsync()
        {
            string sources = await this.map.ListStyleSourcesAsync();

            return SourceDocument.GetAttributions(sources, excludedSourceIds: this.sceneSources.Keys);
        }

        public async ValueTask UpdateSourceAsync(SceneSource sceneSource) =>
            this.sceneSources[sceneSource.Source.Id] = sceneSource;

        public async ValueTask UpdateSourceFeaturesAsync(SceneSource sceneSource)
        {
            await this.map.SetGeoJsonSourceDataAsync(
                sceneSource.Source.Id,
                new Native.JsonDocument.Text(FeatureDocument.Create(sceneSource.Source.Features)));

            await UpdateSourceAsync(sceneSource);
        }

        public async ValueTask DeleteSourceByIdAsync(string mapSourceId)
        {
            await this.map.RemoveStyleSourceAsync(mapSourceId);
            this.sceneSources.TryRemove(mapSourceId, out _);
        }
    }
}
