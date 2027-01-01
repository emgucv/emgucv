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
    /// <summary>
    /// The CUDA implementation of the modified H. Hirschmuller semi-global matching algorithm.
    /// It uses the Center-Symmetric Census Transform with a 9x7 window as the cost function.
    /// </summary>
    public partial class CudaStereoSGM : SharedPtrObject
    {
        /// <summary>
        /// The path aggregation mode
        /// </summary>
        public enum ModeType
        {
            /// <summary>
            /// The full variant of the algorithm, with 8 directions. It uses O(W*H*numDisparities) bytes.
            /// </summary>
            HH = 1,
            /// <summary>
            /// Only 4 directions: horizontal and vertical paths
            /// </summary>
            HH4 = 3
        }

        /// <summary>
        /// Create a semi-global matching stereo matcher
        /// </summary>
        /// <param name="minDisparity">Minimum possible disparity value. Normally, it is zero but sometimes rectification algorithms can shift images, so this parameter needs to be adjusted accordingly.</param>
        /// <param name="numDisparities">Maximum disparity minus minimum disparity. The value must be 64, 128 or 256.</param>
        /// <param name="p1">The first parameter controlling the disparity smoothness. This parameter is used for the case of slanted surfaces (not fronto parallel).</param>
        /// <param name="p2">The second parameter controlling the disparity smoothness. This parameter is used for "solving" the depth discontinuities problem.</param>
        /// <param name="uniquenessRatio">Margin in percentage by which the best (minimum) computed cost function value should "win" the second best value to consider the found match correct. Normally, a value within the 5-15 range is good enough.</param>
        /// <param name="mode">The path aggregation mode</param>
        public CudaStereoSGM(int minDisparity = 0, int numDisparities = 128, int p1 = 10, int p2 = 120, int uniquenessRatio = 5, ModeType mode = ModeType.HH4)
        {
            _ptr = CudaInvoke.cudaStereoSGMCreate(minDisparity, numDisparities, p1, p2, uniquenessRatio, mode, ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Computes disparity map for the input rectified stereo pair.
        /// </summary>
        /// <param name="left">The left image, a GpuMat of 8-bit or 16-bit unsigned, single-channel</param>
        /// <param name="right">The right image, a GpuMat of the same size and the same type</param>
        /// <param name="disparity">The disparity map, a GpuMat. It is 16-bit signed, single-channel, where each disparity value has 4 fractional bits.</param>
        /// <param name="stream">Use a Stream to call the function asynchronously (non-blocking) or null to call the function synchronously (blocking).</param>
        public void FindStereoCorrespondence(IInputArray left, IInputArray right, IOutputArray disparity, Stream stream = null)
        {
            using (InputArray iaLeft = left.GetInputArray())
            using (InputArray iaRight = right.GetInputArray())
            using (OutputArray oaDisparity = disparity.GetOutputArray())
            {
                CudaInvoke.cudaStereoSGMCompute(_ptr, iaLeft, iaRight, oaDisparity, stream);
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// Release the unmanaged memory
        /// </summary>
        protected override void DisposeObject()
        {
            if (IntPtr.Zero != _sharedPtr)
            {
                CudaInvoke.cudaStereoSGMRelease(ref _sharedPtr);
                _ptr = IntPtr.Zero;
            }
        }
    }

    public static partial class CudaInvoke
    {
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cudaStereoSGMCreate(int minDisparity, int numDisparities, int p1, int p2, int uniquenessRatio, CudaStereoSGM.ModeType mode, ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cudaStereoSGMCompute(IntPtr stereo, IntPtr left, IntPtr right, IntPtr disparity, IntPtr stream);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cudaStereoSGMRelease(ref IntPtr stereo);
    }
}
