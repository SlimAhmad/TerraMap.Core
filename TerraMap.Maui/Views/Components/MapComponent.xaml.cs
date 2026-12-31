// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Maui.Controls;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Maui.Models.Bases;
using TerraMap.Maui.Views.Bases;
using TerraMap.Views.Models.Components;
using TerraMap.Views.Services.Views.MapViews;

namespace TerraMap.Maui.Views.Components
{
    /// <summary>
    /// Shows a map with its tiles and credits. It also shows when the map is loading, and when it
    /// can't be shown. Children of the component appear over the map.
    /// </summary>
    public partial class MapComponent : Grid
    {
        /// <summary>
        /// Defines the <see cref="TerraMapClient"/> property.
        /// </summary>
        public static readonly BindableProperty TerraMapClientProperty =
            BindableProperty.Create(nameof(TerraMapClient), typeof(ITerraMapClient), typeof(MapComponent),
                propertyChanged: (bindable, _, newValue) =>
                    ((MapComponent)bindable).ShowClient((ITerraMapClient)newValue));

        /// <summary>
        /// Defines the <see cref="Renderer"/> property.
        /// </summary>
        public static readonly BindableProperty RendererProperty =
            BindableProperty.Create(nameof(Renderer), typeof(IMapRenderer), typeof(MapComponent),
                propertyChanged: (bindable, _, _) => ((MapComponent)bindable).ShowRenderer());

        /// <summary>
        /// Defines the <see cref="InitialCamera"/> property.
        /// </summary>
        public static readonly BindableProperty InitialCameraProperty =
            BindableProperty.Create(nameof(InitialCamera), typeof(MapCamera), typeof(MapComponent));

        /// <summary>
        /// Defines the <see cref="Constraints"/> property.
        /// </summary>
        public static readonly BindableProperty ConstraintsProperty =
            BindableProperty.Create(nameof(Constraints), typeof(CameraConstraints), typeof(MapComponent));

        /// <summary>
        /// Defines the <see cref="MapViewService"/> property.
        /// </summary>
        public static readonly BindableProperty MapViewServiceProperty =
            BindableProperty.Create(nameof(MapViewService), typeof(IMapViewService), typeof(MapComponent),
                propertyChanged: (bindable, _, _) => ((MapComponent)bindable).ShowTiles());

        /// <summary>
        /// Defines the <see cref="MapSourceId"/> property.
        /// </summary>
        public static readonly BindableProperty MapSourceIdProperty =
            BindableProperty.Create(nameof(MapSourceId), typeof(string), typeof(MapComponent),
                propertyChanged: (bindable, _, _) => ((MapComponent)bindable).ShowTiles());

        /// <summary>
        /// Defines the <see cref="ErrorText"/> property.
        /// </summary>
        public static readonly BindableProperty ErrorTextProperty =
            BindableProperty.Create(nameof(ErrorText), typeof(string), typeof(MapComponent),
                defaultValue: "The map can't be shown right now. Try again later.");

        /// <summary>
        /// Defines the <see cref="ConnectionErrorText"/> property.
        /// </summary>
        public static readonly BindableProperty ConnectionErrorTextProperty =
            BindableProperty.Create(nameof(ConnectionErrorText), typeof(string), typeof(MapComponent),
                defaultValue: "The map needs an internet connection. It loads when you are connected again.");

        /// <summary>
        /// Defines the <see cref="LoadingText"/> property.
        /// </summary>
        public static readonly BindableProperty LoadingTextProperty =
            BindableProperty.Create(nameof(LoadingText), typeof(string), typeof(MapComponent),
                defaultValue: "Loading the map");

        /// <summary>
        /// Defines the <see cref="MapDescription"/> property.
        /// </summary>
        public static readonly BindableProperty MapDescriptionProperty =
            BindableProperty.Create(nameof(MapDescription), typeof(string), typeof(MapComponent),
                defaultValue: "Map");

        public MapComponent()
        {
            InitializeComponent();
            BindToComponent(Loading, SemanticProperties.DescriptionProperty, nameof(LoadingText));
            FollowOverlays();
        }

        /// <summary>
        /// Occurs when the map and its tiles are there, and the app can add its own layers.
        /// </summary>
        public event EventHandler Ready;

