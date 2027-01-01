//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using Emgu.Util;

namespace Emgu.CV
{
    /// <summary>
    /// A QR code detector
    /// </summary>
    public partial class QRCodeDetector : UnmanagedObject, IGraphicalCodeDetector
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
        /// Create a new QR code detector
        /// </summary>
        public QRCodeDetector()
        {
            _ptr = ObjdetectInvoke.cveQRCodeDetectorCreate(ref _graphicalCodeDetectorPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Detect and decode a QR code on a curved surface. It usually can't decode a flat QR code, use DetectAndDecode for that.
        /// </summary>
        /// <param name="img">Grayscale or color (BGR) image containing a QR code</param>
        /// <param name="points">Optional output with the corners of the QR code, empty if none is found</param>
        /// <param name="straightQrcode">Optional output image with the rectified and binarized QR code</param>
        /// <returns>The text of the QR code, or an empty string if it is not found or can't be decoded</returns>
        public String DetectAndDecodeCurved(IInputArray img, IOutputArray points = null, IOutputArray straightQrcode = null)
        {
            using (InputArray iaImg = img.GetInputArray())
            using (OutputArray oaPoints = points == null ? OutputArray.GetEmpty() : points.GetOutputArray())
            using (OutputArray oaStraightQrcode = straightQrcode == null ? OutputArray.GetEmpty() : straightQrcode.GetOutputArray())
            using (CvString decodedInfo = new CvString())
            {
                ObjdetectInvoke.cveQRCodeDetectorDetectAndDecodeCurved(_ptr, iaImg, oaPoints, decodedInfo, oaStraightQrcode);
                CvInvoke.CheckError();
                return decodedInfo.ToString() ?? String.Empty;
            }
        }

        /// <summary>
        /// Release the unmanaged memory associated with this QRCodeDetector
        /// </summary>
        protected override void DisposeObject()
        {
            if (!IntPtr.Zero.Equals(_ptr))
                ObjdetectInvoke.cveQRCodeDetectorRelease(ref _ptr);
        }


        /// <summary>
        /// Decodes QR code on a curved surface in image once it's found by the detect() method.
        /// </summary>
        /// <param name="img">grayscale or color (BGR) image containing QR code.</param>
        /// <param name="points">Quadrangle vertices found by detect() method (or some other algorithm).</param>
        /// <param name="straightQrcode">The optional output image containing rectified and binarized QR code</param>
        /// <returns>UTF8-encoded output string or empty string if the code cannot be decoded.</returns>
        public String DecodeCurved(IInputArray img, IInputArray points, IOutputArray straightQrcode = null)
        {
            using (InputArray iaImage = img.GetInputArray())
            using (InputArray iaPoints = points.GetInputArray())
            using (OutputArray oaStraightQrcode = straightQrcode == null ? OutputArray.GetEmpty() : straightQrcode.GetOutputArray())
            using (CvString decodedInfo = new CvString())
            {
                ObjdetectInvoke.cveQRCodeDetectorDecodeCurved(_ptr, iaImage, iaPoints, decodedInfo, oaStraightQrcode);
                CvInvoke.CheckError();
                return decodedInfo.ToString();
            }
        }

        /// <summary>
        /// Returns a kind of encoding for the decoded info from the latest decode or detectAndDecode call.
        /// </summary>
        /// <param name="codeIdx">an index of the previously decoded QR code. When decode or detectAndDecode is used, valid value is zero. For decodeMulti or detectAndDecodeMulti use indices corresponding to the output order.</param>
        /// <returns>The kind of encoding for the decoded info from the latest decode or detectAndDecode call.</returns>
        public QRCodeEncoder.ECIEncodings GetEncoding(int codeIdx=0)
        {
            QRCodeEncoder.ECIEncodings result = ObjdetectInvoke.cveQRCodeDetectorGetEncoding(_ptr, codeIdx);
            CvInvoke.CheckError();
            return result;
        }
        
    }

    public static partial class ObjdetectInvoke
    {
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveQRCodeDetectorCreate(ref IntPtr graphicalCodeDetector);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveQRCodeDetectorRelease(ref IntPtr descriptor);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveQRCodeDetectorDecodeCurved(IntPtr detector, IntPtr img, IntPtr points, IntPtr decodedInfo, IntPtr straightQrcode);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern QRCodeEncoder.ECIEncodings cveQRCodeDetectorGetEncoding(IntPtr detector, int codeIdx);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveQRCodeDetectorDetectAndDecodeCurved(
            IntPtr detector,
            IntPtr img,
            IntPtr points,
            IntPtr decodedInfo,
            IntPtr straightQrcode);
    }

}