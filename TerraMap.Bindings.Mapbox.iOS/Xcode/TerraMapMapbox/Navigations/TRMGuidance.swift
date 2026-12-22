// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

import CoreLocation
import Foundation
import MapboxDirections
import MapboxNavigationCore

/// How far the traveller is along the route.
@objc(TRMRouteProgress)
public final class TRMRouteProgress: NSObject {
    @objc public let distanceTraveled: Double
    @objc public let distanceRemaining: Double
    @objc public let durationRemaining: Double
    @objc public let fractionTraveled: Double
    @objc public let legIndex: Int
    @objc public let stepDistanceRemaining: Double

    init(progress: RouteProgress) {
        self.distanceTraveled = progress.distanceTraveled
        self.distanceRemaining = progress.distanceRemaining
        self.durationRemaining = progress.durationRemaining
        self.fractionTraveled = progress.fractionTraveled
        self.legIndex = progress.legIndex
        self.stepDistanceRemaining = progress.currentLegProgress.currentStepProgress.distanceRemaining
    }
}

/// A turn to show.
@objc(TRMBannerInstruction)
public final class TRMBannerInstruction: NSObject {
    @objc public let primaryText: String?
    @objc public let secondaryText: String?
    @objc public let maneuverType: String?
    @objc public let maneuverDirection: String?
    @objc public let distanceAlongStep: Double

    init(banner: VisualInstructionBanner) {
        self.primaryText = banner.primaryInstruction.text
        self.secondaryText = banner.secondaryInstruction?.text
        self.maneuverType = banner.primaryInstruction.maneuverType?.rawValue
        self.maneuverDirection = banner.primaryInstruction.maneuverDirection?.rawValue
        self.distanceAlongStep = banner.distanceAlongStep
    }
}

/// A sentence to speak.
@objc(TRMSpokenInstruction)
public final class TRMSpokenInstruction: NSObject {
    @objc public let text: String
    @objc public let ssmlText: String
    @objc public let distanceAlongStep: Double

    init(instruction: SpokenInstruction) {
        self.text = instruction.text
        self.ssmlText = instruction.ssmlText
        self.distanceAlongStep = instruction.distanceAlongStep
    }
}

@objc(TRMReroutingStatus)
public enum TRMReroutingStatus: Int {
    case fetching = 0
    case fetched = 1
    case interrupted = 2
    case failed = 3
}
