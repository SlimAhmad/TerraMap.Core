// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Android.Graphics;
using Com.Mapbox.Bindgen;
using TerraMap.Abstractions.Annotations;
using TerraMap.Rendering.Mapbox.Models.Brokers.Mapboxes.Exceptions;

namespace TerraMap.Rendering.Mapbox.Android.Brokers.Mapboxes
{
    internal partial class MapboxBroker
    {
        public async ValueTask UpdateImageAsync(MapImage mapImage, CancellationToken cancellationToken = default)
        {
            var decodeOptions = new BitmapFactory.Options { InScaled = false };

            using Bitmap bitmap = await BitmapFactory.DecodeByteArrayAsync(
                mapImage.Content,
                offset: 0,
                mapImage.Content.Length,
                decodeOptions)
                    ?? throw new MapboxRejectionException($"Image {mapImage.Id} can't be read.");

            DataRef pixels = DataRef.AllocateNative(bitmap.ByteCount);
            bitmap.CopyPixelsToBuffer(pixels.Buffer);
            var image = new Com.Mapbox.Maps.Image(bitmap.Width, bitmap.Height, pixels);

            await RunAsync(
                map => Check(map.AddStyleImage(
                    mapImage.Id,
                    (float)mapImage.PixelRatio,
                    image,
                    sdf: false,
                    stretchX: [],
                    stretchY: [],
                    content: null)),
                cancellationToken);
        }
    }
}
