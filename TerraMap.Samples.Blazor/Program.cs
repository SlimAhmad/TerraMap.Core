// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Samples.Blazor.Brokers.Drivers;
using TerraMap.Samples.Blazor.Brokers.Maps;
using TerraMap.Samples.Blazor.Brokers.Rides;
using TerraMap.Samples.Blazor.Views;

namespace TerraMap.Samples.Blazor
{
    public static class Program
    {
        public static void Main(string[] arguments)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(arguments);
            builder.Services.AddSingleton<DriverBroker>();
            builder.Services.AddSingleton<MapBroker>();
            builder.Services.AddSingleton<RideBroker>();
            builder.Services.AddRazorComponents().AddInteractiveServerComponents();
            WebApplication webApplication = builder.Build();
            webApplication.UseAntiforgery();
            webApplication.MapStaticAssets();
            webApplication.MapRazorComponents<App>().AddInteractiveServerRenderMode();
            webApplication.Run();
        }
    }
}
