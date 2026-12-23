// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Markers.Clients.Markers;
using TerraMap.Markers.Models.Configurations;
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements;
using TerraMap.Markers.Models.Services.Orchestrations.Markers.Exceptions;
using TerraMap.Markers.Services.Orchestrations.Markers;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Markers.Tests.Unit.Clients.Markers
{
    public partial class MarkerClientTests
    {
        private static readonly TimeSpan timeout = TimeSpan.FromSeconds(10);
        private readonly Mock<IMarkerOrchestrationService> markerOrchestrationServiceMock;
        private readonly IMarkerClient markerClient;

        public MarkerClientTests()
        {
            this.markerOrchestrationServiceMock = new Mock<IMarkerOrchestrationService>();
            SetupHasMovingMarkers(hasMovingMarkers: false);
            var markerConfiguration = new MarkerConfiguration();
            markerConfiguration.FramesPerSecond = 120;

            this.markerClient = new MarkerClient(
                this.markerOrchestrationServiceMock.Object,
                markerConfiguration);
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            Xeption innerException = CreateInnerException();

            return new TheoryData<Xeption>
            {
                new MarkerOrchestrationDependencyException(GetRandomString(), innerException),
                new MarkerOrchestrationServiceException(GetRandomString(), innerException)
            };
        }

        private static Xeption CreateInnerException()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return innerException;
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static List<MarkerAnnotation> CreateRandomMarkers() =>
            [new MarkerAnnotation { Id = GetRandomString() }];

        private void SetupHasMovingMarkers(bool hasMovingMarkers)
        {
            this.markerOrchestrationServiceMock.Setup(service =>
                service.AddOrModifyMarkersAsync(It.IsAny<List<MarkerAnnotation>>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(CreateMarkerFrame(hasMovingMarkers));
        }

        private static MarkerFrame CreateMarkerFrame(bool isMoving)
        {
            var markerFrame = new MarkerFrame();
            markerFrame.IsMoving = isMoving;

            return markerFrame;
        }
    }
}
