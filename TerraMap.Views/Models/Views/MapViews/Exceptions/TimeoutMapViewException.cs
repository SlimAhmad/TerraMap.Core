// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Views.Models.Views.MapViews.Exceptions
{
    public class TimeoutMapViewException : Xeption
    {
        public TimeoutMapViewException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
