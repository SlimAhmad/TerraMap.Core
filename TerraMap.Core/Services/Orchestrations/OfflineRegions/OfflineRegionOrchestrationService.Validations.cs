// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using TerraMap.Abstractions.OfflineRegions;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Orchestrations.OfflineRegions.Exceptions;

namespace TerraMap.Core.Services.Orchestrations.OfflineRegions
{
    internal partial class OfflineRegionOrchestrationService
    {
        private const int MinimumZoom = 0;
        private const int MaximumZoom = 30;

        private static void ValidateOfflineRegionOnDownload(OfflineRegion offlineRegion)
        {
            ValidateOfflineRegionIsNotNull(offlineRegion);

            Validate(
                (Rule: IsInvalid(offlineRegion.Bounds), Parameter: nameof(OfflineRegion.Bounds)),

                (Rule: IsInvalid(offlineRegion.MinimumZoom, offlineRegion.MaximumZoom),
                    Parameter: nameof(OfflineRegion.MinimumZoom)));
        }

        private static void ValidateOfflineRegionIsNotNull(OfflineRegion offlineRegion)
        {
            if (offlineRegion is null)
            {
                throw new NullOfflineRegionOrchestrationException(message: "Offline region is null.");
            }
        }

        private static void ValidateOfflineDownloadIsAllowed(TileCapabilities tileCapabilities)
        {
            if (tileCapabilities is not { IsPersistentCachingAllowed: true, IsOfflineDownloadAllowed: true })
            {
                throw new NotSupportedOfflineRegionOrchestrationException(
                    message: "The tile provider does not allow offline downloads.");
            }
        }

        private static void ValidateTileCount(List<TileCoordinate> tileCoordinates)
        {
            Validate(
                (Rule: IsInvalid(tileCoordinates), Parameter: nameof(OfflineRegion.MaximumZoom)));
        }

        private static void ValidateOfflineRegionExists(OfflineRegion maybeOfflineRegion, Guid offlineRegionId)
        {
            if (maybeOfflineRegion is null)
            {
                throw new NotFoundOfflineRegionOrchestrationException(
                    message: $"Could not find offline region with id: {offlineRegionId}.");
            }
        }

        private static dynamic IsInvalid(object bounds) => new
        {
            Condition = bounds is null,
            Message = "Bounds are required"
        };

        private static dynamic IsInvalid(int minimumZoom, int maximumZoom) => new
        {
            Condition = minimumZoom < MinimumZoom
                || maximumZoom > MaximumZoom
                || minimumZoom > maximumZoom,

            Message = $"Zoom levels must be between {MinimumZoom} and {MaximumZoom}, with the minimum first"
        };

        private static dynamic IsInvalid(List<TileCoordinate> tileCoordinates) => new
        {
            Condition = tileCoordinates.Count > MaximumTileCount,

            Message = $"Region has more than {MaximumTileCount} tiles, " +
                "use a smaller area or fewer zoom levels"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidOfflineRegionOrchestrationException =
                new InvalidOfflineRegionOrchestrationException(
                    message: "Offline region is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidOfflineRegionOrchestrationException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidOfflineRegionOrchestrationException.ThrowIfContainsErrors();
        }
    }
}
