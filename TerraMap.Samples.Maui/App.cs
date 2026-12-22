// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using TerraMap.Samples.Maui.Views.Pages;

namespace TerraMap.Samples.Maui
{
    public class App : Application
    {
        protected override Window CreateWindow(IActivationState activationState) =>
            new Window(activationState.Context.Services.GetRequiredService<MapPage>());
    }
}
