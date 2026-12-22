// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Microsoft.Extensions.DependencyInjection;
using Moq;
using TerraMap.Core.Clients.Capabilities;
using TerraMap.Core.Models.Services.Foundations.Capabilities;
using TerraMap.Core.Models.Services.Foundations.Capabilities.Exceptions;
using TerraMap.Core.Services.Foundations.Capabilities;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.Capabilities
{
    public partial class CapabilityClientTests
    {
        private readonly Mock<ICapabilityService> capabilityServiceMock;
        private readonly ICapabilityClient capabilityClient;

        public CapabilityClientTests()
        {
            this.capabilityServiceMock = new Mock<ICapabilityService>();

            ServiceProvider serviceProvider = new ServiceCollection()
                .AddTransient(_ => this.capabilityServiceMock.Object)
                    .BuildServiceProvider();

            this.capabilityClient = new CapabilityClient(serviceProvider);
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption>
            {
                new CapabilityDependencyException(GetRandomString(), innerException),
                new CapabilityServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static MapCapabilities CreateRandomMapCapabilities() =>
            new Filler<MapCapabilities>().Create();
    }
}
