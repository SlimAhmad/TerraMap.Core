// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Places;
using TerraMap.Core.Models.Services.Foundations.Places.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.Places
{
    public partial class PlaceServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfPlaceRequestIsNullAndLogItAsync()
        {
            // given
            PlaceRequest nullPlaceRequest = null;

            var nullPlaceRequestException =
                new NullPlaceRequestException(
                    message: "Place request is null.");

            var expectedPlaceValidationException =
                new PlaceValidationException(
                    message: "Place validation error occurred, fix the errors and try again.",
                    innerException: nullPlaceRequestException);

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.placeService.RetrievePlacesAsync(
                    nullPlaceRequest,
                    TestContext.Current.CancellationToken);

            PlaceValidationException actualPlaceValidationException =
                await Assert.ThrowsAsync<PlaceValidationException>(
                    retrievePlacesTask.AsTask);

            // then
            actualPlaceValidationException.Should().BeEquivalentTo(
                expectedPlaceValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
