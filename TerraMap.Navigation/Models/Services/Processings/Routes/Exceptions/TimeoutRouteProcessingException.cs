// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Navigation.Models.Services.Processings.Routes.Exceptions
{
    public class TimeoutRouteProcessingException : Xeption
    {
        public TimeoutRouteProcessingException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
