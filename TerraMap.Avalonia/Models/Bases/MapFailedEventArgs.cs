// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;

namespace TerraMap.Avalonia.Models.Bases
{
    /// <summary>
    /// Carries the reason why the map could not do what the user or the layout asked for.
    /// </summary>
    public class MapFailedEventArgs : EventArgs
    {
        public MapFailedEventArgs(Exception exception) =>
            Exception = exception;

        /// <summary>
        /// Gets the exception that the renderer threw.
        /// </summary>
        public Exception Exception { get; }
    }
}
