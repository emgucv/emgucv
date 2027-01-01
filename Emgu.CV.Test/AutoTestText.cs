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
    public class AutoTestText
    {
#if !NETFX_CORE

        [Test]
        public void TestVectorOfCvERStat()
        {
            //CvInvoke.CheckLibraryLoaded();
            int sizeOfElement = Emgu.Util.Toolbox.SizeOf<MCvERStat>();
            using (VectorOfERStat v = new VectorOfERStat())
            {

            }
        }

        [Test]
        public void TestERFilter()
        {
            CvInvoke.SanityCheck();
            bool checkInvert = true;
            using (Mat image = EmguAssert.LoadMat("scenetext01.jpg", ImreadModes.ColorBgr))
            using (ERFilterNM1 er1 = new ERFilterNM1(EmguAssert.GetFile("trained_classifierNM1.xml"), 8, 0.00025f, 0.13f, 0.4f, true, 0.1f))
            using (ERFilterNM2 er2 = new ERFilterNM2(EmguAssert.GetFile("trained_classifierNM2.xml"), 0.3f))
            {
                //using (Image<Gray, Byte> mask = new Image<Gray,byte>(image.Size.Width + 2, image.Size.Height + 2))
                int channelCount = image.NumberOfChannels;
                UMat[] channels = new UMat[checkInvert ? channelCount * 2 : channelCount];

                for (int i = 0; i < channelCount; i++)
                {
                    UMat c = new UMat();
                    CvInvoke.ExtractChannel(image, c, i);
                    channels[i] = c;
                }

                if (checkInvert)
                {
                    for (int i = 0; i < channelCount; i++)
                    {
                        UMat c = new UMat();
                        CvInvoke.BitwiseNot(channels[i], c);
                        channels[i + channelCount] = c;
                    }
                }

                VectorOfERStat[] regionVecs = new VectorOfERStat[channels.Length];


                for (int i = 0; i < regionVecs.Length; i++)
                    regionVecs[i] = new VectorOfERStat();

                /*
                for (int i = 0; i < channels.Length; i++)
                {
                   Emgu.CV.WinForms.ImageViewer.Show(channels[i]);
                }*/

                try
                {
                    for (int i = 0; i < channels.Length; i++)
                    {
                        er1.Run(channels[i], regionVecs[i]);
                        er2.Run(channels[i], regionVecs[i]);
                    }
                    using (VectorOfUMat vm = new VectorOfUMat(channels))
                    {
                        Rectangle[] regions = ERFilter.ERGrouping(image, vm, regionVecs, ERFilter.GroupingMethod.OrientationHoriz, EmguAssert.GetFile("trained_classifier_erGrouping.xml"), 0.5f);

                        /*
                        System.Runtime.Serialization.Formatters.Binary.BinaryFormatter formatter = new BinaryFormatter();
                        using (MemoryStream ms = new MemoryStream())
                        {
                            formatter.Serialize(ms, regionVecs);

                            VectorOfERStat rv2 = formatter.Deserialize(ms) as VectorOfERStat;
                        }*/

                        foreach (Rectangle rect in regions)
                            CvInvoke.Rectangle(image, rect, new MCvScalar(0,0,255), 2);
                            //image.Draw(rect, new Bgr(0, 0, 255), 2);

                    }
                }
                finally
                {
                    foreach (UMat tmp in channels)
                        if (tmp != null)
                            tmp.Dispose();
                    foreach (VectorOfERStat tmp in regionVecs)
                        if (tmp != null)
                            tmp.Dispose();
                }
                //Emgu.CV.WinForms.ImageViewer.Show(image);

            }

        }

        //The character that the OCR tests use for an area with this width
        private const String _ocrVocabulary = "abc";

        private static Mat DrawCharacters(params int[] xAndWidth)
        {
            Mat image = Mat.Zeros(10, 200, DepthType.Cv8U, 1);
            for (int i = 0; i < xAndWidth.Length; i += 2)
                CvInvoke.Rectangle(image, new Rectangle(xAndWidth[i], 2, xAndWidth[i + 1], 5), new MCvScalar(255), -1);
            return image;
        }

        private static Mat GetOcrTable(int size, double value)
        {
            Mat table = new Mat(size, size, DepthType.Cv64F, 1);
            table.SetTo(new MCvScalar(value));
            return table;
        }

        private static Mat LoadOcrTransitions()
        {
            Mat table = new Mat();
            using (FileStorage fs = new FileStorage(EmguAssert.GetFile("OCRHMM_transitions_table.xml"), FileStorage.Mode.Read))
            using (FileNode node = fs.GetNode("transition_probabilities"))
                node.ReadMat(table);
            return table;
        }

        [Test]
        public void TestOCRHMMTransitionsTable()
        {
            using (Mat table = new Mat())
            {
                TextInvoke.CreateOCRHMMTransitionsTable("abc", new String[] { "aab", "ab", "a" }, table);
                double[,] values = (double[,])table.GetData();
                EmguAssert.AreEqual(3, table.Rows);
                Assert.That(values[0, 0], Is.EqualTo(1.0 / 3).Within(1e-9));
                Assert.That(values[0, 1], Is.EqualTo(2.0 / 3).Within(1e-9));
                //No word has a character after these
                EmguAssert.AreEqual(0.0, values[1, 0]);
                EmguAssert.AreEqual(0.0, values[2, 2]);

                Assert.Throws<CvException>(() => TextInvoke.CreateOCRHMMTransitionsTable("abc", new String[] { "abd" }, table));
                Assert.Throws<CvException>(() => TextInvoke.CreateOCRHMMTransitionsTable("abc", new String[] { "" }, table));
                Assert.Throws<CvException>(() => TextInvoke.CreateOCRHMMTransitionsTable("abc", new String[0], table));
                Assert.Throws<CvException>(() => TextInvoke.CreateOCRHMMTransitionsTable("", new String[] { "a" }, table));
                Assert.Throws<CvException>(() => TextInvoke.CreateOCRHMMTransitionsTable("a\u00e4", new String[] { "a" }, table));
            }
        }

        [Test]
        public void TestOCRHMMDecoder()
        {
            using (Mat transitions = LoadOcrTransitions())
            using (Mat image = EmguAssert.LoadMat("scenetext_segmented_word03.jpg", ImreadModes.ColorBgr))
            using (Mat mask = EmguAssert.LoadMat("scenetext_segmented_word03_mask.png", ImreadModes.Grayscale))
            using (OCRHMMClassifier knn = new OCRHMMClassifier(EmguAssert.GetFile("OCRHMM_knn_model_data.xml.gz"), OCRHMMClassifier.ClassifierType.Knn))
            using (OCRHMMClassifier cnn = new OCRHMMClassifier(EmguAssert.GetFile("OCRBeamSearch_CNN_model_data.xml.gz"), OCRHMMClassifier.ClassifierType.Cnn))
            using (OCRHMMDecoder knnDecoder = new OCRHMMDecoder(knn, OCRHMMClassifier.DefaultVocabulary, transitions))
            using (OCRHMMDecoder cnnDecoder = new OCRHMMDecoder(cnn, OCRHMMClassifier.DefaultVocabulary, transitions))
            {
                //The decoder has a copy
                transitions.SetTo(new MCvScalar(0));

                for (int i = 0; i < 2; i++)
                {
                    BaseOCR.Word[] words;
                    EmguAssert.AreEqual("private Hire", knnDecoder.Run(mask, null, out words));
                    EmguAssert.AreEqual(2, words.Length);
                    EmguAssert.AreEqual("private", words[0].Text);
                    EmguAssert.AreEqual("Hire", words[1].Text);
                    EmguAssert.IsTrue(words[0].Confidence > 0);
                    EmguAssert.IsTrue(words[0].Region.Right < words[1].Region.Left);
                }
                EmguAssert.AreEqual("Private Hire", cnnDecoder.Run(image, mask));

                //Without a mask, the image must be binary
                Assert.Throws<CvException>(() => cnnDecoder.Run(image));
            }
        }

        [Test]
        public void TestOCRHMMDecoderCustomClassifier()
        {
            OCRHMMClassifier classifier = new OCRHMMClassifier((Mat m, out int[] classes, out double[] confidences) =>
            {
                classes = new int[] { m.Width % 3 };
                confidences = new double[] { 1 };
            });
            using (Mat transitions = GetOcrTable(3, 1.0 / 3))
            using (OCRHMMDecoder decoder = new OCRHMMDecoder(classifier, _ocrVocabulary, transitions))
            {
                int[] c;
                double[] p;
                using (Mat m = Mat.Zeros(4, 5, DepthType.Cv8U, 1))
                    classifier.Evaluate(m, out c, out p);
                Assert.That(c, Is.EqualTo(new int[] { 2 }));
                Assert.That(p, Is.EqualTo(new double[] { 1 }));

                //The decoder keeps what it needs
                classifier.Dispose();
                GC.Collect();
                GC.WaitForPendingFinalizers();

                BaseOCR.Word[] words;
                using (Mat image = DrawCharacters())
                {
                    EmguAssert.AreEqual(String.Empty, decoder.Run(image, null, out words));
                    EmguAssert.AreEqual(0, words.Length);
                    EmguAssert.AreEqual(String.Empty, decoder.Run(image, image, out words));
                }

                using (Mat image = DrawCharacters(3, 3, 8, 4, 14, 2, 60, 3, 65, 4, 71, 2, 75, 3))
                {
                    EmguAssert.AreEqual("bcc bcab", decoder.Run(image, null, out words));
                    //With a mask, the images of the characters are square, so the classes are different
                    EmguAssert.AreEqual("aaa aaaa", decoder.Run(image, image));
                    EmguAssert.AreEqual(2, words.Length);
                }

                //A word that is one column wide
                using (Mat image = DrawCharacters(9, 1, 60, 3, 65, 4, 71, 2, 75, 3, 80, 4, 86, 3))
                    EmguAssert.AreEqual("b bcabcb", decoder.Run(image));

                //More than 5 characters with no space between the columns
                using (Mat image = Mat.Zeros(60, 20, DepthType.Cv8U, 1))
                {
                    for (int i = 0; i < 7; i++)
                        CvInvoke.Rectangle(image, new Rectangle(2, 8 * i, 10, 4), new MCvScalar(255), -1);
                    Assert.Throws<CvException>(() => decoder.Run(image));
                }
            }
        }

        [Test]
        public void TestOCRHMMDecoderErrors()
        {
            OCRHMMClassifier.EvaluateCallback[] callbacks = new OCRHMMClassifier.EvaluateCallback[]
            {
                (Mat m, out int[] c, out double[] p) => { c = new int[] { 3 }; p = new double[] { 1 }; },
                (Mat m, out int[] c, out double[] p) => { c = new int[] { 0, -2 }; p = new double[] { 1, 0 }; },
                (Mat m, out int[] c, out double[] p) => { c = new int[] { 0, 1 }; p = new double[] { 1 }; },
                (Mat m, out int[] c, out double[] p) => { c = new int[0]; p = new double[0]; },
                (Mat m, out int[] c, out double[] p) => { c = null; p = null; }
            };
            using (Mat transitions = GetOcrTable(3, 0.5))
            using (Mat image = DrawCharacters(3, 3, 8, 4))
            {
                foreach (OCRHMMClassifier.EvaluateCallback callback in callbacks)
                    using (OCRHMMClassifier classifier = new OCRHMMClassifier(callback))
                    using (OCRHMMDecoder decoder = new OCRHMMDecoder(classifier, _ocrVocabulary, transitions))
                        Assert.Throws<CvException>(() => decoder.Run(image));

                using (OCRHMMClassifier classifier = new OCRHMMClassifier((Mat m, out int[] c, out double[] p) => throw new InvalidOperationException("test")))
                using (OCRHMMDecoder decoder = new OCRHMMDecoder(classifier, _ocrVocabulary, transitions))
                {
                    EmguAssert.AreEqual("test", Assert.Throws<InvalidOperationException>(() => decoder.Run(image)).Message);
                    //It is not reported again
                    CvInvoke.CheckError();
                    Assert.Throws<CvException>(() => new OCRHMMDecoder(classifier, "ab", transitions));
                    Assert.Throws<CvException>(() => new OCRHMMDecoder(classifier, "", transitions));
                    using (Mat large = GetOcrTable(63, 0.5))
                        Assert.Throws<CvException>(() => new OCRHMMDecoder(classifier, OCRHMMClassifier.DefaultVocabulary + "-", large));
                    using (Mat negative = GetOcrTable(3, -1))
                        Assert.Throws<CvException>(() => new OCRHMMDecoder(classifier, _ocrVocabulary, negative));
                    using (Mat floats = Mat.Zeros(3, 3, DepthType.Cv32F, 1))
                    {
                        Assert.Throws<CvException>(() => new OCRHMMDecoder(classifier, _ocrVocabulary, floats));
                        Assert.Throws<CvException>(() => new OCRHMMDecoder(classifier, _ocrVocabulary, transitions, floats));
                    }
                }
            }
            Assert.Throws<CvException>(() => new OCRHMMClassifier("missing.xml", OCRHMMClassifier.ClassifierType.Knn));
            Assert.Throws<CvException>(() => new OCRHMMClassifier("missing.xml", OCRHMMClassifier.ClassifierType.Cnn));
            //A file without a model
            Assert.Throws<CvException>(() => new OCRHMMClassifier(EmguAssert.GetFile("OCRHMM_transitions_table.xml"), OCRHMMClassifier.ClassifierType.Knn));
            Assert.Throws<CvException>(() => new OCRBeamSearchClassifier(EmguAssert.GetFile("OCRHMM_transitions_table.xml")));
            Assert.Throws<ArgumentNullException>(() => new OCRHMMClassifier(null));
        }

        [Test]
        public void TestOCRBeamSearchDecoder()
        {
            using (Mat transitions = LoadOcrTransitions())
            using (Mat image = EmguAssert.LoadMat("scenetext_word02.jpg", ImreadModes.ColorBgr))
            using (Mat copy = image.Clone())
            using (OCRBeamSearchClassifier classifier = new OCRBeamSearchClassifier(EmguAssert.GetFile("OCRBeamSearch_CNN_model_data.xml.gz")))
            using (OCRBeamSearchDecoder decoder = new OCRBeamSearchDecoder(classifier, OCRHMMClassifier.DefaultVocabulary, transitions, 50))
            {
                double[][] windows = classifier.Evaluate(image);
                EmguAssert.IsTrue(windows.Length > 1);
                EmguAssert.AreEqual(62, windows[0].Length);
                Assert.That(windows[0].Sum(), Is.EqualTo(1).Within(1e-6));

                BaseOCR.Word[] words;
                EmguAssert.AreEqual("HERE", decoder.Run(image, null, out words));
                EmguAssert.AreEqual(1, words.Length);
                EmguAssert.AreEqual(new Rectangle(Point.Empty, image.Size), words[0].Region);

                //The image did not change, and the result does not depend on the last image
                EmguAssert.IsTrue(image.Equals(copy));
                using (Mat narrow = Mat.Zeros(40, 20, DepthType.Cv8U, 1))
                    EmguAssert.AreEqual(String.Empty, decoder.Run(narrow));
                EmguAssert.AreEqual("HERE", decoder.Run(image));
            }
        }

        [Test]
        public void TestOCRBeamSearchDecoderCustomClassifier()
        {
            double[][] windows = null;
            using (Mat transitions = GetOcrTable(3, 1.0 / 3))
            using (Mat image = Mat.Zeros(10, 30, DepthType.Cv8U, 1))
            using (OCRBeamSearchClassifier classifier = new OCRBeamSearchClassifier(m =>
            {
                EmguAssert.AreEqual(30, m.Width);
                return windows;
            }))
            using (OCRBeamSearchDecoder decoder = new OCRBeamSearchDecoder(classifier, _ocrVocabulary, transitions, 10))
            {
                double[] a = new double[] { 1, 0, 0 }, b = new double[] { 0, 1, 0 }, c = new double[] { 0, 0, 1 };
                windows = new double[][] { c, a, b };
                String first = decoder.Run(image);
                EmguAssert.IsTrue(first.Length >= 2);
                windows = new double[][] { b, a };
                EmguAssert.AreEqual("ba", decoder.Run(image));
                windows = new double[][] { c, a, b };
                EmguAssert.AreEqual(first, decoder.Run(image));

                //Not enough windows
                windows = new double[][] { a };
                EmguAssert.AreEqual(String.Empty, decoder.Run(image));
                windows = null;
                EmguAssert.AreEqual(String.Empty, decoder.Run(image));
                EmguAssert.AreEqual(0, classifier.Evaluate(image).Length);

                windows = new double[][] { new double[] { 1, 0 }, new double[] { 1, 0 } };
                Assert.Throws<CvException>(() => decoder.Run(image));
                windows = new double[][] { a, new double[] { double.NaN, 0, 0 } };
                Assert.Throws<CvException>(() => decoder.Run(image));
                windows = new double[][] { a, new double[] { 1, 0 } };
                Assert.Throws<InvalidOperationException>(() => decoder.Run(image));
                windows = new double[][] { a, null };
                Assert.Throws<InvalidOperationException>(() => decoder.Run(image));
                using (Mat floats = Mat.Zeros(10, 30, DepthType.Cv32F, 1))
                    Assert.Throws<CvException>(() => decoder.Run(floats));
                Assert.Throws<CvException>(() => new OCRBeamSearchDecoder(classifier, _ocrVocabulary, transitions, 0));
                Assert.Throws<CvException>(() => new OCRBeamSearchDecoder(classifier, "ab", transitions));
            }
        }
#endif
    }
}
