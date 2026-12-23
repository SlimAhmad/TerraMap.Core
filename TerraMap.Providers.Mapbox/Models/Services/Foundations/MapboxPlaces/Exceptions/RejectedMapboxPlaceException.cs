// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxPlaces.Exceptions
{
    public class RejectedMapboxPlaceException : Xeption
    {
        public RejectedMapboxPlaceException(string message)
            : base(message)
        { }
    }
}
