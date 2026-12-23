// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Blazor.Views.Bases
{
    public partial class OverlayBase
    {
        private bool HasPlace() =>
            Anchor is not null && (Anchor.Coordinate is not null || Anchor.FeatureId is not null);

        private bool IsShown()
        {
            return this.shownAnchor is not null
                && this.isShownDraggable == IsDraggable
                && this.shownAnchor.SourceId == Anchor.SourceId
                && this.shownAnchor.FeatureId == Anchor.FeatureId
                && IsSame(this.shownAnchor.Coordinate, Anchor.Coordinate);
        }

        private static bool IsSame(Coordinate firstCoordinate, Coordinate secondCoordinate)
        {
            return firstCoordinate?.Latitude == secondCoordinate?.Latitude
                && firstCoordinate?.Longitude == secondCoordinate?.Longitude;
        }

        // The app can change its own anchor later, so the shown one is a copy.
        private static MapAnchor Copy(MapAnchor mapAnchor)
        {
            return new MapAnchor
            {
                Coordinate = Copy(mapAnchor.Coordinate),
                SourceId = mapAnchor.SourceId,
                FeatureId = mapAnchor.FeatureId
            };
        }

        private static Coordinate Copy(Coordinate coordinate)
        {
            return coordinate is null
                ? null
                : new Coordinate { Latitude = coordinate.Latitude, Longitude = coordinate.Longitude };
        }
    }
}
