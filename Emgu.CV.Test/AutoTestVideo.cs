//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------
using System;
using System.Drawing;
using System.IO;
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
    public class AutoTestVideo
    {
        [Test]
        public static void TestBackgroundSubtractorMOG2()
        {
            //ImageViewer viewer = new ImageViewer();
            using (VideoCapture capture = new VideoCapture(EmguAssert.GetFile("big_buck_bunny.mjpg.avi")))
            using (BackgroundSubtractorMOG2 subtractor = new BackgroundSubtractorMOG2())
            using (Mat frame = new Mat())
            using (Mat fgMask = new Mat())
            {
                int frameCount = 0;
                while (capture.Grab())
                {
                    capture.Retrieve(frame);
                    subtractor.Apply(frame, fgMask);
                    frameCount++;
                }
                EmguAssert.IsTrue(frameCount > 0, "BackgroundSubtractorMOG2 did not return any frames");
            }
        }

        //A smooth random image, larger than what the tests need so that parts of it can be cut out
        private static Mat CreateTexture(DepthType depth, int channels)
        {
            Mat image = new Mat(400, 400, depth, channels);
            byte[] noise = new byte[400 * 400 * channels];
            new Random(12345).NextBytes(noise);
            using (Mat noiseMat = new Mat(400, 400, DepthType.Cv8U, channels))
            {
                noiseMat.SetTo(noise);
                noiseMat.ConvertTo(image, depth);
            }
            CvInvoke.GaussianBlur(image, image, new Size(0, 0), 5);
            CvInvoke.Normalize(image, image, 0, 255, NormType.MinMax);
            return image;
        }

        private static void CheckTranslation(Mat warp, double x, double y, double tolerance, String message)
        {
            using (Mat expected = new Mat(2, 3, DepthType.Cv64F, 1))
            using (Mat actual = new Mat())
            {
                expected.SetTo(new double[] { 1, 0, x, 0, 1, y });
                warp.ConvertTo(actual, DepthType.Cv64F);
                //The top-left 2x2 part is multiplied by the position, so it needs to be more accurate
                using (Mat rotation = new Mat(actual, new Rectangle(0, 0, 2, 2)))
                using (Mat expectedRotation = new Mat(expected, new Rectangle(0, 0, 2, 2)))
                    EmguAssert.IsTrue(CvInvoke.Norm(rotation, expectedRotation, NormType.C) < tolerance / 50, message + ": rotation mismatch");
                double error = CvInvoke.Norm(actual, expected, NormType.C);
                EmguAssert.IsTrue(error < tolerance, String.Format("{0}: the translation is off by {1}", message, error));
            }
        }

        [Test]
        public void TestComputeECC(
            [Values(DepthType.Cv8U, DepthType.Cv16U, DepthType.Cv32F)] DepthType depth,
            [Values(1, 3)] int channels)
        {
            using (Mat image = CreateTexture(depth, channels))
            using (Mat scaled = new Mat())
            using (Mat inverted = new Mat())
            using (Mat half = new Mat())
            using (Mat mask = new Mat(image.Size, DepthType.Cv8U, 1))
            {
                EmguAssert.IsTrue(Math.Abs(CvInvoke.ComputeECC(image, image) - 1) < 1e-2, "An image should match itself");
                image.ConvertTo(scaled, depth, 0.5, 60);
                EmguAssert.IsTrue(Math.Abs(CvInvoke.ComputeECC(image, scaled) - 1) < 1e-2, "Brightness and contrast should not matter");
                image.ConvertTo(inverted, depth, -1, 255);
                EmguAssert.IsTrue(Math.Abs(CvInvoke.ComputeECC(image, inverted) + 1) < 1e-2, "The inverted image should be the opposite");

                //Only the left half matches
                image.CopyTo(half);
                using (Mat right = new Mat(half, new Rectangle(200, 0, 200, 400)))
                    right.SetTo(new MCvScalar(0, 0, 0));
                mask.SetTo(new MCvScalar(0));
                using (Mat left = new Mat(mask, new Rectangle(0, 0, 200, 400)))
                    left.SetTo(new MCvScalar(255));
                EmguAssert.IsTrue(CvInvoke.ComputeECC(image, half) < 0.9, "The changed half should matter without a mask");
                EmguAssert.IsTrue(Math.Abs(CvInvoke.ComputeECC(image, half, mask) - 1) < 1e-2, "The masked halves should match");
            }
        }

        [Test]
        public void TestFindTransformECCWithMask([Values(1, 3)] int channels)
        {
            using (Mat image = CreateTexture(DepthType.Cv8U, channels))
            using (Mat input = new Mat(image, new Rectangle(50, 50, 200, 200)))
            using (Mat templ = new Mat(image, new Rectangle(53, 48, 200, 200)))
            using (Mat covered = templ.Clone())
            using (Mat mask = new Mat(templ.Size, DepthType.Cv8U, 1))
            using (Mat warp = new Mat())
            using (Mat warpMasked = new Mat())
            using (Mat warpInput = new Mat())
            {
                double rho = CvInvoke.FindTransformECCWithMask(templ, input, null, null, warp);
                EmguAssert.IsTrue(rho > 0.99, String.Format("Correlation without masks: {0}", rho));
                CheckTranslation(warp, 3, -2, 0.05, "Without masks");

                //Cover part of the template with something that is not in the input image
                Rectangle patch = new Rectangle(60, 60, 80, 80);
                using (Mat region = new Mat(covered, patch))
                    region.SetTo(new MCvScalar(255, 255, 255));
                mask.SetTo(new MCvScalar(255));
                using (Mat region = new Mat(mask, new Rectangle(50, 50, 100, 100)))
                    region.SetTo(new MCvScalar(0));
                rho = CvInvoke.FindTransformECCWithMask(covered, input, mask, null, warpMasked, MotionType.Translation);
                EmguAssert.IsTrue(rho > 0.99, String.Format("Correlation with a template mask: {0}", rho));
                CheckTranslation(warpMasked, 3, -2, 0.05, "With a template mask");

                //Swap the images, so that the covered one is the input
                rho = CvInvoke.FindTransformECCWithMask(input, covered, null, mask, warpInput, MotionType.Translation, new MCvTermCriteria(100, 1e-8), 3);
                EmguAssert.IsTrue(rho > 0.99, String.Format("Correlation with an input mask: {0}", rho));
                CheckTranslation(warpInput, -3, 2, 0.05, "With an input mask");
            }
        }

        [Test]
        public void TestFindTransformECCMultiScale()
        {
            using (Mat image = CreateTexture(DepthType.Cv8U, 1))
            using (Mat sample = new Mat(image, new Rectangle(50, 50, 240, 240)))
            using (Mat reference = new Mat(image, new Rectangle(62, 41, 240, 240)))
            using (Mat covered = reference.Clone())
            using (Mat mask = new Mat(reference.Size, DepthType.Cv8U, 1))
            using (Mat warp = new Mat())
            using (Mat warpFloat = new Mat(2, 3, DepthType.Cv32F, 1))
            using (Mat warpMasked = new Mat())
            {
                double rho = CvInvoke.FindTransformECCMultiScale(reference, sample, warp);
                EmguAssert.IsTrue(rho > 0.99, String.Format("Correlation with the defaults: {0}", rho));
                CheckTranslation(warp, 12, -9, 0.1, "With the defaults");

                warpFloat.SetTo(new float[] { 1, 0, 0, 0, 1, 0 });
                rho = CvInvoke.FindTransformECCMultiScale(
                    reference, sample, warpFloat, MotionType.Euclidean, new MCvTermCriteria(50, 1e-8), new int[] { 20, 50, 100 }, 3, 3);
                EmguAssert.IsTrue(rho > 0.99, String.Format("Correlation with 3 levels: {0}", rho));
                EmguAssert.AreEqual(DepthType.Cv32F, warpFloat.Depth, "The type of the warp matrix should not change");
                CheckTranslation(warpFloat, 12, -9, 0.1, "With 3 levels");

                using (Mat region = new Mat(covered, new Rectangle(80, 80, 60, 60)))
                    region.SetTo(new MCvScalar(255));
                mask.SetTo(new MCvScalar(255));
                using (Mat region = new Mat(mask, new Rectangle(70, 70, 80, 80)))
                    region.SetTo(new MCvScalar(0));
                rho = CvInvoke.FindTransformECCMultiScale(covered, sample, warpMasked, MotionType.Translation, referenceMask: mask);
                EmguAssert.IsTrue(rho > 0.99, String.Format("Correlation with a mask: {0}", rho));
                CheckTranslation(warpMasked, 12, -9, 0.1, "With a mask");

                //These must be reported as errors, not crash
                Assert.Throws<CvException>(() => CvInvoke.FindTransformECCMultiScale(reference, sample, warp, nlevels: 0));
                Assert.Throws<CvException>(() => CvInvoke.FindTransformECCMultiScale(reference, sample, warp, nlevels: -1));
                Assert.Throws<CvException>(() => CvInvoke.FindTransformECCMultiScale(reference, sample, warp, itersPerLevel: new int[] { 10 }));
                using (Mat color = CreateTexture(DepthType.Cv8U, 3))
                    Assert.Throws<CvException>(() => CvInvoke.FindTransformECCMultiScale(reference, color, warp));
            }
        }

        [Test]
        public void TestReadWriteOpticalFlow()
        {
            String file = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".flo");
            try
            {
                using (Mat flow = new Mat(7, 11, DepthType.Cv32F, 2))
                using (Mat wrongType = new Mat(7, 11, DepthType.Cv32F, 1))
                {
                    using (ScalarArray low = new ScalarArray(new MCvScalar(-20, -20)))
                    using (ScalarArray high = new ScalarArray(new MCvScalar(20, 20)))
                        CvInvoke.Randu(flow, low, high);
                    EmguAssert.IsTrue(CvInvoke.WriteOpticalFlow(file, flow), "The file was not written");
                    EmguAssert.AreEqual(12L + 7 * 11 * 8, new FileInfo(file).Length, "Unexpected file size");
                    using (Mat result = CvInvoke.ReadOpticalFlow(file))
                    {
                        EmguAssert.AreEqual(flow.Size, result.Size, "Size mismatch");
                        EmguAssert.AreEqual(2, result.NumberOfChannels, "Wrong number of channels");
                        EmguAssert.AreEqual(0.0, CvInvoke.Norm(flow, result, NormType.C), "The flow changed");
                    }

                    //A file that ends too early
                    byte[] content = File.ReadAllBytes(file);
                    Array.Resize(ref content, content.Length - 4);
                    File.WriteAllBytes(file, content);
                    using (Mat result = CvInvoke.ReadOpticalFlow(file))
                        EmguAssert.IsTrue(result.IsEmpty, "An incomplete file should not be read");

                    //A negative width
                    BitConverter.GetBytes(-11).CopyTo(content, 4);
                    File.WriteAllBytes(file, content);
                    Assert.Throws<CvException>(() => CvInvoke.ReadOpticalFlow(file));

                    EmguAssert.IsTrue(!CvInvoke.WriteOpticalFlow(file, wrongType), "One channel is not enough");
                }
                File.Delete(file);
                using (Mat result = CvInvoke.ReadOpticalFlow(file))
                    EmguAssert.IsTrue(result.IsEmpty, "A missing file should give an empty result");
            }
            finally
            {
                File.Delete(file);
            }
        }

        [Test]
        public void TestTrackerVit()
        {
            //A tiny model with the same inputs and outputs as the real one. Its score is the average brightness of
            //each cell of the search area, so it follows a bright object. The size of the object is always the same.
            byte[] model = Convert.FromBase64String(
                "CAc6gwUKSAoIdGVtcGxhdGUSAnRwIgtBdmVyYWdlUG9vbCoXCgxrZXJuZWxfc2hhcGVAgAFAgAGgAQcqEgoHc3RyaWRlc0CAAUCA"
                + "AaABBwoyCgJ0cBICdG0iClJlZHVjZU1lYW4qCwoEYXhlc0ABoAEHKg8KCGtlZXBkaW1zGAGgAQIKEwoCdG0KBHplcm8SAnQwIgNN"
                + "dWwKQgoGc2VhcmNoEgJzcCILQXZlcmFnZVBvb2wqFQoMa2VybmVsX3NoYXBlQBBAEKABByoQCgdzdHJpZGVzQBBAEKABBwoyCgJz"
                + "cBICc20iClJlZHVjZU1lYW4qCwoEYXhlc0ABoAEHKg8KCGtlZXBkaW1zGAGgAQIKFgoCc20KAnQwEgdvdXRwdXQxIgNBZGQKFwoH"
                + "b3V0cHV0MQoEemVybxIBeiIDTXVsCh8KAXoKAXoSAnoyIgZDb25jYXQqCwoEYXhpcxgBoAECChsKAnoyCgdxdWFydGVyEgdvdXRw"
                + "dXQyIgNBZGQKGAoCejIKBGhhbGYSB291dHB1dDMiA0FkZBIBdCoQCAEQASIEAAAAAEIEemVybyoTCAEQASIEAACAPkIHcXVhcnRl"
                + "cioQCAEQASIEAAAAP0IEaGFsZlokCgh0ZW1wbGF0ZRIYChYIARISCgIIAQoCCAMKAwiAAQoDCIABWiIKBnNlYXJjaBIYChYIARIS"
                + "CgIIAQoCCAMKAwiAAgoDCIACYiEKB291dHB1dDESFgoUCAESEAoCCAEKAggBCgIIEAoCCBBiIQoHb3V0cHV0MhIWChQIARIQCgII"
                + "AQoCCAIKAggQCgIIEGIhCgdvdXRwdXQzEhYKFAgBEhAKAggBCgIIAgoCCBAKAggQQgQKABAL");
            String file = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".onnx");
            Rectangle box = new Rectangle(100, 80, 40, 40);
            try
            {
                File.WriteAllBytes(file, model);
                using (Mat frame = new Mat(240, 320, DepthType.Cv8U, 3))
                using (TrackerVit tracker = new TrackerVit(file, new MCvScalar(0, 0, 0), new MCvScalar(1, 1, 1), 0.3f))
                {
                    frame.SetTo(new MCvScalar(0, 0, 0));
                    CvInvoke.Rectangle(frame, box, new MCvScalar(255, 255, 255), -1);
                    tracker.Init(frame, box);
                    Rectangle result;
                    for (int i = 0; i < 5; i++)
                    {
                        box.Offset(8, 5);
                        frame.SetTo(new MCvScalar(0, 0, 0));
                        CvInvoke.Rectangle(frame, box, new MCvScalar(255, 255, 255), -1);
                        EmguAssert.IsTrue(tracker.Update(frame, out result), String.Format("The object was lost in frame {0}", i));
                        EmguAssert.IsTrue(
                            Math.Abs(result.X - box.X) <= 15 && Math.Abs(result.Y - box.Y) <= 15,
                            String.Format("Frame {0}: found at {1}, expected {2}", i, result, box));
                        EmguAssert.AreEqual(40, result.Width, "Width mismatch");
                        EmguAssert.IsTrue(tracker.TrackingScore > 0.5f && tracker.TrackingScore <= 1.01f, String.Format("Score: {0}", tracker.TrackingScore));
                    }

                    //The object disappears
                    frame.SetTo(new MCvScalar(0, 0, 0));
                    EmguAssert.IsTrue(!tracker.Update(frame, out result), "The object should be lost");
                    EmguAssert.IsTrue(tracker.TrackingScore < 0.3f, String.Format("Score without the object: {0}", tracker.TrackingScore));
                }
            }
            finally
            {
                File.Delete(file);
            }
            Assert.Catch<Exception>(() => { using (new TrackerVit(file)) { } });
        }
    }
}
