// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Navigation.Models.Services.Foundations.Routes.Exceptions
{
    public class NullRouteRequestException : Xeption
    {
        public NullRouteRequestException(string message)
            : base(message)
        { }
    }
}
