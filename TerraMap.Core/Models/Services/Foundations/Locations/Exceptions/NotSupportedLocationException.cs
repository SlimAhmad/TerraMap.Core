// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.Locations.Exceptions
{
    public class NotSupportedLocationException : Xeption
    {
        public NotSupportedLocationException(string message)
            : base(message)
        { }
    }
}
