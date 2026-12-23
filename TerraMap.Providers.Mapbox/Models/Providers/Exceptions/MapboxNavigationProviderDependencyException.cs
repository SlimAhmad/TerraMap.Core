// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections;
using TerraMap.Abstractions.NavigationSessions.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Providers.Exceptions
{
    public class MapboxNavigationProviderDependencyException :
        Xeption,
        INavigationProviderDependencyException
    {
        public MapboxNavigationProviderDependencyException(
            string message,
            Xeption innerException,
            IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
