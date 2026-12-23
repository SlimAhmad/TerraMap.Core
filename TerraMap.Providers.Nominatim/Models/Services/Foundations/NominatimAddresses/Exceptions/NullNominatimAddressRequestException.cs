// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Nominatim.Models.Services.Foundations.NominatimAddresses.Exceptions
{
    public class NullNominatimAddressRequestException : Xeption
    {
        public NullNominatimAddressRequestException(string message)
            : base(message)
        { }
    }
}
