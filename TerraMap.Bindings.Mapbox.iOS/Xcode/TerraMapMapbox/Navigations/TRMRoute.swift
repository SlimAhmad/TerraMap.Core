// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

import CoreLocation
import Foundation
import MapboxDirections

/// One route. Distances are in metres and times are in seconds.
@objc(TRMRoute)
public final class TRMRoute: NSObject {
    @objc public let distance: Double
    @objc public let expectedTravelTime: Double
    @objc public let shape: [CLLocation]
    @objc public let steps: [TRMRouteStep]

    init(route: Route) {
        self.distance = route.distance
        self.expectedTravelTime = route.expectedTravelTime
        self.shape = TRMRoute.locations(route.shape?.coordinates)
        self.steps = route.legs.flatMap(\.steps).map(TRMRouteStep.init(step:))
    }

    static func locations(_ coordinates: [CLLocationCoordinate2D]?) -> [CLLocation] {
        (coordinates ?? []).map { CLLocation(latitude: $0.latitude, longitude: $0.longitude) }
    }
}

@objc(TRMRouteStep)
public final class TRMRouteStep: NSObject {
    @objc public let instructions: String
    @objc public let maneuverType: String
    @objc public let maneuverDirection: String?
    @objc public let maneuverLocation: CLLocationCoordinate2D
    @objc public let distance: Double
    @objc public let expectedTravelTime: Double

    init(step: RouteStep) {
        self.instructions = step.instructions
        self.maneuverType = step.maneuverType.rawValue
        self.maneuverDirection = step.maneuverDirection?.rawValue
        self.maneuverLocation = step.maneuverLocation
        self.distance = step.distance
        self.expectedTravelTime = step.expectedTravelTime
    }
}
