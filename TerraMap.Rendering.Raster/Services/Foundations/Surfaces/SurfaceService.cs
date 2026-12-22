// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SkiaSharp;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.Raster.Brokers.DateTimes;
using TerraMap.Rendering.Raster.Brokers.Geometries;
using TerraMap.Rendering.Raster.Brokers.Loggings;
using TerraMap.Rendering.Raster.Brokers.Surfaces;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces;

namespace TerraMap.Rendering.Raster.Services.Foundations.Surfaces
{
    internal partial class SurfaceService : ISurfaceService
    {
        private readonly ISurfaceBroker surfaceBroker;
        private readonly IGeometryBroker geometryBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public SurfaceService(
            ISurfaceBroker surfaceBroker,
            IGeometryBroker geometryBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.surfaceBroker = surfaceBroker;
            this.geometryBroker = geometryBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask AddOrModifyImageAsync(MapImage mapImage, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMapImageOnAddOrModify(mapImage);
            SKImage image = await this.surfaceBroker.DecodeImageAsync(mapImage.Content);
            ValidateImageIsDecoded(image, name: $"Image {mapImage.Id}");

            var surfaceImage = new SurfaceImage
            {
                Id = mapImage.Id,
                Image = image,
                PixelRatio = mapImage.PixelRatio
            };

            await this.surfaceBroker.UpsertSurfaceImageAsync(surfaceImage);
        },
        cancellationToken);

        public ValueTask<TileImage> AddNextTileImageAsync(
            Scene scene,
            CancellationToken cancellationToken = default) =>
            throw new System.NotImplementedException();
    }
}
