// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Navigation.Models.Services.Processings.Trips.Exceptions
{
    internal class TripProcessingServiceException : Xeption
    {
        public TripProcessingServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
