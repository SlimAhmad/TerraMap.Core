// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using CoreGraphics;
using CoreLocation;
using Foundation;
using ObjCRuntime;
using UIKit;

namespace TerraMap.Bindings.Mapbox.iOS
{
    delegate void MapboxMapTappedHandler(CLLocationCoordinate2D coordinate, CGPoint point);

    delegate void MapboxLocationHandler(CLLocation location, [NullAllowed] string roadName);

    delegate void MapboxRenderedFeaturesHandler(
        [NullAllowed] MapboxRenderedFeature[] features,
        [NullAllowed] NSError error);

    delegate void MapboxPlacesHandler([NullAllowed] MapboxPlace[] places, [NullAllowed] NSError error);

    [BaseType(typeof(NSObject), Name = "TRMAccount")]
    [DisableDefaultCtor]
    interface MapboxAccount
    {
        [Static, Export("accessToken")]
        string AccessToken { get; set; }
    }

    [BaseType(typeof(NSObject), Name = "TRMCamera")]
    [DisableDefaultCtor]
    interface MapboxCamera
    {
        [Export("initWithCenter:zoom:bearing:pitch:")]
        [DesignatedInitializer]
        NativeHandle Constructor(CLLocationCoordinate2D center, double zoom, double bearing, double pitch);

        [Export("center")]
        CLLocationCoordinate2D Center { get; }

        [Export("zoom")]
        double Zoom { get; }

        [Export("bearing")]
        double Bearing { get; }

        [Export("pitch")]
        double Pitch { get; }
    }

    [BaseType(typeof(NSObject), Name = "TRMRenderedFeature")]
    [DisableDefaultCtor]
    interface MapboxRenderedFeature
    {
        [Export("sourceId")]
        string SourceId { get; }

        [NullAllowed, Export("sourceLayerId")]
        string SourceLayerId { get; }

        [Export("layerIds")]
        string[] LayerIds { get; }

        [Export("geoJson")]
        string GeoJson { get; }
    }

    [BaseType(typeof(UIView), Name = "TRMMapView")]
    [DisableDefaultCtor]
    interface MapboxMapView
    {
        [Export("initWithFrame:styleUri:camera:")]
        [DesignatedInitializer]
        NativeHandle Constructor(CGRect frame, [NullAllowed] string styleUri, [NullAllowed] MapboxCamera camera);

        [NullAllowed, Export("cameraChangedHandler", ArgumentSemantic.Copy)]
        Action<MapboxCamera> CameraChangedHandler { get; set; }

        [NullAllowed, Export("tappedHandler", ArgumentSemantic.Copy)]
        MapboxMapTappedHandler TappedHandler { get; set; }

        [NullAllowed, Export("loadingFailedHandler", ArgumentSemantic.Copy)]
        Action<NSString> LoadingFailedHandler { get; set; }

        [Export("camera")]
        MapboxCamera Camera { get; }

        [Async, Export("loadStyleUri:completion:")]
        void LoadStyleUri(string styleUri, Action<NSError> completion);

        [Async, Export("loadStyleJson:completion:")]
        void LoadStyleJson(string styleJson, Action<NSError> completion);

        [Export("setCamera:")]
        void SetCamera(MapboxCamera camera);

        [Async, Export("easeToCamera:duration:completion:")]
        void EaseToCamera(MapboxCamera camera, double duration, [NullAllowed] Action completion);

        [Async, Export("flyToCamera:duration:completion:")]
        void FlyToCamera(MapboxCamera camera, double duration, [NullAllowed] Action completion);

        [Export("hasSourceWithId:")]
        bool HasSource(string sourceId);

        [Export("addSourceWithId:json:error:")]
        bool AddSource(string sourceId, string sourceJson, [NullAllowed] out NSError error);

        [Export("updateSourceWithId:json:error:")]
        bool UpdateSource(string sourceId, string sourceJson, [NullAllowed] out NSError error);

        [Export("removeSourceWithId:error:")]
        bool RemoveSource(string sourceId, [NullAllowed] out NSError error);

