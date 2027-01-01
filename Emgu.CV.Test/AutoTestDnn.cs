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
    public class AutoTestDnn
    {
#if !(__IOS__ || NETFX_CORE)

        private static String[] ReadClassNames(String fileName)
        {
            return File.ReadAllLines(fileName);
        }

        /* Find best class for the blob (i. e. class with maximal probability) */
        private static void GetMaxClass(Mat probBlob, out int classId, out double classProb)
        {
            //Mat matRef = probBlob.MatRef();
            Mat probMat = probBlob.Reshape(1, 1); //reshape the blob to 1x1000 matrix
            Point minLoc = new Point(), maxLoc = new Point();
            double minVal = 0, maxVal = 0;
            CvInvoke.MinMaxLoc(probMat, ref minVal, ref maxVal, ref minLoc, ref maxLoc);
            classId = maxLoc.X;
            classProb = maxVal;
        }

#endif

        [Test]
        public void TestBlobFromImageInterpolation()
        {
            using (Mat img = new Mat(new Size(100, 80), DepthType.Cv8U, 3))
            {
                CvInvoke.Randu(img, new MCvScalar(), new MCvScalar(255, 255, 255));
                using (Mat blobLinear = DnnInvoke.BlobFromImage(img, 1.0 / 255, new Size(64, 64)))
                using (Mat blobExact = DnnInvoke.BlobFromImage(img, 1.0 / 255, new Size(64, 64), new MCvScalar(), false, false, DepthType.Cv32F, Inter.LinearExact))
                using (Mat blobNearest = DnnInvoke.BlobFromImage(img, 1.0 / 255, new Size(64, 64), new MCvScalar(), false, false, DepthType.Cv32F, Inter.Nearest))
                {
                    EmguAssert.AreEqual(4, blobExact.Dims);
                    EmguAssert.AreEqual(64, blobExact.SizeOfDimension[3]);
                    EmguAssert.AreEqual(64, blobNearest.SizeOfDimension[3]);
                    EmguAssert.AreEqual(64, blobLinear.SizeOfDimension[3]);
                }
            }
        }

        private static float[] ToFloats(Mat m)
        {
            float[] values = new float[m.Total.ToInt32()];
            m.CopyTo(values);
            return values;
        }

        [Test]
        public void TestBlobFromImageWithParams()
        {
            using (Mat image = new Mat(50, 100, DepthType.Cv8U, 3))
            using (Mat blob = new Mat())
            {
                image.SetTo(new MCvScalar(10, 20, 30));

                //The defaults are the same as the ones of BlobFromImage
                using (Mat expected = DnnInvoke.BlobFromImage(image))
                using (Mat actual = DnnInvoke.BlobFromImageWithParams(image))
                {
                    EmguAssert.AreEqual(0.0, CvInvoke.Norm(expected, actual, NormType.L1));
                    EmguAssert.AreEqual("1,3,50,100", String.Join(",", actual.SizeOfDimension));
                }

                //Letterbox: the 20 x 10 image is in the middle of the 20 x 20 blob. The border is scaled as well.
                Image2BlobParams param = new Image2BlobParams
                {
                    ScaleFactor = new MCvScalar(1, 2, 3),
                    Mean = new MCvScalar(1, 2, 3),
                    Size = new Size(20, 20),
                    SwapRB = true,
                    PaddingMode = ImagePaddingMode.Letterbox,
                    BorderValue = new MCvScalar(100, 100, 100)
                };
                DnnInvoke.BlobFromImageWithParams(image, blob, param);
                float[] values = ToFloats(blob);
                float[] center = { 29, 36, 21 };
                float[] border = { 99, 196, 291 };
                for (int c = 0; c < 3; c++)
                {
                    EmguAssert.AreEqual(center[c], values[c * 400 + 10 * 20 + 10]);
                    EmguAssert.AreEqual(border[c], values[c * 400 + 2 * 20 + 10]);
                }

                //The same values with the channels last
                param.DataLayout = Dnn.DataLayout.Nhwc;
                using (Mat nhwc = DnnInvoke.BlobFromImageWithParams(image, param))
                {
                    EmguAssert.AreEqual("1,20,20,3", String.Join(",", nhwc.SizeOfDimension));
                    float[] v = ToFloats(nhwc);
                    for (int c = 0; c < 3; c++)
                        EmguAssert.AreEqual(center[c], v[(10 * 20 + 10) * 3 + c]);
                }

                using (Mat blobs = DnnInvoke.BlobFromImagesWithParams(new[] { image, image }, param))
                    EmguAssert.AreEqual("2,20,20,3", String.Join(",", blobs.SizeOfDimension));

                using (UMat umat = new UMat())
                using (UMat ublob = new UMat())
                using (Mat fromUMat = new Mat())
                {
                    image.CopyTo(umat);
                    param.DataLayout = Dnn.DataLayout.Nchw;
                    DnnInvoke.BlobFromImageWithParams(umat, ublob, param);
                    ublob.CopyTo(fromUMat);
                    EmguAssert.AreEqual(String.Join(",", values), String.Join(",", ToFloats(fromUMat)));
                    using (VectorOfUMat umats = new VectorOfUMat(umat))
                        DnnInvoke.BlobFromImagesWithParams(umats, fromUMat, param);
                    EmguAssert.AreEqual(String.Join(",", values), String.Join(",", ToFloats(fromUMat)));
                }

                //OpenCV would return a blob that was never filled
                using (Mat bgra = new Mat(50, 100, DepthType.Cv8U, 4))
                {
                    bgra.SetTo(new MCvScalar(1, 2, 3, 4));
                    Image2BlobParams nhwc = new Image2BlobParams { DataLayout = Dnn.DataLayout.Nhwc, SwapRB = true };
                    Assert.Throws<CvException>(() => DnnInvoke.BlobFromImageWithParams(bgra, nhwc));
                    Assert.Throws<CvException>(() => DnnInvoke.BlobFromImagesWithParams(new[] { bgra }, nhwc));
                    nhwc.SwapRB = false;
                    using (Mat b = DnnInvoke.BlobFromImageWithParams(bgra, nhwc))
                        EmguAssert.AreEqual(4, b.SizeOfDimension[3]);
                }

                Assert.Throws<CvException>(() => DnnInvoke.BlobFromImageWithParams(image, new Image2BlobParams { Size = new Size(-1, 5) }));
                Assert.Throws<CvException>(() => DnnInvoke.BlobFromImageWithParams(
                    image, new Image2BlobParams { Ddepth = DepthType.Cv8U, ScaleFactor = new MCvScalar(2, 2, 2) }));
                Assert.Throws<CvException>(() => DnnInvoke.BlobFromImagesWithParams(new Mat[0]));
                using (Mat empty = new Mat())
                    Assert.Throws<CvException>(() => DnnInvoke.BlobFromImageWithParams(empty));
            }
        }

        [Test]
        public void TestBlobRectToImageRect()
        {
            Size imageSize = new Size(400, 200);
            Image2BlobParams param = new Image2BlobParams { Size = new Size(100, 100), PaddingMode = ImagePaddingMode.Letterbox };
            EmguAssert.AreEqual(new Rectangle(40, 20, 80, 40), param.BlobRectToImageRect(new Rectangle(10, 30, 20, 10), imageSize));
            param.PaddingMode = ImagePaddingMode.CropCenter;
            EmguAssert.AreEqual(new Rectangle(120, 60, 40, 20), param.BlobRectToImageRect(new Rectangle(10, 30, 20, 10), imageSize));
            param.PaddingMode = ImagePaddingMode.Null;
            Rectangle[] rects = param.BlobRectsToImageRects(
                new[] { new Rectangle(10, 30, 20, 10), new Rectangle(0, 0, 100, 100) }, imageSize);
            EmguAssert.AreEqual(new Rectangle(40, 60, 80, 20), rects[0]);
            EmguAssert.AreEqual(new Rectangle(Point.Empty, imageSize), rects[1]);
            EmguAssert.AreEqual(0, param.BlobRectsToImageRects(new Rectangle[0], imageSize).Length);

            //Without a size the blob is as large as the image
            EmguAssert.AreEqual(rects[0], new Image2BlobParams().BlobRectToImageRect(rects[0], imageSize));
            Assert.Throws<CvException>(() => param.BlobRectToImageRect(rects[0], Size.Empty));
            param.Size = new Size(0, 10);
            Assert.Throws<CvException>(() => param.BlobRectToImageRect(rects[0], imageSize));
        }

        [Test]
        public void TestNMSBoxesBatched()
        {
            Rectangle[] boxes =
            {
                new Rectangle(10, 10, 100, 100), new Rectangle(12, 12, 100, 100), //Nearly the same
                new Rectangle(11, 11, 100, 100), //The same place, but another class
                new Rectangle(300, 300, 50, 50)
            };
            float[] scores = { 0.8f, 0.9f, 0.7f, 0.1f };
            int[] classIds = { 0, 0, 1, 1 };
            EmguAssert.AreEqual("1,2", String.Join(",", DnnInvoke.NMSBoxesBatched(boxes, scores, classIds, 0.5f, 0.5f)));
            EmguAssert.AreEqual("1", String.Join(",", DnnInvoke.NMSBoxes(boxes, scores, 0.5f, 0.5f)));
            EmguAssert.AreEqual("1", String.Join(",", DnnInvoke.NMSBoxesBatched(boxes, scores, classIds, 0.5f, 0.5f, 1.0f, 1)));

            //Different classes stay separate with negative coordinates and with large class ids
            Rectangle[] negative = { new Rectangle(0, 0, 50, 50), new Rectangle(-51, -51, 50, 50) };
            EmguAssert.AreEqual("0,1", String.Join(",", DnnInvoke.NMSBoxesBatched(
                negative, new[] { 0.9f, 0.8f }, new[] { 0, 1 }, 0.5f, 0.5f)));
            EmguAssert.AreEqual("1,2", String.Join(",", DnnInvoke.NMSBoxesBatched(
                boxes, scores, new[] { 100000000, 100000000, 100000001, 0 }, 0.5f, 0.5f)));

            EmguAssert.AreEqual(0, DnnInvoke.NMSBoxesBatched(new Rectangle[0], new float[0], new int[0], 0.5f, 0.5f).Length);
            Assert.Throws<CvException>(() => DnnInvoke.NMSBoxesBatched(boxes, scores, new[] { 0 }, 0.5f, 0.5f));
            Assert.Throws<CvException>(() => DnnInvoke.NMSBoxesBatched(boxes, new[] { 0.5f }, classIds, 0.5f, 0.5f));
        }

        //A tiny ONNX model with the input "data" (1 x 3 x 8 x 8). The output "prob" has two values for an image with
        //one color: the first channel, and the sum of the other two channels.
        private static Net CreateTinyNet()
        {
            return DnnInvoke.ReadNetFromONNX(Convert.FromBase64String(
                "CAc61gMKSQoEZGF0YQoBVxIIZmVhdHVyZXMaBGNvbnYiBENvbnYqFQoMa2VybmVsX3NoYXBlQANAA6ABByoRCgRwYWRzQAFAAUAB"
                + "QAGgAQcKGwoIZmVhdHVyZXMSBHJlbHUaA2FjdCIEUmVsdQonCgRyZWx1EgZwb29sZWQaBHBvb2wiEUdsb2JhbEF2ZXJhZ2VQb29s"
                + "Ch0KBnBvb2xlZBIEcHJvYhoEZmxhdCIHRmxhdHRlbhIBdCroAQgCCAMIAwgDEAFCAVdK2AEAAAAAAAAAAAAAAAAAAAAAAACAPwAA"
                + "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA"
                + "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAACAPwAAAAAAAAAA"
                + "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAACAPwAAAAAAAAAAAAAAAAAAAABaHgoEZGF0YRIWChQIARIQCgIIAQoCCAMKAggICgII"
                + "CGIWCgRwcm9iEg4KDAgBEggKAggBCgIIAkIECgAQCw=="));
        }

        [Test]
        public void TestNetInformation()
        {
            int[][] inputShapes = { new[] { 1, 3, 8, 8 } };
            using (Net net = CreateTinyNet())
            {
                EmguAssert.AreEqual(ModelFormat.Onnx, net.ModelFormat);
                String[] types = net.GetLayerTypes();
                EmguAssert.IsTrue(types.Length > 0);
                foreach (String type in types)
                    EmguAssert.IsTrue(net.GetLayersCount(type) > 0);
                EmguAssert.AreEqual(0, net.GetLayersCount("NoSuchLayer"));

                net.SetInputShape("data", inputShapes[0]);
                Assert.Throws<CvException>(() => net.SetInputShape("other", inputShapes[0]));

                int[][] inShapes, outShapes;
                net.GetLayerShapes(inputShapes, out inShapes, out outShapes);
                EmguAssert.AreEqual(1, inShapes.Length);
                EmguAssert.AreEqual("1,3,8,8", String.Join(",", inShapes[0]));
                EmguAssert.AreEqual(1, outShapes.Length);
                EmguAssert.AreEqual("1,2", String.Join(",", outShapes[0]));
                net.GetLayerShapes(new[] { new[] { 5, 3, 16, 16 } }, out inShapes, out outShapes, new[] { DepthType.Cv32F });
                EmguAssert.AreEqual("5,2", String.Join(",", outShapes[0]));

                //At least 2 filters x 27 weights for each of the 64 pixels
                Int64 flops = net.GetFLOPS(inputShapes);
                EmguAssert.IsTrue(flops >= 2 * 27 * 64);
                EmguAssert.IsTrue(net.GetFLOPS(new[] { new[] { 2, 3, 8, 8 } }) > flops);
                EmguAssert.IsTrue(net.GetFLOPS(0, inputShapes) <= flops);

                Assert.Throws<CvException>(() => net.GetFLOPS(1000, inputShapes));
                Assert.Throws<CvException>(() => net.GetFLOPS(new int[0][]));
                Assert.Throws<CvException>(() => net.GetFLOPS(inputShapes, new DepthType[0]));
                Assert.Throws<CvException>(() => net.GetFLOPS(new[] { new int[12] }));
                Assert.Throws<CvException>(() => net.GetLayerShapes(new[] { new[] { 8, 8 } }, out inShapes, out outShapes));
            }
        }

        [Test]
        public void TestNetProfiling()
        {
            using (Net net = CreateTinyNet())
            using (Mat image = new Mat(8, 8, DepthType.Cv32F, 3))
            {
                image.SetTo(new MCvScalar(1, 2, 3));
                EmguAssert.AreEqual(ProfilingMode.None, net.ProfilingMode);
                EmguAssert.AreEqual(TracingMode.None, net.TracingMode);
                net.TracingMode = TracingMode.Op;
                EmguAssert.AreEqual(TracingMode.Op, net.TracingMode);
                net.TracingMode = TracingMode.None;
                net.ProfilingMode = ProfilingMode.Detailed;
                EmguAssert.AreEqual(ProfilingMode.Detailed, net.ProfilingMode);
                EmguAssert.AreEqual(0, net.GetPerfProfileEntries().Length);
                net.FinalizeNet();

                using (Mat blob = DnnInvoke.BlobFromImageWithParams(image))
                {
                    net.SetInput(blob);
                    using (Mat output = net.Forward())
                        EmguAssert.AreEqual("1,5", String.Join(",", ToFloats(output)));
                    PerfProfileEntry[] layers = net.GetPerfProfileEntries();
                    EmguAssert.IsTrue(layers.Length > 0);
                    foreach (PerfProfileEntry e in layers)
                        EmguAssert.IsTrue(!String.IsNullOrEmpty(e.Name) && e.Milliseconds >= 0 && e.Count == 1);

                    net.ProfilingMode = ProfilingMode.Summary;
                    int count = 0;
                    foreach (PerfProfileEntry e in net.GetPerfProfileEntries())
                        count += e.Count;
                    EmguAssert.AreEqual(layers.Length, count);
                }
            }
        }

        [Test]
        public void TestModelOptions()
        {
            using (Net net = CreateTinyNet())
            using (ClassificationModel model = new ClassificationModel(net))
            using (Mat image = new Mat(8, 8, DepthType.Cv8U, 3))
            {
                image.SetTo(new MCvScalar(1, 2, 3));
                int id;
                float confidence;
                model.EnableWinograd(false);
                model.SetOutputNames(new[] { "prob" });
                EmguAssert.IsTrue(!model.EnableSoftmaxPostProcessing);
                model.Classify(image, out id, out confidence);
                EmguAssert.AreEqual(1, id);
                EmguAssert.AreEqual(5.0f, confidence);

                //A scale factor for each channel
                model.SetInputScale(new MCvScalar(10, 1, 1));
                model.Classify(image, out id, out confidence);
                EmguAssert.AreEqual(0, id);
                EmguAssert.AreEqual(10.0f, confidence);

                model.EnableSoftmaxPostProcessing = true;
                EmguAssert.IsTrue(model.EnableSoftmaxPostProcessing);
                model.Classify(image, out id, out confidence);
                EmguAssert.AreEqual(0, id);
                EmguAssert.IsTrue(Math.Abs(confidence - 1 / (1 + Math.Exp(-5))) < 1e-4);

                model.SetOutputNames(new[] { "missing" });
                Assert.Throws<CvException>(() => model.Classify(image, out id, out confidence));
            }
        }

        [Test]
        public void TestInferBbox()
        {
            const int grid = 23, anchors = 9, classes = 20;
            int cell = 11 * grid + 11; //The cell in the middle
            float[] scores = new float[grid * grid * anchors * classes];
            float[] confidence = new float[grid * grid * anchors];
            Action<int, int, float> add = (anchor, classId, score) =>
            {
                confidence[anchor] = 1.0f;
                scores[anchor * classes + classId] = score;
            };
            add(cell * anchors + 1, 14, 0.9f); //A person
            add((cell + 1) * anchors + 1, 14, 0.85f); //Nearly the same box, so it is removed
            add(cell * anchors + 4, 7, 0.95f); //A cat in the same place
            add(0, 2, 0.5f); //Below the threshold

            using (Mat deltaBbox = new Mat(new int[] { grid, grid, anchors * 4 }, DepthType.Cv32F, 1))
            using (Mat classScores = new Mat(grid * grid * anchors, classes, DepthType.Cv32F, 1))
            using (Mat confScores = new Mat(new int[] { grid, grid, anchors }, DepthType.Cv32F, 1))
            {
                deltaBbox.SetTo(new MCvScalar(0));
                classScores.SetTo(scores);
                confScores.SetTo(confidence);
                using (Emgu.CV.DnnObjdetect.InferBbox infer = new Emgu.CV.DnnObjdetect.InferBbox(deltaBbox, classScores, confScores))
                {
                    //The second call must not repeat the detections of the first one
                    for (int i = 0; i < 2; i++)
                    {
                        Emgu.CV.DnnObjdetect.InferBboxDetection[] found = infer.Filter(0.8);
                        EmguAssert.AreEqual(2, found.Length);
                        EmguAssert.AreEqual("cat", found[0].Label);
                        EmguAssert.AreEqual(7, found[0].ClassId);
                        EmguAssert.AreEqual(new Rectangle(191, 185, 34, 46), found[0].Region);
                        EmguAssert.AreEqual("person", found[1].Label);
                        EmguAssert.AreEqual(0.9f, found[1].Score);
                        EmguAssert.AreEqual(new Rectangle(176, 149, 64, 118), found[1].Region);
                    }
                    EmguAssert.AreEqual(3, infer.Filter(0.4).Length);
                    EmguAssert.AreEqual(0, infer.Filter(0.99).Length);
                }

                using (Mat empty = new Mat())
                {
                    Assert.Throws<CvException>(() => new Emgu.CV.DnnObjdetect.InferBbox(confScores, classScores, confScores));
                    Assert.Throws<CvException>(() => new Emgu.CV.DnnObjdetect.InferBbox(deltaBbox, empty, confScores));
                    Assert.Throws<CvException>(() => new Emgu.CV.DnnObjdetect.InferBbox(deltaBbox, classScores, empty));
                }
            }
        }
    }
}
