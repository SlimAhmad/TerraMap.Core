// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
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
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfProviderRejectsAndLogItAsync()
        {
            // given
            PlaceRequest somePlaceRequest = CreateRandomPlaceRequest();
            var providerException = new FakePlaceProviderValidationException(GetRandomString());

            var rejectedPlaceException =
                new RejectedPlaceException(
                    message: "Place request was rejected by the provider, fix the errors and try again.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedPlaceDependencyValidationException =
                new PlaceDependencyValidationException(
                    message: "Place dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedPlaceException);

            SetupCapabilities(CreatePlaceCapabilities());

            this.placeBrokerMock.Setup(broker =>
                broker.GetPlacesAsync(somePlaceRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<List<Place>> retrievePlacesTask =
                this.placeService.RetrievePlacesAsync(
                    somePlaceRequest,
                    TestContext.Current.CancellationToken);

            PlaceDependencyValidationException actualPlaceDependencyValidationException =
                await Assert.ThrowsAsync<PlaceDependencyValidationException>(
                    retrievePlacesTask.AsTask);

            // then
            actualPlaceDependencyValidationException.Should().BeEquivalentTo(
                expectedPlaceDependencyValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceDependencyValidationException))),
                        Times.Once);

            this.placeBrokerMock.Verify(broker =>
                broker.GetPlacesAsync(somePlaceRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
