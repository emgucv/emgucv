//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;
using System.Threading;
using System.Xml;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Features;
using Emgu.CV.Structure;
using Emgu.CV.Util;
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
    public class AutoTestCalibration
    {
        [Test]
        public void TestCalibration()
        {
            Size patternSize = new Size(9, 6);
            Mat left01 = EmguAssert.LoadMat("left01.jpg", ImreadModes.Grayscale);
            using (Util.VectorOfPointF vec = new Util.VectorOfPointF())
            {
                CvInvoke.FindChessboardCorners(left01, patternSize, vec);
                PointF[] corners = vec.ToArray();
            }
        }

        public static MCvPoint3D32f[] CalcChessboardCorners(Size boardSize, float squareSize)
        {
            List<MCvPoint3D32f> points = new List<MCvPoint3D32f>();
            for (int i = 0; i < boardSize.Height; ++i)
                for (int j = 0; j < boardSize.Width; ++j)
                    points.Add(new MCvPoint3D32f(j * squareSize, i * squareSize, 0.0f));
            return points.ToArray();
        }

        [Test]
        public void TestChessboardCalibrationSolvePnPRansac()
        {
            Size patternSize = new Size(9, 6);

            Mat chessboardImage = EmguAssert.LoadMat("left01.jpg", ImreadModes.Grayscale);
            Util.VectorOfPointF corners = new Util.VectorOfPointF();
            bool patternWasFound = CvInvoke.FindChessboardCorners(chessboardImage, patternSize, corners);
            CvInvoke.CornerSubPix(
                chessboardImage,
                corners,
                new Size(10, 10),
                new Size(-1, -1),
                new MCvTermCriteria(0.05));

            MCvPoint3D32f[] objectPts = CalcChessboardCorners(patternSize, 1.0f);

            using (VectorOfVectorOfPoint3D32F ptsVec = new VectorOfVectorOfPoint3D32F(new MCvPoint3D32f[][] { objectPts }))
            using (VectorOfVectorOfPointF imgPtsVec = new VectorOfVectorOfPointF(corners))
            using (Mat cameraMatrix = new Mat())
            using (Mat distortionCoeff = new Mat())
            using (VectorOfMat rotations = new VectorOfMat())
            using (VectorOfMat translations = new VectorOfMat())
            {
                Mat calMat = CvInvoke.InitCameraMatrix2D(ptsVec, imgPtsVec, chessboardImage.Size, 0);
                //Mat calMatF = new Mat(calMat.Rows, calMat.Cols, calMat.NumberOfChannels);
                //calMat.CopyTo(calMatF);
                double error = CvInvoke.CalibrateCamera(ptsVec, imgPtsVec, chessboardImage.Size, cameraMatrix,
                    distortionCoeff,
                    rotations, translations, CalibType.Default, new MCvTermCriteria(30, 1.0e-10));
                using (Mat rotation = new Mat())
                using (Mat translation = new Mat())
                using (VectorOfPoint3D32F vpObject = new VectorOfPoint3D32F(objectPts))
                {
                    CvInvoke.SolvePnPRansac(
                        vpObject,
                        corners,
                        cameraMatrix,
                        distortionCoeff,
                        rotation,
                        translation);
                }

                CvInvoke.DrawChessboardCorners(chessboardImage, patternSize, corners, patternWasFound);
                using (Mat undistorted = new Mat())
                {
                    CvInvoke.Undistort(chessboardImage, undistorted, cameraMatrix, distortionCoeff);
                    String title = String.Format("Reprojection error: {0}", error);
                    //CvInvoke.NamedWindow(title);
                    //CvInvoke.Imshow(title, undistorted);
                    //CvInvoke.WaitKey();
                    //UI.ImageViewer.Show(undistorted, String.Format("Reprojection error: {0}", error));
                }
            }
        }

        [Test]
        public void TestChessboardCalibrationSolvePnP()
        {
            Size patternSize = new Size(9, 6);

            Mat chessboardImage = EmguAssert.LoadMat("left01.jpg", ImreadModes.Grayscale);
            Util.VectorOfPointF corners = new Util.VectorOfPointF();
            bool patternWasFound = CvInvoke.FindChessboardCorners(chessboardImage, patternSize, corners);
            CvInvoke.CornerSubPix(
                chessboardImage,
                corners,
                new Size(10, 10),
                new Size(-1, -1),
                new MCvTermCriteria(0.05));

            MCvPoint3D32f[] objectPts = CalcChessboardCorners(patternSize, 1.0f);

            using (VectorOfVectorOfPoint3D32F ptsVec = new VectorOfVectorOfPoint3D32F(new MCvPoint3D32f[][] { objectPts }))
            using (VectorOfVectorOfPointF imgPtsVec = new VectorOfVectorOfPointF(corners))
            using (Mat cameraMatrix = new Mat())
            using (Mat distortionCoeff = new Mat())
            using (VectorOfMat rotations = new VectorOfMat())
            using (VectorOfMat translations = new VectorOfMat())
            {
                Mat calMat = CvInvoke.InitCameraMatrix2D(ptsVec, imgPtsVec, chessboardImage.Size, 0);
                //Mat calMatF = new Mat(calMat.Rows, calMat.Cols, calMat.NumberOfChannels);
                //calMat.CopyTo(calMatF);
                double error = CvInvoke.CalibrateCamera(ptsVec, imgPtsVec, chessboardImage.Size, cameraMatrix,
                    distortionCoeff,
                    rotations, translations, CalibType.Default, new MCvTermCriteria(30, 1.0e-10));
                using (Mat rotation = new Mat())
                using (Mat translation = new Mat())
                using (VectorOfPoint3D32F vpObject = new VectorOfPoint3D32F(objectPts))
                {
                    CvInvoke.SolvePnP(
                        vpObject,
                        corners,
                        cameraMatrix,
                        distortionCoeff,
                        rotation,
                        translation);
                }

                CvInvoke.DrawChessboardCorners(chessboardImage, patternSize, corners, patternWasFound);
                using (Mat undistorted = new Mat())
                {
                    CvInvoke.Undistort(chessboardImage, undistorted, cameraMatrix, distortionCoeff);
                    String title = String.Format("Reprojection error: {0}", error);
                    //CvInvoke.NamedWindow(title);
                    //CvInvoke.Imshow(title, undistorted);
                    //CvInvoke.WaitKey();
                    //UI.ImageViewer.Show(undistorted, String.Format("Reprojection error: {0}", error));
                }
            }
        }

        [Test]
        public void TestCirclesGrid()
        {
            Size patternSize = new Size(4, 3);
            Mat circlesGridImage = EmguAssert.LoadMat("circlesGrid.bmp", ImreadModes.Grayscale);
            using (SimpleBlobDetector detector = new SimpleBlobDetector())
            using (Util.VectorOfPointF centers = new Util.VectorOfPointF())
            {
                bool found = CvInvoke.FindCirclesGrid(circlesGridImage, patternSize, centers, CvEnum.CalibCgType.SymmetricGrid | CvEnum.CalibCgType.Clustering, detector);
                CvInvoke.DrawChessboardCorners(circlesGridImage, patternSize, centers, found);
                //UI.ImageViewer.Show(circlesGridImage);
            }
        }

        private static void BuildSyntheticEssentialMatPoints(out float[] raw1, out float[] raw2)
        {
            // 5×5 grid of points at Z=5, camera 2 translated 1 unit along X
            const double f = 600.0, cx = 320.0, cy = 240.0, tx = 1.0, Z = 5.0;
            const int n = 25;
            raw1 = new float[n * 2];
            raw2 = new float[n * 2];
            int idx = 0;
            for (int r = -2; r <= 2; r++)
            {
                for (int c = -2; c <= 2; c++)
                {
                    raw1[idx * 2]     = (float)(f * c / Z + cx);
                    raw1[idx * 2 + 1] = (float)(f * r / Z + cy);
                    raw2[idx * 2]     = (float)(f * (c - tx) / Z + cx);
                    raw2[idx * 2 + 1] = (float)(f * r / Z + cy);
                    idx++;
                }
            }
        }

        [Test]
        public void TestRecoverPose()
        {
            const double f = 600.0, cx = 320.0, cy = 240.0;
            using Mat K = new Mat(3, 3, DepthType.Cv64F, 1);
            K.SetTo(new double[] { f, 0, cx, 0, f, cy, 0, 0, 1 });

            BuildSyntheticEssentialMatPoints(out float[] raw1, out float[] raw2);
            int n = raw1.Length / 2;
            using Mat p1 = new Mat(n, 1, DepthType.Cv32F, 2);
            using Mat p2 = new Mat(n, 1, DepthType.Cv32F, 2);
            p1.SetTo(raw1);
            p2.SetTo(raw2);

            using Mat mask = new Mat();
            using Mat E = CvInvoke.FindEssentialMat(p1, p2, K, CvEnum.FmType.Ransac, 0.999, 1.0, 1000, mask);
            EmguAssert.IsFalse(E.IsEmpty);

            using Mat R = new Mat();
            using Mat t = new Mat();
            int inliers = CvInvoke.RecoverPose(E, p1, p2, K, R, t, mask);

            EmguAssert.IsTrue(inliers > 0);
            EmguAssert.AreEqual(3, R.Rows);
            EmguAssert.AreEqual(3, R.Cols);
            EmguAssert.AreEqual(3, t.Rows);

            // Translation vector must be unit length
            double[] tArr = new double[3];
            t.CopyTo(tArr);
            double tNorm = Math.Sqrt(tArr[0] * tArr[0] + tArr[1] * tArr[1] + tArr[2] * tArr[2]);
            EmguAssert.IsTrue(Math.Abs(tNorm - 1.0) < 0.01);
        }

        [Test]
        public void TestRecoverPoseWithDistanceThresh()
        {
            const double f = 600.0, cx = 320.0, cy = 240.0;
            using Mat K = new Mat(3, 3, DepthType.Cv64F, 1);
            K.SetTo(new double[] { f, 0, cx, 0, f, cy, 0, 0, 1 });

            BuildSyntheticEssentialMatPoints(out float[] raw1, out float[] raw2);
            int n = raw1.Length / 2;
            using Mat p1 = new Mat(n, 1, DepthType.Cv32F, 2);
            using Mat p2 = new Mat(n, 1, DepthType.Cv32F, 2);
            p1.SetTo(raw1);
            p2.SetTo(raw2);

            using Mat mask = new Mat();
            using Mat E = CvInvoke.FindEssentialMat(p1, p2, K, CvEnum.FmType.Ransac, 0.999, 1.0, 1000, mask);

            using Mat R = new Mat();
            using Mat t = new Mat();
            using Mat triangulated = new Mat();
            int inliers = CvInvoke.RecoverPoseWithDistanceThresh(
                E, p1, p2, K, R, t, 100.0, mask, triangulated);

            EmguAssert.IsTrue(inliers > 0);
            EmguAssert.IsFalse(triangulated.IsEmpty);
        }

        [Test]
        public void TestProjectPoints()
        {
            Mat cameraMatrix = new Mat(3, 3, DepthType.Cv64F, 1);
            CvInvoke.SetIdentity(cameraMatrix, new MCvScalar(1));

            Mat distortionCoeff = new Mat(8, 1, DepthType.Cv64F, 1);
            distortionCoeff.SetTo(new MCvScalar());

            VectorOfDouble rotationVector = new VectorOfDouble(new double[] { 0, 0, 0 });
            VectorOfDouble translationVector = new VectorOfDouble(new double[] { 0, 0, 0 });

            MCvPoint3D32f point = new MCvPoint3D32f(12, 32, 9);

            PointF[] points = CvInvoke.ProjectPoints(
               new MCvPoint3D32f[] { point },
               rotationVector,
               translationVector,
               cameraMatrix,
               distortionCoeff);
        }

        [Test]
        public void TestSolvePnPRansacUsac()
        {
            //3D points on a grid at two depths
            MCvPoint3D32f[] objectPts = new MCvPoint3D32f[20];
            int idx = 0;
            for (int i = 0; i < 5; i++)
                for (int j = 0; j < 4; j++)
                    objectPts[idx++] = new MCvPoint3D32f(i * 0.1f, j * 0.1f, (i + j) % 2 == 0 ? 0.0f : 0.05f);

            using (Mat cameraMatrix = new Mat(3, 3, DepthType.Cv64F, 1))
            using (VectorOfPoint3D32F vp3 = new VectorOfPoint3D32F(objectPts))
            using (Mat rvecTruth = new Mat(3, 1, DepthType.Cv64F, 1))
            using (Mat tvecTruth = new Mat(3, 1, DepthType.Cv64F, 1))
            using (VectorOfPointF imagePts = new VectorOfPointF())
            {
                double[] k = { 800, 0, 320, 0, 800, 240, 0, 0, 1 };
                cameraMatrix.SetTo(k);
                rvecTruth.SetTo(new double[] { 0.1, -0.2, 0.05 });
                tvecTruth.SetTo(new double[] { 0.05, -0.1, 1.5 });

                CvInvoke.ProjectPoints(vp3, rvecTruth, tvecTruth, cameraMatrix, null, imagePts);

                UsacParams usacParams = UsacParams.GetDefault();
                EmguAssert.IsTrue(usacParams.MaxIterations > 0, "default UsacParams should be populated");

                using (Mat rvec = new Mat())
                using (Mat tvec = new Mat())
                using (VectorOfInt inliers = new VectorOfInt())
                {
                    bool success = CvInvoke.SolvePnPRansac(
                        vp3, imagePts, cameraMatrix, null, rvec, tvec, inliers, ref usacParams);
                    EmguAssert.IsTrue(success, "SolvePnPRansac (USAC) failed");
                    EmguAssert.IsTrue(inliers.Size >= objectPts.Length - 2, "most points should be inliers");

                    double[] rv = (double[])rvec.GetData(multiDimensional: false);
                    double[] tv = (double[])tvec.GetData(multiDimensional: false);
                    EmguAssert.IsTrue(Math.Abs(rv[0] - 0.1) < 1e-3 && Math.Abs(rv[1] + 0.2) < 1e-3 && Math.Abs(rv[2] - 0.05) < 1e-3, "rvec mismatch");
                    EmguAssert.IsTrue(Math.Abs(tv[0] - 0.05) < 1e-3 && Math.Abs(tv[1] + 0.1) < 1e-3 && Math.Abs(tv[2] - 1.5) < 1e-3, "tvec mismatch");
                }
            }
        }

        /// <summary>
        /// Create a 4x4 transformation from a rotation vector and a translation.
        /// </summary>
        private static Mat CreateTransform(double rx, double ry, double rz, double tx, double ty, double tz)
        {
            Mat result = new Mat(4, 4, DepthType.Cv64F, 1);
            CvInvoke.SetIdentity(result, new MCvScalar(1));
            using (Mat rvec = new Mat(3, 1, DepthType.Cv64F, 1))
            using (Mat tvec = new Mat(3, 1, DepthType.Cv64F, 1))
            using (Mat r = new Mat(result, new Rectangle(0, 0, 3, 3)))
            using (Mat t = new Mat(result, new Rectangle(3, 0, 1, 3)))
            {
                rvec.SetTo(new double[] { rx, ry, rz });
                tvec.SetTo(new double[] { tx, ty, tz });
                CvInvoke.Rodrigues(rvec, r);
                tvec.CopyTo(t);
            }
            return result;
        }

        private static Mat InvertTransform(Mat transform)
        {
            Mat result = new Mat();
            CvInvoke.Invert(transform, result, DecompMethod.LU);
            return result;
        }

        private static Mat MultiplyTransform(Mat a, Mat b)
        {
            Mat result = new Mat();
            CvInvoke.Gemm(a, b, 1, null, 0, result);
            return result;
        }

        private static void PushTransform(Mat transform, bool rotationVector, VectorOfMat rotations, VectorOfMat translations)
        {
            using (Mat r = new Mat(transform, new Rectangle(0, 0, 3, 3)))
            using (Mat t = new Mat(transform, new Rectangle(3, 0, 1, 3)))
            using (Mat rotation = new Mat())
            using (Mat translation = t.Clone())
            {
                if (rotationVector)
                    CvInvoke.Rodrigues(r, rotation);
                else
                    r.CopyTo(rotation);
                rotations.Push(rotation);
                translations.Push(translation);
            }
        }

        private static void CheckTransform(Mat expected, Mat rotation, Mat translation, String name, double tolerance = 1e-6)
        {
            using (Mat r = new Mat(expected, new Rectangle(0, 0, 3, 3)))
            using (Mat t = new Mat(expected, new Rectangle(3, 0, 1, 3)))
            {
                EmguAssert.AreEqual(new Size(3, 3), rotation.Size, name + " rotation has the wrong size");
                EmguAssert.AreEqual(new Size(1, 3), translation.Size, name + " translation has the wrong size");
                EmguAssert.IsTrue(CvInvoke.Norm(r, rotation, NormType.C) < tolerance, name + " rotation mismatch");
                EmguAssert.IsTrue(CvInvoke.Norm(t, translation, NormType.C) < tolerance, name + " translation mismatch");
            }
        }

        /// <summary>
        /// Create noise free poses of a robot with a camera on its gripper, from known base to world and gripper to camera transformations.
        /// </summary>
        private static void CreateRobotPoses(
            Mat base2world, Mat gripper2cam, int count,
            List<Mat> world2cam, List<Mat> base2gripper)
        {
            Random random = new Random(12345);
            Func<double, double> next = range => (random.NextDouble() * 2 - 1) * range;
            using (Mat world2base = InvertTransform(base2world))
                for (int i = 0; i < count; i++)
                {
                    Mat pose = CreateTransform(next(1.2), next(1.2), next(1.2), next(0.5), next(0.5), next(0.5));
                    base2gripper.Add(pose);
                    using (Mat world2gripper = MultiplyTransform(pose, world2base))
                        world2cam.Add(MultiplyTransform(gripper2cam, world2gripper));
                }
        }

        [Test]
        public void TestCalibrateRobotWorldHandEye(
            [Values] RobotWorldHandEyeCalibrationMethod method,
            [Values(false, true)] bool rotationVector)
        {
            using (Mat base2world = CreateTransform(0.3, -0.5, 0.8, 0.6, -0.4, 0.2))
            using (Mat gripper2cam = CreateTransform(-0.2, 0.1, 1.4, 0.05, -0.03, 0.12))
            using (VectorOfMat rWorld2cam = new VectorOfMat())
            using (VectorOfMat tWorld2cam = new VectorOfMat())
            using (VectorOfMat rBase2gripper = new VectorOfMat())
            using (VectorOfMat tBase2gripper = new VectorOfMat())
            using (Mat rBase2world = new Mat())
            using (Mat tBase2world = new Mat())
            using (Mat rGripper2cam = new Mat())
            using (Mat tGripper2cam = new Mat())
            {
                List<Mat> world2cam = new List<Mat>();
                List<Mat> base2gripper = new List<Mat>();
                CreateRobotPoses(base2world, gripper2cam, 12, world2cam, base2gripper);
                for (int i = 0; i < world2cam.Count; i++)
                {
                    PushTransform(world2cam[i], rotationVector, rWorld2cam, tWorld2cam);
                    PushTransform(base2gripper[i], rotationVector, rBase2gripper, tBase2gripper);
                }

                CvInvoke.CalibrateRobotWorldHandEye(
                    rWorld2cam, tWorld2cam, rBase2gripper, tBase2gripper,
                    rBase2world, tBase2world, rGripper2cam, tGripper2cam, method);

                CheckTransform(base2world, rBase2world, tBase2world, "Base to world");
                CheckTransform(gripper2cam, rGripper2cam, tGripper2cam, "Gripper to camera");
            }
        }

        [Test]
        public void TestCalibrateRobotWorldHandEyeTooFewPoses()
        {
            using (Mat identity = CreateTransform(0, 0, 0, 0, 0, 0))
            using (VectorOfMat r = new VectorOfMat())
            using (VectorOfMat t = new VectorOfMat())
            using (Mat result = new Mat())
            {
                PushTransform(identity, false, r, t);
                PushTransform(identity, false, r, t);
                CvException e = Assert.Throws<CvException>(
                    () => CvInvoke.CalibrateRobotWorldHandEye(r, t, r, t, result, result, result, result));
                EmguAssert.IsTrue(e.Message.Contains("At least 3 measurements"), e.Message);
            }
        }

        [Test]
        public void TestCalibrateHandEye([Values] HandEyeCalibrationMethod method)
        {
            using (Mat base2world = CreateTransform(0.3, -0.5, 0.8, 0.6, -0.4, 0.2))
            using (Mat gripper2cam = CreateTransform(-0.2, 0.1, 1.4, 0.05, -0.03, 0.12))
            using (Mat cam2gripper = InvertTransform(gripper2cam))
            using (VectorOfMat rGripper2base = new VectorOfMat())
            using (VectorOfMat tGripper2base = new VectorOfMat())
            using (VectorOfMat rTarget2cam = new VectorOfMat())
            using (VectorOfMat tTarget2cam = new VectorOfMat())
            using (Mat rCam2gripper = new Mat())
            using (Mat tCam2gripper = new Mat())
            {
                List<Mat> world2cam = new List<Mat>();
                List<Mat> base2gripper = new List<Mat>();
                CreateRobotPoses(base2world, gripper2cam, 12, world2cam, base2gripper);
                for (int i = 0; i < world2cam.Count; i++)
                {
                    PushTransform(world2cam[i], false, rTarget2cam, tTarget2cam);
                    using (Mat gripper2base = InvertTransform(base2gripper[i]))
                        PushTransform(gripper2base, false, rGripper2base, tGripper2base);
                }

                CvInvoke.CalibrateHandEye(
                    rGripper2base, tGripper2base, rTarget2cam, tTarget2cam, rCam2gripper, tCam2gripper, method);

                CheckTransform(cam2gripper, rCam2gripper, tCam2gripper, "Camera to gripper");
            }
        }

        private static Mat CreateMat(int rows, int cols, params double[] values)
        {
            Mat result = new Mat(rows, cols, DepthType.Cv64F, 1);
            result.SetTo(values);
            return result;
        }

        private static void ProjectView(
            MCvPoint3D32f[] points, Mat transform, Mat cameraMatrix, Mat distCoeffs, CameraModel model,
            VectorOfVectorOfPoint3D32F objectPoints, VectorOfVectorOfPointF imagePoints)
        {
            using (VectorOfPoint3D32F op = new VectorOfPoint3D32F(points))
            using (VectorOfPointF ip = new VectorOfPointF())
            using (Mat r = new Mat(transform, new Rectangle(0, 0, 3, 3)))
            using (Mat t = new Mat(transform, new Rectangle(3, 0, 1, 3)))
            using (Mat rvec = new Mat())
            using (Mat tvec = t.Clone())
            {
                CvInvoke.Rodrigues(r, rvec);
                if (model == CameraModel.Fisheye)
                    Fisheye.ProjectPoints(op, ip, rvec, tvec, cameraMatrix, distCoeffs);
                else
                    CvInvoke.ProjectPoints(op, rvec, tvec, cameraMatrix, distCoeffs, ip);
                objectPoints.Push(op);
                imagePoints.Push(ip);
            }
        }

        [Test]
        public void TestRegisterCameras(
            [Values] CameraModel model1,
            [Values] CameraModel model2,
            [Values(false, true)] bool extrinsicGuess)
        {
            const int views = 8;
            const double tolerance = 1e-3;

            //The cameras see different parts of the target, with a different number of points.
            List<MCvPoint3D32f> left = new List<MCvPoint3D32f>();
            List<MCvPoint3D32f> right = new List<MCvPoint3D32f>();
            for (int y = 0; y < 7; y++)
                for (int x = 0; x < 14; x++)
                    (x < 6 ? left : right).Add(new MCvPoint3D32f((x - 6.5f) * 0.15f, (y - 3) * 0.15f, 0));

            using (Mat k1 = CreateMat(3, 3, 600, 0, 320, 0, 610, 240, 0, 0, 1))
            using (Mat k2 = CreateMat(3, 3, 450, 0, 400, 0, 455, 300, 0, 0, 1))
            using (Mat d1 = model1 == CameraModel.Fisheye ? CreateMat(4, 1, 0.02, -0.01, 0.003, -0.001) : CreateMat(5, 1, -0.1, 0.02, 0.001, -0.002, 0))
            using (Mat d2 = model2 == CameraModel.Fisheye ? CreateMat(4, 1, -0.01, 0.02, -0.004, 0.001) : CreateMat(5, 1, 0.05, -0.01, -0.001, 0.001, 0))
            using (Mat camera1ToCamera2 = CreateTransform(0.05, -0.3, 0.1, -0.4, 0.05, 0.1))
            using (VectorOfVectorOfPoint3D32F objectPoints1 = new VectorOfVectorOfPoint3D32F())
            using (VectorOfVectorOfPoint3D32F objectPoints2 = new VectorOfVectorOfPoint3D32F())
            using (VectorOfVectorOfPointF imagePoints1 = new VectorOfVectorOfPointF())
            using (VectorOfVectorOfPointF imagePoints2 = new VectorOfVectorOfPointF())
            using (Mat r = new Mat())
            using (Mat t = new Mat())
            using (Mat e = new Mat())
            using (Mat f = new Mat())
            using (VectorOfMat rvecs = new VectorOfMat())
            using (VectorOfMat tvecs = new VectorOfMat())
            using (Mat perViewErrors = new Mat())
            {
                List<Mat> poses = new List<Mat>();
                Random random = new Random(12345);
                Func<double, double> next = range => (random.NextDouble() * 2 - 1) * range;
                for (int i = 0; i < views; i++)
                {
                    Mat pose1 = CreateTransform(next(0.3), next(0.3), next(0.3), next(0.2), next(0.2), 2.5 + next(0.3));
                    poses.Add(pose1);
                    using (Mat pose2 = MultiplyTransform(camera1ToCamera2, pose1))
                    {
                        ProjectView(left.ToArray(), pose1, k1, d1, model1, objectPoints1, imagePoints1);
                        ProjectView(right.ToArray(), pose2, k2, d2, model2, objectPoints2, imagePoints2);
                    }
                }

                if (extrinsicGuess)
                    using (Mat guess = CreateTransform(0.1, -0.25, 0.05, -0.35, 0, 0.15))
                    using (Mat rGuess = new Mat(guess, new Rectangle(0, 0, 3, 3)))
                    using (Mat tGuess = new Mat(guess, new Rectangle(3, 0, 1, 3)))
                    {
                        rGuess.CopyTo(r);
                        tGuess.CopyTo(t);
                    }

                double error = CvInvoke.RegisterCameras(
                    objectPoints1, objectPoints2, imagePoints1, imagePoints2,
                    k1, d1, model1, k2, d2, model2,
                    r, t, e, f, rvecs, tvecs, perViewErrors,
                    extrinsicGuess ? CalibType.UseExtrinsicGuess : CalibType.Default);

                EmguAssert.IsTrue(error < tolerance, String.Format("Re-projection error: {0}", error));
                CheckTransform(camera1ToCamera2, r, t, "Camera 1 to camera 2", tolerance);

                EmguAssert.AreEqual(new Size(2, views), perViewErrors.Size, "One error for each view and camera is expected");
                EmguAssert.IsTrue(CvInvoke.Norm(perViewErrors, NormType.C) < tolerance, "Per view errors are too large");

                EmguAssert.AreEqual(views, rvecs.Size, "One rotation for each view is expected");
                EmguAssert.AreEqual(views, tvecs.Size, "One translation for each view is expected");
                for (int i = 0; i < views; i++)
                {
                    using (Mat rvec = rvecs[i])
                    using (Mat tvec = tvecs[i])
                    using (Mat rotation = new Mat())
                    {
                        CvInvoke.Rodrigues(rvec, rotation);
                        CheckTransform(poses[i], rotation, tvec, String.Format("View {0}", i), tolerance);
                    }
                    poses[i].Dispose();
                }

                //E = [t]x R
                double[] tv = (double[])t.GetData(multiDimensional: false);
                using (Mat tx = CreateMat(3, 3, 0, -tv[2], tv[1], tv[2], 0, -tv[0], -tv[1], tv[0], 0))
                using (Mat expectedE = MultiplyTransform(tx, r))
                    EmguAssert.IsTrue(CvInvoke.Norm(expectedE, e, NormType.C) < 1e-9, "Essential matrix mismatch");
                EmguAssert.AreEqual(new Size(3, 3), f.Size, "The fundamental matrix has the wrong size");

                //The optional arguments can be left out
                using (Mat r2 = new Mat())
                using (Mat t2 = new Mat())
                {
                    CvInvoke.RegisterCameras(
                        objectPoints1, objectPoints2, imagePoints1, imagePoints2, k1, d1, model1, k2, d2, model2, r2, t2);
                    CheckTransform(camera1ToCamera2, r2, t2, "Without optional arguments", tolerance);
                }
            }
        }

        [Test]
        public void TestRegisterCamerasNoDistortion()
        {
            MCvPoint3D32f[] points = CalcChessboardCorners(new Size(9, 6), 0.1f);
            using (Mat k = CreateMat(3, 3, 600, 0, 320, 0, 600, 240, 0, 0, 1))
            using (Mat camera1ToCamera2 = CreateTransform(0.05, -0.1, 0.02, -0.2, 0.05, 0.1))
            using (VectorOfVectorOfPoint3D32F objectPoints = new VectorOfVectorOfPoint3D32F())
            using (VectorOfVectorOfPoint3D32F objectPoints2 = new VectorOfVectorOfPoint3D32F())
            using (VectorOfVectorOfPointF imagePoints1 = new VectorOfVectorOfPointF())
            using (VectorOfVectorOfPointF imagePoints2 = new VectorOfVectorOfPointF())
            using (Mat r = new Mat())
            using (Mat t = new Mat())
            {
                for (int i = 0; i < 4; i++)
                    using (Mat pose1 = CreateTransform(0.3 - 0.15 * i, 0.2 * i - 0.3, 0.1 * i, -0.4, -0.2, 2))
                    using (Mat pose2 = MultiplyTransform(camera1ToCamera2, pose1))
                    {
                        ProjectView(points, pose1, k, null, CameraModel.Pinhole, objectPoints, imagePoints1);
                        ProjectView(points, pose2, k, null, CameraModel.Pinhole, objectPoints2, imagePoints2);
                    }

                double error = CvInvoke.RegisterCameras(
                    objectPoints, objectPoints2, imagePoints1, imagePoints2,
                    k, null, CameraModel.Pinhole, k, null, CameraModel.Pinhole, r, t);
                EmguAssert.IsTrue(error < 1e-3, String.Format("Re-projection error: {0}", error));
                CheckTransform(camera1ToCamera2, r, t, "Camera 1 to camera 2", 1e-3);
            }
        }

        //Leaving out the distortion or the inliers used to crash.
        [Test]
        public void TestFisheyeSolvePnPOptionalArguments([Values(false, true)] bool distortion)
        {
            MCvPoint3D32f[] points = CalcChessboardCorners(new Size(9, 6), 0.1f);
            using (Mat k = CreateMat(3, 3, 600, 0, 320, 0, 600, 240, 0, 0, 1))
            using (Mat noDistortion = CreateMat(4, 1, 0, 0, 0, 0))
            using (Mat d = distortion ? CreateMat(4, 1, 0.02, -0.01, 0.003, -0.001) : null)
            using (Mat pose = CreateTransform(0.2, -0.3, 0.1, -0.4, -0.2, 2))
            using (VectorOfVectorOfPoint3D32F objectPoints = new VectorOfVectorOfPoint3D32F())
            using (VectorOfVectorOfPointF imagePoints = new VectorOfVectorOfPointF())
            using (Mat rvec = new Mat())
            using (Mat tvec = new Mat())
            using (Mat rotation = new Mat())
            {
                ProjectView(points, pose, k, d ?? noDistortion, CameraModel.Fisheye, objectPoints, imagePoints);
                using (VectorOfPoint3D32F op = objectPoints[0])
                using (VectorOfPointF ip = imagePoints[0])
                {
                    EmguAssert.IsTrue(Fisheye.SolvePnPRansac(op, ip, k, d, rvec, tvec), "SolvePnPRansac failed");
                    CvInvoke.Rodrigues(rvec, rotation);
                    CheckTransform(pose, rotation, tvec, "SolvePnPRansac", 1e-3);

                    EmguAssert.IsTrue(
                        Fisheye.SolvePnP(op, ip, k, d, rvec, tvec, false, SolvePnpMethod.Iterative, new MCvTermCriteria(10, 1e-8)),
                        "SolvePnP failed");
                    CvInvoke.Rodrigues(rvec, rotation);
                    CheckTransform(pose, rotation, tvec, "SolvePnP", 1e-3);
                }
            }
        }

        [Test]
        public void TestSolveP3PNoDistortion([Values(SolvePnpMethod.P3P, SolvePnpMethod.AP3P)] SolvePnpMethod method)
        {
            MCvPoint3D32f[] points =
            {
                new MCvPoint3D32f(0, 0, 0), new MCvPoint3D32f(0.5f, 0.1f, 0), new MCvPoint3D32f(0.1f, 0.4f, 0.1f)
            };
            using (Mat k = CreateMat(3, 3, 600, 0, 320, 0, 600, 240, 0, 0, 1))
            using (Mat pose = CreateTransform(0.2, -0.3, 0.1, -0.2, -0.1, 2))
            using (Mat expectedTvec = new Mat(pose, new Rectangle(3, 0, 1, 3)))
            using (VectorOfVectorOfPoint3D32F objectPoints = new VectorOfVectorOfPoint3D32F())
            using (VectorOfVectorOfPointF imagePoints = new VectorOfVectorOfPointF())
            using (VectorOfMat rvecs = new VectorOfMat())
            using (VectorOfMat tvecs = new VectorOfMat())
            {
                ProjectView(points, pose, k, null, CameraModel.Pinhole, objectPoints, imagePoints);
                int solutions;
                using (VectorOfPoint3D32F op = objectPoints[0])
                using (VectorOfPointF ip = imagePoints[0])
                    solutions = CvInvoke.SolveP3P(op, ip, k, null, rvecs, tvecs, method);

                //There can be up to 4 solutions, one of them is the real pose.
                double best = double.MaxValue;
                for (int i = 0; i < solutions; i++)
                    using (Mat tvec = tvecs[i])
                        best = Math.Min(best, CvInvoke.Norm(expectedTvec, tvec, NormType.C));
                EmguAssert.IsTrue(best < 1e-3, String.Format("{0} solutions, smallest error: {1}", solutions, best));
            }
        }

        /// <summary>
        /// Three cameras that see the same target. Camera 2 doesn't see it in frame 0, and no camera sees it in frame 5.
        /// </summary>
        private class MultiviewData : IDisposable
        {
            public const int Frames = 12;
            public const int EmptyFrame = 5;
            public readonly CameraModel[] Models;
            public readonly Size[] ImageSizes = { new Size(640, 480), new Size(800, 600), new Size(640, 480) };
            public readonly Mat[] K =
            {
                CreateMat(3, 3, 600, 0, 320, 0, 610, 240, 0, 0, 1),
                CreateMat(3, 3, 650, 0, 400, 0, 655, 300, 0, 0, 1),
                CreateMat(3, 3, 580, 0, 310, 0, 575, 250, 0, 0, 1)
            };
            public readonly Mat[] D;
            public readonly Mat[] CameraPoses =
            {
                CreateTransform(0, 0, 0, 0, 0, 0),
                CreateTransform(0.05, -0.2, 0.1, -0.3, 0.05, 0.1),
                CreateTransform(-0.1, 0.15, -0.05, 0.4, -0.05, 0.05)
            };
            public readonly List<Mat> FramePoses = new List<Mat>();
            public readonly VectorOfVectorOfPoint3D32F ObjectPoints = new VectorOfVectorOfPoint3D32F();
            public readonly VectorOfVectorOfPointF[] ImagePoints =
                { new VectorOfVectorOfPointF(), new VectorOfVectorOfPointF(), new VectorOfVectorOfPointF() };
            public readonly Mat Mask = new Mat(3, Frames, DepthType.Cv8U, 1);

            public static bool IsVisible(int camera, int frame)
            {
                return frame != EmptyFrame && !(camera == 2 && frame == 0);
            }

            public MultiviewData(params CameraModel[] models)
            {
                Models = models;
                D = new Mat[3];
                for (int c = 0; c < 3; c++)
                    D[c] = models[c] == CameraModel.Fisheye
                        ? CreateMat(4, 1, 0.02 - 0.01 * c, -0.01, 0.003, -0.001)
                        : CreateMat(5, 1, -0.1 + 0.05 * c, 0.02, 0.001, -0.002, 0);

                MCvPoint3D32f[] points = CalcChessboardCorners(new Size(9, 7), 0.15f);
                Random random = new Random(12345);
                Func<double, double> next = range => (random.NextDouble() * 2 - 1) * range;
                byte[] mask = new byte[3 * Frames];
                for (int f = 0; f < Frames; f++)
                {
                    Mat pose = CreateTransform(next(0.5), next(0.5), next(0.3), -0.6 + next(0.2), -0.45 + next(0.2), 2.5 + next(0.4));
                    FramePoses.Add(pose);
                    using (VectorOfPoint3D32F op = new VectorOfPoint3D32F(points))
                        ObjectPoints.Push(op);
                    for (int c = 0; c < 3; c++)
                        if (IsVisible(c, f))
                        {
                            mask[c * Frames + f] = 1;
                            using (Mat cameraPose = MultiplyTransform(CameraPoses[c], pose))
                            using (VectorOfVectorOfPoint3D32F ignored = new VectorOfVectorOfPoint3D32F())
                                ProjectView(points, cameraPose, K[c], D[c], models[c], ignored, ImagePoints[c]);
                        }
                        else
                            using (VectorOfPointF empty = new VectorOfPointF())
                                ImagePoints[c].Push(empty);
                }
                Mask.SetTo(mask);
            }

            public void Dispose()
            {
                foreach (Mat m in K) m.Dispose();
                foreach (Mat m in D) m.Dispose();
                foreach (Mat m in CameraPoses) m.Dispose();
                foreach (Mat m in FramePoses) m.Dispose();
                foreach (VectorOfVectorOfPointF v in ImagePoints) v.Dispose();
                ObjectPoints.Dispose();
                Mask.Dispose();
            }

            public static void CheckPose(Mat expected, VectorOfMat rvecs, VectorOfMat tvecs, int index, String name, double tolerance)
            {
                using (Mat rvec = rvecs[index])
                using (Mat tvec = tvecs[index])
                using (Mat rotation = new Mat())
                {
                    CvInvoke.Rodrigues(rvec, rotation);
                    CheckTransform(expected, rotation, tvec, name + " " + index, tolerance);
                }
            }
        }

        [TestCase(CameraModel.Pinhole, CameraModel.Pinhole, CameraModel.Pinhole, CalibType.Default)]
        [TestCase(CameraModel.Fisheye, CameraModel.Fisheye, CameraModel.Fisheye, CalibType.Default)]
        [TestCase(CameraModel.Pinhole, CameraModel.Fisheye, CameraModel.Pinhole, CalibType.Default)]
        [TestCase(CameraModel.Pinhole, CameraModel.Pinhole, CameraModel.Pinhole, CalibType.StereoRegistration)]
        [TestCase(CameraModel.Pinhole, CameraModel.Pinhole, CameraModel.Pinhole, CalibType.UseIntrinsicGuess)]
        [TestCase(CameraModel.Pinhole, CameraModel.Fisheye, CameraModel.Pinhole, CalibType.UseIntrinsicGuess)]
        public void TestCalibrateMultiview(CameraModel model0, CameraModel model1, CameraModel model2, CalibType flags)
        {
            const double tolerance = 2e-3;
            using (MultiviewData data = new MultiviewData(model0, model1, model2))
            using (VectorOfMat k = new VectorOfMat())
            using (VectorOfMat d = new VectorOfMat())
            using (VectorOfMat rvecs = new VectorOfMat())
            using (VectorOfMat tvecs = new VectorOfMat())
            using (Mat pairs = new Mat())
            using (VectorOfMat rvecs0 = new VectorOfMat())
            using (VectorOfMat tvecs0 = new VectorOfMat())
            using (Mat errors = new Mat())
            {
                if (flags == CalibType.UseIntrinsicGuess)
                {
                    k.Push(data.K);
                    d.Push(data.D);
                }
                CalibType[] intrinsicsFlags = Array.ConvertAll(
                    data.Models, m => m == CameraModel.Fisheye ? CalibType.RecomputeExtrinsic | CalibType.FixSkew : CalibType.FixK3);

                double error = CvInvoke.CalibrateMultiview(
                    data.ObjectPoints, data.ImagePoints, data.ImageSizes, data.Mask, data.Models,
                    k, d, rvecs, tvecs, pairs, rvecs0, tvecs0, errors, intrinsicsFlags, flags);

                EmguAssert.IsTrue(error < tolerance, String.Format("Re-projection error: {0}", error));
                EmguAssert.AreEqual(3, k.Size, "One matrix for each camera is expected");
                for (int c = 0; c < 3; c++)
                {
                    using (Mat ki = k[c])
                    using (Mat di = d[c])
                    using (Mat distortion = di.Reshape(1, di.Rows * di.Cols))
                    {
                        EmguAssert.IsTrue(CvInvoke.Norm(data.K[c], ki, NormType.C) < 0.1, "Camera matrix mismatch " + c);
                        EmguAssert.IsTrue(CvInvoke.Norm(data.D[c], distortion, NormType.C) < 5e-3, "Distortion mismatch " + c);
                    }
                    MultiviewData.CheckPose(data.CameraPoses[c], rvecs, tvecs, c, "Camera", tolerance);
                }

                double[,] perFrame = (double[,])errors.GetData();
                EmguAssert.AreEqual(MultiviewData.Frames, rvecs0.Size, "One rotation for each frame is expected");
                for (int f = 0; f < MultiviewData.Frames; f++)
                {
                    if (f != MultiviewData.EmptyFrame)
                        MultiviewData.CheckPose(data.FramePoses[f], rvecs0, tvecs0, f, "Frame", tolerance);
                    else
                        using (Mat rvec = rvecs0[f])
                            EmguAssert.IsTrue(rvec.IsEmpty, "A frame that no camera sees should have no pose");
                    for (int c = 0; c < 3; c++)
                        EmguAssert.IsTrue(
                            MultiviewData.IsVisible(c, f) ? perFrame[c, f] >= 0 && perFrame[c, f] < tolerance : perFrame[c, f] == -1,
                            String.Format("Error of camera {0} in frame {1}: {2}", c, f, perFrame[c, f]));
                }
                EmguAssert.AreEqual(new Size(2, 2), pairs.Size, "Two pairs of cameras are expected");
            }
        }

        [Test]
        public void TestCalibrateMultiviewInput()
        {
            using (MultiviewData data = new MultiviewData(CameraModel.Pinhole, CameraModel.Pinhole, CameraModel.Pinhole))
            using (VectorOfMat k = new VectorOfMat())
            using (VectorOfMat d = new VectorOfMat())
            using (VectorOfMat rvecs = new VectorOfMat())
            using (VectorOfMat tvecs = new VectorOfMat())
            {
                Action<IInputArrayOfArrays[], Size[]> calibrate = (points, sizes) => CvInvoke.CalibrateMultiview(
                    data.ObjectPoints, points, sizes, data.Mask, data.Models, k, d, rvecs, tvecs);

                //The optional arguments can be left out
                calibrate(data.ImagePoints, data.ImageSizes);
                for (int c = 0; c < 3; c++)
                    MultiviewData.CheckPose(data.CameraPoses[c], rvecs, tvecs, c, "Camera", 2e-3);

                //Missing cameras, frames or points are reported. OpenCV itself would read past the end of the data.
                Assert.Throws<ArgumentException>(() => calibrate(data.ImagePoints, new Size[] { new Size(640, 480) }));
                using (VectorOfVectorOfPointF tooFewFrames = new VectorOfVectorOfPointF())
                using (VectorOfVectorOfPointF tooFewPoints = new VectorOfVectorOfPointF())
                {
                    for (int f = 0; f < MultiviewData.Frames; f++)
                        using (VectorOfPointF p = new VectorOfPointF(new PointF[] { new PointF(1, 1), new PointF(2, 1), new PointF(2, 2), new PointF(1, 2) }))
                        {
                            tooFewPoints.Push(p);
                            if (f == 0)
                                tooFewFrames.Push(p);
                        }
                    foreach (VectorOfVectorOfPointF bad in new[] { tooFewFrames, tooFewPoints })
                        Assert.Throws<CvException>(
                            () => calibrate(new IInputArrayOfArrays[] { data.ImagePoints[0], data.ImagePoints[1], bad }, data.ImageSizes));
                }
            }
        }

        [Test]
        public void TestCalibrateCameraRO()
        {
            const int views = 12;
            const int fixedPoint = 8;
            Size patternSize = new Size(9, 7);
            Size imageSize = new Size(640, 480);
            MCvPoint3D32f[] nominal = CalcChessboardCorners(patternSize, 0.15f);

            //The real target is bent and not printed accurately. Only the points that the algorithm relies on are exact.
            Random random = new Random(12345);
            Func<double, double> next = range => (random.NextDouble() * 2 - 1) * range;
            MCvPoint3D32f[] real = new MCvPoint3D32f[nominal.Length];
            for (int i = 0; i < real.Length; i++)
            {
                MCvPoint3D32f p = nominal[i];
                bool last = i == real.Length - 1;
                real[i] = i == 0 || i == fixedPoint
                    ? p
                    : new MCvPoint3D32f(p.X + (float)next(0.003), p.Y + (float)next(0.003), last ? p.Z : p.Z + (float)next(0.01));
            }

            using (Mat k = CreateMat(3, 3, 600, 0, 320, 0, 610, 240, 0, 0, 1))
            using (Mat d = CreateMat(5, 1, -0.1, 0.02, 0.001, -0.002, 0))
            using (VectorOfVectorOfPoint3D32F objectPoints = new VectorOfVectorOfPoint3D32F())
            using (VectorOfVectorOfPointF imagePoints = new VectorOfVectorOfPointF())
            using (VectorOfVectorOfPoint3D32F ignored = new VectorOfVectorOfPoint3D32F())
            using (Mat kResult = new Mat())
            using (Mat dResult = new Mat())
            using (VectorOfMat rvecs = new VectorOfMat())
            using (VectorOfMat tvecs = new VectorOfMat())
            using (VectorOfPoint3D32F corrected = new VectorOfPoint3D32F())
            using (Mat stdIntrinsics = new Mat())
            using (Mat stdExtrinsics = new Mat())
            using (Mat stdPoints = new Mat())
            using (Mat perViewErrors = new Mat())
            {
                List<Mat> poses = new List<Mat>();
                for (int i = 0; i < views; i++)
                {
                    Mat pose = CreateTransform(next(0.6), next(0.6), next(0.4), -0.6 + next(0.2), -0.45 + next(0.2), 2 + next(0.3));
                    poses.Add(pose);
                    ProjectView(real, pose, k, d, CameraModel.Pinhole, ignored, imagePoints);
                    using (VectorOfPoint3D32F op = new VectorOfPoint3D32F(nominal))
                        objectPoints.Push(op);
                }

                double error = CvInvoke.CalibrateCameraRO(
                    objectPoints, imagePoints, imageSize, fixedPoint, kResult, dResult, rvecs, tvecs, corrected,
                    stdIntrinsics, stdExtrinsics, stdPoints, perViewErrors, CalibType.FixK3);

                EmguAssert.IsTrue(error < 1e-2, String.Format("Re-projection error: {0}", error));
                EmguAssert.IsTrue(CvInvoke.Norm(k, kResult, NormType.C) < 0.5, "Camera matrix mismatch");
                MCvPoint3D32f[] points = corrected.ToArray();
                EmguAssert.AreEqual(real.Length, points.Length, "The corrected target has the wrong number of points");
                for (int i = 0; i < real.Length; i++)
                    EmguAssert.IsTrue((points[i] - real[i]).Norm < 1e-3, String.Format("Corrected point {0} mismatch", i));
                EmguAssert.AreEqual(views, rvecs.Size, "One rotation for each view is expected");
                for (int i = 0; i < views; i++)
                {
                    using (Mat rvec = rvecs[i])
                    using (Mat tvec = tvecs[i])
                    using (Mat rotation = new Mat())
                    using (Mat translation = tvec.Reshape(1, 3))
                    {
                        CvInvoke.Rodrigues(rvec, rotation);
                        CheckTransform(poses[i], rotation, translation, String.Format("View {0}", i), 5e-3);
                    }
                    poses[i].Dispose();
                }
                EmguAssert.IsTrue(stdIntrinsics.Total.ToInt32() >= 9, "Standard deviations of the intrinsics are missing");
                EmguAssert.AreEqual(views * 6, stdExtrinsics.Total.ToInt32(), "Wrong number of extrinsic standard deviations");
                EmguAssert.AreEqual(real.Length * 3, stdPoints.Total.ToInt32() * stdPoints.NumberOfChannels, "Wrong number of point standard deviations");
                EmguAssert.AreEqual(views, perViewErrors.Total.ToInt32(), "One error for each view is expected");

                //Without a fixed point the target isn't corrected, and the result is the same as CalibrateCamera.
                using (Mat k2 = new Mat())
                using (Mat d2 = new Mat())
                using (Mat k3 = new Mat())
                using (Mat d3 = new Mat())
                using (VectorOfPoint3D32F notCorrected = new VectorOfPoint3D32F())
                {
                    double standardError = CvInvoke.CalibrateCameraRO(
                        objectPoints, imagePoints, imageSize, -1, k2, d2, newObjectPoints: notCorrected);
                    double expectedError = CvInvoke.CalibrateCamera(
                        objectPoints, imagePoints, imageSize, k3, d3, rvecs, tvecs, CalibType.Default,
                        new MCvTermCriteria(500, 2.2204460492503131e-16));
                    EmguAssert.IsTrue(standardError > 10 * error, "Correcting the target should reduce the error");
                    EmguAssert.IsTrue(Math.Abs(standardError - expectedError) < 1e-6, "The error should be the same as CalibrateCamera");
                    EmguAssert.IsTrue(CvInvoke.Norm(k2, k3, NormType.C) < 1e-3, "The camera matrix should be the same as CalibrateCamera");
                    EmguAssert.AreEqual(0, notCorrected.Size, "The target should not be corrected");
                }
            }
        }

        [Test]
        public void TestUndistortImagePoints()
        {
            MCvPoint3D32f[] points = CalcChessboardCorners(new Size(9, 7), 0.15f);
            using (Mat k = CreateMat(3, 3, 600, 0, 320, 0, 610, 240, 0, 0, 1))
            using (Mat d = CreateMat(5, 1, -0.2, 0.05, 0.002, -0.003, 0.01))
            using (Mat pose = CreateTransform(0.2, -0.3, 0.1, -0.6, -0.45, 2))
            using (VectorOfVectorOfPoint3D32F objectPoints = new VectorOfVectorOfPoint3D32F())
            using (VectorOfVectorOfPointF imagePoints = new VectorOfVectorOfPointF())
            using (VectorOfPointF result = new VectorOfPointF())
            {
                ProjectView(points, pose, k, d, CameraModel.Pinhole, objectPoints, imagePoints);
                ProjectView(points, pose, k, null, CameraModel.Pinhole, objectPoints, imagePoints);
                using (VectorOfPointF distorted = imagePoints[0])
                using (VectorOfPointF ideal = imagePoints[1])
                {
                    EmguAssert.IsTrue(CvInvoke.Norm(distorted, ideal, NormType.C) > 2, "The test needs a visible distortion");
                    CvInvoke.UndistortImagePoints(distorted, result, k, d);
                    EmguAssert.IsTrue(CvInvoke.Norm(ideal, result, NormType.C) < 0.05, "Mismatch with the default criteria");
                    CvInvoke.UndistortImagePoints(distorted, result, k, d, new MCvTermCriteria(50, 1e-6));
                    EmguAssert.IsTrue(CvInvoke.Norm(ideal, result, NormType.C) < 1e-3, "Mismatch with 50 iterations");
                    CvInvoke.UndistortImagePoints(distorted, result, k, null);
                    EmguAssert.IsTrue(CvInvoke.Norm(distorted, result, NormType.C) < 1e-3, "The points should not move without distortion");
                }
            }
        }

        [Test]
        public void TestEstimateTranslation2D(
            [Values(RobustEstimationAlgorithm.Ransac, RobustEstimationAlgorithm.LMEDS)] RobustEstimationAlgorithm method,
            [Values(0, 10)] int refineIters)
        {
            //Every fourth point is an outlier
            Random random = new Random(12345);
            PointF[] from = new PointF[40];
            PointF[] to = new PointF[from.Length];
            for (int i = 0; i < from.Length; i++)
            {
                from[i] = new PointF((float)random.NextDouble() * 500, (float)random.NextDouble() * 500);
                to[i] = new PointF(from[i].X + 12.5f, from[i].Y - 7.25f);
                if (i % 4 == 0)
                    to[i] = new PointF(to[i].X + 50 + (float)random.NextDouble() * 100, to[i].Y - 50);
            }
            using (VectorOfPointF vFrom = new VectorOfPointF(from))
            using (VectorOfPointF vTo = new VectorOfPointF(to))
            using (VectorOfByte inliers = new VectorOfByte())
            {
                MCvPoint2D64f t = CvInvoke.EstimateTranslation2D(vFrom, vTo, inliers, method, refineIters: refineIters);
                EmguAssert.IsTrue(Math.Abs(t.X - 12.5) < 1e-3 && Math.Abs(t.Y + 7.25) < 1e-3, String.Format("Translation: {0}, {1}", t.X, t.Y));
                byte[] mask = inliers.ToArray();
                EmguAssert.AreEqual(from.Length, mask.Length, "One inlier flag for each point is expected");
                for (int i = 0; i < mask.Length; i++)
                    EmguAssert.AreEqual(i % 4 == 0 ? 0 : 1, (int)mask[i], String.Format("Inlier flag {0} mismatch", i));

                t = CvInvoke.EstimateTranslation2D(vFrom, vTo);
                EmguAssert.IsTrue(Math.Abs(t.X - 12.5) < 1e-3 && Math.Abs(t.Y + 7.25) < 1e-3, "Mismatch without optional arguments");
            }
        }

        [Test]
        public void TestEstimateTranslation3D()
        {
            //Every fourth point is an outlier
            Random random = new Random(12345);
            Func<float> next = () => (float)random.NextDouble() * 10;
            MCvPoint3D32f[] from = new MCvPoint3D32f[40];
            MCvPoint3D32f[] to = new MCvPoint3D32f[from.Length];
            for (int i = 0; i < from.Length; i++)
            {
                from[i] = new MCvPoint3D32f(next(), next(), next());
                to[i] = from[i] + new MCvPoint3D32f(1.5f, -2.25f, 0.75f);
                if (i % 4 == 0)
                    to[i] = to[i] + new MCvPoint3D32f(5 + next(), -5, next());
            }
            using (VectorOfPoint3D32F vFrom = new VectorOfPoint3D32F(from))
            using (VectorOfPoint3D32F vTo = new VectorOfPoint3D32F(to))
            using (Mat expected = CreateMat(1, 3, 1.5, -2.25, 0.75))
            using (Mat translation = new Mat())
            using (VectorOfByte inliers = new VectorOfByte())
            {
                EmguAssert.IsTrue(CvInvoke.EstimateTranslation3D(vFrom, vTo, translation, inliers, 0.1), "No translation found");
                EmguAssert.IsTrue(CvInvoke.Norm(expected, translation, NormType.C) < 1e-3, "Translation mismatch");
                byte[] mask = inliers.ToArray();
                EmguAssert.AreEqual(from.Length, mask.Length, "One inlier flag for each point is expected");
                for (int i = 0; i < mask.Length; i++)
                    EmguAssert.AreEqual(i % 4 == 0 ? 0 : 1, (int)mask[i], String.Format("Inlier flag {0} mismatch", i));

                EmguAssert.IsTrue(CvInvoke.EstimateTranslation3D(vFrom, vTo, translation, null, 0.1), "No translation found without inliers");
                EmguAssert.IsTrue(CvInvoke.Norm(expected, translation, NormType.C) < 1e-3, "Mismatch without inliers");
            }
        }
    }
}
