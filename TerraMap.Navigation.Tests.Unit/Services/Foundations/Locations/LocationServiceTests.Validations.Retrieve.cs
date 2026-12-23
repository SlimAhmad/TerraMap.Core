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
    }
}
