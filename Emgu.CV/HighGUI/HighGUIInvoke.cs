//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------

using System;
using System.Runtime.InteropServices;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using System.Drawing;

namespace Emgu.CV
{
    public partial class CvInvoke
    {
        /// <summary>
        /// Creates a window which can be used as a placeholder for images and trackbars. Created windows are reffered by their names. 
        /// If the window with such a name already exists, the function does nothing.
        /// </summary>
        /// <param name="name">Name of the window which is used as window identifier and appears in the window caption</param>
        /// <param name="flags">Flags of the window.</param>
        public static void NamedWindow(String name, CvEnum.WindowFlags flags = WindowFlags.AutoSize)
        {
            using (CvString s = new CvString(name))
            {
                cveNamedWindow(s, flags);
                CvInvoke.CheckError();
            }
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveNamedWindow(IntPtr name, CvEnum.WindowFlags flags);

        /// <summary>
        /// Changes parameters of a window dynamically.
        /// </summary>
        /// <param name="name">Name of the window.</param>
        /// <param name="propId">Window property to edit.</param>
        /// <param name="propValue">New value of the window property.</param>
        public static void SetWindowProperty(String name, CvEnum.WindowPropertyFlags propId, double propValue)
        {
            using (CvString s = new CvString(name))
            {
                cveSetWindowProperty(s, propId, propValue);
                CvInvoke.CheckError();
            }
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveSetWindowProperty(IntPtr name, CvEnum.WindowPropertyFlags propId, double propValue);

        /// <summary>
        /// Provides parameters of a window.
        /// </summary>
        /// <param name="name">Name of the window.</param>
        /// <param name="propId">Window property to retrieve.</param>
        /// <returns>Value of the window property</returns>
        public static double GetWindowProperty(String name, CvEnum.WindowPropertyFlags propId)
        {
            using (CvString s = new CvString(name))
            {
                var result = cveGetWindowProperty(s, propId);
                CvInvoke.CheckError();
                return result;
            }
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern double cveGetWindowProperty(IntPtr winname, CvEnum.WindowPropertyFlags propId);

        /// <summary>
        /// Updates window title
        /// </summary>
        /// <param name="winname">Name of the window.</param>
        /// <param name="title">New title.</param>
        public static void SetWindowTitle(String winname, String title)
        {
            using (CvString s = new CvString(winname))
            using (CvString sTitle = new CvString(title))
            {
                cveSetWindowTitle(s, sTitle);
                CvInvoke.CheckError();
            }
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveSetWindowTitle(IntPtr winname, IntPtr title);

        /// <summary>
        /// Waits for key event infinitely (delay &lt;= 0) or for "delay" milliseconds. 
        /// </summary>
        /// <param name="delay">Delay in milliseconds.</param>
        /// <returns>The code of the pressed key or -1 if no key were pressed until the specified timeout has elapsed</returns>
        public static int WaitKey(int delay = 0)
        {
            var result = cveWaitKey(delay);
            CvInvoke.CheckError();
            HighGuiCallbacks.ThrowPendingError();
            return result;
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern int cveWaitKey(int delay);


        /// <summary>
        /// Polls for a key event without waiting.
        /// </summary>
        /// <returns>The code of the pressed key or -1 if no key was pressed since the last invocation.</returns>
        public static int PollKey()
        {
            var result = cvePollKey();
            CvInvoke.CheckError();
            HighGuiCallbacks.ThrowPendingError();
            return result;
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern int cvePollKey();

        /// <summary>
        /// Shows the image in the specified window
        /// </summary>
        /// <param name="name">Name of the window</param>
        /// <param name="image">Image to be shown</param>
        public static void Imshow(String name, IInputArray image)
        {
            using (CvString s = new CvString(name))
            using (InputArray iaImage = image.GetInputArray())
            {
                cveImshow(s, iaImage);
                CvInvoke.CheckError();
            }
        }

        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveImshow(IntPtr name, IntPtr image);

        /// <summary>
        /// Destroys the window with a given name
        /// </summary>
        /// <param name="name">Name of the window to be destroyed</param>
        public static void DestroyWindow(String name)
        {
            using (CvString s = new CvString(name))
            {
                cveDestroyWindow(s);
                CvInvoke.CheckError();
                HighGuiCallbacks.Clear(name);
            }
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveDestroyWindow(IntPtr name);

        /// <summary>
        /// Destroys all of the HighGUI windows.
        /// </summary>
        public static void DestroyAllWindows()
        {
            cveDestroyAllWindows();
            CvInvoke.CheckError();
            HighGuiCallbacks.Clear(null);
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveDestroyAllWindows();

        /// <summary>
        /// Selects ROI on the given image. Function creates a window and allows user to select a ROI using mouse. Controls: use space or enter to finish selection, use key c to cancel selection (function will return the zero cv::Rect).
        /// </summary>
        /// <param name="windowName"> Name of the window where selection process will be shown.</param>
        /// <param name="img"> Image to select a ROI.</param>
        /// <param name="showCrosshair"> If true crosshair of selection rectangle will be shown.</param>
        /// <param name="fromCenter"> If true center of selection will match initial mouse position. In opposite case a corner of selection rectangle will correspont to the initial mouse position.</param>
        /// <returns> Selected ROI or empty rect if selection canceled.</returns>
        public static Rectangle SelectROI(String windowName, IInputArray img, bool showCrosshair = true, bool fromCenter = false)
        {
            Rectangle roi = new Rectangle();
            using (CvString csWindowName = new CvString(windowName))
            using (InputArray iaImg = img.GetInputArray())
            {
                cveSelectROI(csWindowName, iaImg, showCrosshair, fromCenter, ref roi);
                CvInvoke.CheckError();
            }

            return roi;
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveSelectROI(
            IntPtr windowName,
            IntPtr img,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool showCrosshair,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool fromCenter,
            ref Rectangle roi);

        /// <summary>
        /// Selects ROIs on the given image. Function creates a window and allows user to select a ROIs using mouse. Controls: use space or enter to finish current selection and start a new one, use esc to terminate multiple ROI selection process.
        /// </summary>
        /// <param name="windowName"> Name of the window where selection process will be shown.</param>
        /// <param name="img"> Image to select a ROI.</param>
        /// <param name="showCrosshair"> If true crosshair of selection rectangle will be shown.</param>
        /// <param name="fromCenter"> If true center of selection will match initial mouse position. In opposite case a corner of selection rectangle will correspont to the initial mouse position.</param>
        /// <returns> Selected ROIs.</returns>
        public static Rectangle[] SelectROIs(
            String windowName, 
            IInputArray img, 
            bool showCrosshair = true,
            bool fromCenter = false)
        {
            using (VectorOfRect vr = new VectorOfRect())
            using (CvString csWindowName = new CvString(windowName))
            using (InputArray iaImg = img.GetInputArray())
            {
                cveSelectROIs(csWindowName, iaImg, vr, showCrosshair, fromCenter);
                CvInvoke.CheckError();
                return vr.ToArray();
            }
        }

        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveSelectROIs(
            IntPtr windowName,
            IntPtr img,
            IntPtr boundingBoxs,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool showCrosshair,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool fromCenter);

        /// <summary>
        /// Moves the window to the specified position
        /// </summary>
        /// <param name="name">Name of the window</param>
        /// <param name="x">The new x-coordinate of the window</param>
        /// <param name="y">The new y-coordinate of the window</param>
        public static void MoveWindow(String name, int x, int y)
        {
            using (CvString s = new CvString(name))
            {
                cveMoveWindow(s, x, y);
                CvInvoke.CheckError();
            }
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveMoveWindow(IntPtr name, int x, int y);

        /// <summary>
        /// Resizes the window to the specified size. The size is the one of the image area, without the toolbar. Only
        /// windows that were created without WindowFlags.AutoSize can be resized.
        /// </summary>
        /// <param name="name">Name of the window</param>
        /// <param name="width">The new window width</param>
        /// <param name="height">The new window height</param>
        public static void ResizeWindow(String name, int width, int height)
        {
            using (CvString s = new CvString(name))
            {
                cveResizeWindow(s, width, height);
                CvInvoke.CheckError();
            }
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveResizeWindow(IntPtr name, int width, int height);

        /// <summary>
        /// Get the position and the size of the image in the window. The position is relative to the screen, but with GTK it is
        /// relative to the window.
        /// </summary>
        /// <param name="name">Name of the window</param>
        /// <returns>The rectangle of the image. All values are -1 if the window has no image.</returns>
        public static Rectangle GetWindowImageRect(String name)
        {
            Rectangle rect = new Rectangle();
            using (CvString s = new CvString(name))
            {
                cveGetWindowImageRect(s, ref rect);
                CvInvoke.CheckError();
            }
            return rect;
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveGetWindowImageRect(IntPtr name, ref Rectangle rect);

        /// <summary>
        /// The same as WaitKey, but returns the full key code. The code depends on the window system (Qt, GTK, Win32 and so on).
        /// </summary>
        /// <param name="delay">Delay in milliseconds. 0 means to wait forever.</param>
        /// <returns>The code of the pressed key or -1 if no key was pressed before the specified time had elapsed</returns>
        public static int WaitKeyEx(int delay = 0)
        {
            int result = cveWaitKeyEx(delay);
            CvInvoke.CheckError();
            HighGuiCallbacks.ThrowPendingError();
            return result;
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern int cveWaitKeyEx(int delay);

        /// <summary>
        /// Get the name of the window system that HighGUI uses, for example "GTK3", "WIN32" or "COCOA". It is empty if there is none.
        /// </summary>
        public static String CurrentUIFramework
        {
            get
            {
                using (CvString s = new CvString())
                {
                    cveCurrentUIFramework(s);
                    CvInvoke.CheckError();
                    return s.ToString();
                }
            }
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveCurrentUIFramework(IntPtr framework);

        /// <summary>
        /// Set the handler for the mouse events of a window. It is called while WaitKey, WaitKeyEx or PollKey runs. If it
        /// throws an exception, that function throws it again.
        /// </summary>
        /// <param name="name">Name of the window</param>
        /// <param name="onMouse">The handler, or null to remove the current one</param>
        public static void SetMouseCallback(String name, MouseCallback onMouse)
        {
            IntPtr userData = HighGuiCallbacks.Set(name, null, onMouse);
            using (CvString s = new CvString(name))
            {
                cveSetMouseCallback(s, onMouse == null ? null : HighGuiCallbacks.OnMouse, userData);
                CvInvoke.CheckError();
            }
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveSetMouseCallback(IntPtr name, HighGuiCallbacks.NativeMouseCallback onMouse, IntPtr userData);

        /// <summary>
        /// Get the distance that the mouse wheel has moved, for the events MouseWheel and MouseHWheel.
        /// </summary>
        /// <param name="flags">The flags that the mouse handler received</param>
        /// <returns>
        /// The distance. It depends on the window system: with Win32, one notch of a normal wheel is 120 and positive
        /// values mean forward or right. With GTK, one notch is 1 and positive values mean backward or right.
        /// </returns>
        public static int GetMouseWheelDelta(CvEnum.MouseEventFlags flags)
        {
            int result = cveGetMouseWheelDelta(flags);
            CvInvoke.CheckError();
            return result;
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern int cveGetMouseWheelDelta(CvEnum.MouseEventFlags flags);

        /// <summary>
        /// Create a trackbar (a slider) in a window. The smallest position is 0, see SetTrackbarMin to change it.
        /// </summary>
        /// <param name="trackbarName">Name of the trackbar</param>
        /// <param name="windowName">Name of the window that has the trackbar</param>
        /// <param name="value">The initial position</param>
        /// <param name="count">The largest position</param>
        /// <param name="onChange">
        /// Called each time the position changes, but not for the initial position. If it throws an exception, the
        /// function that triggered the call throws it again, for example WaitKey or SetTrackbarPos.
        /// </param>
        /// <returns>False if the window doesn't exist. Some window systems don't report this and return true.</returns>
        public static bool CreateTrackbar(String trackbarName, String windowName, int value, int count, TrackbarCallback onChange = null)
        {
            IntPtr userData = HighGuiCallbacks.Set(windowName, trackbarName, null);
            using (CvString csTrackbar = new CvString(trackbarName))
            using (CvString csWindow = new CvString(windowName))
            {
                bool created = cveCreateTrackbar(csTrackbar, csWindow, count, HighGuiCallbacks.OnTrackbar, userData);
                CvInvoke.CheckError();
                if (created)
                {
                    cveSetTrackbarPos(csTrackbar, csWindow, value);
                    CvInvoke.CheckError();
                    HighGuiCallbacks.Set(windowName, trackbarName, onChange);
                }
                return created;
            }
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        private static extern bool cveCreateTrackbar(
            IntPtr trackbarName,
            IntPtr windowName,
            int count,
            HighGuiCallbacks.NativeTrackbarCallback onChange,
            IntPtr userData);

        /// <summary>
        /// Get the position of a trackbar
        /// </summary>
        /// <param name="trackbarName">Name of the trackbar</param>
        /// <param name="windowName">Name of the window that has the trackbar</param>
        /// <returns>The position, or -1 if the window doesn't exist</returns>
        public static int GetTrackbarPos(String trackbarName, String windowName)
        {
            using (CvString csTrackbar = new CvString(trackbarName))
            using (CvString csWindow = new CvString(windowName))
            {
                int result = cveGetTrackbarPos(csTrackbar, csWindow);
                CvInvoke.CheckError();
                return result;
            }
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern int cveGetTrackbarPos(IntPtr trackbarName, IntPtr windowName);

        /// <summary>
        /// Set the position of a trackbar. The handler is called if this changes the position.
        /// </summary>
        /// <param name="trackbarName">Name of the trackbar</param>
        /// <param name="windowName">Name of the window that has the trackbar</param>
        /// <param name="pos">The new position</param>
        public static void SetTrackbarPos(String trackbarName, String windowName, int pos)
        {
            using (CvString csTrackbar = new CvString(trackbarName))
            using (CvString csWindow = new CvString(windowName))
            {
                cveSetTrackbarPos(csTrackbar, csWindow, pos);
                CvInvoke.CheckError();
                HighGuiCallbacks.ThrowPendingError();
            }
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveSetTrackbarPos(IntPtr trackbarName, IntPtr windowName, int pos);

        /// <summary>
        /// Set the largest position of a trackbar
        /// </summary>
        /// <param name="trackbarName">Name of the trackbar</param>
        /// <param name="windowName">Name of the window that has the trackbar</param>
        /// <param name="maxVal">The new largest position</param>
        public static void SetTrackbarMax(String trackbarName, String windowName, int maxVal)
        {
            using (CvString csTrackbar = new CvString(trackbarName))
            using (CvString csWindow = new CvString(windowName))
            {
                cveSetTrackbarMax(csTrackbar, csWindow, maxVal);
                CvInvoke.CheckError();
                HighGuiCallbacks.ThrowPendingError();
            }
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveSetTrackbarMax(IntPtr trackbarName, IntPtr windowName, int maxVal);

        /// <summary>
        /// Set the smallest position of a trackbar
        /// </summary>
        /// <param name="trackbarName">Name of the trackbar</param>
        /// <param name="windowName">Name of the window that has the trackbar</param>
        /// <param name="minVal">The new smallest position</param>
        public static void SetTrackbarMin(String trackbarName, String windowName, int minVal)
        {
            using (CvString csTrackbar = new CvString(trackbarName))
            using (CvString csWindow = new CvString(windowName))
            {
                cveSetTrackbarMin(csTrackbar, csWindow, minVal);
                CvInvoke.CheckError();
                HighGuiCallbacks.ThrowPendingError();
            }
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveSetTrackbarMin(IntPtr trackbarName, IntPtr windowName, int minVal);
    }
}
