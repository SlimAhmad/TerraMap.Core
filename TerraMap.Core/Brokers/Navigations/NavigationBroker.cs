// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.NavigationSessions;

namespace TerraMap.Core.Brokers.Navigations
{
    internal class NavigationBroker : INavigationBroker
    {
        private readonly INavigationProvider navigationProvider;

        public NavigationBroker(INavigationProvider navigationProvider) =>
            this.navigationProvider = navigationProvider;

        public async ValueTask<NavigationSession> StartNavigationSessionAsync(
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default)
        {
            return await this.navigationProvider.StartNavigationSessionAsync(navigationRequest, cancellationToken);
        }
    }
}
