// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

import Foundation

@objc(TRMErrorCode)
public enum TRMErrorCode: Int {
    case invalidJson = 1
    case invalidStyleUri = 2
    case unknownRoute = 3
}

enum TRMError {
    static let domain = "TerraMapMapbox"

    static func make(_ code: TRMErrorCode, _ message: String) -> NSError {
        NSError(domain: domain, code: code.rawValue, userInfo: [NSLocalizedDescriptionKey: message])
    }
}

enum TRMJson {
    static func readObject(_ json: String) throws -> [String: Any] {
        guard let object = try JSONSerialization.jsonObject(with: Data(json.utf8)) as? [String: Any] else {
            throw TRMError.make(.invalidJson, "The JSON must be an object.")
        }

        return object
    }
}
