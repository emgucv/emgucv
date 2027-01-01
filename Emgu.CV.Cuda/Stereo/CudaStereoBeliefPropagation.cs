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
    /// Computes stereo correspondence with the belief propagation algorithm (Felzenszwalb and Huttenlocher, "Efficient belief propagation for early vision").
    /// It can compute its own data cost (with a truncated linear model) or use a data cost provided by the user.
    /// </summary>
    public partial class CudaStereoBeliefPropagation : SharedPtrObject
    {
        /// <summary>
        /// Create a belief propagation stereo matcher
        /// </summary>
        /// <param name="ndisp">Number of disparities.</param>
        /// <param name="iters">Number of BP iterations on each level.</param>
        /// <param name="levels">Number of levels. The image must stay larger than 2 pixels in both directions after being halved (levels - 1) times.</param>
        /// <param name="msgType">Type for messages. Cv16S and Cv32F are supported.</param>
        public CudaStereoBeliefPropagation(int ndisp = 64, int iters = 5, int levels = 5, DepthType msgType = DepthType.Cv32F)
        {
            _ptr = CudaInvoke.cudaStereoBeliefPropagationCreate(ndisp, iters, levels, msgType, ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Computes disparity map for the input rectified stereo pair.
        /// </summary>
        /// <param name="left">The left image, a GpuMat of 8-bit and 1, 3 or 4 channels</param>
        /// <param name="right">The right image, a GpuMat of the same size and the same type</param>
        /// <param name="disparity">The disparity map, a GpuMat of 16-bit signed, single-channel. The pixels on the 1 pixel border are not computed: they are 0.</param>
        /// <param name="stream">Use a Stream to call the function asynchronously (non-blocking) or null to call the function synchronously (blocking).</param>
        public void FindStereoCorrespondence(IInputArray left, IInputArray right, IOutputArray disparity, Stream stream = null)
        {
            using (InputArray iaLeft = left.GetInputArray())
            using (InputArray iaRight = right.GetInputArray())
            using (OutputArray oaDisparity = disparity.GetOutputArray())
            {
                CudaInvoke.cudaStereoBeliefPropagationCompute(_ptr, iaLeft, iaRight, oaDisparity, stream);
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// Computes disparity map from a data cost provided by the user.
        /// </summary>
        /// <param name="data">The data cost, a GpuMat of the message type (<see cref="MsgType"/>) with (image rows * number of disparities) rows and (image columns) columns.</param>
        /// <param name="disparity">The disparity map, a GpuMat of 16-bit signed, single-channel. The pixels on the 1 pixel border are not computed: they are 0.</param>
        /// <param name="stream">Use a Stream to call the function asynchronously (non-blocking) or null to call the function synchronously (blocking).</param>
        public void FindStereoCorrespondence(IInputArray data, IOutputArray disparity, Stream stream = null)
        {
            using (InputArray iaData = data.GetInputArray())
            using (OutputArray oaDisparity = disparity.GetOutputArray())
            {
                CudaInvoke.cudaStereoBeliefPropagationComputeData(_ptr, iaData, oaDisparity, stream);
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// Uses a heuristic method to compute the recommended parameters for the specified image size.
        /// </summary>
        /// <param name="width">The image width</param>
        /// <param name="height">The image height</param>
        /// <param name="ndisp">The recommended number of disparities</param>
        /// <param name="iters">The recommended number of iterations</param>
        /// <param name="levels">The recommended number of levels</param>
        public static void EstimateRecommendedParams(int width, int height, out int ndisp, out int iters, out int levels)
        {
            ndisp = 0;
            iters = 0;
            levels = 0;
            CudaInvoke.cudaStereoBeliefPropagationEstimateRecommendedParams(width, height, ref ndisp, ref iters, ref levels);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Release the unmanaged memory
        /// </summary>
        protected override void DisposeObject()
        {
            if (IntPtr.Zero != _sharedPtr)
            {
                CudaInvoke.cudaStereoBeliefPropagationRelease(ref _sharedPtr);
                _ptr = IntPtr.Zero;
            }
        }
    }

    public static partial class CudaInvoke
    {
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cudaStereoBeliefPropagationCreate(int ndisp, int iters, int levels, DepthType msgType, ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cudaStereoBeliefPropagationCompute(IntPtr stereo, IntPtr left, IntPtr right, IntPtr disparity, IntPtr stream);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cudaStereoBeliefPropagationComputeData(IntPtr stereo, IntPtr data, IntPtr disparity, IntPtr stream);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cudaStereoBeliefPropagationEstimateRecommendedParams(int width, int height, ref int ndisp, ref int iters, ref int levels);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cudaStereoBeliefPropagationRelease(ref IntPtr stereo);
    }
}
