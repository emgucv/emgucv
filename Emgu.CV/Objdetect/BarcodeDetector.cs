//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.       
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

namespace Emgu.CV
{
    /// <summary>
    /// Barcode detector
    /// </summary>
    public partial class BarcodeDetector : UnmanagedObject, IGraphicalCodeDetector
    {
        private IntPtr _graphicalCodeDetectorPtr;

        /// <summary>
        /// Pointer to the graphical code detector
        /// </summary>
        public IntPtr GraphicalCodeDetectorPtr
        {
            get { return _graphicalCodeDetectorPtr; }
        }

        /// <summary>
        /// Initialize the BarcodeDetector. Super resolution is disabled.
        /// </summary>
        public BarcodeDetector()
            : this(String.Empty)
        {
        }

        /// <summary>
        /// Initialize the BarcodeDetector with an ONNX Super Resolution model.
        /// </summary>
        /// <param name="superResolutionModelPath">Path to the ONNX super resolution model file. Leave empty to disable super resolution.</param>
        public BarcodeDetector(String superResolutionModelPath)
        {
            using (CvString csSrModelPath = new CvString(superResolutionModelPath))
                _ptr = ObjdetectInvoke.cveBarcodeDetectorCreate(
                    csSrModelPath,
                    ref _graphicalCodeDetectorPtr);
            CvInvoke.CheckError();
        }


        /// <summary>
        /// Get or set the sizes of the box filters of the detector, relative to the smaller side of the image. There can be 1 to 16 sizes, each between 0 and 1. The default is 0.01, 0.03, 0.06 and 0.08. Adjust the sizes if <see cref="DownsamplingThreshold"/> is changed.
        /// </summary>
        public float[] DetectorScales
        {
            get
            {
                using (VectorOfFloat sizes = new VectorOfFloat())
                {
                    ObjdetectInvoke.cveBarcodeDetectorGetDetectorScales(_ptr, sizes);
                    CvInvoke.CheckError();
                    return sizes.ToArray();
                }
            }
            set
            {
                using (VectorOfFloat sizes = new VectorOfFloat(value))
                    ObjdetectInvoke.cveBarcodeDetectorSetDetectorScales(_ptr, sizes);
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// Decode barcodes that were found before, and get their types.
        /// </summary>
        /// <param name="img">Grayscale or color (BGR) image containing the barcodes</param>
        /// <param name="points">The corners of the barcodes, four per barcode, as returned by DetectMulti</param>
        /// <param name="decodedInfo">The text of each barcode, or an empty string if it could not be decoded</param>
        /// <param name="decodedType">The type of each barcode, such as "EAN_13", "EAN_8" or "UPC_A", or an empty string if it could not be decoded</param>
        /// <returns>True if at least one barcode was decoded</returns>
        public bool DecodeWithType(IInputArray img, IInputArray points, out String[] decodedInfo, out String[] decodedType)
        {
            using (InputArray iaImg = img.GetInputArray())
            using (InputArray iaPoints = points.GetInputArray())
            using (VectorOfCvString info = new VectorOfCvString())
            using (VectorOfCvString type = new VectorOfCvString())
            {
                bool success = ObjdetectInvoke.cveBarcodeDetectorDecodeWithType(_ptr, iaImg, iaPoints, info, type);
                CvInvoke.CheckError();
                decodedInfo = ToStrings(info);
                decodedType = ToStrings(type);
                return success;
            }
        }

        private static String[] ToStrings(VectorOfCvString v)
        {
            String[] result = v.ToArray();
            for (int i = 0; i < result.Length; i++)
                result[i] = result[i] ?? String.Empty;
            return result;
        }

        /// <summary>
        /// Detect and decode barcodes, and get their types.
        /// </summary>
        /// <param name="img">Grayscale or color (BGR) image containing the barcodes</param>
        /// <returns>The barcodes. The result is empty if none could be decoded. If only some of them could be decoded, the text and type of the others are empty.</returns>
        public GraphicalCode[] DetectAndDecodeWithType(IInputArray img)
        {
            using (InputArray iaImg = img.GetInputArray())
            using (VectorOfCvString info = new VectorOfCvString())
            using (VectorOfCvString type = new VectorOfCvString())
            using (VectorOfPointF points = new VectorOfPointF())
            using (OutputArray oaPoints = points.GetOutputArray())
            {
                bool success = ObjdetectInvoke.cveBarcodeDetectorDetectAndDecodeWithType(_ptr, iaImg, info, type, oaPoints);
                CvInvoke.CheckError();
                if (!success)
                    return Array.Empty<GraphicalCode>();
                String[] decodedInfo = ToStrings(info);
                String[] decodedType = ToStrings(type);
                PointF[] corners = points.ToArray();
                GraphicalCode[] result = new GraphicalCode[decodedInfo.Length];
                for (int i = 0; i < result.Length; i++)
                {
                    PointF[] current = new PointF[4];
                    Array.Copy(corners, i * 4, current, 0, 4);
                    result[i] = new GraphicalCode
                    {
                        DecodedInfo = decodedInfo[i],
                        DecodedType = decodedType[i],
                        Points = current
                    };
                }
                return result;
            }
        }

        /// <summary>
        /// Release the unmanaged memory associated with this object
        /// </summary>
        protected override void DisposeObject()
        {
            if (_ptr != IntPtr.Zero)
            {
                ObjdetectInvoke.cveBarcodeDetectorRelease(ref _ptr);
            }
        }

        /*

        /// <summary>
        /// Barcode type
        /// </summary>
        public enum BarcodeType
        {
            /// <summary>
            /// None
            /// </summary>
            None,
            /// <summary>
            /// EAN-8
            /// </summary>
            EAN_8,
            /// <summary>
            /// EAN-13
            /// </summary>
            EAN_13,
            /// <summary>
            /// UPC-A
            /// </summary>
            UPC_A,
            /// <summary>
            /// UPC-E
            /// </summary>
            UPC_E,
            /// <summary>
            /// UPC-EAN-EXTENSION
            /// </summary>
            UPC_EAN_Extension
        };
        */
        
    }


    /// <summary>
    /// This class contains functions to call into object detect module
    /// </summary>
    public static partial class ObjdetectInvoke
    {

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveBarcodeDetectorCreate(
            IntPtr superResolutionModelPath,
            ref IntPtr graphicalCodeDetector);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveBarcodeDetectorRelease(ref IntPtr detector);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        internal static extern bool cveBarcodeDetectorDecodeWithType(
            IntPtr detector,
            IntPtr img,
            IntPtr points,
            IntPtr decodedInfo,
            IntPtr decodedType);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        internal static extern bool cveBarcodeDetectorDetectAndDecodeWithType(
            IntPtr detector,
            IntPtr img,
            IntPtr decodedInfo,
            IntPtr decodedType,
            IntPtr points);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveBarcodeDetectorGetDetectorScales(
            IntPtr detector,
            IntPtr sizes);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveBarcodeDetectorSetDetectorScales(
            IntPtr detector,
            IntPtr sizes);
    }

}