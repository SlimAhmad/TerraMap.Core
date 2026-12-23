// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Components;

namespace TerraMap.Samples.Blazor.Views.Pages
{
    public partial class RidePage : ComponentBase
    {
        /// <summary>
        /// Gets or sets who looks at the ride: rider, driver, or null for both.
        /// </summary>
        [Parameter]
        public string Role { get; set; }
    }
}
