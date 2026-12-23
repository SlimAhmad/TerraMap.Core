// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Blazor.Tests.Acceptance.Models.MapTestSessions
{
    /// <summary>
    /// Connects a test with the page that the browser shows.
    /// </summary>
    public class MapTestSession
    {
        public Func<IJSRuntime, IWebMapRenderer> CreateRenderer { get; set; }
        public MapCamera InitialCamera { get; set; }
        public RenderFragment MapContent { get; private set; }

        public TaskCompletionSource<IWebMapRenderer> Start { get; private set; } = CreateStart();

        public event EventHandler MapContentChanged;

        /// <summary>
        /// Shows a component over the map.
        /// </summary>
        public void ShowMapContent<TComponent>(params (string Name, object Value)[] parameters)
            where TComponent : IComponent
        {
            MapContent = builder =>
            {
                builder.OpenComponent<TComponent>(sequence: 0);

                foreach ((string name, object value) in parameters)
                {
                    builder.AddComponentParameter(sequence: 1, name, value);
                }

                builder.CloseComponent();
            };

            MapContentChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Prepares for a page that loads again with another renderer.
        /// </summary>
        public void Restart(Func<IJSRuntime, IWebMapRenderer> createRenderer)
        {
            CreateRenderer = createRenderer;
            Start = CreateStart();
        }

        private static TaskCompletionSource<IWebMapRenderer> CreateStart() =>
            new TaskCompletionSource<IWebMapRenderer>(TaskCreationOptions.RunContinuationsAsynchronously);
    }
}
