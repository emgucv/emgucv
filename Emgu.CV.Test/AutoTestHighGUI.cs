//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------

using System;
using System.Drawing;
using System.Runtime.InteropServices;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using NUnit.Framework;

namespace Emgu.CV.Test
{
    [TestFixture]
    public class AutoTestHighGUI
    {
        /// <summary>
        /// Needs a display, for example: xvfb-run dotnet test. Only runs on Linux, because macOS only allows windows on
        /// the main thread and a Windows build server may have no desktop.
        /// </summary>
        [Test]
        public void TestWindowAndTrackbar()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux)
                || String.IsNullOrEmpty(Environment.GetEnvironmentVariable("DISPLAY")))
                Assert.Ignore("This test needs Linux with a display.");
            if (String.IsNullOrEmpty(CvInvoke.CurrentUIFramework))
                Assert.Ignore("The native library was built without a window system.");

            const String window = "Emgu CV test window";
            using (Mat image = new Mat(200, 300, DepthType.Cv8U, 3))
            {
                image.SetTo(new MCvScalar(0, 255, 0));
                try
                {
                    EmguAssert.IsTrue(!CvInvoke.CreateTrackbar("position", window, 0, 10), "There is no window yet");

                    CvInvoke.NamedWindow(window, WindowFlags.Normal);
                    CvInvoke.Imshow(window, image);
                    CvInvoke.MoveWindow(window, 50, 60);
                    CvInvoke.ResizeWindow(window, 300, 200);
                    EmguAssert.AreEqual(-1, CvInvoke.WaitKeyEx(200));
                    Rectangle rect = CvInvoke.GetWindowImageRect(window);
                    EmguAssert.IsTrue(rect.Width > 0 && rect.Height > 0);

                    int calls = 0;
                    int last = -1;
                    EmguAssert.IsTrue(CvInvoke.CreateTrackbar("position", window, 3, 10, p => { last = p; calls++; }));
                    EmguAssert.AreEqual(3, CvInvoke.GetTrackbarPos("position", window));
                    EmguAssert.AreEqual(0, calls);

                    //The handler must survive a garbage collection
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    CvInvoke.SetTrackbarPos("position", window, 7);
                    EmguAssert.AreEqual(7, last);
                    EmguAssert.AreEqual(1, calls);
                    CvInvoke.SetTrackbarMax("position", window, 5);
                    EmguAssert.AreEqual(5, CvInvoke.GetTrackbarPos("position", window));
                    CvInvoke.SetTrackbarMin("position", window, 2);
                    CvInvoke.SetTrackbarPos("position", window, 0);
                    EmguAssert.AreEqual(2, last);

                    //An exception in a handler arrives here, and only once
                    CvInvoke.CreateTrackbar("error", window, 0, 10, p => { throw new InvalidOperationException("From the handler"); });
                    Assert.Throws<InvalidOperationException>(() => CvInvoke.SetTrackbarPos("error", window, 4));
                    EmguAssert.AreEqual(-1, CvInvoke.WaitKey(10));

                    CvInvoke.SetMouseCallback(window, (mouseEvent, x, y, flags) => { });
                    CvInvoke.SetMouseCallback(window, null);

                    Assert.Throws<CvException>(() => CvInvoke.GetTrackbarPos("missing", window));
                    Assert.Throws<CvException>(() => CvInvoke.CreateTrackbar("empty", window, 0, 0));
                }
                finally
                {
                    CvInvoke.DestroyAllWindows();
                }
            }
        }

        [Test]
        public void TestMouseWheelDelta()
        {
            EmguAssert.AreEqual(120, CvInvoke.GetMouseWheelDelta((MouseEventFlags)(120 << 16) | MouseEventFlags.CtrlKey));
            EmguAssert.AreEqual(-120, CvInvoke.GetMouseWheelDelta((MouseEventFlags)(-120 << 16) | MouseEventFlags.LButton));
        }
    }
}
