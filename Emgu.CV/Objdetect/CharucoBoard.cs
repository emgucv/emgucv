//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;
using Emgu.CV.Structure;
using Emgu.CV.Text;
using Emgu.CV.Util;
using Emgu.Util;
using System.Diagnostics;
using System.Drawing;

namespace Emgu.CV.Aruco
{
    /// <summary>
    /// A ChArUco board is a planar board where the markers are placed
    /// inside the white squares of a chessboard.The benefits of ChArUco boards is that they provide
    /// both, ArUco markers versatility and chessboard corner precision, which is important for
    /// calibration and pose estimation.
    /// </summary>
    public partial class CharucoBoard : UnmanagedObject, IBoard
    {
        private IntPtr _boardPtr;
        private IntPtr _sharedPtr;

        /// <summary>
        /// ChArUco board
        /// </summary>
        /// <param name="squaresX">number of chessboard squares in X direction</param>
        /// <param name="squaresY">number of chessboard squares in Y direction</param>
        /// <param name="squareLength">chessboard square side length (normally in meters)</param>
        /// <param name="markerLength">marker side length (same unit than squareLength)</param>
        /// <param name="dictionary">dictionary of markers indicating the type of markers.</param>
        public CharucoBoard(
           int squaresX, int squaresY,
           float squareLength, float markerLength,
           Dictionary dictionary)
        {
            _ptr = ArucoInvoke.cveCharucoBoardCreate(squaresX, squaresY, squareLength, markerLength, dictionary, ref _boardPtr, ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Create a ChArUco board that uses specific markers.
        /// </summary>
        /// <param name="squaresX">Number of chessboard squares in X direction</param>
        /// <param name="squaresY">Number of chessboard squares in Y direction</param>
        /// <param name="squareLength">Chessboard square side length (normally in meters)</param>
        /// <param name="markerLength">Marker side length (same unit as squareLength)</param>
        /// <param name="dictionary">Dictionary of markers indicating the type of markers</param>
        /// <param name="ids">The ids of the markers in the dictionary to use on the board (e.g. VectorOfInt). The number of ids must match the number of white squares.</param>
        public CharucoBoard(
           int squaresX, int squaresY,
           float squareLength, float markerLength,
           Dictionary dictionary,
           IInputArray ids)
        {
            using (InputArray iaIds = ids == null ? InputArray.GetEmpty() : ids.GetInputArray())
                _ptr = ArucoInvoke.cveCharucoBoardCreateWithIds(
                    squaresX, squaresY, squareLength, markerLength, dictionary, iaIds, ref _boardPtr, ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Get the positions of the inner corners of the chessboard.
        /// </summary>
        /// <returns>The corners, in the coordinate system of the board</returns>
        public MCvPoint3D32f[] GetChessboardCorners()
        {
            using (VectorOfPoint3D32F v = new VectorOfPoint3D32F())
            {
                ArucoInvoke.cveCharucoBoardGetChessboardCorners(_ptr, v);
                CvInvoke.CheckError();
                return v.ToArray();
            }
        }

        /// <summary>
        /// Get the nearest markers of each chessboard corner.
        /// </summary>
        /// <returns>For each chessboard corner, the indices of the nearest markers in the list of marker ids of the board</returns>
        public int[][] GetNearestMarkerIdx()
        {
            using (VectorOfVectorOfInt v = new VectorOfVectorOfInt())
            {
                ArucoInvoke.cveCharucoBoardGetNearestMarkerIdx(_ptr, v);
                CvInvoke.CheckError();
                return v.ToArrayOfArray();
            }
        }

        /// <summary>
        /// Get the nearest marker corner of each of the nearest markers of each chessboard corner.
        /// </summary>
        /// <returns>For each chessboard corner, the index (0 to 3) of the nearest corner of each marker of <see cref="GetNearestMarkerIdx"/></returns>
        public int[][] GetNearestMarkerCorners()
        {
            using (VectorOfVectorOfInt v = new VectorOfVectorOfInt())
            {
                ArucoInvoke.cveCharucoBoardGetNearestMarkerCorners(_ptr, v);
                CvInvoke.CheckError();
                return v.ToArrayOfArray();
            }
        }

        /// <summary>
        /// Check whether chessboard corners are on a straight line. Such corners can't be used for calibration or pose estimation.
        /// </summary>
        /// <param name="charucoIds">The ids of the corners (e.g. VectorOfInt)</param>
        /// <returns>True if all the corners are on a straight line, or if there are fewer than three corners</returns>
        public bool CheckCharucoCornersCollinear(IInputArray charucoIds)
        {
            bool result;
            using (InputArray iaCharucoIds = charucoIds.GetInputArray())
                result = ArucoInvoke.cveCharucoBoardCheckCharucoCornersCollinear(_ptr, iaCharucoIds);
            CvInvoke.CheckError();
            return result;
        }

        /// <summary>
        /// Release the unmanaged resource associated with this ChArUco board
        /// </summary>
        protected override void DisposeObject()
        {
            if (_ptr != IntPtr.Zero)
                ArucoInvoke.cveCharucoBoardRelease(ref _ptr, ref _sharedPtr);

            _boardPtr = IntPtr.Zero;
        }

        /// <summary>
        /// Pointer to native IBoard
        /// </summary>
        public IntPtr BoardPtr { get { return _boardPtr; } }
    }

    public static partial class ArucoInvoke
    {

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveCharucoBoardCreate(
           int squaresX, int squaresY, float squareLength, float markerLength,
           IntPtr dictionary, ref IntPtr boardPtr, ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveCharucoBoardRelease(ref IntPtr charucoBoard, ref IntPtr sharedPtr);
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveCharucoBoardCreateWithIds(
            int squaresX,
            int squaresY,
            float squareLength,
            float markerLength,
            IntPtr dictionary,
            IntPtr ids,
            ref IntPtr boardPtr,
            ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveCharucoBoardGetChessboardCorners(
            IntPtr board,
            IntPtr corners);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveCharucoBoardGetNearestMarkerIdx(
            IntPtr board,
            IntPtr markerIdx);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveCharucoBoardGetNearestMarkerCorners(
            IntPtr board,
            IntPtr markerCorners);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        internal static extern bool cveCharucoBoardCheckCharucoCornersCollinear(
            IntPtr board,
            IntPtr charucoIds);
    }
}