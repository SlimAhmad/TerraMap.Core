// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Navigation.Models.Services.Coordinations.Trips.Exceptions
{
    internal class TripCoordinationServiceException : Xeption
    {
        public TripCoordinationServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
