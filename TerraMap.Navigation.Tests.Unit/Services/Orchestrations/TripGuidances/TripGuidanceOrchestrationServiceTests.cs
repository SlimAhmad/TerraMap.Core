// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;
using TerraMap.Abstractions.VoiceInstructions;
using TerraMap.Navigation.Brokers.Loggings;
using TerraMap.Navigation.Models.Services.Foundations.Trips;
using TerraMap.Navigation.Models.Services.Processings.Locations.Exceptions;
using TerraMap.Navigation.Models.Services.Processings.Trips.Exceptions;
using TerraMap.Navigation.Models.Services.Processings.VoiceInstructions.Exceptions;
using TerraMap.Navigation.Services.Orchestrations.TripGuidances;
using TerraMap.Navigation.Services.Processings.Locations;
using TerraMap.Navigation.Services.Processings.Trips;
using TerraMap.Navigation.Services.Processings.VoiceInstructions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Orchestrations.TripGuidances
{
    public partial class TripGuidanceOrchestrationServiceTests
    {
        private readonly Mock<ILocationProcessingService> locationProcessingServiceMock;
        private readonly Mock<ITripProcessingService> tripProcessingServiceMock;
        private readonly Mock<IVoiceInstructionProcessingService> voiceInstructionProcessingServiceMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ITripGuidanceOrchestrationService tripGuidanceOrchestrationService;

        public TripGuidanceOrchestrationServiceTests()
        {
            this.locationProcessingServiceMock = new Mock<ILocationProcessingService>();
            this.tripProcessingServiceMock = new Mock<ITripProcessingService>();
            this.voiceInstructionProcessingServiceMock = new Mock<IVoiceInstructionProcessingService>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.tripGuidanceOrchestrationService = new TripGuidanceOrchestrationService(
                locationProcessingService: this.locationProcessingServiceMock.Object,
                tripProcessingService: this.tripProcessingServiceMock.Object,
                voiceInstructionProcessingService: this.voiceInstructionProcessingServiceMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new LocationProcessingDependencyValidationException(GetRandomString(), innerException),
                new TripProcessingValidationException(GetRandomString(), innerException),
                new TripProcessingDependencyValidationException(GetRandomString(), innerException),
                new VoiceInstructionProcessingDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new LocationProcessingDependencyException(GetRandomString(), innerException),
                new LocationProcessingServiceException(GetRandomString(), innerException),
                new TripProcessingDependencyException(GetRandomString(), innerException),
                new TripProcessingServiceException(GetRandomString(), innerException),
                new VoiceInstructionProcessingDependencyException(GetRandomString(), innerException),
                new VoiceInstructionProcessingServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static int GetRandomNumber() =>
            new IntRange(min: 2, max: 10).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static Trip CreateRandomTrip()
        {
            var navigationRequest = new NavigationRequest
            {
                Waypoints =
                [
                    new Coordinate { Latitude = 0, Longitude = 0.01 },
                    new Coordinate { Latitude = 0.01, Longitude = 0.01 }
                ],

                Profile = RouteProfile.Cycling,
                Language = GetRandomString()
            };

            var location = new Location
            {
                Coordinate = new Coordinate { Latitude = 0.001, Longitude = 0.002 },
                RecordedAt = DateTimeOffset.UtcNow
            };

            return new Trip
            {
                Id = Guid.NewGuid(),
                Request = navigationRequest,
                Location = location
            };
        }

        public static TheoryData<Xeption> VoiceExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new VoiceInstructionProcessingDependencyValidationException(GetRandomString(), innerException),
                new VoiceInstructionProcessingDependencyException(GetRandomString(), innerException),
                new VoiceInstructionProcessingServiceException(GetRandomString(), innerException)
            };
        }

        private void VerifyNoOtherCalls()
        {
            this.locationProcessingServiceMock.VerifyNoOtherCalls();
            this.tripProcessingServiceMock.VerifyNoOtherCalls();
            this.voiceInstructionProcessingServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
