// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

import { addStyleSheet, createWebMap, tileScheme } from "./web-map.js";

let libraryLoad = null;

export async function createMap(element, options, listener) {
    addStyleSheet("terramap-mapbox-style", `${options.libraryUrl}/mapbox-gl.css`);
    const library = await loadLibrary(`${options.libraryUrl}/mapbox-gl.js`);

    return createWebMap(element, options, listener, (settings, loadTile) => {
        const map = new library.Map({
            ...settings,
            accessToken: options.accessToken,
            projection: "mercator",

            transformRequest: url => url.startsWith(tileScheme)
                ? createTileRequest(url, loadTile)
                : { url }
        });

        return { map, release: () => { } };
    });
}

// The page can also load the library itself. All maps of a page share one copy.
function loadLibrary(url) {
    if (window.mapboxgl) {
        return window.mapboxgl;
    }

    libraryLoad ??= new Promise((resolve, reject) => {
        const script = document.createElement("script");
        script.src = url;
        script.onload = () => resolve(window.mapboxgl);

        script.onerror = () => {
            script.remove();
            libraryLoad = null;
            reject(new Error(`Mapbox GL JS can't be loaded from ${url}.`));
        };

        document.head.append(script);
    });

    return libraryLoad;
}

// Mapbox GL JS can't take the bytes of a tile, only an address, so the address contains them.
async function createTileRequest(address, loadTile) {
    const content = await loadTile(address);

    if (content.length === 0) {
        // The library leaves the place of a tile empty without an error for this status.
        throw Object.assign(new Error(`Tile ${address} is empty.`), { status: 404 });
    }

    return { url: await createDataUrl(content) };
}

function createDataUrl(content) {
    return new Promise((resolve, reject) => {
        const reader = new FileReader();
        reader.onload = () => resolve(reader.result);
        reader.onerror = () => reject(reader.error);
        reader.readAsDataURL(new Blob([content]));
    });
}
