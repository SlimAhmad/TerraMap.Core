// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

import { Map as MapLibreMap, addProtocol, removeProtocol } from "./lib/maplibre-gl/maplibre-gl.mjs";
import { addStyleSheet, createWebMap, tileScheme } from "./web-map.js";

let mapCount = 0;

export function createMap(element, options, listener) {
    addStyleSheet(
        "terramap-maplibre-style",
        new URL("./lib/maplibre-gl/maplibre-gl.css", import.meta.url).href);

    return createWebMap(element, options, listener, createEngine);
}

function createEngine(settings, loadTile) {
    // MapLibre shares its protocols between all maps, so every map needs its own.
    const protocol = `terramap-${++mapCount}`;

    const map = new MapLibreMap({
        ...settings,
        attributionControl: { compact: false },
        transformRequest: url => ({
            url: url.startsWith(tileScheme)
                ? protocol + url.substring(tileScheme.length - 1)
                : url
        })
    });

    addProtocol(protocol, async request => {
        const content = await loadTile(tileScheme + request.url.substring(protocol.length + 1));

        return { data: content.length === 0 ? null : content.slice().buffer };
    });

    return { map, release: () => removeProtocol(protocol) };
}
