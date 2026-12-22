// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Tiles.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.Tiles
{
    internal class FakeTileProviderValidationException : Exception, ITileProviderValidationException
    {
        public FakeTileProviderValidationException(string message)
            : base(message)
        { }
    }
}
