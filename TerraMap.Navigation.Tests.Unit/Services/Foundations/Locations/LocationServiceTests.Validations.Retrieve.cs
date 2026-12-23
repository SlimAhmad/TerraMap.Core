// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Locations;
using TerraMap.Navigation.Models.Services.Foundations.Locations.Exceptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Foundations.Locations
{
    public partial class LocationServiceTests
    {
        public static TheoryData<LocationRequest, string, string> InvalidLocationRequests()
        {
            var zeroLocationRequest = new LocationRequest();
            zeroLocationRequest.MaximumErrorInMeters = 0;
            var unknownLocationRequest = new LocationRequest();
            unknownLocationRequest.MaximumErrorInMeters = double.NaN;
            const string message = "Value must be above 0";

            return new TheoryData<LocationRequest, string, string>
            {
                { zeroLocationRequest, nameof(LocationRequest.MaximumErrorInMeters), message },
                { unknownLocationRequest, nameof(LocationRequest.MaximumErrorInMeters), message }
            };
        }

        public static TheoryData<LocationRequest, LocationCapabilities, string> UnsupportedLocationRequests()
        {
            return new TheoryData<LocationRequest, LocationCapabilities, string>
            {
                {
                    CreateRandomLocationRequest(),
                    null,
                    "Locations are not supported, no location provider is registered."
                }
            };
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfLocationRequestIsNullAndLogItAsync()
        {
            // given
            LocationRequest nullLocationRequest = null;

            var nullLocationRequestException =
                new NullLocationRequestException(
                    message: "Location request is null.");

            var expectedLocationValidationException =
                new LocationValidationException(
                    message: "Location validation error occurred, fix the errors and try again.",
                    innerException: nullLocationRequestException);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.locationService.RetrieveLocationAsync(
                    nullLocationRequest,
                    TestContext.Current.CancellationToken);

            LocationValidationException actualLocationValidationException =
                await Assert.ThrowsAsync<LocationValidationException>(
                    retrieveLocationTask.AsTask);

            // then
            actualLocationValidationException.Should().BeEquivalentTo(
                expectedLocationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedLocationValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(InvalidLocationRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfLocationRequestIsInvalidAndLogItAsync(
            LocationRequest invalidLocationRequest,
            string invalidParameter,
            string expectedMessage)
        {
            // given
            var invalidLocationRequestException =
                new InvalidLocationRequestException(
                    message: "Location request is invalid, fix the errors and try again.");

            invalidLocationRequestException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedLocationValidationException =
                new LocationValidationException(
                    message: "Location validation error occurred, fix the errors and try again.",
                    innerException: invalidLocationRequestException);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.locationService.RetrieveLocationAsync(
                    invalidLocationRequest,
                    TestContext.Current.CancellationToken);

            LocationValidationException actualLocationValidationException =
                await Assert.ThrowsAsync<LocationValidationException>(
                    retrieveLocationTask.AsTask);

            // then
            actualLocationValidationException.Should().BeEquivalentTo(
                expectedLocationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedLocationValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(UnsupportedLocationRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfLocationRequestIsNotSupportedAndLogItAsync(
            LocationRequest unsupportedLocationRequest,
            LocationCapabilities locationCapabilities,
            string expectedMessage)
        {
            // given
            var notSupportedLocationException =
                new NotSupportedLocationException(
                    message: expectedMessage);

            var expectedLocationValidationException =
                new LocationValidationException(
                    message: "Location validation error occurred, fix the errors and try again.",
                    innerException: notSupportedLocationException);

            SetupCapabilities(locationCapabilities);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.locationService.RetrieveLocationAsync(
                    unsupportedLocationRequest,
                    TestContext.Current.CancellationToken);

            LocationValidationException actualLocationValidationException =
                await Assert.ThrowsAsync<LocationValidationException>(
                    retrieveLocationTask.AsTask);

            // then
            actualLocationValidationException.Should().BeEquivalentTo(
                expectedLocationValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedLocationValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfLocationIsNotFoundAndLogItAsync()
        {
            // given
            LocationRequest someLocationRequest = CreateRandomLocationRequest();

            var notFoundLocationException =
                new NotFoundLocationException(
                    message: "Could not find the location.");

            var expectedLocationValidationException =
                new LocationValidationException(
                    message: "Location validation error occurred, fix the errors and try again.",
                    innerException: notFoundLocationException);

            SetupCapabilities(CreateLocationCapabilities());

            this.locationBrokerMock.Setup(broker =>
                broker.GetLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(value: null);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.locationService.RetrieveLocationAsync(
                    someLocationRequest,
                    TestContext.Current.CancellationToken);

            LocationValidationException actualLocationValidationException =
                await Assert.ThrowsAsync<LocationValidationException>(
                    retrieveLocationTask.AsTask);

            // then
            actualLocationValidationException.Should().BeEquivalentTo(
                expectedLocationValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedLocationValidationException))),
                        Times.Once);

            this.locationBrokerMock.Verify(broker =>
                broker.GetLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
