// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

import CoreLocation
import Foundation
import MapboxMaps

/// A camera position. Zoom levels are Mapbox's own, which use 512-pixel tiles.
@objc(TRMCamera)
public final class TRMCamera: NSObject {
    @objc public let center: CLLocationCoordinate2D
    @objc public let zoom: Double
    @objc public let bearing: Double
    @objc public let pitch: Double

    @objc(initWithCenter:zoom:bearing:pitch:)
    public init(center: CLLocationCoordinate2D, zoom: Double, bearing: Double, pitch: Double) {
        self.center = center
        self.zoom = zoom
        self.bearing = bearing
        self.pitch = pitch
    }

    convenience init(cameraState: CameraState) {
        self.init(
            center: cameraState.center,
            zoom: Double(cameraState.zoom),
            bearing: cameraState.bearing,
            pitch: Double(cameraState.pitch))
    }

    var cameraOptions: CameraOptions {
        CameraOptions(center: center, zoom: CGFloat(zoom), bearing: bearing, pitch: CGFloat(pitch))
    }
}
