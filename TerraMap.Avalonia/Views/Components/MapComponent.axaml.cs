// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Avalonia.Models.Bases;
using TerraMap.Avalonia.Views.Bases;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Views.Models.Components;
using TerraMap.Views.Services.Views.MapViews;

namespace TerraMap.Avalonia.Views.Components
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
        public static readonly StyledProperty<ITerraMapClient> TerraMapClientProperty =
            AvaloniaProperty.Register<MapComponent, ITerraMapClient>(nameof(TerraMapClient));

        /// <summary>
        /// Defines the <see cref="Renderer"/> property.
        /// </summary>
        public static readonly StyledProperty<IMapRenderer> RendererProperty =
            AvaloniaProperty.Register<MapComponent, IMapRenderer>(nameof(Renderer));

        /// <summary>
        /// Defines the <see cref="InitialCamera"/> property.
        /// </summary>
        public static readonly StyledProperty<MapCamera> InitialCameraProperty =
            AvaloniaProperty.Register<MapComponent, MapCamera>(nameof(InitialCamera));

        /// <summary>
        /// Defines the <see cref="Constraints"/> property.
        /// </summary>
        public static readonly StyledProperty<CameraConstraints> ConstraintsProperty =
            AvaloniaProperty.Register<MapComponent, CameraConstraints>(nameof(Constraints));

        /// <summary>
        /// Defines the <see cref="MapViewService"/> property.
        /// </summary>
        public static readonly StyledProperty<IMapViewService> MapViewServiceProperty =
            AvaloniaProperty.Register<MapComponent, IMapViewService>(nameof(MapViewService));

        /// <summary>
        /// Defines the <see cref="MapSourceId"/> property.
        /// </summary>
        public static readonly StyledProperty<string> MapSourceIdProperty =
            AvaloniaProperty.Register<MapComponent, string>(nameof(MapSourceId));

        /// <summary>
        /// Defines the <see cref="ErrorText"/> property.
        /// </summary>
        public static readonly StyledProperty<string> ErrorTextProperty =
            AvaloniaProperty.Register<MapComponent, string>(
                nameof(ErrorText),
                defaultValue: "The map can't be shown right now. Try again later.");

        /// <summary>
        /// Defines the <see cref="ConnectionErrorText"/> property.
        /// </summary>
        public static readonly StyledProperty<string> ConnectionErrorTextProperty =
            AvaloniaProperty.Register<MapComponent, string>(
                nameof(ConnectionErrorText),
                defaultValue: "The map needs an internet connection. It loads when you are connected again.");

        /// <summary>
        /// Defines the <see cref="LoadingText"/> property.
        /// </summary>
        public static readonly StyledProperty<string> LoadingTextProperty =
            AvaloniaProperty.Register<MapComponent, string>(
                nameof(LoadingText),
                defaultValue: "Loading the map");

        /// <summary>
        /// Defines the <see cref="State"/> property.
        /// </summary>
        public static readonly DirectProperty<MapComponent, ComponentState> StateProperty =
            AvaloniaProperty.RegisterDirect<MapComponent, ComponentState>(
                nameof(State),
                mapComponent => mapComponent.State);

        private ComponentState state;

        public MapComponent()
        {
            InitializeComponent();
            Loading.Bind(AutomationProperties.NameProperty, this.GetObservable(LoadingTextProperty));
            AutomationProperties.SetLiveSetting(Error, AutomationLiveSetting.Assertive);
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
            get => GetValue(TerraMapClientProperty);
            set => SetValue(TerraMapClientProperty, value);
        }

        /// <summary>
        /// Gets or sets the renderer that draws the map. Use one renderer for each component. The
        /// app owns the renderer and disposes it.
        /// </summary>
        public IMapRenderer Renderer
        {
            get => GetValue(RendererProperty);
            set => SetValue(RendererProperty, value);
        }

        /// <summary>
        /// Gets or sets where the map starts, or null for the whole world. Call the renderer to move the
        /// camera later.
        /// </summary>
        public MapCamera InitialCamera
        {
            get => GetValue(InitialCameraProperty);
            set => SetValue(InitialCameraProperty, value);
        }

        /// <summary>
        /// Gets or sets the limits of the camera, or null for the limits of the renderer.
        /// They apply when the map starts.
        /// </summary>
        public CameraConstraints Constraints
        {
            get => GetValue(ConstraintsProperty);
            set => SetValue(ConstraintsProperty, value);
        }

        /// <summary>
        /// Gets or sets the service that finds the tiles of <see cref="MapSourceId"/>.
        /// </summary>
        public IMapViewService MapViewService
        {
            get => GetValue(MapViewServiceProperty);
            set => SetValue(MapViewServiceProperty, value);
        }

        /// <summary>
        /// Gets or sets the id under which the renderer knows the tile client to show, or null for
        /// no tiles.
        /// </summary>
        public string MapSourceId
        {
            get => GetValue(MapSourceIdProperty);
            set => SetValue(MapSourceIdProperty, value);
        }

        /// <summary>
        /// Gets or sets the text that users see when the map can't be shown.
        /// </summary>
        public string ErrorText
        {
            get => GetValue(ErrorTextProperty);
            set => SetValue(ErrorTextProperty, value);
        }

        /// <summary>
        /// Gets or sets the text that users see when the map can't be shown because the device has no
        /// internet. The component loads the map when the connection returns.
        /// </summary>
        public string ConnectionErrorText
        {
            get => GetValue(ConnectionErrorTextProperty);
            set => SetValue(ConnectionErrorTextProperty, value);
        }

        /// <summary>
        /// Gets or sets the text that screen readers say while the map loads.
        /// </summary>
        public string LoadingText
        {
            get => GetValue(LoadingTextProperty);
            set => SetValue(LoadingTextProperty, value);
        }

        /// <summary>
        /// Gets whether the component is loading, shows the map, or shows an error.
        /// </summary>
        public ComponentState State
        {
            get => this.state;
            private set => SetAndRaise(StateProperty, ref this.state, value);
        }

        /// <inheritdoc />
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);

            if (change.Property == TerraMapClientProperty)
            {
                ShowClient(change.GetNewValue<ITerraMapClient>());
            }
            else if (change.Property == RendererProperty)
            {
                ShowRenderer(change.GetNewValue<IMapRenderer>());
            }
            else if (change.Property == MapViewServiceProperty || change.Property == MapSourceIdProperty)
            {
                ShowTiles();
            }
            else if (change.Property == StateProperty)
            {
                Loading.IsVisible = State is ComponentState.Loading;
                Error.IsVisible = State is ComponentState.Error;

                // The platform draws native maps above other controls, so one would cover the error.
                MapHost.IsVisible = State is not ComponentState.Error || MapHost.Child is not NativeMapBase;
            }
        }
    }
}
