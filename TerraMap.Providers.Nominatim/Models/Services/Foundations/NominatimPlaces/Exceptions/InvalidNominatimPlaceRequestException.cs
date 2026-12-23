// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Nominatim.Models.Services.Foundations.NominatimPlaces.Exceptions
{
    public class InvalidNominatimPlaceRequestException : Xeption
    {
        public InvalidNominatimPlaceRequestException(string message)
            : base(message)
        { }
    }
}