        [Export("hasLayerWithId:")]
        bool HasLayer(string layerId);

        [Export("addLayerWithJson:belowLayerId:error:")]
        bool AddLayer(string layerJson, [NullAllowed] string belowLayerId, [NullAllowed] out NSError error);

        [Export("updateLayerWithId:json:error:")]
        bool UpdateLayer(string layerId, string layerJson, [NullAllowed] out NSError error);

        [Export("removeLayerWithId:error:")]
        bool RemoveLayer(string layerId, [NullAllowed] out NSError error);

        [Export("addImage:withId:isTemplate:error:")]
        bool AddImage(UIImage image, string imageId, bool isTemplate, [NullAllowed] out NSError error);

        [Export("removeImageWithId:error:")]
        bool RemoveImage(string imageId, [NullAllowed] out NSError error);

        [Async, Export("queryFeaturesAtPoint:layerIds:completion:")]
        void QueryFeatures(
            CGPoint point,
            [NullAllowed] string[] layerIds,
            MapboxRenderedFeaturesHandler completion);
    }

    [BaseType(typeof(NSObject), Name = "TRMRoute")]
    [DisableDefaultCtor]
    interface MapboxRoute
    {
        [Export("distance")]
        double Distance { get; }

        [Export("expectedTravelTime")]
        double ExpectedTravelTime { get; }

        [Export("shape")]
        CLLocation[] Shape { get; }

        [Export("steps")]
        MapboxRouteStep[] Steps { get; }
    }

    [BaseType(typeof(NSObject), Name = "TRMRouteStep")]
    [DisableDefaultCtor]
    interface MapboxRouteStep
    {
        [Export("instructions")]
        string Instructions { get; }

        [Export("maneuverType")]
        string ManeuverType { get; }

        [NullAllowed, Export("maneuverDirection")]
        string ManeuverDirection { get; }

        [Export("maneuverLocation")]
        CLLocationCoordinate2D ManeuverLocation { get; }

        [Export("distance")]
        double Distance { get; }

        [Export("expectedTravelTime")]
        double ExpectedTravelTime { get; }
    }

    [BaseType(typeof(NSObject), Name = "TRMRoutes")]
    [DisableDefaultCtor]
    interface MapboxRoutes
    {
        [Export("routes")]
        MapboxRoute[] Routes { get; }
    }

    [BaseType(typeof(NSObject), Name = "TRMRouteProgress")]
    [DisableDefaultCtor]
    interface MapboxRouteProgress
    {
        [Export("distanceTraveled")]
        double DistanceTraveled { get; }

        [Export("distanceRemaining")]
        double DistanceRemaining { get; }

        [Export("durationRemaining")]
        double DurationRemaining { get; }

        [Export("fractionTraveled")]
        double FractionTraveled { get; }

        [Export("legIndex")]
        nint LegIndex { get; }

        [Export("stepDistanceRemaining")]
        double StepDistanceRemaining { get; }
    }

    [BaseType(typeof(NSObject), Name = "TRMBannerInstruction")]
    [DisableDefaultCtor]
    interface MapboxBannerInstruction
    {
        [NullAllowed, Export("primaryText")]
        string PrimaryText { get; }

        [NullAllowed, Export("secondaryText")]
        string SecondaryText { get; }

        [NullAllowed, Export("maneuverType")]
        string ManeuverType { get; }

        [NullAllowed, Export("maneuverDirection")]
        string ManeuverDirection { get; }

        [Export("distanceAlongStep")]
        double DistanceAlongStep { get; }
    }

    [BaseType(typeof(NSObject), Name = "TRMSpokenInstruction")]
    [DisableDefaultCtor]
    interface MapboxSpokenInstruction
    {
        [Export("text")]
        string Text { get; }

        [Export("ssmlText")]
        string SsmlText { get; }

        [Export("distanceAlongStep")]
        double DistanceAlongStep { get; }
    }

