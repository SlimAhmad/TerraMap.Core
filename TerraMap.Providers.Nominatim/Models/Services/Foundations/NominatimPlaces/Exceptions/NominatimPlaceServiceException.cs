// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Nominatim.Models.Services.Foundations.NominatimPlaces.Exceptions
{
    internal class NominatimPlaceServiceException : Xeption
    {
        public NominatimPlaceServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
