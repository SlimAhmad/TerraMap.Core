// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using KellermanSoftware.CompareNetObjects;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Renderers.Exceptions;
using TerraMap.Markers.Brokers.Loggings;
using TerraMap.Markers.Brokers.Maps;
using TerraMap.Markers.Models.Cameras;
using TerraMap.Markers.Services.Foundations.MarkerCameras;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.MarkerCameras
{
    public partial class MarkerCameraServiceTests
    {
        private readonly Mock<IMapBroker> mapBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IMarkerCameraService markerCameraService;

        public MarkerCameraServiceTests()
        {
            this.mapBrokerMock = new Mock<IMapBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.markerCameraService = new MarkerCameraService(
                mapBroker: this.mapBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Exception> RendererDependencyExceptions()
        {
            return new TheoryData<Exception>
            {
                new RendererDependencyException(),
                new RendererServiceException()
            };
        }

        private static Expression<Func<T, bool>> SameAs<T>(T expected) =>
            actual => new CompareLogic().Compare(expected, actual).AreEqual;

        private void SetupIsAnimated(bool isAnimated)
        {
            this.mapBrokerMock.Setup(broker =>
                broker.SelectIsAnimatedAsync())
                    .ReturnsAsync(isAnimated);
        }

        private void SetupIsPitchSupported(bool isPitchSupported)
        {
            this.mapBrokerMock.Setup(broker =>
                broker.SelectIsPitchSupportedAsync())
                    .ReturnsAsync(isPitchSupported);
        }

        private void VerifyIsPitchSupportedRead() =>
            this.mapBrokerMock.Verify(broker => broker.SelectIsPitchSupportedAsync(), Times.Once);

        private void VerifyIsAnimatedRead() =>
            this.mapBrokerMock.Verify(broker => broker.SelectIsAnimatedAsync(), Times.Once);

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static double GetRandomNumber() =>
            new IntRange(min: 2, max: 80).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static MarkerAnnotation CreateRandomMarker()
        {
            return new MarkerAnnotation
            {
                Id = GetRandomString(),

                Coordinate = new Coordinate
                {
                    Latitude = GetRandomNumber(),
                    Longitude = GetRandomNumber()
                },

                ImageId = GetRandomString(),
                Rotation = GetRandomNumber()
            };
        }

        private static MarkerCamera CreateRandomMarkerCamera()
        {
            return new MarkerCamera
            {
                MarkerId = GetRandomString(),
                Zoom = new IntRange(min: 1, max: 20).GetValue(),
                Pitch = 0,
                IsHeadingUp = true
            };
        }

        private void VerifyNoOtherCalls()
        {
            this.mapBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private class RendererValidationException : Exception, IMapRendererValidationException
        { }

        private class RendererDependencyException : Exception, IMapRendererDependencyException
        { }

        private class RendererServiceException : Exception, IMapRendererServiceException
        { }
    }
}
