// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTrips.Exceptions
{
    public class InvalidMapboxTripException : Xeption
    {
        public InvalidMapboxTripException(string message)
            : base(message)
        { }
    }
}
