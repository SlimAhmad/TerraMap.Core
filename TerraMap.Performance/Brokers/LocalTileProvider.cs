// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------
using System;
using System.Threading;
using System.Threading.Tasks;
using SkiaSharp;
using TerraMap.Abstractions.Tiles;

namespace TerraMap.Performance.Brokers
{
    /// <summary>
    /// Makes every tile at once, so that the measurements show TerraMap and not a network.
    /// </summary>
    internal class LocalTileProvider : ITileProvider
    {
        private const int TileSize = 256;
        internal static readonly SKColor BackgroundColor = SKColors.Beige;
        private readonly byte[] content = CreateContent();

        public string Name => "Local";

        public TileCapabilities Capabilities { get; } = new TileCapabilities
        {
            MinimumZoom = 0,
            MaximumZoom = 19,
            TileSize = TileSize,
            IsPersistentCachingAllowed = true,
            IsOfflineDownloadAllowed = true,
            Attribution = "Local"
        };

        public async ValueTask<Tile> GetTileAsync(
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default)
        {
            return new Tile
            {
                Coordinate = tileCoordinate,
                Content = this.content,
                ContentType = "image/png",
                ExpiresDate = DateTimeOffset.UtcNow.AddDays(1)
            };
        }

        private static byte[] CreateContent()
        {
            using var bitmap = new SKBitmap(TileSize, TileSize);
            using var canvas = new SKCanvas(bitmap);
            using var paint = new SKPaint { Color = SKColors.Gray, StrokeWidth = 5 };
            canvas.Clear(BackgroundColor);
            canvas.DrawLine(0, 0, TileSize, TileSize, paint);
            using SKData data = bitmap.Encode(SKEncodedImageFormat.Png, quality: 100);

            return data.ToArray();
        }
    }
}
