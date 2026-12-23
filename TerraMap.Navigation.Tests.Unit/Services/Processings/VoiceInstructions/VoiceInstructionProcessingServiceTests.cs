// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Moq;
using TerraMap.Abstractions.VoiceInstructions;
using TerraMap.Navigation.Brokers.Loggings;
using TerraMap.Navigation.Models.Services.Foundations.VoiceInstructions.Exceptions;
using TerraMap.Navigation.Services.Foundations.VoiceInstructions;
using TerraMap.Navigation.Services.Processings.VoiceInstructions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Processings.VoiceInstructions
{
    public partial class VoiceInstructionProcessingServiceTests
    {
        private readonly Mock<IVoiceInstructionService> voiceInstructionServiceMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IVoiceInstructionProcessingService voiceInstructionProcessingService;

        public VoiceInstructionProcessingServiceTests()
        {
            this.voiceInstructionServiceMock = new Mock<IVoiceInstructionService>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.voiceInstructionProcessingService = new VoiceInstructionProcessingService(
                voiceInstructionService: this.voiceInstructionServiceMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new VoiceInstructionValidationException(GetRandomString(), innerException),
                new VoiceInstructionDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new VoiceInstructionDependencyException(GetRandomString(), innerException),
                new VoiceInstructionServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static int GetRandomNumber() =>
            new IntRange(min: 2, max: 10).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static VoiceInstruction CreateRandomVoiceInstruction() =>
            new Filler<VoiceInstruction>().Create();

        private void VerifyNoOtherCalls()
        {
            this.voiceInstructionServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
