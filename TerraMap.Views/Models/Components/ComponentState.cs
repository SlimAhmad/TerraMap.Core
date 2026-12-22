// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Views.Models.Components
{
    /// <summary>
    /// Lists what a component shows.
    /// </summary>
    public enum ComponentState
    {
        /// <summary>
        /// The component is waiting for its content.
        /// </summary>
        Loading,

        /// <summary>
        /// The component shows its content.
        /// </summary>
        Content,

        /// <summary>
        /// The component couldn't get its content and shows an error.
        /// </summary>
        Error
    }
}
