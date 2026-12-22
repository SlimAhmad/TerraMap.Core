// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Com.Mapbox.Bindgen;
using Com.Mapbox.Maps;
using TerraMap.Rendering.MapLibre.Styles;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.Mapbox.Android.Brokers.Mapboxes
{
    internal partial class MapboxBroker
    {
        private readonly ConcurrentDictionary<string, SceneSource> sceneSources =
            new ConcurrentDictionary<string, SceneSource>();

        public async ValueTask InsertSourceAsync(
            SceneSource sceneSource,
            CancellationToken cancellationToken = default)
        {
            Value source = ParseValue(CreateSourceDocument(sceneSource));

            await RunAsync(
                map => Check(map.AddStyleSource(sceneSource.Source.Id, source)),
                cancellationToken);

            await UpdateSourceAsync(sceneSource);
        }

        public async ValueTask<Dictionary<string, SceneSource>> SelectAllSourcesAsync() =>
            new Dictionary<string, SceneSource>(this.sceneSources);

        public async ValueTask UpdateSourceAsync(SceneSource sceneSource) =>
            this.sceneSources[sceneSource.Source.Id] = sceneSource;

        public async ValueTask UpdateSourceFeaturesAsync(
            SceneSource sceneSource,
            CancellationToken cancellationToken = default)
        {
            GeoJSONSourceData features =
                GeoJSONSourceData.ValueOf(FeatureDocument.Create(sceneSource.Source.Features));

            await RunAsync(
                map => Check(map.SetStyleGeoJSONSourceData(sceneSource.Source.Id, dataId: string.Empty, features)),
                cancellationToken);

            await UpdateSourceAsync(sceneSource);
        }

        public async ValueTask DeleteSourceByIdAsync(
            string mapSourceId,
            CancellationToken cancellationToken = default)
        {
            await RunAsync(map => Check(map.RemoveStyleSource(mapSourceId)), cancellationToken);
            this.sceneSources.TryRemove(mapSourceId, out _);
        }

        private string CreateSourceDocument(SceneSource sceneSource)
        {
            JsonObject source = JsonNode.Parse(SourceDocument.Create(sceneSource)).AsObject();

            if (source.ContainsKey("tiles"))
            {
                source["tiles"] = new JsonArray(
                    TileInterceptor.CreateTemplate(this.mapId, sceneSource.Source.Id));
            }

            // Mapbox shows the credits of a source in its own attribution dialog.
            source["attribution"] =
                sceneSource.Source.Attribution ?? sceneSource.TileCapabilities?.Attribution ?? string.Empty;

            return source.ToJsonString();
        }
    }
}
