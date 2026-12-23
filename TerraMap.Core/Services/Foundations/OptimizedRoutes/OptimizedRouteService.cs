// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.OptimizedRoutes;

namespace TerraMap.Core.Services.Foundations.OptimizedRoutes
{
    internal partial class OptimizedRouteService : IOptimizedRouteService
    {
        private readonly IOptimizedRouteBroker optimizedRouteBroker;
        private readonly ILoggingBroker loggingBroker;

        public OptimizedRouteService(IOptimizedRouteBroker optimizedRouteBroker, ILoggingBroker loggingBroker)
        {
            this.optimizedRouteBroker = optimizedRouteBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<OptimizedRoute> RetrieveOptimizedRouteAsync(
            OptimizedRouteRequest optimizedRouteRequest,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
