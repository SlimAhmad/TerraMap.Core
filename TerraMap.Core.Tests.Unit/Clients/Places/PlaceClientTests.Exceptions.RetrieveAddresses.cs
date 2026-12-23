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
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Places;
using TerraMap.Core.Models.Clients.Places.Exceptions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.Places
{
    public partial class PlaceClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowValidationExceptionOnRetrieveAddressesIfValidationErrorOccursAsync(
            Xeption validationException)
        {
            // given
            AddressRequest someAddressRequest = new Filler<AddressRequest>().Create();
            var innerException = validationException.InnerException as Xeption;

            var expectedPlaceClientValidationException =
                new PlaceClientValidationException(
                    message: "Place client validation error occurred, fix the errors and try again.",
                    innerException: innerException,
                    data: innerException.Data);

            this.placeOrchestrationServiceMock.Setup(service =>
                service.RetrieveAddressesAsync(someAddressRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.placeClient.RetrieveAddressesAsync(
                    someAddressRequest,
                    TestContext.Current.CancellationToken);

            PlaceClientValidationException actualPlaceClientValidationException =
                await Assert.ThrowsAsync<PlaceClientValidationException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualPlaceClientValidationException.Should().BeEquivalentTo(
                expectedPlaceClientValidationException);

            this.placeOrchestrationServiceMock.Verify(service =>
                service.RetrieveAddressesAsync(someAddressRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.placeOrchestrationServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveAddressesIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            AddressRequest someAddressRequest = new Filler<AddressRequest>().Create();
            var innerException = dependencyException.InnerException as Xeption;

            var expectedPlaceClientDependencyException =
                new PlaceClientDependencyException(
                    message: "Place client dependency error occurred, contact support.",
                    innerException: innerException,
                    data: innerException.Data);

            this.placeOrchestrationServiceMock.Setup(service =>
                service.RetrieveAddressesAsync(someAddressRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.placeClient.RetrieveAddressesAsync(
                    someAddressRequest,
                    TestContext.Current.CancellationToken);

            PlaceClientDependencyException actualPlaceClientDependencyException =
                await Assert.ThrowsAsync<PlaceClientDependencyException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualPlaceClientDependencyException.Should().BeEquivalentTo(
                expectedPlaceClientDependencyException);

            this.placeOrchestrationServiceMock.Verify(service =>
                service.RetrieveAddressesAsync(someAddressRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.placeOrchestrationServiceMock.VerifyNoOtherCalls();
        }
    }
}
