//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------

using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using Emgu.CV;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using Emgu.Util;
using System.Drawing;
using System.Runtime.InteropServices.ComTypes;

namespace Emgu.CV.Aruco
{
    /// <summary>
    /// Represents a detector for ArUco markers, providing functionality to detect and refine marker positions.
    /// </summary>
    /// <remarks>
    /// The <see cref="ArucoDetector"/> class is built upon the OpenCV ArUco module and allows for the detection
    /// of ArUco markers in images. It utilizes a dictionary of marker patterns, detection parameters, and optional
    /// refinement parameters to enhance detection accuracy.
    /// </remarks>
    public class ArucoDetector : UnmanagedObject, IAlgorithm
    {
        
        private IntPtr _algorithmPtr;

        /// <summary>
        /// Pointer to the graphical code detector
        /// </summary>
        public IntPtr AlgorithmPtr
        {
            get { return _algorithmPtr; }
        }

        /// <summary>
        /// Basic ArucoDetector constructor.
        /// </summary>
        /// <param name="dictionary">Indicates the type of markers that will be searched</param>
        /// <param name="detectorParams">Marker detection parameters</param>
        /// <param name="refineParams">Marker refine detection parameters</param>
        public ArucoDetector(
            Dictionary dictionary,
            DetectorParameters detectorParams,
            RefineParameters refineParams)
        {
            _ptr = ObjdetectInvoke.cveArucoDetectorCreate(
                dictionary,
                ref detectorParams,
                ref refineParams,
                ref _algorithmPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Performs marker detection in the input image. Only markers included in the specific dictionary are searched. For each detected marker, it returns the 2D position of its corner in the image and its corresponding identifier. Note that this function does not perform pose estimation.
        /// </summary>
        /// <param name="image">input image</param>
        /// <param name="corners">Vector of detected marker corners. For each marker, its four corners are provided, (e.g VectorOfVectorOfPointF ). For N detected markers, the dimensions of this array is Nx4. The order of the corners is clockwise.</param>
        /// <param name="ids">vector of identifiers of the detected markers. The identifier is of type int (e.g. VectorOfInt). For N detected markers, the size of ids is also N. The identifiers have the same order than the markers in the imgPoints array.</param>
        /// <param name="rejectedImgPoints">contains the imgPoints of those squares whose inner code has not a correct codification. Useful for debugging purposes.</param>
        public void DetectMarkers(
           IInputArray image,
           IOutputArrayOfArrays corners,
           IOutputArray ids,
           IOutputArrayOfArrays rejectedImgPoints = null)
        {
            using (InputArray iaImage = image.GetInputArray())
            using (OutputArray oaCorners = corners.GetOutputArray())
            using (OutputArray oaIds = ids.GetOutputArray())
            using (OutputArray oaRejectedImgPoints = rejectedImgPoints != null ? rejectedImgPoints.GetOutputArray() : OutputArray.GetEmpty())
            {
                ObjdetectInvoke.cveArucoDetectorDetectMarkers(
                    _ptr,
                    iaImage,
                    oaCorners,
                    oaIds,
                    oaRejectedImgPoints);
            }
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Refine not detected markers based on the already detected and the board layout.
        /// </summary>
        /// <param name="image">Input image</param>
        /// <param name="board">Layout of markers in the board.</param>
        /// <param name="detectedCorners">Vector of already detected marker corners.</param>
        /// <param name="detectedIds">Vector of already detected marker identifiers.</param>
        /// <param name="rejectedCorners">Vector of rejected candidates during the marker detection process</param>
        /// <param name="cameraMatrix">Optional input 3x3 floating-point camera matrix </param>
        /// <param name="distCoeffs">Optional vector of distortion coefficients (k1,k2,p1,p2[,k3[,k4,k5,k6],[s1,s2,s3,s4]]) of 4, 5, 8 or 12 elements</param>
        /// <param name="recoveredIdxs">Optional array to returns the indexes of the recovered candidates in the original rejectedCorners array.</param>
        public void RefineDetectedMarkers(
           IInputArray image,
           IBoard board,
           IInputOutputArray detectedCorners,
           IInputOutputArray detectedIds,
           IInputOutputArray rejectedCorners,
           IInputArray cameraMatrix,
           IInputArray distCoeffs,
           IOutputArray recoveredIdxs)
        {
            using (InputArray iaImage = image.GetInputArray())
            using (InputOutputArray ioaDetectedCorners = detectedCorners.GetInputOutputArray())
            using (InputOutputArray ioaDetectedIds = detectedIds.GetInputOutputArray())
            using (InputOutputArray ioaRejectedCorners = rejectedCorners.GetInputOutputArray())
            using (InputArray iaCameraMatrix = cameraMatrix == null ? InputArray.GetEmpty() : cameraMatrix.GetInputArray())
            using (InputArray iaDistCoeffs = distCoeffs == null ? InputArray.GetEmpty() : distCoeffs.GetInputArray())
            using (
               OutputArray oaRecovervedIdx = recoveredIdxs == null
                  ? OutputArray.GetEmpty()
                  : recoveredIdxs.GetOutputArray())
            {
                ObjdetectInvoke.cveArucoDetectorRefineDetectedMarkers(
                    _ptr,
                    iaImage,
                    board.BoardPtr,
                    ioaDetectedCorners,
                    ioaDetectedIds,
                    ioaRejectedCorners,
                   iaCameraMatrix,
                    iaDistCoeffs,
                    oaRecovervedIdx);
            }
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Create an ArucoDetector that looks for the markers of several dictionaries. Only <see cref="DetectMarkersMultiDict"/> uses all the dictionaries, the other functions use the first one.
        /// </summary>
        /// <param name="dictionaries">The dictionaries to search. There must be at least one.</param>
        /// <param name="detectorParams">Marker detection parameters</param>
        /// <param name="refineParams">Marker refine detection parameters</param>
        public ArucoDetector(
            Dictionary[] dictionaries,
            DetectorParameters detectorParams,
            RefineParameters refineParams)
        {
            IntPtr[] ptrs = GetPointers(dictionaries);
            GCHandle handle = GCHandle.Alloc(ptrs, GCHandleType.Pinned);
            try
            {
                _ptr = ObjdetectInvoke.cveArucoDetectorCreateMultiDict(
                    handle.AddrOfPinnedObject(),
                    ptrs.Length,
                    ref detectorParams,
                    ref refineParams,
                    ref _algorithmPtr);
            }
            finally
            {
                handle.Free();
            }
            CvInvoke.CheckError();
            GC.KeepAlive(dictionaries);
        }

        private static IntPtr[] GetPointers(Dictionary[] dictionaries)
        {
            if (dictionaries == null)
                throw new ArgumentNullException(nameof(dictionaries));
            IntPtr[] ptrs = new IntPtr[dictionaries.Length];
            for (int i = 0; i < ptrs.Length; i++)
                ptrs[i] = dictionaries[i];
            return ptrs;
        }

        /// <summary>
        /// Detect the markers of the first dictionary, and report how confident each detection is.
        /// </summary>
        /// <param name="image">The input image</param>
        /// <param name="corners">The corners of the detected markers, four per marker in clockwise order (e.g. VectorOfVectorOfPointF)</param>
        /// <param name="ids">The ids of the detected markers (e.g. VectorOfInt), in the same order as the corners</param>
        /// <param name="markersConfidence">The confidence of each detected marker, between 0 and 1 (e.g. VectorOfFloat), in the same order as the corners</param>
        /// <param name="rejectedImgPoints">Optional output with the corners of the squares whose inner code is not a valid marker</param>
        public void DetectMarkersWithConfidence(
            IInputArray image,
            IOutputArrayOfArrays corners,
            IOutputArray ids,
            IOutputArray markersConfidence,
            IOutputArrayOfArrays rejectedImgPoints = null)
        {
            using (InputArray iaImage = image.GetInputArray())
            using (OutputArray oaCorners = corners.GetOutputArray())
            using (OutputArray oaIds = ids.GetOutputArray())
            using (OutputArray oaMarkersConfidence = markersConfidence.GetOutputArray())
            using (OutputArray oaRejectedImgPoints = rejectedImgPoints == null ? OutputArray.GetEmpty() : rejectedImgPoints.GetOutputArray())
            {
                ObjdetectInvoke.cveArucoDetectorDetectMarkersWithConfidence(
                    _ptr,
                    iaImage,
                    oaCorners,
                    oaIds,
                    oaMarkersConfidence,
                    oaRejectedImgPoints);
            }
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Detect the markers of all the dictionaries. A marker that is in several dictionaries is reported once for each of them.
        /// </summary>
        /// <param name="image">The input image</param>
        /// <param name="corners">The corners of the detected markers, four per marker in clockwise order (e.g. VectorOfVectorOfPointF)</param>
        /// <param name="ids">The ids of the detected markers (e.g. VectorOfInt), in the same order as the corners</param>
        /// <param name="rejectedImgPoints">Optional output with the corners of the squares whose inner code is not a valid marker</param>
        /// <param name="dictIndices">Optional output with the index of the dictionary of each detected marker (e.g. VectorOfInt), in the same order as the corners. See <see cref="GetDictionaries"/>.</param>
        public void DetectMarkersMultiDict(
            IInputArray image,
            IOutputArrayOfArrays corners,
            IOutputArray ids,
            IOutputArrayOfArrays rejectedImgPoints = null,
            IOutputArray dictIndices = null)
        {
            using (InputArray iaImage = image.GetInputArray())
            using (OutputArray oaCorners = corners.GetOutputArray())
            using (OutputArray oaIds = ids.GetOutputArray())
            using (OutputArray oaRejectedImgPoints = rejectedImgPoints == null ? OutputArray.GetEmpty() : rejectedImgPoints.GetOutputArray())
            using (OutputArray oaDictIndices = dictIndices == null ? OutputArray.GetEmpty() : dictIndices.GetOutputArray())
            {
                ObjdetectInvoke.cveArucoDetectorDetectMarkersMultiDict(
                    _ptr,
                    iaImage,
                    oaCorners,
                    oaIds,
                    oaRejectedImgPoints,
                    oaDictIndices);
            }
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Get the first dictionary.
        /// </summary>
        /// <returns>A copy of the dictionary. The caller should dispose it.</returns>
        public Dictionary GetDictionary()
        {
            return GetDictionary(0);
        }

        private Dictionary GetDictionary(int index)
        {
            IntPtr sharedPtr = IntPtr.Zero;
            IntPtr ptr = ObjdetectInvoke.cveArucoDetectorGetDictionary(_ptr, index, ref sharedPtr);
            CvInvoke.CheckError();
            return new Dictionary(ptr, sharedPtr);
        }

        /// <summary>
        /// Replace the first dictionary.
        /// </summary>
        /// <param name="dictionary">The new dictionary</param>
        public void SetDictionary(Dictionary dictionary)
        {
            ObjdetectInvoke.cveArucoDetectorSetDictionary(_ptr, dictionary);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Get all the dictionaries.
        /// </summary>
        /// <returns>Copies of the dictionaries. The caller should dispose them.</returns>
        public Dictionary[] GetDictionaries()
        {
            int count = ObjdetectInvoke.cveArucoDetectorGetDictionaryCount(_ptr);
            CvInvoke.CheckError();
            Dictionary[] dictionaries = new Dictionary[count];
            for (int i = 0; i < count; i++)
                dictionaries[i] = GetDictionary(i);
            return dictionaries;
        }

        /// <summary>
        /// Replace all the dictionaries.
        /// </summary>
        /// <param name="dictionaries">The new dictionaries. There must be at least one.</param>
        public void SetDictionaries(Dictionary[] dictionaries)
        {
            IntPtr[] ptrs = GetPointers(dictionaries);
            GCHandle handle = GCHandle.Alloc(ptrs, GCHandleType.Pinned);
            try
            {
                ObjdetectInvoke.cveArucoDetectorSetDictionaries(_ptr, handle.AddrOfPinnedObject(), ptrs.Length);
            }
            finally
            {
                handle.Free();
            }
            CvInvoke.CheckError();
            GC.KeepAlive(dictionaries);
        }

        /// <summary>
        /// Get or set the marker detection parameters. This is a copy, so assign the whole structure to change a value.
        /// </summary>
        public DetectorParameters DetectorParameters
        {
            get
            {
                DetectorParameters parameters = new DetectorParameters();
                ObjdetectInvoke.cveArucoDetectorGetDetectorParameters(_ptr, ref parameters);
                CvInvoke.CheckError();
                return parameters;
            }
            set
            {
                ObjdetectInvoke.cveArucoDetectorSetDetectorParameters(_ptr, ref value);
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// Get or set the marker refine detection parameters. This is a copy, so assign the whole structure to change a value.
        /// </summary>
        public RefineParameters RefineParameters
        {
            get
            {
                RefineParameters parameters = new RefineParameters();
                ObjdetectInvoke.cveArucoDetectorGetRefineParameters(_ptr, ref parameters);
                CvInvoke.CheckError();
                return parameters;
            }
            set
            {
                ObjdetectInvoke.cveArucoDetectorSetRefineParameters(_ptr, ref value);
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// Release the unmanaged memory associated with this object
        /// </summary>
        protected override void DisposeObject()
        {
            if (_ptr != IntPtr.Zero)
            {
                ObjdetectInvoke.cveArucoDetectorRelease(ref _ptr);
            }
        }
    }


    /// <summary>
    /// This class contains functions to call into object detect module
    /// </summary>
    public static partial class ObjdetectInvoke
    {
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveArucoDetectorCreate(
            IntPtr dictionary,
            ref DetectorParameters detectorParams,
            ref RefineParameters refineParams,
            ref IntPtr algorithm);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveArucoDetectorRelease(ref IntPtr detector);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveArucoDetectorDetectMarkers(
            IntPtr detector,
            IntPtr image,
            IntPtr corners,
            IntPtr ids,
            IntPtr rejectedImgPoints);


        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveArucoDetectorRefineDetectedMarkers(
            IntPtr detector,
            IntPtr image, 
            IntPtr board, 
            IntPtr detectedCorners,
            IntPtr detectedIds, 
            IntPtr rejectedCorners,
            IntPtr cameraMatrix, 
            IntPtr distCoeffs,
            IntPtr recoveredIdxs);
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveArucoDetectorCreateMultiDict(
            IntPtr dictionaries,
            int count,
            ref DetectorParameters detectorParams,
            ref RefineParameters refineParams,
            ref IntPtr algorithm);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveArucoDetectorDetectMarkersWithConfidence(
            IntPtr detector,
            IntPtr image,
            IntPtr corners,
            IntPtr ids,
            IntPtr markersConfidence,
            IntPtr rejectedImgPoints);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveArucoDetectorDetectMarkersMultiDict(
            IntPtr detector,
            IntPtr image,
            IntPtr corners,
            IntPtr ids,
            IntPtr rejectedImgPoints,
            IntPtr dictIndices);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveArucoDetectorGetDictionaryCount(
            IntPtr detector);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveArucoDetectorGetDictionary(
            IntPtr detector,
            int index,
            ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveArucoDetectorSetDictionary(
            IntPtr detector,
            IntPtr dictionary);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveArucoDetectorSetDictionaries(
            IntPtr detector,
            IntPtr dictionaries,
            int count);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveArucoDetectorGetDetectorParameters(
            IntPtr detector,
            ref DetectorParameters parameters);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveArucoDetectorSetDetectorParameters(
            IntPtr detector,
            ref DetectorParameters parameters);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveArucoDetectorGetRefineParameters(
            IntPtr detector,
            ref RefineParameters parameters);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveArucoDetectorSetRefineParameters(
            IntPtr detector,
            ref RefineParameters parameters);
    }

}