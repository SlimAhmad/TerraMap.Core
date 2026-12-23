// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.MatchedRoutes.Exceptions
{
    public class NotFoundMatchedRouteException : Xeption
    {
        public NotFoundMatchedRouteException(string message)
            : base(message)
        { }
    }
}
