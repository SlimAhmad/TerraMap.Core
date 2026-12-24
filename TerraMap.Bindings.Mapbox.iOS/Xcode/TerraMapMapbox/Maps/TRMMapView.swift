// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

import CoreLocation
import Foundation
import MapboxMaps
import UIKit

/// Shows a Mapbox map. Sources and layers are Mapbox style JSON.
@objc(TRMMapView)
public final class TRMMapView: UIView {
    @objc public var cameraChangedHandler: ((TRMCamera) -> Void)?
    @objc public var tappedHandler: ((CLLocationCoordinate2D, CGPoint) -> Void)?
    @objc public var loadingFailedHandler: ((String) -> Void)?

    private let mapView: MapView
    private var cancelables = Set<AnyCancelable>()

    @objc(initWithFrame:styleUri:camera:)
    public init(frame: CGRect, styleUri: String?, camera: TRMCamera?) {
        let mapInitOptions = MapInitOptions(
            cameraOptions: camera?.cameraOptions,
            styleURI: styleUri.flatMap(StyleURI.init(rawValue:)))

        self.mapView = MapView(frame: CGRect(origin: .zero, size: frame.size), mapInitOptions: mapInitOptions)
        super.init(frame: frame)
        mapView.autoresizingMask = [.flexibleWidth, .flexibleHeight]
        addSubview(mapView)
        observeMap()
    }

    @available(*, unavailable)
    required init?(coder: NSCoder) {
        fatalError("Storyboards aren't supported.")
    }

    @objc public var camera: TRMCamera {
        TRMCamera(cameraState: mapView.mapboxMap.cameraState)
    }

    @objc(loadStyleUri:completion:)
    public func loadStyle(uri: String, completion: @escaping (NSError?) -> Void) {
        guard let styleUri = StyleURI(rawValue: uri) else {
            completion(TRMError.make(.invalidStyleUri, "'\(uri)' isn't a valid style address."))
            return
        }

        mapView.mapboxMap.loadStyle(styleUri) { error in
            completion(error.map { $0 as NSError })
        }
    }

    @objc(loadStyleJson:completion:)
    public func loadStyle(json: String, completion: @escaping (NSError?) -> Void) {
        mapView.mapboxMap.loadStyle(json) { error in
            completion(error.map { $0 as NSError })
        }
    }

    @objc(setCamera:)
    public func setCamera(_ camera: TRMCamera) {
        mapView.mapboxMap.setCamera(to: camera.cameraOptions)
    }

    @objc(easeToCamera:duration:completion:)
    public func ease(to camera: TRMCamera, duration: TimeInterval, completion: (() -> Void)?) {
        mapView.camera.ease(to: camera.cameraOptions, duration: duration) { _ in
            completion?()
        }
    }

    @objc(flyToCamera:duration:completion:)
    public func fly(to camera: TRMCamera, duration: TimeInterval, completion: (() -> Void)?) {
        mapView.camera.fly(to: camera.cameraOptions, duration: duration) { _ in
            completion?()
        }
    }

    @objc(hasSourceWithId:)
    public func hasSource(withId id: String) -> Bool {
        mapView.mapboxMap.sourceExists(withId: id)
    }

    @objc(addSourceWithId:json:error:)
    public func addSource(withId id: String, json: String) throws {
        try mapView.mapboxMap.addSource(withId: id, properties: TRMJson.readObject(json))
    }

    @objc(updateSourceWithId:json:error:)
    public func updateSource(withId id: String, json: String) throws {
        try mapView.mapboxMap.setSourceProperties(for: id, properties: TRMJson.readObject(json))
    }

    @objc(removeSourceWithId:error:)
    public func removeSource(withId id: String) throws {
        try mapView.mapboxMap.removeSource(withId: id)
    }

    @objc(hasLayerWithId:)
    public func hasLayer(withId id: String) -> Bool {
        mapView.mapboxMap.layerExists(withId: id)
    }

    @objc(addLayerWithJson:belowLayerId:error:)
    public func addLayer(json: String, belowLayerId: String?) throws {
        try mapView.mapboxMap.addLayer(
            with: TRMJson.readObject(json),
            layerPosition: belowLayerId.map { .below($0) })
    }

    @objc(updateLayerWithId:json:error:)
    public func updateLayer(withId id: String, json: String) throws {
        try mapView.mapboxMap.setLayerProperties(for: id, properties: TRMJson.readObject(json))
    }

    @objc(removeLayerWithId:error:)
    public func removeLayer(withId id: String) throws {
        try mapView.mapboxMap.removeLayer(withId: id)
    }

    @objc(addImage:withId:isTemplate:error:)
    public func addImage(_ image: UIImage, withId id: String, isTemplate: Bool) throws {
        try mapView.mapboxMap.addImage(image, id: id, sdf: isTemplate)
    }

    @objc(removeImageWithId:error:)
    public func removeImage(withId id: String) throws {
        try mapView.mapboxMap.removeImage(withId: id)
    }

    @objc(queryFeaturesAtPoint:layerIds:completion:)
    public func queryFeatures(
        at point: CGPoint,
        layerIds: [String]?,
        completion: @escaping ([TRMRenderedFeature]?, NSError?) -> Void
    ) {
        let options = RenderedQueryOptions(layerIds: layerIds, filter: nil)

        mapView.mapboxMap.queryRenderedFeatures(with: point, options: options) { result in
            do {
                completion(try result.get().map(TRMRenderedFeature.init(feature:)), nil)
            } catch {
                completion(nil, error as NSError)
            }
        }
    }

    private func observeMap() {
        mapView.mapboxMap.onCameraChanged.observe { [weak self] event in
            self?.cameraChangedHandler?(TRMCamera(cameraState: event.cameraState))
        }.store(in: &cancelables)

        mapView.mapboxMap.onMapLoadingError.observe { [weak self] event in
            self?.loadingFailedHandler?(event.message)
        }.store(in: &cancelables)

        mapView.gestures.onMapTap.observe { [weak self] context in
            self?.tappedHandler?(context.coordinate, context.point)
        }.store(in: &cancelables)
    }
}
