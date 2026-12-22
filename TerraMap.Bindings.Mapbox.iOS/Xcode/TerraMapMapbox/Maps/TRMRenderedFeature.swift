// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

import Foundation
import MapboxMaps

/// A feature that the map has drawn at a point.
@objc(TRMRenderedFeature)
public final class TRMRenderedFeature: NSObject {
    @objc public let sourceId: String
    @objc public let sourceLayerId: String?
    @objc public let layerIds: [String]
    @objc public let geoJson: String

    init(feature: QueriedRenderedFeature) throws {
        let geoJson = try JSONEncoder().encode(feature.queriedFeature.feature)

        self.sourceId = feature.queriedFeature.source
        self.sourceLayerId = feature.queriedFeature.sourceLayer
        self.layerIds = feature.layers
        self.geoJson = String(decoding: geoJson, as: UTF8.self)
    }
}
