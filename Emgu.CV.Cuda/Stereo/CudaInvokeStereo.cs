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
        /// Reprojects a disparity image to 3D space.
        /// </summary>
        /// <param name="disp">The disparity, a GpuMat of Cv8U, Cv16S, Cv32S or Cv32F, single-channel. The disparities are used as they are: divide a 16-bit disparity with fractional bits by its scale first, to get the same coordinates as the CPU function.</param>
        /// <param name="xyzw">The 3D coordinates, a GpuMat of Cv32F with <paramref name="dstCn"/> channels and the size of <paramref name="disp"/></param>
        /// <param name="Q">The 4x4 perspective transformation matrix from StereoRectify, a Mat of Cv32F or Cv64F</param>
        /// <param name="dstCn">The number of channels of the result: 3 or 4</param>
        /// <param name="stream">Use a Stream to call the function asynchronously (non-blocking) or null to call the function synchronously (blocking).</param>
        public static void ReprojectImageTo3D(IInputArray disp, IOutputArray xyzw, IInputArray Q, int dstCn = 4, Stream stream = null)
        {
            using (InputArray iaDisp = disp.GetInputArray())
            using (OutputArray oaXyzw = xyzw.GetOutputArray())
            using (InputArray iaQ = Q.GetInputArray())
            {
                cudaReprojectImageTo3D(iaDisp, oaXyzw, iaQ, dstCn, stream);
                CvInvoke.CheckError();
            }
        }
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cudaReprojectImageTo3D(IntPtr disp, IntPtr xyzw, IntPtr Q, int dstCn, IntPtr stream);
    }
}
