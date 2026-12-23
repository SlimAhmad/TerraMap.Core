// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using KellermanSoftware.CompareNetObjects;
using Moq;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Models.Services.Foundations.Addresses.Exceptions;
using TerraMap.Core.Models.Services.Foundations.Places.Exceptions;
using TerraMap.Core.Models.Services.Foundations.PlaceSuggestions.Exceptions;
using TerraMap.Core.Services.Foundations.Addresses;
using TerraMap.Core.Services.Foundations.Places;
using TerraMap.Core.Services.Foundations.PlaceSuggestions;
using TerraMap.Core.Services.Orchestrations.Places;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Orchestrations.Places
{
    public partial class PlaceOrchestrationServiceTests
    {
        private readonly Mock<IAddressService> addressServiceMock;
        private readonly Mock<IPlaceService> placeServiceMock;
        private readonly Mock<IPlaceSuggestionService> placeSuggestionServiceMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IPlaceOrchestrationService placeOrchestrationService;

        public PlaceOrchestrationServiceTests()
        {
            this.addressServiceMock = new Mock<IAddressService>();
            this.placeServiceMock = new Mock<IPlaceService>();
            this.placeSuggestionServiceMock = new Mock<IPlaceSuggestionService>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.placeOrchestrationService = new PlaceOrchestrationService(
                addressService: this.addressServiceMock.Object,
                placeService: this.placeServiceMock.Object,
                placeSuggestionService: this.placeSuggestionServiceMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new AddressValidationException(GetRandomString(), innerException),
                new AddressDependencyValidationException(GetRandomString(), innerException),
                new PlaceValidationException(GetRandomString(), innerException),
                new PlaceDependencyValidationException(GetRandomString(), innerException),
                new PlaceSuggestionValidationException(GetRandomString(), innerException),
                new PlaceSuggestionDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new AddressDependencyException(GetRandomString(), innerException),
                new AddressServiceException(GetRandomString(), innerException),
                new PlaceDependencyException(GetRandomString(), innerException),
                new PlaceServiceException(GetRandomString(), innerException),
                new PlaceSuggestionDependencyException(GetRandomString(), innerException),
                new PlaceSuggestionServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static int GetRandomNumber() =>
            new IntRange(min: 2, max: 10).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static Expression<Func<AddressRequest, bool>> SameAddressRequestAs(
            AddressRequest expectedAddressRequest)
        {
            return actualAddressRequest =>
                new CompareLogic().Compare(expectedAddressRequest, actualAddressRequest).AreEqual;
        }

        private static PlaceRequest CreateRandomPlaceRequest() =>
            new Filler<PlaceRequest>().Create();

        private static AddressRequest CreateRandomAddressRequest() =>
            new Filler<AddressRequest>().Create();

        private static PlaceSuggestionRequest CreateRandomPlaceSuggestionRequest() =>
            new Filler<PlaceSuggestionRequest>().Create();

        private static PlaceSuggestion CreateRandomPlaceSuggestion() =>
            new Filler<PlaceSuggestion>().Create();

        private static Place CreateRandomPlace() =>
            new Filler<Place>().Create();

        private static List<PlaceSuggestion> CreateRandomPlaceSuggestions() =>
            new Filler<PlaceSuggestion>().Create(count: GetRandomNumber()).ToList();

        private static List<Place> CreateRandomPlaces() =>
            new Filler<Place>().Create(count: GetRandomNumber()).ToList();

        private static List<Address> CreateRandomAddresses() =>
            new Filler<Address>().Create(count: GetRandomNumber()).ToList();

        private void VerifyNoOtherCalls()
        {
            this.addressServiceMock.VerifyNoOtherCalls();
            this.placeServiceMock.VerifyNoOtherCalls();
            this.placeSuggestionServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
