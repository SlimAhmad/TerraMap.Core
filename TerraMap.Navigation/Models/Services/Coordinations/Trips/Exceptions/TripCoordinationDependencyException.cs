// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Navigation.Models.Services.Coordinations.Trips.Exceptions
{
    internal class TripCoordinationDependencyException : Xeption
    {
        public TripCoordinationDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
