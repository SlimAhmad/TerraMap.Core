// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Navigation.Models.Services.Processings.Routes.Exceptions
{
    internal class RouteProcessingServiceException : Xeption
    {
        public RouteProcessingServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
