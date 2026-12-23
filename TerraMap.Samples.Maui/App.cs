// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using TerraMap.Samples.Maui.Views.Pages;

namespace TerraMap.Samples.Maui
{
    public class App : Application
    {
        // The pages have light colors only. In dark mode, the buttons would be black on black.
        public App() =>
            UserAppTheme = AppTheme.Light;

        protected override Window CreateWindow(IActivationState activationState)
        {
            var tabBar = new TabBar();
            tabBar.Items.Add(CreateTab<MapPage>(title: "Map"));
            tabBar.Items.Add(CreateTab<TripPage>(title: "Navigation"));
            var shell = new Shell();
            shell.Items.Add(tabBar);

            return new Window(shell);
        }

        private static ShellContent CreateTab<TPage>(string title)
        {
            return new ShellContent
            {
                Title = title,
                ContentTemplate = new DataTemplate(typeof(TPage))
            };
        }
    }
}
