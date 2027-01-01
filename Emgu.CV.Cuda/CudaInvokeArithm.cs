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
        /// Finds the minimum and maximum element values. The extremums are searched over the whole array or, if mask is not null, in the specified region.
        /// </summary>
        /// <param name="src">The source GpuMat, single-channel</param>
        /// <param name="minVal">The minimum value</param>
        /// <param name="maxVal">The maximum value</param>
        /// <param name="mask">The optional 8-bit mask of the same size as <paramref name="src"/>, used to select a sub-array. Use null if not needed</param>
        public static void MinMax(IInputArray src, out double minVal, out double maxVal, IInputArray mask = null)
        {
            minVal = 0;
            maxVal = 0;
            using (InputArray iaSrc = src.GetInputArray())
            using (InputArray iaMask = mask == null ? InputArray.GetEmpty() : mask.GetInputArray())
            {
                cudaMinMax(iaSrc, ref minVal, ref maxVal, iaMask);
                CvInvoke.CheckError();
            }
        }
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cudaMinMax(IntPtr src, ref double minVal, ref double maxVal, IntPtr mask);
    }
}
