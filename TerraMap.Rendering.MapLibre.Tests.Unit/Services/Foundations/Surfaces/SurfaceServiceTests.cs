// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using System.Text;
using Moq;
using SkiaSharp;
using TerraMap.Abstractions.Annotations;
using TerraMap.Rendering.MapLibre.Brokers.Loggings;
using TerraMap.Rendering.MapLibre.Brokers.Surfaces;
using TerraMap.Rendering.MapLibre.Services.Foundations.Surfaces;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Surfaces
{
    public partial class SurfaceServiceTests
    {
        private readonly Mock<ISurfaceBroker> surfaceBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ISurfaceService surfaceService;

        public SurfaceServiceTests()
        {
            this.surfaceBrokerMock = new Mock<ISurfaceBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.surfaceService = new SurfaceService(
                surfaceBroker: this.surfaceBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static MapImage CreateRandomMapImage()
        {
            return new MapImage
            {
                Id = GetRandomString(),
                Content = Encoding.UTF8.GetBytes(GetRandomString()),
                PixelRatio = 2
            };
        }

        private static SKCanvas CreateCanvas() =>
            new SKCanvas(new SKBitmap(width: 1, height: 1));

        private void VerifyDecode(byte[] content)
        {
            this.surfaceBrokerMock.Verify(broker =>
                broker.DecodeImageAsync(content),
                    Times.Once);
        }

        private void VerifyNoOtherCalls()
        {
            this.surfaceBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
