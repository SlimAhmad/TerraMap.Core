// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using Moq;
using TerraMap.Core.Brokers.Capabilities;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Models.Services.Foundations.Capabilities;
using TerraMap.Core.Services.Foundations.Capabilities;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.Capabilities
{
    public partial class CapabilityServiceTests
    {
        private readonly Mock<ICapabilityBroker> capabilityBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ICapabilityService capabilityService;

        public CapabilityServiceTests()
        {
            this.capabilityBrokerMock = new Mock<ICapabilityBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.capabilityService = new CapabilityService(
                capabilityBroker: this.capabilityBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static MapCapabilities CreateRandomMapCapabilities() =>
            new Filler<MapCapabilities>().Create();
    }
}
