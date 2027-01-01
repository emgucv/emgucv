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
    /// Adaptive manifold filter. Use this instead of XImgprocInvoke.AmFilter to change all the parameters.
    /// </summary>
    public partial class AdaptiveManifoldFilter : SharedPtrObject
    {
        /// <summary>
        /// Create an adaptive manifold filter
        /// </summary>
        /// <param name="sigmaS">The spatial standard deviation, at least 1</param>
        /// <param name="sigmaR">The color space standard deviation. It must be greater than 0 and at most 1.</param>
        /// <param name="adjustOutliers">If true, adjust the outliers with the original pixel values</param>
        public AdaptiveManifoldFilter(double sigmaS, double sigmaR, bool adjustOutliers = false)
        {
            _ptr = XImgprocInvoke.cveAdaptiveManifoldFilterCreate(sigmaS, sigmaR, adjustOutliers, ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Filter an image
        /// </summary>
        /// <param name="src">The image to filter, with any number of channels</param>
        /// <param name="dst">The result</param>
        /// <param name="joint">The optional guide image, with any number of channels. By default the image itself.</param>
        public void Filter(IInputArray src, IOutputArray dst, IInputArray joint = null)
        {
            using (InputArray iaSrc = src.GetInputArray())
            using (InputArray iaJoint = joint == null ? InputArray.GetEmpty() : joint.GetInputArray())
            using (OutputArray oaDst = dst.GetOutputArray())
                XImgprocInvoke.cveAdaptiveManifoldFilterFilter(_ptr, iaSrc, oaDst, iaJoint);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Release the memory that the filter keeps between two calls
        /// </summary>
        public void CollectGarbage()
        {
            XImgprocInvoke.cveAdaptiveManifoldFilterCollectGarbage(_ptr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Release the unmanaged memory associated with this object
        /// </summary>
        protected override void DisposeObject()
        {
            if (_sharedPtr != IntPtr.Zero)
            {
                XImgprocInvoke.cveAdaptiveManifoldFilterRelease(ref _sharedPtr);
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
        internal static extern IntPtr cveAdaptiveManifoldFilterCreate(double sigmaS, double sigmaR, [MarshalAs(CvInvoke.BoolMarshalType)] bool adjustOutliers, ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveAdaptiveManifoldFilterFilter(IntPtr filter, IntPtr src, IntPtr dst, IntPtr joint);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveAdaptiveManifoldFilterCollectGarbage(IntPtr filter);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveAdaptiveManifoldFilterRelease(ref IntPtr sharedPtr);
    }
}
