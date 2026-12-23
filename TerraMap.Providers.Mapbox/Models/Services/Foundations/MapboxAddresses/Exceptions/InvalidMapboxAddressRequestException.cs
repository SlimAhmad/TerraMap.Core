// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxAddresses.Exceptions
{
    public class InvalidMapboxAddressRequestException : Xeption
    {
        public InvalidMapboxAddressRequestException(string message)
            : base(message)
        { }
    }
}
