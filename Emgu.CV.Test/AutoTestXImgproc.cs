//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------
using System;
using System.Drawing;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Util;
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
    public class AutoTestXImgproc
    {
        private const int ImgSize = 120;

        // A BGR image split into four differently-colored quadrants, giving edge/line/
        // segmentation algorithms clear boundaries to find without depending on bundled
        // sample images.
        private static Mat CreateColorImage()
        {
            Mat img = new Mat(new Size(ImgSize, ImgSize), DepthType.Cv8U, 3);
            img.SetTo(new MCvScalar(0, 0, 0));
            CvInvoke.Rectangle(img, new Rectangle(0, 0, ImgSize / 2, ImgSize / 2), new MCvScalar(0, 0, 255), -1);
            CvInvoke.Rectangle(img, new Rectangle(ImgSize / 2, 0, ImgSize / 2, ImgSize / 2), new MCvScalar(0, 255, 0), -1);
            CvInvoke.Rectangle(img, new Rectangle(0, ImgSize / 2, ImgSize / 2, ImgSize / 2), new MCvScalar(255, 0, 0), -1);
            CvInvoke.Rectangle(img, new Rectangle(ImgSize / 2, ImgSize / 2, ImgSize / 2, ImgSize / 2), new MCvScalar(255, 255, 255), -1);
            return img;
        }

        private static Mat CreateGrayImage()
        {
            using (Mat color = CreateColorImage())
            {
                Mat gray = new Mat();
                CvInvoke.CvtColor(color, gray, ColorConversion.Bgr2Gray);
                return gray;
            }
        }

        [Test]
        public void TestDTFilter()
        {
            using (Mat guide = CreateColorImage())
            using (Mat dst = new Mat())
            using (DTFilter filter = new DTFilter(guide, 10.0, 20.0))
            {
                filter.Filter(guide, dst);
                EmguAssert.IsTrue(!dst.IsEmpty, "DTFilter output should not be empty");
                EmguAssert.AreEqual(guide.Size, dst.Size);
            }
        }

        [Test]
        public void TestEdgeDrawing()
        {
            using (Mat gray = CreateGrayImage())
            using (EdgeDrawing ed = new EdgeDrawing())
            {
                ed.DetectEdges(gray);

                using (Mat edgeImage = new Mat())
                {
                    ed.GetEdgeImage(edgeImage);
                    EmguAssert.IsTrue(!edgeImage.IsEmpty, "EdgeDrawing edge image should not be empty");
                    EmguAssert.IsTrue(CvInvoke.CountNonZero(edgeImage) > 0, "EdgeDrawing should detect at least some edges");
                }

                using (Mat gradientImage = new Mat())
                {
                    ed.GetGradientImage(gradientImage);
                    EmguAssert.IsTrue(!gradientImage.IsEmpty, "EdgeDrawing gradient image should not be empty");
                }

                using (Mat lines = new Mat())
                {
                    ed.DetectLines(lines);
                    EmguAssert.IsTrue(lines.Rows > 0, "EdgeDrawing should detect at least one line");
                }

                using (Mat ellipses = new Mat())
                {
                    // Just exercise the call path; the synthetic rectangles need not contain ellipses.
                    ed.DetectEllipses(ellipses);
                }
            }
        }

        [Test]
        public void TestFastLineDetector()
        {
            using (Mat gray = new Mat(new Size(ImgSize, ImgSize), DepthType.Cv8U, 1))
            {
                gray.SetTo(new MCvScalar(0));
                CvInvoke.Line(gray, new Point(5, 5), new Point(ImgSize - 5, ImgSize - 5), new MCvScalar(255), 2);

                using (FastLineDetector fld = new FastLineDetector())
                {
                    LineSegment2DF[] lines = fld.Detect(gray);
                    EmguAssert.IsTrue(lines.Length > 0, "FastLineDetector should detect at least one line segment");

                    using (Mat display = new Mat(gray.Size, DepthType.Cv8U, 3))
                    {
                        display.SetTo(new MCvScalar(0, 0, 0));
                        fld.DrawSegments(display, lines);
                        EmguAssert.IsTrue(CvInvoke.CountNonZero(gray) > 0, "sanity: source line should be drawn");
                    }
                }
            }
        }

        [Test]
        public void TestGraphSegmentation()
        {
            using (Mat color = CreateColorImage())
            using (Mat dst = new Mat())
            using (GraphSegmentation gs = new GraphSegmentation())
            {
                gs.ProcessImage(color, dst);
                EmguAssert.IsTrue(!dst.IsEmpty, "GraphSegmentation output should not be empty");
                EmguAssert.AreEqual(color.Size, dst.Size);
            }
        }

        [Test]
        public void TestRidgeDetectionFilter()
        {
            using (Mat gray = CreateGrayImage())
            using (Mat output = new Mat())
            using (RidgeDetectionFilter filter = new RidgeDetectionFilter())
            {
                filter.GetRidgeFilteredImage(gray, output);
                EmguAssert.IsTrue(!output.IsEmpty, "RidgeDetectionFilter output should not be empty");
                EmguAssert.AreEqual(gray.Size, output.Size);
            }
        }

        [Test]
        public void TestScanSegment()
        {
            using (Mat color = CreateColorImage())
            using (Mat lab = new Mat())
            {
                CvInvoke.CvtColor(color, lab, ColorConversion.Bgr2Lab);

                using (ScanSegment scanSegment = new ScanSegment(ImgSize, ImgSize, 10))
                {
                    scanSegment.Iterate(lab);

                    using (Mat labels = new Mat())
                    {
                        scanSegment.GetLabels(labels);
                        EmguAssert.IsTrue(!labels.IsEmpty, "ScanSegment labels should not be empty");
                    }

                    using (Mat mask = new Mat())
                    {
                        scanSegment.GetLabelContourMask(mask);
                        EmguAssert.IsTrue(!mask.IsEmpty, "ScanSegment contour mask should not be empty");
                    }
                }
            }
        }

        [Test]
        public void TestSuperpixelLSC()
        {
            using (Mat color = CreateColorImage())
            using (SuperpixelLSC lsc = new SuperpixelLSC(color, 20, 0.075f))
            {
                lsc.Iterate(4);
                lsc.EnforceLabelConnectivity();

                EmguAssert.IsTrue(lsc.NumberOfSuperpixels > 0, "SuperpixelLSC should produce at least one superpixel");

                using (Mat labels = new Mat())
                {
                    lsc.GetLabels(labels);
                    EmguAssert.IsTrue(!labels.IsEmpty, "SuperpixelLSC labels should not be empty");
                }

                using (Mat mask = new Mat())
                {
                    lsc.GetLabelContourMask(mask);
                    EmguAssert.IsTrue(!mask.IsEmpty, "SuperpixelLSC contour mask should not be empty");
                }
            }
        }

        [Test]
        public void TestSuperpixelSEEDS()
        {
            using (Mat color = CreateColorImage())
            using (SupperpixelSEEDS seeds = new SupperpixelSEEDS(ImgSize, ImgSize, 3, 100, 4, 2, 5, false))
            {
                seeds.Iterate(color, 4);

                EmguAssert.IsTrue(seeds.NumberOfSuperpixels > 0, "SuperpixelSEEDS should produce at least one superpixel");

                using (Mat labels = new Mat())
                {
                    seeds.GetLabels(labels);
                    EmguAssert.IsTrue(!labels.IsEmpty, "SuperpixelSEEDS labels should not be empty");
                }

                using (Mat mask = new Mat())
                {
                    seeds.GetLabelContourMask(mask);
                    EmguAssert.IsTrue(!mask.IsEmpty, "SuperpixelSEEDS contour mask should not be empty");
                }
            }
        }

        [Test]
        public void TestSuperpixelSLIC()
        {
            using (Mat color = CreateColorImage())
            using (SupperpixelSLIC slic = new SupperpixelSLIC(color, SupperpixelSLIC.Algorithm.SLIC, 20, 10f))
            {
                slic.Iterate(4);
                slic.EnforceLabelConnectivity();

                EmguAssert.IsTrue(slic.NumberOfSuperpixels > 0, "SuperpixelSLIC should produce at least one superpixel");

                using (Mat labels = new Mat())
                {
                    slic.GetLabels(labels);
                    EmguAssert.IsTrue(!labels.IsEmpty, "SuperpixelSLIC labels should not be empty");
                }

                using (Mat mask = new Mat())
                {
                    slic.GetLabelContourMask(mask);
                    EmguAssert.IsTrue(!mask.IsEmpty, "SuperpixelSLIC contour mask should not be empty");
                }
            }
        }

        [Test]
        public void TestDisparityWLSFilter()
        {
            Size stereoSize = new Size(160, 120);
            using (Mat left = new Mat(stereoSize, DepthType.Cv8U, 1))
            using (Mat right = new Mat(stereoSize, DepthType.Cv8U, 1))
            {
                CvInvoke.Randu(left, new MCvScalar(0), new MCvScalar(255));

                using (Mat warpMat = new Mat(2, 3, DepthType.Cv64F, 1))
                {
                    double[] warpData = new double[] { 1, 0, 8, 0, 1, 0 };
                    System.Runtime.InteropServices.Marshal.Copy(warpData, 0, warpMat.DataPointer, warpData.Length);
                    CvInvoke.WarpAffine(left, right, warpMat, stereoSize, Inter.Nearest, Warp.Default, BorderType.Replicate);
                }

                using (StereoBM matcher = new StereoBM(16, 15))
                using (Mat disparity = new Mat())
                {
                    matcher.Compute(left, right, disparity);

                    // DisparityWLSFilter's matcher-based constructor enables confidence-based
                    // filtering, which requires the right view's disparity map (as CV_32F) too.
                    using (RightMatcher rightMatcher = new RightMatcher(matcher))
                    using (Mat disparityRight = new Mat())
                    using (Mat disparityRight32F = new Mat())
                    {
                        rightMatcher.Compute(right, left, disparityRight);
                        disparityRight.ConvertTo(disparityRight32F, DepthType.Cv32F);

                        using (DisparityWLSFilter wls = new DisparityWLSFilter(matcher))
                        using (Mat filtered = new Mat())
                        {
                            EmguAssert.IsTrue(wls.AlgorithmPtr != IntPtr.Zero, "DisparityWLSFilter.AlgorithmPtr should not be null");

                            wls.Filter(disparity, left, filtered, disparityRight32F);
                            EmguAssert.IsTrue(!filtered.IsEmpty, "DisparityWLSFilter output should not be empty");
                            EmguAssert.AreEqual(left.Size, filtered.Size);
                        }
                    }
                }
            }
        }

        [Test]
        public void TestEdgeBoxes()
        {
            using (Mat gray = CreateGrayImage())
            using (Mat edgeMapByte = new Mat())
            using (Mat edgeMap = new Mat())
            using (Mat dx = new Mat())
            using (Mat dy = new Mat())
            using (Mat magnitude = new Mat())
            using (Mat orientationMap = new Mat())
            {
                CvInvoke.Canny(gray, edgeMapByte, 50, 150);
                edgeMapByte.ConvertTo(edgeMap, DepthType.Cv32F, 1.0 / 255);

                CvInvoke.Sobel(gray, dx, DepthType.Cv32F, 1, 0);
                CvInvoke.Sobel(gray, dy, DepthType.Cv32F, 0, 1);
                CvInvoke.CartToPolar(dx, dy, magnitude, orientationMap, false);

                using (EdgeBoxes edgeBoxes = new EdgeBoxes(minBoxArea: 50f))
                {
                    EmguAssert.IsTrue(edgeBoxes.AlgorithmPtr != IntPtr.Zero, "EdgeBoxes.AlgorithmPtr should not be null");

                    // A quadrant-colored synthetic image may or may not yield qualifying proposals;
                    // exercising the call path without throwing is the meaningful assertion here.
                    Rectangle[] boxes = edgeBoxes.GetBoundingBoxes(edgeMap, orientationMap);
                    EmguAssert.IsTrue(boxes != null, "GetBoundingBoxes should return a non-null array");
                }
            }
        }

        private static Mat CreateContour(int count, double radiusX, double radiusY, double angle, double scale, double dx, double dy, int start)
        {
            float[] data = new float[count * 2];
            for (int i = 0; i < count; i++)
            {
                double t = 2 * Math.PI * (i + start) / count;
                double r = 1 + 0.3 * Math.Cos(3 * t) + 0.1 * Math.Sin(t);
                double x = radiusX * r * Math.Cos(t), y = radiusY * r * Math.Sin(t);
                data[2 * i] = (float)(scale * (x * Math.Cos(angle) - y * Math.Sin(angle)) + dx);
                data[2 * i + 1] = (float)(scale * (x * Math.Sin(angle) + y * Math.Cos(angle)) + dy);
            }
            Mat m = new Mat(count, 1, DepthType.Cv32F, 2);
            m.SetTo(data);
            return m;
        }

        [Test]
        public void TestContourFitting()
        {
            using (Mat src = CreateContour(256, 50, 30, 0, 1, 100, 100, 0))
            using (Mat dst = CreateContour(256, 50, 30, 0.4, 1.5, 120, 90, 40))
            using (ContourFitting fitting = new ContourFitting(256, 16))
            using (Mat t = new Mat())
            using (Mat moved = new Mat())
            using (Mat fdSrc = new Mat())
            using (Mat fdDst = new Mat())
            using (Mat resampled = new Mat())
            {
                EmguAssert.AreEqual(256, fitting.CtrSize);
                EmguAssert.AreEqual(16, fitting.FDSize);

                double distance = fitting.EstimateTransformation(src, dst, t);
                double[] v = (double[])t.GetData(false);
                Assert.That(distance, Is.LessThan(0.2));
                Assert.That(v[1], Is.EqualTo(0.4).Within(0.02));
                Assert.That(v[2], Is.EqualTo(1.5).Within(0.02));

                // The transformed contour must be the second contour, point by point
                CvInvoke.CheckError();
                XImgprocInvoke.TransformFD(src, t, moved, false);
                EmguAssert.AreEqual(256, (int)moved.Total);
                XImgprocInvoke.ContourSampling(dst, resampled, 256);
                using (Mat moved32F = new Mat())
                {
                    moved.ConvertTo(moved32F, DepthType.Cv32F);
                    using (Mat movedColumn = moved32F.Reshape(2, 256))
                        Assert.That(CvInvoke.Norm(movedColumn, resampled, NormType.L2) / 16, Is.LessThan(1.0));
                }

                // The same with descriptors, where the contours are one row
                using (Mat srcRow = src.Reshape(2, 1))
                using (Mat fdCopy = new Mat())
                {
                    XImgprocInvoke.FourierDescriptor(srcRow, fdSrc, 256);
                    XImgprocInvoke.FourierDescriptor(dst, fdDst, 256);
                    EmguAssert.AreEqual(new Size(1, 256), fdSrc.Size);
                    distance = fitting.EstimateTransformation(fdSrc, fdDst, t, true);
                    v = (double[])t.GetData(false);
                    Assert.That(distance, Is.LessThan(0.2));
                    Assert.That(v[1], Is.EqualTo(0.4).Within(0.02));
                    fdSrc.ConvertTo(fdCopy, DepthType.Cv64F);
                    using (Mat original = fdCopy.Clone())
                    {
                        XImgprocInvoke.TransformFD(fdCopy, t, moved);
                        EmguAssert.AreEqual(0.0, CvInvoke.Norm(original, fdCopy, NormType.L2));
                    }
                }

                XImgprocInvoke.FourierDescriptor(src, fdSrc, 256, 10);
                EmguAssert.AreEqual(new Size(1, 10), fdSrc.Size);
                Assert.Throws<CvException>(() => XImgprocInvoke.FourierDescriptor(src, fdSrc, 256, 9));
                Assert.Throws<CvException>(() => fitting.EstimateTransformation(fdSrc, fdSrc, t, true));
                using (Mat empty = new Mat())
                {
                    Assert.Throws<CvException>(() => fitting.EstimateTransformation(empty, dst, t));
                    Assert.Throws<CvException>(() => XImgprocInvoke.TransformFD(empty, t, moved));
                }
                fitting.FDSize = 200;
                Assert.Throws<CvException>(() => fitting.EstimateTransformation(src, dst, t));
            }
        }

        [Test]
        public void TestFastHoughTransform()
        {
            Size size = new Size(80, 60);
            using (Mat image = new Mat(size, DepthType.Cv8U, 1))
            using (Mat hough = new Mat())
            {
                image.SetTo(new MCvScalar(0));
                CvInvoke.Line(image, new Point(10, 0), new Point(50, 59), new MCvScalar(255), 1);
                foreach (HoughDeskew deskew in new HoughDeskew[] { HoughDeskew.Raw, HoughDeskew.Deskew })
                {
                    XImgprocInvoke.FastHoughTransform(image, hough, DepthType.Cv32S, makeSkew: deskew);
                    EmguAssert.AreEqual(new Size(size.Width + size.Height, 2 * (size.Width + size.Height) - 3), hough.Size);

                    double min = 0, max = 0;
                    Point minLoc = new Point(), maxLoc = new Point();
                    using (Mat hough32F = new Mat())
                    {
                        hough.ConvertTo(hough32F, DepthType.Cv32F);
                        CvInvoke.MinMaxLoc(hough32F, ref min, ref max, ref minLoc, ref maxLoc);
                    }
                    Assert.That(max, Is.GreaterThan(255 * 30));
                    LineSegment2D line = XImgprocInvoke.HoughPoint2Line(maxLoc, size, makeSkew: deskew);
                    Point top = line.P1.Y < line.P2.Y ? line.P1 : line.P2;
                    Point bottom = line.P1.Y < line.P2.Y ? line.P2 : line.P1;
                    Assert.That(top.X, Is.EqualTo(10).Within(2));
                    Assert.That(bottom.X, Is.EqualTo(50).Within(2));
                }

                foreach (HoughAngleRange range in new HoughAngleRange[] { HoughAngleRange.From0To45, HoughAngleRange.From45To90, HoughAngleRange.From90To135, HoughAngleRange.From315To0 })
                    XImgprocInvoke.FastHoughTransform(image, hough, DepthType.Cv32F, range, HoughOperation.Max);
                Assert.Throws<CvException>(() => XImgprocInvoke.FastHoughTransform(image, hough, DepthType.Cv32F, (HoughAngleRange)20));
                Assert.Throws<CvException>(() => XImgprocInvoke.HoughPoint2Line(new Point(-1, 0), size));
                Assert.Throws<CvException>(() => XImgprocInvoke.HoughPoint2Line(new Point(0, 1000), size));
                Assert.Throws<CvException>(() => XImgprocInvoke.HoughPoint2Line(new Point(0, 0), Size.Empty));
            }
        }

        [Test]
        public void TestFindEllipses()
        {
            using (Mat image = new Mat(300, 400, DepthType.Cv8U, 1))
            using (Mat ellipses = new Mat())
            {
                image.SetTo(new MCvScalar(0));
                XImgprocInvoke.FindEllipses(image, ellipses);
                EmguAssert.IsTrue(ellipses.IsEmpty, "There is no ellipse in the image");

                CvInvoke.Ellipse(image, new Point(200, 150), new Size(100, 60), 0, 0, 360, new MCvScalar(255), 2);
                XImgprocInvoke.FindEllipses(image, ellipses);
                EmguAssert.IsTrue(!ellipses.IsEmpty, "The ellipse was not found");
                EmguAssert.AreEqual(6, ellipses.NumberOfChannels);
                float[] v = new float[(int)ellipses.Total * 6];
                ellipses.CopyTo(v);
                Assert.That(v[0], Is.EqualTo(200).Within(3));
                Assert.That(v[1], Is.EqualTo(150).Within(3));
                Assert.That(Math.Max(v[2], v[3]), Is.EqualTo(100).Within(4));
                Assert.That(Math.Min(v[2], v[3]), Is.EqualTo(60).Within(4));
            }
        }

        [Test]
        public void TestQuaternionImage()
        {
            using (Mat image = new Mat(40, 40, DepthType.Cv8U, 3))
            using (Mat q = new Mat())
            using (Mat conj = new Mat())
            using (Mat unit = new Mat())
            using (Mat product = new Mat())
            using (Mat spectrum = new Mat())
            using (Mat back = new Mat())
            {
                CvInvoke.Randu(image, new MCvScalar(1, 1, 1), new MCvScalar(255, 255, 255));
                XImgprocInvoke.CreateQuaternionImage(image, q);
                EmguAssert.AreEqual(4, q.NumberOfChannels);
                EmguAssert.AreEqual(DepthType.Cv64F, q.Depth);

                // A unit quaternion times its conjugate is 1
                XImgprocInvoke.Qunitary(q, unit);
                XImgprocInvoke.Qconj(unit, conj);
                XImgprocInvoke.Qmultiply(unit, conj, product);
                MCvScalar mean = CvInvoke.Mean(product);
                Assert.That(mean.V0, Is.EqualTo(1).Within(1e-9));
                Assert.That(Math.Abs(mean.V1) + Math.Abs(mean.V2) + Math.Abs(mean.V3), Is.LessThan(1e-9));

                XImgprocInvoke.Qdft(q, spectrum, DxtType.Forward, true);
                XImgprocInvoke.Qdft(spectrum, back, DxtType.Inverse, true);
                Assert.That(CvInvoke.Norm(q, back, NormType.L2), Is.LessThan(1e-6));
                Assert.Throws<CvException>(() => XImgprocInvoke.Qdft(image, spectrum, DxtType.Forward, true));

                using (Mat large = new Mat(120, 160, DepthType.Cv8U, 3))
                using (Mat result = new Mat())
                {
                    CvInvoke.Randu(large, new MCvScalar(0, 0, 0), new MCvScalar(255, 255, 255));
                    Rectangle area = new Rectangle(60, 30, 40, 40);
                    using (Mat roi = new Mat(large, area))
                        image.CopyTo(roi);
                    XImgprocInvoke.ColorMatchTemplate(large, image, result);
                    double min = 0, max = 0;
                    Point minLoc = new Point(), maxLoc = new Point();
                    CvInvoke.MinMaxLoc(result, ref min, ref max, ref minLoc, ref maxLoc);
                    EmguAssert.AreEqual(area.Location, new Point(result.Width - maxLoc.X, result.Height - maxLoc.Y));
                }
            }
        }

        [Test]
        public void TestPeiLinNormalization()
        {
            using (Mat image = new Mat(200, 200, DepthType.Cv8U, 1))
            using (Mat t = new Mat())
            using (Mat normalized = new Mat())
            {
                image.SetTo(new MCvScalar(0));
                CvInvoke.Ellipse(image, new Point(70, 120), new Size(50, 20), 30, 0, 300, new MCvScalar(255), -1);
                XImgprocInvoke.PeiLinNormalization(image, t);
                EmguAssert.AreEqual(new Size(3, 2), t.Size);

                // The center of the normalized shape is the center of the image
                CvInvoke.WarpAffine(image, normalized, t, image.Size);
                using (Moments moments = CvInvoke.Moments(normalized))
                {
                    Assert.That(moments.M10 / moments.M00, Is.EqualTo(100).Within(1));
                    Assert.That(moments.M01 / moments.M00, Is.EqualTo(100).Within(1));
                }
            }
        }

        private static void CreateNoisyStep(Mat clean, Mat noisy)
        {
            clean.SetTo(new MCvScalar(60, 60, 60));
            using (Mat half = new Mat(clean, new Rectangle(clean.Width / 2, 0, clean.Width / 2, clean.Height)))
                half.SetTo(new MCvScalar(180, 180, 180));
            using (Mat noise = new Mat(clean.Size, DepthType.Cv8U, clean.NumberOfChannels))
            {
                CvInvoke.Randu(noise, new MCvScalar(0, 0, 0), new MCvScalar(21, 21, 21));
                CvInvoke.AddWeighted(clean, 1, noise, 1, -10, noisy);
            }
        }

        [Test]
        public void TestEdgeAwareFilters()
        {
            using (Mat clean = new Mat(64, 96, DepthType.Cv8U, 3))
            using (Mat noisy = new Mat())
            using (Mat result = new Mat())
            using (Mat expected = new Mat())
            {
                CreateNoisyStep(clean, noisy);
                double noise = CvInvoke.Norm(clean, noisy, NormType.L2);

                using (GuidedFilter filter = new GuidedFilter(clean, 4, 100))
                {
                    filter.Filter(noisy, result);
                    Assert.That(CvInvoke.Norm(clean, result, NormType.L2), Is.LessThan(noise / 2));
                    XImgprocInvoke.GuidedFilter(clean, noisy, expected, 4, 100);
                    EmguAssert.AreEqual(0.0, CvInvoke.Norm(expected, result, NormType.L2));
                    XImgprocInvoke.GuidedFilter(clean, noisy, expected, 4, 100, DepthType.Default, 0.5);
                    Assert.That(CvInvoke.Norm(clean, expected, NormType.L2), Is.LessThan(noise));
                    using (Mat wrongSize = new Mat(10, 10, DepthType.Cv8U, 3))
                        Assert.Throws<CvException>(() => filter.Filter(wrongSize, result));
                }

                using (FastGlobalSmootherFilter filter = new FastGlobalSmootherFilter(clean, 100, 5))
                {
                    filter.Filter(noisy, result);
                    Assert.That(CvInvoke.Norm(clean, result, NormType.L2), Is.LessThan(noise / 2));
                    XImgprocInvoke.FastGlobalSmootherFilter(clean, noisy, expected, 100, 5);
                    EmguAssert.AreEqual(0.0, CvInvoke.Norm(expected, result, NormType.L2));
                }

                using (AdaptiveManifoldFilter filter = new AdaptiveManifoldFilter(8, 0.2))
                {
                    EmguAssert.AreEqual(8.0, filter.SigmaS);
                    EmguAssert.AreEqual(0.2, filter.SigmaR);
                    filter.UseRNG = false;
                    filter.PCAIterations = 2;
                    filter.AdjustOutliers = true;
                    EmguAssert.IsTrue(!filter.UseRNG && filter.AdjustOutliers && filter.PCAIterations == 2, "The parameters were not set");
                    filter.Filter(noisy, result);
                    Assert.That(CvInvoke.Norm(clean, result, NormType.L2), Is.LessThan(noise));
                    filter.Filter(noisy, result, clean);
                    Assert.That(CvInvoke.Norm(clean, result, NormType.L2), Is.LessThan(noise));
                    filter.CollectGarbage();
                    filter.TreeHeight = 2;
                    filter.Filter(noisy, result);
                    filter.SigmaR = 2;
                    Assert.Throws<CvException>(() => filter.Filter(noisy, result));
                }

                XImgprocInvoke.EdgePreservingFilter(noisy, result, 5, 30);
                using (Mat noisyPart = new Mat(noisy, new Rectangle(8, 8, 24, 40)))
                using (Mat resultPart = new Mat(result, new Rectangle(8, 8, 24, 40)))
                using (Mat cleanPart = new Mat(clean, new Rectangle(8, 8, 24, 40)))
                    Assert.That(CvInvoke.Norm(cleanPart, resultPart, NormType.L2), Is.LessThan(CvInvoke.Norm(cleanPart, noisyPart, NormType.L2)));
            }
        }

        [Test]
        public void TestFastBilateralSolverFilter()
        {
            using (Mat clean = new Mat(64, 96, DepthType.Cv8U, 3))
            using (Mat noisy = new Mat())
            using (Mat confidence = new Mat(64, 96, DepthType.Cv8U, 1))
            using (Mat result = new Mat())
            using (Mat expected = new Mat())
            {
                CreateNoisyStep(clean, noisy);
                confidence.SetTo(new MCvScalar(255));
                try
                {
                    XImgprocInvoke.FastBilateralSolverFilter(clean, noisy, confidence, expected);
                }
                catch (CvException e) when (e.ErrorMessage.Contains("EIGEN"))
                {
                    Assert.Ignore("Open CV was built without Eigen");
                }
                Assert.That(CvInvoke.Norm(clean, expected, NormType.L2), Is.LessThan(CvInvoke.Norm(clean, noisy, NormType.L2)));
                using (FastBilateralSolverFilter filter = new FastBilateralSolverFilter(clean, 8, 8, 8))
                {
                    filter.Filter(noisy, confidence, result);
                    Assert.That(CvInvoke.Norm(result, expected, NormType.L2), Is.LessThan(1));
                }
                Assert.Throws<CvException>(() => XImgprocInvoke.FastBilateralSolverFilter(clean, noisy, confidence, expected, 0));
            }
        }

        [Test]
        public void TestNiBlackThreshold()
        {
            using (Mat image = new Mat(60, 60, DepthType.Cv8U, 1))
            using (Mat binary = new Mat())
            using (Mat inverse = new Mat())
            using (Mat old = new Mat())
            {
                CvInvoke.Randu(image, new MCvScalar(0), new MCvScalar(255));
                foreach (LocalBinarizationMethods method in new LocalBinarizationMethods[] { LocalBinarizationMethods.Niblack, LocalBinarizationMethods.Sauvola, LocalBinarizationMethods.Wolf, LocalBinarizationMethods.NICK })
                {
                    XImgprocInvoke.NiBlackThreshold(image, binary, 255, ThresholdType.Binary, 11, 0.2, method);
                    XImgprocInvoke.NiBlackThreshold(image, inverse, 255, ThresholdType.BinaryInv, 11, 0.2, method);
                    XImgprocInvoke.NiBlackThreshold(image, old, 255, method, 11, 0.2);
                    EmguAssert.AreEqual(0.0, CvInvoke.Norm(binary, old, NormType.L2));
                    EmguAssert.AreEqual(3600, CvInvoke.CountNonZero(binary) + CvInvoke.CountNonZero(inverse));
                }
            }
        }

        private static void CreateMatches(int count, Size size, out PointF[] from, out PointF[] to)
        {
            Random random = new Random(1);
            from = new PointF[count];
            to = new PointF[count];
            for (int i = 0; i < count; i++)
            {
                from[i] = new PointF(random.Next(size.Width), random.Next(size.Height));
                to[i] = new PointF(from[i].X + 3 + 0.02f * from[i].X, from[i].Y - 2 + 0.01f * from[i].Y);
            }
        }

        [Test]
        public void TestSparseMatchInterpolators()
        {
            Size size = new Size(120, 90);
            using (Mat image = new Mat(size, DepthType.Cv8U, 3))
            using (Mat gray = new Mat())
            using (Mat flow = new Mat())
            using (Mat cost = new Mat(size, DepthType.Cv32F, 1))
            using (EdgeAwareInterpolator eai = new EdgeAwareInterpolator())
            using (RICInterpolator ric = new RICInterpolator())
            {
                CvInvoke.Randu(image, new MCvScalar(0, 0, 0), new MCvScalar(255, 255, 255));
                CvInvoke.GaussianBlur(image, image, new Size(7, 7), 2);
                CvInvoke.CvtColor(image, gray, ColorConversion.Bgr2Gray);
                EmguAssert.AreEqual(128, eai.K);
                EmguAssert.AreEqual(32, ric.K);
                EmguAssert.AreEqual(150, ric.SuperpixelNNCnt);

                // OpenCV reads out of bounds if there are fewer matches than K. The same matches twice are fewer, too.
                foreach (int count in new int[] { 300, 40, 5 })
                {
                    PointF[] from, to;
                    CreateMatches(count, size, out from, out to);
                    using (VectorOfPointF vFrom = new VectorOfPointF(from))
                    using (VectorOfPointF vTo = new VectorOfPointF(to))
                    {
                        vFrom.Push(from);
                        vTo.Push(to);
                        foreach (Mat m in new Mat[] { image, gray })
                        {
                            eai.Interpolate(m, vFrom, vTo, flow);
                            CheckFlow(flow, size);
                            ric.Interpolate(m, vFrom, null, vTo, flow);
                            CheckFlow(flow, size);
                        }
                    }
                }
                EmguAssert.AreEqual(128, eai.K);
                EmguAssert.AreEqual(32, ric.K);
                EmguAssert.AreEqual(150, ric.SuperpixelNNCnt);

                cost.SetTo(new MCvScalar(1));
                PointF[] f, t;
                CreateMatches(200, size, out f, out t);
                using (VectorOfPointF vf = new VectorOfPointF(f))
                using (VectorOfPointF vt = new VectorOfPointF(t))
                {
                    eai.SetCostMap(cost);
                    eai.Interpolate(image, vf, vt, flow);
                    CheckFlow(flow, size);
                    ric.SetCostMap(cost);
                    ric.Interpolate(image, vf, null, vt, flow);
                    CheckFlow(flow, size);
                    ric.UseVariationalRefinement = true;
                    Assert.Throws<CvException>(() => ric.Interpolate(image, vf, null, vt, flow));
                    ric.Interpolate(image, vf, image, vt, flow);
                    EmguAssert.AreEqual(size, flow.Size);
                    ric.UseVariationalRefinement = false;

                    Assert.Throws<CvException>(() => eai.SetCostMap(image));

                    // A cost map with the wrong size is an error, and must not be used for the next call
                    using (Mat wrongSize = new Mat(10, 10, DepthType.Cv32F, 1))
                    {
                        wrongSize.SetTo(new MCvScalar(1));
                        eai.SetCostMap(wrongSize);
                        Assert.Throws<CvException>(() => eai.Interpolate(image, vf, vt, flow));
                        eai.Interpolate(image, vf, vt, flow);
                        CheckFlow(flow, size);
                        ric.SetCostMap(wrongSize);
                        Assert.Throws<CvException>(() => ric.Interpolate(image, vf, null, vt, flow));
                        ric.Interpolate(image, vf, null, vt, flow);
                        CheckFlow(flow, size);
                    }

                    using (VectorOfPointF outside = new VectorOfPointF(new PointF[] { new PointF(-5, 3), new PointF(4, 4), new PointF(50, 7), new PointF(9, 70) }))
                    using (VectorOfPointF two = new VectorOfPointF(new PointF[] { new PointF(5, 3), new PointF(4, 4) }))
                    {
                        Assert.Throws<CvException>(() => eai.Interpolate(image, outside, outside, flow));
                        Assert.Throws<CvException>(() => ric.Interpolate(image, outside, null, outside, flow));
                        Assert.Throws<CvException>(() => eai.Interpolate(image, two, two, flow));
                        Assert.Throws<CvException>(() => eai.Interpolate(image, vf, two, flow));
                    }
                }
            }
        }

        private static void CheckFlow(Mat flow, Size size)
        {
            EmguAssert.AreEqual(size, flow.Size);
            EmguAssert.AreEqual(2, flow.NumberOfChannels);
            float[] v = new float[size.Width * size.Height * 2];
            flow.CopyTo(v);
            double error = 0;
            for (int y = 0; y < size.Height; y++)
            {
                for (int x = 0; x < size.Width; x++)
                {
                    int i = 2 * (y * size.Width + x);
                    error += Math.Abs(v[i] - (3 + 0.02 * x)) + Math.Abs(v[i + 1] - (-2 + 0.01 * y));
                }
            }
            Assert.That(error / (size.Width * size.Height), Is.LessThan(0.3));
        }

        [Test]
        public void TestSelectiveSearchStrategies()
        {
            using (Mat image = new Mat(120, 160, DepthType.Cv8U, 3))
            using (Mat small = new Mat(50, 60, DepthType.Cv8U, 3))
            using (SelectiveSearchSegmentation search = new SelectiveSearchSegmentation())
            {
                Rectangle area = new Rectangle(40, 30, 50, 40);
                image.SetTo(new MCvScalar(200, 30, 30));
                CvInvoke.Rectangle(image, area, new MCvScalar(20, 220, 90), -1);
                CvInvoke.Randu(small, new MCvScalar(0, 0, 0), new MCvScalar(255, 255, 255));

                using (GraphSegmentation graph = new GraphSegmentation(0.5, 300, 20))
                {
                    graph.MinSize = 30;
                    EmguAssert.AreEqual(30, graph.MinSize);
                    EmguAssert.AreEqual(0.5, graph.Sigma);
                    EmguAssert.AreEqual(300f, graph.K);
                    search.AddGraphSegmentation(graph);
                }

                using (SelectiveSearchSegmentationStrategyColor color = new SelectiveSearchSegmentationStrategyColor())
                using (SelectiveSearchSegmentationStrategySize sizeStrategy = new SelectiveSearchSegmentationStrategySize())
                using (SelectiveSearchSegmentationStrategyTexture texture = new SelectiveSearchSegmentationStrategyTexture())
                using (SelectiveSearchSegmentationStrategyFill fill = new SelectiveSearchSegmentationStrategyFill())
                using (SelectiveSearchSegmentationStrategyMultiple multiple = new SelectiveSearchSegmentationStrategyMultiple(color, sizeStrategy, texture, fill))
                {
                    Assert.Throws<CvException>(() => multiple.AddStrategy(multiple, 1));
                    Assert.Throws<CvException>(() => multiple.AddStrategy(color, 0));
                    search.AddStrategy(multiple);
                    search.AddStrategy(color);
                }

                search.AddImage(image);
                Rectangle[] rects = search.Process();
                EmguAssert.IsTrue(Array.Exists(rects, r => Math.Abs(r.X - area.X) <= 2 && Math.Abs(r.Y - area.Y) <= 2 && Math.Abs(r.Width - area.Width) <= 3 && Math.Abs(r.Height - area.Height) <= 3), "The rectangle was not found");

                // The next image has more regions, which used to read out of bounds because of the old histograms
                search.ClearImages();
                search.AddImage(small);
                EmguAssert.IsTrue(search.Process().Length > 0, "No regions in the second image");

                search.ClearStrategies();
                search.ClearGraphSegmentations();
                EmguAssert.AreEqual(0, search.Process().Length);
            }
        }

        [Test]
        public void TestEdgeDrawingParameters()
        {
            using (Mat image = new Mat(200, 200, DepthType.Cv8U, 1))
            using (Mat lines = new Mat())
            using (EdgeDrawing drawing = new EdgeDrawing())
            {
                image.SetTo(new MCvScalar(0));
                CvInvoke.Rectangle(image, new Rectangle(50, 60, 90, 70), new MCvScalar(255), -1);

                EdgeDrawingParameters p = drawing.Parameters;
                EmguAssert.AreEqual(1, p.ScanInterval);
                EmguAssert.AreEqual(1f, p.Sigma);
                p.EdgeDetectionOperator = GradientOperatorType.Sobel;
                p.GradientThresholdValue = 36;
                p.MinPathLength = 20;
                p.MaxDistanceBetweenTwoLines = 5;
                drawing.Parameters = p;
                p = drawing.Parameters;
                EmguAssert.AreEqual(GradientOperatorType.Sobel, p.EdgeDetectionOperator);
                EmguAssert.AreEqual(36, p.GradientThresholdValue);
                EmguAssert.AreEqual(20, p.MinPathLength);
                EmguAssert.AreEqual(5.0, p.MaxDistanceBetweenTwoLines);

                // A part of a larger image has gaps between its rows
                using (Mat part = new Mat(image, new Rectangle(20, 20, 150, 150)))
                    drawing.DetectEdges(part);
                Point[][] segments = drawing.GetSegments();
                EmguAssert.IsTrue(segments.Length > 0 && segments[0].Length >= 20, "No segments were found");
                drawing.DetectLines(lines);
                int[] indices = drawing.GetSegmentIndicesOfLines();
                EmguAssert.AreEqual(4, (int)lines.Total);
                EmguAssert.AreEqual(4, indices.Length);
                EmguAssert.IsTrue(Array.TrueForAll(indices, i => i >= 0 && i < segments.Length), "Invalid segment index");

                p.ScanInterval = 0;
                Assert.Throws<CvException>(() => drawing.Parameters = p);
            }
        }

        [Test]
        public void TestEdgeBoxesParameters()
        {
            using (Mat image = new Mat(120, 160, DepthType.Cv8U, 1))
            using (Mat edges8U = new Mat())
            using (Mat edges = new Mat())
            using (Mat orientation = new Mat(120, 160, DepthType.Cv32F, 1))
            using (Mat scores = new Mat())
            using (EdgeBoxes boxes = new EdgeBoxes())
            {
                image.SetTo(new MCvScalar(0));
                CvInvoke.Rectangle(image, new Rectangle(40, 30, 60, 50), new MCvScalar(255), -1);
                CvInvoke.Canny(image, edges8U, 50, 150);
                edges8U.ConvertTo(edges, DepthType.Cv32F, 1.0 / 255);
                orientation.SetTo(new MCvScalar(0));

                boxes.MinBoxArea = 400;
                boxes.MaxBoxes = 20;
                boxes.Alpha = 0.7f;
                boxes.EdgeMinMag = 0.1f;
                EmguAssert.AreEqual(400f, boxes.MinBoxArea);
                EmguAssert.AreEqual(20, boxes.MaxBoxes);
                EmguAssert.AreEqual(0.7f, boxes.Alpha);
                EmguAssert.AreEqual(1.5f, boxes.Kappa);

                Rectangle[] rects = boxes.GetBoundingBoxes(edges, orientation, scores);
                EmguAssert.IsTrue(rects.Length > 0 && rects.Length <= 20, "Unexpected number of boxes");
                EmguAssert.AreEqual(rects.Length, (int)scores.Total);

                using (Mat wrongSize = new Mat(50, 50, DepthType.Cv32F, 1))
                    Assert.Throws<CvException>(() => boxes.GetBoundingBoxes(edges, wrongSize));
                boxes.Alpha = 1;
                Assert.Throws<CvException>(() => boxes.GetBoundingBoxes(edges, orientation));
            }
        }

        [Test]
        public void TestDisparityHelpers()
        {
            using (Mat gt = new Mat(20, 30, DepthType.Cv16S, 1))
            using (Mat disparity = new Mat(20, 30, DepthType.Cv16S, 1))
            using (Mat visible = new Mat())
            using (Mat read = new Mat())
            using (DisparityWLSFilter filter = new DisparityWLSFilter(false))
            {
                gt.SetTo(new MCvScalar(160));
                disparity.SetTo(new MCvScalar(160));
                using (Mat part = new Mat(disparity, new Rectangle(0, 0, 15, 20)))
                    part.SetTo(new MCvScalar(192));
                Rectangle all = new Rectangle(0, 0, 30, 20);
                EmguAssert.AreEqual(2.0, XImgprocInvoke.ComputeMSE(gt, disparity, all));
                EmguAssert.AreEqual(50.0, XImgprocInvoke.ComputeBadPixelPercent(gt, disparity, all));
                EmguAssert.AreEqual(0.0, XImgprocInvoke.ComputeBadPixelPercent(gt, disparity, all, 40));
                Assert.Throws<CvException>(() => XImgprocInvoke.ComputeMSE(gt, disparity, new Rectangle(20, 0, 30, 20)));

                XImgprocInvoke.GetDisparityVis(gt, visible, 2);
                EmguAssert.AreEqual(20.0, CvInvoke.Mean(visible).V0);

                string file = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid() + ".pgm");
                try
                {
                    CvInvoke.Imwrite(file, visible);
                    EmguAssert.IsTrue(XImgprocInvoke.ReadGT(file, read), "The file could not be read");
                    EmguAssert.AreEqual(320.0, CvInvoke.Mean(read).V0);
                }
                finally
                {
                    System.IO.File.Delete(file);
                }
                EmguAssert.IsTrue(!XImgprocInvoke.ReadGT(file, read), "The file does not exist");

                filter.Lambda = 9000;
                filter.SigmaColor = 1.2;
                filter.LRCthresh = 30;
                filter.DepthDiscontinuityRadius = 4;
                EmguAssert.AreEqual(9000.0, filter.Lambda);
                EmguAssert.AreEqual(1.2, filter.SigmaColor);
                EmguAssert.AreEqual(30, filter.LRCthresh);
                EmguAssert.AreEqual(4, filter.DepthDiscontinuityRadius);
            }
        }

        [Test]
        public void TestRFFeatureGetter()
        {
            using (Mat image = new Mat(64, 96, DepthType.Cv32F, 3))
            using (Mat features = new Mat())
            using (RFFeatureGetter getter = new RFFeatureGetter())
            {
                CvInvoke.Randu(image, new MCvScalar(0, 0, 0), new MCvScalar(1, 1, 1));
                getter.GetFeatures(image, features, 4, 0, 2, 13, 4);
                EmguAssert.AreEqual(new Size(48, 32), features.Size);
                EmguAssert.AreEqual(13, features.NumberOfChannels);
                Assert.Throws<CvException>(() => getter.GetFeatures(image, features, 4, 0, 0, 13, 4));
                Assert.Throws<CvException>(() => getter.GetFeatures(image, features, 4, 0, 2, 14, 4));
            }
        }

        [Test]
        public void TestRunLengthMorphology()
        {
            using (Mat image = new Mat(60, 80, DepthType.Cv8U, 1))
            using (Mat rl = new Mat())
            using (Mat kernel = new Mat())
            using (Mat rlResult = new Mat())
            using (Mat result = new Mat(60, 80, DepthType.Cv8U, 1))
            using (Mat expected = new Mat())
            using (Mat element = CvInvoke.GetStructuringElement(MorphShapes.Ellipse, new Size(7, 5), new Point(-1, -1)))
            {
                CvInvoke.Randu(image, new MCvScalar(0), new MCvScalar(255));
                CvInvoke.GaussianBlur(image, image, new Size(9, 9), 3);
                CvInvoke.Threshold(image, image, 127, 255, ThresholdType.Binary);
                RunLengthMorphology.Threshold(image, rl, 127, ThresholdType.Binary);
                RunLengthMorphology.GetStructuringElement(MorphShapes.Ellipse, new Size(7, 5), kernel);
                EmguAssert.IsTrue(RunLengthMorphology.IsRLMorphologyPossible(kernel), "The element must be possible");

                // The results must be the same as the ones of the normal functions
                foreach (MorphOp op in new MorphOp[] { MorphOp.Erode, MorphOp.Dilate, MorphOp.Open, MorphOp.Close, MorphOp.Gradient, MorphOp.Tophat, MorphOp.Blackhat })
                {
                    RunLengthMorphology.MorphologyEx(rl, rlResult, op, kernel);
                    result.SetTo(new MCvScalar(0));
                    RunLengthMorphology.Paint(result, rlResult, new MCvScalar(255));
                    CvInvoke.MorphologyEx(image, expected, op, element, new Point(-1, -1), 1, BorderType.Constant, CvInvoke.MorphologyDefaultBorderValue);
                    EmguAssert.AreEqual(0.0, CvInvoke.Norm(result, expected, NormType.L1), op.ToString());
                }
                RunLengthMorphology.Erode(rl, rlResult, kernel);
                RunLengthMorphology.Dilate(rlResult, rlResult, kernel, new Point(1, 1));

                // Runs in any order, which touch each other
                RunLengthMorphology.CreateRLEImage(new PixelRun[] { new PixelRun(5, 9, 3), new PixelRun(0, 4, 3), new PixelRun(2, 2, 1), new PixelRun(7, 12, 3) }, rl);
                EmguAssert.AreEqual(3, (int)rl.Total);
                result.SetTo(new MCvScalar(0));
                RunLengthMorphology.Paint(result, rl, new MCvScalar(255));
                EmguAssert.AreEqual(14, CvInvoke.CountNonZero(result));

                // An empty image, and elements that OpenCV would crash with
                RunLengthMorphology.CreateRLEImage(new PixelRun[0], rlResult, new Size(80, 60));
                RunLengthMorphology.Dilate(rlResult, rlResult, kernel);
                EmguAssert.AreEqual(1, (int)rlResult.Total);
                EmguAssert.IsTrue(!RunLengthMorphology.IsRLMorphologyPossible(rlResult), "An empty element is not possible");
                EmguAssert.IsTrue(!RunLengthMorphology.IsRLMorphologyPossible(rl), "An element with an empty row is not possible");
                using (Mat output = new Mat())
                {
                    Assert.Throws<CvException>(() => RunLengthMorphology.Erode(rl, output, rlResult));
                    Assert.Throws<CvException>(() => RunLengthMorphology.Erode(kernel, output, rl));
                    Assert.Throws<CvException>(() => RunLengthMorphology.Erode(image, output, kernel));
                    Assert.Throws<CvException>(() => RunLengthMorphology.CreateRLEImage(new PixelRun[] { new PixelRun(5, 2, 3) }, output));
                    using (Mat unsorted = rl.Clone())
                    {
                        unsorted.Col(1).SetTo(new MCvScalar(0, 3, 50));
                        Assert.Throws<CvException>(() => RunLengthMorphology.Erode(unsorted, output, kernel));
                        unsorted.Col(1).SetTo(new MCvScalar(5, 1, 0));
                        Assert.Throws<CvException>(() => RunLengthMorphology.Paint(result, unsorted, new MCvScalar(1)));
                    }
                }
            }
        }

        [Test]
        public void TestSuperpixelsTooLarge()
        {
            // OpenCV crashes or never returns if the image is too small for the superpixels
            using (Mat small = new Mat(4, 4, DepthType.Cv8U, 3))
            using (Mat image = new Mat(40, 60, DepthType.Cv8U, 3))
            {
                small.SetTo(new MCvScalar(10, 20, 30));
                image.SetTo(new MCvScalar(10, 20, 30));
                foreach (SupperpixelSLIC.Algorithm algorithm in new SupperpixelSLIC.Algorithm[] { SupperpixelSLIC.Algorithm.SLIC, SupperpixelSLIC.Algorithm.SLICO, SupperpixelSLIC.Algorithm.MSLIC })
                {
                    Assert.Throws<CvException>(() => new SupperpixelSLIC(small, algorithm, 10, 10));
                    Assert.Throws<CvException>(() => new SupperpixelSLIC(image, algorithm, 0, 10));
                    using (SupperpixelSLIC slic = new SupperpixelSLIC(image, algorithm, 40, 10))
                        slic.Iterate(2);
                }
                Assert.Throws<CvException>(() => new SuperpixelLSC(small, 10, 0.075f));
                Assert.Throws<CvException>(() => new SuperpixelLSC(image, 0, 0.075f));
                using (SuperpixelLSC lsc = new SuperpixelLSC(image, 40, 0.075f))
                    lsc.Iterate(2);
                Assert.Throws<CvException>(() => new SupperpixelSEEDS(4, 4, 3, 10, 2, 2, 5, false));
                Assert.Throws<CvException>(() => new SupperpixelSEEDS(1, 1, 3, 10, 2, 2, 5, false));
                using (SupperpixelSEEDS seeds = new SupperpixelSEEDS(60, 40, 3, 10, 2, 2, 5, false))
                    seeds.Iterate(image, 2);
            }
        }
    }
}
