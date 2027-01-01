//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------

using System;
using System.Drawing;
using System.Runtime.InteropServices;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using Emgu.Util;

namespace Emgu.CV.XImgproc
{
    /// <summary>
    /// Find the transformation between two closed contours, using Fourier descriptors.
    /// The contours can start at different points.
    /// </summary>
    public partial class ContourFitting : SharedPtrObject
    {
        /// <summary>
        /// Create a contour fitting object
        /// </summary>
        /// <param name="ctrSize">The number of points that each contour is resampled to</param>
        /// <param name="fdSize">The number of Fourier descriptors to use. At most ctrSize / 2 - 1.</param>
        public ContourFitting(int ctrSize = 1024, int fdSize = 16)
        {
            _ptr = XImgprocInvoke.cveContourFittingCreate(ctrSize, fdSize, ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Find the transformation from one contour to another one
        /// </summary>
        /// <param name="src">The first contour, or its Fourier descriptors</param>
        /// <param name="dst">The second contour, or its Fourier descriptors</param>
        /// <param name="alphaPhiST">The transformation, for TransformFD. One row with the difference between the start points (as a part of the contour), the rotation in radians, the scale and the translation in x and y.</param>
        /// <param name="fdContour">If true, <paramref name="src"/> and <paramref name="dst"/> are Fourier descriptors with <see cref="CtrSize"/> elements, from FourierDescriptor</param>
        /// <returns>The distance between the contours after the transformation</returns>
        public double EstimateTransformation(IInputArray src, IInputArray dst, IOutputArray alphaPhiST, bool fdContour = false)
        {
            double distance;
            using (InputArray iaSrc = src.GetInputArray())
            using (InputArray iaDst = dst.GetInputArray())
            using (OutputArray oaAlphaPhiST = alphaPhiST.GetOutputArray())
                distance = XImgprocInvoke.cveContourFittingEstimateTransformation(_ptr, iaSrc, iaDst, oaAlphaPhiST, fdContour);
            CvInvoke.CheckError();
            return distance;
        }

        /// <summary>
        /// Release the unmanaged memory associated with this object
        /// </summary>
        protected override void DisposeObject()
        {
            if (_sharedPtr != IntPtr.Zero)
            {
                XImgprocInvoke.cveContourFittingRelease(ref _sharedPtr);
                _ptr = IntPtr.Zero;
            }
        }
    }

    /// <summary>
    /// Provide interfaces to the Open CV functions
    /// </summary>
    public static partial class XImgprocInvoke
    {
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveContourFittingCreate(int ctr, int fd, ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern double cveContourFittingEstimateTransformation(IntPtr contourFitting, IntPtr src, IntPtr dst, IntPtr alphaPhiST, [MarshalAs(CvInvoke.BoolMarshalType)] bool fdContour);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveContourFittingRelease(ref IntPtr sharedPtr);
    }
}
