// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Processings.Locations.Exceptions
{
    internal class LocationProcessingServiceException : Xeption
    {
        public LocationProcessingServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
