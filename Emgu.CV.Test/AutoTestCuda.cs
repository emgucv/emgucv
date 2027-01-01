//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
//using System.IO;
using System.Text;
using Emgu.CV;
using Emgu.CV.Cuda;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;

using Emgu.CV.Util;
using Emgu.CV.Features;
using Emgu.CV.XFeatures2D;
using System.Runtime.InteropServices;

#if !NETCOREAPP
using Emgu.CV.WinForms;
#endif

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
    public class TestGpuMat
    {
        [Test]
        public void TestGetCudaEnabledDeviceCount()
        {
            if (CudaInvoke.HasCuda)
            {
                Trace.WriteLine(CudaInvoke.GetCudaDevicesSummary());
            }
        }

        /*
        public int MemTest()
        {
           while (true)
           {
              using (GpuMat<Byte> m = new GpuMat<Byte>(320, 240, 1))
              {
              }
           }
        }*/

        [Test]
        public void TestCudaImageAsyncOps()
        {
            if (!CudaInvoke.HasCuda)
                return;
            int counter = 0;
            Stopwatch watch = Stopwatch.StartNew();
            using (GpuMat img1 = new GpuMat(3000, 2000, DepthType.Cv8U, 3))
            using (GpuMat img2 = new GpuMat(3000, 2000, DepthType.Cv8U, 3))
            using (GpuMat img3 = new GpuMat())
            using (Stream stream = new Stream())
            using (GpuMat mat1 = new GpuMat())
            {
                img1.ConvertTo(mat1, DepthType.Cv8U, 1, 0, stream);
                while (!stream.Completed)
                {
                    if (counter <= int.MaxValue) counter++;
                }

                Trace.WriteLine(String.Format("Counter has been incremented {0} times", counter));

                counter = 0;
                CudaInvoke.CvtColor(img2, img3, CvToolbox.GetColorCvtCode(typeof(Bgr), typeof(Gray)), 1, stream);
                while (!stream.Completed)
                {
                    if (counter <= int.MaxValue) counter++;
                }

                Trace.WriteLine(String.Format("Counter has been incremented {0} times", counter));
            }

            watch.Stop();
            Trace.WriteLine(String.Format("Total time: {0} milliseconds", watch.ElapsedMilliseconds));

        }

        [Test]
        public void TestGpuMatContinuous()
        {
            if (!CudaInvoke.HasCuda)
                return;
            GpuMat mat = new GpuMat(1200, 640, DepthType.Cv8U, 1, true);

            EmguAssert.IsTrue(mat.IsContinuous);
        }

        [Test]
        public void TestGpuMatRange()
        {
            if (!CudaInvoke.HasCuda)
                return;
            Mat img1 = new Mat(1200, 640, DepthType.Cv8U, 1);
            CvInvoke.Randu(img1, new MCvScalar(0, 0, 0), new MCvScalar(255, 255, 255));
            using (GpuMat gpuImg1 = new GpuMat(img1))
            using (GpuMat mat = new GpuMat(gpuImg1, new Emgu.CV.Structure.Range(0, 1), Emgu.CV.Structure.Range.All))
            {
                Size s = mat.Size;
            }

        }

        [Test]
        public void TestGpuMatAdd()
        {
            if (!CudaInvoke.HasCuda)
                return;
            int repeat = 1000;
            Mat img1 = new Mat(1200, 640, DepthType.Cv8U, 1);
            Mat img2 = new Mat(img1.Size, DepthType.Cv8U, 1);
            CvInvoke.Randu(img1, new MCvScalar(0, 0, 0), new MCvScalar(255, 255, 255));
            CvInvoke.Randu(img2, new MCvScalar(0, 0, 0), new MCvScalar(255, 255, 255));

            Mat cpuImgSum = new Mat(img1.Size, DepthType.Cv8U, 1);
            Stopwatch watch = Stopwatch.StartNew();
            for (int i = 0; i < repeat; i++)
                CvInvoke.Add(img1, img2, cpuImgSum, null, CvEnum.DepthType.Cv8U);
            watch.Stop();
            Trace.WriteLine(
                String.Format("CPU processing time: {0}ms", (double)watch.ElapsedMilliseconds / repeat));

            watch.Reset();
            watch.Start();
            GpuMat gpuImg1 = new GpuMat(img1);
            GpuMat gpuImg2 = new GpuMat(img2);
            GpuMat gpuImgSum = new GpuMat(gpuImg1.Size.Height, gpuImg1.Size.Width, DepthType.Cv8U, 1);
            Stopwatch watch2 = Stopwatch.StartNew();
            for (int i = 0; i < repeat; i++)
                CudaInvoke.Add(gpuImg1, gpuImg2, gpuImgSum);
            watch2.Stop();
            using (Mat cpuImgSumFromGpu = gpuImgSum.ToMat())
            {
                watch.Stop();
                Trace.WriteLine(String.Format("Core GPU processing time: {0}ms",
                    (double)watch2.ElapsedMilliseconds / repeat));
                //Trace.WriteLine(String.Format("Total GPU processing time: {0}ms", (double)watch.ElapsedMilliseconds/repeat));

                EmguAssert.IsTrue(cpuImgSum.Equals(cpuImgSumFromGpu));
            }
        }

        [Test]
        public void TestSplitMerge()
        {
            if (!CudaInvoke.HasCuda)
                return;
            using (Mat img1 = new Mat(1200, 640, DepthType.Cv8U, 3))
            {
                CvInvoke.Randu(img1, new MCvScalar(0, 0, 0), new MCvScalar(255, 255, 255));

                using (GpuMat gpuImg1 = new GpuMat(img1))
                {
                    GpuMat[] channels = gpuImg1.Split(null);

                    for (int i = 0; i < channels.Length; i++)
                    {
                        Mat imgL = channels[i].ToMat();

                        using (Mat imgR = new Mat())
                        {
                            CvInvoke.ExtractChannel(img1, imgR, i);
                            EmguAssert.IsTrue(imgL.Equals(imgR), "failed split GpuMat");
                        }
                    }

                    using (GpuMat gpuImg2 = new GpuMat())
                    {
                        gpuImg2.MergeFrom(channels, null);
                        using (Mat img2 = new Mat())
                        {
                            gpuImg2.Download(img2);
                            EmguAssert.IsTrue(img2.Equals(img1), "failed split and merge test");
                        }
                    }

                    for (int i = 0; i < channels.Length; i++)
                    {
                        channels[i].Dispose();
                    }
                }
            }

        }

        [Test]
        public void TestCudaFlip()
        {
            if (!CudaInvoke.HasCuda)
                return;
            using (Mat img1 = new Mat(1200, 640, DepthType.Cv8U, 3))
            {
                CvInvoke.Randu(img1, new MCvScalar(0, 0, 0), new MCvScalar(255, 255, 255));
                
                using (Mat img1Flip = new Mat())
                using (GpuMat cudaImage = new GpuMat(img1))
                using (GpuMat cudaFlip = new GpuMat())
                {
                    CvInvoke.Flip(img1, img1Flip, FlipType.Both);
                    CudaInvoke.Flip(cudaImage, cudaFlip, FlipType.Both,
                        null);
                    cudaFlip.Download(img1);
                    EmguAssert.IsTrue(img1.Equals(img1Flip));
                }
            }

        }

        [Test]
        public void TestConvolutionAndLaplace()
        {
            if (!CudaInvoke.HasCuda)
                return;
            Mat image = new Mat(300, 400, DepthType.Cv8U, 1);
            CvInvoke.Randu(image, new MCvScalar(0.0), new MCvScalar(255.0));
            Mat kernel = new Mat(3, 3, DepthType.Cv32F, 1);
            kernel.SetTo( new float[]
            {
                0.0f, 1.0f, 0.0f, 
                1.0f, -4.0f, 1.0f,
                0.0f, 1.0f, 0.0f
            });
            
            using (Stream s = new Stream())
            using (GpuMat cudaImg = new GpuMat(image))
            using (GpuMat cudaLaplace = new GpuMat())
            using (CudaLinearFilter cudaLinear =
                new CudaLinearFilter(DepthType.Cv8U, 1, DepthType.Cv8U, 1, kernel, new Point(1, 1)))
            using (GpuMat cudaConv = new GpuMat())
            using (CudaLaplacianFilter laplacian =
                new CudaLaplacianFilter(DepthType.Cv8U, 1, DepthType.Cv8U, 1, 1, 1.0))
            {
                cudaLinear.Apply(cudaImg, cudaConv, s);
                laplacian.Apply(cudaImg, cudaLaplace, s);
                s.WaitForCompletion();
                EmguAssert.IsTrue(cudaLaplace.Equals(cudaConv));
            }

        }

        [Test]
        public void TestCudaFilters()
        {
            if (!CudaInvoke.HasCuda)
                return;
            Mat image = new Mat(300, 400, DepthType.Cv8U, 1);
            CvInvoke.Randu(image, new MCvScalar(0.0), new MCvScalar(255.0));
            using (GpuMat cudaImg1 = new GpuMat(image))
            using (GpuMat cudaImg2 = new GpuMat())
            using (CudaGaussianFilter gaussian = new CudaGaussianFilter(DepthType.Cv8U, 1, DepthType.Cv8U, 1,
                new Size(5, 5), 0, 0, CvEnum.BorderType.Default, CvEnum.BorderType.Default))
            using (CudaSobelFilter sobel = new CudaSobelFilter(DepthType.Cv8U, 1, DepthType.Cv8U, 1, 1, 1, 3, 1.0,
                CvEnum.BorderType.Default, CvEnum.BorderType.Default))
            {
                gaussian.Apply(cudaImg1, cudaImg2, null);
                sobel.Apply(cudaImg1, cudaImg2, null);

            }

        }

        [Test]
        public void TestResizeGray()
        {
            if (!CudaInvoke.HasCuda)
                return;
            Mat image = new Mat(300, 400, DepthType.Cv8U, 1);
            CvInvoke.Randu(image, new MCvScalar(0.0), new MCvScalar(255.0));

            //Image<Gray, Byte> img = new Image<Gray, byte>("airplane.jpg");
            Mat small = new Mat();
            CvInvoke.Resize(image, small, new Size(100, 200));
            //Image<Gray, Byte> small = img.Resize(100, 200, Emgu.CV.CvEnum.Inter.Linear);

            GpuMat gpuImg = new GpuMat(image);
            GpuMat smallGpuImg = new GpuMat();
            CudaInvoke.Resize(gpuImg, smallGpuImg, small.Size);

            Mat smallGpuDownloadImg = new Mat();
            smallGpuImg.Download(smallGpuDownloadImg);
            Mat diff = new Mat();
            CvInvoke.AbsDiff(small, smallGpuDownloadImg, diff);

        }

        [Test]
        public void TestClone()
        {
            if (!CudaInvoke.HasCuda)
                return;
            Mat image = new Mat(300, 400, DepthType.Cv8U, 1);
            CvInvoke.Randu(image, new MCvScalar(0.0), new MCvScalar(255.0));

            using (GpuMat gImg1 = new GpuMat(image))
            using (GpuMat gImg2 = new GpuMat())
            using (Mat img2 = new Mat())
            {
                gImg1.CopyTo(gImg2);
                gImg2.Download(img2);
                EmguAssert.IsTrue(image.Equals(img2));
            }

        }

        [Test]
        public void TestColorConvert()
        {
            if (!CudaInvoke.HasCuda)
                return;
            Mat image = new Mat(300, 400, DepthType.Cv8U, 3);
            CvInvoke.Randu(image, new MCvScalar(0.0, 0.0, 0.0), new MCvScalar(255.0, 255.0, 255.0));
            //Image<Bgr, Byte> img = new Image<Bgr, byte>(300, 400);
            //img.SetRandUniform(new MCvScalar(0.0, 0.0, 0.0), new MCvScalar(255.0, 255.0, 255.0));
            Mat imgGray = new Mat();
            CvInvoke.CvtColor(image, imgGray, ColorConversion.Bgr2Gray);
            //Image<Gray, Byte> imgGray = img.Convert<Gray, Byte>();
            Mat imgHsv = new Mat();
            CvInvoke.CvtColor(image, imgHsv, ColorConversion.Bgr2Hsv);
            //Image<Hsv, Byte> imgHsv = img.Convert<Hsv, Byte>();

            GpuMat gpuImg = new GpuMat(image);
            GpuMat gpuImgGray = new GpuMat();
            CudaInvoke.CvtColor(gpuImg, gpuImgGray, ColorConversion.Bgr2Gray);
            GpuMat gpuImgHsv = new GpuMat();
            CudaInvoke.CvtColor(gpuImg, gpuImgHsv, ColorConversion.Bgr2Hsv);


            EmguAssert.IsTrue(gpuImgGray.Equals(new GpuMat(imgGray)));
            Mat gpuImgHsvDownloaded = new Mat();
            gpuImgHsv.Download(gpuImgHsvDownloaded);
            EmguAssert.IsTrue(gpuImgHsvDownloaded.Equals(imgHsv));
            EmguAssert.IsTrue(gpuImgHsv.Equals(new GpuMat(imgHsv)));

        }

        [Test]
        public void TestInplaceNot()
        {
            if (!CudaInvoke.HasCuda)
                return;
            Mat image = new Mat(300, 400, DepthType.Cv8U, 3);
            GpuMat gpuMat = new GpuMat(image);
            CudaInvoke.BitwiseNot(gpuMat, gpuMat, null, null);
            Mat imageNot = new Mat();
            CvInvoke.BitwiseNot(image, imageNot);
            EmguAssert.IsTrue(gpuMat.Equals(new GpuMat(imageNot)));

        }


        [Test]
        public void TestResizeBgr()
        {
            if (!CudaInvoke.HasCuda)
                return;
            Mat img = EmguAssert.LoadMat("pedestrian.png");
            //img.SetRandUniform(new MCvScalar(0.0, 0.0, 0.0), new MCvScalar(255.0, 255.0, 255.0));

            Size size = new Size(100, 200);

            GpuMat cudaImg = new GpuMat(img);
            GpuMat smallCudaImg = new GpuMat();

            CudaInvoke.Resize(cudaImg, smallCudaImg, size);
            Mat smallCpuImg = new Mat();
            CvInvoke.Resize(img, smallCpuImg, size, 0, 0);
            //Image<Bgr, Byte> smallCpuImg = img.Resize(size.Width, size.Height, Emgu.CV.CvEnum.Inter.Linear);
            Mat smallCudaImgDownloaded = new Mat();
            smallCudaImg.Download(smallCudaImgDownloaded);

            Mat diff = new Mat();
            CvInvoke.AbsDiff(smallCudaImgDownloaded, smallCpuImg, diff);
            
            //TODO: Check why they are not an exact match
            //EmguAssert.IsTrue(diff.CountNonzero()[0] == 0);
            //ImageViewer.Show(smallGpuImg.ToImage());
            //ImageViewer.Show(small);

        }


        [Test]
        public void TestCanny()
        {
            if (!CudaInvoke.HasCuda)
                return;
            using (Mat img = EmguAssert.LoadMat("pedestrian.png", ImreadModes.ColorBgr))
            using (GpuMat cudaImage = new GpuMat(img))
            using (GpuMat gray = new GpuMat())
            using (GpuMat canny = new GpuMat())
            using (CudaCannyEdgeDetector detector = new CudaCannyEdgeDetector(20, 100, 3, false))
            {
                CudaInvoke.CvtColor(cudaImage, gray, ColorConversion.Bgr2Gray);
                detector.Detect(gray, canny);
                //GpuInvoke.Canny(gray, canny, 20, 100, 3, false);
                //ImageViewer.Show(canny);
            }

        }

        [Test]
        public void TestCountNonZero()
        {
            if (!CudaInvoke.HasCuda)
                return;

            //Mat m = new Mat(100, 200, Mat.Depth.Cv8U, 1);
            GpuMat m = new GpuMat(100, 200, DepthType.Cv8U, 1);
            m.SetTo(new MCvScalar(), null, null);
            EmguAssert.IsTrue(0 == CudaInvoke.CountNonZero(m));
            //Trace.WriteLine(String.Format("non zero count: {0}", ));
        }


        [Test]
        public void TestClahe()
        {
            if (!CudaInvoke.HasCuda)
                return;
            Mat image = EmguAssert.LoadMat("pedestrian.png", ImreadModes.Grayscale);
            GpuMat cudaImage = new GpuMat(image);
            GpuMat cudaResult = new GpuMat();

            using (CudaClahe clahe = new CudaClahe(40.0, new Size(8, 8)))
            {
                Mat result = new Mat();
                clahe.Apply(cudaImage, cudaResult, null);
                cudaResult.Download(result);
                //Emgu.CV.WinForms.ImageViewer.Show(image.ConcateHorizontal(result));
            }

        }

        [Test]
        public void TestHOG1()
        {
            if (!CudaInvoke.HasCuda)
                return;
            using (CudaHOG hog = new CudaHOG(new Size(64, 128), new Size(16, 16), new Size(8, 8), new Size(8, 8),
                    9))
            using (Mat pedestrianDescriptor = hog.GetDefaultPeopleDetector())
            using (Mat image = EmguAssert.LoadMat("pedestrian.png"))
            {
                hog.SetSVMDetector(pedestrianDescriptor);
                //hog.GroupThreshold = 0;
                Stopwatch watch = Stopwatch.StartNew();
                Rectangle[] rects;
                using (GpuMat cudaImage = new GpuMat(image))
                using (GpuMat gpuBgra = new GpuMat())
                using (VectorOfRect vRect = new VectorOfRect())
                {
                    CudaInvoke.CvtColor(cudaImage, gpuBgra, ColorConversion.Bgr2Bgra);
                    hog.DetectMultiScale(gpuBgra, vRect);
                    rects = vRect.ToArray();
                }

                watch.Stop();

                EmguAssert.AreEqual(rects.Length, 1);

                foreach (Rectangle rect in rects)
                    CvInvoke.Rectangle(image, rect, new MCvScalar(0, 0, 255), 1);
                    //image.Draw(rect, new Bgr(Color.Red), 1);
                Trace.WriteLine(String.Format("HOG detection time: {0} ms", watch.ElapsedMilliseconds));

                //ImageViewer.Show(image, String.Format("Detection Time: {0}ms", watch.ElapsedMilliseconds));
            }

        }

        [Test]
        public void TestHOG2()
        {
            if (!CudaInvoke.HasCuda)
                return;
            using (CudaHOG hog = new CudaHOG(
                    new Size(48, 96), //winSize
                    new Size(16, 16), //blockSize
                    new Size(8, 8), //blockStride
                    new Size(8, 8) //cellSize
                ))
            using (Mat pedestrianDescriptor = hog.GetDefaultPeopleDetector())
            using (Mat image = EmguAssert.LoadMat("pedestrian.png"))
            {
                //float[] pedestrianDescriptor = CudaHOGDescriptor.GetPeopleDetector48x96();
                hog.SetSVMDetector(pedestrianDescriptor);

                Stopwatch watch = Stopwatch.StartNew();
                Rectangle[] rects;
                using (GpuMat cudaImage = new GpuMat(image))
                using (GpuMat gpuBgra = new GpuMat())
                using (VectorOfRect vRect = new VectorOfRect())
                {
                    CudaInvoke.CvtColor(cudaImage, gpuBgra, ColorConversion.Bgr2Bgra);
                    hog.DetectMultiScale(gpuBgra, vRect);
                    rects = vRect.ToArray();
                }

                watch.Stop();

                //Assert.AreEqual(1, rects.Length);

                foreach (Rectangle rect in rects)
                    CvInvoke.Rectangle(image, rect, new MCvScalar(0,0,255), 1);
                    //image.Draw(rect, new Bgr(Color.Red), 1);
                Trace.WriteLine(String.Format("HOG detection time: {0} ms", watch.ElapsedMilliseconds));

                //ImageViewer.Show(image, String.Format("Detection Time: {0}ms", watch.ElapsedMilliseconds));
            }

        }

        [Test]
        public void TestCudaReduce()
        {
            if (!CudaInvoke.HasCuda)
                return;
            using (Mat img = new Mat(480, 320, DepthType.Cv8U, 3))
            {
                CvInvoke.Randu(img, new MCvScalar(0, 0, 0), new MCvScalar(255, 255, 255));
                //img.SetRandUniform(new MCvScalar(0, 0, 0), new MCvScalar(255, 255, 255));
                using (GpuMat cudaImage = new GpuMat(img))
                using (GpuMat reduced = new GpuMat())
                {
                    CudaInvoke.Reduce(cudaImage, reduced, CvEnum.ReduceDimension.SingleRow,
                        CvEnum.ReduceType.ReduceAvg);
                }
            }
        }

        [Test]
        public void TestErodeDilate()
        {
            if (!CudaInvoke.HasCuda)
                return;

            int morphIter = 2;
            //Image<Gray, Byte> image = new Image<Gray, byte>(640, 320);
            //image.Draw(new CircleF(new PointF(200, 200), 30), new Gray(255.0), 4);
            Mat image = new Mat(640, 320, DepthType.Cv8U, 1);
            //A new Mat is not zero-initialized; leftover memory makes the CPU/GPU border handling differ.
            image.SetTo(new MCvScalar(0));
            CvInvoke.Circle(image, new Point(200, 200), 30, new MCvScalar(255), 4);

            Size ksize = new Size(morphIter * 2 + 1, morphIter * 2 + 1);

            using (GpuMat cudaImage = new GpuMat(image))
            using (GpuMat cudaTemp = new GpuMat())
            using (Stream stream = new Stream())
            using (CudaBoxMaxFilter dilate = new CudaBoxMaxFilter(DepthType.Cv8U, 1, ksize, new Point(-1, -1),
                CvEnum.BorderType.Default, new MCvScalar()))
            using (CudaBoxMinFilter erode = new CudaBoxMinFilter(DepthType.Cv8U, 1, ksize, new Point(-1, -1),
                CvEnum.BorderType.Default, new MCvScalar()))
            {
                //run the GPU version asyncrhonously with stream
                erode.Apply(cudaImage, cudaTemp, stream);
                dilate.Apply(cudaTemp, cudaImage, stream);

                //run the CPU version in parallel to the gpu version.
                using (Mat temp = new Mat())
                {
                    CvInvoke.Erode(image, temp, null, new Point(-1, -1), morphIter, CvEnum.BorderType.Constant,
                        new MCvScalar());
                    CvInvoke.Dilate(temp, image, null, new Point(-1, -1), morphIter, CvEnum.BorderType.Constant,
                        new MCvScalar());
                }

                //syncrhonize with the GPU version
                stream.WaitForCompletion();

                EmguAssert.IsTrue(cudaImage.ToMat().Equals(image));
            }

        }

#if NONFREE
        [Test]
        public void TestCudaSURFKeypointDetection()
        {
            if (CudaInvoke.HasCuda)
            {
                Image<Gray, byte> image = new Image<Gray, byte>(200, 100);
                image.SetRandUniform(new MCvScalar(), new MCvScalar(255));
                GpuMat gpuMat = new GpuMat(image);

                EmguAssert.IsTrue(gpuMat.ToMat().Equals(image.Mat));

                CudaSURF cudaSurf = new CudaSURF(100.0f, 2, 4, false, 0.01f, false);
                GpuMat cudaKpts = cudaSurf.DetectKeyPointsRaw(gpuMat, null);
                VectorOfKeyPoint kpts = new VectorOfKeyPoint();
                cudaSurf.DownloadKeypoints(cudaKpts, kpts);
            }
        }
#endif

        [Test]
        public void TestCudaFASTDetector()
        {
            if (!CudaInvoke.HasCuda)
                return;
            using (Mat img = EmguAssert.LoadMat("box.png", ImreadModes.Grayscale))
            using (GpuMat grayCudaImage = new GpuMat(img))
            using (CudaFastFeatureDetector featureDetector =
                new CudaFastFeatureDetector(10, true, FastFeatureDetector.DetectorType.Type9_16, 1000))
            using (VectorOfKeyPoint kpts = new VectorOfKeyPoint())
            using (GpuMat keyPointsMat = new GpuMat())
            {
                featureDetector.DetectAsync(grayCudaImage, keyPointsMat);
                featureDetector.Convert(keyPointsMat, kpts);
                //featureDetector.DetectKeyPointsRaw(grayCudaImage, null, keyPointsMat);

                //featureDetector.DownloadKeypoints(keyPointsMat, kpts);

                foreach (MKeyPoint kpt in kpts.ToArray())
                {
                    CvInvoke.Circle(img, Point.Round(kpt.Point), 3, new MCvScalar(0, 255, 0), 1);
                    //img.Draw(new CircleF(kpt.Point, 3.0f), new Bgr(0, 255, 0), 1);
                }

                //ImageViewer.Show(img);
            }
        }

        [Test]
        public void TestCudaOrbDetector()
        {
            if (!CudaInvoke.HasCuda)
                return;
            using (Mat img = EmguAssert.LoadMat("box.png", ImreadModes.Grayscale))
            using (GpuMat grayCudaImage = new GpuMat(img))
            using (CudaORBDetector detector = new CudaORBDetector(500))
            using (VectorOfKeyPoint kpts = new VectorOfKeyPoint())
            using (GpuMat keyPointMat = new GpuMat())
            using (GpuMat descriptorMat = new GpuMat())
            {
                //Async version
                detector.DetectAsync(grayCudaImage, keyPointMat);
                detector.Convert(keyPointMat, kpts);

                foreach (MKeyPoint kpt in kpts.ToArray())
                {
                    CvInvoke.Circle(img, Point.Round(kpt.Point), 3, new MCvScalar(0, 255, 0), 1);
                    //img.Draw(new CircleF(kpt.Point, 3.0f), new Bgr(0, 255, 0), 1);
                }

                //sync version
                detector.DetectRaw(grayCudaImage, kpts);

                //ImageViewer.Show(img);
            }
        }

        [Test]
        public void TestCudaPyr()
        {
            if (!CudaInvoke.HasCuda)
                return;
            //Image<Gray, Byte> img = new Image<Gray, byte>(640, 480);
            Mat img = new Mat(640, 480, DepthType.Cv8U, 3);
            CvInvoke.Randu(img, new MCvScalar(), new MCvScalar(255, 255, 255));
            //img.SetRandUniform(new MCvScalar(), new MCvScalar(255, 255, 255));
            Mat down = new Mat();
            Mat up = new Mat();
            CvInvoke.PyrDown(img, down);
            CvInvoke.PyrUp(down, up);
            //Image<Gray, Byte> down = img.PyrDown();
            //Image<Gray, Byte> up = down.PyrUp();

            GpuMat gImg = new GpuMat(img);
            GpuMat gDown = new GpuMat();
            GpuMat gUp = new GpuMat();
            CudaInvoke.PyrDown(gImg, gDown, null);
            CudaInvoke.PyrUp(gDown, gUp, null);

            Mat gDownCpu = new Mat();
            gDown.Download(gDownCpu);
            Mat gUpCpu = new Mat();
            gUp.Download(gUpCpu);

            CvInvoke.AbsDiff(down, gDownCpu, down);
            CvInvoke.AbsDiff(up, gUpCpu, up);
            double[] minVals, maxVals;
            Point[] minLocs, maxLocs;
            down.MinMax(out minVals, out maxVals, out minLocs, out maxLocs);
            double maxVal = 0.0;
            for (int i = 0; i < maxVals.Length; i++)
            {
                if (maxVals[i] > maxVal)
                    maxVal = maxVals[i];
            }

            Trace.WriteLine(String.Format("Max diff: {0}", maxVal));
            EmguAssert.IsTrue(maxVal <= 1.0);
            //Assert.LessOrEqual(maxVal, 1.0);

            up.MinMax(out minVals, out maxVals, out minLocs, out maxLocs);
            maxVal = 0.0;
            for (int i = 0; i < maxVals.Length; i++)
            {
                if (maxVals[i] > maxVal)
                    maxVal = maxVals[i];
            }

            Trace.WriteLine(String.Format("Max diff: {0}", maxVal));
            EmguAssert.IsTrue(maxVal <= 1.0);
            //Assert.LessOrEqual(maxVal, 1.0);
        }


        [Test]
        public void TestMatchTemplate()
        {
            if (!CudaInvoke.HasCuda)
                return;

            #region prepare synthetic image for testing

            int templWidth = 50;
            int templHeight = 50;
            Point templCenter = new Point(120, 100);

            //Create a random object
            Mat randomObj = new Mat(templWidth, templHeight, DepthType.Cv8U, 3);
            CvInvoke.Randu(randomObj, new MCvScalar(), new MCvScalar(255, 255, 255));
            //randomObj.SetRandUniform(new MCvScalar(), new MCvScalar(255, 255, 255));

            //Draw the object in image1 center at templCenter;
            //Image<Bgr, Byte> img = new Image<Bgr, byte>(300, 200);
            Mat img = new Mat(300, 200, DepthType.Cv8U, 3);
            Rectangle objectLocation = new Rectangle(templCenter.X - (templWidth >> 1),
                templCenter.Y - (templHeight >> 1), templWidth, templHeight);
            using (Mat tmp = new Mat(img, objectLocation))
                randomObj.CopyTo(tmp);
            //img.ROI = objectLocation;
            //randomObj.Copy(img, null);
            //img.ROI = Rectangle.Empty;

            #endregion

            Mat match = new Mat();
            CvInvoke.MatchTemplate(img, randomObj, match, TemplateMatchingType.Sqdiff);
            //Image<Gray, Single> match = img.MatchTemplate(randomObj, Emgu.CV.CvEnum.TemplateMatchingType.Sqdiff);
            double[] minVal, maxVal;
            Point[] minLoc, maxLoc;
            match.MinMax(out minVal, out maxVal, out minLoc, out maxLoc);

            double gpuMinVal = 0, gpuMaxVal = 0;
            Point gpuMinLoc = Point.Empty, gpuMaxLoc = Point.Empty;
            GpuMat cudaImage = new GpuMat(img);
            GpuMat gpuRandomObj = new GpuMat(randomObj);
            GpuMat gpuMatch = new GpuMat();
            using (CudaTemplateMatching buffer =
                new CudaTemplateMatching(DepthType.Cv8U, 3, CvEnum.TemplateMatchingType.Sqdiff))
            using (Stream stream = new Stream())
            {
                buffer.Match(cudaImage, gpuRandomObj, gpuMatch, stream);
                //GpuInvoke.MatchTemplate(CudaImage, gpuRandomObj, gpuMatch, CvEnum.TM_TYPE.CV_TM_SQDIFF, buffer, stream);
                stream.WaitForCompletion();
                CudaInvoke.MinMaxLoc(gpuMatch, ref gpuMinVal, ref gpuMaxVal, ref gpuMinLoc, ref gpuMaxLoc, null);
            }

            EmguAssert.AreEqual(minLoc[0].X, templCenter.X - templWidth / 2);
            EmguAssert.AreEqual(minLoc[0].Y, templCenter.Y - templHeight / 2);
            EmguAssert.IsTrue(minLoc[0].Equals(gpuMinLoc));
            EmguAssert.IsTrue(maxLoc[0].Equals(gpuMaxLoc));

        }

        [Test]
        public void TestCudaRemap()
        {
            if (!CudaInvoke.HasCuda)
                return;
            Mat xmap = new Mat(2, 2, DepthType.Cv32F, 1);
            xmap.SetTo( new float[]
            {
                0.0f, 0.0f,
                1.0f, 1.0f
            });
            Mat ymap = new Mat(2, 2, DepthType.Cv32F, 1);
            ymap.SetTo( new float[]
                {
                    0.0f, 1.0f, 
                    0.0f, 1.0f
                });
            /*
            Image<Gray, float> xmap = new Image<Gray, float>(2, 2);
            xmap.Data[0, 0, 0] = 0;
            xmap.Data[0, 1, 0] = 0;
            xmap.Data[1, 0, 0] = 1;
            xmap.Data[1, 1, 0] = 1;
            Image<Gray, float> ymap = new Image<Gray, float>(2, 2);
            ymap.Data[0, 0, 0] = 0;
            ymap.Data[0, 1, 0] = 1;
            ymap.Data[1, 0, 0] = 0;
            ymap.Data[1, 1, 0] = 1;
            */

            Mat image = new Mat(2, 2, DepthType.Cv8U, 1);
            CvInvoke.Randn(image, new MCvScalar(), new MCvScalar(255));
            //Image<Gray, Byte> image = new Image<Gray, byte>(2, 2);
            //image.SetRandNormal(new MCvScalar(), new MCvScalar(255));

            using (GpuMat CudaImage = new GpuMat(image))
            using (GpuMat xCudaImage = new GpuMat(xmap))
            using (GpuMat yCudaImage = new GpuMat(ymap))
            using (GpuMat remapedImage = new GpuMat())
            {
                CudaInvoke.Remap(CudaImage, remapedImage, xCudaImage, yCudaImage, CvEnum.Inter.Cubic,
                    CvEnum.BorderType.Default, new MCvScalar(), null);
            }
        }

        [Test]
        public void TestCudaWarpPerspective()
        {
            if (!CudaInvoke.HasCuda)
                return;
            Mat transformation = new Mat(3, 3, DepthType.Cv32F, 1);
            transformation.SetTo(new MCvScalar());
            CvInvoke.SetIdentity(transformation, new MCvScalar(1.0));
            //transformation.SetIdentity();

            Mat image = new Mat(480, 320, DepthType.Cv8U, 1);
            CvInvoke.Randn(image, new MCvScalar(), new MCvScalar(255));
            //Image<Gray, byte> image = new Image<Gray, byte>(480, 320);
            //image.SetRandNormal(new MCvScalar(), new MCvScalar(255));

            using (GpuMat cudaImage = new GpuMat(image))
            using (GpuMat resultCudaImage = new GpuMat())
            {
                CudaInvoke.WarpPerspective(cudaImage, resultCudaImage, transformation, cudaImage.Size,
                    CvEnum.Inter.Cubic, CvEnum.BorderType.Default, new MCvScalar(), null);
            }
        }

        [Test]
        public void TestCudaPyrLKOpticalFlow()
        {
            if (!CudaInvoke.HasCuda)
                return;
            //Image<Gray, Byte> prevImg, currImg;
            //AutoTestVarious.OpticalFlowImage(out prevImg, out currImg);
            GpuMat[] images = OpticalFlowImage();
            Mat flow = new Mat();
            using (CudaDensePyrLKOpticalFlow opticalflow = new CudaDensePyrLKOpticalFlow(new Size(21, 21), 3, 30, false)
            )
            using (CudaSparsePyrLKOpticalFlow opticalFlowSparse = new CudaSparsePyrLKOpticalFlow(new Size(21, 21)))
            //using (CudaImage<Gray, Byte> prevGpu = new CudaImage<Gray, byte>(prevImg))
            //using (CudaImage<Gray, byte> currGpu = new CudaImage<Gray, byte>(currImg))
            using (GpuMat flowGpu = new GpuMat())
            using (VectorOfPointF prevPts = new VectorOfPointF())
            using (GpuMat currPtrsGpu = new GpuMat())
            using (GpuMat statusGpu = new GpuMat())
            {
                opticalflow.Calc(images[0], images[1], flowGpu);

                flowGpu.Download(flow);

                int pointsCount = 100;
                Size s = images[0].Size;
                PointF[] points = new PointF[pointsCount];
                Random r = new Random(1234);
                for (int i = 0; i < points.Length; i++)
                {
                    points[i] = new PointF(r.Next(s.Height), r.Next(s.Width));
                }

                prevPts.Push(points);
                using (GpuMat prevPtsGpu = new GpuMat(prevPts))
                    opticalFlowSparse.Calc(images[0], images[1], prevPtsGpu, currPtrsGpu, statusGpu);
            }

            for (int i = 0; i < images.Length; i++)
                images[i].Dispose();
        }

        [Test]
        public void TestCudaUploadDownload()
        {
            if (!CudaInvoke.HasCuda)
                return;

            Mat m = new Mat(new Size(480, 320), DepthType.Cv8U, 3);
            CvInvoke.Randu(m, new MCvScalar(), new MCvScalar(255, 255, 255));

            #region test for async download & upload

            Stream stream = new Stream();
            GpuMat gm1 = new GpuMat();
            gm1.Upload(m, stream);

            Mat m2 = new Mat();
            gm1.Download(m2, stream);

            stream.WaitForCompletion();
            EmguAssert.IsTrue(m.Equals(m2));

            #endregion

            #region test for blocking download & upload

            GpuMat gm2 = new GpuMat();
            gm2.Upload(m);
            Mat m3 = new Mat();
            gm2.Download(m3);
            EmguAssert.IsTrue(m.Equals(m3));

            #endregion
        }


        [Test]
        public void TestCudaBroxOpticalFlow()
        {
            if (!CudaInvoke.HasCuda)
                return;

            //Image<Gray, Byte> prevImg, currImg;
            //AutoTestVarious.OpticalFlowImage(out prevImg, out currImg);
            GpuMat[] images = OpticalFlowImage();
            // Brox optical flow requires CV_32FC1 input
            for (int i = 0; i < images.Length; i++)
            {
                GpuMat img32F = new GpuMat();
                images[i].ConvertTo(img32F, DepthType.Cv32F, 1.0 / 255, 0, null);
                images[i].Dispose();
                images[i] = img32F;
            }
            Mat flow = new Mat();
            CudaBroxOpticalFlow opticalflow = new CudaBroxOpticalFlow();
            //using (CudaImage<Gray, float> prevGpu = new CudaImage<Gray, float>(prevImg.Convert<Gray, float>()))
            //using (CudaImage<Gray, float> currGpu = new CudaImage<Gray, float>(currImg.Convert<Gray, float>()))
            using (GpuMat flowGpu = new GpuMat())
            {
                opticalflow.Calc(images[0], images[1], flowGpu);

                flowGpu.Download(flow);
            }

            for (int i = 0; i < images.Length; i++)
                images[i].Dispose();
        }


        [Test]
        public void TestBilaterialFilter()
        {
            if (!CudaInvoke.HasCuda)
                return;
            Mat img = EmguAssert.LoadMat("pedestrian.png");
            Mat gray = new Mat();
            CvInvoke.CvtColor(img, gray, ColorConversion.Bgr2Gray);
            //Image<Gray, byte> gray = img.Convert<Gray, Byte>();
            GpuMat cudaImage = new GpuMat(gray);
            GpuMat gpuBilaterial = new GpuMat();
            CudaInvoke.BilateralFilter(cudaImage, gpuBilaterial, 7, 5, 5, CvEnum.BorderType.Default, null);

            //Emgu.CV.WinForms.ImageViewer.Show(gray.ConcateHorizontal(gpuBilaterial.ToImage()));

        }

#if CUDACODEC
        [Test]
        public void TestCudaVideoWriter()
        {
           if (CudaInvoke.HasCuda)
           {
              using (CudaVideoWriter writer = new CudaVideoWriter("cudavideo.avi", new Size(640, 480), 24))
              {
                 using (GpuMat m1 = new GpuMat(480, 640, DepthType.Cv8U, 3))
                    writer.Write(m1, false);
                 using (GpuMat m2 = new GpuMat(480, 640, DepthType.Cv8U, 3))
                    writer.Write(m2, true);
              }
           }
        }

        [Test]
        public void TestCudaVideoReader()
        {
            int numberOfFrames = 10;
            int width = 640;
            int height = 480;
            String fileName = AutoTestVarious.GetTempFileName() + ".avi";

            Image<Bgr, Byte>[] images = new Image<Bgr, byte>[numberOfFrames];
            for (int i = 0; i < images.Length; i++)
            {
                images[i] = new Image<Bgr, byte>(width, height);
                images[i].SetRandUniform(new MCvScalar(), new MCvScalar(255, 255, 255));
            }

            int fourcc = VideoWriter.Fourcc('M', 'J', 'P', 'G');
            Backend[] backends = CvInvoke.WriterBackends;
            int backend_idx = 0; //any backend;
            foreach (Backend be in backends)
            {
                if (be.Name.Equals("CV_MJPEG"))
                {
                    backend_idx = be.ID;
                    break;
                }
            }

            //using (VideoWriter writer = new VideoWriter(fileName, VideoWriter.Fourcc('H', '2', '6', '4'), 5, new Size(width, height), true))
            //using (VideoWriter writer = new VideoWriter(fileName, VideoWriter.Fourcc('M', 'J', 'P', 'G'), 5, new Size(width, height), true))
            //using (VideoWriter writer = new VideoWriter(fileName, VideoWriter.Fourcc('X', '2', '6', '4'), 5, new Size(width, height), true))
            //using (VideoWriter writer = new VideoWriter(fileName, -1, 5, new Size( width, height ), true))
            using (VideoWriter writer =
 new VideoWriter(fileName, backend_idx, fourcc, 24, new Size(width, height), true))
            {
                //EmguAssert.IsTrue(writer.IsOpened);
                for (int i = 0; i < numberOfFrames; i++)
                {
                    writer.Write(images[i].Mat);
                }
            }

            FileInfo fi = new FileInfo(fileName);
            EmguAssert.IsTrue(fi.Exists && fi.Length != 0, "File should not be empty");

            using (CudaVideoReader reader = new CudaVideoReader(fileName))
            {
                var formatInfo = reader.Format;
                int count = 0;
                using (GpuMat frame = new GpuMat())
                    while (reader.NextFrame(frame))
                    {
                        EmguAssert.IsTrue(frame.Size.Width == width);
                        EmguAssert.IsTrue(frame.Size.Height == height);

                        count++;
                    }
                EmguAssert.IsTrue(numberOfFrames == count);
            }
            File.Delete(fi.FullName);
        }
#endif

        [Test]
        public void TestGEMM()
        {
            if (!CudaInvoke.HasCuda)
                return;
            Mat a = new Mat(3, 3, DepthType.Cv32F, 1);
            Mat b = new Mat(3, 3, DepthType.Cv32F, 1);
            Mat c = new Mat(3, 3, DepthType.Cv32F, 1);
            Mat d = new Mat(3, 3, DepthType.Cv32F, 1);
            GpuMat ga = new GpuMat();
            GpuMat gb = new GpuMat();
            GpuMat gc = new GpuMat();
            GpuMat gd = new GpuMat();
            ga.Upload(a);
            gb.Upload(b);
            gc.Upload(c);
            gd.Upload(d);

            CvInvoke.Gemm(a, b, 1.0, c, 0.0, d);
            CudaInvoke.Gemm(ga, gb, 1.0, gc, 0.0, gd);

        }

        [Test]
        public void TestHughCircle()
        {
            if (!CudaInvoke.HasCuda)
                return;
            Mat m = new Mat(480, 480, DepthType.Cv8U, 1);
            m.SetTo(new MCvScalar(0));
            CvInvoke.Circle(m, new Point(240, 240), 100, new MCvScalar(150), 10);
            GpuMat gm = new GpuMat();
            gm.Upload(m);
            using (CudaHoughCirclesDetector detector = new CudaHoughCirclesDetector(1, 30, 120, 30, 10, 400))
            using (GpuMat circlesGpu = new GpuMat())
            using (Mat circlesMat = new Mat())
            {
                detector.Detect(gm, circlesGpu);
                circlesGpu.Download(circlesMat);
                CircleF[] circles = new CircleF[circlesMat.Cols];
                GCHandle circlesHandle = GCHandle.Alloc(circles, GCHandleType.Pinned);
                Emgu.CV.Util.CvToolbox.Memcpy(circlesHandle.AddrOfPinnedObject(), circlesMat.DataPointer,
                    Marshal.SizeOf(typeof(CircleF)) * circles.Length);
                circlesHandle.Free();
                foreach (var circle in circles)
                {
                    CvInvoke.Circle(m, Point.Round(circle.Center), (int)circle.Radius, new MCvScalar(255));
                }
            }

        }

        [Test]
        public void TestCudaHoughCircle()
        {
            if (!CudaInvoke.HasCuda)
                return;
            Mat m = new Mat(480, 480, DepthType.Cv8U, 1);
            m.SetTo(new MCvScalar(0));
            CvInvoke.Circle(m, new Point(240, 240), 100, new MCvScalar(150), 10);
            GpuMat gm = new GpuMat();
            gm.Upload(m);
            using (CudaHoughCirclesDetector detector = new CudaHoughCirclesDetector(1, 30, 120, 30, 10, 400))
            {
                CircleF[] circles = detector.Detect(gm);
                foreach (var circle in circles)
                {
                    CvInvoke.Circle(m, Point.Round(circle.Center), (int)circle.Radius, new MCvScalar(255));
                }
            }



        }

        [Test]
        public void TestBruteForceHammingDistance()
        {
            if (!CudaInvoke.HasCuda)
                return;

            Mat box = EmguAssert.LoadMat("box.png");
            FastFeatureDetector fast = new FastFeatureDetector(100, true);
            BriefDescriptorExtractor brief = new BriefDescriptorExtractor(32);

            #region extract features from the object image

            Stopwatch stopwatch = Stopwatch.StartNew();
            VectorOfKeyPoint modelKeypoints = new VectorOfKeyPoint();
            fast.DetectRaw(box, modelKeypoints);
            Mat modelDescriptors = new Mat();
            brief.Compute(box, modelKeypoints, modelDescriptors);
            stopwatch.Stop();
            Trace.WriteLine(String.Format("Time to extract feature from model: {0} milli-sec",
                stopwatch.ElapsedMilliseconds));

            #endregion

            Mat observedImage = EmguAssert.LoadMat("box_in_scene.png", ImreadModes.Grayscale);

            #region extract features from the observed image

            stopwatch.Reset();
            stopwatch.Start();
            VectorOfKeyPoint observedKeypoints = new VectorOfKeyPoint();
            fast.DetectRaw(observedImage, observedKeypoints);
            Mat observedDescriptors = new Mat();
            brief.Compute(observedImage, observedKeypoints, observedDescriptors);
            stopwatch.Stop();
            Trace.WriteLine(String.Format("Time to extract feature from image: {0} milli-sec",
                stopwatch.ElapsedMilliseconds));

            #endregion

            Mat homography = null;
            using (GpuMat gpuModelDescriptors = new GpuMat(modelDescriptors)
            ) //initialization of GPU code might took longer time.
            {
                stopwatch.Reset();
                stopwatch.Start();
                CudaBFMatcher hammingMatcher = new CudaBFMatcher(DistanceType.Hamming);

                //BFMatcher hammingMatcher = new BFMatcher(BFMatcher.DistanceType.Hamming, modelDescriptors);
                int k = 2;
                Mat trainIdx = new Mat(observedKeypoints.Size, k, DepthType.Cv32S , 1);
                Mat distance = new Mat(trainIdx.Size, DepthType.Cv32F, 1);

                using (GpuMat gpuObservedDescriptors = new GpuMat(observedDescriptors))
                //using (GpuMat<int> gpuTrainIdx = new GpuMat<int>(trainIdx.Rows, trainIdx.Cols, 1, true))
                //using (GpuMat<float> gpuDistance = new GpuMat<float>(distance.Rows, distance.Cols, 1, true))
                using (VectorOfVectorOfDMatch matches = new VectorOfVectorOfDMatch())
                {
                    Stopwatch w2 = Stopwatch.StartNew();
                    //hammingMatcher.KnnMatch(gpuObservedDescriptors, gpuModelDescriptors, matches, k);
                    hammingMatcher.KnnMatch(gpuObservedDescriptors, gpuModelDescriptors, matches, k, null, true);
                    w2.Stop();
                    Trace.WriteLine(String.Format(
                        "Time for feature matching (excluding data transfer): {0} milli-sec",
                        w2.ElapsedMilliseconds));
                    //gpuTrainIdx.Download(trainIdx);
                    //gpuDistance.Download(distance);


                    Mat mask = new Mat(distance.Rows, 1, DepthType.Cv8U, 1);
                    mask.SetTo(new MCvScalar(255));
                    FeaturesToolbox.VoteForUniqueness(matches, 0.8, mask);

                    int nonZeroCount = CvInvoke.CountNonZero(mask);
                    if (nonZeroCount >= 4)
                    {
                        nonZeroCount = FeaturesToolbox.VoteForSizeAndOrientation(modelKeypoints,
                            observedKeypoints,
                            matches, mask, 1.5, 20);
                        if (nonZeroCount >= 4)
                            homography = FeaturesToolbox.GetHomographyMatrixFromMatchedFeatures(modelKeypoints,
                                observedKeypoints, matches, mask, 2);
                        nonZeroCount = CvInvoke.CountNonZero(mask);
                    }

                    stopwatch.Stop();
                    Trace.WriteLine(String.Format(
                        "Time for feature matching (including data transfer): {0} milli-sec",
                        stopwatch.ElapsedMilliseconds));
                }
            }

            if (homography != null)
            {
                //Rectangle rect = box.ROI;
                Rectangle rect = new Rectangle(Point.Empty, box.Size);
                PointF[] pts = new PointF[]
                {
                        new PointF(rect.Left, rect.Bottom),
                        new PointF(rect.Right, rect.Bottom),
                        new PointF(rect.Right, rect.Top),
                        new PointF(rect.Left, rect.Top)
                };

                PointF[] points = CvInvoke.PerspectiveTransform(pts, homography);
                //homography.ProjectPoints(points);

                //Merge the object image and the observed image into one big image for display.
                //VConcat requires both images to have the same width, pad the narrower one.
                Mat res = new Mat();
                int width = Math.Max(box.Width, observedImage.Width);
                using (Mat boxPadded = new Mat())
                using (Mat observedPadded = new Mat())
                {
                    CvInvoke.CopyMakeBorder(box, boxPadded, 0, 0, 0, width - box.Width, BorderType.Constant, new MCvScalar());
                    CvInvoke.CopyMakeBorder(observedImage, observedPadded, 0, 0, 0, width - observedImage.Width, BorderType.Constant, new MCvScalar());
                    CvInvoke.VConcat(boxPadded, observedPadded, res);
                }
                //Image<Gray, Byte> res = box.ConcateVertical(observedImage);

                for (int i = 0; i < points.Length; i++)
                    points[i].Y += box.Height;
                CvInvoke.Polylines(
                    res, 
                    Array.ConvertAll<PointF, Point>(points, Point.Round), 
                    true, 
                    new MCvScalar(255.0), 
                    5);
                //res.DrawPolyline(Array.ConvertAll<PointF, Point>(points, Point.Round), true, new Gray(255.0), 5);
                //ImageViewer.Show(res);
            }

        }

        public GpuMat[] OpticalFlowImage()
        {
            Mat[] images = AutoTestOpticalFlow.OpticalFlowImage();
            GpuMat[] gmats = new GpuMat[images.Length];
            for (int i = 0; i < images.Length; i++)
            {
                GpuMat g = new GpuMat();
                g.Upload(images[i]);
                images[i].Dispose();
                gmats[i] = g;
            }

            return gmats;

        }

        [Test]
        public void TestNVidiaOpticalFlow_1_0()
        {
            if (!CudaInvoke.HasCuda)
                return;
            // The NVIDIA Optical Flow runtime dlopens libnvidia-opticalflow.so.1 and the
            // libcuda.so dev symlink; skip when either cannot be loaded (e.g. under WSL the
            // driver only registers libcuda.so.1).
            if (System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(OSPlatform.Linux)
                && !(System.Runtime.InteropServices.NativeLibrary.TryLoad("libnvidia-opticalflow.so.1", out _)
                     && System.Runtime.InteropServices.NativeLibrary.TryLoad("libcuda.so", out _)))
                return;
            int cudaDevice = CudaInvoke.GetDevice();
            using (CudaDeviceInfo deviceInfo = new CudaDeviceInfo(cudaDevice))
            {
                if (deviceInfo.CudaComputeCapability < new Version(7, 5))
                    return;
            }
            GpuMat[] images = OpticalFlowImage();
            GpuMat result = new GpuMat();

            Stopwatch watch = Stopwatch.StartNew();
            NvidiaOpticalFlow_1_0 flow = new NvidiaOpticalFlow_1_0(images[0].Size);

            flow.Calc(images[0], images[1], result);

            watch.Stop();
            EmguAssert.WriteLine(String.Format(
                "Time: {0} milliseconds",
                watch.ElapsedMilliseconds));
            for (int i = 0; i < images.Length; i++)
            {
                images[i].Dispose();
            }
        }

        [Test]
        public void TestNVidiaOpticalFlow_2_0()
        {
            if (!CudaInvoke.HasCuda)
                return;
            // The NVIDIA Optical Flow runtime dlopens libnvidia-opticalflow.so.1 and the
            // libcuda.so dev symlink; skip when either cannot be loaded (e.g. under WSL the
            // driver only registers libcuda.so.1).
            if (System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(OSPlatform.Linux)
                && !(System.Runtime.InteropServices.NativeLibrary.TryLoad("libnvidia-opticalflow.so.1", out _)
                     && System.Runtime.InteropServices.NativeLibrary.TryLoad("libcuda.so", out _)))
                return;
            int cudaDevice = CudaInvoke.GetDevice();
            using (CudaDeviceInfo deviceInfo = new CudaDeviceInfo(cudaDevice))
            {
                if (deviceInfo.CudaComputeCapability < new Version(7, 5))
                    return;
            }
            GpuMat[] images = OpticalFlowImage();
            GpuMat flow = new GpuMat();
            GpuMat floatFlow = new GpuMat();
            Stopwatch watch = Stopwatch.StartNew();
            NvidiaOpticalFlow_2_0 nof = new NvidiaOpticalFlow_2_0(images[0].Size);

            nof.Calc(images[0], images[1], flow);
            nof.ConvertToFloat(flow, floatFlow);

            watch.Stop();
            EmguAssert.WriteLine(String.Format(
                "Time: {0} milliseconds",
                watch.ElapsedMilliseconds));
            for (int i = 0; i < images.Length; i++)
            {
                images[i].Dispose();
            }
        }

        [Test]
        public void TestCLAHE()
        {
            if (!CudaInvoke.HasCuda)
                return;
            using (Mat image = EmguAssert.LoadMat("lena.jpg", ImreadModes.ColorBgr))
            using (Mat result = new Mat())
            {
                for (int i = 0; i <= 1000; i++)
                {
                    using (CudaClahe clahe = new Emgu.CV.Cuda.CudaClahe(10, new System.Drawing.Size(8, 8)))
                    using (GpuMat gMat = new GpuMat())
                    using (GpuMat gMatLab = new GpuMat())
                    using (VectorOfGpuMat vectorOfGMats = new VectorOfGpuMat(3))
                    using (GpuMat gMatOut = new GpuMat())
                    {
                        gMat.Upload(image);
                        CudaInvoke.CvtColor(gMat, gMatLab, Emgu.CV.CvEnum.ColorConversion.Bgr2Lab, 0);
                        CudaInvoke.Split(gMatLab, vectorOfGMats);
                        clahe.Apply(vectorOfGMats[0], gMatOut);
                        gMatOut.CopyTo(vectorOfGMats[0]);
                        CudaInvoke.Merge(vectorOfGMats, gMatLab);
                        CudaInvoke.CvtColor(gMatLab, gMat, Emgu.CV.CvEnum.ColorConversion.Lab2Bgr, 0);
                        gMat.Download(result);
                    }
                }
            }
        }

        [Test]
        public void TestPerformanceConvlution()
        {
            if (!CudaInvoke.HasCuda)
                return;
            Mat ImageMat1 = EmguAssert.LoadMat("lena.jpg", ImreadModes.Grayscale);
            ImageMat1.ConvertTo(ImageMat1, DepthType.Cv32F);
            GpuMat ImageGpuMa1 = new GpuMat();
            ImageGpuMa1.Upload(ImageMat1);
            filter2d(ImageMat1);
            cuda_convolve(ImageGpuMa1);
        }
        public Mat filter2d(Mat imgMat1)
        {
            //image dimensions are (w=784,h=565)
            Size s1 = new Size(imgMat1.Cols, imgMat1.Rows);
            Mat dst = new Mat(s1, DepthType.Cv32F, 1);
            Point o = new Point(-1, -1);
            Mat kernel = (Mat.Ones(3, 3, DepthType.Cv32F, 1)) / 9;
            int iteration = 1000;//p is iteration for running each function

            CvInvoke.Filter2D(imgMat1, dst, kernel, o);

            Stopwatch stopwatch3 = new Stopwatch();
            stopwatch3.Start();
            for (int i = 0; i < iteration; i++)
            {
                CvInvoke.Filter2D(imgMat1, dst, kernel, o);
            }
            stopwatch3.Stop();
            Console.WriteLine("Elapsed Time is {0} ms", stopwatch3.ElapsedMilliseconds);

            return imgMat1;
        }
        public GpuMat cuda_convolve(GpuMat imgGPUMat1)
        {
            //image dimensions are (w=784,h=565)
            Mat kernel = (Mat.Ones(3, 3, DepthType.Cv32F, 1)) / 9;
            GpuMat gKernel = new GpuMat();
            gKernel.Upload(kernel);
            GpuMat imgGPUMat3 = new GpuMat();
            CudaConvolution l = new CudaConvolution(imgGPUMat1.Size);
            int iteration = 1000;//p is iteration for running each function
            l.Convolve(imgGPUMat1, kernel, imgGPUMat3, false);

            Stopwatch stopwatch3 = new Stopwatch();
            stopwatch3.Start();
            for (int i = 0; i < iteration; i++)
            {
                l.Convolve(imgGPUMat1, kernel, imgGPUMat3, false);
            }
            stopwatch3.Stop();
            Console.WriteLine("Elapsed Time is {0} ms", stopwatch3.ElapsedMilliseconds);

            return imgGPUMat3;
        }

        private static Mat RandomMat(int rows, int cols, DepthType depth, int channels, double low, double high)
        {
            Mat m = new Mat(rows, cols, depth, channels);
            CvInvoke.Randu(m, new MCvScalar(low, low, low, low), new MCvScalar(high, high, high, high));
            return m;
        }

        private static double MaxAbsDiff(IInputArray a, IInputArray b)
        {
            using (Mat diff = new Mat())
            {
                CvInvoke.AbsDiff(a, b, diff);
                using (Mat flat = diff.Reshape(1))
                {
                    double min = 0, max = 0;
                    Point minLoc = new Point(), maxLoc = new Point();
                    CvInvoke.MinMaxLoc(flat, ref min, ref max, ref minLoc, ref maxLoc);
                    return max;
                }
            }
        }

        [Test]
        public void TestCudaMinMax()
        {
            if (!CudaInvoke.HasCuda)
                return;
            foreach (DepthType depth in new DepthType[] { DepthType.Cv8U, DepthType.Cv16S, DepthType.Cv32F, DepthType.Cv64F })
            {
                using (Mat m = RandomMat(123, 217, depth, 1, 0, 200))
                using (Mat mask = new Mat(m.Size, DepthType.Cv8U, 1))
                using (GpuMat g = new GpuMat(m))
                using (GpuMat gMask = new GpuMat())
                {
                    mask.SetTo(new MCvScalar(0));
                    using (Mat roi = new Mat(mask, new Rectangle(10, 20, 100, 50)))
                        roi.SetTo(new MCvScalar(255));
                    gMask.Upload(mask);

                    double min = 0, max = 0;
                    Point minLoc = new Point(), maxLoc = new Point();
                    CvInvoke.MinMaxLoc(m, ref min, ref max, ref minLoc, ref maxLoc);
                    CudaInvoke.MinMax(g, out double gMin, out double gMax);
                    Assert.That(gMin, Is.EqualTo(min));
                    Assert.That(gMax, Is.EqualTo(max));

                    CvInvoke.MinMaxLoc(m, ref min, ref max, ref minLoc, ref maxLoc, mask);
                    CudaInvoke.MinMax(g, out gMin, out gMax, gMask);
                    Assert.That(gMin, Is.EqualTo(min));
                    Assert.That(gMax, Is.EqualTo(max));

                    //A mask of the wrong size
                    using (GpuMat badMask = new GpuMat(10, 10, DepthType.Cv8U, 1))
                        Assert.Throws<CvException>(() => CudaInvoke.MinMax(g, out gMin, out gMax, badMask));
                }
            }

            //More than one channel, and an empty source
            using (GpuMat color = new GpuMat(10, 10, DepthType.Cv8U, 3))
            using (GpuMat empty = new GpuMat())
            {
                Assert.Throws<CvException>(() => CudaInvoke.MinMax(color, out double a, out double b));
                Assert.Throws<CvException>(() => CudaInvoke.MinMax(empty, out double a, out double b));
            }
        }

        [Test]
        public void TestCudaScalarArithm()
        {
            if (!CudaInvoke.HasCuda)
                return;
            //The OpenCV *WithScalar functions (addWithScalar and so on) are the normal functions called with a scalar:
            //pass a ScalarArray as the second source.
            MCvScalar value = new MCvScalar(20, 35, 50);
            using (Mat m = RandomMat(96, 131, DepthType.Cv8U, 3, 0, 256))
            using (GpuMat g = new GpuMat(m))
            using (ScalarArray sa = new ScalarArray(value))
            using (Mat cpu = new Mat())
            using (GpuMat gpu = new GpuMat())
            using (Mat fromGpu = new Mat())
            using (Stream stream = new Stream())
            {
                Action<Action, Action<Stream>, String> check = (cpuOp, gpuOp, name) =>
                {
                    cpuOp();
                    gpuOp(null);
                    gpu.Download(fromGpu);
                    Assert.That(MaxAbsDiff(cpu, fromGpu), Is.LessThanOrEqualTo(1), name);
                    //The asynchronous version
                    gpu.SetTo(new MCvScalar(0));
                    gpuOp(stream);
                    stream.WaitForCompletion();
                    gpu.Download(fromGpu);
                    Assert.That(MaxAbsDiff(cpu, fromGpu), Is.LessThanOrEqualTo(1), name + " (stream)");
                };

                check(() => CvInvoke.Add(m, sa, cpu), st => CudaInvoke.Add(g, sa, gpu, null, DepthType.Default, st), "Add");
                check(() => CvInvoke.Subtract(m, sa, cpu), st => CudaInvoke.Subtract(g, sa, gpu, null, DepthType.Default, st), "Subtract");
                check(() => CvInvoke.Multiply(m, sa, cpu), st => CudaInvoke.Multiply(g, sa, gpu, 1.0, DepthType.Default, st), "Multiply");
                check(() => CvInvoke.Divide(m, sa, cpu), st => CudaInvoke.Divide(g, sa, gpu, 1.0, DepthType.Default, st), "Divide");
                check(() => CvInvoke.AbsDiff(m, sa, cpu), st => CudaInvoke.Absdiff(g, sa, gpu, st), "Absdiff");
                check(() => CvInvoke.BitwiseAnd(m, sa, cpu), st => CudaInvoke.BitwiseAnd(g, sa, gpu, null, st), "BitwiseAnd");
                check(() => CvInvoke.BitwiseOr(m, sa, cpu), st => CudaInvoke.BitwiseOr(g, sa, gpu, null, st), "BitwiseOr");
                check(() => CvInvoke.BitwiseXor(m, sa, cpu), st => CudaInvoke.BitwiseXor(g, sa, gpu, null, st), "BitwiseXor");
                check(() => CvInvoke.Compare(m, sa, cpu, CmpType.GreaterThan), st => CudaInvoke.Compare(g, sa, gpu, CmpType.GreaterThan, st), "Compare");

                //Min and Max with a scalar only support a single channel
                using (Mat m1 = RandomMat(96, 131, DepthType.Cv16S, 1, -500, 500))
                using (GpuMat g1 = new GpuMat(m1))
                using (ScalarArray sa1 = new ScalarArray(37))
                {
                    cpu.Create(m1.Rows, m1.Cols, DepthType.Cv16S, 1);
                    gpu.Create(m1.Rows, m1.Cols, DepthType.Cv16S, 1);
                    check(() => CvInvoke.Min(m1, sa1, cpu), st => CudaInvoke.Min(g1, sa1, gpu, st), "Min");
                    check(() => CvInvoke.Max(m1, sa1, cpu), st => CudaInvoke.Max(g1, sa1, gpu, st), "Max");
                    //The scalar first
                    check(() => CvInvoke.Subtract(sa1, m1, cpu), st => CudaInvoke.Subtract(sa1, g1, gpu, null, DepthType.Default, st), "Subtract (scalar first)");
                }

                //Sources that the scalar versions do not support. OpenCV only checks these in a debug build.
                using (GpuMat five = new GpuMat(8, 8, DepthType.Cv8U, 5))
                using (GpuMat two = new GpuMat(8, 8, DepthType.Cv8U, 2))
                using (GpuMat doubles = new GpuMat(8, 8, DepthType.Cv64F, 1))
                using (GpuMat half = new GpuMat(8, 8, DepthType.Cv16F, 1))
                using (GpuMat gray = new GpuMat(8, 8, DepthType.Cv8U, 1))
                using (GpuMat gMask = new GpuMat(8, 8, DepthType.Cv8U, 1))
                using (GpuMat dst = new GpuMat())
                {
                    gMask.SetTo(new MCvScalar(255));
                    Assert.Throws<CvException>(() => CudaInvoke.Min(g, sa, dst));
                    Assert.Throws<CvException>(() => CudaInvoke.Max(g, sa, dst));
                    Assert.Throws<CvException>(() => CudaInvoke.Min(half, sa, dst));
                    Assert.Throws<CvException>(() => CudaInvoke.Add(five, sa, dst));
                    Assert.Throws<CvException>(() => CudaInvoke.Subtract(five, sa, dst));
                    Assert.Throws<CvException>(() => CudaInvoke.Multiply(five, sa, dst));
                    Assert.Throws<CvException>(() => CudaInvoke.Divide(five, sa, dst));
                    Assert.Throws<CvException>(() => CudaInvoke.Absdiff(five, sa, dst));
                    Assert.Throws<CvException>(() => CudaInvoke.Compare(five, sa, dst, CmpType.Equal));
                    Assert.Throws<CvException>(() => CudaInvoke.Compare(gray, sa, dst, (CmpType)6));
                    Assert.Throws<CvException>(() => CudaInvoke.Compare(gray, gray, dst, (CmpType)(-1)));
                    Assert.Throws<CvException>(() => CudaInvoke.BitwiseAnd(two, sa, dst));
                    Assert.Throws<CvException>(() => CudaInvoke.BitwiseOr(five, sa, dst));
                    Assert.Throws<CvException>(() => CudaInvoke.BitwiseXor(doubles, sa, dst));
                    Assert.Throws<CvException>(() => CudaInvoke.BitwiseAnd(gray, sa, dst, gMask));
                    Assert.Throws<CvException>(() => CudaInvoke.Add(sa, sa, dst));
                }

                //With a mask and another depth for the result. The CUDA functions only take a mask with a single channel source.
                using (Mat gray = RandomMat(96, 131, DepthType.Cv8U, 1, 0, 256))
                using (GpuMat gGray = new GpuMat(gray))
                using (Mat mask = new Mat(gray.Size, DepthType.Cv8U, 1))
                using (GpuMat gMask = new GpuMat())
                {
                    mask.SetTo(new MCvScalar(0));
                    using (Mat roi = new Mat(mask, new Rectangle(5, 5, 60, 40)))
                        roi.SetTo(new MCvScalar(255));
                    gMask.Upload(mask);
                    cpu.Create(gray.Rows, gray.Cols, DepthType.Cv16S, 1);
                    cpu.SetTo(new MCvScalar(0));
                    gpu.Create(gray.Rows, gray.Cols, DepthType.Cv16S, 1);
                    gpu.SetTo(new MCvScalar(0));
                    CvInvoke.Add(gray, sa, cpu, mask, DepthType.Cv16S);
                    CudaInvoke.Add(gGray, sa, gpu, gMask, DepthType.Cv16S);
                    gpu.Download(fromGpu);
                    Assert.That(fromGpu.Depth, Is.EqualTo(DepthType.Cv16S));
                    Assert.That(MaxAbsDiff(cpu, fromGpu), Is.EqualTo(0));
                    Assert.Throws<CvException>(() => CudaInvoke.Add(g, sa, gpu, gMask));
                }
            }
        }

        [Test]
        public void TestCudaDFT()
        {
            if (!CudaInvoke.HasCuda)
                return;
            Size size = new Size(64, 48);
            using (Mat src = RandomMat(size.Height, size.Width, DepthType.Cv32F, 1, -1, 1))
            using (GpuMat gSrc = new GpuMat(src))
            using (GpuMat gSpectrum = new GpuMat())
            using (GpuMat gSpectrum2 = new GpuMat())
            using (GpuMat gBack = new GpuMat())
            using (Mat spectrum = new Mat())
            using (Mat spectrum2 = new Mat())
            using (Mat cpuSpectrum = new Mat())
            using (Mat back = new Mat())
            using (Stream stream = new Stream())
            using (CudaDFT forward = new CudaDFT(size))
            using (CudaDFT inverse = new CudaDFT(size, DxtType.Inverse | DxtType.ComplexInput | DxtType.RealOutput | DxtType.Scale))
            {
                Assert.That(forward.DftSize, Is.EqualTo(size));
                forward.Compute(gSrc, gSpectrum);
                gSpectrum.Download(spectrum);
                //A real source gives the packed spectrum: width / 2 + 1 columns
                Assert.That(spectrum.Size, Is.EqualTo(new Size(size.Width / 2 + 1, size.Height)));
                Assert.That(spectrum.NumberOfChannels, Is.EqualTo(2));

                //The same as the left part of the full spectrum from the CPU
                CvInvoke.Dft(src, cpuSpectrum, DxtType.ComplexOutput);
                using (Mat left = new Mat(cpuSpectrum, new Rectangle(0, 0, spectrum.Cols, spectrum.Rows)))
                    Assert.That(MaxAbsDiff(left, spectrum), Is.LessThan(1e-3));

                //The asynchronous version, run twice with the same plan
                for (int i = 0; i < 2; i++)
                {
                    forward.Compute(gSrc, gSpectrum2, stream);
                    stream.WaitForCompletion();
                    gSpectrum2.Download(spectrum2);
                    Assert.That(MaxAbsDiff(spectrum, spectrum2), Is.EqualTo(0));
                }

                //Back to the source
                inverse.Compute(gSpectrum, gBack);
                gBack.Download(back);
                Assert.That(back.Size, Is.EqualTo(size));
                Assert.That(MaxAbsDiff(src, back), Is.LessThan(1e-4));

                //A source smaller than the plan would be read past its end
                using (GpuMat small = new GpuMat(size.Height / 2, size.Width / 2, DepthType.Cv32F, 1))
                using (GpuMat smallSpectrum = new GpuMat(size.Height, 4, DepthType.Cv32F, 2))
                using (GpuMat empty = new GpuMat())
                using (GpuMat result = new GpuMat())
                {
                    Assert.Throws<CvException>(() => forward.Compute(small, result));
                    Assert.Throws<CvException>(() => forward.Compute(empty, result));
                    Assert.Throws<CvException>(() => inverse.Compute(smallSpectrum, result));
                    Assert.Throws<CvException>(() => CudaInvoke.Dft(small, result, size));
                }

                //The wrong type, and a source that does not match the ComplexInput flag
                using (GpuMat bytes = new GpuMat(size.Height, size.Width, DepthType.Cv8U, 1))
                using (GpuMat result = new GpuMat())
                {
                    Assert.Throws<CvException>(() => forward.Compute(bytes, result));
                    Assert.Throws<CvException>(() => forward.Compute(gSpectrum, result));
                    Assert.Throws<CvException>(() => inverse.Compute(gSrc, result));
                }
            }

            //Sizes and flags that are not supported
            Assert.Throws<CvException>(() => { using (CudaDFT d = new CudaDFT(new Size(0, 0))) { } });
            Assert.Throws<CvException>(() => { using (CudaDFT d = new CudaDFT(new Size(-4, 8))) { } });
            Assert.Throws<CvException>(() => { using (CudaDFT d = new CudaDFT(new Size(1, 1))) { } });
            Assert.Throws<CvException>(() => { using (CudaDFT d = new CudaDFT(new Size(8, 8), DxtType.RealOutput)) { } });

            //A single row and a single column
            foreach (Size lineSize in new Size[] { new Size(32, 1), new Size(1, 32) })
            {
                using (Mat line = RandomMat(lineSize.Height, lineSize.Width, DepthType.Cv32F, 1, -1, 1))
                using (GpuMat gLine = new GpuMat(line))
                using (GpuMat gResult = new GpuMat())
                using (Mat result = new Mat())
                using (Mat cpuResult = new Mat())
                using (CudaDFT d = new CudaDFT(lineSize))
                {
                    d.Compute(gLine, gResult);
                    gResult.Download(result);
                    CvInvoke.Dft(line, cpuResult, DxtType.ComplexOutput);
                    Assert.That(result.Total.ToInt32(), Is.EqualTo(17));
                    using (Mat a = result.Reshape(2, 1))
                    using (Mat b = cpuResult.Reshape(2, 1))
                    using (Mat bLeft = new Mat(b, new Rectangle(0, 0, 17, 1)))
                        Assert.That(MaxAbsDiff(a, bLeft), Is.LessThan(1e-3));
                }
            }
        }

        /// <summary>
        /// A random texture and the same texture shifted to the left, as a rectified stereo pair with one known disparity.
        /// </summary>
        private static void CreateStereoPair(Size size, int disparity, out Mat left, out Mat right)
        {
            using (Mat noise = RandomMat(size.Height / 4, (size.Width + disparity) / 4 + 1, DepthType.Cv8U, 1, 0, 256))
            using (Mat texture = new Mat())
            {
                CvInvoke.Resize(noise, texture, new Size(size.Width + disparity, size.Height), 0, 0, Inter.Cubic);
                using (Mat l = new Mat(texture, new Rectangle(0, 0, size.Width, size.Height)))
                using (Mat r = new Mat(texture, new Rectangle(disparity, 0, size.Width, size.Height)))
                {
                    left = l.Clone();
                    right = r.Clone();
                }
            }
        }

        /// <summary>
        /// The median of the disparity map, ignoring a border
        /// </summary>
        private static double MedianDisparity(Mat disparity, int border, double scale)
        {
            using (Mat d = new Mat())
            using (Mat roi = new Mat(disparity, new Rectangle(border, 8, disparity.Cols - border - 8, disparity.Rows - 16)))
            {
                roi.ConvertTo(d, DepthType.Cv32F, scale);
                float[] values = new float[d.Rows * d.Cols];
                using (Mat c = d.Clone())
                    Marshal.Copy(c.DataPointer, values, 0, values.Length);
                Array.Sort(values);
                return values[values.Length / 2];
            }
        }

        [Test]
        public void TestCudaStereoSGM()
        {
            if (!CudaInvoke.HasCuda)
                return;
            const int disparity = 24;
            CreateStereoPair(new Size(320, 240), disparity, out Mat left, out Mat right);
            using (left)
            using (right)
            using (GpuMat gLeft = new GpuMat(left))
            using (GpuMat gRight = new GpuMat(right))
            using (GpuMat gDisparity = new GpuMat())
            using (Mat disp = new Mat())
            using (Stream stream = new Stream())
            {
                foreach (CudaStereoSGM.ModeType mode in new CudaStereoSGM.ModeType[] { CudaStereoSGM.ModeType.HH4, CudaStereoSGM.ModeType.HH })
                    foreach (int numDisparities in new int[] { 64, 128, 256 })
                        using (CudaStereoSGM sgm = new CudaStereoSGM(0, numDisparities, 10, 120, 5, mode))
                        {
                            Assert.That(sgm.NumDisparities, Is.EqualTo(numDisparities));
                            Assert.That(sgm.Mode, Is.EqualTo(mode));
                            sgm.FindStereoCorrespondence(gLeft, gRight, gDisparity);
                            gDisparity.Download(disp);
                            Assert.That(disp.Size, Is.EqualTo(left.Size));
                            Assert.That(disp.Depth, Is.EqualTo(DepthType.Cv16S));
                            //4 fractional bits
                            Assert.That(MedianDisparity(disp, disparity + 8, 1.0 / 16), Is.EqualTo(disparity).Within(1.0), String.Format("{0}, {1}", mode, numDisparities));

                            sgm.FindStereoCorrespondence(gLeft, gRight, gDisparity, stream);
                            stream.WaitForCompletion();
                            gDisparity.Download(disp);
                            Assert.That(MedianDisparity(disp, disparity + 8, 1.0 / 16), Is.EqualTo(disparity).Within(1.0));
                        }

                using (CudaStereoSGM sgm = new CudaStereoSGM())
                {
                    Assert.That(sgm.MinDisparity, Is.EqualTo(0));
                    Assert.That(sgm.NumDisparities, Is.EqualTo(128));
                    Assert.That(sgm.P1, Is.EqualTo(10));
                    Assert.That(sgm.P2, Is.EqualTo(120));
                    Assert.That(sgm.UniquenessRatio, Is.EqualTo(5));
                    Assert.That(sgm.Mode, Is.EqualTo(CudaStereoSGM.ModeType.HH4));
                    sgm.P1 = 8;
                    sgm.P2 = 100;
                    sgm.UniquenessRatio = 10;
                    Assert.That(sgm.P1, Is.EqualTo(8));
                    Assert.That(sgm.P2, Is.EqualTo(100));
                    Assert.That(sgm.UniquenessRatio, Is.EqualTo(10));

                    //16-bit images
                    using (GpuMat gLeft16 = new GpuMat())
                    using (GpuMat gRight16 = new GpuMat())
                    {
                        gLeft.ConvertTo(gLeft16, DepthType.Cv16U, 256);
                        gRight.ConvertTo(gRight16, DepthType.Cv16U, 256);
                        sgm.FindStereoCorrespondence(gLeft16, gRight16, gDisparity);
                        gDisparity.Download(disp);
                        Assert.That(MedianDisparity(disp, disparity + 8, 1.0 / 16), Is.EqualTo(disparity).Within(1.0));
                    }

                    //Images on the host, of the wrong type, of different sizes, and empty
                    using (GpuMat gColor = new GpuMat(left.Rows, left.Cols, DepthType.Cv8U, 3))
                    using (GpuMat gFloat = new GpuMat(left.Rows, left.Cols, DepthType.Cv32F, 1))
                    using (GpuMat gSmall = new GpuMat(left.Rows / 2, left.Cols / 2, DepthType.Cv8U, 1))
                    using (GpuMat gEmpty = new GpuMat())
                    {
                        Assert.Throws<CvException>(() => sgm.FindStereoCorrespondence(left, right, gDisparity));
                        Assert.Throws<CvException>(() => sgm.FindStereoCorrespondence(gColor, gColor, gDisparity));
                        Assert.Throws<CvException>(() => sgm.FindStereoCorrespondence(gFloat, gFloat, gDisparity));
                        Assert.Throws<CvException>(() => sgm.FindStereoCorrespondence(gLeft, gSmall, gDisparity));
                        Assert.Throws<CvException>(() => sgm.FindStereoCorrespondence(gEmpty, gEmpty, gDisparity));
                        Assert.Throws<CvException>(() => sgm.FindStereoCorrespondence(gLeft, gRight, disp));
                    }

                    //A number of disparities that is not supported, set after the creation
                    sgm.NumDisparities = 100;
                    Assert.Throws<CvException>(() => sgm.FindStereoCorrespondence(gLeft, gRight, gDisparity));
                }
            }

            Assert.Throws<CvException>(() => { using (CudaStereoSGM s = new CudaStereoSGM(0, 100)) { } });
            Assert.Throws<CvException>(() => { using (CudaStereoSGM s = new CudaStereoSGM(0, 128, 10, 120, 5, (CudaStereoSGM.ModeType)0)) { } });
        }

        [Test]
        public void TestCudaStereoBeliefPropagation()
        {
            if (!CudaInvoke.HasCuda)
                return;
            const int disparity = 12;
            CreateStereoPair(new Size(320, 240), disparity, out Mat left, out Mat right);
            using (left)
            using (right)
            using (GpuMat gLeft = new GpuMat(left))
            using (GpuMat gRight = new GpuMat(right))
            using (GpuMat gDisparity = new GpuMat())
            using (Mat disp = new Mat())
            using (Stream stream = new Stream())
            {
                CudaStereoBeliefPropagation.EstimateRecommendedParams(left.Cols, left.Rows, out int ndisp, out int iters, out int levels);
                Assert.That(ndisp, Is.GreaterThan(0));
                Assert.That(iters, Is.GreaterThan(0));
                Assert.That(levels, Is.GreaterThan(0));
                Assert.Throws<CvException>(() => CudaStereoBeliefPropagation.EstimateRecommendedParams(0, 0, out int a, out int b, out int c));

                foreach (DepthType msgType in new DepthType[] { DepthType.Cv32F, DepthType.Cv16S })
                    using (CudaStereoBeliefPropagation bp = new CudaStereoBeliefPropagation(32, 5, 4, msgType))
                    {
                        Assert.That(bp.NumDisparities, Is.EqualTo(32));
                        Assert.That(bp.NumIters, Is.EqualTo(5));
                        Assert.That(bp.NumLevels, Is.EqualTo(4));
                        Assert.That(bp.MsgType, Is.EqualTo(msgType));

                        bp.FindStereoCorrespondence(gLeft, gRight, gDisparity);
                        gDisparity.Download(disp);
                        Assert.That(disp.Size, Is.EqualTo(left.Size));
                        Assert.That(MedianDisparity(disp, disparity + 8, 1.0), Is.EqualTo(disparity).Within(1.5), msgType.ToString());

                        bp.FindStereoCorrespondence(gLeft, gRight, gDisparity, stream);
                        stream.WaitForCompletion();
                        gDisparity.Download(disp);
                        Assert.That(MedianDisparity(disp, disparity + 8, 1.0), Is.EqualTo(disparity).Within(1.5), msgType.ToString());
                    }

                using (CudaStereoBeliefPropagation bp = new CudaStereoBeliefPropagation(16, 3, 3))
                {
                    bp.NumIters = 4;
                    bp.MaxDataTerm = 12;
                    bp.DataWeight = 0.08;
                    bp.MaxDiscTerm = 1.5;
                    bp.DiscSingleJump = 0.9;
                    Assert.That(bp.NumIters, Is.EqualTo(4));
                    Assert.That(bp.MaxDataTerm, Is.EqualTo(12));
                    //Kept as float by OpenCV
                    Assert.That(bp.DataWeight, Is.EqualTo(0.08).Within(1e-6));
                    Assert.That(bp.MaxDiscTerm, Is.EqualTo(1.5).Within(1e-6));
                    Assert.That(bp.DiscSingleJump, Is.EqualTo(0.9).Within(1e-6));

                    //A data cost from the user: a zero cost for the disparity 5 and a high cost for the others
                    const int rows = 40, cols = 60, ndispUser = 16;
                    using (Mat data = new Mat(rows * ndispUser, cols, DepthType.Cv32F, 1))
                    using (GpuMat gData = new GpuMat())
                    {
                        data.SetTo(new MCvScalar(10));
                        using (Mat plane = new Mat(data, new Rectangle(0, 5 * rows, cols, rows)))
                            plane.SetTo(new MCvScalar(0));
                        gData.Upload(data);
                        bp.FindStereoCorrespondence(gData, gDisparity);
                        gDisparity.Download(disp);
                        Assert.That(disp.Size, Is.EqualTo(new Size(cols, rows)));
                        //The pixels on the border are not computed: they are 0
                        using (Mat inner = new Mat(disp, new Rectangle(1, 1, cols - 2, rows - 2)))
                        using (Mat expected = new Mat(inner.Size, disp.Depth, 1))
                        using (Mat border = disp.Clone())
                        {
                            expected.SetTo(new MCvScalar(5));
                            Assert.That(MaxAbsDiff(expected, inner), Is.EqualTo(0));
                            using (Mat borderInner = new Mat(border, new Rectangle(1, 1, cols - 2, rows - 2)))
                                borderInner.SetTo(new MCvScalar(0));
                            Assert.That(CvInvoke.CountNonZero(border), Is.EqualTo(0));
                        }

                        bp.FindStereoCorrespondence(gData, gDisparity, stream);
                        stream.WaitForCompletion();

                        //A data cost of the wrong type, with a number of rows that is not a multiple of the number of disparities, and empty
                        using (GpuMat gBytes = new GpuMat(rows * ndispUser, cols, DepthType.Cv8U, 1))
                        using (GpuMat gOdd = new GpuMat(rows * ndispUser + 1, cols, DepthType.Cv32F, 1))
                        using (GpuMat gEmpty = new GpuMat())
                        {
                            Assert.Throws<CvException>(() => bp.FindStereoCorrespondence(gBytes, gDisparity));
                            Assert.Throws<CvException>(() => bp.FindStereoCorrespondence(gOdd, gDisparity));
                            Assert.Throws<CvException>(() => bp.FindStereoCorrespondence(gEmpty, gDisparity));
                            Assert.Throws<CvException>(() => bp.FindStereoCorrespondence(data, gDisparity));
                        }
                    }

                    //Images of the wrong type, of different sizes, empty, on the host, and too small for the number of levels
                    using (GpuMat gFloat = new GpuMat(left.Rows, left.Cols, DepthType.Cv32F, 1))
                    using (GpuMat gSmall = new GpuMat(left.Rows / 2, left.Cols / 2, DepthType.Cv8U, 1))
                    using (GpuMat gTiny = new GpuMat(8, 8, DepthType.Cv8U, 1))
                    using (GpuMat gEmpty = new GpuMat())
                    {
                        Assert.Throws<CvException>(() => bp.FindStereoCorrespondence(gFloat, gFloat, gDisparity));
                        Assert.Throws<CvException>(() => bp.FindStereoCorrespondence(gLeft, gSmall, gDisparity));
                        Assert.Throws<CvException>(() => bp.FindStereoCorrespondence(gEmpty, gEmpty, gDisparity));
                        Assert.Throws<CvException>(() => bp.FindStereoCorrespondence(left, right, gDisparity));
                        Assert.Throws<CvException>(() => bp.FindStereoCorrespondence(gTiny, gTiny, gDisparity));
                    }
                }

                //Color images
                using (Mat leftColor = new Mat())
                using (Mat rightColor = new Mat())
                using (GpuMat gLeftColor = new GpuMat())
                using (GpuMat gRightColor = new GpuMat())
                using (CudaStereoBeliefPropagation bp = new CudaStereoBeliefPropagation(32, 5, 4))
                {
                    CvInvoke.CvtColor(left, leftColor, ColorConversion.Gray2Bgr);
                    CvInvoke.CvtColor(right, rightColor, ColorConversion.Gray2Bgr);
                    gLeftColor.Upload(leftColor);
                    gRightColor.Upload(rightColor);
                    bp.FindStereoCorrespondence(gLeftColor, gRightColor, gDisparity);
                    gDisparity.Download(disp);
                    Assert.That(MedianDisparity(disp, disparity + 8, 1.0), Is.EqualTo(disparity).Within(1.5));
                }
            }

            Assert.Throws<CvException>(() => { using (CudaStereoBeliefPropagation s = new CudaStereoBeliefPropagation(0)) { } });
            Assert.Throws<CvException>(() => { using (CudaStereoBeliefPropagation s = new CudaStereoBeliefPropagation(64, 5, 5, DepthType.Cv8U)) { } });
        }

        [Test]
        public void TestCudaHostMem()
        {
            if (!CudaInvoke.HasCuda)
                return;
            using (Mat m = RandomMat(60, 81, DepthType.Cv8U, 3, 0, 256))
            {
                Mat header;
                using (CudaHostMem hostMem = new CudaHostMem(m))
                {
                    Assert.That(hostMem.Size, Is.EqualTo(m.Size));
                    Assert.That(hostMem.Depth, Is.EqualTo(DepthType.Cv8U));
                    Assert.That(hostMem.NumberOfChannels, Is.EqualTo(3));
                    Assert.That(hostMem.AllocationType, Is.EqualTo(CudaHostMem.AllocType.PageLocked));
                    Assert.That(hostMem.IsEmpty, Is.False);
                    Assert.That(hostMem.Step, Is.GreaterThanOrEqualTo(81 * 3));
                    Assert.That(hostMem.DataPointer, Is.Not.EqualTo(IntPtr.Zero));

                    header = hostMem.CreateMatHeader();
                    Assert.That(header.DataPointer, Is.EqualTo(hostMem.DataPointer));
                    Assert.That(header.Equals(m), Is.True);

                    //As the source of an upload and the destination of a download, also asynchronous
                    using (GpuMat g = new GpuMat())
                    using (CudaHostMem downloaded = new CudaHostMem())
                    using (Stream stream = new Stream())
                    {
                        g.Upload(hostMem);
                        Assert.That(g.Size, Is.EqualTo(m.Size));
                        g.Download(downloaded);
                        using (Mat d = downloaded.CreateMatHeader())
                            Assert.That(d.Equals(m), Is.True);

                        using (GpuMat g2 = new GpuMat())
                        using (CudaHostMem downloaded2 = new CudaHostMem(m.Rows, m.Cols, DepthType.Cv8U, 3))
                        {
                            IntPtr data = downloaded2.DataPointer;
                            g2.Upload(hostMem, stream);
                            CudaInvoke.BitwiseNot(g2, g2, null, stream);
                            g2.Download(downloaded2, stream);
                            stream.WaitForCompletion();
                            //The memory of the right size and type is used as it is
                            Assert.That(downloaded2.DataPointer, Is.EqualTo(data));
                            using (Mat d = downloaded2.CreateMatHeader())
                            using (Mat expected = new Mat())
                            {
                                CvInvoke.BitwiseNot(m, expected);
                                Assert.That(d.Equals(expected), Is.True);
                            }
                        }
                    }

                    using (CudaHostMem clone = hostMem.Clone())
                    using (Mat c = clone.CreateMatHeader())
                    {
                        Assert.That(clone.DataPointer, Is.Not.EqualTo(hostMem.DataPointer));
                        Assert.That(c.Equals(m), Is.True);
                    }

                    using (CudaHostMem reshaped = hostMem.Reshape(1))
                    {
                        Assert.That(reshaped.Size, Is.EqualTo(new Size(81 * 3, 60)));
                        Assert.That(reshaped.NumberOfChannels, Is.EqualTo(1));
                        Assert.That(reshaped.DataPointer, Is.EqualTo(hostMem.DataPointer));
                    }
                    using (CudaHostMem reshaped = hostMem.Reshape(3, 30))
                        Assert.That(reshaped.Size, Is.EqualTo(new Size(162, 30)));
                    //243 values in a row can't be split in 2 channels: OpenCV makes a single column
                    using (CudaHostMem reshaped = hostMem.Reshape(2))
                        Assert.That(reshaped.Size, Is.EqualTo(new Size(1, 60 * 243 / 2)));
                    Assert.Throws<CvException>(() => hostMem.Reshape(3, 7));
                    Assert.Throws<CvException>(() => hostMem.Reshape(-1));
                    Assert.Throws<CvException>(() => hostMem.Reshape(3, -5));

                    //Only shared memory can be mapped to the device
                    Assert.Throws<CvException>(() => hostMem.CreateGpuMatHeader());

                    //New memory: the header keeps the old one
                    hostMem.Create(20, 30, DepthType.Cv32F, 1);
                    Assert.That(hostMem.Size, Is.EqualTo(new Size(30, 20)));
                    Assert.That(hostMem.Depth, Is.EqualTo(DepthType.Cv32F));
                    Assert.That(header.Equals(m), Is.True);
                    Assert.Throws<CvException>(() => hostMem.Create(-1, 30, DepthType.Cv32F, 1));
                }

                //The header keeps the memory alive after the HostMem is disposed
                GC.Collect();
                GC.WaitForPendingFinalizers();
                Assert.That(header.Equals(m), Is.True);
                header.SetTo(new MCvScalar(1, 2, 3));
                header.Dispose();
            }

            using (CudaHostMem empty = new CudaHostMem())
            using (Mat h = empty.CreateMatHeader())
            {
                Assert.That(empty.IsEmpty, Is.True);
                Assert.That(empty.Size, Is.EqualTo(Size.Empty));
                Assert.That(h.IsEmpty, Is.True);
                Assert.Throws<CvException>(() => empty.Reshape(1));
                using (CudaHostMem c = empty.Clone())
                    Assert.That(c.IsEmpty, Is.True);
            }

            using (CudaHostMem writeCombined = new CudaHostMem(16, 16, DepthType.Cv8U, 1, CudaHostMem.AllocType.WriteCombined))
                Assert.That(writeCombined.AllocationType, Is.EqualTo(CudaHostMem.AllocType.WriteCombined));

            Assert.Throws<CvException>(() => { using (CudaHostMem h = new CudaHostMem((CudaHostMem.AllocType)3)) { } });
            Assert.Throws<CvException>(() => { using (CudaHostMem h = new CudaHostMem(-2, 4, DepthType.Cv8U, 1)) { } });
            using (GpuMat onDevice = new GpuMat(4, 4, DepthType.Cv8U, 1))
                Assert.Throws<CvException>(() => { using (CudaHostMem h = new CudaHostMem(onDevice)) { } });

            //Shared memory needs a device that can map host memory
            CudaHostMem shared = null;
            try
            {
                shared = new CudaHostMem(32, 48, DepthType.Cv8U, 1, CudaHostMem.AllocType.Shared);
            }
            catch (CvException)
            {
                Trace.WriteLine("This device can't map host memory.");
            }
            if (shared != null)
            {
                GpuMat mapped;
                using (shared)
                using (Mat h = shared.CreateMatHeader())
                {
                    h.SetTo(new MCvScalar(77));
                    mapped = shared.CreateGpuMatHeader();
                }
                GC.Collect();
                GC.WaitForPendingFinalizers();
                using (mapped)
                using (Mat d = new Mat())
                using (Mat expected = new Mat(32, 48, DepthType.Cv8U, 1))
                {
                    expected.SetTo(new MCvScalar(77));
                    mapped.Download(d);
                    Assert.That(d.Equals(expected), Is.True);
                }
            }
        }

        [Test]
        public void TestCudaSum()
        {
            if (!CudaInvoke.HasCuda)
                return;
            using (Stream stream = new Stream())
                foreach (DepthType depth in new DepthType[] { DepthType.Cv8U, DepthType.Cv16S, DepthType.Cv32S, DepthType.Cv32F, DepthType.Cv64F })
                    for (int channels = 1; channels <= 4; channels++)
                        using (Mat m = RandomMat(77, 131, depth, channels, 0, 100))
                        using (Mat mask = new Mat(m.Size, DepthType.Cv8U, 1))
                        using (Mat masked = new Mat(m.Size, depth, channels))
                        using (GpuMat g = new GpuMat(m))
                        using (GpuMat gMask = new GpuMat())
                        using (GpuMat gSum = new GpuMat())
                        using (Mat sum = new Mat())
                        {
                            String name = String.Format("{0}C{1}", depth, channels);
                            MCvScalar expected = CvInvoke.Sum(m);
                            MCvScalar actual = CudaInvoke.Sum(g);
                            for (int i = 0; i < 4; i++)
                                Assert.That(actual.ToArray()[i], Is.EqualTo(expected.ToArray()[i]).Within(1e-4).Percent, name);

                            mask.SetTo(new MCvScalar(0));
                            using (Mat roi = new Mat(mask, new Rectangle(7, 9, 50, 40)))
                                roi.SetTo(new MCvScalar(255));
                            gMask.Upload(mask);
                            masked.SetTo(new MCvScalar(0, 0, 0, 0));
                            m.CopyTo(masked, mask);
                            expected = CvInvoke.Sum(masked);
                            actual = CudaInvoke.Sum(g, gMask);
                            for (int i = 0; i < 4; i++)
                                Assert.That(actual.ToArray()[i], Is.EqualTo(expected.ToArray()[i]).Within(1e-4).Percent, name + " mask");

                            CudaInvoke.CalcSum(g, gSum, gMask, stream);
                            stream.WaitForCompletion();
                            gSum.Download(sum);
                            Assert.That(sum.Size, Is.EqualTo(new Size(1, 1)));
                            Assert.That(sum.Depth, Is.EqualTo(DepthType.Cv64F));
                            Assert.That(sum.NumberOfChannels, Is.EqualTo(channels));
                            double[] values = new double[channels];
                            Marshal.Copy(sum.DataPointer, values, 0, channels);
                            for (int i = 0; i < channels; i++)
                                Assert.That(values[i], Is.EqualTo(expected.ToArray()[i]).Within(1e-4).Percent, name + " CalcSum");
                        }

            //More than 4 channels, a depth that is not supported and a mask of the wrong size
            using (GpuMat five = new GpuMat(8, 8, DepthType.Cv8U, 5))
            using (GpuMat half = new GpuMat(8, 8, DepthType.Cv16F, 1))
            using (GpuMat ok = new GpuMat(8, 8, DepthType.Cv8U, 1))
            using (GpuMat badMask = new GpuMat(4, 4, DepthType.Cv8U, 1))
            using (GpuMat dst = new GpuMat())
            {
                Assert.Throws<CvException>(() => CudaInvoke.Sum(five));
                Assert.Throws<CvException>(() => CudaInvoke.Sum(half));
                Assert.Throws<CvException>(() => CudaInvoke.CalcSum(five, dst));
                Assert.Throws<CvException>(() => CudaInvoke.Sum(ok, badMask));
                Assert.Throws<CvException>(() => CudaInvoke.AbsSum(five));
                Assert.Throws<CvException>(() => CudaInvoke.SqrSum(five));
                Assert.Throws<CvException>(() => CudaInvoke.CalcAbsSum(half, dst));
                Assert.Throws<CvException>(() => CudaInvoke.CalcSqrSum(half, dst));
                double min = 0, max = 0;
                Point minLoc = new Point(), maxLoc = new Point();
                Assert.Throws<CvException>(() => CudaInvoke.MinMaxLoc(half, ref min, ref max, ref minLoc, ref maxLoc));
                Assert.Throws<CvException>(() => CudaInvoke.MinMax(half, out min, out max));
            }
        }

        [Test]
        public void TestCudaFindMinMax()
        {
            if (!CudaInvoke.HasCuda)
                return;
            using (Stream stream = new Stream())
                foreach (DepthType depth in new DepthType[] { DepthType.Cv8U, DepthType.Cv16S, DepthType.Cv32F, DepthType.Cv64F })
                    using (Mat m = RandomMat(90, 57, depth, 1, 5, 200))
                    using (GpuMat g = new GpuMat(m))
                    using (GpuMat gDst = new GpuMat())
                    using (Mat dst = new Mat())
                    using (Mat dst64 = new Mat())
                    {
                        double min = 0, max = 0;
                        Point minLoc = new Point(), maxLoc = new Point();
                        CvInvoke.MinMaxLoc(m, ref min, ref max, ref minLoc, ref maxLoc);

                        for (int pass = 0; pass < 2; pass++)
                        {
                            CudaInvoke.FindMinMax(g, gDst, null, pass == 0 ? null : stream);
                            stream.WaitForCompletion();
                            gDst.Download(dst);
                            Assert.That(dst.Size, Is.EqualTo(new Size(2, 1)));
                            Assert.That(dst.Depth, Is.EqualTo(depth == DepthType.Cv32F || depth == DepthType.Cv64F ? depth : DepthType.Cv32S));
                            dst.ConvertTo(dst64, DepthType.Cv64F);
                            double[] values = new double[2];
                            Marshal.Copy(dst64.DataPointer, values, 0, 2);
                            Assert.That(values[0], Is.EqualTo(min));
                            Assert.That(values[1], Is.EqualTo(max));
                        }
                    }

            using (GpuMat color = new GpuMat(8, 8, DepthType.Cv8U, 3))
            using (GpuMat empty = new GpuMat())
            using (GpuMat dst = new GpuMat())
            {
                Assert.Throws<CvException>(() => CudaInvoke.FindMinMax(color, dst));
                Assert.Throws<CvException>(() => CudaInvoke.FindMinMax(empty, dst));
            }
        }

        [Test]
        public void TestCudaRectStdDev()
        {
            if (!CudaInvoke.HasCuda)
                return;
            Rectangle rect = new Rectangle(2, 3, 6, 5);
            using (Mat m = RandomMat(40, 52, DepthType.Cv8U, 1, 0, 256))
            using (Mat sum = new Mat())
            using (Mat sqsum = new Mat())
            using (GpuMat gSum = new GpuMat())
            using (GpuMat gSqsum = new GpuMat())
            using (GpuMat gDst = new GpuMat())
            using (Mat dst = new Mat())
            using (Stream stream = new Stream())
            {
                CvInvoke.Integral(m, sum, sqsum, null, DepthType.Cv32S, DepthType.Cv64F);
                gSum.Upload(sum);
                gSqsum.Upload(sqsum);

                int[] sumData = new int[sum.Rows * sum.Cols];
                double[] sqsumData = new double[sum.Rows * sum.Cols];
                Marshal.Copy(sum.DataPointer, sumData, 0, sumData.Length);
                Marshal.Copy(sqsum.DataPointer, sqsumData, 0, sqsumData.Length);
                int w = sum.Cols;
                int validCols = sum.Cols - rect.X - rect.Width;
                int validRows = sum.Rows - rect.Y - rect.Height;

                for (int pass = 0; pass < 2; pass++)
                {
                    CudaInvoke.RectStdDev(gSum, gSqsum, gDst, rect, pass == 0 ? null : stream);
                    stream.WaitForCompletion();
                    gDst.Download(dst);
                    Assert.That(dst.Size, Is.EqualTo(sum.Size));
                    Assert.That(dst.Depth, Is.EqualTo(DepthType.Cv32F));
                    float[] actual = new float[dst.Rows * dst.Cols];
                    Marshal.Copy(dst.DataPointer, actual, 0, actual.Length);
                    double area = rect.Width * rect.Height;
                    for (int y = 0; y < dst.Rows; y++)
                        for (int x = 0; x < dst.Cols; x++)
                        {
                            double expected = 0;
                            if (x < validCols && y < validRows)
                            {
                                int x0 = x + rect.X, y0 = y + rect.Y, x1 = x0 + rect.Width, y1 = y0 + rect.Height;
                                double s = sumData[y1 * w + x1] - sumData[y1 * w + x0] - sumData[y0 * w + x1] + sumData[y0 * w + x0];
                                double sq = sqsumData[y1 * w + x1] - sqsumData[y1 * w + x0] - sqsumData[y0 * w + x1] + sqsumData[y0 * w + x0];
                                double mean = s / area;
                                expected = Math.Sqrt(Math.Max(0, sq / area - mean * mean));
                            }
                            Assert.That(actual[y * dst.Cols + x], Is.EqualTo(expected).Within(0.01), String.Format("({0}, {1})", x, y));
                        }
                }

                //A window that does not fit, sources of different sizes and of the wrong type, sources on the host
                using (GpuMat gSmall = new GpuMat(10, 10, DepthType.Cv64F, 1))
                using (GpuMat gFloat = new GpuMat(sum.Rows, sum.Cols, DepthType.Cv32F, 1))
                {
                    Assert.Throws<CvException>(() => CudaInvoke.RectStdDev(gSum, gSqsum, gDst, new Rectangle(0, 0, sum.Cols, sum.Rows)));
                    Assert.Throws<CvException>(() => CudaInvoke.RectStdDev(gSum, gSqsum, gDst, new Rectangle(-1, 0, 4, 4)));
                    Assert.Throws<CvException>(() => CudaInvoke.RectStdDev(gSum, gSqsum, gDst, new Rectangle(0, 0, 0, 4)));
                    Assert.Throws<CvException>(() => CudaInvoke.RectStdDev(gSum, gSqsum, gDst, new Rectangle(int.MaxValue, 0, int.MaxValue, 4)));
                    Assert.Throws<CvException>(() => CudaInvoke.RectStdDev(gSum, gSmall, gDst, rect));
                    Assert.Throws<CvException>(() => CudaInvoke.RectStdDev(gSum, gFloat, gDst, rect));
                    Assert.Throws<CvException>(() => CudaInvoke.RectStdDev(gFloat, gSqsum, gDst, rect));
                    Assert.Throws<CvException>(() => CudaInvoke.RectStdDev(sum, sqsum, gDst, rect));
                }
            }
        }

        [Test]
        public void TestCudaConnectedComponents()
        {
            if (!CudaInvoke.HasCuda)
                return;
            using (Mat image = new Mat(120, 160, DepthType.Cv8U, 1))
            using (Mat cpuLabels = new Mat())
            using (GpuMat gImage = new GpuMat())
            using (GpuMat gLabels = new GpuMat())
            using (Mat labels = new Mat())
            {
                image.SetTo(new MCvScalar(0));
                CvInvoke.Rectangle(image, new Rectangle(5, 5, 30, 20), new MCvScalar(255), -1);
                CvInvoke.Circle(image, new Point(100, 40), 18, new MCvScalar(255), -1);
                CvInvoke.Line(image, new Point(10, 100), new Point(150, 80), new MCvScalar(255), 3);
                CvInvoke.Rectangle(image, new Rectangle(60, 60, 1, 1), new MCvScalar(255), -1);
                int count = CvInvoke.ConnectedComponents(image, cpuLabels);
                Assert.That(count, Is.EqualTo(5));

                gImage.Upload(image);
                CudaInvoke.ConnectedComponents(gImage, gLabels);
                gLabels.Download(labels);
                Assert.That(labels.Size, Is.EqualTo(image.Size));
                Assert.That(labels.Depth, Is.EqualTo(DepthType.Cv32S));

                //The labels are not sequential: compare the partition
                int[] expected = new int[image.Rows * image.Cols];
                int[] actual = new int[image.Rows * image.Cols];
                using (Mat c = cpuLabels.Clone())
                    Marshal.Copy(c.DataPointer, expected, 0, expected.Length);
                using (Mat c = labels.Clone())
                    Marshal.Copy(c.DataPointer, actual, 0, actual.Length);
                Dictionary<int, int> map = new Dictionary<int, int>();
                Dictionary<int, int> reverse = new Dictionary<int, int>();
                for (int i = 0; i < expected.Length; i++)
                {
                    if (map.TryGetValue(expected[i], out int label))
                        Assert.That(actual[i], Is.EqualTo(label));
                    else
                    {
                        Assert.That(reverse.ContainsKey(actual[i]), Is.False);
                        map[expected[i]] = actual[i];
                        reverse[actual[i]] = expected[i];
                    }
                }
                Assert.That(map.Count, Is.EqualTo(5));
                Assert.That(map[0], Is.EqualTo(0));

                CudaInvoke.ConnectedComponents(gImage, gLabels, LineType.EightConnected, DepthType.Cv32S, CudaConnectedComponentsAlgorithmsTypes.Bke);

                //Odd sizes and a single pixel
                foreach (Size size in new Size[] { new Size(1, 1), new Size(7, 1), new Size(1, 9), new Size(33, 17) })
                    using (GpuMat gSmall = new GpuMat(size.Height, size.Width, DepthType.Cv8U, 1))
                    {
                        gSmall.SetTo(new MCvScalar(255));
                        CudaInvoke.ConnectedComponents(gSmall, gLabels);
                        gLabels.Download(labels);
                        Assert.That(labels.Size, Is.EqualTo(size));
                        CudaInvoke.MinMax(gLabels, out double min, out double max);
                        Assert.That(min, Is.EqualTo(max));
                        Assert.That(min, Is.Not.EqualTo(0));
                    }

                using (GpuMat gColor = new GpuMat(20, 20, DepthType.Cv8U, 3))
                using (GpuMat gFloat = new GpuMat(20, 20, DepthType.Cv32F, 1))
                using (GpuMat gEmpty = new GpuMat())
                {
                    Assert.Throws<CvException>(() => CudaInvoke.ConnectedComponents(gColor, gLabels));
                    Assert.Throws<CvException>(() => CudaInvoke.ConnectedComponents(gFloat, gLabels));
                    Assert.Throws<CvException>(() => CudaInvoke.ConnectedComponents(gEmpty, gLabels));
                    Assert.Throws<CvException>(() => CudaInvoke.ConnectedComponents(gImage, gLabels, LineType.FourConnected));
                    Assert.Throws<CvException>(() => CudaInvoke.ConnectedComponents(gImage, gLabels, LineType.EightConnected, DepthType.Cv16U));
                    Assert.Throws<CvException>(() => CudaInvoke.ConnectedComponents(gImage, gLabels, LineType.EightConnected, DepthType.Cv32S, (CudaConnectedComponentsAlgorithmsTypes)7));
                    Assert.Throws<CvException>(() => CudaInvoke.ConnectedComponents(image, gLabels));
                    Assert.Throws<CvException>(() => CudaInvoke.ConnectedComponents(gImage, labels));
                }
            }
        }

        private static double[] SpatialMomentValues(Moments m)
        {
            return new double[] { m.M00, m.M10, m.M01, m.M20, m.M11, m.M02, m.M30, m.M21, m.M12, m.M03 };
        }

        [Test]
        public void TestCudaMoments()
        {
            if (!CudaInvoke.HasCuda)
                return;
            Assert.That(CudaInvoke.NumMoments(MomentsOrder.First), Is.EqualTo(3));
            Assert.That(CudaInvoke.NumMoments(MomentsOrder.Second), Is.EqualTo(6));
            Assert.That(CudaInvoke.NumMoments(MomentsOrder.Third), Is.EqualTo(10));
            Assert.Throws<CvException>(() => CudaInvoke.NumMoments((MomentsOrder)0));

            using (Stream stream = new Stream())
                foreach (DepthType depth in new DepthType[] { DepthType.Cv8U, DepthType.Cv16U, DepthType.Cv32F, DepthType.Cv64F })
                    using (Mat m = RandomMat(61, 83, depth, 1, 0, 50))
                    using (GpuMat g = new GpuMat(m))
                        foreach (bool binary in new bool[] { false, true })
                            using (Moments expected = CvInvoke.Moments(m, binary))
                            {
                                double[] e = SpatialMomentValues(expected);
                                foreach (MomentsOrder order in new MomentsOrder[] { MomentsOrder.First, MomentsOrder.Second, MomentsOrder.Third })
                                {
                                    int n = CudaInvoke.NumMoments(order);
                                    String name = String.Format("{0}, binary {1}, {2}", depth, binary, order);
                                    using (Moments actual = CudaInvoke.Moments(g, binary, order))
                                    {
                                        double[] a = SpatialMomentValues(actual);
                                        for (int i = 0; i < 10; i++)
                                            Assert.That(a[i], Is.EqualTo(i < n ? e[i] : 0).Within(1e-4).Percent, name + " " + i);
                                        if (order == MomentsOrder.Third)
                                        {
                                            Assert.That(actual.Mu20, Is.EqualTo(expected.Mu20).Within(1e-4).Percent, name);
                                            Assert.That(actual.Mu11, Is.EqualTo(expected.Mu11).Within(Math.Abs(expected.Mu20) * 1e-6), name);
                                            Assert.That(actual.Nu02, Is.EqualTo(expected.Nu02).Within(1e-4).Percent, name);
                                        }
                                    }

                                    //Single precision, then the asynchronous version with a conversion on the host
                                    using (Moments actual = CudaInvoke.Moments(g, binary, order, DepthType.Cv32F))
                                    {
                                        double[] a = SpatialMomentValues(actual);
                                        for (int i = 0; i < n; i++)
                                            Assert.That(a[i], Is.EqualTo(e[i]).Within(0.1).Percent, name + " 32F " + i);
                                    }
                                    using (GpuMat gMoments = new GpuMat())
                                    using (Mat moments = new Mat())
                                    {
                                        CudaInvoke.SpatialMoments(g, gMoments, binary, order, DepthType.Cv64F, stream);
                                        stream.WaitForCompletion();
                                        gMoments.Download(moments);
                                        Assert.That(moments.Size, Is.EqualTo(new Size(n, 1)));
                                        using (Moments actual = CudaInvoke.ConvertSpatialMoments(moments, order))
                                        {
                                            double[] a = SpatialMomentValues(actual);
                                            for (int i = 0; i < n; i++)
                                                Assert.That(a[i], Is.EqualTo(e[i]).Within(1e-4).Percent, name + " SpatialMoments " + i);
                                        }
                                    }
                                }
                            }

            //A region of a GpuMat, and a source on the host
            using (Mat m = RandomMat(64, 96, DepthType.Cv8U, 1, 0, 256))
            using (GpuMat g = new GpuMat(m))
            using (GpuMat gRoi = new GpuMat(g, new Emgu.CV.Structure.Range(10, 50), new Emgu.CV.Structure.Range(17, 80)))
            using (Mat roi = new Mat(m, new Rectangle(17, 10, 63, 40)))
            using (Moments expected = CvInvoke.Moments(roi))
            using (Moments actual = CudaInvoke.Moments(gRoi))
            using (Moments fromHost = CudaInvoke.Moments(roi))
            {
                double[] e = SpatialMomentValues(expected), a = SpatialMomentValues(actual), h = SpatialMomentValues(fromHost);
                for (int i = 0; i < 10; i++)
                {
                    Assert.That(a[i], Is.EqualTo(e[i]).Within(1e-6).Percent);
                    Assert.That(h[i], Is.EqualTo(e[i]).Within(1e-6).Percent);
                }
            }

            using (GpuMat color = new GpuMat(16, 16, DepthType.Cv8U, 3))
            using (GpuMat gray = new GpuMat(16, 16, DepthType.Cv8U, 1))
            using (GpuMat empty = new GpuMat())
            using (GpuMat dst = new GpuMat())
            using (Mat six = new Mat(1, 6, DepthType.Cv64F, 1))
            using (Mat tenFloat = new Mat(1, 10, DepthType.Cv32F, 1))
            using (Mat none = new Mat())
            {
                six.SetTo(new MCvScalar(1));
                tenFloat.SetTo(new MCvScalar(1));
                Assert.Throws<CvException>(() => CudaInvoke.Moments(color));
                Assert.Throws<CvException>(() => CudaInvoke.Moments(empty));
                Assert.Throws<CvException>(() => CudaInvoke.Moments(gray, false, (MomentsOrder)4));
                Assert.Throws<CvException>(() => CudaInvoke.Moments(gray, false, MomentsOrder.Third, DepthType.Cv8U));
                Assert.Throws<CvException>(() => CudaInvoke.SpatialMoments(color, dst));
                Assert.Throws<CvException>(() => CudaInvoke.SpatialMoments(gray, dst, false, (MomentsOrder)(-1)));
                //Too few elements for the order, the wrong type, and empty
                Assert.Throws<CvException>(() => CudaInvoke.ConvertSpatialMoments(six, MomentsOrder.Third));
                Assert.Throws<CvException>(() => CudaInvoke.ConvertSpatialMoments(tenFloat, MomentsOrder.Third, DepthType.Cv64F));
                Assert.Throws<CvException>(() => CudaInvoke.ConvertSpatialMoments(none, MomentsOrder.First));
                using (Moments m = CudaInvoke.ConvertSpatialMoments(six, MomentsOrder.Second))
                    Assert.That(m.M02, Is.EqualTo(1));
                using (Moments m = CudaInvoke.ConvertSpatialMoments(tenFloat, MomentsOrder.Third, DepthType.Cv32F))
                    Assert.That(m.M03, Is.EqualTo(1));
            }
        }

        [Test]
        public void TestCudaEvenLevels()
        {
            if (!CudaInvoke.HasCuda)
                return;
            using (GpuMat gLevels = new GpuMat())
            using (Mat levels = new Mat())
            using (Mat hostLevels = new Mat())
            using (Stream stream = new Stream())
            {
                for (int pass = 0; pass < 2; pass++)
                {
                    CudaInvoke.EvenLevels(gLevels, 9, 0, 256, pass == 0 ? null : stream);
                    stream.WaitForCompletion();
                    gLevels.Download(levels);
                    Assert.That(levels.Size, Is.EqualTo(new Size(9, 1)));
                    Assert.That(levels.Depth, Is.EqualTo(DepthType.Cv32S));
                    int[] values = new int[9];
                    Marshal.Copy(levels.DataPointer, values, 0, 9);
                    for (int i = 0; i < 9; i++)
                        Assert.That(values[i], Is.EqualTo(i * 32));
                }

                //The levels on the host
                CudaInvoke.EvenLevels(hostLevels, 5, 10, 50);
                int[] hostValues = new int[5];
                Marshal.Copy(hostLevels.DataPointer, hostValues, 0, 5);
                Assert.That(hostValues, Is.EqualTo(new int[] { 10, 20, 30, 40, 50 }));

                //As the levels of a histogram
                using (Mat m = RandomMat(64, 64, DepthType.Cv8U, 1, 0, 256))
                using (GpuMat g = new GpuMat(m))
                using (GpuMat gHist = new GpuMat())
                using (GpuMat gHistEven = new GpuMat())
                using (Mat hist = new Mat())
                using (Mat histEven = new Mat())
                {
                    CudaInvoke.HistRange(g, gHist, gLevels);
                    CudaInvoke.HistEven(g, gHistEven, 8, 0, 256);
                    gHist.Download(hist);
                    gHistEven.Download(histEven);
                    Assert.That(hist.Equals(histEven), Is.True);
                }

                Assert.Throws<CvException>(() => CudaInvoke.EvenLevels(gLevels, 1, 0, 256));
                Assert.Throws<CvException>(() => CudaInvoke.EvenLevels(gLevels, 0, 0, 256));
                Assert.Throws<CvException>(() => CudaInvoke.EvenLevels(gLevels, -3, 0, 256));
                Assert.Throws<CvException>(() => CudaInvoke.EvenLevels(gLevels, 8, 10, 10));
            }
        }

        [Test]
        public void TestCudaBuildWarpMaps()
        {
            if (!CudaInvoke.HasCuda)
                return;
            Size size = new Size(200, 150);
            using (Mat m = RandomMat(30, 40, DepthType.Cv8U, 1, 0, 256))
            using (Mat image = new Mat())
            using (GpuMat gImage = new GpuMat())
            using (GpuMat gXmap = new GpuMat())
            using (GpuMat gYmap = new GpuMat())
            using (GpuMat gRemapped = new GpuMat())
            using (GpuMat gWarped = new GpuMat())
            using (Mat remapped = new Mat())
            using (Mat warped = new Mat())
            using (Mat affine = new Mat())
            using (Mat perspective = new Mat(3, 3, DepthType.Cv64F, 1))
            using (Stream stream = new Stream())
            {
                CvInvoke.Resize(m, image, size, 0, 0, Inter.Cubic);
                gImage.Upload(image);
                CvInvoke.GetRotationMatrix2D(new PointF(100, 75), 20, 0.9, affine);
                Marshal.Copy(new double[] { 1.02, 0.05, -4, -0.03, 0.97, 6, 1e-4, -2e-4, 1 }, 0, perspective.DataPointer, 9);

                foreach (DepthType depth in new DepthType[] { DepthType.Cv64F, DepthType.Cv32F })
                    foreach (bool inverse in new bool[] { false, true })
                        for (int pass = 0; pass < 2; pass++)
                            using (Mat a = new Mat())
                            using (Mat p = new Mat())
                            {
                                affine.ConvertTo(a, depth);
                                perspective.ConvertTo(p, depth);
                                Stream s = pass == 0 ? null : stream;
                                String name = String.Format("{0}, inverse {1}, pass {2}", depth, inverse, pass);
                                Inter flags = inverse ? (Inter)((int)Inter.Linear | (int)Warp.InverseMap) : Inter.Linear;

                                CudaInvoke.BuildWarpAffineMaps(a, inverse, size, gXmap, gYmap, s);
                                CudaInvoke.Remap(gImage, gRemapped, gXmap, gYmap, Inter.Linear, BorderType.Constant, new MCvScalar(), s);
                                CudaInvoke.WarpAffine(gImage, gWarped, a, size, flags, BorderType.Constant, new MCvScalar(), s);
                                stream.WaitForCompletion();
                                Assert.That(gXmap.Size, Is.EqualTo(size));
                                Assert.That(gXmap.Depth, Is.EqualTo(DepthType.Cv32F));
                                gRemapped.Download(remapped);
                                gWarped.Download(warped);
                                Assert.That(MaxAbsDiff(remapped, warped), Is.LessThanOrEqualTo(2), "affine: " + name);
                                Assert.That(CvInvoke.CountNonZero(remapped), Is.GreaterThan(size.Width * size.Height / 2));

                                CudaInvoke.BuildWarpPerspectiveMaps(p, inverse, size, gXmap, gYmap, s);
                                CudaInvoke.Remap(gImage, gRemapped, gXmap, gYmap, Inter.Linear, BorderType.Constant, new MCvScalar(), s);
                                CudaInvoke.WarpPerspective(gImage, gWarped, p, size, flags, BorderType.Constant, new MCvScalar(), s);
                                stream.WaitForCompletion();
                                gRemapped.Download(remapped);
                                gWarped.Download(warped);
                                Assert.That(MaxAbsDiff(remapped, warped), Is.LessThanOrEqualTo(2), "perspective: " + name);
                            }

                //A matrix of the wrong size, with 2 channels, of integers, on the device; a size that is not positive; maps on the host
                using (Mat twoChannels = new Mat(2, 3, DepthType.Cv32F, 2))
                using (Mat twoChannels3x3 = new Mat(3, 3, DepthType.Cv64F, 2))
                using (Mat integers = new Mat(2, 3, DepthType.Cv32S, 1))
                using (Mat empty = new Mat())
                using (GpuMat gAffine = new GpuMat(affine))
                using (Mat hostMap = new Mat())
                {
                    twoChannels.SetTo(new MCvScalar(1, 1));
                    twoChannels3x3.SetTo(new MCvScalar(1, 1));
                    integers.SetTo(new MCvScalar(1));
                    Assert.Throws<CvException>(() => CudaInvoke.BuildWarpAffineMaps(perspective, false, size, gXmap, gYmap));
                    Assert.Throws<CvException>(() => CudaInvoke.BuildWarpPerspectiveMaps(affine, false, size, gXmap, gYmap));
                    Assert.Throws<CvException>(() => CudaInvoke.BuildWarpAffineMaps(twoChannels, true, size, gXmap, gYmap));
                    Assert.Throws<CvException>(() => CudaInvoke.BuildWarpPerspectiveMaps(twoChannels3x3, true, size, gXmap, gYmap));
                    Assert.Throws<CvException>(() => CudaInvoke.BuildWarpAffineMaps(integers, true, size, gXmap, gYmap));
                    Assert.Throws<CvException>(() => CudaInvoke.BuildWarpAffineMaps(empty, true, size, gXmap, gYmap));
                    Assert.Throws<CvException>(() => CudaInvoke.BuildWarpAffineMaps(gAffine, true, size, gXmap, gYmap));
                    Assert.Throws<CvException>(() => CudaInvoke.BuildWarpAffineMaps(affine, true, new Size(0, 10), gXmap, gYmap));
                    Assert.Throws<CvException>(() => CudaInvoke.BuildWarpPerspectiveMaps(perspective, true, new Size(10, -1), gXmap, gYmap));
                    Assert.Throws<CvException>(() => CudaInvoke.BuildWarpAffineMaps(affine, true, size, hostMap, hostMap));
                }
            }
        }

        [Test]
        public void TestCudaReprojectImageTo3D()
        {
            if (!CudaInvoke.HasCuda)
                return;
            using (Mat q = new Mat(4, 4, DepthType.Cv64F, 1))
            using (Stream stream = new Stream())
            {
                Marshal.Copy(new double[] { 1, 0, 0, -160, 0, 1, 0, -120, 0, 0, 0, 500, 0, 0, 0.25, 0.5 }, 0, q.DataPointer, 16);
                foreach (DepthType depth in new DepthType[] { DepthType.Cv8U, DepthType.Cv16S, DepthType.Cv32S, DepthType.Cv32F })
                    foreach (DepthType qDepth in new DepthType[] { DepthType.Cv64F, DepthType.Cv32F })
                        using (Mat disp = RandomMat(48, 64, depth, 1, 1, 100))
                        using (Mat q2 = new Mat())
                        using (Mat expected = new Mat())
                        using (GpuMat gDisp = new GpuMat(disp))
                        using (GpuMat gXyz = new GpuMat())
                        using (Mat xyz = new Mat())
                        {
                            q.ConvertTo(q2, qDepth);
                            CvInvoke.ReprojectImageTo3D(disp, expected, q, false, DepthType.Cv32F);

                            CudaInvoke.ReprojectImageTo3D(gDisp, gXyz, q2, 3);
                            gXyz.Download(xyz);
                            Assert.That(xyz.Size, Is.EqualTo(disp.Size));
                            Assert.That(xyz.NumberOfChannels, Is.EqualTo(3));
                            Assert.That(xyz.Depth, Is.EqualTo(DepthType.Cv32F));
                            Assert.That(MaxAbsDiff(expected, xyz), Is.LessThan(0.05), depth.ToString());

                            //4 channels, asynchronous: the first 3 channels are the same
                            CudaInvoke.ReprojectImageTo3D(gDisp, gXyz, q2, 4, stream);
                            stream.WaitForCompletion();
                            gXyz.Download(xyz);
                            Assert.That(xyz.NumberOfChannels, Is.EqualTo(4));
                            using (VectorOfMat channels = new VectorOfMat())
                            using (VectorOfMat first3 = new VectorOfMat())
                            using (Mat xyz3 = new Mat())
                            {
                                CvInvoke.Split(xyz, channels);
                                first3.Push(channels[0]);
                                first3.Push(channels[1]);
                                first3.Push(channels[2]);
                                CvInvoke.Merge(first3, xyz3);
                                Assert.That(MaxAbsDiff(expected, xyz3), Is.LessThan(0.05), depth.ToString());
                            }
                        }

                using (GpuMat gDisp = new GpuMat(8, 8, DepthType.Cv16S, 1))
                using (GpuMat gSigned = new GpuMat(8, 8, DepthType.Cv8S, 1))
                using (GpuMat gColor = new GpuMat(8, 8, DepthType.Cv8U, 3))
                using (GpuMat gEmpty = new GpuMat())
                using (GpuMat gXyz = new GpuMat())
                using (Mat hostDisp = new Mat(8, 8, DepthType.Cv16S, 1))
                using (Mat hostXyz = new Mat())
                using (Mat q3 = new Mat(3, 3, DepthType.Cv64F, 1))
                using (Mat qInt = new Mat(4, 4, DepthType.Cv32S, 1))
                using (Mat qEmpty = new Mat())
                {
                    gDisp.SetTo(new MCvScalar(4));
                    hostDisp.SetTo(new MCvScalar(4));
                    q3.SetTo(new MCvScalar(1));
                    qInt.SetTo(new MCvScalar(1));
                    Assert.Throws<CvException>(() => CudaInvoke.ReprojectImageTo3D(gSigned, gXyz, q));
                    Assert.Throws<CvException>(() => CudaInvoke.ReprojectImageTo3D(gColor, gXyz, q));
                    Assert.Throws<CvException>(() => CudaInvoke.ReprojectImageTo3D(gEmpty, gXyz, q));
                    Assert.Throws<CvException>(() => CudaInvoke.ReprojectImageTo3D(gDisp, gXyz, q3));
                    Assert.Throws<CvException>(() => CudaInvoke.ReprojectImageTo3D(gDisp, gXyz, qInt));
                    Assert.Throws<CvException>(() => CudaInvoke.ReprojectImageTo3D(gDisp, gXyz, qEmpty));
                    Assert.Throws<CvException>(() => CudaInvoke.ReprojectImageTo3D(gDisp, gXyz, q, 2));
                    Assert.Throws<CvException>(() => CudaInvoke.ReprojectImageTo3D(gDisp, gXyz, q, 5));
                    Assert.Throws<CvException>(() => CudaInvoke.ReprojectImageTo3D(hostDisp, gXyz, q));
                    Assert.Throws<CvException>(() => CudaInvoke.ReprojectImageTo3D(gDisp, hostXyz, q));
                }
            }
        }

        [Test]
        public void TestCudaRegisterPageLocked()
        {
            if (!CudaInvoke.HasCuda)
                return;
            using (Mat m = RandomMat(120, 200, DepthType.Cv8U, 3, 0, 256))
            using (Mat expected = new Mat())
            using (Mat result = new Mat(120, 200, DepthType.Cv8U, 3))
            using (GpuMat g = new GpuMat())
            using (Stream stream = new Stream())
            {
                CvInvoke.BitwiseNot(m, expected);
                CudaInvoke.RegisterPageLocked(m);
                CudaInvoke.RegisterPageLocked(result);
                try
                {
                    //Already registered
                    Assert.Throws<CvException>(() => CudaInvoke.RegisterPageLocked(m));

                    g.Upload(m, stream);
                    CudaInvoke.BitwiseNot(g, g, null, stream);
                    g.Download(result, stream);
                    stream.WaitForCompletion();
                    Assert.That(result.Equals(expected), Is.True);
                }
                finally
                {
                    CudaInvoke.UnregisterPageLocked(m);
                    CudaInvoke.UnregisterPageLocked(result);
                }
                //Not registered any more
                Assert.Throws<CvException>(() => CudaInvoke.UnregisterPageLocked(m));

                //Empty, and not continuous
                using (Mat empty = new Mat())
                using (Mat roi = new Mat(m, new Rectangle(10, 10, 50, 50)))
                {
                    Assert.Throws<CvException>(() => CudaInvoke.RegisterPageLocked(empty));
                    Assert.Throws<CvException>(() => CudaInvoke.UnregisterPageLocked(empty));
                    Assert.Throws<CvException>(() => CudaInvoke.RegisterPageLocked(roi));
                }
            }
        }

        [Test]
        public void TestCudaEvent()
        {
            if (!CudaInvoke.HasCuda)
                return;
            using (Mat m = RandomMat(1000, 1000, DepthType.Cv32F, 1, 0, 1))
            using (GpuMat g = new GpuMat(m))
            using (GpuMat dst = new GpuMat())
            using (Stream stream = new Stream())
            using (CudaEvent start = new CudaEvent())
            using (CudaEvent end = new CudaEvent())
            using (CudaEvent never = new CudaEvent())
            using (CudaEvent noTiming = new CudaEvent(CudaEvent.CreateFlags.DisableTiming | CudaEvent.CreateFlags.BlockingSync))
            {
                //An event that was never recorded is complete
                Assert.That(never.Completed, Is.True);
                never.WaitForCompletion();

                start.Record(stream);
                for (int i = 0; i < 20; i++)
                    CudaInvoke.Exp(g, dst, stream);
                end.Record(stream);
                noTiming.Record(stream);
                end.WaitForCompletion();
                Assert.That(start.Completed, Is.True);
                Assert.That(end.Completed, Is.True);
                noTiming.WaitForCompletion();
                Assert.That(noTiming.Completed, Is.True);
                float ms = CudaEvent.ElapsedTime(start, end);
                Assert.That(ms, Is.GreaterThan(0));
                Assert.That(ms, Is.LessThan(60000));
                Trace.WriteLine(String.Format("20 x Exp on a 1000x1000 GpuMat: {0} ms", ms));

                //On the default stream
                start.Record();
                CudaInvoke.Exp(g, dst);
                end.Record();
                end.WaitForCompletion();
                Assert.That(CudaEvent.ElapsedTime(start, end), Is.GreaterThanOrEqualTo(0));

                //Events without timing data, or never recorded
                Assert.Throws<CvException>(() => CudaEvent.ElapsedTime(start, noTiming));
                Assert.Throws<CvException>(() => CudaEvent.ElapsedTime(never, end));
            }

            Assert.Throws<CvException>(() => { using (CudaEvent e = new CudaEvent((CudaEvent.CreateFlags)8)) { } });
            Assert.Throws<CvException>(() => { using (CudaEvent e = new CudaEvent((CudaEvent.CreateFlags)(-1))) { } });
            //Interprocess needs DisableTiming
            Assert.Throws<CvException>(() => { using (CudaEvent e = new CudaEvent(CudaEvent.CreateFlags.Interprocess)) { } });
        }

        [Test]
        public void TestCudaBufferPool()
        {
            if (!CudaInvoke.HasCuda)
                return;
            Assert.Throws<ArgumentNullException>(() => { using (CudaBufferPool p = new CudaBufferPool(null)) { } });

            //Without the memory pool (the default), the buffers are normal allocations
            using (Stream stream = new Stream())
            using (CudaBufferPool pool = new CudaBufferPool(stream))
            using (Mat m = new Mat())
            {
                GpuMat b1 = pool.GetBuffer(100, 200, DepthType.Cv8U, 3);
                GpuMat b2 = pool.GetBuffer(new Size(64, 32), DepthType.Cv32F, 1);
                Assert.That(pool.BufferCount, Is.EqualTo(2));
                Assert.That(b1.Size, Is.EqualTo(new Size(200, 100)));
                Assert.That(b1.NumberOfChannels, Is.EqualTo(3));
                Assert.That(b2.Size, Is.EqualTo(new Size(64, 32)));
                Assert.That(b2.Depth, Is.EqualTo(DepthType.Cv32F));
                b1.SetTo(new MCvScalar(1, 2, 3), null, stream);
                stream.WaitForCompletion();
                b1.Download(m);
                Assert.That(CvInvoke.Sum(m).V2, Is.EqualTo(3.0 * 100 * 200));

                //Disposing a buffer does not release it, and the order is enforced
                b1.Dispose();
                Assert.Throws<InvalidOperationException>(() => pool.ReleaseBuffer(b1));
                pool.ReleaseBuffer(b2);
                Assert.That(b2.Ptr, Is.EqualTo(IntPtr.Zero));
                Assert.Throws<InvalidOperationException>(() => pool.ReleaseBuffer(b2));
                pool.ReleaseBuffer(b1);
                Assert.That(pool.BufferCount, Is.EqualTo(0));

                using (GpuMat empty = pool.GetBuffer(0, 0, DepthType.Cv8U, 1))
                    Assert.That(empty.IsEmpty, Is.True);
                Assert.Throws<CvException>(() => pool.GetBuffer(-1, 10, DepthType.Cv8U, 1));
                Assert.Throws<CvException>(() => pool.GetBuffer(10, -1, DepthType.Cv8U, 1));
                pool.GetBuffer(10, 10, DepthType.Cv8U, 1);
                pool.GetBuffer(20, 20, DepthType.Cv8U, 1);
                pool.ReleaseBuffers();
                Assert.That(pool.BufferCount, Is.EqualTo(0));
                //The buffers that are left are released with the pool
                pool.GetBuffer(10, 10, DepthType.Cv8U, 1);
                pool.GetBuffer(20, 20, DepthType.Cv8U, 1);
            }

            Assert.Throws<CvException>(() => CudaInvoke.SetBufferPoolConfig(CudaInvoke.GetCudaEnabledDeviceCount(), 1024, 1));
            Assert.Throws<CvException>(() => CudaInvoke.SetBufferPoolConfig(CudaInvoke.GetDevice(), 1024, -1));

            //With the memory pool, the buffers come from the stack of the stream
            const int stackSize = 1024 * 1024;
            CudaInvoke.SetBufferPoolConfig(CudaInvoke.GetDevice(), stackSize, 2);
            CudaInvoke.SetBufferPoolUsage(true);
            try
            {
                using (Stream stream = new Stream())
                using (CudaBufferPool pool = new CudaBufferPool(stream))
                using (Mat m = new Mat())
                {
                    GpuMat b1 = pool.GetBuffer(100, 100, DepthType.Cv8U, 1);
                    GpuMat b2 = pool.GetBuffer(50, 300, DepthType.Cv8U, 1);
                    long p1 = b1.DataPointer.ToInt64(), p2 = b2.DataPointer.ToInt64();
                    //b2 is right after b1 on the stack
                    Assert.That(p2, Is.GreaterThan(p1));
                    Assert.That(p2 - p1, Is.EqualTo((long)b1.Step * 100));
                    b1.SetTo(new MCvScalar(7), null, stream);
                    b2.SetTo(new MCvScalar(9), null, stream);
                    stream.WaitForCompletion();
                    b1.Download(m);
                    Assert.That(CvInvoke.Sum(m).V0, Is.EqualTo(7.0 * 100 * 100));
                    b2.Download(m);
                    Assert.That(CvInvoke.Sum(m).V0, Is.EqualTo(9.0 * 50 * 300));

                    //Released and allocated again: the same place on the stack
                    pool.ReleaseBuffer(b2);
                    GpuMat b3 = pool.GetBuffer(20, 20, DepthType.Cv32F, 1);
                    Assert.That(b3.DataPointer.ToInt64(), Is.EqualTo(p2));

                    //Larger than what is left on the stack: a normal allocation
                    GpuMat big = pool.GetBuffer(1024, 2048, DepthType.Cv8U, 1);
                    long pBig = big.DataPointer.ToInt64();
                    Assert.That(pBig < p1 || pBig >= p1 + stackSize, Is.True);
                    big.SetTo(new MCvScalar(1), null, stream);
                    stream.WaitForCompletion();

                    //Functions that take a host array use the pool of the stream for their temporary copy
                    using (Mat host = RandomMat(64, 64, DepthType.Cv8U, 1, 0, 256))
                    using (GpuMat gDst = new GpuMat())
                    using (Mat dst = new Mat())
                    using (Mat expected = new Mat())
                    {
                        CudaInvoke.BitwiseNot(host, gDst, null, stream);
                        stream.WaitForCompletion();
                        gDst.Download(dst);
                        CvInvoke.BitwiseNot(host, expected);
                        Assert.That(dst.Equals(expected), Is.True);
                    }

                    //A second stream gets the second stack, a third one falls back to normal allocations
                    using (Stream stream2 = new Stream())
                    using (Stream stream3 = new Stream())
                    using (CudaBufferPool pool2 = new CudaBufferPool(stream2))
                    using (CudaBufferPool pool3 = new CudaBufferPool(stream3))
                    {
                        long q = pool2.GetBuffer(10, 10, DepthType.Cv8U, 1).DataPointer.ToInt64();
                        Assert.That(Math.Abs(q - p1), Is.EqualTo((long)stackSize));
                        GpuMat b = pool3.GetBuffer(10, 10, DepthType.Cv8U, 1);
                        Assert.That(b.IsEmpty, Is.False);
                    }
                }
            }
            finally
            {
                CudaInvoke.SetBufferPoolUsage(false);
            }
            //No stream with a stack is alive any more: give the memory of the pool back
            CudaInvoke.SetBufferPoolConfig(CudaInvoke.GetDevice(), 0, 0);

            using (Stream stream = new Stream())
            using (CudaBufferPool pool = new CudaBufferPool(stream))
                Assert.That(pool.GetBuffer(10, 10, DepthType.Cv8U, 1).IsEmpty, Is.False);
        }

        [Test]
        public void TestCudaStreamWrap()
        {
            if (!CudaInvoke.HasCuda)
                return;
            using (Mat m = RandomMat(100, 100, DepthType.Cv8U, 1, 0, 256))
            using (Mat expected = new Mat())
            using (Mat result = new Mat())
            using (GpuMat g = new GpuMat(m))
            using (GpuMat dst = new GpuMat())
            using (Stream stream = new Stream())
            {
                CvInvoke.BitwiseNot(m, expected);
                Assert.That(stream.CudaPtr, Is.Not.EqualTo(IntPtr.Zero));
                using (Stream wrapped = Stream.Wrap(stream.CudaPtr))
                {
                    Assert.That(wrapped.CudaPtr, Is.EqualTo(stream.CudaPtr));
                    CudaInvoke.BitwiseNot(g, dst, null, wrapped);
                    wrapped.WaitForCompletion();
                    Assert.That(wrapped.Completed, Is.True);
                    dst.Download(result);
                    Assert.That(result.Equals(expected), Is.True);
                }
                //The CUDA stream is still valid after the wrapper is disposed
                CudaInvoke.BitwiseNot(g, dst, null, stream);
                stream.WaitForCompletion();
            }

            //The default stream
            using (Stream wrapped = Stream.Wrap(IntPtr.Zero))
            using (GpuMat g = new GpuMat(10, 10, DepthType.Cv8U, 1))
            {
                g.SetTo(new MCvScalar(3), null, wrapped);
                wrapped.WaitForCompletion();
                Assert.That(CudaInvoke.Sum(g).V0, Is.EqualTo(300));
            }
        }

        [Test]
        public void TestCudaEnsureSizeIsEnough()
        {
            if (!CudaInvoke.HasCuda)
                return;
            using (GpuMat g = new GpuMat())
            {
                Assert.That(g.DataPointer, Is.EqualTo(IntPtr.Zero));
                CudaInvoke.EnsureSizeIsEnough(100, 120, DepthType.Cv8U, 3, g);
                Assert.That(g.Size, Is.EqualTo(new Size(120, 100)));
                Assert.That(g.NumberOfChannels, Is.EqualTo(3));
                IntPtr data = g.DataPointer;
                Assert.That(data, Is.Not.EqualTo(IntPtr.Zero));
                Assert.That(g.Step, Is.GreaterThanOrEqualTo(360));

                //Smaller: the same memory, with the new size
                CudaInvoke.EnsureSizeIsEnough(40, 50, DepthType.Cv8U, 3, g);
                Assert.That(g.Size, Is.EqualTo(new Size(50, 40)));
                Assert.That(g.DataPointer, Is.EqualTo(data));
                //Back to the first size: still the same memory
                CudaInvoke.EnsureSizeIsEnough(100, 120, DepthType.Cv8U, 3, g);
                Assert.That(g.Size, Is.EqualTo(new Size(120, 100)));
                Assert.That(g.DataPointer, Is.EqualTo(data));
                g.SetTo(new MCvScalar(1, 1, 1));
                Assert.That(CudaInvoke.Sum(g).V1, Is.EqualTo(100.0 * 120));

                //Larger, or another type: new memory
                CudaInvoke.EnsureSizeIsEnough(300, 400, DepthType.Cv8U, 3, g);
                Assert.That(g.Size, Is.EqualTo(new Size(400, 300)));
                CudaInvoke.EnsureSizeIsEnough(10, 10, DepthType.Cv32F, 1, g);
                Assert.That(g.Size, Is.EqualTo(new Size(10, 10)));
                Assert.That(g.Depth, Is.EqualTo(DepthType.Cv32F));

                Assert.Throws<CvException>(() => CudaInvoke.EnsureSizeIsEnough(-1, 10, DepthType.Cv8U, 1, g));
                Assert.Throws<CvException>(() => CudaInvoke.EnsureSizeIsEnough(10, -1, DepthType.Cv8U, 1, g));
            }

            //A Mat and a HostMem
            using (Mat m = new Mat())
            using (CudaHostMem hostMem = new CudaHostMem())
            {
                CudaInvoke.EnsureSizeIsEnough(30, 40, DepthType.Cv16S, 1, m);
                Assert.That(m.Size, Is.EqualTo(new Size(40, 30)));
                IntPtr data = m.DataPointer;
                CudaInvoke.EnsureSizeIsEnough(10, 20, DepthType.Cv16S, 1, m);
                Assert.That(m.Size, Is.EqualTo(new Size(20, 10)));
                Assert.That(m.DataPointer, Is.EqualTo(data));

                CudaInvoke.EnsureSizeIsEnough(30, 40, DepthType.Cv16S, 1, hostMem);
                Assert.That(hostMem.Size, Is.EqualTo(new Size(40, 30)));
                data = hostMem.DataPointer;
                CudaInvoke.EnsureSizeIsEnough(10, 20, DepthType.Cv16S, 1, hostMem);
                Assert.That(hostMem.Size, Is.EqualTo(new Size(20, 10)));
                Assert.That(hostMem.DataPointer, Is.EqualTo(data));
            }
        }

        [Test]
        public void TestGpuMatFromCudaMemory()
        {
            if (!CudaInvoke.HasCuda)
                return;
            //The equivalent of cv::cuda::createGpuMatFromCudaMemory
            using (GpuMat owner = new GpuMat(48, 64, DepthType.Cv8U, 3))
            using (Mat m = new Mat())
            {
                owner.SetTo(new MCvScalar(0, 0, 0));
                using (GpuMat header = new GpuMat(owner.Size.Height, owner.Size.Width, DepthType.Cv8U, 3, owner.DataPointer, owner.Step))
                {
                    Assert.That(header.DataPointer, Is.EqualTo(owner.DataPointer));
                    Assert.That(header.Step, Is.EqualTo(owner.Step));
                    Assert.That(header.Size, Is.EqualTo(owner.Size));
                    header.SetTo(new MCvScalar(4, 5, 6));
                }
                //The memory still belongs to the owner
                owner.Download(m);
                MCvScalar sum = CvInvoke.Sum(m);
                Assert.That(sum.V0, Is.EqualTo(4.0 * 48 * 64));
                Assert.That(sum.V2, Is.EqualTo(6.0 * 48 * 64));

                //A step that is too small for a row
                Assert.Throws<CvException>(() => { using (GpuMat h = new GpuMat(48, 64, DepthType.Cv8U, 3, owner.DataPointer, 10)) { } });
            }
        }

        private static double MeanAbsDiff(IInputArray a, IInputArray b)
        {
            using (Mat diff = new Mat())
            {
                CvInvoke.AbsDiff(a, b, diff);
                MCvScalar mean = CvInvoke.Mean(diff);
                return Math.Max(Math.Max(mean.V0, mean.V1), Math.Max(mean.V2, mean.V3));
            }
        }

        private static float Median(Mat m)
        {
            using (Mat c = new Mat())
            {
                m.ConvertTo(c, DepthType.Cv32F);
                float[] values = new float[c.Rows * c.Cols];
                Marshal.Copy(c.DataPointer, values, 0, values.Length);
                Array.Sort(values);
                return values[values.Length / 2];
            }
        }

        [Test]
        public void TestCudaNVSurfaceToColorConverter()
        {
            if (!CudaInvoke.HasCuda)
                return;
            const int width = 64, height = 48;
            using (Mat noise = RandomMat(6, 8, DepthType.Cv8U, 3, 40, 216))
            using (Mat bgr = new Mat())
            using (Mat i420 = new Mat())
            using (Mat hostBgr = new Mat())
            using (Mat nv12 = new Mat(height * 3 / 2, width, DepthType.Cv8U, 1))
            using (GpuMat gNv12 = new GpuMat())
            using (GpuMat gColor = new GpuMat())
            using (Mat color = new Mat())
            using (Stream stream = new Stream())
            using (CudaNVSurfaceToColorConverter converter = new CudaNVSurfaceToColorConverter(CudaVideoReader.ColorSpaceStandard.Bt601))
            {
                //A smooth image, converted to NV12 on the host: the Y plane, then the U and V values interleaved
                CvInvoke.Resize(noise, bgr, new Size(width, height), 0, 0, Inter.Cubic);
                CvInvoke.CvtColor(bgr, i420, ColorConversion.Bgr2YuvI420);
                Assert.That(i420.Size, Is.EqualTo(new Size(width, height * 3 / 2)));
                //The reference: the same YUV data converted back on the host (BT.601, limited range)
                CvInvoke.CvtColor(i420, hostBgr, ColorConversion.Yuv2BgrI420);
                byte[] src = new byte[width * height * 3 / 2];
                byte[] dst = new byte[src.Length];
                Marshal.Copy(i420.DataPointer, src, 0, src.Length);
                Array.Copy(src, dst, width * height);
                int uOffset = width * height, vOffset = uOffset + width * height / 4;
                for (int r = 0; r < height / 2; r++)
                    for (int c = 0; c < width / 2; c++)
                    {
                        dst[uOffset + r * width + 2 * c] = src[uOffset + r * (width / 2) + c];
                        dst[uOffset + r * width + 2 * c + 1] = src[vOffset + r * (width / 2) + c];
                    }
                Marshal.Copy(dst, 0, nv12.DataPointer, dst.Length);
                gNv12.Upload(nv12);

                Assert.That(converter.Convert(gNv12, gColor, CudaVideoReader.SurfaceFormat.Nv12, CudaVideoWriter.ColorFormat.Bgr), Is.True);
                gColor.Download(color);
                Assert.That(color.Size, Is.EqualTo(bgr.Size));
                Assert.That(color.NumberOfChannels, Is.EqualTo(3));
                Assert.That(color.Depth, Is.EqualTo(DepthType.Cv8U));
                Assert.That(MaxAbsDiff(hostBgr, color), Is.LessThanOrEqualTo(2));

                //The other color formats, asynchronously
                using (Mat rgb = new Mat())
                using (Mat bgra = new Mat())
                using (Mat gray = new Mat())
                using (Mat expected = new Mat())
                {
                    converter.Convert(gNv12, gColor, CudaVideoReader.SurfaceFormat.Nv12, CudaVideoWriter.ColorFormat.Rgb, CudaNVSurfaceToColorConverter.BitDepth.Unchanged, false, stream);
                    stream.WaitForCompletion();
                    gColor.Download(rgb);
                    CvInvoke.CvtColor(color, expected, ColorConversion.Bgr2Rgb);
                    Assert.That(MaxAbsDiff(expected, rgb), Is.EqualTo(0));

                    converter.Convert(gNv12, gColor, CudaVideoReader.SurfaceFormat.Nv12, CudaVideoWriter.ColorFormat.Bgra);
                    gColor.Download(bgra);
                    Assert.That(bgra.NumberOfChannels, Is.EqualTo(4));
                    CvInvoke.CvtColor(bgra, expected, ColorConversion.Bgra2Bgr);
                    Assert.That(MaxAbsDiff(expected, color), Is.EqualTo(0));

                    converter.Convert(gNv12, gColor, CudaVideoReader.SurfaceFormat.Nv12, CudaVideoWriter.ColorFormat.Gray);
                    gColor.Download(gray);
                    Assert.That(gray.NumberOfChannels, Is.EqualTo(1));
                    Assert.That(gray.Size, Is.EqualTo(bgr.Size));
                    CvInvoke.CvtColor(hostBgr, expected, ColorConversion.Bgr2Gray);
                    Assert.That(MeanAbsDiff(expected, gray), Is.LessThan(2));

                    //The planes one below the other
                    converter.Convert(gNv12, gColor, CudaVideoReader.SurfaceFormat.Nv12, CudaVideoWriter.ColorFormat.Bgr, CudaNVSurfaceToColorConverter.BitDepth.Unchanged, true);
                    Assert.That(gColor.Size, Is.EqualTo(new Size(width, height * 3)));
                    Assert.That(gColor.NumberOfChannels, Is.EqualTo(1));

                    //16 bit output
                    converter.Convert(gNv12, gColor, CudaVideoReader.SurfaceFormat.Nv12, CudaVideoWriter.ColorFormat.Bgr, CudaNVSurfaceToColorConverter.BitDepth.Sixteen);
                    Assert.That(gColor.Depth, Is.EqualTo(DepthType.Cv16U));
                    Assert.That(gColor.Size, Is.EqualTo(bgr.Size));
                }

                //A 16 bit surface, and 3 full planes
                using (GpuMat gP016 = new GpuMat())
                using (GpuMat gYuv444 = new GpuMat(height * 3, width, DepthType.Cv8U, 1))
                using (GpuMat gYuv444_16 = new GpuMat(height * 3, width, DepthType.Cv16U, 1))
                using (Mat fromP016 = new Mat())
                {
                    gNv12.ConvertTo(gP016, DepthType.Cv16U, 256);
                    converter.Convert(gP016, gColor, CudaVideoReader.SurfaceFormat.P016, CudaVideoWriter.ColorFormat.Bgr, CudaNVSurfaceToColorConverter.BitDepth.Eight);
                    gColor.Download(fromP016);
                    Assert.That(fromP016.Depth, Is.EqualTo(DepthType.Cv8U));
                    Assert.That(MaxAbsDiff(fromP016, color), Is.LessThanOrEqualTo(2));

                    gYuv444.SetTo(new MCvScalar(128));
                    converter.Convert(gYuv444, gColor, CudaVideoReader.SurfaceFormat.Yuv444, CudaVideoWriter.ColorFormat.Bgr);
                    Assert.That(gColor.Size, Is.EqualTo(new Size(width, height)));
                    gYuv444_16.SetTo(new MCvScalar(32768));
                    converter.Convert(gYuv444_16, gColor, CudaVideoReader.SurfaceFormat.Yuv444_16Bit, CudaVideoWriter.ColorFormat.Rgba);
                    Assert.That(gColor.Size, Is.EqualTo(new Size(width, height)));
                    Assert.That(gColor.Depth, Is.EqualTo(DepthType.Cv16U));
                }

                //Surfaces that do not match the format. The device code would read past the end of them.
                using (GpuMat g16 = new GpuMat(height * 3 / 2, width, DepthType.Cv16U, 1))
                using (GpuMat gRows = new GpuMat(height + 2, width, DepthType.Cv8U, 1))
                using (GpuMat gOdd = new GpuMat(height * 3 / 2, width + 1, DepthType.Cv8U, 1))
                using (GpuMat gColor3 = new GpuMat(height * 3 / 2, width, DepthType.Cv8U, 3))
                using (GpuMat gFloat = new GpuMat(height * 3 / 2, width, DepthType.Cv32F, 1))
                using (GpuMat gEmpty = new GpuMat())
                {
                    Assert.Throws<CvException>(() => converter.Convert(g16, gColor, CudaVideoReader.SurfaceFormat.Nv12, CudaVideoWriter.ColorFormat.Bgr));
                    Assert.Throws<CvException>(() => converter.Convert(gNv12, gColor, CudaVideoReader.SurfaceFormat.P016, CudaVideoWriter.ColorFormat.Bgr));
                    Assert.Throws<CvException>(() => converter.Convert(gNv12, gColor, CudaVideoReader.SurfaceFormat.Yuv444_16Bit, CudaVideoWriter.ColorFormat.Bgr));
                    Assert.Throws<CvException>(() => converter.Convert(gRows, gColor, CudaVideoReader.SurfaceFormat.Nv12, CudaVideoWriter.ColorFormat.Bgr));
                    Assert.Throws<CvException>(() => converter.Convert(gRows, gColor, CudaVideoReader.SurfaceFormat.Yuv444, CudaVideoWriter.ColorFormat.Bgr));
                    Assert.Throws<CvException>(() => converter.Convert(gOdd, gColor, CudaVideoReader.SurfaceFormat.Nv12, CudaVideoWriter.ColorFormat.Bgr));
                    Assert.Throws<CvException>(() => converter.Convert(gColor3, gColor, CudaVideoReader.SurfaceFormat.Nv12, CudaVideoWriter.ColorFormat.Bgr));
                    Assert.Throws<CvException>(() => converter.Convert(gFloat, gColor, CudaVideoReader.SurfaceFormat.Nv12, CudaVideoWriter.ColorFormat.Bgr));
                    Assert.Throws<CvException>(() => converter.Convert(gEmpty, gColor, CudaVideoReader.SurfaceFormat.Nv12, CudaVideoWriter.ColorFormat.Bgr));
                    Assert.Throws<CvException>(() => converter.Convert(gNv12, gColor, (CudaVideoReader.SurfaceFormat)4, CudaVideoWriter.ColorFormat.Bgr));
                    Assert.Throws<CvException>(() => converter.Convert(gNv12, gColor, CudaVideoReader.SurfaceFormat.Nv12, CudaVideoWriter.ColorFormat.NvNv12));
                    Assert.Throws<CvException>(() => converter.Convert(gNv12, gColor, CudaVideoReader.SurfaceFormat.Nv12, CudaVideoWriter.ColorFormat.Undefined));
                    Assert.Throws<CvException>(() => converter.Convert(gNv12, gColor, CudaVideoReader.SurfaceFormat.Nv12, CudaVideoWriter.ColorFormat.Bgr, (CudaNVSurfaceToColorConverter.BitDepth)3));
                }
            }

            //The full range, and another color space
            using (CudaNVSurfaceToColorConverter converter = new CudaNVSurfaceToColorConverter(CudaVideoReader.ColorSpaceStandard.Bt709, true))
            using (GpuMat gNv12 = new GpuMat(12, 16, DepthType.Cv8U, 1))
            using (GpuMat gColor = new GpuMat())
            using (Mat color = new Mat())
            {
                //Gray: the same value in the 3 channels
                gNv12.SetTo(new MCvScalar(128));
                converter.Convert(gNv12, gColor, CudaVideoReader.SurfaceFormat.Nv12, CudaVideoWriter.ColorFormat.Bgr);
                gColor.Download(color);
                Assert.That(color.Size, Is.EqualTo(new Size(16, 8)));
                MCvScalar mean = CvInvoke.Mean(color);
                Assert.That(mean.V0, Is.EqualTo(128).Within(2));
                Assert.That(mean.V1, Is.EqualTo(128).Within(2));
                Assert.That(mean.V2, Is.EqualTo(128).Within(2));
            }
        }

        [Test]
        public void TestCudaMapHist()
        {
            if (!CudaInvoke.HasCuda)
                return;
            using (GpuMat hist = new GpuMat(1, 256, DepthType.Cv32S, 1))
            using (GpuMat bytes = new GpuMat(1, 256, DepthType.Cv8U, 1))
            using (GpuMat twoRows = new GpuMat(2, 256, DepthType.Cv32S, 1))
            using (GpuMat empty = new GpuMat())
            using (Mat histFull = new Mat())
            {
                hist.SetTo(new MCvScalar(1));
                bool supported = true;
                try
                {
                    CudaInvoke.MapHist(hist, histFull);
                }
                catch (CvException)
                {
                    //A build without the NVIDIA Video Codec SDK
                    supported = false;
                    Trace.WriteLine("MapHist is not available in this build.");
                }
                if (supported)
                {
                    Assert.That(histFull.Size, Is.EqualTo(new Size(256, 1)));
                    Assert.That(histFull.Depth, Is.EqualTo(DepthType.Cv32S));
                    //Nothing is lost
                    Assert.That(CvInvoke.Sum(histFull).V0, Is.EqualTo(256));
                }
                //A histogram that is not a row of integers: the bins would be read past its end
                Assert.Throws<CvException>(() => CudaInvoke.MapHist(bytes, histFull));
                Assert.Throws<CvException>(() => CudaInvoke.MapHist(twoRows, histFull));
                Assert.Throws<CvException>(() => CudaInvoke.MapHist(empty, histFull));
            }
        }

        [Test]
        public void TestCudaImagePyramid()
        {
            if (!CudaInvoke.HasCuda)
                return;
            Size size = new Size(128, 96);
            foreach (DepthType depth in new DepthType[] { DepthType.Cv8U, DepthType.Cv16U, DepthType.Cv32F })
                foreach (int channels in new int[] { 1, 3, 4 })
                    using (Mat noise = RandomMat(6, 8, depth, channels, 20, 200))
                    using (Mat image = new Mat())
                    using (GpuMat gImage = new GpuMat())
                    using (GpuMat gLayer = new GpuMat())
                    using (Mat layer = new Mat())
                    using (Mat expected = new Mat())
                    using (Stream stream = new Stream())
                    {
                        String name = String.Format("{0}C{1}", depth, channels);
                        CvInvoke.Resize(noise, image, size, 0, 0, Inter.Cubic);
                        gImage.Upload(image);
                        using (CudaImagePyramid pyramid = new CudaImagePyramid(gImage))
                        {
                            //The full size is the image itself
                            pyramid.GetLayer(gLayer, size);
                            gLayer.Download(layer);
                            Assert.That(MaxAbsDiff(image, layer), Is.EqualTo(0), name);

                            //Smaller sizes are close to a resize on the host
                            foreach (Size s in new Size[] { new Size(64, 48), new Size(32, 24), new Size(50, 40), new Size(100, 90), new Size(5, 3), new Size(1, 1) })
                            {
                                pyramid.GetLayer(gLayer, s, stream);
                                stream.WaitForCompletion();
                                gLayer.Download(layer);
                                Assert.That(layer.Size, Is.EqualTo(s), name);
                                Assert.That(layer.Depth, Is.EqualTo(depth), name);
                                Assert.That(layer.NumberOfChannels, Is.EqualTo(channels), name);
                                if (s.Width >= 32)
                                {
                                    CvInvoke.Resize(image, expected, s, 0, 0, Inter.Area);
                                    Assert.That(MeanAbsDiff(expected, layer), Is.LessThan(6), name + " " + s);
                                }
                            }

                            Assert.Throws<CvException>(() => pyramid.GetLayer(gLayer, new Size(129, 96)));
                            Assert.Throws<CvException>(() => pyramid.GetLayer(gLayer, new Size(128, 97)));
                            Assert.Throws<CvException>(() => pyramid.GetLayer(gLayer, new Size(0, 10)));
                            Assert.Throws<CvException>(() => pyramid.GetLayer(gLayer, new Size(10, -1)));
                            Assert.Throws<CvException>(() => pyramid.GetLayer(layer, new Size(64, 48)));
                        }

                        //A given number of layers, built asynchronously
                        using (CudaImagePyramid pyramid = new CudaImagePyramid(gImage, 2, stream))
                        {
                            stream.WaitForCompletion();
                            pyramid.GetLayer(gLayer, new Size(64, 48));
                            Assert.That(gLayer.Size, Is.EqualTo(new Size(64, 48)));
                            pyramid.GetLayer(gLayer, new Size(10, 10));
                            Assert.That(gLayer.Size, Is.EqualTo(new Size(10, 10)));
                        }

                        //An image on the host
                        Assert.Throws<CvException>(() => { using (CudaImagePyramid p = new CudaImagePyramid(image)) { } });
                    }

            using (GpuMat empty = new GpuMat())
            using (GpuMat doubles = new GpuMat(16, 16, DepthType.Cv64F, 1))
            using (GpuMat five = new GpuMat(16, 16, DepthType.Cv8U, 5))
            using (GpuMat pixel = new GpuMat(1, 1, DepthType.Cv8U, 1))
            using (GpuMat gLayer = new GpuMat())
            {
                Assert.Throws<CvException>(() => { using (CudaImagePyramid p = new CudaImagePyramid(empty)) { } });
                Assert.Throws<CvException>(() => { using (CudaImagePyramid p = new CudaImagePyramid(doubles)) { } });
                Assert.Throws<CvException>(() => { using (CudaImagePyramid p = new CudaImagePyramid(five)) { } });
                pixel.SetTo(new MCvScalar(9));
                using (CudaImagePyramid p = new CudaImagePyramid(pixel))
                {
                    p.GetLayer(gLayer, new Size(1, 1));
                    Assert.That(CudaInvoke.Sum(gLayer).V0, Is.EqualTo(9));
                }
            }
        }

        [Test]
        public void TestCudaCalcOpticalFlowBM()
        {
            if (!CudaInvoke.HasCuda)
                return;
            const int dx = 4, dy = 2;
            Size size = new Size(160, 120);
            using (Mat noise = RandomMat(40, 50, DepthType.Cv8U, 1, 0, 256))
            using (Mat texture = new Mat())
            using (GpuMat gPrev = new GpuMat())
            using (GpuMat gCurr = new GpuMat())
            using (GpuMat velx = new GpuMat())
            using (GpuMat vely = new GpuMat())
            using (GpuMat buf = new GpuMat())
            using (Mat vx = new Mat())
            using (Mat vy = new Mat())
            using (Stream stream = new Stream())
            {
                CvInvoke.Resize(noise, texture, new Size(size.Width + 16, size.Height + 16), 0, 0, Inter.Cubic);
                //The content of the second image is the content of the first, moved by (dx, dy)
                using (Mat prev = new Mat(texture, new Rectangle(8, 8, size.Width, size.Height)))
                using (Mat curr = new Mat(texture, new Rectangle(8 - dx, 8 - dy, size.Width, size.Height)))
                using (Mat p = prev.Clone())
                using (Mat c = curr.Clone())
                {
                    gPrev.Upload(p);
                    gCurr.Upload(c);
                }

                Size block = new Size(8, 8), shift = new Size(8, 8), range = new Size(8, 8);
                for (int pass = 0; pass < 3; pass++)
                {
                    //The third pass starts from the result of the second
                    CudaInvoke.CalcOpticalFlowBM(gPrev, gCurr, block, shift, range, pass == 2, velx, vely, buf, pass == 0 ? null : stream);
                    stream.WaitForCompletion();
                    velx.Download(vx);
                    vely.Download(vy);
                    Assert.That(vx.Size, Is.EqualTo(new Size(20, 15)));
                    Assert.That(vy.Size, Is.EqualTo(new Size(20, 15)));
                    Assert.That(vx.Depth, Is.EqualTo(DepthType.Cv32F));
                    //The velocity points from the second image back to the first
                    Assert.That(Median(vx), Is.EqualTo(-dx).Within(1), "pass " + pass);
                    Assert.That(Median(vy), Is.EqualTo(-dy).Within(1), "pass " + pass);
                }

                //Other block and shift sizes
                CudaInvoke.CalcOpticalFlowBM(gPrev, gCurr, new Size(16, 12), new Size(5, 7), new Size(6, 10), false, velx, vely, buf);
                Assert.That(velx.Size, Is.EqualTo(new Size((160 - 16 + 5) / 5, (120 - 12 + 7) / 7)));
                CudaInvoke.CalcOpticalFlowBM(gPrev, gCurr, new Size(16, 12), new Size(5, 7), new Size(10, 6), false, velx, vely, buf);
                CudaInvoke.CalcOpticalFlowBM(gPrev, gCurr, block, shift, new Size(0, 0), false, velx, vely, buf);
                CudaInvoke.CalcOpticalFlowBM(gPrev, gCurr, size, shift, range, false, velx, vely, buf);
                Assert.That(velx.Size, Is.EqualTo(new Size(1, 1)));

                using (GpuMat gSmall = new GpuMat(60, 80, DepthType.Cv8U, 1))
                using (GpuMat gColor = new GpuMat(size.Height, size.Width, DepthType.Cv8U, 3))
                using (GpuMat gEmpty = new GpuMat())
                using (GpuMat v1 = new GpuMat())
                using (GpuMat v2 = new GpuMat())
                {
                    //A shift size of 0 is a division by 0 in OpenCV
                    Assert.Throws<CvException>(() => CudaInvoke.CalcOpticalFlowBM(gPrev, gCurr, block, new Size(0, 8), range, false, v1, v2, buf));
                    Assert.Throws<CvException>(() => CudaInvoke.CalcOpticalFlowBM(gPrev, gCurr, block, new Size(8, -1), range, false, v1, v2, buf));
                    Assert.Throws<CvException>(() => CudaInvoke.CalcOpticalFlowBM(gPrev, gCurr, new Size(0, 8), shift, range, false, v1, v2, buf));
                    Assert.Throws<CvException>(() => CudaInvoke.CalcOpticalFlowBM(gPrev, gCurr, new Size(161, 8), shift, range, false, v1, v2, buf));
                    Assert.Throws<CvException>(() => CudaInvoke.CalcOpticalFlowBM(gPrev, gCurr, block, shift, new Size(-1, 8), false, v1, v2, buf));
                    Assert.Throws<CvException>(() => CudaInvoke.CalcOpticalFlowBM(gPrev, gCurr, block, shift, new Size(8, 100000), false, v1, v2, buf));
                    Assert.Throws<CvException>(() => CudaInvoke.CalcOpticalFlowBM(gPrev, gSmall, block, shift, range, false, v1, v2, buf));
                    Assert.Throws<CvException>(() => CudaInvoke.CalcOpticalFlowBM(gColor, gColor, block, shift, range, false, v1, v2, buf));
                    Assert.Throws<CvException>(() => CudaInvoke.CalcOpticalFlowBM(gEmpty, gEmpty, block, shift, range, false, v1, v2, buf));
                    //No earlier result to start from
                    Assert.Throws<CvException>(() => CudaInvoke.CalcOpticalFlowBM(gPrev, gCurr, block, shift, range, true, v1, v2, buf));
                }
            }
        }
    }
}
