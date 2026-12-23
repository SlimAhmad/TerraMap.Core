// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.OfflineRegions;
using TerraMap.Core.Models.Services.Foundations.OfflineRegions.Exceptions;

namespace TerraMap.Core.Services.Foundations.OfflineRegions
{
    internal partial class OfflineRegionService
    {
        private const int MinimumZoom = 0;
        private const int MaximumZoom = 30;

        private static void ValidateOfflineRegionOnAdd(OfflineRegion offlineRegion)
        {
            ValidateOfflineRegionIsNotNull(offlineRegion);

            Validate(
                (Rule: IsInvalid(offlineRegion.Id), Parameter: nameof(OfflineRegion.Id)),
                (Rule: IsInvalid(offlineRegion.Name), Parameter: nameof(OfflineRegion.Name)),
                (Rule: IsInvalid(offlineRegion.Bounds), Parameter: nameof(OfflineRegion.Bounds)),

                (Rule: IsInvalid(offlineRegion.MinimumZoom, offlineRegion.MaximumZoom),
                    Parameter: nameof(OfflineRegion.MinimumZoom)));
        }

        private static void ValidateOfflineRegionIsNotNull(OfflineRegion offlineRegion)
        {
            if (offlineRegion is null)
            {
                throw new NullOfflineRegionException(message: "Offline region is null.");
            }
        }

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Id is required"
        };

        private static dynamic IsInvalid(string text) => new
        {
            Condition = string.IsNullOrWhiteSpace(text),
            Message = "Text is required"
        };

        private static dynamic IsInvalid(CoordinateBounds bounds) => new
        {
            Condition = bounds is not
            {
                South: >= -90 and <= 90,
                West: >= -180 and <= 180,
                North: >= -90 and <= 90,
                East: >= -180 and <= 180
            } || bounds.South > bounds.North,

            Message = "Latitudes must be between -90 and 90 with south below north, " +
                "and longitudes between -180 and 180"
        };

        private static dynamic IsInvalid(int minimumZoom, int maximumZoom) => new
        {
            Condition = minimumZoom < MinimumZoom
                || maximumZoom > MaximumZoom
                || minimumZoom > maximumZoom,

            Message = $"Zoom levels must be between {MinimumZoom} and {MaximumZoom}, with the minimum first"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidOfflineRegionException =
                new InvalidOfflineRegionException(
                    message: "Offline region is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidOfflineRegionException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidOfflineRegionException.ThrowIfContainsErrors();
        }
    }
}
