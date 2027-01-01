//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------

using System;
using System.Runtime.InteropServices;
using Emgu.CV;
using Emgu.Util;

namespace Emgu.CV.Cuda
{
    /// <summary>
    /// Finds an arbitrary template in a grayscale image using the Generalized Hough Transform, on the GPU. It detects the position only.
    /// Use GpuMat for all images and results.
    /// </summary>
    public class CudaGeneralizedHoughBallard : GeneralizedHoughBallard
    {
        /// <summary>
        /// Create a detector that runs on the GPU
        /// </summary>
        public CudaGeneralizedHoughBallard()
            : base(IntPtr.Zero, IntPtr.Zero, IntPtr.Zero)
        {
            _ptr = CudaInvoke.cudaGeneralizedHoughBallardCreate(ref _algorithmPtr, ref _sharedPtr);
            CvInvoke.CheckError();
        }
    }

    /// <summary>
    /// Finds an arbitrary template in a grayscale image using the Generalized Hough Transform, on the GPU. It detects the position, scale and rotation.
    /// Use GpuMat for all images and results.
    /// </summary>
    public class CudaGeneralizedHoughGuil : GeneralizedHoughGuil
    {
        /// <summary>
        /// Create a detector that runs on the GPU
        /// </summary>
        public CudaGeneralizedHoughGuil()
            : base(IntPtr.Zero, IntPtr.Zero, IntPtr.Zero)
        {
            _ptr = CudaInvoke.cudaGeneralizedHoughGuilCreate(ref _algorithmPtr, ref _sharedPtr);
            CvInvoke.CheckError();
        }
    }

    public static partial class CudaInvoke
    {
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cudaGeneralizedHoughBallardCreate(ref IntPtr algorithm, ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cudaGeneralizedHoughGuilCreate(ref IntPtr algorithm, ref IntPtr sharedPtr);
    }
}
