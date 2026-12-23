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
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.PlaceSuggestions;
using TerraMap.Core.Services.Foundations.PlaceSuggestions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.PlaceSuggestions
{
    public partial class PlaceSuggestionServiceTests
    {
        private readonly Mock<IPlaceSuggestionBroker> placeSuggestionBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IPlaceSuggestionService placeSuggestionService;

        public PlaceSuggestionServiceTests()
        {
            this.placeSuggestionBrokerMock = new Mock<IPlaceSuggestionBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.placeSuggestionService = new PlaceSuggestionService(
                placeSuggestionBroker: this.placeSuggestionBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Exception> ProviderFailures()
        {
            return new TheoryData<Exception>
            {
                new FakePlaceSuggestionProviderDependencyException(GetRandomString()),
                new FakePlaceSuggestionProviderServiceException(GetRandomString())
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static int GetRandomNumber() =>
            new IntRange(min: 2, max: 10).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static PlaceSuggestionRequest CreateRandomPlaceSuggestionRequest() =>
            new PlaceSuggestionRequest { Query = GetRandomString(), Language = GetRandomString() };

        private static PlaceSuggestionCapabilities CreatePlaceSuggestionCapabilities()
        {
            var placeSuggestionCapabilities = new PlaceSuggestionCapabilities();
            placeSuggestionCapabilities.MaximumResultCount = 40;

            return placeSuggestionCapabilities;
        }

        private static List<PlaceSuggestion> CreateRandomPlaceSuggestions() =>
            new Filler<PlaceSuggestion>().Create(count: GetRandomNumber()).ToList();

        private static PlaceSuggestion CreateRandomPlaceSuggestion() =>
            new Filler<PlaceSuggestion>().Create();

        private static Place CreateRandomPlace() =>
            new Filler<Place>().Create();

        private void SetupCapabilities(PlaceSuggestionCapabilities placeSuggestionCapabilities)
        {
            this.placeSuggestionBrokerMock.Setup(broker =>
                broker.GetPlaceSuggestionCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(placeSuggestionCapabilities);
        }

        private void VerifyCapabilitiesCall()
        {
            this.placeSuggestionBrokerMock.Verify(broker =>
                broker.GetPlaceSuggestionCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        private void VerifyNoOtherCalls()
        {
            this.placeSuggestionBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
