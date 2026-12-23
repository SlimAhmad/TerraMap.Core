// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Brokers.Loggings;
using TerraMap.Navigation.Brokers.Routes;

namespace TerraMap.Navigation.Services.Foundations.Routes
{
    internal partial class RouteService : IRouteService
    {
        private readonly IRouteBroker routeBroker;
        private readonly ILoggingBroker loggingBroker;

        public RouteService(IRouteBroker routeBroker, ILoggingBroker loggingBroker)
        {
            this.routeBroker = routeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<List<Route>> RetrieveRoutesAsync(
            RouteRequest routeRequest,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
