//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Threading;
using Emgu.CV.CvEnum;

namespace Emgu.CV
{
    /// <summary>
    /// Handles the mouse events of a HighGUI window.
    /// </summary>
    /// <param name="mouseEvent">The type of the event</param>
    /// <param name="x">The x-coordinate of the mouse, in image pixels</param>
    /// <param name="y">The y-coordinate of the mouse, in image pixels</param>
    /// <param name="flags">The buttons and keys that are down</param>
    public delegate void MouseCallback(MouseEventType mouseEvent, int x, int y, MouseEventFlags flags);

    /// <summary>
    /// Handles the changes of a trackbar in a HighGUI window.
    /// </summary>
    /// <param name="position">The new position</param>
    public delegate void TrackbarCallback(int position);

    /// <summary>
    /// Connects the handlers to the native windows. The native code only gets static functions and a number for each
    /// handler, so it can never call a delegate that was garbage collected.
    /// </summary>
    internal static class HighGuiCallbacks
    {
        [UnmanagedFunctionPointer(CvInvoke.CvCallingConvention)]
        internal delegate void NativeMouseCallback(int mouseEvent, int x, int y, int flags, IntPtr userData);

        [UnmanagedFunctionPointer(CvInvoke.CvCallingConvention)]
        internal delegate void NativeTrackbarCallback(int position, IntPtr userData);

        internal static readonly NativeMouseCallback OnMouse = MouseHandler;
        internal static readonly NativeTrackbarCallback OnTrackbar = TrackbarHandler;

        private static readonly object _lock = new object();
        //A window and trackbar keep their number, also if they are created again
        private static readonly Dictionary<Tuple<String, String>, int> _ids = new Dictionary<Tuple<String, String>, int>();
        private static readonly Dictionary<int, Delegate> _handlers = new Dictionary<int, Delegate>();
        private static Exception _error;

        /// <summary>
        /// Set the handler of a window, or of one of its trackbars.
        /// </summary>
        /// <param name="window">The name of the window</param>
        /// <param name="trackbar">The name of the trackbar, or null for the mouse handler</param>
        /// <param name="handler">The handler, or null for none</param>
        /// <returns>The user data for the native code</returns>
        internal static IntPtr Set(String window, String trackbar, Delegate handler)
        {
            lock (_lock)
            {
                Tuple<String, String> key = Tuple.Create(window, trackbar);
                int id;
                if (!_ids.TryGetValue(key, out id))
                {
                    id = _ids.Count + 1;
                    _ids.Add(key, id);
                }
                if (handler == null)
                    _handlers.Remove(id);
                else
                    _handlers[id] = handler;
                return new IntPtr(id);
            }
        }

        /// <summary>
        /// Forget the handlers of a window.
        /// </summary>
        /// <param name="window">The name of the window, or null for all windows</param>
        internal static void Clear(String window)
        {
            lock (_lock)
            {
                foreach (KeyValuePair<Tuple<String, String>, int> id in _ids)
                    if (window == null || id.Key.Item1 == window)
                        _handlers.Remove(id.Value);
            }
        }

        /// <summary>
        /// Throw the exception of a handler, if there was one.
        /// </summary>
        internal static void ThrowPendingError()
        {
            Exception error = Interlocked.Exchange(ref _error, null);
            if (error != null)
                ExceptionDispatchInfo.Capture(error).Throw();
        }

        private static Delegate Find(IntPtr userData)
        {
            lock (_lock)
            {
                Delegate handler;
                _handlers.TryGetValue(userData.ToInt32(), out handler);
                return handler;
            }
        }

        //An exception can not pass through the native code, it would end the process. Keep the first one for
        //ThrowPendingError.
#if UNITY_WSA || UNITY_ANDROID || UNITY_STANDALONE || UNITY_IOS || UNITY_WEBGL
        [AOT.MonoPInvokeCallback(typeof(NativeMouseCallback))]
#endif
        private static void MouseHandler(int mouseEvent, int x, int y, int flags, IntPtr userData)
        {
            try
            {
                MouseCallback handler = Find(userData) as MouseCallback;
                if (handler != null)
                    handler((MouseEventType)mouseEvent, x, y, (MouseEventFlags)flags);
            }
            catch (Exception e)
            {
                Interlocked.CompareExchange(ref _error, e, null);
            }
        }

#if UNITY_WSA || UNITY_ANDROID || UNITY_STANDALONE || UNITY_IOS || UNITY_WEBGL
        [AOT.MonoPInvokeCallback(typeof(NativeTrackbarCallback))]
#endif
        private static void TrackbarHandler(int position, IntPtr userData)
        {
            try
            {
                TrackbarCallback handler = Find(userData) as TrackbarCallback;
                if (handler != null)
                    handler(position);
            }
            catch (Exception e)
            {
                Interlocked.CompareExchange(ref _error, e, null);
            }
        }
    }
}