        /// <summary>
        /// Occurs when the map can't start, draw, or follow the user, or when its tiles can't be
        /// found. It's always raised on the UI thread.
        /// </summary>
        public event EventHandler<MapFailedEventArgs> Failed;

        /// <summary>
        /// Gets or sets the client whose tiles the map shows. It's all that a simple map needs: the
        /// component then creates the renderer itself, and also disposes it when the client changes. So
        /// leave <see cref="Renderer"/>, <see cref="MapViewService"/> and <see cref="MapSourceId"/>
        /// alone, and set the client to null when you're done with the map. The app owns the client.
        /// </summary>
        public ITerraMapClient TerraMapClient
        {
            get => (ITerraMapClient)GetValue(TerraMapClientProperty);
            set => SetValue(TerraMapClientProperty, value);
        }

        /// <summary>
        /// Gets or sets the renderer that draws the map. Use one renderer for each component. The
        /// app owns the renderer and disposes it.
        /// </summary>
        public IMapRenderer Renderer
        {
            get => (IMapRenderer)GetValue(RendererProperty);
            set => SetValue(RendererProperty, value);
        }

        /// <summary>
        /// Gets or sets where the map starts, or null for the whole world. Call the renderer to move the
        /// camera later.
        /// </summary>
        public MapCamera InitialCamera
        {
            get => (MapCamera)GetValue(InitialCameraProperty);
            set => SetValue(InitialCameraProperty, value);
        }

        /// <summary>
        /// Gets or sets the limits of the camera, or null for the limits of the renderer.
        /// They apply when the map starts.
        /// </summary>
        public CameraConstraints Constraints
        {
            get => (CameraConstraints)GetValue(ConstraintsProperty);
            set => SetValue(ConstraintsProperty, value);
        }

        /// <summary>
        /// Gets or sets the service that finds the tiles of <see cref="MapSourceId"/>.
        /// </summary>
        public IMapViewService MapViewService
        {
            get => (IMapViewService)GetValue(MapViewServiceProperty);
            set => SetValue(MapViewServiceProperty, value);
        }

        /// <summary>
        /// Gets or sets the id under which the renderer knows the tile client to show, or null for
        /// no tiles.
        /// </summary>
        public string MapSourceId
        {
            get => (string)GetValue(MapSourceIdProperty);
            set => SetValue(MapSourceIdProperty, value);
        }

        /// <summary>
        /// Gets or sets the text that users see when the map can't be shown.
        /// </summary>
        public string ErrorText
        {
            get => (string)GetValue(ErrorTextProperty);
            set => SetValue(ErrorTextProperty, value);
        }

        /// <summary>
        /// Gets or sets the text that users see when the map can't be shown because the device has no
        /// internet. The component loads the map when the connection returns.
        /// </summary>
        public string ConnectionErrorText
        {
            get => (string)GetValue(ConnectionErrorTextProperty);
            set => SetValue(ConnectionErrorTextProperty, value);
        }

        /// <summary>
        /// Gets or sets the text that screen readers say while the map loads.
        /// </summary>
        public string LoadingText
        {
            get => (string)GetValue(LoadingTextProperty);
            set => SetValue(LoadingTextProperty, value);
        }

        /// <summary>
        /// Gets or sets what screen readers call the map. Don't set a semantic description on the component
        /// itself: iOS then hides everything inside it from screen readers.
        /// </summary>
        public string MapDescription
        {
            get => (string)GetValue(MapDescriptionProperty);
            set => SetValue(MapDescriptionProperty, value);
        }

        /// <summary>
        /// Gets whether the component is loading, shows the map, or shows an error.
        /// </summary>
        public ComponentState State { get; private set; }

        private void ShowState(ComponentState state)
        {
            State = state;
            Loading.IsVisible = state is ComponentState.Loading;
            Loading.IsRunning = state is ComponentState.Loading;
            Error.IsVisible = state is ComponentState.Error;

            // A native map that couldn't start is a black area, which would cover or hide the error.
            MapHost.IsVisible = state is not ComponentState.Error || MapHost.Content is not NativeMapBase;
            OnPropertyChanged(nameof(State));
        }
    }
}
