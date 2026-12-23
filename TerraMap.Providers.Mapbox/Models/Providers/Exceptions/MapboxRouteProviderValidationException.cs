// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections;
using TerraMap.Abstractions.Routes.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Providers.Exceptions
{
    public class MapboxRouteProviderValidationException : Xeption, IRouteProviderValidationException
    {
        public MapboxRouteProviderValidationException(
            string message,
            Xeption innerException,
            IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
