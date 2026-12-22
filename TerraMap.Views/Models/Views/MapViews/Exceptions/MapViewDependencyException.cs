// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Views.Models.Views.MapViews.Exceptions
{
    public class MapViewDependencyException : Xeption
    {
        public MapViewDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
