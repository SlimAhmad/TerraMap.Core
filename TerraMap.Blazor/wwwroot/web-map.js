// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

export const tileScheme = "terramap:";

// The function createEngine takes the settings that all libraries share and a function that gets
// the bytes of a tile. It returns the map, and a function to call once the map is removed.
export async function createWebMap(element, options, listener, createEngine) {
    const map = new WebMap(element, options, listener, createEngine);

    try {
        await map.waitForStyle();
    } catch (error) {
        map.remove();
        throw error;
    }

    return map;
}

export function addStyleSheet(id, url) {
    if (document.getElementById(id) === null) {
        const link = document.createElement("link");
        link.id = id;
        link.rel = "stylesheet";
        link.href = url;
        document.head.append(link);
    }
}

function encodeHtml(text) {
    const element = document.createElement("span");
    element.textContent = text;

    return element.innerHTML;
}

class WebMap {
    #map;
    #release;
    #listener;
    #isReportingCamera = false;
    #hasUnreportedCamera = false;

    constructor(element, options, listener, createEngine) {
        this.#listener = listener;

        const label = element.getAttribute("aria-label");

        const settings = {
            container: element,
            style: options.styleUrl ?? JSON.parse(options.styleJson),
            center: [options.camera.longitude, options.camera.latitude],
            zoom: options.camera.zoom,
            bearing: options.camera.bearing,
            pitch: options.camera.pitch,
            minZoom: options.minimumZoom,
            maxZoom: options.maximumZoom,
            maxPitch: options.maximumPitch,
            maxBounds: this.#createBounds(options.bounds),
            // The library puts this name on the part of the map that takes the keyboard.
            locale: label ? { "Map.Title": label } : {}
        };

        const engine = createEngine(settings, address => this.#loadTile(address));
        this.#map = engine.map;
        this.#release = engine.release;
        this.#map.setPadding(options.padding);
        this.#map.on("move", () => this.#reportCamera());

        this.#map.on("click", event =>
            this.#listener.invokeMethodAsync("OnTappedAsync", event.point.x, event.point.y));
    }

    waitForStyle() {
        return new Promise((resolve, reject) => {
            const onError = event => reject(event.error);
            this.#map.once("error", onError);

            this.#map.once("style.load", () => {
                this.#map.off("error", onError);
                resolve();
            });
        });
    }

    updateSize() {
        this.#map.resize();
    }

    remove() {
        this.#map.remove();
        this.#release();
    }

    updateCamera(camera, transition, duration) {
        const target = {
            center: [camera.longitude, camera.latitude],
            zoom: camera.zoom,
            bearing: camera.bearing,
            pitch: camera.pitch
        };

        switch (transition) {
            case "Ease":
                this.#map.easeTo({ ...target, duration });
                break;

            case "Fly":
                this.#map.flyTo({ ...target, duration });
                break;

            default:
                this.#map.jumpTo(target);
        }
    }

    selectCamera() {
        const center = this.#map.getCenter().wrap();

        return {
            latitude: center.lat,
            longitude: center.lng,
            zoom: this.#map.getZoom(),
            bearing: this.#map.getBearing(),
            pitch: this.#map.getPitch()
        };
    }

    selectCoordinate(x, y) {
        const coordinate = this.#map.unproject([x, y]).wrap();

        return { latitude: coordinate.lat, longitude: coordinate.lng };
    }

    insertSource(id, source, attribution) {
        const options = JSON.parse(source);

        if (attribution) {
            options.attribution = encodeHtml(attribution);
        }

        this.#change(() => this.#map.addSource(id, options));
    }

    updateSourceFeatures(id, features) {
        this.#change(() => this.#map.getSource(id).setData(JSON.parse(features)));
    }

    deleteSource(id) {
        this.#change(() => this.#map.removeSource(id));
    }

    insertLayer(layer, nextLayerId) {
        this.#change(() => this.#map.addLayer(JSON.parse(layer), nextLayerId ?? undefined));
    }

    deleteLayer(id) {
        this.#change(() => this.#map.removeLayer(id));
    }

    async updateImage(id, content, pixelRatio) {
        let image;

        try {
            image = await createImageBitmap(new Blob([content]));
        } catch {
            throw new Error(`Rejected: Image ${id} can't be decoded.`);
        }

        this.#change(() => {
            if (this.#map.hasImage(id)) {
                this.#map.removeImage(id);
            }

            this.#map.addImage(id, image, { pixelRatio });
        });
    }

    selectFeatures(x, y, layerIds) {
        return this.#map.queryRenderedFeatures([x, y], { layers: layerIds }).map(feature => ({
            layerId: feature.layer.id,
            feature: JSON.stringify({ id: feature.id, properties: feature.properties })
        }));
    }

    // The library reports a change that it refuses as an event, and keeps the map as it was.
    #change(applyChange) {
        let failure = null;
        const onError = event => failure ??= event.error;
        this.#map.on("error", onError);

        try {
            applyChange();
        } catch (error) {
            failure ??= error;
        } finally {
            this.#map.off("error", onError);
        }

        if (failure !== null) {
            throw new Error(`Rejected: ${failure.message}`);
        }
    }

    async #loadTile(address) {
        const content = await this.#listener.invokeMethodAsync("GetTileAsync", address);

        if (content === null) {
            throw new Error(`Tile ${address} failed.`);
        }

        return content;
    }

    // The next camera waits until .NET has taken the last one, so a slow connection skips steps
    // of a movement and still gets its end.
    async #reportCamera() {
        if (this.#isReportingCamera) {
            this.#hasUnreportedCamera = true;

            return;
        }

        this.#isReportingCamera = true;

        try {
            do {
                this.#hasUnreportedCamera = false;
                await this.#listener.invokeMethodAsync("OnCameraChangedAsync", this.selectCamera());
            } while (this.#hasUnreportedCamera);
        } finally {
            this.#isReportingCamera = false;
        }
    }

    #createBounds(bounds) {
        return bounds === null
            ? undefined
            : [[bounds.west, bounds.south], [bounds.east, bounds.north]];
    }
}
