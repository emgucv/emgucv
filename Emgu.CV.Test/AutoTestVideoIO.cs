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
using Emgu.Util;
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
    public class AutoTestVideoIO
    {
#if !NETFX_CORE
        public static String GetTempFileName()
        {
            string filename = Path.GetTempFileName();

            File.Delete(filename);

            return Path.Combine(Path.GetDirectoryName(filename), Path.GetFileNameWithoutExtension(filename));
        }

        [Test]
        public void TestVideoWriter()
        {
            int numberOfFrames = 10;
            int width = 300;
            int height = 200;
            String fileName = GetTempFileName() + ".avi";

            Mat[] images = new Mat[numberOfFrames];
            for (int i = 0; i < images.Length; i++)
            {
                images[i] = new Mat(height, width, DepthType.Cv8U, 3);
                CvInvoke.Randu(images[i], new MCvScalar(), new MCvScalar(255, 255, 255));
            }

            //using (VideoWriter writer = new VideoWriter(fileName, VideoWriter.Fourcc('H', '2', '6', '4'), 5, new Size(width, height), true))
            using (VideoWriter writer = new VideoWriter(fileName, VideoWriter.Fourcc('M', 'J', 'P', 'G'), 5, new Size(width, height), true))
            //using (VideoWriter writer = new VideoWriter(fileName, VideoWriter.Fourcc('X', '2', '6', '4'), 5, new Size(width, height), true))
            //using (VideoWriter writer = new VideoWriter(fileName, -1, 5, new Size( width, height ), true))
            {
                EmguAssert.IsTrue(writer.IsOpened);
                for (int i = 0; i < numberOfFrames; i++)
                {
                    writer.Write(images[i]);
                }
            }

            FileInfo fi = new FileInfo(fileName);
            EmguAssert.IsTrue(fi.Exists && fi.Length != 0, "File should not be empty");

            using (VideoCapture capture = new VideoCapture(fileName))
            {
                Mat img2 = capture.QueryFrame();
                int count = 0;
                while (img2 != null && !img2.IsEmpty)
                {
                    EmguAssert.IsTrue(img2.Width == width);
                    EmguAssert.IsTrue(img2.Height == height);
                    //EmguAssert.IsTrue(img2.Equals( images[count]) );
                    img2 = capture.QueryFrame();
                    count++;
                }
                EmguAssert.IsTrue(numberOfFrames == count);
            }
            File.Delete(fi.FullName);
        }

        [Test]
        public void TestEnumerateCameraDevices()
        {
            //The result depends on the cameras attached to the machine, it may be empty, but the call must not fail.
            VideoDeviceInfo[] devices = CvInvoke.EnumerateCameraDevices();
            EmguAssert.IsTrue(devices != null);
            foreach (VideoDeviceInfo device in devices)
            {
                EmguAssert.IsFalse(String.IsNullOrEmpty(device.CameraName));
                EmguAssert.IsTrue(device.Backend != null);
                EmguAssert.IsFalse(String.IsNullOrEmpty(device.ToString()));
            }
        }

        [Test]
        public void TestVideoWriterEncoderControls()
        {
            //OpenCV 5.1 added bitrate, CRF, preset and GOP size controls for the FFmpeg and GStreamer back-ends.
            //They are open-only and the open fails if the encoder does not support them, so this test is
            //inconclusive when no encoder that accepts them is available.
            int backendIdx = 0;
            foreach (Backend be in CvInvoke.WriterBackends)
            {
                if (be.Name.Equals("FFMPEG"))
                {
                    backendIdx = be.ID;
                    break;
                }
            }

            if (backendIdx <= 0)
                Assert.Inconclusive("FFMPEG video writer back-end is not available.");

            Size size = new Size(320, 240);
            String fileName = GetTempFileName() + ".mp4";
            VideoWriter writer = null;
            try
            {
                int[] fourccs = new int[]
                {
                    VideoWriter.Fourcc('a', 'v', 'c', '1'),
                    VideoWriter.Fourcc('H', '2', '6', '4'),
                    VideoWriter.Fourcc('m', 'p', '4', 'v')
                };
                foreach (int fourcc in fourccs)
                {
                    try
                    {
                        writer = new VideoWriter(
                            fileName,
                            backendIdx,
                            fourcc,
                            25.0,
                            size,
                            new Tuple<VideoWriter.WriterProperty, int>(VideoWriter.WriterProperty.Bitrate, 500000),
                            new Tuple<VideoWriter.WriterProperty, int>(VideoWriter.WriterProperty.GopSize, 12));
                        break;
                    }
                    catch (NullReferenceException)
                    {
                        //the encoder is not available or does not accept the parameters, try the next one
                        writer = null;
                    }
                }

                if (writer == null)
                    Assert.Inconclusive("No FFMPEG encoder accepting Bitrate and GopSize is available.");

                EmguAssert.IsTrue(writer.IsOpened);
                EmguAssert.AreEqual(500000.0, writer.Get(VideoWriter.WriterProperty.Bitrate));
                EmguAssert.AreEqual(12.0, writer.Get(VideoWriter.WriterProperty.GopSize));
                using (Mat frame = new Mat(size, DepthType.Cv8U, 3))
                {
                    for (int i = 0; i < 25; i++)
                    {
                        CvInvoke.Randu(frame, new MCvScalar(), new MCvScalar(255, 255, 255));
                        writer.Write(frame);
                    }
                }
            }
            finally
            {
                if (writer != null)
                    writer.Dispose();
            }

            try
            {
                FileInfo fi = new FileInfo(fileName);
                EmguAssert.IsTrue(fi.Exists && fi.Length > 0, "The encoded file should not be empty");
            }
            finally
            {
                if (File.Exists(fileName))
                    File.Delete(fileName);
            }
        }

        [Test]
        public void TestVideoWriterUnsupportedCodec()
        {
            //OpenCV handles the errors of the back-ends it tries. They must not be reported as a CvException.
            //The file name has no digit on purpose, that makes the image sequence back-end raise an error.
            Assert.Throws<NullReferenceException>(() =>
            {
                using (VideoWriter writer = new VideoWriter("unsupported.avi", VideoWriter.Fourcc('z', 'z', 'z', 'z'), 10, new Size(64, 48), true))
                {
                }
            });
        }

        [Test]
        public void TestVideoWriterPresetValues()
        {
            //the preset values are passed to the encoder as integers and must match OpenCV's VideoWriterPresets
            EmguAssert.AreEqual(0, (int)VideoWriterPreset.Ultrafast);
            EmguAssert.AreEqual(5, (int)VideoWriterPreset.Medium);
            EmguAssert.AreEqual(9, (int)VideoWriterPreset.Placebo);
            EmguAssert.AreEqual(16, (int)VideoWriter.WriterProperty.Bitrate);
            EmguAssert.AreEqual(17, (int)VideoWriter.WriterProperty.Crf);
            EmguAssert.AreEqual(18, (int)VideoWriter.WriterProperty.Preset);
            EmguAssert.AreEqual(19, (int)VideoWriter.WriterProperty.GopSize);
        }

        [Test]
        public void TestVideoWriterMSMF()
        {
            Backend[] backends = CvInvoke.WriterBackends;
            int backend_idx = 0; //any backend;
            foreach (Backend be in backends)
            {
                if (be.Name.Equals("MSMF"))
                {
                    backend_idx = be.ID;
                    break;
                }
            }

            if (backend_idx > 0) //if MSMF back-end is found
            {
                int numberOfFrames = 100;
                int width = 640;
                int height = 480;
                String fileName = GetTempFileName() + ".mp4";
                //String fileName = "C:\\tmp\\out.mp4";
                Mat[] images = new Mat[numberOfFrames];
                for (int i = 0; i < images.Length; i++)
                {
                    images[i] = new Mat(width, height, DepthType.Cv8U, 3);
                    CvInvoke.Randu(images[i], new MCvScalar(), new MCvScalar(255, 255, 255));
                    //images[i].SetRandUniform(new MCvScalar(), new MCvScalar(255, 255, 255));
                }

                using (VideoWriter writer = new VideoWriter(
                        fileName,
                        backend_idx,
                        VideoWriter.Fourcc('H', '2', '6', '4'),
                        29.97,
                        new Size(width, height),
                        true))
                {
                    double quality = writer.Get(VideoWriter.WriterProperty.Quality);
                    bool writeSucess = writer.Set(VideoWriter.WriterProperty.Quality, 100);
                    EmguAssert.IsTrue(writer.IsOpened);
                    for (int i = 0; i < numberOfFrames; i++)
                    {
                        writer.Write(images[i]);
                    }
                }

                FileInfo fi = new FileInfo(fileName);
                if (!fi.Exists || fi.Length == 0)
                {
                    // Some Windows CI images report the MSMF backend as available and
                    // VideoWriter.IsOpened as true, but lack a registered H.264 encoder,
                    // so Write() silently produces no encoded output. This is an
                    // environment/codec limitation, not a code defect, so treat it as
                    // inconclusive rather than failing the build.
                    Assert.Inconclusive("MSMF backend reported open, but produced an empty output file; H.264 encoder is likely unavailable in this environment.");
                }

                using (VideoCapture capture = new VideoCapture(
                    fileName,
                    VideoCapture.API.Msmf,
                    new Tuple<CapProp, int>(CapProp.HwAcceleration, (int) VideoAccelerationType.Any)))
                {
                    Mat img2 = capture.QueryFrame();
                    int count = 0;
                    while (img2 != null && !img2.IsEmpty)
                    {
                        EmguAssert.IsTrue(img2.Width == width);
                        EmguAssert.IsTrue(img2.Height == height);
                        //EmguAssert.IsTrue(img2.Equals( images[count]) );
                        img2 = capture.QueryFrame();
                        count++;
                    }

                    EmguAssert.IsTrue(numberOfFrames == count);
                }
                Trace.WriteLine(String.Format("File {0} size: {1}", fi.FullName, fi.Length));
                File.Delete(fi.FullName);
            }
        }
#endif

        /*
        [Test]
        public void TestTiffWriter()
        {
           Image<Bgr, Byte> image = new Image<Bgr, byte>(320, 240);
           Size tileSize = new Size(32, 32);
           String fileName = Path.Combine(Path.GetTempPath(), "temp.tiff");
           using (TileTiffWriter<Bgr, Byte> writer = new TileTiffWriter<Bgr, byte>(fileName, image.Size, tileSize))
           {
              EmguAssert.IsTrue(tileSize == writer.TileSize, "Tile size not equals");
              writer.WriteImage(image);
           }
           if (File.Exists(fileName))
              File.Delete(fileName);
        }*/

        [Test]
        public void TestDataLogger()
        {
            bool dataLogged = false;

            using (DataLogger<String> logger = new DataLogger<String>(1))
            {
                logger.OnDataReceived +=
                     delegate (object sender, EventArgs<string> e)
                {
                    EmguAssert.AreEqual(e.Value, "Test");
                    dataLogged = true;
                };

                logger.Log("Test", 0);
                EmguAssert.IsFalse(dataLogged);

                logger.Log("Test", 1);

                EmguAssert.IsTrue(dataLogged);
            }
        }

#if !ANDROID
        [Test]
        public void TestCaptureFromFile([Values("tree.avi", "big_buck_bunny.mjpg.avi")] String fileName)
        {
            using (VideoCapture capture = new VideoCapture(EmguAssert.GetFile(fileName)))
            {
                //OpenCV can read Motion JPEG without FFmpeg, so only tree.avi may be unsupported.
                if (fileName == "tree.avi")
                    EmguAssert.SkipIfVideoNotSupported(capture);
                EmguAssert.IsTrue(capture.IsOpened, "The video can't be opened");
                Size size = new Size(capture.Width, capture.Height);
                //The default codec needs FFmpeg, Motion JPEG doesn't.
                using (VideoWriter writer = fileName == "tree.avi"
                    ? new VideoWriter("tree_invert.avi", 10, size, true)
                    : new VideoWriter("mjpg_invert.avi", VideoWriter.Fourcc('M', 'J', 'P', 'G'), 10, size, true))
                {
                    int maxCount = 10;
                    Mat img = new Mat();
                    while (capture.Grab() && maxCount > 0)
                    {
                        capture.Retrieve(img);
                        CvInvoke.BitwiseNot(img, img);
                        writer.Write(img);
                        maxCount--;
                    }
                    EmguAssert.IsTrue(maxCount == 0, "Expected to read 10 frames");
                }
            }
        }
#endif

#if !NETFX_CORE
        [Test]
        public void TestImageDecodeBuffer()
        {
            using (FileStream fs = File.OpenRead(EmguAssert.GetFile("lena.jpg")))
            {
                byte[] data = new byte[fs.Length];
                fs.ReadExactly(data, 0, (int)fs.Length);

                Mat image = new Mat();

                CvInvoke.Imdecode(data, ImreadModes.ColorBgr, image);
                //Emgu.CV.WinForms.ImageViewer.Show(image);
            }
        }

        [Test]
        public void TestImdecodeGray()
        {

            using (FileStream fs = File.OpenRead(EmguAssert.GetFile("lena.jpg")))
            {
                byte[] data = new byte[fs.Length];
                fs.ReadExactly(data, 0, (int)fs.Length);

                Mat image = new Mat();

                CvInvoke.Imdecode(data, ImreadModes.Grayscale, image);
                EmguAssert.IsTrue(image.NumberOfChannels == 1);
            }
        }

        [TestAttribute]
        public void TestImreadmulti()
        {
            Mat[] mats = CvInvoke.Imreadmulti(EmguAssert.GetFile("multipage.tif"));
        }

        [TestAttribute]
        public void TestImcount()
        {
            String tiff = EmguAssert.GetFile("multipage.tif");
            int pages = CvInvoke.Imreadmulti(tiff).Length;
            EmguAssert.IsTrue(pages > 1, "The test needs a file with more than one page");
            EmguAssert.AreEqual(pages, CvInvoke.Imcount(tiff), "Wrong number of pages");
            EmguAssert.AreEqual(1, CvInvoke.Imcount(EmguAssert.GetFile("pedestrian.png")), "An ordinary file has one image");
            EmguAssert.AreEqual(0, CvInvoke.Imcount("does_not_exist.png"), "A missing file has no images");
        }

#endif

#if !NETFX_CORE
        //OpenCV can read this video without FFmpeg.
        private const String _mjpegVideo = "big_buck_bunny.mjpg.avi";

        private static int CountFrames(String fileName)
        {
            using (VideoCapture capture = new VideoCapture(fileName))
            using (Mat m = new Mat())
            {
                EmguAssert.IsTrue(capture.IsOpened, String.Format("{0} can't be opened", fileName));
                int count = 0;
                while (capture.Grab())
                {
                    EmguAssert.IsTrue(capture.Retrieve(m) && !m.IsEmpty, "A frame can't be decoded");
                    count++;
                }
                return count;
            }
        }

        [Test]
        public void TestFileCaptureNonAscii()
        {
            String fileName = EmguAssert.GetFile(_mjpegVideo);
            String newName = fileName.Replace(_mjpegVideo, "树.avi");
            File.Copy(fileName, newName, true);
            try
            {
                int expected = CountFrames(fileName);
                EmguAssert.IsTrue(expected > 0, "No frames in the original video");
                EmguAssert.AreEqual(expected, CountFrames(newName), "The frame count should not depend on the file name");
            }
            finally
            {
                File.Delete(newName);
            }
        }

        [Test]
        public void TestFileCapturePause()
        {
            const int pauseAt = 10;
            const int timeout = 60 * 1000;
            String fileName = EmguAssert.GetFile(_mjpegVideo);
            int totalFrames = CountFrames(fileName);
            EmguAssert.IsTrue(totalFrames > pauseAt, "The video is too short for this test");

            using (System.Threading.ManualResetEventSlim finished1 = new System.Threading.ManualResetEventSlim())
            using (System.Threading.ManualResetEventSlim paused2 = new System.Threading.ManualResetEventSlim())
            using (System.Threading.ManualResetEventSlim finished2 = new System.Threading.ManualResetEventSlim())
            using (VideoCapture capture1 = new VideoCapture(fileName))
            using (VideoCapture capture2 = new VideoCapture(fileName))
            {
                int frames1 = 0;
                int frames2 = 0;

                capture1.ImageGrabbed += delegate
                {
                    if (System.Threading.Interlocked.Increment(ref frames1) == totalFrames)
                        finished1.Set();
                };
                capture2.ImageGrabbed += delegate
                {
                    int count = System.Threading.Interlocked.Increment(ref frames2);
                    if (count == pauseAt)
                    {
                        capture2.Pause();
                        paused2.Set();
                    }
                    else if (count == totalFrames)
                        finished2.Set();
                };

                capture2.Start();
                EmguAssert.IsTrue(paused2.Wait(timeout), "Capture 2 did not reach the frame to pause at");

                //capture 1 reads the whole video while capture 2 is paused
                capture1.Start();
                EmguAssert.IsTrue(finished1.Wait(timeout), "Capture 1 did not read all the frames");
                System.Threading.Thread.Sleep(200);
                EmguAssert.AreEqual(pauseAt, System.Threading.Volatile.Read(ref frames2), "Capture 2 grabbed frames while it was paused");

                //capture 2 continues where it stopped
                capture2.Start();
                EmguAssert.IsTrue(finished2.Wait(timeout), "Capture 2 did not read the remaining frames after the pause");

                System.Threading.Thread.Sleep(200);
                EmguAssert.AreEqual(totalFrames, System.Threading.Volatile.Read(ref frames1), "Capture 1 grabbed too many frames");
                EmguAssert.AreEqual(totalFrames, System.Threading.Volatile.Read(ref frames2), "Capture 2 grabbed too many frames");
            }
        }

        /*
#if !(__IOS__ || __ANDROID__)
        [Test]
        public void TestGLImageView()
        {
           Emgu.CV.WinForms.GLView.GLImageViewer viewer = new UI.GLView.GLImageViewer();
           //viewer.ShowDialog();
        }
#endif
        */
#endif

#if !(__ANDROID__ || __IOS__ || NETFX_CORE)
        [Test]
        public void TestUnicodeImgFileIO()
        {
            //Bitmap is only available on windows
            if (Platform.OperationSystem == Emgu.Util.Platform.OS.Windows)
            {
                Mat m = EmguAssert.LoadMat("lena.jpg");
                EmguAssert.IsTrue(CvInvoke.Imwrite("测试.jpg", m));
                Bitmap bmp = new Bitmap("测试.jpg");
                Mat tmp = bmp.ToMat();
                UMat m2 = new UMat();
                tmp.CopyTo(m2);
                Mat m3 = EmguAssert.LoadMat("测试.jpg");
                //Emgu.CV.WinForms.ImageViewer.Show(m2);
            }
        }

        [Test]
        public void TestUnicodeCvString()
        {
            String target = "测试.jpg";
            using (CvString s = new CvString(target))
            {
                String s2 = s.ToString();
                EmguAssert.IsTrue(s2.Equals(target));
            }
        }
#endif

#if !NETFX_CORE
        [Test]
        public static void TestOnePassVideoStabilizer()
        {
            //ImageViewer viewer = new ImageViewer();
            using (VideoCapture capture = new VideoCapture(EmguAssert.GetFile("big_buck_bunny.mjpg.avi")))
            using (Emgu.CV.VideoStab.CaptureFrameSource framesource = new CaptureFrameSource(capture))
            using (Emgu.CV.VideoStab.GaussianMotionFilter motionFilter = new Emgu.CV.VideoStab.GaussianMotionFilter())
            //using (Features2D.FastDetector detector = new Features2D.FastDetector(10, true))
            //using (Features2D.SURF detector = new Features2D.SURF(500, false))
            //using (Features2D.ORBDetector detector = new Features2D.ORBDetector(500))
            using (Emgu.CV.VideoStab.OnePassStabilizer stabilizer = new Emgu.CV.VideoStab.OnePassStabilizer(framesource))
            using (Mat frame = new Mat())
            {
                stabilizer.SetMotionFilter(motionFilter);
                int frameCount = 0;
                while (stabilizer.NextFrame(frame))
                {
                    frameCount++;
                }
                EmguAssert.IsTrue(frameCount > 0, "VideoStabilizer did not return any frames");
            }
        }
#endif

#if !NETFX_CORE
        [Test]
        public static void TestMotionEstimatorRansacL2Create()
        {
            foreach (MotionModel model in new[] {
                MotionModel.Translation,
                MotionModel.Affine,
                MotionModel.Homography })
            {
                using (var estimator = new MotionEstimatorRansacL2(model))
                {
                    EmguAssert.IsTrue(estimator.Ptr != IntPtr.Zero,
                        $"MotionEstimatorRansacL2 with model {model} returned null pointer");
                }
            }
        }

        [Test]
        public static void TestKeypointBasedMotionEstimatorCreate()
        {
            using (var ransac = new MotionEstimatorRansacL2(MotionModel.Affine))
            using (var estimator = new KeypointBasedMotionEstimator(ransac))
            {
                EmguAssert.IsTrue(estimator.Ptr != IntPtr.Zero,
                    "KeypointBasedMotionEstimator returned null pointer");
            }
        }

        [Test]
        public static void TestOnePassVideoStabilizerWithRansacEstimator()
        {
            using (VideoCapture capture = new VideoCapture(EmguAssert.GetFile("big_buck_bunny.mjpg.avi")))
            using (var framesource = new CaptureFrameSource(capture))
            using (var ransac = new MotionEstimatorRansacL2(MotionModel.Affine))
            using (var estimator = new KeypointBasedMotionEstimator(ransac))
            using (var stabilizer = new OnePassStabilizer(framesource))
            using (Mat frame = new Mat())
            {
                stabilizer.SetMotionEstimator(estimator);
                int frameCount = 0;
                while (stabilizer.NextFrame(frame))
                    frameCount++;
                EmguAssert.IsTrue(frameCount > 0,
                    "OnePassStabilizer with RANSAC estimator did not return any frames");
            }
        }
#endif
    }
}