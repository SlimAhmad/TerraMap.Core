// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxPlaces.Exceptions
{
    public class NullMapboxPlaceRequestException : Xeption
    {
        public NullMapboxPlaceRequestException(string message)
            : base(message)
        { }
    }
}
