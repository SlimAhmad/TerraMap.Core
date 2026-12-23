// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.MatchedRoutes.Exceptions
{
    internal class MatchedRouteDependencyException : Xeption
    {
        public MatchedRouteDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
