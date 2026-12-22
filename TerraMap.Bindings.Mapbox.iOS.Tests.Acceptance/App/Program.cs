// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using CoreLocation;
using Foundation;
using TerraMap.Bindings.Mapbox.iOS;
using UIKit;

namespace App
{
    public static class Program
    {
        public static void Main(string[] args) =>
            UIApplication.Main(args, principalClass: null, delegateClass: typeof(AppDelegate));
    }

    [Register("AppDelegate")]
    public class AppDelegate : UIApplicationDelegate
    {
        public override UISceneConfiguration GetConfiguration(
            UIApplication application,
            UISceneSession connectingSceneSession,
            UISceneConnectionOptions options)
        {
            return new UISceneConfiguration(name: "Map", sessionRole: connectingSceneSession.Role)
            {
                DelegateType = typeof(SceneDelegate)
            };
        }
    }

    [Register("SceneDelegate")]
    public class SceneDelegate : UIResponder, IUIWindowSceneDelegate
    {
        private MapboxNavigation mapboxNavigation;
        private MapboxSearch mapboxSearch;

        [Export("window")]
        public UIWindow Window { get; set; }

        [Export("scene:willConnectToSession:options:")]
        public void WillConnect(UIScene scene, UISceneSession session, UISceneConnectionOptions connectionOptions)
        {
            MapboxAccount.AccessToken = "pk.test";

            var camera = new MapboxCamera(
                center: new CLLocationCoordinate2D(latitude: 9.0765, longitude: 7.3986),
                zoom: 12,
                bearing: 0,
                pitch: 0);

            this.Window = new UIWindow((UIWindowScene)scene);
            var mapView = new MapboxMapView(this.Window.Bounds, styleUri: null, camera);
            this.Window.RootViewController = new UIViewController { View = mapView };
            this.Window.MakeKeyAndVisible();
            this.mapboxNavigation = new MapboxNavigation(simulatesLocation: true, language: "en");
            this.mapboxSearch = new MapboxSearch();
            Console.WriteLine($"TerraMap zoom: {mapView.Camera.Zoom:0}");
            Environment.Exit(0);
        }
    }
}
