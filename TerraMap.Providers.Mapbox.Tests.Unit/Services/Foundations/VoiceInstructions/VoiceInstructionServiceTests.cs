// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Moq;
using TerraMap.Abstractions.VoiceInstructions;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Brokers.Voices;
using TerraMap.Providers.Mapbox.Services.Foundations.VoiceInstructions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.VoiceInstructions
{
    public partial class VoiceInstructionServiceTests
    {
        private readonly Mock<IVoiceBroker> voiceBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IVoiceInstructionService voiceInstructionService;

        public VoiceInstructionServiceTests()
        {
            this.voiceBrokerMock = new Mock<IVoiceBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.voiceInstructionService = new VoiceInstructionService(
                voiceBroker: this.voiceBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Exception> ProviderExceptions()
        {
            return
            [
                new FakeVoiceProviderDependencyException(GetRandomString()),
                new FakeVoiceProviderServiceException(GetRandomString())
            ];
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static VoiceInstruction CreateRandomVoiceInstruction() =>
            new Filler<VoiceInstruction>().Create();

        private void VerifyNoOtherCalls()
        {
            this.voiceBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
