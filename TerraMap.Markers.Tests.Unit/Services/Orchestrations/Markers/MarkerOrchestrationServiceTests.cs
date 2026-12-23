// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using System.Threading;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Markers.Brokers.Loggings;
using TerraMap.Markers.Models.Services.Foundations.MarkerCameras.Exceptions;
using TerraMap.Markers.Models.Services.Foundations.MarkerLayers.Exceptions;
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements;
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements.Exceptions;
using TerraMap.Markers.Services.Foundations.MarkerCameras;
using TerraMap.Markers.Services.Foundations.MarkerLayers;
using TerraMap.Markers.Services.Foundations.MarkerMovements;
using TerraMap.Markers.Services.Orchestrations.Markers;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Markers.Tests.Unit.Services.Orchestrations.Markers
{
    public partial class MarkerOrchestrationServiceTests
    {
        private readonly Mock<IMarkerMovementService> markerMovementServiceMock;
        private readonly Mock<IMarkerLayerService> markerLayerServiceMock;
        private readonly Mock<IMarkerCameraService> markerCameraServiceMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IMarkerOrchestrationService markerOrchestrationService;

        public MarkerOrchestrationServiceTests()
        {
            this.markerMovementServiceMock = new Mock<IMarkerMovementService>();
            this.markerLayerServiceMock = new Mock<IMarkerLayerService>();
            this.markerCameraServiceMock = new Mock<IMarkerCameraService>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.markerOrchestrationService = new MarkerOrchestrationService(
                markerMovementService: this.markerMovementServiceMock.Object,
                markerLayerService: this.markerLayerServiceMock.Object,
                markerCameraService: this.markerCameraServiceMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new MarkerMovementValidationException(GetRandomString(), innerException),
                new MarkerLayerValidationException(GetRandomString(), innerException),
                new MarkerLayerDependencyValidationException(GetRandomString(), innerException),
                new MarkerCameraValidationException(GetRandomString(), innerException),
                new MarkerCameraDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new MarkerMovementDependencyException(GetRandomString(), innerException),
                new MarkerMovementServiceException(GetRandomString(), innerException),
                new MarkerLayerDependencyException(GetRandomString(), innerException),
                new MarkerLayerServiceException(GetRandomString(), innerException),
                new MarkerCameraDependencyException(GetRandomString(), innerException),
                new MarkerCameraServiceException(GetRandomString(), innerException)
            };
        }

        private static MarkerFrame CreateRandomMarkerFrame(bool isMoving)
        {
            return new MarkerFrame
            {
                Markers = [CreateRandomMarker()],
                MovementDuration = TimeSpan.FromSeconds(GetRandomNumber()),
                IsMoving = isMoving
            };
        }

        private void SetupIsAnimated(bool isAnimated)
        {
            this.markerLayerServiceMock.Setup(service =>
                service.RetrieveIsAnimatedAsync(TestContext.Current.CancellationToken))
                    .ReturnsAsync(isAnimated);
        }

        private void SetupCurrentMarkerFrame(MarkerFrame markerFrame)
        {
            this.markerMovementServiceMock.Setup(service =>
                service.RetrieveCurrentMarkerFrameAsync(TestContext.Current.CancellationToken))
                    .ReturnsAsync(markerFrame);
        }

        private void VerifyIsAnimatedRead()
        {
            this.markerLayerServiceMock.Verify(service =>
                service.RetrieveIsAnimatedAsync(TestContext.Current.CancellationToken),
                    Times.Once);
        }

        private void VerifyCurrentMarkersAreShown(MarkerFrame markerFrame)
        {
            this.markerMovementServiceMock.Verify(service =>
                service.RetrieveCurrentMarkerFrameAsync(TestContext.Current.CancellationToken),
                    Times.Once);

            this.markerLayerServiceMock.Verify(service =>
                service.ModifyAllMarkersAsync(markerFrame.Markers, TestContext.Current.CancellationToken),
                    Times.Once);

            this.markerCameraServiceMock.Verify(service =>
                service.ModifyCameraAsync(markerFrame.Markers, TestContext.Current.CancellationToken),
                    Times.Once);
        }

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

        private void VerifyNoOtherCalls()
        {
            this.markerMovementServiceMock.VerifyNoOtherCalls();
            this.markerLayerServiceMock.VerifyNoOtherCalls();
            this.markerCameraServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
