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
    /// Guided filter. Use this instead of XImgprocInvoke.GuidedFilter to filter several images with the same guide.
    /// </summary>
    public class GuidedFilter : SharedPtrObject
    {
        /// <summary>
        /// Create a guided filter
        /// </summary>
        /// <param name="guide">The guide image (or array of images) with up to 3 channels</param>
        /// <param name="radius">The radius of the filter</param>
        /// <param name="eps">The regularization term of the filter. eps^2 is similar to the sigma in the color space of the bilateral filter.</param>
        /// <param name="scale">The size of the images that the filter uses internally, as a part of the original size. Less than 1 is faster but less accurate.</param>
        public GuidedFilter(IInputArray guide, int radius, double eps, double scale = 1.0)
        {
            using (InputArray iaGuide = guide.GetInputArray())
                _ptr = XImgprocInvoke.cveGuidedFilterCreate(iaGuide, radius, eps, scale, ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Filter an image
        /// </summary>
        /// <param name="src">The image to filter, with any number of channels</param>
        /// <param name="dst">The result</param>
        /// <param name="dDepth">The depth of the result. By default the same as the one of the image.</param>
        public void Filter(IInputArray src, IOutputArray dst, DepthType dDepth = DepthType.Default)
        {
            using (InputArray iaSrc = src.GetInputArray())
            using (OutputArray oaDst = dst.GetOutputArray())
                XImgprocInvoke.cveGuidedFilterFilter(_ptr, iaSrc, oaDst, dDepth);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Release the unmanaged memory associated with this object
        /// </summary>
        protected override void DisposeObject()
        {
            if (_sharedPtr != IntPtr.Zero)
            {
                XImgprocInvoke.cveGuidedFilterRelease(ref _sharedPtr);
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
        internal static extern IntPtr cveGuidedFilterCreate(IntPtr guide, int radius, double eps, double scale, ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveGuidedFilterFilter(IntPtr filter, IntPtr src, IntPtr dst, DepthType dDepth);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveGuidedFilterRelease(ref IntPtr sharedPtr);
    }
}
