// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Navigation.Models.Services.Foundations.Trips.Exceptions
{
    internal class TripServiceException : Xeption
    {
        public TripServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
