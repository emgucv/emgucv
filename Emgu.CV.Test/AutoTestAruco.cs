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
using DetectorParameters = Emgu.CV.Aruco.DetectorParameters;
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
    public class AutoTestAruco
    {
        [Test]
        public void TestArucoCustomBoard()
        {
            using (Aruco.Dictionary dictionary = new Dictionary(Dictionary.PredefinedDictionaryName.Dict4X4_50))
            using (Mat corners = new Mat(4, 1, DepthType.Cv32F, 3))
            using (VectorOfMat objPoints = new VectorOfMat(corners))
            using (VectorOfInt ids = new VectorOfInt(new[] { 7 }))
            {
                //One marker, 4 corners at custom 3D positions (clockwise from top-left)
                float[] pts = {
                    0.0f, 0.0f, 0.05f,
                    0.1f, 0.0f, 0.05f,
                    0.1f, 0.1f, 0.05f,
                    0.0f, 0.1f, 0.05f };
                corners.SetTo(pts);

                using (ArucoBoard board = new ArucoBoard(objPoints, dictionary, ids))
                {
                    EmguAssert.IsTrue(board.Ptr != IntPtr.Zero);
                    EmguAssert.IsTrue(board.BoardPtr != IntPtr.Zero);
                }
            }
        }

        [Test]
        public void TestArucoCreateBoard()
        {
            Emgu.CV.Aruco.DetectorParameters p = DetectorParameters.GetDefault();

            Size imageSize = new Size();
            int markersX = 4;
            int markersY = 4;
            int markersLength = 80;
            int markersSeparation = 30;
            int margins = markersSeparation;
            imageSize.Width = markersX * (markersLength + markersSeparation) - markersSeparation + 2 * margins;
            imageSize.Height = markersY * (markersLength + markersSeparation) - markersSeparation + 2 * margins;
            int borderBits = 1;

            Aruco.Dictionary dictionary = new Dictionary(Dictionary.PredefinedDictionaryName.Dict4X4_100);
            Aruco.GridBoard board = new GridBoard(markersX, markersY, markersLength, markersSeparation, dictionary);
            Mat boardImage = new Mat();
            board.GenerateImage(imageSize, boardImage, margins, borderBits);
            CvInvoke.Imwrite("board.png", boardImage);
        }

        [Test]
        public void TestDrawDetectedDiamondsWithoutIds()
        {
            using (Mat image = new Mat(200, 200, DepthType.Cv8U, 3))
            using (VectorOfPointF corners = new VectorOfPointF(new PointF[] {
                new PointF(50, 50), new PointF(150, 50), new PointF(150, 150), new PointF(50, 150) }))
            using (VectorOfVectorOfPointF diamonds = new VectorOfVectorOfPointF())
            {
                image.SetTo(new MCvScalar());
                diamonds.Push(corners);
                //The native code used to crash if the ids were left out.
                ArucoInvoke.DrawDetectedDiamonds(image, diamonds, null, new MCvScalar(0, 0, 255));
                using (Mat gray = new Mat())
                {
                    CvInvoke.CvtColor(image, gray, ColorConversion.Bgr2Gray);
                    EmguAssert.IsTrue(CvInvoke.CountNonZero(gray) >= 390, "The outline of the diamond should be drawn");
                }
            }
        }

        [Test]
        public void TestArucoDictionary()
        {
            using (Aruco.Dictionary dict = new Aruco.Dictionary(Aruco.Dictionary.PredefinedDictionaryName.Dict5X5_50))
            using (Mat ratio = new Mat())
            using (Mat bits = new Mat())
            using (Mat rotated = new Mat())
            using (Mat bytes = new Mat())
            using (Mat bytesList = new Mat())
            {
                EmguAssert.AreEqual(5, dict.MarkerSize);
                int correction = dict.MaxCorrectionBits;
                EmguAssert.IsTrue(correction > 0);
                dict.MaxCorrectionBits = 1;
                EmguAssert.AreEqual(1, dict.MaxCorrectionBits);
                dict.MaxCorrectionBits = correction;

                dict.GetMarkerBits(7, ratio);
                EmguAssert.IsTrue(ratio.Size == new Size(5, 5) && ratio.Depth == DepthType.Cv32F);
                ratio.ConvertTo(bits, DepthType.Cv8U, 255); //The white bits are 255, not 1

                int idx, rotation;
                EmguAssert.IsTrue(dict.Identify(bits, out idx, out rotation, 0));
                EmguAssert.AreEqual(7, idx);
                EmguAssert.AreEqual(0, rotation);
                EmguAssert.IsTrue(dict.Identify(ratio, out idx, out rotation, 0, 0.49f));
                EmguAssert.AreEqual(7, idx);
                EmguAssert.AreEqual(0, dict.GetDistanceToId(bits, 7));
                EmguAssert.AreEqual(0, dict.GetDistanceToId(ratio, 7, true, 0.49f));
                EmguAssert.IsTrue(dict.GetDistanceToId(bits, 8) > 0);

                //A rotated marker is found, but it only matches if all the rotations are checked
                dict.GetMarkerBits(7, ratio, 1);
                ratio.ConvertTo(rotated, DepthType.Cv8U, 255);
                EmguAssert.IsTrue(dict.Identify(rotated, out idx, out rotation, 0));
                EmguAssert.AreEqual(7, idx);
                EmguAssert.AreEqual(1, rotation);
                EmguAssert.AreEqual(0, dict.GetDistanceToId(rotated, 7));
                EmguAssert.IsTrue(dict.GetDistanceToId(rotated, 7, false) > 0);

                using (Mat black = new Mat(5, 5, DepthType.Cv8U, 1))
                {
                    black.SetTo(new MCvScalar(0));
                    EmguAssert.IsTrue(!dict.Identify(black, out idx, out rotation, 0));
                    EmguAssert.AreEqual(-1, idx);
                    EmguAssert.AreEqual(-1, rotation);
                }

                //The bytes are the same as the row of the dictionary, and convert back to the bits
                Aruco.Dictionary.GetByteListFromBits(bits, bytes);
                dict.GetBytesList(bytesList);
                EmguAssert.AreEqual(50, bytesList.Rows);
                using (Mat row = bytesList.Row(7))
                    EmguAssert.AreEqual(0.0, CvInvoke.Norm(bytes, row, NormType.L1));
                using (Mat back = new Mat())
                using (Mat scaled = new Mat())
                {
                    Aruco.Dictionary.GetBitsFromByteList(bytes, 5, back);
                    back.ConvertTo(scaled, DepthType.Cv8U, 255);
                    EmguAssert.AreEqual(0.0, CvInvoke.Norm(bits, scaled, NormType.L1));
                    Aruco.Dictionary.GetBitsFromByteList(bytes, 5, back, 1);
                    back.ConvertTo(scaled, DepthType.Cv8U, 255);
                    EmguAssert.AreEqual(0.0, CvInvoke.Norm(rotated, scaled, NormType.L1));
                    Assert.Throws<CvException>(() => Aruco.Dictionary.GetBitsFromByteList(bytes, 6, back));
                    Assert.Throws<CvException>(() => Aruco.Dictionary.GetBitsFromByteList(bytes, 5, back, 4));
                }

                using (Aruco.Dictionary copy = new Aruco.Dictionary(bytesList, 5, 2))
                {
                    EmguAssert.AreEqual(2, copy.MaxCorrectionBits);
                    bytesList.SetTo(new MCvScalar()); //The dictionary has its own copy
                    EmguAssert.AreEqual(0, copy.GetDistanceToId(bits, 7));
                }

                //Invalid input that OpenCV doesn't check itself
                Assert.Throws<CvException>(() => new Aruco.Dictionary(bytesList, 6));
                Assert.Throws<CvException>(() => new Aruco.Dictionary(bits, 5));
                Assert.Throws<CvException>(() => dict.GetMarkerBits(50, ratio));
                Assert.Throws<CvException>(() => dict.GetMarkerBits(-1, ratio));
                Assert.Throws<CvException>(() => dict.GetMarkerBits(0, ratio, -1));
                using (Mat large = new Mat(40, 40, DepthType.Cv8U, 1))
                {
                    large.SetTo(new MCvScalar(1));
                    Assert.Throws<CvException>(() => dict.GetDistanceToId(large, 0));
                    Assert.Throws<CvException>(() => dict.Identify(large, out idx, out rotation, 0));
                }
            }
        }

        [Test]
        public void TestArucoExtendDictionary()
        {
            using (Aruco.Dictionary dict = new Aruco.Dictionary(Aruco.Dictionary.PredefinedDictionaryName.Dict4X4_50))
            using (Aruco.Dictionary extended = Aruco.Dictionary.Extend(52, 4, dict, 1))
            using (Aruco.Dictionary created = Aruco.Dictionary.Extend(5, 3))
            using (Mat original = new Mat())
            using (Mat bytes = new Mat())
            {
                dict.GetBytesList(original);
                extended.GetBytesList(bytes);
                EmguAssert.AreEqual(50, original.Rows);
                EmguAssert.AreEqual(52, bytes.Rows);
                using (Mat first = new Mat(bytes, new Emgu.CV.Structure.Range(0, 50), Emgu.CV.Structure.Range.All))
                    EmguAssert.AreEqual(0.0, CvInvoke.Norm(original, first, NormType.L1));
                EmguAssert.AreEqual(3, created.MarkerSize);
                created.GetBytesList(bytes);
                EmguAssert.AreEqual(5, bytes.Rows);
                Assert.Throws<CvException>(() => Aruco.Dictionary.Extend(10, 5, dict));
                Assert.Throws<CvException>(() => Aruco.Dictionary.Extend(0, 5));
                Assert.Throws<CvException>(() => Aruco.Dictionary.Extend(5, 0));
            }
        }

        [Test]
        public void TestArucoDictionaryFileStorage()
        {
            String text;
            using (Aruco.Dictionary dict = Aruco.Dictionary.Extend(3, 4))
            using (Aruco.Dictionary loaded = new Aruco.Dictionary())
            using (Mat expected = new Mat())
            using (Mat actual = new Mat())
            {
                using (FileStorage fs = new FileStorage(".yml", FileStorage.Mode.Write | FileStorage.Mode.Memory))
                {
                    dict.Write(fs, "markers");
                    text = fs.ReleaseAndGetString();
                }
                using (FileStorage fs = new FileStorage(text, FileStorage.Mode.Read | FileStorage.Mode.Memory))
                using (FileNode node = fs.GetNode("markers"))
                using (FileNode missing = fs.GetNode("missing"))
                {
                    EmguAssert.IsTrue(!loaded.Read(missing));
                    EmguAssert.IsTrue(loaded.Read(node));
                }
                dict.GetBytesList(expected);
                loaded.GetBytesList(actual);
                EmguAssert.AreEqual(4, loaded.MarkerSize);
                EmguAssert.AreEqual(dict.MaxCorrectionBits, loaded.MaxCorrectionBits);
                EmguAssert.AreEqual(0.0, CvInvoke.Norm(expected, actual, NormType.L1));

                //A marker that is longer than the marker size would be written past the end of OpenCV's buffer
                using (FileStorage fs = new FileStorage(text.Replace("markersize: 4", "markersize: 2"), FileStorage.Mode.Read | FileStorage.Mode.Memory))
                using (FileNode node = fs.GetNode("markers"))
                    Assert.Throws<CvException>(() => loaded.Read(node));
            }
        }

        private static void DrawMarker(Aruco.Dictionary dict, int id, Mat image, Point location)
        {
            using (Mat marker = new Mat())
            {
                dict.GenerateImageMarker(id, 120, marker);
                using (Mat roi = new Mat(image, new Rectangle(location, marker.Size)))
                    marker.CopyTo(roi);
            }
        }

        [Test]
        public void TestArucoDetector()
        {
            using (Aruco.Dictionary dict4 = new Aruco.Dictionary(Aruco.Dictionary.PredefinedDictionaryName.Dict4X4_50))
            using (Aruco.Dictionary dict6 = new Aruco.Dictionary(Aruco.Dictionary.PredefinedDictionaryName.Dict6X6_50))
            using (ArucoDetector detector = new ArucoDetector(
                new[] { dict4, dict6 }, DetectorParameters.GetDefault(), new RefineParameters(10.0f, 3.0f, true)))
            using (Mat image = new Mat(200, 400, DepthType.Cv8U, 1))
            using (VectorOfVectorOfPointF corners = new VectorOfVectorOfPointF())
            using (VectorOfVectorOfPointF rejected = new VectorOfVectorOfPointF())
            using (VectorOfInt ids = new VectorOfInt())
            using (VectorOfInt dictIndices = new VectorOfInt())
            using (VectorOfFloat confidence = new VectorOfFloat())
            {
                image.SetTo(new MCvScalar(255));
                DrawMarker(dict4, 5, image, new Point(40, 40));
                DrawMarker(dict6, 9, image, new Point(240, 40));

                detector.DetectMarkersMultiDict(image, corners, ids, rejected, dictIndices);
                EmguAssert.AreEqual("5,9", String.Join(",", ids.ToArray()));
                EmguAssert.AreEqual("0,1", String.Join(",", dictIndices.ToArray()));
                PointF topLeft = corners[1][0];
                EmguAssert.IsTrue(Math.Abs(topLeft.X - 240) < 2 && Math.Abs(topLeft.Y - 40) < 2);
                detector.DetectMarkersMultiDict(image, corners, ids);
                EmguAssert.AreEqual(2, ids.Size);

                //Only the first dictionary is used here
                detector.DetectMarkersWithConfidence(image, corners, ids, confidence, rejected);
                EmguAssert.AreEqual("5", String.Join(",", ids.ToArray()));
                EmguAssert.AreEqual(1, confidence.Size);
                EmguAssert.IsTrue(confidence[0] > 0.9f && confidence[0] <= 1.0f);
                detector.DetectMarkersWithConfidence(image, corners, ids, confidence);
                EmguAssert.AreEqual(1, ids.Size);

                Aruco.Dictionary[] dicts = detector.GetDictionaries();
                EmguAssert.AreEqual(2, dicts.Length);
                EmguAssert.AreEqual(4, dicts[0].MarkerSize);
                EmguAssert.AreEqual(6, dicts[1].MarkerSize);
                foreach (Aruco.Dictionary d in dicts)
                    d.Dispose();

                detector.SetDictionary(dict6);
                using (Aruco.Dictionary d = detector.GetDictionary())
                    EmguAssert.AreEqual(6, d.MarkerSize);
                detector.DetectMarkers(image, corners, ids);
                EmguAssert.AreEqual("9", String.Join(",", ids.ToArray()));
                detector.SetDictionaries(new[] { dict4 });
                detector.DetectMarkersMultiDict(image, corners, ids);
                EmguAssert.AreEqual("5", String.Join(",", ids.ToArray()));

                Assert.Throws<CvException>(() => detector.SetDictionaries(new Aruco.Dictionary[0]));
                Assert.Throws<CvException>(() => detector.SetDictionaries(new Aruco.Dictionary[] { null }));
                Assert.Throws<CvException>(() => detector.SetDictionary(null));
                Assert.Throws<ArgumentNullException>(() => detector.SetDictionaries(null));
            }
        }

        [Test]
        public void TestArucoDetectorParameters()
        {
            using (Aruco.Dictionary dict = new Aruco.Dictionary(Aruco.Dictionary.PredefinedDictionaryName.Dict4X4_50))
            using (ArucoDetector detector = new ArucoDetector(dict, DetectorParameters.GetDefault(), new RefineParameters(10.0f, 3.0f, false)))
            {
                EmguAssert.IsTrue(!detector.RefineParameters.CheckAllOrders);
                detector.RefineParameters = new RefineParameters(5.0f, 2.0f, true);
                RefineParameters r = detector.RefineParameters;
                EmguAssert.AreEqual(5.0f, r.MinRepDistance);
                EmguAssert.AreEqual(2.0f, r.ErrorCorrectionRate);
                EmguAssert.IsTrue(r.CheckAllOrders);

                DetectorParameters p = detector.DetectorParameters;
                EmguAssert.AreEqual(23, p.AdaptiveThreshWinSizeMax);
                EmguAssert.AreEqual(0.49f, p.ValidBitIdThreshold);
                p.AdaptiveThreshWinSizeMax = 33;
                p.DetectInvertedMarker = true;
                p.ValidBitIdThreshold = 0.3f;
                detector.DetectorParameters = p;
                p = detector.DetectorParameters;
                EmguAssert.AreEqual(33, p.AdaptiveThreshWinSizeMax);
                EmguAssert.IsTrue(p.DetectInvertedMarker && !p.UseAruco3Detection);
                EmguAssert.AreEqual(0.3f, p.ValidBitIdThreshold);
            }
        }

        [Test]
        public void TestArucoBoardProperties()
        {
            using (Aruco.Dictionary dict = new Aruco.Dictionary(Aruco.Dictionary.PredefinedDictionaryName.Dict4X4_50))
            using (GridBoard board = new GridBoard(3, 2, 4, 1, dict))
            {
                EmguAssert.IsTrue(board.GridSize == new Size(3, 2));
                EmguAssert.AreEqual(4.0f, board.MarkerLength);
                EmguAssert.AreEqual(1.0f, board.MarkerSeparation);
                EmguAssert.AreEqual("0,1,2,3,4,5", String.Join(",", board.GetIds()));
                MCvPoint3D32f[][] points = board.GetObjPoints();
                EmguAssert.AreEqual(6, points.Length);
                EmguAssert.IsTrue(points[1][2].Equals(new MCvPoint3D32f(9, 4, 0)));
                EmguAssert.IsTrue(board.GetRightBottomCorner().Equals(new MCvPoint3D32f(14, 9, 0)));
                using (Aruco.Dictionary d = board.GetDictionary())
                    EmguAssert.AreEqual(4, d.MarkerSize);
            }
        }

        [Test]
        public void TestCharucoBoard()
        {
            using (Aruco.Dictionary dict = new Aruco.Dictionary(Aruco.Dictionary.PredefinedDictionaryName.Dict4X4_50))
            using (VectorOfInt ids = new VectorOfInt(new[] { 10, 11, 12, 13, 14, 15 }))
            using (CharucoBoard board = new CharucoBoard(4, 3, 80, 50, dict, ids))
            using (CharucoBoard defaultIds = new CharucoBoard(4, 3, 80, 50, dict, null))
            {
                EmguAssert.IsTrue(board.ChessboardSize == new Size(4, 3));
                EmguAssert.AreEqual(80.0f, board.SquareLength);
                EmguAssert.AreEqual(50.0f, board.MarkerLength);
                EmguAssert.AreEqual("10,11,12,13,14,15", String.Join(",", board.GetIds()));
                EmguAssert.AreEqual("0,1,2,3,4,5", String.Join(",", defaultIds.GetIds()));
                MCvPoint3D32f[] chessboard = board.GetChessboardCorners();
                EmguAssert.AreEqual(6, chessboard.Length);
                EmguAssert.IsTrue(chessboard[4].Equals(new MCvPoint3D32f(160, 160, 0)));
                int[][] nearest = board.GetNearestMarkerIdx();
                int[][] nearestCorners = board.GetNearestMarkerCorners();
                EmguAssert.AreEqual(6, nearest.Length);
                EmguAssert.AreEqual(6, nearestCorners.Length);
                EmguAssert.AreEqual(2, nearest[0].Length);
                EmguAssert.AreEqual(2, nearestCorners[0].Length);

                using (VectorOfInt line = new VectorOfInt(new[] { 0, 1, 2 }))
                using (VectorOfInt triangle = new VectorOfInt(new[] { 0, 1, 5 }))
                using (VectorOfInt tooLarge = new VectorOfInt(new[] { 0, 1, 6 }))
                using (VectorOfInt negative = new VectorOfInt(new[] { -1, 1, 2 }))
                using (VectorOfInt empty = new VectorOfInt())
                {
                    EmguAssert.IsTrue(board.CheckCharucoCornersCollinear(line));
                    EmguAssert.IsTrue(!board.CheckCharucoCornersCollinear(triangle));
                    EmguAssert.IsTrue(board.CheckCharucoCornersCollinear(empty));
                    //OpenCV would read outside its list of corners
                    Assert.Throws<CvException>(() => board.CheckCharucoCornersCollinear(tooLarge));
                    Assert.Throws<CvException>(() => board.CheckCharucoCornersCollinear(negative));
                    Assert.Throws<CvException>(() => new CharucoBoard(4, 3, 80, 50, dict, line));
                }

                //The detector finds all the corners where the board was drawn
                using (CharucoParameters parameters = new CharucoParameters())
                using (CharucoDetector detector = new CharucoDetector(
                    board, parameters, DetectorParameters.GetDefault(), new RefineParameters(10.0f, 3.0f, true)))
                using (Mat image = new Mat())
                using (VectorOfPointF corners = new VectorOfPointF())
                using (VectorOfInt cornerIds = new VectorOfInt())
                using (VectorOfVectorOfPointF markerCorners = new VectorOfVectorOfPointF())
                using (VectorOfInt markerIds = new VectorOfInt())
                {
                    board.GenerateImage(new Size(360, 280), image, 20);
                    detector.DetectBoard(image, corners, cornerIds, markerCorners, markerIds);
                    EmguAssert.AreEqual("0,1,2,3,4,5", String.Join(",", cornerIds.ToArray()));
                    EmguAssert.AreEqual(6, markerIds.Size);
                    for (int i = 0; i < 6; i++)
                    {
                        EmguAssert.IsTrue(Math.Abs(corners[i].X - chessboard[i].X - 20) < 1.5);
                        EmguAssert.IsTrue(Math.Abs(corners[i].Y - chessboard[i].Y - 20) < 1.5);
                    }
                    detector.DetectBoard(image, corners, cornerIds);
                    EmguAssert.AreEqual(6, cornerIds.Size);
                }
            }

            //The pattern only differs for boards with an even number of rows
            using (Aruco.Dictionary dict = new Aruco.Dictionary(Aruco.Dictionary.PredefinedDictionaryName.Dict4X4_50))
            using (CharucoBoard board = new CharucoBoard(3, 4, 80, 50, dict))
            {
                EmguAssert.IsTrue(!board.LegacyPattern);
                MCvPoint3D32f before = board.GetObjPoints()[0][0];
                board.LegacyPattern = true;
                EmguAssert.IsTrue(board.LegacyPattern);
                EmguAssert.IsTrue(!before.Equals(board.GetObjPoints()[0][0]));
            }
        }

        [Test]
        public void TestCharucoDetectDiamonds()
        {
            using (Aruco.Dictionary dict = new Aruco.Dictionary(Aruco.Dictionary.PredefinedDictionaryName.Dict4X4_50))
            using (VectorOfInt ids = new VectorOfInt(new[] { 20, 21, 22, 23 }))
            using (CharucoBoard board = new CharucoBoard(3, 3, 80, 50, dict, ids))
            using (CharucoParameters parameters = new CharucoParameters())
            using (CharucoDetector detector = new CharucoDetector(
                board, parameters, DetectorParameters.GetDefault(), new RefineParameters(10.0f, 3.0f, true)))
            using (Mat image = new Mat())
            using (VectorOfVectorOfPointF diamonds = new VectorOfVectorOfPointF())
            using (Mat diamondIds = new Mat())
            using (VectorOfVectorOfPointF markerCorners = new VectorOfVectorOfPointF())
            using (VectorOfInt markerIds = new VectorOfInt())
            {
                board.GenerateImage(new Size(300, 300), image, 30);
                detector.DetectDiamonds(image, diamonds, diamondIds, markerCorners, markerIds);
                EmguAssert.AreEqual(1, diamonds.Size);
                EmguAssert.AreEqual(4, markerIds.Size);
                int[] found = new int[4];
                diamondIds.CopyTo(found);
                EmguAssert.AreEqual("20,21,22,23", String.Join(",", found));
                PointF corner = diamonds[0][0];
                EmguAssert.IsTrue(Math.Abs(corner.X - 110) < 1.5 && Math.Abs(corner.Y - 110) < 1.5);
                detector.DetectDiamonds(image, diamonds, diamondIds);
                EmguAssert.AreEqual(1, diamonds.Size);
            }
        }
    }
}
