// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;

namespace TerraMap.Providers.Mapbox
{
    internal static class AccessTokenRules
    {
        private const string SecretTokenPrefix = "sk.";

        public static void ThrowIfSecret(string accessToken)
        {
            if (accessToken.StartsWith(SecretTokenPrefix, StringComparison.Ordinal))
            {
                throw new ArgumentException("Use a public access token. A secret one must not be in an app.");
            }
        }
    }
}
