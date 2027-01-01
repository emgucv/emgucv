//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------
using System;
using System.Drawing;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Fuzzy;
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
    public class AutoTestFuzzy
    {
        [Test]
        public void TestCreateKernel()
        {
            using (Mat kernel = new Mat())
            {
                FuzzyInvoke.CreateKernel(FuzzyInvoke.Function.Linear, 2, kernel, 1);
                EmguAssert.IsTrue(!kernel.IsEmpty, "CreateKernel should produce a non-empty kernel");
            }
        }

        [Test]
        public void TestFilter()
        {
            using (Mat image = EmguAssert.LoadMat("lena.jpg"))
            using (Mat kernel = new Mat())
            using (Mat output = new Mat())
            {
                FuzzyInvoke.CreateKernel(FuzzyInvoke.Function.Linear, 2, kernel, image.NumberOfChannels);
                FuzzyInvoke.Filter(image, kernel, output);

                EmguAssert.IsTrue(!output.IsEmpty, "Filter output should not be empty");
                EmguAssert.AreEqual(image.Size, output.Size);
            }
        }

        [Test]
        public void TestInpaint()
        {
            using (Mat image = EmguAssert.LoadMat("lena.jpg"))
            using (Mat mask = new Mat(image.Size, DepthType.Cv8U, 1))
            using (Mat output = new Mat())
            {
                mask.SetTo(new MCvScalar(255));
                Rectangle unknownRegion = new Rectangle(
                    image.Width / 4, image.Height / 4, image.Width / 4, image.Height / 4);
                CvInvoke.Rectangle(mask, unknownRegion, new MCvScalar(0), -1);

                FuzzyInvoke.Inpaint(image, mask, output, 2, FuzzyInvoke.Function.Linear, FuzzyInvoke.InpaintAlgorithm.OneStep);

                EmguAssert.IsTrue(!output.IsEmpty, "Inpaint output should not be empty");
                EmguAssert.AreEqual(image.Size, output.Size);
            }
        }

        private static Mat CreateRamp(int rows, int cols, DepthType depth, int channels = 1)
        {
            // The value at (x, y) is 20 + 3x + 2y
            byte[] data = new byte[rows * cols];
            for (int y = 0; y < rows; y++)
                for (int x = 0; x < cols; x++)
                    data[y * cols + x] = (byte)(20 + 3 * x + 2 * y);
            Mat result = new Mat();
            using (Mat m = new Mat(rows, cols, DepthType.Cv8U, 1))
            using (VectorOfMat channelMats = new VectorOfMat())
            {
                m.SetTo(data);
                for (int i = 0; i < channels; i++)
                    channelMats.Push(m);
                using (Mat merged = new Mat())
                {
                    CvInvoke.Merge(channelMats, merged);
                    merged.ConvertTo(result, depth);
                }
            }
            return result;
        }

        // The L2 norm of the difference away from the border, where the transforms are less accurate
        private static double InnerDifference(Mat a, Mat b, int border)
        {
            Rectangle inner = new Rectangle(border, border, a.Width - 2 * border, a.Height - 2 * border);
            using (Mat aInner = new Mat(a, inner))
            using (Mat bInner = new Mat(b, inner))
            using (Mat a64F = new Mat())
            using (Mat b64F = new Mat())
            {
                aInner.ConvertTo(a64F, DepthType.Cv64F);
                bInner.ConvertTo(b64F, DepthType.Cv64F);
                return CvInvoke.Norm(a64F, b64F, NormType.L2);
            }
        }

        [Test]
        public void TestF0Transform()
        {
            using (Mat image = CreateRamp(40, 50, DepthType.Cv32F))
            using (Mat kernel = new Mat())
            using (Mat components = new Mat())
            using (Mat inverse = new Mat())
            using (Mat processed = new Mat())
            using (Mat mask = new Mat(40, 50, DepthType.Cv8U, 1))
            using (Mat maskOutput = new Mat())
            {
                FuzzyInvoke.CreateKernel(FuzzyInvoke.Function.Linear, 3, kernel);
                FuzzyInvoke.FT02DComponents(image, kernel, components);
                EmguAssert.AreEqual(new Size(50 / 3 + 1, 40 / 3 + 1), components.Size);
                FuzzyInvoke.FT02DInverseFT(components, kernel, inverse, image.Width, image.Height);
                FuzzyInvoke.FT02DProcess(image, kernel, processed);
                Assert.That(InnerDifference(inverse, processed, 0), Is.LessThan(0.01));
                Assert.That(InnerDifference(image, processed, 6), Is.LessThan(0.1));

                // The input and the output can be the same
                using (Mat inPlace = image.Clone())
                using (Mat inPlace8U = CreateRamp(40, 50, DepthType.Cv8U))
                {
                    FuzzyInvoke.FT02DProcess(inPlace, kernel, inPlace);
                    Assert.That(InnerDifference(processed, inPlace, 0), Is.EqualTo(0));
                    FuzzyInvoke.Filter(inPlace8U, kernel, inPlace8U);
                    Assert.That(InnerDifference(processed, inPlace8U, 0), Is.EqualTo(0));
                }

                mask.SetTo(new MCvScalar(1));
                EmguAssert.AreEqual(0, FuzzyInvoke.FT02DIteration(image, kernel, inverse, mask, maskOutput, true));
                Assert.That(InnerDifference(inverse, processed, 0), Is.LessThan(0.01));
                EmguAssert.AreEqual(2000, CvInvoke.CountNonZero(maskOutput));
                CvInvoke.Rectangle(mask, new Rectangle(15, 12, 12, 12), new MCvScalar(0), -1);
                EmguAssert.AreEqual(-1, FuzzyInvoke.FT02DIteration(image, kernel, inverse, mask, maskOutput, true));
                int count = FuzzyInvoke.FT02DIteration(image, kernel, inverse, mask, null, false);
                EmguAssert.IsTrue(count > 0, "Some components have only ignored pixels");
                // Here the mask is changed
                EmguAssert.AreEqual(count, FuzzyInvoke.FT02DIteration(image, kernel, inverse, mask, mask, false));
                int unknown = 2000 - CvInvoke.CountNonZero(mask);
                EmguAssert.IsTrue(unknown > 0 && unknown <= 144, "Unexpected mask");

                using (Mat wrongMask = new Mat(10, 10, DepthType.Cv8U, 1))
                using (Mat smallKernel = new Mat(1, 1, DepthType.Cv32F, 1))
                using (Mat empty = new Mat())
                {
                    Assert.Throws<CvException>(() => FuzzyInvoke.FT02DProcess(image, kernel, processed, wrongMask));
                    Assert.Throws<CvException>(() => FuzzyInvoke.FT02DProcess(image, smallKernel, processed));
                    Assert.Throws<CvException>(() => FuzzyInvoke.FT02DProcess(image, empty, processed));
                    Assert.Throws<CvException>(() => FuzzyInvoke.FT02DProcess(empty, kernel, processed));
                    Assert.Throws<CvException>(() => FuzzyInvoke.Filter(image, smallKernel, processed));
                    Assert.Throws<CvException>(() => FuzzyInvoke.FT02DInverseFT(components, kernel, inverse, 5, 5));
                }
            }
        }

        [Test]
        public void TestF0FastTransform()
        {
            using (Mat image = CreateRamp(40, 50, DepthType.Cv8U, 3))
            using (Mat image32F = CreateRamp(40, 50, DepthType.Cv32F, 3))
            using (Mat result = new Mat())
            {
                FuzzyInvoke.FT02DFLProcess(image, 3, result);
                EmguAssert.AreEqual(DepthType.Cv8U, result.Depth);
                // Each value can be 1 less because of the rounding
                Assert.That(InnerDifference(image, result, 6), Is.LessThan(Math.Sqrt(28 * 38 * 3) * 1.01));
                FuzzyInvoke.FT02DFLProcessFloat(image, 3, result);
                EmguAssert.AreEqual(DepthType.Cv32F, result.Depth);
                Assert.That(InnerDifference(image, result, 6), Is.LessThan(0.1));
                Assert.Throws<CvException>(() => FuzzyInvoke.FT02DFLProcess(image, 0, result));
                Assert.Throws<CvException>(() => FuzzyInvoke.FT02DFLProcessFloat(image, 54, result));
                Assert.Throws<CvException>(() => FuzzyInvoke.FT02DFLProcessFloat(image32F, 3, result));
            }
        }

        [Test]
        public void TestF1Transform()
        {
            using (Mat image = CreateRamp(40, 50, DepthType.Cv32F))
            using (Mat color = CreateRamp(40, 50, DepthType.Cv8U, 3))
            using (Mat kernel = new Mat())
            using (Mat kernel3 = new Mat())
            using (Mat components = new Mat())
            using (Mat components2 = new Mat())
            using (Mat c00 = new Mat())
            using (Mat c10 = new Mat())
            using (Mat c01 = new Mat())
            using (Mat inverse = new Mat())
            using (Mat processed = new Mat())
            {
                FuzzyInvoke.CreateKernel(FuzzyInvoke.Function.Linear, 3, kernel);
                FuzzyInvoke.CreateKernel(FuzzyInvoke.Function.Linear, 3, kernel3, 3);
                FuzzyInvoke.FT12DPolynomial(image, kernel, c00, c10, c01, components);
                FuzzyInvoke.FT12DComponents(image, kernel, components2);
                EmguAssert.AreEqual(new Size(17, 14), c00.Size);
                EmguAssert.AreEqual(new Size(17 * 7, 14 * 7), components.Size);
                Assert.That(InnerDifference(components, components2, 0), Is.EqualTo(0));

                // The image increases by 3 from left to right, and by 2 from top to bottom
                Rectangle inner = new Rectangle(2, 2, 12, 9);
                using (Mat c10Inner = new Mat(c10, inner))
                using (Mat c01Inner = new Mat(c01, inner))
                {
                    Assert.That(CvInvoke.Mean(c10Inner).V0, Is.EqualTo(3).Within(0.001));
                    Assert.That(CvInvoke.Mean(c01Inner).V0, Is.EqualTo(2).Within(0.001));
                }

                FuzzyInvoke.FT12DInverseFT(components, kernel, inverse, image.Width, image.Height);
                Assert.That(InnerDifference(image, inverse, 6), Is.LessThan(0.1));
                FuzzyInvoke.FT12DProcess(image, kernel, processed);
                Assert.That(InnerDifference(image, processed, 6), Is.LessThan(0.1));
                FuzzyInvoke.FT12DProcess(color, kernel3, color);
                EmguAssert.AreEqual(3, color.NumberOfChannels);
                using (Mat channel = new Mat())
                {
                    CvInvoke.ExtractChannel(color, channel, 2);
                    Assert.That(InnerDifference(image, channel, 6), Is.LessThan(0.1));
                }

                FuzzyInvoke.FT12DCreatePolynomMatrixVertical(1, c00);
                Assert.That(ToShorts(c00), Is.EqualTo(new short[] { -1, 0, 1, -1, 0, 1, -1, 0, 1 }));
                FuzzyInvoke.FT12DCreatePolynomMatrixHorizontal(1, c00);
                Assert.That(ToShorts(c00), Is.EqualTo(new short[] { -1, -1, -1, 0, 0, 0, 1, 1, 1 }));
                FuzzyInvoke.FT12DCreatePolynomMatrixHorizontal(2, c00, 3);
                EmguAssert.AreEqual(new Size(5, 5), c00.Size);
                EmguAssert.AreEqual(3, c00.NumberOfChannels);
                Assert.Throws<CvException>(() => FuzzyInvoke.FT12DCreatePolynomMatrixVertical(-1, c00));
                Assert.Throws<CvException>(() => FuzzyInvoke.FT12DProcess(image, kernel3, processed));
            }
        }

        private static short[] ToShorts(Mat m)
        {
            short[] data = new short[(int)m.Total * m.NumberOfChannels];
            m.CopyTo(data);
            return data;
        }

        [Test]
        public void TestInpaintAlgorithms()
        {
            using (Mat image = CreateRamp(40, 50, DepthType.Cv32F))
            using (Mat damaged = image.Clone())
            using (Mat mask = new Mat(40, 50, DepthType.Cv8U, 1))
            using (Mat output = new Mat())
            {
                mask.SetTo(new MCvScalar(255));
                foreach (Mat m in new Mat[] { mask, damaged })
                    CvInvoke.Rectangle(m, new Rectangle(20, 15, 4, 4), new MCvScalar(0), -1);
                foreach (FuzzyInvoke.InpaintAlgorithm algorithm in new FuzzyInvoke.InpaintAlgorithm[] { FuzzyInvoke.InpaintAlgorithm.OneStep, FuzzyInvoke.InpaintAlgorithm.MultiStep, FuzzyInvoke.InpaintAlgorithm.Iterative })
                {
                    FuzzyInvoke.Inpaint(damaged, mask, output, 4, FuzzyInvoke.Function.Linear, algorithm);
                    // 16 pixels were damaged
                    Assert.That(InnerDifference(image, output, 0), Is.LessThan(4 * 10), algorithm.ToString());
                    using (Mat inPlace = damaged.Clone())
                    {
                        FuzzyInvoke.Inpaint(inPlace, mask, inPlace, 4, FuzzyInvoke.Function.Linear, algorithm);
                        Assert.That(InnerDifference(output, inPlace, 0), Is.EqualTo(0), algorithm.ToString());
                    }
                    Assert.Throws<CvException>(() => FuzzyInvoke.Inpaint(damaged, mask, output, 0, FuzzyInvoke.Function.Linear, algorithm));
                    Assert.Throws<CvException>(() => FuzzyInvoke.Inpaint(damaged, mask, output, 2, FuzzyInvoke.Function.Sinus, algorithm));
                }
                Assert.Throws<CvException>(() => FuzzyInvoke.Inpaint(damaged, mask, output, 2, FuzzyInvoke.Function.Linear, (FuzzyInvoke.InpaintAlgorithm)9));

                // OpenCV never returns if all the pixels are unknown
                mask.SetTo(new MCvScalar(0));
                Assert.Throws<CvException>(() => FuzzyInvoke.Inpaint(damaged, mask, output, 2, FuzzyInvoke.Function.Linear, FuzzyInvoke.InpaintAlgorithm.MultiStep));
                Assert.Throws<CvException>(() => FuzzyInvoke.Inpaint(damaged, mask, output, 2, FuzzyInvoke.Function.Linear, FuzzyInvoke.InpaintAlgorithm.Iterative));
            }
        }
    }
}
