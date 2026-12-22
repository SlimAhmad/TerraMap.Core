// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

import CoreLocation
import Foundation
import MapboxSearch

@objc(TRMPlace)
public final class TRMPlace: NSObject {
    @objc public let mapboxId: String?
    @objc public let name: String
    @objc public let address: String?
    @objc public let coordinate: CLLocationCoordinate2D
    @objc public let categories: [String]

    init(result: any SearchResult) {
        self.mapboxId = result.mapboxId
        self.name = result.name
        self.address = result.address?.formattedAddress(style: .full) ?? result.descriptionText
        self.coordinate = result.coordinate
        self.categories = result.categories ?? []
    }
}
