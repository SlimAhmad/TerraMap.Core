// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Core.Tests.Unit.Architectures.Fakes.Services.Coordinations;
using TerraMap.Core.Tests.Unit.Architectures.Fakes.Services.Orchestrations;

namespace TerraMap.Core.Tests.Unit.Architectures.Fakes.Services.Managements
{
    internal interface IRouteManagementService { }
    internal interface IPlaceManagementService { }

    internal class RouteManagementService(
        IRouteCoordinationService routeCoordinationService,
        IPlaceCoordinationService placeCoordinationService) : IRouteManagementService { }

    internal class OrchestrationManagementService(
        IRouteOrchestrationService routeOrchestrationService,
        IPlaceOrchestrationService placeOrchestrationService) : IRouteManagementService { }
}
