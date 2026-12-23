// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.Mapbox
{
    public abstract partial class MapboxMapRenderer
    {
        /// <inheritdoc />
        public List<MapStyle> MapStyles => throw new NotImplementedException();

        /// <inheritdoc />
        public ValueTask SetStyleAsync(MapStyle mapStyle, CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        /// <inheritdoc />
        public ValueTask SetStyleAsync(MapStyleType mapStyleType, CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
