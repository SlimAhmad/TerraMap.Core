// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxAddresses.Exceptions
{
    internal class MapboxAddressDependencyException : Xeption
    {
        public MapboxAddressDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
