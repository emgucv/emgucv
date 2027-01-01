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

        /// <summary>
        /// Returns the sum of the elements of each channel.
        /// </summary>
        /// <param name="src">The source GpuMat, with 1 to 4 channels</param>
        /// <param name="mask">The optional 8-bit mask of the same size as <paramref name="src"/>. Use null if not needed</param>
        /// <returns>The sum of the elements of each channel</returns>
        public static MCvScalar Sum(IInputArray src, IInputArray mask = null)
        {
            MCvScalar result = new MCvScalar();
            using (InputArray iaSrc = src.GetInputArray())
            using (InputArray iaMask = mask == null ? InputArray.GetEmpty() : mask.GetInputArray())
            {
                cudaSum(iaSrc, ref result, iaMask);
                CvInvoke.CheckError();
            }
            return result;
        }
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cudaSum(IntPtr src, ref MCvScalar sum, IntPtr mask);

        /// <summary>
        /// Computes the sum of the elements of each channel. This is the version of <see cref="Sum"/> that can run asynchronously.
        /// </summary>
        /// <param name="src">The source GpuMat, with 1 to 4 channels</param>
        /// <param name="dst">The result: 1 row and 1 column of 64-bit floating point, with as many channels as <paramref name="src"/></param>
        /// <param name="mask">The optional 8-bit mask of the same size as <paramref name="src"/>. Use null if not needed</param>
        /// <param name="stream">Use a Stream to call the function asynchronously (non-blocking) or null to call the function synchronously (blocking).</param>
        public static void CalcSum(IInputArray src, IOutputArray dst, IInputArray mask = null, Stream stream = null)
        {
            using (InputArray iaSrc = src.GetInputArray())
            using (OutputArray oaDst = dst.GetOutputArray())
            using (InputArray iaMask = mask == null ? InputArray.GetEmpty() : mask.GetInputArray())
            {
                cudaCalcSum(iaSrc, oaDst, iaMask, stream);
                CvInvoke.CheckError();
            }
        }
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cudaCalcSum(IntPtr src, IntPtr dst, IntPtr mask, IntPtr stream);

        /// <summary>
        /// Finds the minimum and maximum element values. This is the version of <see cref="MinMax"/> that can run asynchronously.
        /// </summary>
        /// <param name="src">The source GpuMat, single-channel</param>
        /// <param name="dst">The result: 1 row and 2 columns, the minimum then the maximum. It is 32-bit integer for the integer sources, otherwise it has the depth of the source.</param>
        /// <param name="mask">The optional 8-bit mask of the same size as <paramref name="src"/>. Use null if not needed</param>
        /// <param name="stream">Use a Stream to call the function asynchronously (non-blocking) or null to call the function synchronously (blocking).</param>
        public static void FindMinMax(IInputArray src, IOutputArray dst, IInputArray mask = null, Stream stream = null)
        {
            using (InputArray iaSrc = src.GetInputArray())
            using (OutputArray oaDst = dst.GetOutputArray())
            using (InputArray iaMask = mask == null ? InputArray.GetEmpty() : mask.GetInputArray())
            {
                cudaFindMinMax(iaSrc, oaDst, iaMask, stream);
                CvInvoke.CheckError();
            }
        }
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cudaFindMinMax(IntPtr src, IntPtr dst, IntPtr mask, IntPtr stream);

        /// <summary>
        /// Computes the standard deviation of a rectangular window from integral images.
        /// The result at (x, y) is the standard deviation of the window of the size of <paramref name="rect"/> whose top-left corner is at (x + rect.X, y + rect.Y) in the original image.
        /// </summary>
        /// <param name="src">The integral image (see <see cref="Integral"/>), a GpuMat of 32-bit integer, single-channel</param>
        /// <param name="sqr">The integral image of the squared values (see <see cref="SqrIntegral"/>), a GpuMat of 64-bit floating point, single-channel, of the same size as <paramref name="src"/></param>
        /// <param name="dst">The result, a GpuMat of 32-bit floating point with the same size as <paramref name="src"/>. Only the top-left part, where the window stays inside the integral images, is computed: (src width - rect.X - rect.Width) columns and (src height - rect.Y - rect.Height) rows. The rest is set to 0.</param>
        /// <param name="rect">The rectangular window</param>
        /// <param name="stream">Use a Stream to call the function asynchronously (non-blocking) or null to call the function synchronously (blocking).</param>
        public static void RectStdDev(IInputArray src, IInputArray sqr, IOutputArray dst, Rectangle rect, Stream stream = null)
        {
            using (InputArray iaSrc = src.GetInputArray())
            using (InputArray iaSqr = sqr.GetInputArray())
            using (OutputArray oaDst = dst.GetOutputArray())
            {
                cudaRectStdDev(iaSrc, iaSqr, oaDst, ref rect, stream);
                CvInvoke.CheckError();
            }
        }
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cudaRectStdDev(IntPtr src, IntPtr sqr, IntPtr dst, ref Rectangle rect, IntPtr stream);
    }
}
