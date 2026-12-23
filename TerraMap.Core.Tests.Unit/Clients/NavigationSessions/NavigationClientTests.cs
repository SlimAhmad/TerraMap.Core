// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TerraMap.Core.Clients.NavigationSessions;
using TerraMap.Core.Models.Services.Coordinations.NavigationSessions.Exceptions;
using TerraMap.Core.Services.Coordinations.NavigationSessions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.NavigationSessions
{
    public partial class NavigationClientTests
    {
        private readonly Mock<INavigationCoordinationService> navigationCoordinationServiceMock;
        private readonly INavigationClient navigationClient;

        public NavigationClientTests()
        {
            this.navigationCoordinationServiceMock = new Mock<INavigationCoordinationService>();

            ServiceProvider serviceProvider = new ServiceCollection()
                .AddTransient(_ => this.navigationCoordinationServiceMock.Object)
                    .BuildServiceProvider();

            this.navigationClient = new NavigationClient(serviceProvider);
        }

        public static TheoryData<Xeption> ValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption>
            {
                new NavigationCoordinationValidationException(GetRandomString(), innerException),
                new NavigationCoordinationDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption>
            {
                new NavigationCoordinationDependencyException(GetRandomString(), innerException),
                new NavigationCoordinationServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}
