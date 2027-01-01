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
    /// Converts the raw YUV surface that <see cref="CudaVideoReader"/> returns when its color format is NvYuvSurfaceFormat to a color format.
    /// Use it to convert one decoded surface to more than one color format, or to keep the raw surface as well.
    /// It only needs CUDA, not the NVIDIA Video Codec SDK.
    /// </summary>
    public class CudaNVSurfaceToColorConverter : SharedPtrObject
    {
        /// <summary>
        /// The bit depth of the converted frame
        /// </summary>
        public enum BitDepth
        {
            /// <summary>
            /// 8 bit depth
            /// </summary>
            Eight = 0,
            /// <summary>
            /// 16 bit depth
            /// </summary>
            Sixteen = 1,
            /// <summary>
            /// Use the bit depth of the surface
            /// </summary>
            Unchanged = 2
        }

        /// <summary>
        /// Create a converter
        /// </summary>
        /// <param name="colorSpace">The color space standard of the surface</param>
        /// <param name="videoFullRangeFlag">True if the black level, luma and chroma of the source use the full range of values, false for the limited (TV) range</param>
        public CudaNVSurfaceToColorConverter(CudaVideoReader.ColorSpaceStandard colorSpace, bool videoFullRangeFlag = false)
        {
            _ptr = CudaInvoke.cudaNVSurfaceToColorConverterCreate(colorSpace, videoFullRangeFlag, ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Converts a raw YUV surface to the requested color format.
        /// </summary>
        /// <param name="yuv">The raw YUV surface, single-channel. For Nv12 and P016 it has 1.5 times the rows of the image: the Y plane followed by the interleaved UV plane. For Yuv444 and Yuv444_16Bit it has 3 times the rows of the image: the Y, U and V planes. Nv12 and Yuv444 are 8-bit, P016 and Yuv444_16Bit are 16-bit.</param>
        /// <param name="color">The converted frame</param>
        /// <param name="surfaceFormat">The surface format of <paramref name="yuv"/></param>
        /// <param name="outputFormat">The requested color format: Bgr, Rgb, Bgra, Rgba or Gray</param>
        /// <param name="bitDepth">The requested bit depth of the converted frame</param>
        /// <param name="planar">True to get the color planes one below the other in a single-channel frame, instead of interleaved channels</param>
        /// <param name="stream">Use a Stream to call the function asynchronously (non-blocking) or null to call the function synchronously (blocking).</param>
        /// <returns>True if the surface was converted</returns>
        public bool Convert(
            IInputArray yuv, IOutputArray color, CudaVideoReader.SurfaceFormat surfaceFormat, CudaVideoWriter.ColorFormat outputFormat,
            BitDepth bitDepth = BitDepth.Unchanged, bool planar = false, Stream stream = null)
        {
            using (InputArray iaYuv = yuv.GetInputArray())
            using (OutputArray oaColor = color.GetOutputArray())
            {
                bool result = CudaInvoke.cudaNVSurfaceToColorConverterConvert(_ptr, iaYuv, oaColor, surfaceFormat, outputFormat, bitDepth, planar, stream);
                CvInvoke.CheckError();
                return result;
            }
        }

        /// <summary>
        /// Release the unmanaged memory
        /// </summary>
        protected override void DisposeObject()
        {
            if (IntPtr.Zero != _sharedPtr)
            {
                CudaInvoke.cudaNVSurfaceToColorConverterRelease(ref _sharedPtr);
                _ptr = IntPtr.Zero;
            }
        }
    }

    public static partial class CudaInvoke
    {
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cudaNVSurfaceToColorConverterCreate(
            CudaVideoReader.ColorSpaceStandard colorSpace,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool videoFullRangeFlag,
            ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        internal static extern bool cudaNVSurfaceToColorConverterConvert(
            IntPtr converter, IntPtr yuv, IntPtr color, CudaVideoReader.SurfaceFormat surfaceFormat, CudaVideoWriter.ColorFormat outputFormat,
            CudaNVSurfaceToColorConverter.BitDepth bitDepth,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool planar,
            IntPtr stream);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cudaNVSurfaceToColorConverterRelease(ref IntPtr converter);

        /// <summary>
        /// Maps the luma histogram that the video decoder returns for a source with a limited range of luma values (16 to 235) to the full range,
        /// so that it is equivalent to the histogram of the decoded gray frame. This function needs a build with the NVIDIA Video Codec SDK.
        /// </summary>
        /// <param name="hist">The luma histogram from the video reader: a single row of 32-bit integers</param>
        /// <param name="histFull">The mapped histogram, on the host</param>
        public static void MapHist(GpuMat hist, Mat histFull)
        {
            cudaMapHist(hist, histFull);
            CvInvoke.CheckError();
        }
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cudaMapHist(IntPtr hist, IntPtr histFull);
    }
}
