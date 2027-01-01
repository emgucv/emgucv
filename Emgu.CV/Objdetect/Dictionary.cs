//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.       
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
    /// Dictionary/Set of markers. It contains the inner codification.
    /// </summary>
    public partial class Dictionary : UnmanagedObject
    {
        //private bool _predefined;
        private IntPtr _sharedPtr;

        /// <summary>
        /// Create a Dictionary using predefined values
        /// </summary>
        /// <param name="name">The name of the predefined dictionary</param>
        public Dictionary(PredefinedDictionaryName name)
        {
            //_predefined = true;
            _ptr = ArucoInvoke.cveArucoGetPredefinedDictionary(name, ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Generates a new marker dictionary.
        /// </summary>
        public Dictionary()
        {
            //_predefined = false;
            _ptr = ArucoInvoke.cveArucoDictionaryCreate(ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// The name of the predefined dictionary
        /// </summary>
        public enum PredefinedDictionaryName
        {
            /// <summary>
            /// Dict4X4_50
            /// </summary>
            Dict4X4_50 = 0,

            /// <summary>
            /// Dict4X4_100
            /// </summary>
            Dict4X4_100,

            /// <summary>
            /// Dict4X4_250
            /// </summary>
            Dict4X4_250,

            /// <summary>
            /// Dict4X4_1000
            /// </summary>
            Dict4X4_1000,

            /// <summary>
            /// Dict5X5_50
            /// </summary>
            Dict5X5_50,

            /// <summary>
            /// Dict5X5_100
            /// </summary>
            Dict5X5_100,

            /// <summary>
            /// Dict5X5_250
            /// </summary>
            Dict5X5_250,

            /// <summary>
            /// Dict5X5_1000
            /// </summary>
            Dict5X5_1000,

            /// <summary>
            /// Dict6X6_50
            /// </summary>
            Dict6X6_50,

            /// <summary>
            /// Dict6X6_100
            /// </summary>
            Dict6X6_100,

            /// <summary>
            /// Dict6X6_250
            /// </summary>
            Dict6X6_250,

            /// <summary>
            /// Dict6X6_1000
            /// </summary>
            Dict6X6_1000,

            /// <summary>
            /// Dict7X7_50
            /// </summary>
            Dict7X7_50,

            /// <summary>
            /// Dict7X7_100
            /// </summary>
            Dict7X7_100,

            /// <summary>
            /// Dict7X7_250
            /// </summary>
            Dict7X7_250,

            /// <summary>
            /// Dict7X7_1000
            /// </summary>
            Dict7X7_1000,

            /// <summary>
            /// standard ArUco Library Markers. 1024 markers, 5x5 bits, 0 minimum distance
            /// </summary>
            DictArucoOriginal,

            /// <summary>
            /// 4x4 bits, minimum hamming distance between any two codes = 5, 30 codes
            /// </summary>
            DictAprilTag16h5,

            /// <summary>
            /// 5x5 bits, minimum hamming distance between any two codes = 9, 35 codes
            /// </summary>
            DictAprilTag25h9,

            /// <summary>
            /// 6x6 bits, minimum hamming distance between any two codes = 10, 2320 codes
            /// </summary>
            DictAprilTag36h10,

            /// <summary>
            /// 6x6 bits, minimum hamming distance between any two codes = 11, 587 codes
            /// </summary>
            DictAprilTag36h11,

            /// <summary>
            /// 6x6 bits, minimum hamming distance between any two codes = 12, 250 codes
            /// </summary>
            DictArucoMip36h12,
        }

        /// <summary>
        /// Generate a canonical marker image.
        /// </summary>
        /// <param name="id">Identifier of the marker that will be returned. It has to be a valid id in the specified dictionary.</param>
        /// <param name="sizePixels">Size of the image in pixels</param>
        /// <param name="img">A marker image in its canonical form (i.e. ready to be printed)</param>
        /// <param name="borderBits">Width of the marker border.</param>
        public void GenerateImageMarker(int id, int sizePixels, IOutputArray img, int borderBits = 1)
        {
            using (OutputArray oaImg = img.GetOutputArray())
                ArucoInvoke.cveArucoDictionaryGenerateImageMarker(_ptr, id, sizePixels, oaImg, borderBits);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Create a dictionary from the bytes of its markers.
        /// </summary>
        /// <param name="bytesList">The markers, one per row, in the format of <see cref="GetBytesList"/>. It must be of type CV_8UC4 and have (markerSize * markerSize + 7) / 8 columns. The data is copied.</param>
        /// <param name="markerSize">The number of bits per dimension of the markers</param>
        /// <param name="maxCorrectionBits">The maximum number of bits that can be corrected</param>
        public Dictionary(IInputArray bytesList, int markerSize, int maxCorrectionBits = 0)
        {
            using (InputArray iaBytesList = bytesList.GetInputArray())
                _ptr = ArucoInvoke.cveArucoDictionaryCreateFromBytes(iaBytesList, markerSize, maxCorrectionBits, ref _sharedPtr);
            CvInvoke.CheckError();
        }

        internal Dictionary(IntPtr ptr, IntPtr sharedPtr)
        {
            _ptr = ptr;
            _sharedPtr = sharedPtr;
        }

        /// <summary>
        /// Generate a new dictionary, or extend an existing one. This can be slow for large dictionaries.
        /// </summary>
        /// <param name="nMarkers">The number of markers in the new dictionary</param>
        /// <param name="markerSize">The number of bits per dimension of the markers. It must match <paramref name="baseDictionary"/> if that is given.</param>
        /// <param name="baseDictionary">Optional dictionary whose markers are included at the beginning. It is not changed. If it has more markers than requested, only the first ones are used.</param>
        /// <param name="randomSeed">The seed of the random number generator</param>
        /// <returns>The new dictionary</returns>
        public static Dictionary Extend(int nMarkers, int markerSize, Dictionary baseDictionary = null, int randomSeed = 0)
        {
            IntPtr sharedPtr = IntPtr.Zero;
            IntPtr ptr = ArucoInvoke.cveArucoExtendDictionary(
                nMarkers,
                markerSize,
                baseDictionary == null ? IntPtr.Zero : baseDictionary.Ptr,
                randomSeed,
                ref sharedPtr);
            CvInvoke.CheckError();
            return new Dictionary(ptr, sharedPtr);
        }

        /// <summary>
        /// Get the bytes of the markers. Each row is a marker, and the four rotations of the marker are stored one after another in the row.
        /// </summary>
        /// <param name="bytesList">The output array, of type CV_8UC4</param>
        public void GetBytesList(IOutputArray bytesList)
        {
            using (OutputArray oaBytesList = bytesList.GetOutputArray())
                ArucoInvoke.cveArucoDictionaryGetBytesList(_ptr, oaBytesList);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Find the marker that matches a matrix of bits.
        /// </summary>
        /// <param name="onlyBits">The bits of the marker without the border, as an array of MarkerSize x MarkerSize. Any value above 0 is a white bit.</param>
        /// <param name="idx">The id of the marker, or -1 if no marker matches</param>
        /// <param name="rotation">The rotation of the marker (0 to 3), or -1 if no marker matches</param>
        /// <param name="maxCorrectionRate">The share of <see cref="MaxCorrectionBits"/> that may be corrected, between 0 and 1</param>
        /// <returns>True if a marker matches</returns>
        public bool Identify(IInputArray onlyBits, out int idx, out int rotation, double maxCorrectionRate)
        {
            idx = -1;
            rotation = -1;
            bool found;
            using (InputArray iaOnlyBits = onlyBits.GetInputArray())
                found = ArucoInvoke.cveArucoDictionaryIdentify(_ptr, iaOnlyBits, ref idx, ref rotation, maxCorrectionRate);
            CvInvoke.CheckError();
            return found;
        }

        /// <summary>
        /// Find the marker that matches a matrix with the share of white pixels in each cell.
        /// </summary>
        /// <param name="onlyCellPixelRatio">The share of white pixels (0 to 1) in each cell of the marker without the border, as a 32-bit floating point array of MarkerSize x MarkerSize</param>
        /// <param name="idx">The id of the marker, or -1 if no marker matches</param>
        /// <param name="rotation">The rotation of the marker (0 to 3), or -1 if no marker matches</param>
        /// <param name="maxCorrectionRate">The share of <see cref="MaxCorrectionBits"/> that may be corrected, between 0 and 1</param>
        /// <param name="validBitIdThreshold">How far the share of white pixels may be from 0 or 1 for the cell to count as a valid bit. See <see cref="DetectorParameters.ValidBitIdThreshold"/>.</param>
        /// <returns>True if a marker matches</returns>
        public bool Identify(IInputArray onlyCellPixelRatio, out int idx, out int rotation, double maxCorrectionRate, float validBitIdThreshold)
        {
            idx = -1;
            rotation = -1;
            bool found;
            using (InputArray iaOnlyCellPixelRatio = onlyCellPixelRatio.GetInputArray())
                found = ArucoInvoke.cveArucoDictionaryIdentifyCellPixelRatio(
                    _ptr, iaOnlyCellPixelRatio, ref idx, ref rotation, maxCorrectionRate, validBitIdThreshold);
            CvInvoke.CheckError();
            return found;
        }

        /// <summary>
        /// Get the Hamming distance between a matrix of bits and a marker.
        /// </summary>
        /// <param name="bits">The bits of the marker without the border, as an 8-bit array of MarkerSize x MarkerSize. Any value above 0 is a white bit.</param>
        /// <param name="id">The id of the marker</param>
        /// <param name="allRotations">If true, the smallest distance of the four rotations of the marker is returned</param>
        /// <returns>The number of bits that differ</returns>
        public int GetDistanceToId(IInputArray bits, int id, bool allRotations = true)
        {
            int distance;
            using (InputArray iaBits = bits.GetInputArray())
                distance = ArucoInvoke.cveArucoDictionaryGetDistanceToId(_ptr, iaBits, id, allRotations);
            CvInvoke.CheckError();
            return distance;
        }

        /// <summary>
        /// Get the Hamming distance between a marker and a matrix with the share of white pixels in each cell.
        /// </summary>
        /// <param name="onlyCellPixelRatio">The share of white pixels (0 to 1) in each cell of the marker without the border, as a 32-bit floating point array of MarkerSize x MarkerSize</param>
        /// <param name="id">The id of the marker</param>
        /// <param name="allRotations">If true, the smallest distance of the four rotations of the marker is returned</param>
        /// <param name="validBitIdThreshold">How far the share of white pixels may be from 0 or 1 for the cell to count as a valid bit. See <see cref="DetectorParameters.ValidBitIdThreshold"/>.</param>
        /// <returns>The number of bits that differ</returns>
        public int GetDistanceToId(IInputArray onlyCellPixelRatio, int id, bool allRotations, float validBitIdThreshold)
        {
            int distance;
            using (InputArray iaOnlyCellPixelRatio = onlyCellPixelRatio.GetInputArray())
                distance = ArucoInvoke.cveArucoDictionaryGetDistanceToIdCellPixelRatio(
                    _ptr, iaOnlyCellPixelRatio, id, allRotations, validBitIdThreshold);
            CvInvoke.CheckError();
            return distance;
        }

        /// <summary>
        /// Get the bits of a marker.
        /// </summary>
        /// <param name="markerId">The id of the marker</param>
        /// <param name="bits">The output array of MarkerSize x MarkerSize, of type 32-bit floating point with the values 0 and 1</param>
        /// <param name="rotationId">The rotation of the marker, from 0 to 3</param>
        public void GetMarkerBits(int markerId, IOutputArray bits, int rotationId = 0)
        {
            using (OutputArray oaBits = bits.GetOutputArray())
                ArucoInvoke.cveArucoDictionaryGetMarkerBits(_ptr, markerId, rotationId, oaBits);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Convert the bits of a marker to the list of bytes of its four rotations.
        /// </summary>
        /// <param name="bits">A square 8-bit array. Any value above 0 is a white bit.</param>
        /// <param name="byteList">The output array with one row, in the format of <see cref="GetBytesList"/></param>
        public static void GetByteListFromBits(IInputArray bits, IOutputArray byteList)
        {
            using (InputArray iaBits = bits.GetInputArray())
            using (OutputArray oaByteList = byteList.GetOutputArray())
                ArucoInvoke.cveArucoDictionaryGetByteListFromBits(iaBits, oaByteList);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Convert the list of bytes of a marker to its bits.
        /// </summary>
        /// <param name="byteList">One row in the format of <see cref="GetBytesList"/></param>
        /// <param name="markerSize">The number of bits per dimension of the marker</param>
        /// <param name="bits">The output array of markerSize x markerSize, of type 8-bit unsigned with the values 0 and 1</param>
        /// <param name="rotationId">The rotation of the marker, from 0 to 3</param>
        public static void GetBitsFromByteList(IInputArray byteList, int markerSize, IOutputArray bits, int rotationId = 0)
        {
            using (InputArray iaByteList = byteList.GetInputArray())
            using (OutputArray oaBits = bits.GetOutputArray())
                ArucoInvoke.cveArucoDictionaryGetBitsFromByteList(iaByteList, markerSize, rotationId, oaBits);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Replace this dictionary with the one stored in a file node.
        /// </summary>
        /// <param name="node">The file node</param>
        /// <returns>True if the node contains a dictionary. This dictionary is not changed otherwise.</returns>
        public bool Read(FileNode node)
        {
            bool success = ArucoInvoke.cveArucoDictionaryRead(_ptr, node);
            CvInvoke.CheckError();
            return success;
        }

        /// <summary>
        /// Write this dictionary to a file storage.
        /// </summary>
        /// <param name="fs">The file storage</param>
        /// <param name="name">Optional name of the node. The values are written directly to the current node if it is not given.</param>
        public void Write(FileStorage fs, String name = null)
        {
            using (CvString csName = new CvString(name))
                ArucoInvoke.cveArucoDictionaryWrite(_ptr, fs, csName);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Release the unmanaged resource
        /// </summary>
        protected override void DisposeObject()
        {
            if (_ptr != IntPtr.Zero)
                ArucoInvoke.cveArucoDictionaryRelease(ref _ptr, ref _sharedPtr);
        }
    }

    public static partial class ArucoInvoke
    {
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveArucoGetPredefinedDictionary(Dictionary.PredefinedDictionaryName name, ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveArucoDictionaryCreate(ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveArucoDictionaryRelease(ref IntPtr dict, ref IntPtr sharedPtr);


        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveArucoDictionaryGenerateImageMarker(IntPtr dict, int id, int sizePixels, IntPtr img, int borderBits);
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveArucoDictionaryCreateFromBytes(
            IntPtr bytesList,
            int markerSize,
            int maxCorrectionBits,
            ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveArucoExtendDictionary(
            int nMarkers,
            int markerSize,
            IntPtr baseDictionary,
            int randomSeed,
            ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveArucoDictionaryGetBytesList(
            IntPtr dict,
            IntPtr bytesList);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        internal static extern bool cveArucoDictionaryIdentify(
            IntPtr dict,
            IntPtr onlyBits,
            ref int idx,
            ref int rotation,
            double maxCorrectionRate);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        internal static extern bool cveArucoDictionaryIdentifyCellPixelRatio(
            IntPtr dict,
            IntPtr onlyCellPixelRatio,
            ref int idx,
            ref int rotation,
            double maxCorrectionRate,
            float validBitIdThreshold);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveArucoDictionaryGetDistanceToId(
            IntPtr dict,
            IntPtr bits,
            int id,
            [MarshalAs(CvInvoke.BoolMarshalType)] bool allRotations);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveArucoDictionaryGetDistanceToIdCellPixelRatio(
            IntPtr dict,
            IntPtr onlyCellPixelRatio,
            int id,
            [MarshalAs(CvInvoke.BoolMarshalType)] bool allRotations,
            float validBitIdThreshold);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveArucoDictionaryGetMarkerBits(
            IntPtr dict,
            int markerId,
            int rotationId,
            IntPtr bits);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveArucoDictionaryGetByteListFromBits(
            IntPtr bits,
            IntPtr byteList);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveArucoDictionaryGetBitsFromByteList(
            IntPtr byteList,
            int markerSize,
            int rotationId,
            IntPtr bits);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        internal static extern bool cveArucoDictionaryRead(
            IntPtr dict,
            IntPtr node);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveArucoDictionaryWrite(
            IntPtr dict,
            IntPtr fs,
            IntPtr name);
    }
}