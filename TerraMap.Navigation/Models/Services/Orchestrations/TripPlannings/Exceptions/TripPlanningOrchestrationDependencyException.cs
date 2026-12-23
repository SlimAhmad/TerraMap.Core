// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Navigation.Models.Services.Orchestrations.TripPlannings.Exceptions
{
    internal class TripPlanningOrchestrationDependencyException : Xeption
    {
        public TripPlanningOrchestrationDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
