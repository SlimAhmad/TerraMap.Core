// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

import Foundation
import MapboxNavigationCore

/// The routes that Mapbox found for one request, best route first.
@objc(TRMRoutes)
public final class TRMRoutes: NSObject {
    @objc public let routes: [TRMRoute]

    let navigationRoutes: NavigationRoutes

    init(navigationRoutes: NavigationRoutes) {
        self.navigationRoutes = navigationRoutes

        self.routes = [TRMRoute(route: navigationRoutes.mainRoute.route)]
            + navigationRoutes.alternativeRoutes.map { TRMRoute(route: $0.route) }
    }
}
