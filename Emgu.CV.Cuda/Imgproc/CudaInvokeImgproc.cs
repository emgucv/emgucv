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
    /// The connected components labeling algorithms of the CUDA module
    /// </summary>
    public enum CudaConnectedComponentsAlgorithmsTypes
    {
        /// <summary>
        /// The BKE algorithm for 8-way connectivity
        /// </summary>
        Default = -1,
        /// <summary>
        /// The BKE (Block-based Komura Equivalence) algorithm for 8-way connectivity
        /// </summary>
        Bke = 0
    }

    /// <summary>
    /// The order of the image moments
    /// </summary>
    public enum MomentsOrder
    {
        /// <summary>
        /// First order moments: m00, m10, m01
        /// </summary>
        First = 1,
        /// <summary>
        /// Second order moments: the first order moments and m20, m11, m02
        /// </summary>
        Second = 2,
        /// <summary>
        /// Third order moments: the second order moments and m30, m21, m12, m03
        /// </summary>
        Third = 3
    }

    public static partial class CudaInvoke
    {
        /// <summary>
        /// Computes the connected components labeled image of a binary image.
        /// Each connected component gets its own label, and the background is 0. The labels are not sequential.
        /// </summary>
        /// <param name="image">The 8-bit single-channel GpuMat to be labeled</param>
        /// <param name="labels">The labeled image, a GpuMat</param>
        /// <param name="connectivity">The connectivity. Only 8-way connectivity is supported.</param>
        /// <param name="labelType">The type of the labels. Only Cv32S is supported.</param>
        /// <param name="cclType">The connected components algorithm</param>
        public static void ConnectedComponents(
            IInputArray image,
            IOutputArray labels,
            CvEnum.LineType connectivity = LineType.EightConnected,
            DepthType labelType = DepthType.Cv32S,
            CudaConnectedComponentsAlgorithmsTypes cclType = CudaConnectedComponentsAlgorithmsTypes.Default)
        {
            using (InputArray iaImage = image.GetInputArray())
            using (OutputArray oaLabels = labels.GetOutputArray())
            {
                cudaConnectedComponents(iaImage, oaLabels, connectivity, labelType, cclType);
                CvInvoke.CheckError();
            }
        }
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cudaConnectedComponents(IntPtr image, IntPtr labels, CvEnum.LineType connectivity, DepthType ltype, CudaConnectedComponentsAlgorithmsTypes ccltype);

        /// <summary>
        /// Returns the number of image moments of an order and the orders below it: 3, 6 or 10.
        /// </summary>
        /// <param name="order">The order of the largest moments</param>
        /// <returns>The number of image moments</returns>
        public static int NumMoments(MomentsOrder order)
        {
            int result = cudaNumMoments(order);
            CvInvoke.CheckError();
            return result;
        }
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern int cudaNumMoments(MomentsOrder order);

        /// <summary>
        /// Calculates the spatial moments of a rasterized shape, up to the given order. This is the version of <see cref="Moments"/> that can run asynchronously.
        /// </summary>
        /// <param name="src">The single-channel image</param>
        /// <param name="moments">The spatial moments: 1 row with <see cref="NumMoments"/> columns of the type <paramref name="momentsType"/>, in the order m00, m10, m01, m20, m11, m02, m30, m21, m12, m03. Use <see cref="ConvertSpatialMoments"/> to convert it to a <see cref="Emgu.CV.Moments"/>.</param>
        /// <param name="binaryImage">If true, all non-zero pixel values are treated as 1s</param>
        /// <param name="order">The order of the largest moments to calculate. Lower orders need less computation.</param>
        /// <param name="momentsType">The precision used for the calculation: Cv32F or Cv64F. Cv32F is faster on some devices, but it can only count exactly up to 2^24, so it is not accurate for larger images.</param>
        /// <param name="stream">Use a Stream to call the function asynchronously (non-blocking) or null to call the function synchronously (blocking).</param>
        public static void SpatialMoments(IInputArray src, IOutputArray moments, bool binaryImage = false, MomentsOrder order = MomentsOrder.Third, DepthType momentsType = DepthType.Cv64F, Stream stream = null)
        {
            using (InputArray iaSrc = src.GetInputArray())
            using (OutputArray oaMoments = moments.GetOutputArray())
            {
                cudaSpatialMoments(iaSrc, oaMoments, binaryImage, order, momentsType, stream);
                CvInvoke.CheckError();
            }
        }
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cudaSpatialMoments(
            IntPtr src, IntPtr moments,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool binaryImage,
            MomentsOrder order, DepthType momentsType, IntPtr stream);

        /// <summary>
        /// Calculates the moments of a rasterized shape, up to the given order.
        /// </summary>
        /// <param name="src">The single-channel image</param>
        /// <param name="binaryImage">If true, all non-zero pixel values are treated as 1s</param>
        /// <param name="order">The order of the largest moments to calculate. The moments of the higher orders are 0.</param>
        /// <param name="momentsType">The precision used for the calculation: Cv32F or Cv64F. Cv32F is faster on some devices, but it can only count exactly up to 2^24, so it is not accurate for larger images.</param>
        /// <returns>The moments</returns>
        public static Moments Moments(IInputArray src, bool binaryImage = false, MomentsOrder order = MomentsOrder.Third, DepthType momentsType = DepthType.Cv64F)
        {
            Moments m = new Moments();
            try
            {
                using (InputArray iaSrc = src.GetInputArray())
                {
                    cudaMoments(iaSrc, binaryImage, order, momentsType, m);
                    CvInvoke.CheckError();
                }
            }
            catch
            {
                m.Dispose();
                throw;
            }
            return m;
        }
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cudaMoments(
            IntPtr src,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool binaryImage,
            MomentsOrder order, DepthType momentsType, IntPtr moments);

        /// <summary>
        /// Converts the spatial moments returned from <see cref="SpatialMoments"/> to a <see cref="Emgu.CV.Moments"/>.
        /// </summary>
        /// <param name="spatialMoments">The spatial moments, downloaded from the device</param>
        /// <param name="order">The order used to calculate the spatial moments</param>
        /// <param name="momentsType">The type used to calculate the spatial moments: Cv32F or Cv64F</param>
        /// <returns>The moments</returns>
        public static Moments ConvertSpatialMoments(Mat spatialMoments, MomentsOrder order = MomentsOrder.Third, DepthType momentsType = DepthType.Cv64F)
        {
            Moments m = new Moments();
            try
            {
                cudaConvertSpatialMoments(spatialMoments, order, momentsType, m);
                CvInvoke.CheckError();
            }
            catch
            {
                m.Dispose();
                throw;
            }
            return m;
        }
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cudaConvertSpatialMoments(IntPtr spatialMoments, MomentsOrder order, DepthType momentsType, IntPtr moments);

        /// <summary>
        /// Computes levels with even distribution, for use with <see cref="HistRange"/>.
        /// </summary>
        /// <param name="levels">The levels: 1 row and <paramref name="nLevels"/> columns of 32-bit integer. It can be a GpuMat or a Mat.</param>
        /// <param name="nLevels">The number of levels, at least 2. The histogram has (nLevels - 1) bins.</param>
        /// <param name="lowerLevel">The lower boundary value of the lowest level</param>
        /// <param name="upperLevel">The upper boundary value of the greatest level</param>
        /// <param name="stream">Use a Stream to call the function asynchronously (non-blocking) or null to call the function synchronously (blocking).</param>
        public static void EvenLevels(IOutputArray levels, int nLevels, int lowerLevel, int upperLevel, Stream stream = null)
        {
            using (OutputArray oaLevels = levels.GetOutputArray())
            {
                cudaEvenLevels(oaLevels, nLevels, lowerLevel, upperLevel, stream);
                CvInvoke.CheckError();
            }
        }
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cudaEvenLevels(IntPtr levels, int nLevels, int lowerLevel, int upperLevel, IntPtr stream);
    }
}
