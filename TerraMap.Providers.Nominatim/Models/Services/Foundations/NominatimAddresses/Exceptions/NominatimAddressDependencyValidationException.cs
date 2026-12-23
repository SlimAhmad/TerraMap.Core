// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Nominatim.Models.Services.Foundations.NominatimAddresses.Exceptions
{
    internal class NominatimAddressDependencyValidationException : Xeption
    {
        public NominatimAddressDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
