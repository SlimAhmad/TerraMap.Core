// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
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
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfProviderRejectsAndLogItAsync()
        {
            // given
            LocationRequest someLocationRequest = CreateRandomLocationRequest();
            var providerException = new FakeLocationProviderValidationException(GetRandomString());

            var rejectedLocationException =
                new RejectedLocationException(
                    message: "Location request was rejected by the provider, fix the errors and try again.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedLocationDependencyValidationException =
                new LocationDependencyValidationException(
                    message: "Location dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedLocationException);

            SetupCapabilities(CreateLocationCapabilities());

            this.locationBrokerMock.Setup(broker =>
                broker.GetLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.locationService.RetrieveLocationAsync(
                    someLocationRequest,
                    TestContext.Current.CancellationToken);

            LocationDependencyValidationException actualLocationDependencyValidationException =
                await Assert.ThrowsAsync<LocationDependencyValidationException>(
                    retrieveLocationTask.AsTask);

            // then
            actualLocationDependencyValidationException.Should().BeEquivalentTo(
                expectedLocationDependencyValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedLocationDependencyValidationException))),
                        Times.Once);

            this.locationBrokerMock.Verify(broker =>
                broker.GetLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ProviderFailures))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfProviderFailsAndLogItAsync(
            Exception providerException)
        {
            // given
            LocationRequest someLocationRequest = CreateRandomLocationRequest();

            var failedLocationDependencyException =
                new FailedLocationDependencyException(
                    message: "Failed location dependency error occurred, contact support.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedLocationDependencyException =
                new LocationDependencyException(
                    message: "Location dependency error occurred, contact support.",
                    innerException: failedLocationDependencyException);

            SetupCapabilities(CreateLocationCapabilities());

            this.locationBrokerMock.Setup(broker =>
                broker.GetLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.locationService.RetrieveLocationAsync(
                    someLocationRequest,
                    TestContext.Current.CancellationToken);

            LocationDependencyException actualLocationDependencyException =
                await Assert.ThrowsAsync<LocationDependencyException>(
                    retrieveLocationTask.AsTask);

            // then
            actualLocationDependencyException.Should().BeEquivalentTo(
                expectedLocationDependencyException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedLocationDependencyException))),
                        Times.Once);

            this.locationBrokerMock.Verify(broker =>
                broker.GetLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
