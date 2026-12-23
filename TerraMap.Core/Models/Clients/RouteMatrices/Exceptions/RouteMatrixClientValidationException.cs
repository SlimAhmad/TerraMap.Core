// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections;
using Xeptions;

namespace TerraMap.Core.Models.Clients.RouteMatrices.Exceptions
{
    public class RouteMatrixClientValidationException : Xeption
    {
        public RouteMatrixClientValidationException(string message, Xeption innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
