// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Views.Models.Views.MapViews.Exceptions
{
    public class NotFoundMapViewException : Xeption
    {
        public NotFoundMapViewException(string message)
            : base(message)
        { }
    }
}
