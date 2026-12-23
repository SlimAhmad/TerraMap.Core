// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Navigation.Models.Services.Orchestrations.TripGuidances.Exceptions
{
    internal class TripGuidanceOrchestrationDependencyValidationException : Xeption
    {
        public TripGuidanceOrchestrationDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
