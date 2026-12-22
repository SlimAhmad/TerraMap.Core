// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Tests.Integration.Brokers
{
    [CollectionDefinition(nameof(TileServerCollection))]
    public class TileServerCollection : ICollectionFixture<TileServerBroker>
    { }
}
