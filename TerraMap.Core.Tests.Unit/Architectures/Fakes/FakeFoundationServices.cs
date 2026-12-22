// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Core.Tests.Unit.Architectures.Fakes.Brokers;

namespace TerraMap.Core.Tests.Unit.Architectures.Fakes.Services.Foundations
{
    internal interface IRouteService { }
    internal interface IPlaceService { }
    internal interface ILocationService { }
    internal interface IAddressService { }

    internal class RouteService(IRouteBroker routeBroker) : IRouteService { }

    internal class SupportedRouteService(
        IRouteBroker routeBroker,
        IGeometryBroker geometryBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker) : IRouteService { }

    internal class BrokerlessRouteService(ILoggingBroker loggingBroker) : IRouteService { }

    internal class TwoBrokerRouteService(
        IRouteBroker routeBroker,
        IPlaceBroker placeBroker) : IRouteService { }

    internal class SameLayerRouteService(IPlaceService placeService) : IRouteService { }
}
