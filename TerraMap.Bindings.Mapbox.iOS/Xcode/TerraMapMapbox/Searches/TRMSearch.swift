// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

import CoreLocation
import Foundation
import MapboxMaps
import MapboxSearch

/// Finds places by text or by position. Call it from the main thread.
@objc(TRMSearch)
public final class TRMSearch: NSObject {
    private let searchEngine: SearchEngine

    @objc public override init() {
        self.searchEngine = SearchEngine(
            accessToken: MapboxOptions.accessToken,
            locationProvider: nil,
            apiType: .searchBox)

        super.init()
    }

    /// Pass `near` to prefer places that are close to it.
    @objc(findPlacesWithQuery:near:countries:language:limit:completion:)
    public func findPlaces(
        query: String,
        near: CLLocation?,
        countries: [String]?,
        language: String?,
        limit: Int,
        completion: @escaping ([TRMPlace]?, NSError?) -> Void
    ) {
        let options = SearchOptions(
            countries: countries,
            languages: language.map { [$0] },
            limit: limit,
            proximity: near?.coordinate)

        searchEngine.forward(query: query, options: options) { result in
            TRMSearch.finish(result, completion: completion)
        }
    }

    @objc(findPlacesAt:language:limit:completion:)
    public func findPlaces(
        at coordinate: CLLocationCoordinate2D,
        language: String?,
        limit: Int,
        completion: @escaping ([TRMPlace]?, NSError?) -> Void
    ) {
        let options = ReverseGeocodingOptions(
            point: coordinate,
            limit: limit,
            languages: language.map { [$0] })

        searchEngine.reverse(options: options) { result in
            TRMSearch.finish(result, completion: completion)
        }
    }

    private static func finish(
        _ result: Result<[any SearchResult], SearchError>,
        completion: ([TRMPlace]?, NSError?) -> Void
    ) {
        switch result {
        case .success(let results):
            completion(results.map(TRMPlace.init(result:)), nil)
        case .failure(let error):
            completion(nil, error as NSError)
        }
    }
}
