// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.MatchedRoutes.Exceptions
{
    public class InvalidMatchedRouteRequestException : Xeption
    {
        public InvalidMatchedRouteRequestException(string message)
            : base(message)
        { }
    }
}
