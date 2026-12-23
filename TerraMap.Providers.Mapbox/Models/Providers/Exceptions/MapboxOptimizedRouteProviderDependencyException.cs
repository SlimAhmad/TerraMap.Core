// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections;
using TerraMap.Abstractions.OptimizedRoutes.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Providers.Exceptions
{
    public class MapboxOptimizedRouteProviderDependencyException : Xeption, IOptimizedRouteProviderDependencyException
    {
        public MapboxOptimizedRouteProviderDependencyException(
            string message,
            Xeption innerException,
            IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
