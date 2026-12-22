// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections;
using TerraMap.Abstractions.Tiles.Exceptions;
using Xeptions;

namespace TerraMap.Providers.OpenStreetMap.Models.Providers.Exceptions
{
    public class OpenStreetMapTileProviderDependencyException : Xeption, ITileProviderDependencyException
    {
        public OpenStreetMapTileProviderDependencyException(string message, Xeption innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
