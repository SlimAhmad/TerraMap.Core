// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Core.Tests.Unit.Architectures.Fakes.Clients;
using TerraMap.Core.Tests.Unit.Architectures.Fakes.Services.Foundations;

namespace TerraMap.Core.Tests.Unit.Architectures.Fakes.Services.Views
{
    internal class RouteViewService
    {
        public RouteViewService(IRouteClient routeClient)
        { }
    }

    internal class TwoClientRouteViewService
    {
        public TwoClientRouteViewService(IRouteClient routeClient, IPlaceClient placeClient)
        { }
    }

    internal class FoundationRouteViewService
    {
        public FoundationRouteViewService(IRouteService routeService)
        { }
    }
}
