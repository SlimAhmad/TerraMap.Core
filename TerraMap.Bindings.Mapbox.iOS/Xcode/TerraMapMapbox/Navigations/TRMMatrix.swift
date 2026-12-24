// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

import CoreLocation
import Foundation
import MapboxDirections
import MapboxMaps

/// Travel times and distances between many places.
@objc(TRMMatrix)
public final class TRMMatrix: NSObject {
    private let response: MatrixResponse

    init(response: MatrixResponse) {
        self.response = response
    }

    /// In metres. Not a number when Mapbox found no way between the two places.
    @objc(distanceFromSource:toDestination:)
    public func distance(fromSource sourceIndex: Int, toDestination destinationIndex: Int) -> Double {
        response.distance(from: sourceIndex, to: destinationIndex) ?? .nan
    }

    /// In seconds. Not a number when Mapbox found no way between the two places.
    @objc(travelTimeFromSource:toDestination:)
    public func travelTime(fromSource sourceIndex: Int, toDestination destinationIndex: Int) -> Double {
        response.travelTime(from: sourceIndex, to: destinationIndex) ?? .nan
    }

    @objc(requestFromSources:toDestinations:profile:completion:)
    public static func request(
        fromSources sources: [CLLocation],
        toDestinations destinations: [CLLocation],
        profile: String,
        completion: @escaping (TRMMatrix?, NSError?) -> Void
    ) {
        let options = MatrixOptions(
            sources: sources.map { Waypoint(coordinate: $0.coordinate) },
            destinations: destinations.map { Waypoint(coordinate: $0.coordinate) },
            profileIdentifier: ProfileIdentifier(rawValue: profile))

        options.attributeOptions = [.distance, .expectedTravelTime]
        let matrix = Matrix(credentials: Credentials(accessToken: MapboxOptions.accessToken))

        matrix.calculate(options) { result in
            DispatchQueue.main.async {
                switch result {
                case .success(let response):
                    completion(TRMMatrix(response: response), nil)
                case .failure(let error):
                    completion(nil, error as NSError)
                }
            }
        }
    }
}
