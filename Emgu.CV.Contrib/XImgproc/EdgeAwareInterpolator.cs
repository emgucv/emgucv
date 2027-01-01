//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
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
    /// Compute the optical flow of each pixel from sparse matches, with a method that keeps the edges of the image.
    /// If all the matches around a pixel move by exactly the same distance, Open CV returns no movement. Use RICInterpolator for such matches.
    /// </summary>
    public partial class EdgeAwareInterpolator : SharedPtrObject
    {
        /// <summary>
        /// Create the interpolator with the default parameters
        /// </summary>
        public EdgeAwareInterpolator()
        {
            _ptr = XImgprocInvoke.cveEdgeAwareInterpolatorCreate(ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Compute the flow of each pixel from the matches of some of them
        /// </summary>
        /// <param name="fromImage">The first image. 8-bit with 1 or 3 channels.</param>
        /// <param name="fromPoints">The position of each match in the first image, as floating point values. If several are in the same pixel, only the first one is used.</param>
        /// <param name="toPoints">The position of each match in the second image</param>
        /// <param name="denseFlow">The flow of each pixel. Floating point values with 2 channels.</param>
        public void Interpolate(IInputArray fromImage, IInputArray fromPoints, IInputArray toPoints, IOutputArray denseFlow)
        {
            using (InputArray iaFromImage = fromImage.GetInputArray())
            using (InputArray iaFromPoints = fromPoints.GetInputArray())
            using (InputArray iaToPoints = toPoints.GetInputArray())
            using (OutputArray oaDenseFlow = denseFlow.GetOutputArray())
                XImgprocInvoke.cveEdgeAwareInterpolatorInterpolate(_ptr, iaFromImage, iaFromPoints, iaToPoints, oaDenseFlow);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Set how much each pixel increases the distance. By default, this is the strength of the edges of the first image.
        /// It is only used for the next call of Interpolate.
        /// </summary>
        /// <param name="costMap">One floating point value for each pixel, at least 0</param>
        public void SetCostMap(IInputArray costMap)
        {
            using (InputArray iaCostMap = costMap.GetInputArray())
                XImgprocInvoke.cveEdgeAwareInterpolatorSetCostMap(_ptr, iaCostMap);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Release the unmanaged memory associated with this object
        /// </summary>
        protected override void DisposeObject()
        {
            if (_sharedPtr != IntPtr.Zero)
            {
                XImgprocInvoke.cveEdgeAwareInterpolatorRelease(ref _sharedPtr);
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
        internal static extern IntPtr cveEdgeAwareInterpolatorCreate(ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveEdgeAwareInterpolatorInterpolate(IntPtr interpolator, IntPtr fromImage, IntPtr fromPoints, IntPtr toPoints, IntPtr denseFlow);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveEdgeAwareInterpolatorSetCostMap(IntPtr interpolator, IntPtr costMap);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveEdgeAwareInterpolatorRelease(ref IntPtr sharedPtr);
    }
}
