// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTrips.Exceptions
{
    public class NotFoundMapboxTripException : Xeption
    {
        public NotFoundMapboxTripException(string message)
            : base(message)
        { }
    }
}
