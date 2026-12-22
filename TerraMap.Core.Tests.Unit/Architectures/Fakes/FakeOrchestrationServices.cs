// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Core.Tests.Unit.Architectures.Fakes.Services.Foundations;
using TerraMap.Core.Tests.Unit.Architectures.Fakes.Services.Processings;

namespace TerraMap.Core.Tests.Unit.Architectures.Fakes.Services.Orchestrations
{
    internal interface IRouteOrchestrationService { }
    internal interface IPlaceOrchestrationService { }

    internal class TwoFoundationOrchestrationService(
        IRouteService routeService,
        IPlaceService placeService) : IRouteOrchestrationService { }

    internal class ThreeFoundationOrchestrationService(
        IRouteService routeService,
        IPlaceService placeService,
        ILocationService locationService) : IRouteOrchestrationService { }

    internal class TwoProcessingOrchestrationService(
        IRouteProcessingService routeProcessingService,
        IPlaceProcessingService placeProcessingService) : IRouteOrchestrationService { }

    internal class OneFoundationOrchestrationService(
        IRouteService routeService) : IRouteOrchestrationService { }

    internal class FourFoundationOrchestrationService(
        IRouteService routeService,
        IPlaceService placeService,
        ILocationService locationService,
        IAddressService addressService) : IRouteOrchestrationService { }

    internal class MixedOrchestrationService(
        IRouteService routeService,
        IPlaceProcessingService placeProcessingService) : IRouteOrchestrationService { }
}
