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
    public class AutoTestPhoto
    {
#if !(__ANDROID__ || __IOS__ || NETFX_CORE)
        [Test]
        public void TestHDR()
        {
            String[] lines = File.ReadAllLines("list.txt");

            List<Mat> imageList = new List<Mat>();
            List<float> timeList = new List<float>();
            foreach (var line in lines)
            {
                string[] words = line.Split(' ');
                String fileName = words[0];
                Mat m = CvInvoke.Imread(fileName);
                float time = 1.0f / float.Parse(words[1]);
                imageList.Add(m);
                timeList.Add(time);
            }

            using (VectorOfMat images = new VectorOfMat(imageList.ToArray()))
            using (VectorOfFloat times = new VectorOfFloat(timeList.ToArray()))
            {
                Mat response = new Mat();
                CalibrateDebevec calibrate = new CalibrateDebevec();
                calibrate.Process(images, response, times);

                Mat hdr = new Mat();
                MergeDebevec mergeDebevec = new MergeDebevec();
                mergeDebevec.Process(images, hdr, times, response);

                Mat ldr = new Mat();
                Tonemap tonemap = new Tonemap(2.2f);
                tonemap.Process(hdr, ldr);

                Mat fusion = new Mat();
                MergeMertens mergeMertens = new MergeMertens();
                mergeMertens.Process(images, fusion, times, response);
                //mergeMertens.Process(images, fusion);

                using (Mat fusionScaled = new Mat())
                using (Mat ldrScaled = new Mat())
                using (ScalarArray sa = new ScalarArray(new MCvScalar(255.0, 255.0, 255.0)))
                {
                    fusion.ConvertTo(fusionScaled, DepthType.Cv8U, 255);
                    CvInvoke.Imwrite("fusion.png", fusionScaled);

                    ldr.ConvertTo(ldrScaled, DepthType.Cv8U, 255);
                    CvInvoke.Imwrite("ldr.png", ldrScaled);

                    CvInvoke.Imwrite("hdr.hdr", hdr);
                }

            }
            imageList.Clear();

        }
#endif

        [Test]
        public void TestOilPainting()
        {
            Mat m = EmguAssert.LoadMat("pedestrian.png");
            Mat result = new Mat();
            Emgu.CV.XPhoto.XPhotoInvoke.OilPainting(m, result, 10, 1, ColorConversion.Bgr2Lab);
            //CvInvoke.Imshow("oil painting", result);
            //CvInvoke.WaitKey();
        }

        //A smooth random image
        private static Mat CreateTexture(Size size, int channels, DepthType depth = DepthType.Cv8U, double max = 220)
        {
            byte[] noise = new byte[size.Width * size.Height * channels];
            new Random(12345).NextBytes(noise);
            Mat result = new Mat();
            using (Mat m = new Mat(size, DepthType.Cv8U, channels))
            {
                m.SetTo(noise);
                CvInvoke.GaussianBlur(m, m, new Size(0, 0), 6);
                CvInvoke.Normalize(m, result, max / 8, max, NormType.MinMax, depth);
            }
            return result;
        }

        private static VectorOfMat CreateNoisyFrames(Mat clean, int count, double sigma)
        {
            //The random numbers of OpenCV depend on the tests that ran before, so don't use them here
            Random random = new Random(54321);
            float[] values = new float[clean.Total.ToInt32() * clean.NumberOfChannels];
            VectorOfMat frames = new VectorOfMat();
            for (int i = 0; i < count; i++)
                using (Mat noise = new Mat(clean.Size, DepthType.Cv32F, clean.NumberOfChannels))
                using (Mat frame = new Mat())
                {
                    for (int j = 0; j < values.Length; j++)
                        values[j] = (float)(sigma * Math.Sqrt(-2 * Math.Log(1 - random.NextDouble())) * Math.Cos(2 * Math.PI * random.NextDouble()));
                    noise.SetTo(values);
                    CvInvoke.Add(clean, noise, frame, null, clean.Depth);
                    frames.Push(frame);
                }
            return frames;
        }

        [Test]
        public void TestFastNlMeansDenoisingMulti([Values(1, 3)] int channels)
        {
            using (Mat clean = CreateTexture(new Size(80, 60), channels))
            using (VectorOfMat frames = CreateNoisyFrames(clean, 5, 10))
            using (Mat noisy = frames[2])
            using (Mat single = new Mat())
            using (Mat multi = new Mat())
            {
                double before = CvInvoke.Norm(clean, noisy);
                CvInvoke.FastNlMeansDenoising(noisy, single, 10);
                CvInvoke.FastNlMeansDenoisingMulti(frames, multi, 2, 5, 10);
                double one = CvInvoke.Norm(clean, single), five = CvInvoke.Norm(clean, multi);
                EmguAssert.IsTrue(five < before / 2 && five < one, String.Format("Error before: {0}, with 1 frame: {1}, with 5 frames: {2}", before, one, five));

                if (channels == 3)
                {
                    CvInvoke.FastNlMeansDenoisingColoredMulti(frames, multi, 2, 5, 10, 5);
                    CvInvoke.FastNlMeansDenoisingColored(noisy, single, 10, 5);
                    one = CvInvoke.Norm(clean, single);
                    five = CvInvoke.Norm(clean, multi);
                    EmguAssert.IsTrue(five < before * 0.8 && five < one, String.Format("Colored: error before: {0}, with 1 frame: {1}, with 5 frames: {2}", before, one, five));
                    CvInvoke.FastNlMeansDenoisingMulti(frames, multi, 2, 3, new float[] { 10, 10, 10 }, 5, 11, NormType.L1);
                    EmguAssert.IsTrue(CvInvoke.Norm(clean, multi) < before, "One value for each channel should reduce the noise too");
                }

                //These must be reported as errors, not crash
                Assert.Throws<CvException>(() => CvInvoke.FastNlMeansDenoisingMulti(frames, multi, 0, 3));
                Assert.Throws<CvException>(() => CvInvoke.FastNlMeansDenoisingMulti(frames, multi, 5, -3));
                Assert.Throws<CvException>(() => CvInvoke.FastNlMeansDenoisingMulti(frames, multi, 2, 3, 3, -5));
                Assert.Throws<CvException>(() => CvInvoke.FastNlMeansDenoisingMulti(frames, multi, 2, 3, new float[0]));
                Assert.Throws<CvException>(() => CvInvoke.FastNlMeansDenoisingColoredMulti(frames, multi, 5, -3));
                using (VectorOfMat empty = new VectorOfMat())
                    Assert.Throws<CvException>(() => CvInvoke.FastNlMeansDenoisingMulti(empty, multi, 0, 1));
            }
        }

        [Test]
        public void TestFastNlMeansDenoisingMulti16U()
        {
            using (Mat clean = CreateTexture(new Size(80, 60), 1, DepthType.Cv16U, 50000))
            using (VectorOfMat frames = CreateNoisyFrames(clean, 3, 2000))
            using (Mat noisy = frames[1])
            using (Mat result = new Mat())
            {
                CvInvoke.FastNlMeansDenoisingMulti(frames, result, 1, 3, new float[] { 3000 }, 7, 21, NormType.L1);
                EmguAssert.AreEqual(DepthType.Cv16U, result.Depth, "The type should not change");
                double before = CvInvoke.Norm(clean, noisy), after = CvInvoke.Norm(clean, result);
                EmguAssert.IsTrue(after < before * 0.7, String.Format("Error before: {0}, after: {1}", before, after));
                Assert.Throws<CvException>(() => CvInvoke.FastNlMeansDenoisingMulti(frames, result, 1, 3));
            }
        }

        private static String GetChromaticAberrationYaml(int width, int height, String red, String blue)
        {
            return String.Format(
                "%YAML:1.0\n---\nimage_width: {0}\nimage_height: {1}\n"
                + "red_channel:\n   coeffs_x: [ {2}, 0., 0. ]\n   coeffs_y: [ 0., 0., 0. ]\n"
                + "blue_channel:\n   coeffs_x: [ 0., 0., 0. ]\n   coeffs_y: [ {3}, 0., 0. ]\n",
                width, height, red, blue);
        }

        [Test]
        public void TestCorrectChromaticAberration()
        {
            //Red is moved by 3 pixels to the left, and blue by 2 pixels up
            Size size = new Size(120, 90);
            using (Mat texture = CreateTexture(new Size(140, 110), 1))
            using (Mat green = new Mat(texture, new Rectangle(new Point(5, 5), size)))
            using (Mat red = new Mat(texture, new Rectangle(new Point(8, 5), size)))
            using (Mat blue = new Mat(texture, new Rectangle(new Point(5, 7), size)))
            using (VectorOfMat channels = new VectorOfMat(blue, green, red))
            using (VectorOfMat expectedChannels = new VectorOfMat(green, green, green))
            using (Mat image = new Mat())
            using (Mat expected = new Mat())
            using (Mat coefficients = new Mat())
            using (Mat result = new Mat())
            {
                CvInvoke.Merge(channels, image);
                CvInvoke.Merge(expectedChannels, expected);

                Size calibSize;
                int degree;
                using (FileStorage fs = new FileStorage(
                    GetChromaticAberrationYaml(size.Width, size.Height, "3.", "2."), FileStorage.Mode.Read | FileStorage.Mode.Memory))
                using (FileNode root = fs.GetRoot())
                    CvInvoke.LoadChromaticAberrationParams(root, coefficients, out calibSize, out degree);
                EmguAssert.AreEqual(size, calibSize, "Wrong calibration size");
                EmguAssert.AreEqual(1, degree, "Wrong degree");
                EmguAssert.AreEqual(new Size(3, 4), coefficients.Size, "Wrong number of coefficients");

                CvInvoke.CorrectChromaticAberration(image, coefficients, result, calibSize, degree);
                //There is no data for the pixels at the edges
                Rectangle inside = new Rectangle(5, 5, size.Width - 10, size.Height - 10);
                using (Mat a = new Mat(expected, inside))
                using (Mat b = new Mat(result, inside))
                using (Mat c = new Mat(image, inside))
                {
                    EmguAssert.IsTrue(CvInvoke.Norm(a, c, NormType.C) > 10, "The test needs a visible aberration");
                    EmguAssert.IsTrue(CvInvoke.Norm(a, b, NormType.C) <= 1, "The channels don't match after the correction");
                }

                using (Mat bayer = new Mat(size, DepthType.Cv8U, 1))
                using (Mat twoChannels = new Mat(size, DepthType.Cv8U, 2))
                {
                    bayer.SetTo(new MCvScalar(90));
                    twoChannels.SetTo(new MCvScalar(90, 90));
                    CvInvoke.CorrectChromaticAberration(bayer, coefficients, result, calibSize, degree, ColorConversion.BayerBg2Bgr);
                    EmguAssert.AreEqual(3, result.NumberOfChannels, "A Bayer image should be converted to BGR");
                    EmguAssert.IsTrue(CvInvoke.Mean(result).V2 == 90, "The brightness should not change");

                    //These must be reported as errors, not crash
                    Assert.Throws<CvException>(() => CvInvoke.CorrectChromaticAberration(bayer, coefficients, result, calibSize, degree));
                    Assert.Throws<CvException>(() => CvInvoke.CorrectChromaticAberration(bayer, coefficients, result, calibSize, degree, ColorConversion.BayerBg2Gray));
                    Assert.Throws<CvException>(() => CvInvoke.CorrectChromaticAberration(twoChannels, coefficients, result, calibSize, degree));
                    Assert.Throws<CvException>(() => CvInvoke.CorrectChromaticAberration(image, coefficients, result, new Size(50, 50), degree));
                    Assert.Throws<CvException>(() => CvInvoke.CorrectChromaticAberration(image, coefficients, result, calibSize, 2));
                }
            }
        }
    }
}
