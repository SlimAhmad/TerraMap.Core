// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Core.Tests.Unit.Architectures.Fakes.Services.Coordinations;
using TerraMap.Core.Tests.Unit.Architectures.Fakes.Services.Managements;

namespace TerraMap.Core.Tests.Unit.Architectures.Fakes.Services.UberManagements
{
    internal class RouteUberManagementService(
        IRouteManagementService routeManagementService,
        IPlaceManagementService placeManagementService) { }

    internal class CoordinationUberManagementService(
        IRouteCoordinationService routeCoordinationService,
        IPlaceCoordinationService placeCoordinationService) { }
}
