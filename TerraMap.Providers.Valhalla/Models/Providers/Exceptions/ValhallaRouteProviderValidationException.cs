// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections;
using TerraMap.Abstractions.Routes.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Valhalla.Models.Providers.Exceptions
{
    public class ValhallaRouteProviderValidationException : Xeption, IRouteProviderValidationException
    {
        public ValhallaRouteProviderValidationException(
            string message,
            Xeption innerException,
            IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
