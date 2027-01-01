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
    /// Fast bilateral solver. It makes an image smooth, except at the edges of a guide image, and uses a confidence for each pixel.
    /// Use this instead of XImgprocInvoke.FastBilateralSolverFilter to filter several images with the same guide.
    /// It is only available if Open CV was built with Eigen.
    /// </summary>
    public class FastBilateralSolverFilter : SharedPtrObject
    {
        /// <summary>
        /// Create a fast bilateral solver filter
        /// </summary>
        /// <param name="guide">The guide image. 8-bit with 1 or 3 channels.</param>
        /// <param name="sigmaSpatial">The bandwidth in space, in pixels</param>
        /// <param name="sigmaLuma">The bandwidth of the brightness</param>
        /// <param name="sigmaChroma">The bandwidth of the color. Not used for a guide with one channel.</param>
        /// <param name="lambda">How smooth the result is</param>
        /// <param name="numIter">The number of iterations of the solver</param>
        /// <param name="maxTol">The solver stops when the error is less than this</param>
        public FastBilateralSolverFilter(IInputArray guide, double sigmaSpatial, double sigmaLuma, double sigmaChroma, double lambda = 128.0, int numIter = 25, double maxTol = 1e-5)
        {
            using (InputArray iaGuide = guide.GetInputArray())
                _ptr = XImgprocInvoke.cveFastBilateralSolverFilterCreate(iaGuide, sigmaSpatial, sigmaLuma, sigmaChroma, lambda, numIter, maxTol, ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Filter an image
        /// </summary>
        /// <param name="src">The image to filter, with up to 4 channels</param>
        /// <param name="confidence">The confidence of each pixel, with one channel. From 0 to 255 for an 8-bit image, and from 0 to 1 for a floating point one.</param>
        /// <param name="dst">The result</param>
        public void Filter(IInputArray src, IInputArray confidence, IOutputArray dst)
        {
            using (InputArray iaSrc = src.GetInputArray())
            using (InputArray iaConfidence = confidence.GetInputArray())
            using (OutputArray oaDst = dst.GetOutputArray())
                XImgprocInvoke.cveFastBilateralSolverFilterFilter(_ptr, iaSrc, iaConfidence, oaDst);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Release the unmanaged memory associated with this object
        /// </summary>
        protected override void DisposeObject()
        {
            if (_sharedPtr != IntPtr.Zero)
            {
                XImgprocInvoke.cveFastBilateralSolverFilterRelease(ref _sharedPtr);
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
        internal static extern IntPtr cveFastBilateralSolverFilterCreate(IntPtr guide, double sigmaSpatial, double sigmaLuma, double sigmaChroma, double lambda, int numIter, double maxTol, ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveFastBilateralSolverFilterFilter(IntPtr filter, IntPtr src, IntPtr confidence, IntPtr dst);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveFastBilateralSolverFilterRelease(ref IntPtr sharedPtr);
    }
}
