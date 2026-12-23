// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.OfflineRegions;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.OfflineRegionStorages;
using TerraMap.Core.Services.Foundations.OfflineRegions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.OfflineRegions
{
    public partial class OfflineRegionServiceTests
    {
        private readonly Mock<IOfflineRegionStorageBroker> offlineRegionStorageBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IOfflineRegionService offlineRegionService;

        public OfflineRegionServiceTests()
        {
            this.offlineRegionStorageBrokerMock = new Mock<IOfflineRegionStorageBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.offlineRegionService = new OfflineRegionService(
                offlineRegionStorageBroker: this.offlineRegionStorageBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static OfflineRegion CreateRandomOfflineRegion()
        {
            return new OfflineRegion
            {
                Id = Guid.NewGuid(),
                Name = GetRandomString(),
                Bounds = new CoordinateBounds { South = 6.4, West = 3.3, North = 6.6, East = 3.5 },
                MinimumZoom = 8,
                MaximumZoom = 12
            };
        }

        private void VerifyNoOtherCalls()
        {
            this.offlineRegionStorageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
