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
using TerraMap.Markers.Models.Services.Coordinations.Markers.Exceptions;
using TerraMap.Markers.Services.Coordinations.Markers;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Markers.Tests.Unit.Clients.Markers
{
    public partial class MarkerClientTests
    {
        private static readonly TimeSpan timeout = TimeSpan.FromSeconds(10);
        private readonly Mock<IMarkerCoordinationService> markerCoordinationServiceMock;
        private readonly IMarkerClient markerClient;

        public MarkerClientTests()
        {
            this.markerCoordinationServiceMock = new Mock<IMarkerCoordinationService>();
            var markerConfiguration = new MarkerConfiguration();
            markerConfiguration.FramesPerSecond = 120;

            this.markerClient = new MarkerClient(
                this.markerCoordinationServiceMock.Object,
                markerConfiguration);
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            Xeption innerException = CreateInnerException();

            return new TheoryData<Xeption>
            {
                new MarkerCoordinationDependencyException(GetRandomString(), innerException),
                new MarkerCoordinationServiceException(GetRandomString(), innerException)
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
            this.markerCoordinationServiceMock.Setup(service =>
                service.AddOrModifyMarkersAsync(It.IsAny<List<MarkerAnnotation>>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(hasMovingMarkers);
        }
    }
}
