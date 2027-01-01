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

namespace Emgu.CV.Cuda
{
    public static partial class CudaInvoke
    {
        /// <summary>
        /// Builds the transformation maps of an affine transformation, for use with <see cref="Remap"/>.
        /// </summary>
        /// <param name="M">The 2x3 transformation matrix, a Mat of Cv32F or Cv64F</param>
        /// <param name="inverse">True if <paramref name="M"/> maps the destination to the source (the same as the Warp.InverseMap flag of <see cref="WarpAffine"/>). False if it maps the source to the destination.</param>
        /// <param name="dSize">The size of the destination image</param>
        /// <param name="xmap">The X values, a GpuMat of Cv32F</param>
        /// <param name="ymap">The Y values, a GpuMat of Cv32F</param>
        /// <param name="stream">Use a Stream to call the function asynchronously (non-blocking) or null to call the function synchronously (blocking).</param>
        public static void BuildWarpAffineMaps(IInputArray M, bool inverse, Size dSize, IOutputArray xmap, IOutputArray ymap, Stream stream = null)
        {
            using (InputArray iaM = M.GetInputArray())
            using (OutputArray oaXmap = xmap.GetOutputArray())
            using (OutputArray oaYmap = ymap.GetOutputArray())
            {
                cudaBuildWarpAffineMaps(iaM, inverse, ref dSize, oaXmap, oaYmap, stream);
                CvInvoke.CheckError();
            }
        }
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cudaBuildWarpAffineMaps(
            IntPtr M,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool inverse,
            ref Size dsize, IntPtr xmap, IntPtr ymap, IntPtr stream);

        /// <summary>
        /// Builds the transformation maps of a perspective transformation, for use with <see cref="Remap"/>.
        /// </summary>
        /// <param name="M">The 3x3 transformation matrix, a Mat of Cv32F or Cv64F</param>
        /// <param name="inverse">True if <paramref name="M"/> maps the destination to the source (the same as the Warp.InverseMap flag of <see cref="WarpPerspective"/>). False if it maps the source to the destination.</param>
        /// <param name="dSize">The size of the destination image</param>
        /// <param name="xmap">The X values, a GpuMat of Cv32F</param>
        /// <param name="ymap">The Y values, a GpuMat of Cv32F</param>
        /// <param name="stream">Use a Stream to call the function asynchronously (non-blocking) or null to call the function synchronously (blocking).</param>
        public static void BuildWarpPerspectiveMaps(IInputArray M, bool inverse, Size dSize, IOutputArray xmap, IOutputArray ymap, Stream stream = null)
        {
            using (InputArray iaM = M.GetInputArray())
            using (OutputArray oaXmap = xmap.GetOutputArray())
            using (OutputArray oaYmap = ymap.GetOutputArray())
            {
                cudaBuildWarpPerspectiveMaps(iaM, inverse, ref dSize, oaXmap, oaYmap, stream);
                CvInvoke.CheckError();
            }
        }
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cudaBuildWarpPerspectiveMaps(
            IntPtr M,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool inverse,
            ref Size dsize, IntPtr xmap, IntPtr ymap, IntPtr stream);
    }
}
