// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.MatchedRoutes.Exceptions
{
    public class NullMatchedRouteRequestException : Xeption
    {
        public NullMatchedRouteRequestException(string message)
            : base(message)
        { }
    }
}
