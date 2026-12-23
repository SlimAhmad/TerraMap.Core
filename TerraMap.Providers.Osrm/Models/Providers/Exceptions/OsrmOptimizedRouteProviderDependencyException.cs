// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections;
using TerraMap.Abstractions.OptimizedRoutes.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Osrm.Models.Providers.Exceptions
{
    public class OsrmOptimizedRouteProviderDependencyException : Xeption, IOptimizedRouteProviderDependencyException
    {
        public OsrmOptimizedRouteProviderDependencyException(
            string message,
            Xeption innerException,
            IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
