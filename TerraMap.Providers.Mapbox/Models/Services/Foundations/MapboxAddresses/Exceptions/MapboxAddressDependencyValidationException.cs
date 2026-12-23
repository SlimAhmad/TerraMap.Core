// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxAddresses.Exceptions
{
    internal class MapboxAddressDependencyValidationException : Xeption
    {
        public MapboxAddressDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