    [BaseType(typeof(NSObject), Name = "TRMNavigation")]
    [DisableDefaultCtor]
    interface MapboxNavigation
    {
        [Export("initWithSimulatedLocation:language:")]
        [DesignatedInitializer]
        NativeHandle Constructor(bool simulatesLocation, [NullAllowed] string language);

        [NullAllowed, Export("progressHandler", ArgumentSemantic.Copy)]
        Action<MapboxRouteProgress> ProgressHandler { get; set; }

        [NullAllowed, Export("bannerInstructionHandler", ArgumentSemantic.Copy)]
        Action<MapboxBannerInstruction> BannerInstructionHandler { get; set; }

        [NullAllowed, Export("spokenInstructionHandler", ArgumentSemantic.Copy)]
        Action<MapboxSpokenInstruction> SpokenInstructionHandler { get; set; }

        [NullAllowed, Export("locationHandler", ArgumentSemantic.Copy)]
        MapboxLocationHandler LocationHandler { get; set; }

        [NullAllowed, Export("waypointReachedHandler", ArgumentSemantic.Copy)]
        Action<nint> WaypointReachedHandler { get; set; }

        [NullAllowed, Export("destinationReachedHandler", ArgumentSemantic.Copy)]
        Action DestinationReachedHandler { get; set; }

        [NullAllowed, Export("reroutingHandler", ArgumentSemantic.Copy)]
        Action<MapboxReroutingStatus> ReroutingHandler { get; set; }

        [NullAllowed, Export("failedHandler", ArgumentSemantic.Copy)]
        Action<NSError> FailedHandler { get; set; }

        [Async, Export("requestRoutesThrough:profile:language:includesAlternatives:completion:")]
        void RequestRoutes(
            CLLocation[] locations,
            string profile,
            [NullAllowed] string language,
            bool includesAlternatives,
            Action<MapboxRoutes, NSError> completion);

        [Async, Export("matchLocations:profile:language:completion:")]
        void MatchLocations(
            CLLocation[] locations,
            string profile,
            [NullAllowed] string language,
            Action<MapboxRoutes, NSError> completion);

        [Async, Export("startGuidanceWithRoutes:routeIndex:completion:")]
        void StartGuidance(MapboxRoutes routes, nint routeIndex, Action<NSError> completion);

        [Export("startFreeDrive")]
        void StartFreeDrive();

        [Export("stop")]
        void Stop();
    }

    [BaseType(typeof(NSObject), Name = "TRMMatrix")]
    [DisableDefaultCtor]
    interface MapboxMatrix
    {
        [Export("distanceFromSource:toDestination:")]
        double GetDistance(nint sourceIndex, nint destinationIndex);

        [Export("travelTimeFromSource:toDestination:")]
        double GetTravelTime(nint sourceIndex, nint destinationIndex);

        [Static, Async, Export("requestFromSources:toDestinations:profile:completion:")]
        void Request(
            CLLocation[] sources,
            CLLocation[] destinations,
            string profile,
            Action<MapboxMatrix, NSError> completion);
    }

    [BaseType(typeof(NSObject), Name = "TRMPlace")]
    [DisableDefaultCtor]
    interface MapboxPlace
    {
        [NullAllowed, Export("mapboxId")]
        string MapboxId { get; }

        [Export("name")]
        string Name { get; }

        [NullAllowed, Export("address")]
        string Address { get; }

        [Export("coordinate")]
        CLLocationCoordinate2D Coordinate { get; }

        [Export("categories")]
        string[] Categories { get; }
    }

    [BaseType(typeof(NSObject), Name = "TRMSearch")]
    interface MapboxSearch
    {
        [Async, Export("findPlacesWithQuery:near:countries:language:limit:completion:")]
        void FindPlaces(
            string query,
            [NullAllowed] CLLocation near,
            [NullAllowed] string[] countries,
            [NullAllowed] string language,
            nint limit,
            MapboxPlacesHandler completion);

        [Async, Export("findPlacesAt:language:limit:completion:")]
        void FindPlacesAt(
            CLLocationCoordinate2D coordinate,
            [NullAllowed] string language,
            nint limit,
            MapboxPlacesHandler completion);
    }
}
