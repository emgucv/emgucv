//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Emgu.CV;
using Emgu.CV.Aruco;
using Emgu.CV.CvEnum;
using Emgu.CV.Features;
using Emgu.CV.Flann;
using Emgu.CV.Shape;
using Emgu.CV.Stitching;
using Emgu.CV.Text;
using Emgu.CV.Structure;
using Emgu.CV.Bioinspired;
using Emgu.CV.Dpm;
using Emgu.CV.ImgHash;
using Emgu.CV.Face;
using Emgu.CV.StructuredLight;
using Emgu.CV.Dnn;
using Emgu.CV.Cuda;
using Emgu.CV.Mcc;
using Emgu.CV.Models;
using Emgu.CV.Tiff;
using Emgu.CV.Util;
using Emgu.CV.VideoStab;
using Emgu.CV.XImgproc;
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
    public class AutoTestStereo
    {
        /*
        [Test]
        public void TestStereoGCCorrespondence()
        {
           Image<Gray, Byte> left = EmguAssert.LoadImage<Gray, byte>("scene_l.bmp");
           Image<Gray, Byte> right = EmguAssert.LoadImage<Gray, byte>("scene_r.bmp");
           Image<Gray, Int16> leftDisparity = new Image<Gray, Int16>(left.Size);
           Image<Gray, Int16> rightDisparity = new Image<Gray, Int16>(left.Size);

           StereoGC stereoSolver = new StereoGC(10, 5);
           Stopwatch watch = Stopwatch.StartNew();
           stereoSolver.FindStereoCorrespondence(left, right, leftDisparity, rightDisparity);
           watch.Stop();
           EmguAssert.WriteLine(String.Format("Time used: {0} milliseconds", watch.ElapsedMilliseconds));

           Matrix<double> q = new Matrix<double>(4, 4);
           q.SetIdentity();
           MCvPoint3D32f[] points = PointCollection.ReprojectImageTo3D(leftDisparity * (-16), q);

           float min = (float) 1.0e10, max = 0;
           foreach (MCvPoint3D32f p in points)
           {
              if (p.Z < min)
                 min = p.Z;
              else if (p.Z > max)
                 max = p.Z;
           }
           EmguAssert.WriteLine(String.Format("Min : {0}\r\nMax : {1}", min, max));

           //ImageViewer.Show(leftDisparity*(-16));
        }*/

        [Test]
        public void TestStereoBMCorrespondence()
        {
            //The right image is the left one shifted by a known disparity.
            const int disparity = 16;
            using (Mat left = new Mat(200, 320, DepthType.Cv8U, 1))
            using (Mat right = new Mat(left.Size, DepthType.Cv8U, 1))
            using (Mat result = new Mat())
            using (StereoBM bm = new StereoBM(64, 21))
            {
                CvInvoke.Randu(left, new MCvScalar(0), new MCvScalar(255));
                right.SetTo(new MCvScalar(0));
                using (Mat source = new Mat(left, new Rectangle(disparity, 0, left.Width - disparity, left.Height)))
                using (Mat target = new Mat(right, new Rectangle(0, 0, left.Width - disparity, left.Height)))
                    source.CopyTo(target);

                bm.Compute(left, right, result);

                EmguAssert.IsTrue(result.Depth == DepthType.Cv16S);
                //Disparities are fixed-point values with 4 fractional bits. Skip the border, which has no match.
                using (Mat center = new Mat(result, new Rectangle(120, 50, 100, 100)))
                {
                    MCvScalar mean = new MCvScalar();
                    MCvScalar stdDev = new MCvScalar();
                    CvInvoke.MeanStdDev(center, ref mean, ref stdDev);
                    EmguAssert.IsTrue(Math.Abs(mean.V0 / 16.0 - disparity) < 0.1);
                    EmguAssert.IsTrue(stdDev.V0 / 16.0 < 0.5);
                }
            }
        }

        //The right image is the left one shifted by the disparity
        private static void CreateStereoPair(Size size, int disparity, Mat left, Mat right)
        {
            byte[] values = new byte[size.Width * size.Height];
            new Random(12345).NextBytes(values);
            left.Create(size.Height, size.Width, DepthType.Cv8U, 1);
            left.SetTo(values);
            right.Create(size.Height, size.Width, DepthType.Cv8U, 1);
            right.SetTo(new MCvScalar(0));
            using (Mat source = new Mat(left, new Rectangle(disparity, 0, size.Width - disparity, size.Height)))
            using (Mat target = new Mat(right, new Rectangle(0, 0, size.Width - disparity, size.Height)))
                source.CopyTo(target);
        }

        private static double GetMeanDisparity(Mat disparity, Rectangle area)
        {
            using (Mat m = new Mat(disparity, area))
                return CvInvoke.Mean(m).V0 / 16;
        }

        [Test]
        public void TestStereoBMProperties()
        {
            using (StereoBM bm = new StereoBM(16, 15))
            {
                EmguAssert.AreEqual(16, bm.NumDisparities, "NumDisparities");
                EmguAssert.AreEqual(15, bm.BlockSize, "BlockSize");
                EmguAssert.AreEqual(Rectangle.Empty, bm.Roi1, "Roi1");

                bm.MinDisparity = 3;
                bm.NumDisparities = 48;
                bm.BlockSize = 11;
                bm.SpeckleWindowSize = 50;
                bm.SpeckleRange = 32;
                bm.Disp12MaxDiff = 2;
                bm.PreFilterType = StereoBM.PreFilter.NormalizedResponse;
                bm.PreFilterSize = 7;
                bm.PreFilterCap = 21;
                bm.TextureThreshold = 13;
                bm.UniquenessRatio = 17;
                bm.Roi1 = new Rectangle(1, 2, 30, 40);
                bm.Roi2 = new Rectangle(5, 6, 70, 80);

                EmguAssert.AreEqual(3, bm.MinDisparity, "MinDisparity");
                EmguAssert.AreEqual(48, bm.NumDisparities, "NumDisparities");
                EmguAssert.AreEqual(11, bm.BlockSize, "BlockSize");
                EmguAssert.AreEqual(50, bm.SpeckleWindowSize, "SpeckleWindowSize");
                EmguAssert.AreEqual(32, bm.SpeckleRange, "SpeckleRange");
                EmguAssert.AreEqual(2, bm.Disp12MaxDiff, "Disp12MaxDiff");
                EmguAssert.AreEqual(StereoBM.PreFilter.NormalizedResponse, bm.PreFilterType, "PreFilterType");
                EmguAssert.AreEqual(7, bm.PreFilterSize, "PreFilterSize");
                EmguAssert.AreEqual(21, bm.PreFilterCap, "PreFilterCap");
                EmguAssert.AreEqual(13, bm.TextureThreshold, "TextureThreshold");
                EmguAssert.AreEqual(17, bm.UniquenessRatio, "UniquenessRatio");
                EmguAssert.AreEqual(new Rectangle(1, 2, 30, 40), bm.Roi1, "Roi1");
                EmguAssert.AreEqual(new Rectangle(5, 6, 70, 80), bm.Roi2, "Roi2");
            }
        }

        [Test]
        public void TestStereoSGBMProperties()
        {
            using (StereoSGBM sgbm = new StereoSGBM(1, 32, 5, 100, 400, 2, 31, 10, 60, 3, StereoSGBM.Mode.HH))
            {
                EmguAssert.AreEqual(1, sgbm.MinDisparity, "MinDisparity");
                EmguAssert.AreEqual(32, sgbm.NumDisparities, "NumDisparities");
                EmguAssert.AreEqual(5, sgbm.BlockSize, "BlockSize");
                EmguAssert.AreEqual(100, sgbm.P1, "P1");
                EmguAssert.AreEqual(400, sgbm.P2, "P2");
                EmguAssert.AreEqual(2, sgbm.Disp12MaxDiff, "Disp12MaxDiff");
                EmguAssert.AreEqual(31, sgbm.PreFilterCap, "PreFilterCap");
                EmguAssert.AreEqual(10, sgbm.UniquenessRatio, "UniquenessRatio");
                EmguAssert.AreEqual(60, sgbm.SpeckleWindowSize, "SpeckleWindowSize");
                EmguAssert.AreEqual(3, sgbm.SpeckleRange, "SpeckleRange");
                EmguAssert.AreEqual(StereoSGBM.Mode.HH, sgbm.MatchingMode, "MatchingMode");

                sgbm.P1 = 50;
                sgbm.P2 = 200;
                sgbm.MatchingMode = StereoSGBM.Mode.HH4;
                EmguAssert.AreEqual(50, sgbm.P1, "P1");
                EmguAssert.AreEqual(200, sgbm.P2, "P2");
                EmguAssert.AreEqual(StereoSGBM.Mode.HH4, sgbm.MatchingMode, "MatchingMode");
            }
        }

        [Test]
        public void TestStereoPropertiesChangeResult()
        {
            //A disparity of 24 is outside of the range from 0 to 15, so the matchers can only find it after the range is changed
            const int disparity = 24;
            Rectangle center = new Rectangle(120, 50, 100, 100);
            using (Mat left = new Mat())
            using (Mat right = new Mat())
            using (Mat result = new Mat())
            using (StereoBM bm = new StereoBM(16, 15))
            using (StereoSGBM sgbm = new StereoSGBM(0, 16, 5))
            {
                CreateStereoPair(new Size(320, 200), disparity, left, right);

                bm.Compute(left, right, result);
                EmguAssert.IsTrue(GetMeanDisparity(result, center) < 16, "StereoBM should not find the disparity yet");
                bm.NumDisparities = 32;
                bm.Compute(left, right, result);
                EmguAssert.IsTrue(Math.Abs(GetMeanDisparity(result, center) - disparity) < 0.1, "StereoBM didn't find the disparity");

                //Only the pixels that are valid in both images get a disparity
                bm.Roi1 = new Rectangle(0, 0, 320, 90);
                bm.Roi2 = new Rectangle(0, 0, 320, 200);
                bm.Compute(left, right, result);
                Rectangle valid = CvInvoke.GetValidDisparityROI(bm.Roi1, bm.Roi2, bm.MinDisparity, bm.NumDisparities, bm.BlockSize);
                EmguAssert.AreEqual(new Rectangle(38, 7, 275, 76), valid, "Wrong valid area");
                EmguAssert.IsTrue(Math.Abs(GetMeanDisparity(result, new Rectangle(120, 20, 100, 60)) - disparity) < 0.1, "The valid area should not change");
                EmguAssert.AreEqual(-1.0, GetMeanDisparity(result, new Rectangle(0, valid.Bottom, 320, 200 - valid.Bottom)), "Pixels outside of the valid area should be invalid");

                bm.BlockSize = 4;
                Assert.Throws<CvException>(() => bm.Compute(left, right, result));

                sgbm.Compute(left, right, result);
                EmguAssert.IsTrue(GetMeanDisparity(result, center) < 16, "StereoSGBM should not find the disparity yet");
                sgbm.MinDisparity = 16;
                sgbm.Compute(left, right, result);
                EmguAssert.IsTrue(Math.Abs(GetMeanDisparity(result, center) - disparity) < 0.1, "StereoSGBM didn't find the disparity");
            }
        }

        [Test]
        public void TestGetValidDisparityROI()
        {
            Rectangle left = new Rectangle(10, 5, 300, 190);
            Rectangle right = new Rectangle(0, 8, 320, 180);
            EmguAssert.AreEqual(new Rectangle(73, 18, 227, 160), CvInvoke.GetValidDisparityROI(left, right, 0, 64, 21), "Wrong valid area");
            EmguAssert.AreEqual(Rectangle.Empty, CvInvoke.GetValidDisparityROI(left, right, 0, 320, 21), "There should be no valid area");
        }

        [Test]
        public void TestValidateDisparity([Values(DepthType.Cv16S, DepthType.Cv32S)] DepthType costType)
        {
            const int width = 64;
            short[] values = new short[width];
            for (int i = 0; i < width; i++)
                values[i] = -16;
            //The pixels 30 and 33 both match pixel 28 of the right image
            values[30] = 2 * 16;
            values[33] = 5 * 16;
            values[40] = 3 * 16;
            short[] expected = (short[])values.Clone();
            expected[33] = -16;

            using (Mat disparity = new Mat(1, width, DepthType.Cv16S, 1))
            using (Mat cost = new Mat(1, width, costType, 1))
            using (Mat costRight = new Mat(cost, new Rectangle(32, 0, 32, 1)))
            {
                cost.SetTo(new MCvScalar(5));
                costRight.SetTo(new MCvScalar(10));

                short[] result = new short[width];
                disparity.SetTo(values);
                CvInvoke.ValidateDisparity(disparity, cost, 0, 16, 3);
                disparity.CopyTo(result);
                EmguAssert.AreEqual(String.Join(",", values), String.Join(",", result), "A difference of 3 is allowed");

                CvInvoke.ValidateDisparity(disparity, cost, 0, 16);
                disparity.CopyTo(result);
                EmguAssert.AreEqual(String.Join(",", expected), String.Join(",", result), "Only the match with the higher cost should be removed");

                using (Mat wrongSize = new Mat(1, 32, costType, 1))
                using (Mat wrongType = new Mat(1, width, DepthType.Cv8U, 1))
                {
                    Assert.Throws<CvException>(() => CvInvoke.ValidateDisparity(disparity, wrongSize, 0, 16));
                    Assert.Throws<CvException>(() => CvInvoke.ValidateDisparity(disparity, wrongType, 0, 16));
                    Assert.Throws<CvException>(() => CvInvoke.ValidateDisparity(wrongType, cost, 0, 16));
                    Assert.Throws<CvException>(() => CvInvoke.ValidateDisparity(disparity, cost, 0, 0));
                }
            }
        }

        [Test]
        public void TestStereoSGBMCorrespondence()
        {
            Mat left = EmguAssert.LoadMat("aloeL.jpg", ImreadModes.Grayscale);
            Mat right = EmguAssert.LoadMat("aloeR.jpg", ImreadModes.Grayscale);
            Size size = left.Size;

            Mat leftDisparity = new Mat();
            Mat rightDisparity = new Mat();

            StereoSGBM bmLeft = new StereoSGBM(10, 64, 0, 0, 0, 0, 0, 0, 0, 0, StereoSGBM.Mode.SGBM);
            RightMatcher bmRight = new RightMatcher(bmLeft);
            DisparityWLSFilter wlsFilter = new DisparityWLSFilter(bmLeft);

            Stopwatch watch = Stopwatch.StartNew();
            bmLeft.Compute(left, right, leftDisparity);
            watch.Stop();
            EmguAssert.WriteLine(String.Format("Time used: {0} milliseconds", watch.ElapsedMilliseconds));

            bmRight.Compute(right, left, rightDisparity);

            Mat filteredDisparity = new Mat();
            wlsFilter.Filter(leftDisparity, left, filteredDisparity, rightDisparity, new Rectangle(), right);


            Mat q = new Mat(4, 4, DepthType.Cv64F, 1);
            q.SetTo( new double[]
            {
                1.0, 0.0, 0.0, 0.0,
                0.0, 1.0, 0.0, 0.0,
                0.0, 0.0, 1.0, 0.0,
                0.0, 0.0, 0.0, 1.0
            });
            //q.SetIdentity();
            Mat disparityScaled = leftDisparity * (-16);
            MCvPoint3D32f[] points = PointCollection.ReprojectImageTo3D(disparityScaled, q);

            float min = (float)1.0e10, max = 0;
            foreach (MCvPoint3D32f p in points)
            {
                if (p.Z < min)
                    min = p.Z;
                else if (p.Z > max)
                    max = p.Z;
            }
            EmguAssert.WriteLine(String.Format("Min : {0}\r\nMax : {1}", min, max));

        }

        [Test]
        public void TestEstimateAffine3D()
        {
            Random r = new Random();
            //Matrix<double> affine = new Matrix<double>(3, 4);
            Mat affine = new Mat(3, 4, DepthType.Cv64F, 1);
            double[] affineData = new double[3 * 4];
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 4; j++)
                {
                    affineData[i*4+j] = r.NextDouble() * 2 + 1;
                }
            affine.SetTo(affineData);

            MCvPoint3D32f[] srcPts = new MCvPoint3D32f[4];
            for (int i = 0; i < srcPts.Length; i++)
            {
                srcPts[i] = new MCvPoint3D32f((float)(r.NextDouble() + 1), (float)(r.NextDouble() + 1), (float)(r.NextDouble() + 5));
            }
            MCvPoint3D32f[] dstPts = new MCvPoint3D32f[srcPts.Length];

            GCHandle srcHandle = GCHandle.Alloc(srcPts, GCHandleType.Pinned);
            GCHandle dstHandle = GCHandle.Alloc(dstPts, GCHandleType.Pinned);
            using (Mat srcMat = new Mat(srcPts.Length, 1, DepthType.Cv32F, 3, srcHandle.AddrOfPinnedObject(), Marshal.SizeOf(typeof(MCvPoint3D32f))))
            using (Mat dstMat = new Mat(dstPts.Length, 1, DepthType.Cv32F, 3, dstHandle.AddrOfPinnedObject(), Marshal.SizeOf(typeof(MCvPoint3D32f))))
            {
                CvInvoke.Transform(srcMat, dstMat, affine);
            }
            srcHandle.Free();
            dstHandle.Free();

            byte[] inlier;
            Mat estimate;
            CvInvoke.EstimateAffine3D(srcPts, dstPts, out estimate, out inlier, 3, 0.99);
        }

        /*
#region Test code contributed by Daniel Bell, modified by Canming
        [Test]
        public void TestLevMarqSparse()
        {
           int N = 11;
           int pN = 20;
           MCvPoint3D64f[] points = new MCvPoint3D64f[pN];

           MCvPoint2D64f[][] imagePoints = new MCvPoint2D64f[N][];
           int[][] visibility = new int[N][];
           List<Matrix<double>> cameraMatrix = new List<Matrix<double>>();
           List<Matrix<double>> R = new List<Matrix<double>>();
           List<Matrix<double>> T = new List<Matrix<double>>();
           List<Matrix<double>> distcoeff = new List<Matrix<double>>();
           MCvTermCriteria termCrit = new MCvTermCriteria(30, 1.0e-12);

           Size cameraRes = new Size(640, 480);
           // ... (full body omitted)
           LevMarqSparse.BundleAdjust(points, imagePoints, visibility, cameraMatrix.ToArray(), R.ToArray(), T.ToArray(), distcoeff.ToArray(), termCrit);

        }
#endregion
        */

        /*
        [Test]
        public void TestOctTree()
        {
           MCvPoint3D32f[] pts = new MCvPoint3D32f[] 
           {
              new MCvPoint3D32f(1, 2, 3),
              new MCvPoint3D32f(2, 3, 4),
              new MCvPoint3D32f(4, 5, 6),
              new MCvPoint3D32f(2, 2, 2)
           };

           using (Octree tree = new Octree(pts, 10, 10))
           {
              MCvPoint3D32f[] p = tree.GetPointsWithinSphere(new MCvPoint3D32f(0, 0, 0), 5);
              int i = p.Length;
           }
        }

        [Test]
        public void TestIndex3D()
        {
            Random r = new Random();
            MCvPoint3D32f[] points = GetRandom(10000, 0, 100, r);

            MCvPoint3D32f[] searchPoints = GetRandom(10, 0, 100, r);

            double shortestDistance1 = double.MaxValue;
            for (int i = 0; i < points.Length; i++)
            {
                double dist = (searchPoints[0] - points[i]).Norm;
                if (dist < shortestDistance1)
                {
                    shortestDistance1 = dist;
                }
            }
            using (Flann.KdTreeIndexParams p = new KdTreeIndexParams())
            using (Flann.Index3D index3D = new Emgu.CV.Flann.Index3D(points, p))
            {

                double shortestDistance2;
                Index3D.Neighbor n = index3D.NearestNeighbor(searchPoints[0]);
                shortestDistance2 = Math.Sqrt(n.SquareDist);

                //The k-d tree search is approximate, so it may miss the closest point. The distance it returns
                //must still be the distance to the point it returns.
                double actualDistance = (searchPoints[0] - points[n.Index]).Norm;
                EmguAssert.IsTrue(Math.Abs(shortestDistance2 - actualDistance) <= 1.0e-3 * actualDistance);
                EmguAssert.IsTrue(shortestDistance1 <= actualDistance);

                var neighbors = index3D.RadiusSearch(searchPoints[0], 100, 10);
            }
        }

        private static MCvPoint3D32f[] GetRandom(int count, float min, float max, Random r = null)
        {
            if (r == null)
                r = new Random();

            MCvPoint3D32f[] features = new MCvPoint3D32f[count];
            for (int i = 0; i < features.Length; i++)
            {
                MCvPoint3D32f p = new MCvPoint3D32f();

                p.X = (float)(r.NextDouble() * (max - min)) + min;
                p.Y = (float)(r.NextDouble() * (max - min)) + min;
                p.Z = (float)(r.NextDouble() * (max - min)) + min;

                features[i] = p;
            }

            return features;
        }
        */
    }
}