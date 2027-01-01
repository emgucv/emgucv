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
    /// An image pyramid: the image and its halved copies, from which a layer of any smaller size can be interpolated.
    /// </summary>
    public class CudaImagePyramid : SharedPtrObject
    {
        /// <summary>
        /// Create an image pyramid
        /// </summary>
        /// <param name="img">The image, a GpuMat with up to 4 channels and a depth up to 32-bit floating point</param>
        /// <param name="nLayers">The number of layers. Use -1 to halve the image until one of its sides is 1 pixel.</param>
        /// <param name="stream">Use a Stream to call the function asynchronously (non-blocking) or null to call the function synchronously (blocking).</param>
        public CudaImagePyramid(IInputArray img, int nLayers = -1, Stream stream = null)
        {
            using (InputArray iaImg = img.GetInputArray())
            {
                _ptr = CudaInvoke.cudaImagePyramidCreate(iaImg, nLayers, stream, ref _sharedPtr);
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// Gets the image at a given size, interpolated from the layer of the pyramid that is just larger.
        /// </summary>
        /// <param name="outImg">The result, a GpuMat</param>
        /// <param name="outRoi">The size of the result. It must not be larger than the image the pyramid was created from.</param>
        /// <param name="stream">Use a Stream to call the function asynchronously (non-blocking) or null to call the function synchronously (blocking).</param>
        public void GetLayer(IOutputArray outImg, Size outRoi, Stream stream = null)
        {
            using (OutputArray oaOutImg = outImg.GetOutputArray())
            {
                CudaInvoke.cudaImagePyramidGetLayer(_ptr, oaOutImg, ref outRoi, stream);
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
                CudaInvoke.cudaImagePyramidRelease(ref _sharedPtr);
                _ptr = IntPtr.Zero;
            }
        }
    }

    public static partial class CudaInvoke
    {
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cudaImagePyramidCreate(IntPtr img, int nLayers, IntPtr stream, ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cudaImagePyramidGetLayer(IntPtr pyramid, IntPtr outImg, ref Size outRoi, IntPtr stream);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cudaImagePyramidRelease(ref IntPtr pyramid);

        /// <summary>
        /// Calculates the optical flow of two images with the block matching algorithm.
        /// </summary>
        /// <param name="prev">The first image, 8-bit, single-channel</param>
        /// <param name="curr">The second image, of the same size and type</param>
        /// <param name="blockSize">The size of the blocks that are compared</param>
        /// <param name="shiftSize">The distance between two blocks</param>
        /// <param name="maxRange">The size of the neighborhood around a block that is searched, in pixels: at most 1024</param>
        /// <param name="usePrevious">True to use the values in <paramref name="velx"/> and <paramref name="vely"/>, from an earlier call with the same sizes, as the starting point of the search</param>
        /// <param name="velx">The horizontal component of the flow: 32-bit floating point, with one value for each block. It has floor((image width - blockSize.Width + shiftSize.Width) / shiftSize.Width) columns, and the same for the rows. The block at (x, y) of <paramref name="curr"/> was found at (x + velx, y + vely) in <paramref name="prev"/>: the velocity points from the second image back to the first.</param>
        /// <param name="vely">The vertical component of the flow, of the same size as <paramref name="velx"/></param>
        /// <param name="buf">A buffer that the function allocates. Pass the same GpuMat to the next calls to avoid new allocations.</param>
        /// <param name="stream">Use a Stream to call the function asynchronously (non-blocking) or null to call the function synchronously (blocking).</param>
        public static void CalcOpticalFlowBM(
            GpuMat prev, GpuMat curr, Size blockSize, Size shiftSize, Size maxRange, bool usePrevious,
            GpuMat velx, GpuMat vely, GpuMat buf, Stream stream = null)
        {
            cudaCalcOpticalFlowBM(prev, curr, ref blockSize, ref shiftSize, ref maxRange, usePrevious, velx, vely, buf, stream);
            CvInvoke.CheckError();
        }
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cudaCalcOpticalFlowBM(
            IntPtr prev, IntPtr curr, ref Size blockSize, ref Size shiftSize, ref Size maxRange,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool usePrevious,
            IntPtr velx, IntPtr vely, IntPtr buf, IntPtr stream);
    }
}
