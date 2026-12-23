// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Providers.Vroom.Models.Services.Foundations.VroomFleetPlans.Exceptions
{
    public class TimeoutVroomFleetPlanException : Xeption
    {
        public TimeoutVroomFleetPlanException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
