// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Locations;

namespace TerraMap.Navigation.Tests.Unit.Services.Processings.Locations
{
    public partial class LocationProcessingServiceTests
    {
        [Theory]
        [InlineData(null, null)]
        [InlineData(null, 500.0)]
        [InlineData(20.0, null)]
        [InlineData(20.0, 20.0)]
        public async Task ShouldRetrieveLocationAsync(double? maximumError, double? accuracy)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            LocationRequest inputLocationRequest = CreateRandomLocationRequest();
            inputLocationRequest.MaximumErrorInMeters = maximumError;
            Location retrievedLocation = CreateLocation(DateTimeOffset.UtcNow, accuracy);
            Location expectedLocation = retrievedLocation.DeepClone();

            this.locationServiceMock.Setup(service =>
                service.RetrieveLocationAsync(inputLocationRequest, cancellationToken))
                    .ReturnsAsync(retrievedLocation);

            // when
            Location actualLocation =
                await this.locationProcessingService.RetrieveLocationAsync(
                    inputLocationRequest,
                    cancellationToken);

            // then
            actualLocation.Should().BeEquivalentTo(expectedLocation);

            this.locationServiceMock.Verify(service =>
                service.RetrieveLocationAsync(inputLocationRequest, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveLocationThatIsAccurateEnoughAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            LocationRequest inputLocationRequest = CreateRandomLocationRequest();
            inputLocationRequest.MaximumErrorInMeters = 20;
            DateTimeOffset time = DateTimeOffset.UtcNow;
            Location inaccurateLocation = CreateLocation(time, accuracyInMeters: 20.5);
            Location accurateLocation = CreateLocation(time.AddSeconds(1), accuracyInMeters: 8);

            this.locationServiceMock.Setup(service =>
                service.RetrieveLocationAsync(inputLocationRequest, cancellationToken))
                    .ReturnsAsync(inaccurateLocation);

            this.locationServiceMock.Setup(service =>
                service.RetrieveLocationAsync(
                    It.Is<LocationRequest>(request =>
                        request.RecordedAfter == time && request.MaximumErrorInMeters == 20),
                    cancellationToken))
                        .ReturnsAsync(accurateLocation);

            // when
            Location actualLocation =
                await this.locationProcessingService.RetrieveLocationAsync(
                    inputLocationRequest,
                    cancellationToken);

            // then
            actualLocation.Should().BeSameAs(accurateLocation);

            this.locationServiceMock.Verify(service =>
                service.RetrieveLocationAsync(It.IsAny<LocationRequest>(), cancellationToken),
                    Times.Exactly(2));

            VerifyNoOtherCalls();
        }
    }
}
