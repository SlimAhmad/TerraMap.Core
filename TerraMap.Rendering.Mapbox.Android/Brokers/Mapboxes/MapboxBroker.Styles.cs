// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Com.Mapbox.Bindgen;
using Com.Mapbox.Maps;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Styles;
using TerraMap.Rendering.MapLibre.Styles.Models;
using TerraMap.Rendering.Mapbox.Models.Renderers;

namespace TerraMap.Rendering.Mapbox.Android.Brokers.Mapboxes
{
    internal partial class MapboxBroker
    {
        private SceneStyle currentSceneStyle;
        private JsonObject styleOptions;

        public async ValueTask<List<MapStyle>> SelectAllStylesAsync() =>
            this.mapboxMapRendererConfiguration.MapStyles;

        public async ValueTask<SceneStyle> SelectStyleAsync() =>
            this.currentSceneStyle;

        public async ValueTask UpdateStyleAsync(
            SceneStyle sceneStyle,
            CancellationToken cancellationToken = default)
        {
            await LoadStyleAsync(sceneStyle.Style.StyleUrl ?? CreateStyleDocument(sceneStyle), cancellationToken);
            this.currentSceneStyle = sceneStyle;
            this.sceneSources.Clear();
            this.mapLayers.Clear();
            this.mapImages.Clear();
        }

        public async ValueTask UpdateStyleOptionsAsync(
            MapStyleOptions mapStyleOptions,
            CancellationToken cancellationToken = default)
        {
            JsonObject newStyleOptions = MapboxStyleOptions.Create(mapStyleOptions);
            await RunAsync(map => ApplyStyleOptions(map, newStyleOptions), cancellationToken);
            this.styleOptions = newStyleOptions;
        }

        // Other styles than the Standard ones of Mapbox don't have these options, or only some of them.
        private static void ApplyStyleOptions(MapboxMap map, JsonObject styleOptions)
        {
            Expected schema = map.GetStyleImportSchema(MapboxStyleOptions.ImportId);

            if (schema.IsError)
            {
                return;
            }

            JsonObject supportedOptions = JsonNode.Parse(((Value)schema.Value).ToJson()) as JsonObject;

            foreach ((string name, JsonNode value) in styleOptions)
            {
                if (supportedOptions?.ContainsKey(name) is true)
                {
                    Check(map.SetStyleImportConfigProperty(
                        MapboxStyleOptions.ImportId,
                        name,
                        ParseValue(value.ToJsonString())));
                }
            }
        }

        private string CreateStyleDocument(SceneStyle sceneStyle)
        {
            string style = StyleDocument.Create(sceneStyle);

            // The interceptor needs the id of the map in the addresses of TerraMap's own tiles.
            return sceneStyle.Style.TileSourceId is null
                ? style
                : style.Replace(
                    GetEncodedText(TileAddress.CreateTemplate(sceneStyle.Style.TileSourceId)),
                    GetEncodedText(TileInterceptor.CreateTemplate(this.mapId, sceneStyle.Style.TileSourceId)),
                    StringComparison.Ordinal);
        }

        private static string GetEncodedText(string text) =>
            JsonValue.Create(text).ToJsonString();

        private static SceneStyle CreateSceneStyle(MapboxMapRendererConfiguration mapboxMapRendererConfiguration)
        {
            var sceneStyle = new SceneStyle();

            sceneStyle.Style = new MapStyle
            {
                StyleUrl = mapboxMapRendererConfiguration.StyleUrl,
                StyleJson = mapboxMapRendererConfiguration.StyleJson
            };

            return sceneStyle;
        }
    }
}
