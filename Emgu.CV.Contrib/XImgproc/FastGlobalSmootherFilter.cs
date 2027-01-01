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
    /// Fast global smoother filter. Use this instead of XImgprocInvoke.FastGlobalSmootherFilter to filter several images with the same guide.
    /// </summary>
    public class FastGlobalSmootherFilter : SharedPtrObject
    {
        /// <summary>
        /// Create a fast global smoother filter
        /// </summary>
        /// <param name="guide">The guide image. 8-bit with 1 or 3 channels.</param>
        /// <param name="lambda">The amount of regularization</param>
        /// <param name="sigmaColor">Similar to the sigma in the color space of the bilateral filter</param>
        /// <param name="lambdaAttenuation">How much lambda decreases after each iteration. Usually 0.25. 1.0 can give streaks in the result.</param>
        /// <param name="numIter">The number of iterations. Usually 3.</param>
        public FastGlobalSmootherFilter(IInputArray guide, double lambda, double sigmaColor, double lambdaAttenuation = 0.25, int numIter = 3)
        {
            using (InputArray iaGuide = guide.GetInputArray())
                _ptr = XImgprocInvoke.cveFastGlobalSmootherFilterCreate(iaGuide, lambda, sigmaColor, lambdaAttenuation, numIter, ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Filter an image
        /// </summary>
        /// <param name="src">The image to filter, with up to 4 channels</param>
        /// <param name="dst">The result</param>
        public void Filter(IInputArray src, IOutputArray dst)
        {
            using (InputArray iaSrc = src.GetInputArray())
            using (OutputArray oaDst = dst.GetOutputArray())
                XImgprocInvoke.cveFastGlobalSmootherFilterFilter(_ptr, iaSrc, oaDst);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Release the unmanaged memory associated with this object
        /// </summary>
        protected override void DisposeObject()
        {
            if (_sharedPtr != IntPtr.Zero)
            {
                XImgprocInvoke.cveFastGlobalSmootherFilterRelease(ref _sharedPtr);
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
        internal static extern IntPtr cveFastGlobalSmootherFilterCreate(IntPtr guide, double lambda, double sigmaColor, double lambdaAttenuation, int numIter, ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveFastGlobalSmootherFilterFilter(IntPtr filter, IntPtr src, IntPtr dst);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveFastGlobalSmootherFilterRelease(ref IntPtr sharedPtr);
    }
}
