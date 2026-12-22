// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using ObjCRuntime;

namespace TerraMap.Bindings.Mapbox.iOS
{
    [Native]
    public enum MapboxErrorCode : long
    {
        InvalidJson = 1,
        InvalidStyleUri = 2,
        UnknownRoute = 3
    }

    [Native]
    public enum MapboxReroutingStatus : long
    {
        Fetching = 0,
        Fetched = 1,
        Interrupted = 2,
        Failed = 3
    }
}
