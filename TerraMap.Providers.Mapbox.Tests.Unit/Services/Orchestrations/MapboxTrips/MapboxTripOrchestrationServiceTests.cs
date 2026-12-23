// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Moq;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxTrips;
using TerraMap.Providers.Mapbox.Services.Foundations.VoiceInstructions;
using TerraMap.Providers.Mapbox.Services.Orchestrations.MapboxTrips;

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

        private void VerifyNoOtherCalls()
        {
            this.mapboxTripServiceMock.VerifyNoOtherCalls();
            this.voiceInstructionServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}