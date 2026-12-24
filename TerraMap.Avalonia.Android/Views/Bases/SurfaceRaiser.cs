// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Android.App;
using Android.OS;
using Android.Views;
using Avalonia.Android;

namespace TerraMap.Avalonia.Android.Views.Bases
{
    /// <summary>
    /// Puts what Avalonia draws above the map. Both have a surface of their own, and Android otherwise
    /// shows the newer one on top. Views without a surface stay above both.
    /// </summary>
    /// <remarks>
    /// Android 11 only listens until the surface is on the screen, which is long before a map opens. So
    /// this raises Avalonia when an activity starts: its views exist then, and its surfaces don't yet.
    /// </remarks>
    internal sealed class SurfaceRaiser : Java.Lang.Object, Application.IActivityLifecycleCallbacks
    {
        public static void RaiseAvalonia(ViewGroup avaloniaView)
        {
            for (int index = 0; index < avaloniaView.ChildCount; index++)
            {
                if (avaloniaView.GetChildAt(index) is SurfaceView surfaceView)
                {
                    surfaceView.SetZOrderMediaOverlay(true);
                }
            }
        }

        public void OnActivityStarted(Activity activity) =>
            RaiseAvaloniaViews(activity.Window?.DecorView);

        public void OnActivityCreated(Activity activity, Bundle savedInstanceState)
        { }

        public void OnActivityResumed(Activity activity)
        { }

        public void OnActivityPaused(Activity activity)
        { }

        public void OnActivityStopped(Activity activity)
        { }

        public void OnActivitySaveInstanceState(Activity activity, Bundle outState)
        { }

        public void OnActivityDestroyed(Activity activity)
        { }

        private static void RaiseAvaloniaViews(View view)
        {
            if (view is AvaloniaView avaloniaView)
            {
                RaiseAvalonia(avaloniaView);
            }
            else if (view is ViewGroup viewGroup)
            {
                for (int index = 0; index < viewGroup.ChildCount; index++)
                {
                    RaiseAvaloniaViews(viewGroup.GetChildAt(index));
                }
            }
        }
    }
}
