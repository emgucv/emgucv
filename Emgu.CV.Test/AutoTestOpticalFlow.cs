//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Util;
#if VS_TEST
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TestAttribute = Microsoft.VisualStudio.TestTools.UnitTesting.TestMethodAttribute;
using TestFixture = Microsoft.VisualStudio.TestTools.UnitTesting.TestClassAttribute;
#elif NETFX_CORE
using Microsoft.VisualStudio.TestPlatform.UnitTestFramework;
using TestAttribute = Microsoft.VisualStudio.TestPlatform.UnitTestFramework.TestMethodAttribute;
using TestFixture = Microsoft.VisualStudio.TestPlatform.UnitTestFramework.TestClassAttribute;
#else
using NUnit.Framework;
#endif

namespace Emgu.CV.Test
{
    [TestFixture]
    public class AutoTestOpticalFlow
    {
        /// <summary>
        /// Prepare synthetic image pair for optical flow testing.
        /// </summary>
        public static Mat[] OpticalFlowImage()
        {
            using (Mat randomObj = new Mat(new Size(50, 50), DepthType.Cv8U, 1))
            {
                CvInvoke.Randu(randomObj, new MCvScalar(), new MCvScalar(255));

                // Fill the full frame with noise (not just the moving patch) so
                // corner-detector-based algorithms (e.g. PCAFlow) always find enough
                // features to track, regardless of whatever content happened to be
                // left in the newly-allocated Mat's backing memory.
                Mat prevImg = new Mat(new Size(300, 200), DepthType.Cv8U, 1);
                CvInvoke.Randu(prevImg, new MCvScalar(), new MCvScalar(255));
                Rectangle objectLocation = new Rectangle(75, 75, 50, 50);
                using (Mat roi = new Mat(prevImg, objectLocation))
                {
                    randomObj.CopyTo(roi);
                }

                Mat currImg = new Mat(new Size(300, 200), DepthType.Cv8U, 1);
                CvInvoke.Randu(currImg, new MCvScalar(), new MCvScalar(255));
                objectLocation.Offset(2, 3);
                using (Mat roi = new Mat(currImg, objectLocation))
                {
                    randomObj.CopyTo(roi);
                }

                return new Mat[] { prevImg, currImg };
            }
        }

        [Test]
        public void TestPCAFlow()
        {
            Mat[] images = OpticalFlowImage();
            using (Mat flow = new Mat())
            using (Emgu.CV.OpticalFlowPCAFlow pcaFlow = new OpticalFlowPCAFlow())
            {
                pcaFlow.Calc(images[0], images[1], flow);
                foreach (Mat image in images)
                {
                    image.Dispose();
                }
            }
        }

        [Test]
        public void TestDISOpticalFlow()
        {
            Mat[] images = OpticalFlowImage();
            using (Mat flow = new Mat())
            using (Emgu.CV.DISOpticalFlow disFlow = new DISOpticalFlow())
            {
                disFlow.Calc(images[0], images[1], flow);
                foreach (Mat image in images)
                {
                    image.Dispose();
                }
            }
        }

        [Test]
        public void TestOpticalFlowFarneback()
        {
            Mat[] images = OpticalFlowImage();
            Mat flow = new Mat();
            CvInvoke.CalcOpticalFlowFarneback(images[0], images[1], flow, 0.5, 3, 5, 20, 7, 1.5, Emgu.CV.CvEnum.OpticalflowFarnebackFlag.Default);
        }

        [Test]
        public void TestOpticalFlowLK()
        {
            Mat[] images = OpticalFlowImage();

            PointF[] prevFeature = new PointF[] { new PointF(100f, 100f) };

            PointF[] currFeature;
            Byte[] status;
            float[] trackError;

            Stopwatch watch = Stopwatch.StartNew();

            CvInvoke.CalcOpticalFlowPyrLK(
               images[0], images[1], prevFeature, new Size(10, 10), 3, new MCvTermCriteria(10, 0.01),
               out currFeature, out status, out trackError);
            watch.Stop();
            EmguAssert.WriteLine(String.Format(
               "prev: ({0}, {1}); curr: ({2}, {3}); \r\nTime: {4} milliseconds",
               prevFeature[0].X, prevFeature[0].Y,
               currFeature[0].X, currFeature[0].Y,
               watch.ElapsedMilliseconds));
        }

        [Test]
        public void TestOpticalFlowDualTVL1()
        {
            Mat[] images = OpticalFlowImage();
            Mat result = new Mat();

            Stopwatch watch = Stopwatch.StartNew();
            DualTVL1OpticalFlow flow = new DualTVL1OpticalFlow();

            flow.Calc(images[0], images[1], result);

            watch.Stop();
            EmguAssert.WriteLine(String.Format(
               "Time: {0} milliseconds",
               watch.ElapsedMilliseconds));
        }

        [Test]
        public void TestCalcGlobalOrientation()
        {
            double right = GlobalOrientationOfMovingSquare(new Size(8, 0));
            double down = GlobalOrientationOfMovingSquare(new Size(0, 8));
            EmguAssert.IsTrue(Math.Min(right, 360 - right) < 30, String.Format("Expected about 0 degree, got {0}", right));
            EmguAssert.IsTrue(Math.Abs(down - 90) < 30, String.Format("Expected about 90 degree, got {0}", down));
        }

        private static double GlobalOrientationOfMovingSquare(Size step)
        {
            const double duration = 1.0;
            using (Mat mhi = new Mat(200, 200, DepthType.Cv32F, 1))
            using (Mat silhouette = new Mat(200, 200, DepthType.Cv8U, 1))
            using (Mat mask = new Mat())
            using (Mat orientation = new Mat())
            {
                mhi.SetTo(new MCvScalar());
                Rectangle square = new Rectangle(40, 40, 50, 50);
                double timestamp = 0;
                for (int i = 0; i < 8; i++)
                {
                    timestamp += 0.1;
                    silhouette.SetTo(new MCvScalar());
                    CvInvoke.Rectangle(silhouette, square, new MCvScalar(255), -1);
                    CvInvoke.UpdateMotionHistory(silhouette, mhi, timestamp, duration);
                    square.Offset(step.Width, step.Height);
                }
                CvInvoke.CalcMotionGradient(mhi, mask, orientation, 0.05, 0.5, 3);
                return CvInvoke.CalcGlobalOrientation(orientation, mask, mhi, timestamp, duration);
            }
        }
    }
}
