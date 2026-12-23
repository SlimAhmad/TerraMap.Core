// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Navigation.Models.Services.Processings.Locations.Exceptions
{
    internal class LocationProcessingDependencyException : Xeption
    {
        public LocationProcessingDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
