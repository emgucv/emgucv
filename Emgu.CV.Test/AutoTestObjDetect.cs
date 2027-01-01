//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Dpm;
using Emgu.CV.Mcc;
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
    public class AutoTestObjDetect
    {
        [Test]
        public void TestHOG1()
        {
            using (HOGDescriptor hog = new HOGDescriptor())
            using (Mat image = EmguAssert.LoadMat("pedestrian.png", ImreadModes.ColorBgr))
            {
                float[] pedestrianDescriptor = HOGDescriptor.GetDefaultPeopleDetector();
                hog.SetSVMDetector(pedestrianDescriptor);

                Stopwatch watch = Stopwatch.StartNew();
                MCvObjectDetection[] rects = hog.DetectMultiScale(image);
                watch.Stop();

                EmguAssert.AreEqual(1, rects.Length);

                foreach (MCvObjectDetection rect in rects)
                    CvInvoke.Rectangle(image, Rectangle.Empty, new MCvScalar(0, 0, 255), 1);
                    //image.Draw(rect.Rect, new Bgr(0, 0, 255), 1);
                EmguAssert.WriteLine(String.Format("HOG detection time: {0} ms", watch.ElapsedMilliseconds));

                //Emgu.CV.WinForms.ImageViewer.Show(image, String.Format("Detection Time: {0}ms", watch.ElapsedMilliseconds));
            }
        }

        [Test]
        public void TestHOG2()
        {
            using (HOGDescriptor hog = new HOGDescriptor())
            using (Mat image = EmguAssert.LoadMat("lena.jpg", ImreadModes.ColorBgr))
            {
                float[] pedestrianDescriptor = HOGDescriptor.GetDefaultPeopleDetector();
                hog.SetSVMDetector(pedestrianDescriptor);

                Stopwatch watch = Stopwatch.StartNew();
                MCvObjectDetection[] rects = hog.DetectMultiScale(image);
                watch.Stop();

                EmguAssert.AreEqual(0, rects.Length);
                foreach (MCvObjectDetection rect in rects)
                    CvInvoke.Rectangle(image, Rectangle.Empty, new MCvScalar(0,0,255), 1);
                    //image.Draw(rect.Rect, new Bgr(0, 0, 255), 1);
                EmguAssert.WriteLine(String.Format("HOG detection time: {0} ms", watch.ElapsedMilliseconds));

                //ImageViewer.Show(image, String.Format("Detection Time: {0}ms", watch.ElapsedMilliseconds));
            }
        }

        [Test]
        public void TestDPM()
        {
            Mat m = EmguAssert.LoadMat("pedestrian.png");
            DpmDetector detector = new DpmDetector(new String[] { "inriaperson.xml" }, new string[] { "person" });
            ObjectDetection[] result = detector.Detect(m);

        }

        [Test]
        public void TestQRCode()
        {
            using (QRCodeEncoder encoder = new QRCodeEncoder())
            using (Mat qrcodeImg = new Mat())
            {
                encoder.Encode("https://www.emgu.com", qrcodeImg);
            }

            using (Mat m = EmguAssert.LoadMat("link_github_ocv.jpg"))
            using (QRCodeDetector detector = new QRCodeDetector())
            using (VectorOfPoint pts = new VectorOfPoint())
            {
                if (detector.Detect(m, pts))
                {
                    String text = detector.Decode(m, pts);
                }
            }

        }

        [Test]
        public void TestMcc()
        {
            using (Mat image = EmguAssert.LoadMat("MCC24.png"))
            using (CCheckerDetector detector = new CCheckerDetector())
            {
                if (detector.Process(image))
                {
                    using (CChecker checker = detector.BestColorChecker)
                    {
                        detector.Draw(checker, image, new MCvScalar(0, 255, 0), 1);
                    }
                        /*
                    using (CCheckerDraw drawer = new CCheckerDraw(checker, new MCvScalar(0, 255, 0), 1))
                    {
                        drawer.Draw(image);
                        //image.Save("c:\\tmp.out.png");
                    }
                    //using (Mat img = new Mat(new Size(480, 320), DepthType.Cv8U, 3))
                    //{
                    //    drawer.Draw(img);
                    //}*/
                }
            }

            using (CChecker c = new CChecker())
            {
                PointF p = c.Center;
            }

        }

        //Draw an EAN-13 barcode
        private static void DrawEan13(Mat image, String digits, Point location, int barWidth, int height)
        {
            String[] left = { "0001101", "0011001", "0010011", "0111101", "0100011", "0110001", "0101111", "0111011", "0110111", "0001011" };
            String[] parity = { "LLLLLL", "LLGLGG", "LLGGLG", "LLGGGL", "LGLLGG", "LGGLLG", "LGGGLL", "LGLGLG", "LGLGGL", "LGGLGL" };
            StringBuilder bars = new StringBuilder("101");
            for (int i = 1; i <= 12; i++)
            {
                char[] code = left[digits[i] - '0'].ToCharArray();
                if (i == 7)
                    bars.Append("01010");
                bool g = i <= 6 && parity[digits[0] - '0'][i - 1] == 'G';
                if (i > 6 || g) //The right hand code is the inverse of the left hand code
                    for (int j = 0; j < code.Length; j++)
                        code[j] = code[j] == '0' ? '1' : '0';
                if (g)
                    Array.Reverse(code);
                bars.Append(code);
            }
            bars.Append("101");
            for (int i = 0; i < bars.Length; i++)
                if (bars[i] == '1')
                    CvInvoke.Rectangle(image, new Rectangle(location.X + i * barWidth, location.Y, barWidth, height), new MCvScalar(0), -1);
        }

        [Test]
        public void TestBarcodeDetector()
        {
            using (BarcodeDetector detector = new BarcodeDetector())
            using (Mat image = new Mat(600, 800, DepthType.Cv8U, 1))
            using (VectorOfPointF points = new VectorOfPointF())
            {
                image.SetTo(new MCvScalar(255));
                EmguAssert.AreEqual(0, detector.DetectAndDecodeWithType(image).Length);
                EmguAssert.AreEqual(String.Empty, detector.DetectAndDecode(image, points));

                DrawEan13(image, "4006381333931", new Point(250, 220), 3, 150);
                CvInvoke.GaussianBlur(image, image, new Size(3, 3), 0);
                GraphicalCode[] codes = detector.DetectAndDecodeWithType(image);
                EmguAssert.AreEqual(1, codes.Length);
                EmguAssert.AreEqual("4006381333931", codes[0].DecodedInfo);
                EmguAssert.AreEqual("EAN_13", codes[0].DecodedType);
                EmguAssert.AreEqual(4, codes[0].Points.Length);
                foreach (PointF p in codes[0].Points)
                    EmguAssert.IsTrue(p.X > 210 && p.X < 575 && p.Y > 180 && p.Y < 410);

                EmguAssert.IsTrue(detector.DetectMulti(image, points));
                String[] info, type;
                EmguAssert.IsTrue(detector.DecodeWithType(image, points, out info, out type));
                EmguAssert.AreEqual("4006381333931", String.Join(",", info));
                EmguAssert.AreEqual("EAN_13", String.Join(",", type));
                EmguAssert.AreEqual("4006381333931", detector.DetectAndDecode(image, points));
                EmguAssert.AreEqual(4, points.Size);
                EmguAssert.AreEqual("4006381333931", detector.DetectAndDecode(image));
                using (VectorOfPointF three = new VectorOfPointF(new PointF[3]))
                using (VectorOfPointF none = new VectorOfPointF())
                {
                    Assert.Throws<CvException>(() => detector.DecodeWithType(image, three, out info, out type));
                    Assert.Throws<CvException>(() => detector.DecodeWithType(image, none, out info, out type));
                }

                EmguAssert.AreEqual(512.0, detector.DownsamplingThreshold);
                detector.DownsamplingThreshold = 1024;
                EmguAssert.AreEqual(1024.0, detector.DownsamplingThreshold);
                Assert.Throws<CvException>(() => detector.DownsamplingThreshold = 10);
                EmguAssert.AreEqual(64.0, detector.GradientThreshold);
                detector.GradientThreshold = 32;
                EmguAssert.AreEqual(32.0, detector.GradientThreshold);
                Assert.Throws<CvException>(() => detector.GradientThreshold = -1);
                EmguAssert.AreEqual(4, detector.DetectorScales.Length);
                detector.DetectorScales = new[] { 0.02f, 0.05f };
                EmguAssert.IsTrue(detector.DetectorScales.Length == 2 && detector.DetectorScales[1] == 0.05f);
                Assert.Throws<CvException>(() => detector.DetectorScales = new float[0]);
                Assert.Throws<CvException>(() => detector.DetectorScales = new[] { 2.0f });
            }
        }

        private static void EnlargeQRCode(Mat code, Mat result)
        {
            using (Mat large = new Mat())
            {
                CvInvoke.Resize(code, large, Size.Empty, 6, 6, Inter.Nearest);
                CvInvoke.CopyMakeBorder(large, result, 30, 30, 30, 30, BorderType.Constant, new MCvScalar(255));
            }
        }

        [Test]
        public void TestQRCodeDetectAndDecode()
        {
            using (QRCodeEncoder encoder = new QRCodeEncoder())
            using (QRCodeDetector detector = new QRCodeDetector())
            using (Mat code = new Mat())
            using (Mat image = new Mat())
            using (Mat blank = new Mat(200, 200, DepthType.Cv8U, 1))
            using (Mat straight = new Mat())
            using (VectorOfPointF points = new VectorOfPointF())
            {
                encoder.Encode("https://www.emgu.com", code);
                EnlargeQRCode(code, image);
                blank.SetTo(new MCvScalar(255));
                detector.SetUseAlignmentMarkers(false);
                EmguAssert.AreEqual("https://www.emgu.com", detector.DetectAndDecode(image));
                detector.SetUseAlignmentMarkers(true);
                EmguAssert.AreEqual("https://www.emgu.com", detector.DetectAndDecode(image, points, straight));
                EmguAssert.AreEqual(4, points.Size);
                EmguAssert.IsTrue(!straight.IsEmpty);
                EmguAssert.AreEqual(String.Empty, detector.DetectAndDecode(blank, points));
                EmguAssert.AreEqual(0, points.Size);
                EmguAssert.AreEqual(String.Empty, detector.DetectAndDecodeCurved(blank));
            }
        }

        [Test]
        public void TestQRCodeDetectAndDecodeCurved()
        {
            using (QRCodeEncoder encoder = new QRCodeEncoder())
            using (QRCodeDetector detector = new QRCodeDetector())
            using (Mat code = new Mat())
            using (Mat image = new Mat())
            using (Mat bent = new Mat())
            using (Mat straight = new Mat())
            using (VectorOfPointF points = new VectorOfPointF())
            {
                encoder.Encode("Emgu CV", code);
                EnlargeQRCode(code, image);

                //Bend the QR code, as if it was on a cylinder
                float[] x = new float[image.Rows * image.Cols];
                float[] y = new float[x.Length];
                for (int i = 0; i < x.Length; i++)
                {
                    x[i] = i % image.Cols;
                    y[i] = (float)(i / image.Cols + 8 * Math.Sin(Math.PI * (x[i] - 30) / (image.Cols - 60)));
                }
                using (Mat mapX = new Mat(image.Rows, image.Cols, DepthType.Cv32F, 1))
                using (Mat mapY = new Mat(image.Rows, image.Cols, DepthType.Cv32F, 1))
                {
                    mapX.SetTo(x);
                    mapY.SetTo(y);
                    CvInvoke.Remap(image, bent, mapX, mapY, Inter.Linear, BorderType.Constant, new MCvScalar(255));
                }
                EmguAssert.AreEqual("Emgu CV", detector.DetectAndDecodeCurved(bent));
                EmguAssert.AreEqual("Emgu CV", detector.DetectAndDecodeCurved(bent, points, straight));
                EmguAssert.AreEqual(4, points.Size);
                EmguAssert.IsTrue(!straight.IsEmpty);
            }
        }

        [Test]
        public void TestQRCodeEncoderParameters()
        {
            //The version sets the size of the QR code: 17 + 4 * version, and a border of 2 on each side
            using (QRCodeEncoder encoder = new QRCodeEncoder(5, QRCodeEncoder.CorrectionLevel.H))
            using (Mat code = new Mat())
            {
                encoder.Encode("emgu", code);
                EmguAssert.AreEqual(41, code.Width);
            }
            Assert.Throws<CvException>(() => new QRCodeEncoder(41));
            Assert.Throws<CvException>(() => new QRCodeEncoder(-1));
            Assert.Throws<CvException>(() => new QRCodeEncoder(0, (QRCodeEncoder.CorrectionLevel)4));
            Assert.Throws<CvException>(() => new QRCodeEncoder(0, QRCodeEncoder.CorrectionLevel.L, QRCodeEncoder.EncodeMode.Auto, 0));
        }

        [Test]
        public void TestQRCodeStructuredAppend()
        {
            String text = "Emgu CV is a cross platform .Net wrapper to OpenCV";
            using (QRCodeEncoder encoder = new QRCodeEncoder(structureNumber: 2))
            using (QRCodeDetector detector = new QRCodeDetector())
            using (VectorOfMat codes = new VectorOfMat())
            {
                for (int i = 0; i < 2; i++) //The second call must give the same result
                {
                    encoder.EncodeStructuredAppend(text, codes);
                    EmguAssert.AreEqual(2, codes.Size);
                    using (Mat c0 = codes[0])
                    using (Mat c1 = codes[1])
                    using (Mat first = new Mat())
                    using (Mat second = new Mat())
                    using (Mat both = new Mat())
                    {
                        EnlargeQRCode(c0, first);
                        EnlargeQRCode(c1, second);
                        CvInvoke.HConcat(first, second, both);
                        //The full text is reported for the first QR code of the sequence
                        String decoded = String.Empty;
                        foreach (GraphicalCode code in detector.DetectAndDecodeMulti(both))
                            decoded += code.DecodedInfo;
                        EmguAssert.AreEqual(text, decoded);
                    }
                }
            }
        }

        [Test]
        public void TestMccDetectorMembers()
        {
            using (Mat image = EmguAssert.LoadMat("MCC24.png"))
            using (Mat charts = new Mat())
            {
                CChecker best;
                CChecker[] all;
                using (CCheckerDetector detector = new CCheckerDetector())
                {
                    EmguAssert.IsTrue(detector.BestColorChecker == null);
                    EmguAssert.AreEqual(0, detector.GetListColorChecker().Length);

                    using (DetectorParametersMCC p = detector.GetDetectionParams())
                    {
                        EmguAssert.AreEqual(23, p.AdaptiveThreshWinSizeMin);
                        EmguAssert.AreEqual(4u, p.MinGroupSize);
                        p.MaxError = 0.2f;
                        detector.SetDetectionParams(p);
                        p.AdaptiveThreshWinSizeStep = 0; //OpenCV would divide by zero
                        Assert.Throws<CvException>(() => detector.SetDetectionParams(p));
                    }
                    using (DetectorParametersMCC p = detector.GetDetectionParams())
                        EmguAssert.IsTrue(p.MaxError == 0.2f && p.AdaptiveThreshWinSizeStep == 16);

                    int[] patches = { 24, 140, 18 };
                    for (int i = 0; i < patches.Length; i++)
                    {
                        detector.ColorChartType = (CChecker.ColorChart)i;
                        EmguAssert.AreEqual((CChecker.ColorChart)i, detector.ColorChartType);
                        detector.GetRefColors(charts);
                        EmguAssert.AreEqual(patches[i], charts.Rows);
                    }
                    detector.ColorChartType = CChecker.ColorChart.MCC24;

                    bool useDnn = detector.UseDnnModel;
                    detector.UseDnnModel = !useDnn;
                    EmguAssert.AreEqual(!useDnn, detector.UseDnnModel);

                    EmguAssert.IsTrue(detector.Process(image));
                    best = detector.BestColorChecker;
                    all = detector.GetListColorChecker();
                }

                //The color checkers are still valid after the detector is gone
                EmguAssert.AreEqual(1, all.Length);
                EmguAssert.AreEqual(best.Ptr, all[0].Ptr);
                best.Dispose();
                using (CChecker checker = all[0])
                {
                    EmguAssert.AreEqual(CChecker.ColorChart.MCC24, checker.Target);
                    EmguAssert.AreEqual(24 * 4, checker.GetColorCharts().Length);
                    checker.GetChartsRGB(charts);
                    EmguAssert.AreEqual(24 * 3, charts.Rows);
                    checker.GetChartsRGB(charts, false);
                    EmguAssert.IsTrue(charts.Rows == 24 && charts.NumberOfChannels == 3);
                    checker.GetChartsYCbCr(charts);
                    EmguAssert.AreEqual(24 * 3, charts.Rows);
                }
            }

            using (CChecker checker = new CChecker())
            using (Mat charts = new Mat(3, 5, DepthType.Cv64F, 1))
            using (Mat result = new Mat())
            {
                Assert.Throws<CvException>(() => checker.GetColorCharts()); //There is no box yet
                charts.SetTo(new MCvScalar(7));
                checker.SetChartsYCbCr(charts);
                checker.GetChartsYCbCr(result);
                EmguAssert.AreEqual(0.0, CvInvoke.Norm(charts, result, NormType.L1));
            }

            //Without a model the detector works the same as one without a neural network
            using (Emgu.CV.Dnn.Net net = new Emgu.CV.Dnn.Net())
            using (CCheckerDetector detector = new CCheckerDetector(net))
            using (Mat image = EmguAssert.LoadMat("MCC24.png"))
                EmguAssert.IsTrue(detector.Process(image));
        }
    }
}
