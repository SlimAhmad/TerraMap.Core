// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTrips.Exceptions
{
    public class InvalidMapboxTripRequestException : Xeption
    {
        public InvalidMapboxTripRequestException(string message)
            : base(message)
        { }
    }
}
