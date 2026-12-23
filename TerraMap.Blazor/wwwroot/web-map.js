// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

import { getShortestTurn, OverlayLayer } from "./web-map-overlays.js";

export const tileScheme = "terramap:";
const idProperty = "terramap:id";
const styleTimeout = 30_000;
const windowEvents = /^(resize|orientationchange|(webkit)?fullscreenchange)$/;

// Mapbox adds its Standard styles to the map under this id.
const adjustableStyleId = "basemap";

// The function createEngine takes the settings that all libraries share and a function that gets
// the bytes of a tile. It returns the map, and a function to call once the map is removed.
export async function createWebMap(element, options, listener, createEngine) {
    const map = new WebMap(element, options, listener, createEngine);

    try {
        await map.waitForStyle();
        map.updateStyleOptions(options.styleOptions);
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

function getRotation(feature, rotationProperty) {
    return rotationProperty === null ? undefined : feature.properties[rotationProperty];
}

function createMovedFeature(movement, fraction) {
    const [startLongitude, startLatitude] = movement.start.geometry.coordinates;
    const [endLongitude, endLatitude] = movement.end.geometry.coordinates;
    const startRotation = getRotation(movement.start, movement.rotationProperty);
    const endRotation = getRotation(movement.end, movement.rotationProperty);
    const properties = { ...movement.end.properties };

    if (Number.isFinite(startRotation) && Number.isFinite(endRotation)) {
        // The turn takes the first part of the way, as a car turns before it drives on.
        const turnFraction = Math.min(1, fraction * 3);

        properties[movement.rotationProperty] =
            startRotation + getShortestTurn(startRotation, endRotation) * turnFraction;
    }

    return {
        type: "Feature",
        properties,
        geometry: {
            type: "Point",
            coordinates: [
                startLongitude + getShortestTurn(startLongitude, endLongitude) * fraction,
                startLatitude + (endLatitude - startLatitude) * fraction
            ]
        }
    };
}

function getDistance([startLongitude, startLatitude], [endLongitude, endLatitude]) {
    const latitude = (startLatitude + endLatitude) / 2 * Math.PI / 180;

    return Math.hypot(
        getShortestTurn(startLongitude, endLongitude) * Math.cos(latitude),
        endLatitude - startLatitude);
}

// Gets the line without its first part. A fraction of 1 leaves only its end.
function createTrimmedFeature(feature, fraction) {
    const coordinates = feature.geometry.coordinates;
    const lengths = coordinates.slice(1).map((end, index) => getDistance(coordinates[index], end));
    let hiddenLength = lengths.reduce((sum, length) => sum + length, 0) * fraction;
    let index = 0;

    while (index < lengths.length - 1 && hiddenLength >= lengths[index]) {
        hiddenLength -= lengths[index];
        index++;
    }

    const [startLongitude, startLatitude] = coordinates[index];
    const [endLongitude, endLatitude] = coordinates[index + 1];
    const segmentFraction = lengths[index] > 0 ? Math.min(1, hiddenLength / lengths[index]) : 1;

    const start = [
        startLongitude + getShortestTurn(startLongitude, endLongitude) * segmentFraction,
        startLatitude + (endLatitude - startLatitude) * segmentFraction
    ];

    return {
        ...feature,
        geometry: { type: "LineString", coordinates: [start, ...coordinates.slice(index + 1)] }
    };
}

class FeatureSource {
    #features = new Map();
    #movements = new Map();
    #lines = new Map();
    #lineMovements = new Map();

    constructor(featureCollection) {
        for (const feature of featureCollection.features) {
            this.#features.set(feature.properties[idProperty], feature);
        }
    }

    get isMoving() {
        return this.#movements.size > 0 || this.#lineMovements.size > 0;
    }

    get data() {
        return { type: "FeatureCollection", features: [...this.#features.values()] };
    }

    findFeature(id) {
        return this.#features.get(id);
    }

    updateFeatures(featureCollection, duration, rotationProperty, time) {
        this.advance(time);

        for (const end of featureCollection.features) {
            const id = end.properties[idProperty];
            const start = this.#features.get(id);
            this.#movements.delete(id);
            this.#deleteLine(id);

            if (duration > 0 && start?.geometry.type === "Point" && end.geometry.type === "Point") {
                const movement = { start, end, duration, rotationProperty, time };
                this.#movements.set(id, movement);
                this.#features.set(id, createMovedFeature(movement, 0));
            } else {
                this.#features.set(id, end);
            }
        }
    }

    updateLineStart(id, fraction, duration, time) {
        this.advance(time);
        const line = this.#lines.get(id) ?? { feature: this.#features.get(id), fraction: 0 };

        if (line.feature?.geometry.type !== "LineString") {
            throw new Error(`Rejected: Feature ${id} isn't a line.`);
        }

        this.#lines.set(id, line);
        this.#lineMovements.set(id, { start: line.fraction, end: fraction, duration, time });
        this.advance(time);
    }

    deleteFeatures(ids) {
        for (const id of ids) {
            this.#movements.delete(id);
            this.#deleteLine(id);
            this.#features.delete(id);
        }
    }

    advance(time) {
        for (const [id, movement] of this.#movements) {
            const fraction = (time - movement.time) / movement.duration;

            if (fraction < 1) {
                this.#features.set(id, createMovedFeature(movement, Math.max(0, fraction)));
            } else {
                this.#features.set(id, movement.end);
                this.#movements.delete(id);
            }
        }

        for (const [id, movement] of this.#lineMovements) {
            const line = this.#lines.get(id);

            const fraction = movement.duration > 0
                ? Math.min(1, Math.max(0, (time - movement.time) / movement.duration))
                : 1;

            line.fraction = movement.start + (movement.end - movement.start) * fraction;
            this.#features.set(id, createTrimmedFeature(line.feature, line.fraction));

            if (fraction === 1) {
                this.#lineMovements.delete(id);
            }
        }
    }

    #deleteLine(id) {
        this.#lines.delete(id);
        this.#lineMovements.delete(id);
    }
}

class WebMap {
    #style;
    #styleOptions = {};
    #sources = new Map();
    #layers = [];
    #images = new Map();
    #featureSources = new Map();
    #frame = null;
    #followedFeature = null;
    #isTouched = false;
    #container;
    #onRelease = () => {
        this.#isTouched = false;
        this.#placeCamera();
    };
    #map;
    #overlayLayer;
    #release;
    #listener;
    #isReportingCamera = false;
    #hasUnreportedCamera = false;

    constructor(element, options, listener, createEngine) {
        this.#listener = listener;
        this.#style = this.#createStyle(options.styleUrl, options.styleJson);

        const label = element.getAttribute("aria-label");

        const settings = {
            container: element,
            style: this.#style,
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

        this.#overlayLayer = new OverlayLayer(
            this.#map,
            (sourceId, featureId) => this.#featureSources.get(sourceId)?.findFeature(featureId),
            listener);

        this.#map.on("move", () => {
            this.#overlayLayer.place();
            this.#reportCamera();
        });

        this.#map.on("resize", () => this.#overlayLayer.place());

        // Only a movement by the user comes from an event of the browser. The libraries don't pass on
        // that event for one step of the mouse wheel. Mapbox GL JS also passes on the event of a window
        // that changes its size, which isn't a gesture.
        this.#map.on("movestart", event => {
            if (event.originalEvent && !windowEvents.test(event.originalEvent.type)) {
                this.#reportGesture();
            }
        });

        this.#map.on("wheel", () => this.#reportGesture());

        this.#map.on("error", event => this.#reportFailure(event));

        // A change of the camera would break off a gesture that has just begun, so the camera waits
        // while the user touches the map.
        this.#container = this.#map.getCanvasContainer();
        this.#container.addEventListener("pointerdown", () => this.#isTouched = true, { capture: true });
        window.addEventListener("pointerup", this.#onRelease);
        window.addEventListener("pointercancel", this.#onRelease);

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

    // A new style takes everything off the map, so the parts of the app are put back afterwards.
    async updateStyle(styleUrl, styleJson) {
        let style;

        try {
            style = this.#createStyle(styleUrl, styleJson);
            await this.#drawStyle(style);
        } catch (error) {
            await this.#drawStyle(this.#style);
            throw new Error(`Rejected: ${error.message.replace(/^Rejected: /, "")}`);
        }

        this.#style = style;
    }

    updateStyleOptions(styleOptions) {
        this.#change(() => this.#adjustStyle(styleOptions));
        this.#styleOptions = styleOptions;
    }

    updateSize() {
        this.#map.resize();
    }

    remove() {
        this.#overlayLayer.clear();
        this.#featureSources.clear();
        cancelAnimationFrame(this.#frame);
        this.#followedFeature = null;
        window.removeEventListener("pointerup", this.#onRelease);
        window.removeEventListener("pointercancel", this.#onRelease);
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

            case "Linear":
                this.#map.easeTo({ ...target, duration, easing: fraction => fraction });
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

    updateFollowedFeature(sourceId, featureId, zoom, pitch, bearingProperty) {
        this.#followedFeature = { sourceId, featureId, zoom, pitch, bearingProperty };
        this.#placeCamera();
    }

    deleteFollowedFeature() {
        this.#followedFeature = null;
    }

    updateOverlay(id, element, anchor, isDraggable) {
        this.#overlayLayer.updateOverlay(id, element, anchor, isDraggable);
    }

    deleteOverlay(id) {
        this.#overlayLayer.deleteOverlay(id);
    }

    insertSource(id, source, attribution) {
        const options = JSON.parse(source);

        if (attribution) {
            options.attribution = encodeHtml(attribution);
        }

        this.#change(() => this.#map.addSource(id, options));
        this.#sources.set(id, options);

        if (options.type === "geojson") {
            this.#featureSources.set(id, new FeatureSource(options.data));
            this.#placeFeatures();
        }
    }

    updateSourceFeatures(id, features) {
        const featureCollection = JSON.parse(features);
        this.#change(() => this.#map.getSource(id).setData(featureCollection));
        this.#featureSources.set(id, new FeatureSource(featureCollection));
        this.#placeFeatures();
    }

    updateFeatures(id, features, duration, rotationProperty) {
        const featureSource = this.#featureSources.get(id);
        featureSource.updateFeatures(JSON.parse(features), duration, rotationProperty, performance.now());
        this.#drawFeatures(id, featureSource);
    }

    updateLineStart(id, featureId, fraction, duration) {
        const featureSource = this.#featureSources.get(id);
        featureSource.updateLineStart(featureId, fraction, duration, performance.now());
        this.#drawFeatures(id, featureSource);
    }

    #drawFeatures(id, featureSource) {
        this.#change(() => this.#map.getSource(id).setData(featureSource.data));
        this.#placeFeatures();

        if (featureSource.isMoving) {
            this.#frame ??= requestAnimationFrame(time => this.#moveFeatures(time));
        }
    }

    deleteFeatures(id, featureIds) {
        const featureSource = this.#featureSources.get(id);
        featureSource.deleteFeatures(featureIds);
        this.#change(() => this.#map.getSource(id).setData(featureSource.data));
        this.#overlayLayer.place();
    }

    deleteSource(id) {
        this.#change(() => this.#map.removeSource(id));
        this.#sources.delete(id);
        this.#featureSources.delete(id);
        this.#overlayLayer.place();
    }

    insertLayer(layer, nextLayerId) {
        const options = JSON.parse(layer);
        const nextIndex = this.#layers.findIndex(nextLayer => nextLayer.id === nextLayerId);
        this.#change(() => this.#drawLayer(options, this.#layers[nextIndex]));
        this.#layers.splice(nextIndex < 0 ? this.#layers.length : nextIndex, 0, options);
    }

    deleteLayer(id) {
        this.#change(() => this.#map.removeLayer(id));
        this.#layers = this.#layers.filter(layer => layer.id !== id);
    }

    async updateImage(id, content, pixelRatio) {
        let image;

        try {
            image = await createImageBitmap(new Blob([content]));
        } catch {
            throw new Error(`Rejected: Image ${id} can't be decoded.`);
        }

        this.#change(() => this.#drawImage(id, image, pixelRatio));
        this.#images.set(id, { image, pixelRatio });
    }

    selectFeatures(x, y, layerIds) {
        // The layers are away for a moment while the style changes.
        const layers = layerIds.filter(id => this.#map.getLayer(id));

        return this.#map.queryRenderedFeatures([x, y], { layers }).map(feature => ({
            layerId: feature.layer.id,
            feature: JSON.stringify({ id: feature.id, properties: feature.properties })
        }));
    }

    #createStyle(styleUrl, styleJson) {
        return styleUrl ?? JSON.parse(styleJson);
    }

    async #drawStyle(style) {
        await this.#loadStyle(style);

        this.#change(() => {
            for (const [id, { image, pixelRatio }] of this.#images) {
                this.#drawImage(id, image, pixelRatio);
            }

            for (const [id, source] of this.#sources) {
                const featureSource = this.#featureSources.get(id);
                this.#map.addSource(id, featureSource ? { ...source, data: featureSource.data } : source);
            }

            for (const layer of this.#layers) {
                this.#drawLayer(layer);
            }

            this.#adjustStyle(this.#styleOptions);
        });
    }

    // MapLibre has no such options. Other styles of Mapbox have none of them, or only some.
    #adjustStyle(styleOptions) {
        const schema = this.#map.getSchema?.(adjustableStyleId) ?? {};

        for (const [name, value] of Object.entries(styleOptions)) {
            if (name in schema) {
                this.#map.setConfigProperty(adjustableStyleId, name, value);
            }
        }
    }

    #drawLayer(layer, nextLayer) {
        const options = structuredClone(layer);
        const slots = this.#map.getSlots?.() ?? [];

        if (!slots.includes(options.slot)) {
            delete options.slot;
        }

        // The library only orders layers within the same slot, and the ground lies below the rest anyway.
        const isNextLayerInOtherSlot = options.slot !== undefined && nextLayer?.slot !== options.slot;
        this.#map.addLayer(options, isNextLayerInOtherSlot ? undefined : nextLayer?.id);
    }

    #loadStyle(style) {
        return new Promise((resolve, reject) => {
            const finish = complete => {
                clearTimeout(timeout);
                this.#map.off("error", onError);
                this.#map.off("style.load", onLoad);
                complete();
            };

            const onLoad = () => finish(resolve);

            const onError = event => {
                // A tile that fails says nothing about the style.
                if (event.sourceId === undefined && event.tile === undefined) {
                    finish(() => reject(event.error));
                }
            };

            const timeout = setTimeout(
                () => finish(() => reject(new Error("The style didn't load in time."))),
                styleTimeout);

            this.#map.on("error", onError);
            this.#map.on("style.load", onLoad);

            try {
                // The library can change a copy of the style, so a later return to it starts afresh.
                this.#map.setStyle(structuredClone(style), { diff: false });
            } catch (error) {
                finish(() => reject(error));
            }
        });
    }

    #drawImage(id, image, pixelRatio) {
        if (this.#map.hasImage(id)) {
            this.#map.removeImage(id);
        }

        this.#map.addImage(id, image, { pixelRatio });
    }

    #moveFeatures(time) {
        this.#frame = null;

        for (const [id, featureSource] of this.#featureSources) {
            if (featureSource.isMoving) {
                featureSource.advance(time);
                this.#map.getSource(id)?.setData(featureSource.data);
            }
        }

        this.#placeFeatures();

        if ([...this.#featureSources.values()].some(featureSource => featureSource.isMoving)) {
            this.#frame = requestAnimationFrame(nextTime => this.#moveFeatures(nextTime));
        }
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

    #placeFeatures() {
        this.#placeCamera();
        this.#overlayLayer.place();
    }

    // The feature may be away for a moment, and the camera then waits for it.
    #placeCamera() {
        if (this.#followedFeature === null || this.#isTouched) {
            return;
        }

        const { sourceId, featureId, zoom, pitch, bearingProperty } = this.#followedFeature;
        const feature = this.#featureSources.get(sourceId)?.findFeature(featureId);

        if (feature?.geometry.type === "Point") {
            this.#map.jumpTo({
                center: feature.geometry.coordinates,
                zoom,
                pitch,
                bearing: getRotation(feature, bearingProperty) ?? 0
            });
        }
    }

    #reportFailure(event) {
        // The libraries write an error to the console only as long as nobody listens to it.
        console.error(event.error);

        if (event.sourceId !== undefined && event.source?.type !== "geojson") {
            this.#listener.invokeMethodAsync("OnTileFailedAsync", event.sourceId, event.error?.status ?? null);
        }
    }

    #reportGesture() {
        this.#followedFeature = null;
        this.#listener.invokeMethodAsync("OnGesturedAsync");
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
