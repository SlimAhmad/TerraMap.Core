// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Components;
using TerraMap.Abstractions.Maps;
using TerraMap.Samples.Blazor.Brokers.Maps;

namespace TerraMap.Samples.Blazor.Views.Pages
{
    public partial class RidePage : ComponentBase
    {
        private bool isIn3D;
        private MapLightType mapLightType;

        [Inject]
        public MapBroker MapBroker { get; set; }

        /// <summary>
        /// Gets or sets who looks at the ride: rider, driver, or null for both.
        /// </summary>
        [Parameter]
        public string Role { get; set; }
    }
}
