// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

const keyMoves = {
    ArrowLeft: [-1, 0],
    ArrowRight: [1, 0],
    ArrowUp: [0, -1],
    ArrowDown: [0, 1]
};

const keyMoveDistance = 10;

// The part of a turn or of the way around the world that is shortest, between -180 and 180.
export function getShortestTurn(start, end) {
    return ((end - start) % 360 + 540) % 360 - 180;
}

// Keeps elements of the page at their places on the map. The function findFeature takes the ids of
// a source and a feature, and returns the feature as it is shown now.
export class OverlayLayer {
    #overlays = new Map();
    #map;
    #findFeature;
    #listener;

    constructor(map, findFeature, listener) {
        this.#map = map;
        this.#findFeature = findFeature;
        this.#listener = listener;
    }

    updateOverlay(id, element, anchor, isDraggable) {
        let overlay = this.#overlays.get(id);

        if (overlay?.element !== element) {
            this.deleteOverlay(id);
            overlay = { id, element, drag: null, move: null, isReporting: false, abort: new AbortController() };
            this.#overlays.set(id, overlay);
            this.#listen(overlay);
        }

        overlay.anchor = anchor;
        overlay.isDraggable = isDraggable;
        element.style.touchAction = isDraggable ? "none" : "";
        this.#place(overlay);
    }

    deleteOverlay(id) {
        this.#overlays.get(id)?.abort.abort();
        this.#overlays.delete(id);
    }

    clear() {
        for (const id of [...this.#overlays.keys()]) {
            this.deleteOverlay(id);
        }
    }

    place() {
        for (const overlay of this.#overlays.values()) {
            this.#place(overlay);
        }
    }

    #place(overlay) {
        const point = this.#getPoint(overlay);
        overlay.element.style.visibility = point === null ? "hidden" : "visible";

        if (point !== null) {
            overlay.element.style.transform = `translate(${point.x}px, ${point.y}px)`;
        }
    }

    #getPoint(overlay) {
        if (overlay.drag !== null) {
            return overlay.drag.point;
        }

        const position = this.#getPosition(overlay.anchor);

        if (position === null) {
            return null;
        }

        // The map can show the same place more than once. The one closest to the center counts.
        const center = this.#map.getCenter().lng;

        return this.#map.project([center + getShortestTurn(center, position[0]), position[1]]);
    }

    #getPosition(anchor) {
        if (anchor.coordinate) {
            return [anchor.coordinate.longitude, anchor.coordinate.latitude];
        }

        const geometry = this.#findFeature(anchor.sourceId, anchor.featureId)?.geometry;

        return geometry?.type === "Point" ? geometry.coordinates : null;
    }

    #listen(overlay) {
        const { element, abort } = overlay;
        const options = { signal: abort.signal };
        element.addEventListener("pointerdown", event => this.#startDrag(overlay, event), options);
        element.addEventListener("pointermove", event => this.#continueDrag(overlay, event), options);
        element.addEventListener("pointerup", event => this.#finishDrag(overlay, event), options);
        element.addEventListener("pointercancel", event => this.#cancelDrag(overlay, event), options);
        element.addEventListener("keydown", event => this.#moveWithKey(overlay, event), options);
    }

    #startDrag(overlay, event) {
        const point = this.#getPoint(overlay);

        if (overlay.isDraggable && overlay.drag === null && event.button === 0 && point !== null) {
            overlay.element.setPointerCapture(event.pointerId);

            overlay.drag = {
                pointerId: event.pointerId,
                offsetX: point.x - event.clientX,
                offsetY: point.y - event.clientY,
                point,
                hasMoved: false
            };
        }
    }

    #continueDrag(overlay, event) {
        const { drag } = overlay;

        if (drag?.pointerId === event.pointerId) {
            drag.point = { x: event.clientX + drag.offsetX, y: event.clientY + drag.offsetY };
            drag.hasMoved = true;
            this.#place(overlay);
            this.#report(overlay, drag.point, false);
        }
    }

    #finishDrag(overlay, event) {
        const { drag } = overlay;

        if (drag?.pointerId === event.pointerId) {
            overlay.drag = null;

            if (drag.hasMoved) {
                this.#finishMove(overlay, drag.point);
            }
        }
    }

    #cancelDrag(overlay, event) {
        if (overlay.drag?.pointerId === event.pointerId) {
            overlay.drag = null;
            this.#place(overlay);
            const point = this.#getPoint(overlay);

            if (point !== null) {
                this.#report(overlay, point, true);
            }
        }
    }

    #moveWithKey(overlay, event) {
        const move = keyMoves[event.key];
        const point = this.#getPoint(overlay);

        if (overlay.isDraggable && event.target === overlay.element && move && point !== null) {
            event.preventDefault();

            this.#finishMove(overlay, {
                x: point.x + move[0] * keyMoveDistance,
                y: point.y + move[1] * keyMoveDistance
            });
        }
    }

    #finishMove(overlay, point) {
        overlay.anchor = { coordinate: this.#getCoordinate(point) };
        this.#place(overlay);
        this.#report(overlay, point, true);
    }

    #getCoordinate(point) {
        const coordinate = this.#map.unproject([point.x, point.y]).wrap();

        return { latitude: coordinate.lat, longitude: coordinate.lng };
    }

    // The next move waits until .NET has taken the last one, so a slow connection skips steps of a
    // movement and still gets its end.
    async #report(overlay, point, isFinished) {
        overlay.move = { coordinate: this.#getCoordinate(point), isFinished };

        if (overlay.isReporting) {
            return;
        }

        overlay.isReporting = true;

        try {
            while (overlay.move !== null) {
                const move = overlay.move;
                overlay.move = null;

                await this.#listener.invokeMethodAsync(
                    "OnOverlayMovedAsync",
                    overlay.id,
                    move.coordinate,
                    move.isFinished);
            }
        } finally {
            overlay.isReporting = false;
        }
    }
}
