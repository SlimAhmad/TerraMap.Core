// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.Locations.Exceptions
{
    internal class LocationDependencyValidationException : Xeption
    {
        public LocationDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
