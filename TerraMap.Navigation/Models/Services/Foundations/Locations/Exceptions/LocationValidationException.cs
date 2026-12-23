// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Navigation.Models.Services.Foundations.Locations.Exceptions
{
    internal class LocationValidationException : Xeption
    {
        public LocationValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
