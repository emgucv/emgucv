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
    /// Compute the optical flow of each pixel from sparse matches, with a model for each superpixel
    /// </summary>
    public partial class RICInterpolator : SharedPtrObject
    {
        /// <summary>
        /// Create the interpolator with the default parameters
        /// </summary>
        public RICInterpolator()
        {
            _ptr = XImgprocInvoke.cveRICInterpolatorCreate(ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Compute the flow of each pixel from the matches of some of them
        /// </summary>
        /// <param name="fromImage">The first image. 8-bit with 1 or 3 channels.</param>
        /// <param name="fromPoints">The position of each match in the first image, as floating point values. If several are in the same pixel, only the first one is used.</param>
        /// <param name="toImage">The second image. Only used for the variational refinement, and can be null without it.</param>
        /// <param name="toPoints">The position of each match in the second image</param>
        /// <param name="denseFlow">The flow of each pixel. Floating point values with 2 channels.</param>
        public void Interpolate(IInputArray fromImage, IInputArray fromPoints, IInputArray toImage, IInputArray toPoints, IOutputArray denseFlow)
        {
            using (InputArray iaFromImage = fromImage.GetInputArray())
            using (InputArray iaFromPoints = fromPoints.GetInputArray())
            using (InputArray iaToImage = toImage == null ? InputArray.GetEmpty() : toImage.GetInputArray())
            using (InputArray iaToPoints = toPoints.GetInputArray())
            using (OutputArray oaDenseFlow = denseFlow.GetOutputArray())
                XImgprocInvoke.cveRICInterpolatorInterpolate(_ptr, iaFromImage, iaFromPoints, iaToImage, iaToPoints, oaDenseFlow);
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
                XImgprocInvoke.cveRICInterpolatorSetCostMap(_ptr, iaCostMap);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Release the unmanaged memory associated with this object
        /// </summary>
        protected override void DisposeObject()
        {
            if (_sharedPtr != IntPtr.Zero)
            {
                XImgprocInvoke.cveRICInterpolatorRelease(ref _sharedPtr);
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
        internal static extern IntPtr cveRICInterpolatorCreate(ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveRICInterpolatorInterpolate(IntPtr interpolator, IntPtr fromImage, IntPtr fromPoints, IntPtr toImage, IntPtr toPoints, IntPtr denseFlow);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveRICInterpolatorSetCostMap(IntPtr interpolator, IntPtr costMap);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveRICInterpolatorRelease(ref IntPtr sharedPtr);
    }
}
