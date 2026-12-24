// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

import Foundation
import MapboxMaps

/// Holds the Mapbox token that Maps, Navigation and Search all use.
@objc(TRMAccount)
public final class TRMAccount: NSObject {
    @objc public static var accessToken: String {
        get { MapboxOptions.accessToken }
        set { MapboxOptions.accessToken = newValue }
    }
}
