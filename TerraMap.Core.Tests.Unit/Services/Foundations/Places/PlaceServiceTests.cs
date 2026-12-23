// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using Moq;
using TerraMap.Abstractions.Places;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.Places;
using TerraMap.Core.Services.Foundations.Places;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.Places
{
    public partial class PlaceServiceTests
    {
        private readonly Mock<IPlaceBroker> placeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IPlaceService placeService;

        public PlaceServiceTests()
        {
            this.placeBrokerMock = new Mock<IPlaceBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.placeService = new PlaceService(
                placeBroker: this.placeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Exception> ProviderFailures()
        {
            return new TheoryData<Exception>
            {
                new FakePlaceProviderDependencyException(GetRandomString()),
                new FakePlaceProviderServiceException(GetRandomString())
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static int GetRandomNumber() =>
            new IntRange(min: 2, max: 10).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static PlaceRequest CreateRandomPlaceRequest() =>
            new PlaceRequest { Query = GetRandomString(), Language = GetRandomString() };

        private static PlaceCapabilities CreatePlaceCapabilities()
        {
            var placeCapabilities = new PlaceCapabilities();
            placeCapabilities.MaximumResultCount = 40;

            return placeCapabilities;
        }

        private static List<Place> CreateRandomPlaces() =>
            new Filler<Place>().Create(count: GetRandomNumber()).ToList();

        private void SetupCapabilities(PlaceCapabilities placeCapabilities)
        {
            this.placeBrokerMock.Setup(broker =>
                broker.GetPlaceCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(placeCapabilities);
        }

        private void VerifyCapabilitiesCall()
        {
            this.placeBrokerMock.Verify(broker =>
                broker.GetPlaceCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        private void VerifyNoOtherCalls()
        {
            this.placeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
