// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using Moq;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTrips.Exceptions;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.VoiceInstructions.Exceptions;
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxTrips;
using TerraMap.Providers.Mapbox.Services.Foundations.VoiceInstructions;
using TerraMap.Providers.Mapbox.Services.Orchestrations.MapboxTrips;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Orchestrations.MapboxTrips
{
    public partial class MapboxTripOrchestrationServiceTests
    {
        private readonly Mock<IMapboxTripService> mapboxTripServiceMock;
        private readonly Mock<IVoiceInstructionService> voiceInstructionServiceMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IMapboxTripOrchestrationService mapboxTripOrchestrationService;

        public MapboxTripOrchestrationServiceTests()
        {
            this.mapboxTripServiceMock = new Mock<IMapboxTripService>();
            this.voiceInstructionServiceMock = new Mock<IVoiceInstructionService>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.mapboxTripOrchestrationService = new MapboxTripOrchestrationService(
                mapboxTripService: this.mapboxTripServiceMock.Object,
                voiceInstructionService: this.voiceInstructionServiceMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new MapboxTripValidationException(GetRandomString(), innerException),
                new MapboxTripDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new MapboxTripDependencyException(GetRandomString(), innerException),
                new MapboxTripServiceException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> VoiceExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new VoiceInstructionValidationException(GetRandomString(), innerException),
                new VoiceInstructionDependencyValidationException(GetRandomString(), innerException),
                new VoiceInstructionDependencyException(GetRandomString(), innerException),
                new VoiceInstructionServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private void VerifyNoOtherCalls()
        {
            this.mapboxTripServiceMock.VerifyNoOtherCalls();
            this.voiceInstructionServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
