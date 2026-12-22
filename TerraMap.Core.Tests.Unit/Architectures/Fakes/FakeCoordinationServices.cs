// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Core.Tests.Unit.Architectures.Fakes.Services.Orchestrations;
using TerraMap.Core.Tests.Unit.Architectures.Fakes.Services.Processings;

namespace TerraMap.Core.Tests.Unit.Architectures.Fakes.Services.Coordinations
{
    internal interface IRouteCoordinationService { }
    internal interface IPlaceCoordinationService { }

    internal class RouteCoordinationService(
        IRouteOrchestrationService routeOrchestrationService,
        IPlaceOrchestrationService placeOrchestrationService) : IRouteCoordinationService { }

    internal class ProcessingCoordinationService(
        IRouteProcessingService routeProcessingService,
        IPlaceProcessingService placeProcessingService) : IRouteCoordinationService { }
}
