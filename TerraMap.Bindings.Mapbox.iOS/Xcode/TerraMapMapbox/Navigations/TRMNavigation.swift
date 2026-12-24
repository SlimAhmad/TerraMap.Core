// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

import Combine
import CoreLocation
import Foundation
import MapboxDirections
import MapboxMaps
import MapboxNavigationCore

/// Requests routes and guides the traveller along one.
/// Mapbox allows one of these at a time, so release the first before you create another.
@MainActor
@objc(TRMNavigation)
public final class TRMNavigation: NSObject {
    @objc public var progressHandler: ((TRMRouteProgress) -> Void)?
    @objc public var bannerInstructionHandler: ((TRMBannerInstruction) -> Void)?
    @objc public var spokenInstructionHandler: ((TRMSpokenInstruction) -> Void)?
    @objc public var locationHandler: ((CLLocation, String?) -> Void)?
    @objc public var waypointReachedHandler: ((Int) -> Void)?
    @objc public var destinationReachedHandler: (() -> Void)?
    @objc public var reroutingHandler: ((TRMReroutingStatus) -> Void)?
    @objc public var failedHandler: ((NSError) -> Void)?

    private let provider: MapboxNavigationProvider
    private var subscriptions = Set<AnyCancellable>()

    @objc(initWithSimulatedLocation:language:)
    public init(simulatesLocation: Bool, language: String?) {
        self.provider = MapboxNavigationProvider(
            coreConfig: CoreConfig(
                credentials: NavigationCoreApiConfiguration(accessToken: MapboxOptions.accessToken),
                locationSource: simulatesLocation ? .simulation() : .live,
                locale: language.map(Locale.init(identifier:)) ?? .current))

        super.init()
        observeNavigation()
    }

    @objc(requestRoutesThrough:profile:language:includesAlternatives:completion:)
    public func requestRoutes(
        through locations: [CLLocation],
        profile: String,
        language: String?,
        includesAlternatives: Bool,
        completion: @escaping (TRMRoutes?, NSError?) -> Void
    ) {
        let options = NavigationRouteOptions(
            coordinates: locations.map(\.coordinate),
            profileIdentifier: ProfileIdentifier(rawValue: profile))

        options.includesAlternativeRoutes = includesAlternatives

        if let language {
            options.locale = Locale(identifier: language)
        }

        finish(provider.routingProvider().calculateRoutes(options: options), completion: completion)
    }

    @objc(matchLocations:profile:language:completion:)
    public func match(
        locations: [CLLocation],
        profile: String,
        language: String?,
        completion: @escaping (TRMRoutes?, NSError?) -> Void
    ) {
        let options = NavigationMatchOptions(
            coordinates: locations.map(\.coordinate),
            profileIdentifier: ProfileIdentifier(rawValue: profile))


        if let language {
            options.locale = Locale(identifier: language)
        }

        finish(provider.routingProvider().calculateRoutes(options: options), completion: completion)
    }

    /// Follows the route at `routeIndex` in `routes.routes`.
    @objc(startGuidanceWithRoutes:routeIndex:completion:)
    public func startGuidance(
        with routes: TRMRoutes,
        routeIndex: Int,
        completion: @escaping (NSError?) -> Void
    ) {
        guard routes.routes.indices.contains(routeIndex) else {
            completion(TRMError.make(.unknownRoute, "There is no route \(routeIndex)."))
            return
        }

        Task { @MainActor in
            var navigationRoutes = routes.navigationRoutes

            if routeIndex > 0 {
                guard let selectedRoutes =
                    await navigationRoutes.selectingAlternativeRoute(at: routeIndex - 1)
                else {
                    completion(TRMError.make(.unknownRoute, "Route \(routeIndex) is no longer available."))
                    return
                }

                navigationRoutes = selectedRoutes
            }

            provider.tripSession().startActiveGuidance(with: navigationRoutes, startLegIndex: 0)
            completion(nil)
        }
    }

    @objc public func startFreeDrive() {
        provider.tripSession().startFreeDrive()
    }

    @objc public func stop() {
        provider.tripSession().setToIdle()
    }

    private func finish(
        _ request: RoutingProvider.FetchTask,
        completion: @escaping (TRMRoutes?, NSError?) -> Void
    ) {
        Task { @MainActor in
            do {
                completion(TRMRoutes(navigationRoutes: try await request.value), nil)
            } catch {
                completion(nil, error as NSError)
            }
        }
    }

    private func observeNavigation() {
        let navigation = provider.navigation()

        navigation.routeProgress.compactMap { $0 }.sink { [weak self] state in
            self?.progressHandler?(TRMRouteProgress(progress: state.routeProgress))
        }.store(in: &subscriptions)

        navigation.bannerInstructions.sink { [weak self] state in
            self?.bannerInstructionHandler?(TRMBannerInstruction(banner: state.visualInstruction))
        }.store(in: &subscriptions)

        navigation.voiceInstructions.sink { [weak self] state in
            self?.spokenInstructionHandler?(TRMSpokenInstruction(instruction: state.spokenInstruction))
        }.store(in: &subscriptions)

        navigation.locationMatching.sink { [weak self] state in
            self?.locationHandler?(state.enhancedLocation, state.roadName?.text)
        }.store(in: &subscriptions)

        navigation.waypointsArrival.sink { [weak self] status in
            self?.report(arrival: status.event)
        }.store(in: &subscriptions)

        navigation.rerouting.sink { [weak self] status in
            self?.report(rerouting: status.event)
        }.store(in: &subscriptions)

        navigation.errors.sink { [weak self] error in
            self?.failedHandler?(error as NSError)
        }.store(in: &subscriptions)
    }

    private func report(arrival event: any WaypointArrivalEvent) {
        switch event {
        case let waypoint as WaypointArrivalStatus.Events.ToWaypoint:
            waypointReachedHandler?(waypoint.legIndex)
        case is WaypointArrivalStatus.Events.ToFinalDestination:
            destinationReachedHandler?()
        default:
            break
        }
    }

    private func report(rerouting event: any ReroutingEvent) {
        switch event {
        case is ReroutingStatus.Events.FetchingRoute:
            reroutingHandler?(.fetching)
        case is ReroutingStatus.Events.Fetched:
            reroutingHandler?(.fetched)
        case is ReroutingStatus.Events.Interrupted:
            reroutingHandler?(.interrupted)
        case is ReroutingStatus.Events.Failed:
            reroutingHandler?(.failed)
        default:
            break
        }
    }
}
