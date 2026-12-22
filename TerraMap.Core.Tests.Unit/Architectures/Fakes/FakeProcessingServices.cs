// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Core.Tests.Unit.Architectures.Fakes.Brokers;
using TerraMap.Core.Tests.Unit.Architectures.Fakes.Services.Foundations;

namespace TerraMap.Core.Tests.Unit.Architectures.Fakes.Services.Processings
{
    internal interface IRouteProcessingService { }
    internal interface IPlaceProcessingService { }

    internal class RouteProcessingService(
        IRouteService routeService,
        ILoggingBroker loggingBroker) : IRouteProcessingService { }

    internal class BrokerRouteProcessingService(IRouteBroker routeBroker) : IRouteProcessingService { }

    internal class TwoFoundationRouteProcessingService(
        IRouteService routeService,
        IPlaceService placeService) : IRouteProcessingService { }
}
