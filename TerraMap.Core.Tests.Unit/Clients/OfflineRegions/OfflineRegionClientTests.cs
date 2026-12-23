// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TerraMap.Core.Clients.OfflineRegions;
using TerraMap.Core.Models.Services.Orchestrations.OfflineRegions.Exceptions;
using TerraMap.Core.Services.Orchestrations.OfflineRegions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.OfflineRegions
{
    public partial class OfflineRegionClientTests
    {
        private readonly Mock<IOfflineRegionOrchestrationService> offlineRegionOrchestrationServiceMock;
        private readonly IOfflineRegionClient offlineRegionClient;

        public OfflineRegionClientTests()
        {
            this.offlineRegionOrchestrationServiceMock = new Mock<IOfflineRegionOrchestrationService>();

            ServiceProvider serviceProvider = new ServiceCollection()
                .AddTransient(_ => this.offlineRegionOrchestrationServiceMock.Object)
                    .BuildServiceProvider();

            this.offlineRegionClient = new OfflineRegionClient(serviceProvider);
        }

        public static TheoryData<Xeption> ValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption>
            {
                new OfflineRegionOrchestrationValidationException(GetRandomString(), innerException),
                new OfflineRegionOrchestrationDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption>
            {
                new OfflineRegionOrchestrationDependencyException(GetRandomString(), innerException),
                new OfflineRegionOrchestrationServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}
