//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------

using System;
using System.Drawing;
using System.Runtime.InteropServices;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using Emgu.Util;

namespace Emgu.CV.XImgproc
{
    /// <summary>
    /// A horizontal run of pixels
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct PixelRun
    {
        /// <summary>
        /// The first column of the run
        /// </summary>
        public int FirstColumn;

        /// <summary>
        /// The last column of the run
        /// </summary>
        public int LastColumn;

        /// <summary>
        /// The row of the run
        /// </summary>
        public int Row;

        /// <summary>
        /// Create a run
        /// </summary>
        /// <param name="firstColumn">The first column of the run</param>
        /// <param name="lastColumn">The last column of the run</param>
        /// <param name="row">The row of the run</param>
        public PixelRun(int firstColumn, int lastColumn, int row)
        {
            FirstColumn = firstColumn;
            LastColumn = lastColumn;
            Row = row;
        }
    }

    /// <summary>
    /// Morphology for run-length encoded binary images. This is fast for large structuring elements.
    /// An encoded image is one row of 3 channel integers. The first one has the width and the height of the image,
    /// the others are runs, see <see cref="PixelRun"/>.
    /// </summary>
    public static class RunLengthMorphology
    {
        /// <summary>
        /// Apply a threshold to an image, and encode the result
        /// </summary>
        /// <param name="src">The image, with one channel</param>
        /// <param name="rlDest">The run-length encoded result</param>
        /// <param name="thresh">The threshold</param>
        /// <param name="type">Binary or BinaryInv</param>
        public static void Threshold(IInputArray src, IOutputArray rlDest, double thresh, ThresholdType type)
        {
            using (InputArray iaSrc = src.GetInputArray())
            using (OutputArray oaRlDest = rlDest.GetOutputArray())
                XImgprocInvoke.cveRlThreshold(iaSrc, oaRlDest, thresh, type);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Dilate an encoded image. The result can have pixels outside the image.
        /// </summary>
        /// <param name="rlSrc">The run-length encoded image</param>
        /// <param name="rlDest">The run-length encoded result</param>
        /// <param name="rlKernel">The run-length encoded structuring element, from GetStructuringElement or Threshold. It must have exactly one run in each of its rows.</param>
        /// <param name="anchor">The position of the anchor in the structuring element. By default its center.</param>
        public static void Dilate(IInputArray rlSrc, IOutputArray rlDest, IInputArray rlKernel, Point anchor = new Point())
        {
            using (InputArray iaRlSrc = rlSrc.GetInputArray())
            using (InputArray iaRlKernel = rlKernel.GetInputArray())
            using (OutputArray oaRlDest = rlDest.GetOutputArray())
                XImgprocInvoke.cveRlDilate(iaRlSrc, oaRlDest, iaRlKernel, ref anchor);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Erode an encoded image
        /// </summary>
        /// <param name="rlSrc">The run-length encoded image</param>
        /// <param name="rlDest">The run-length encoded result</param>
        /// <param name="rlKernel">The run-length encoded structuring element, from GetStructuringElement or Threshold. It must have exactly one run in each of its rows.</param>
        /// <param name="boundaryOn">If true, the pixels outside the image are foreground, so that the erosion does not start at the border</param>
        /// <param name="anchor">The position of the anchor in the structuring element. By default its center.</param>
        public static void Erode(IInputArray rlSrc, IOutputArray rlDest, IInputArray rlKernel, bool boundaryOn = true, Point anchor = new Point())
        {
            using (InputArray iaRlSrc = rlSrc.GetInputArray())
            using (InputArray iaRlKernel = rlKernel.GetInputArray())
            using (OutputArray oaRlDest = rlDest.GetOutputArray())
                XImgprocInvoke.cveRlErode(iaRlSrc, oaRlDest, iaRlKernel, boundaryOn, ref anchor);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Apply a morphological operation to an encoded image
        /// </summary>
        /// <param name="rlSrc">The run-length encoded image</param>
        /// <param name="rlDest">The run-length encoded result</param>
        /// <param name="op">The operation. All of them are supported, except HitMiss.</param>
        /// <param name="rlKernel">The run-length encoded structuring element, from GetStructuringElement or Threshold. It must have exactly one run in each of its rows.</param>
        /// <param name="boundaryOnForErosion">If true, the pixels outside the image are foreground, so that the erosion does not start at the border</param>
        /// <param name="anchor">The position of the anchor in the structuring element. By default its center.</param>
        public static void MorphologyEx(IInputArray rlSrc, IOutputArray rlDest, MorphOp op, IInputArray rlKernel, bool boundaryOnForErosion = true, Point anchor = new Point())
        {
            using (InputArray iaRlSrc = rlSrc.GetInputArray())
            using (InputArray iaRlKernel = rlKernel.GetInputArray())
            using (OutputArray oaRlDest = rlDest.GetOutputArray())
                XImgprocInvoke.cveRlMorphologyEx(iaRlSrc, oaRlDest, op, iaRlKernel, boundaryOnForErosion, ref anchor);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Get an encoded structuring element
        /// </summary>
        /// <param name="shape">The shape of the element</param>
        /// <param name="ksize">The size of the element</param>
        /// <param name="rlDest">The encoded element. Its center is at (0, 0).</param>
        public static void GetStructuringElement(MorphShapes shape, Size ksize, IOutputArray rlDest)
        {
            using (OutputArray oaRlDest = rlDest.GetOutputArray())
                XImgprocInvoke.cveRlGetStructuringElement(shape, ref ksize, oaRlDest);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Draw an encoded image on another image
        /// </summary>
        /// <param name="image">The image to draw on, with one channel</param>
        /// <param name="rlSrc">The run-length encoded image</param>
        /// <param name="value">The value of the pixels</param>
        public static void Paint(IInputOutputArray image, IInputArray rlSrc, MCvScalar value)
        {
            using (InputOutputArray ioaImage = image.GetInputOutputArray())
            using (InputArray iaRlSrc = rlSrc.GetInputArray())
                XImgprocInvoke.cveRlPaint(ioaImage, iaRlSrc, ref value);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Check if the other functions can use an encoded structuring element
        /// </summary>
        /// <param name="rlStructuringElement">The encoded structuring element</param>
        /// <returns>True if the element has exactly one run in each of its rows</returns>
        public static bool IsRLMorphologyPossible(IInputArray rlStructuringElement)
        {
            bool result;
            using (InputArray iaRlStructuringElement = rlStructuringElement.GetInputArray())
                result = XImgprocInvoke.cveRlIsRLMorphologyPossible(iaRlStructuringElement);
            CvInvoke.CheckError();
            return result;
        }

        /// <summary>
        /// Create an encoded image from its runs
        /// </summary>
        /// <param name="runs">The runs, in any order. Runs that touch each other are merged.</param>
        /// <param name="rlDest">The encoded image</param>
        /// <param name="size">The size of the image. By default, it is computed from the runs.</param>
        public static void CreateRLEImage(PixelRun[] runs, IOutputArray rlDest, Size size = new Size())
        {
            GCHandle handle = GCHandle.Alloc(runs, GCHandleType.Pinned);
            try
            {
                using (OutputArray oaRlDest = rlDest.GetOutputArray())
                    XImgprocInvoke.cveRlCreateRLEImage(handle.AddrOfPinnedObject(), runs.Length, oaRlDest, ref size);
            }
            finally
            {
                handle.Free();
            }
            CvInvoke.CheckError();
        }
    }

    /// <summary>
    /// Provide interfaces to the Open CV functions
    /// </summary>
    public static partial class XImgprocInvoke
    {
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveRlThreshold(IntPtr src, IntPtr rlDest, double thresh, ThresholdType type);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveRlDilate(IntPtr rlSrc, IntPtr rlDest, IntPtr rlKernel, ref Point anchor);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveRlErode(IntPtr rlSrc, IntPtr rlDest, IntPtr rlKernel, [MarshalAs(CvInvoke.BoolMarshalType)] bool boundaryOn, ref Point anchor);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveRlMorphologyEx(IntPtr rlSrc, IntPtr rlDest, MorphOp op, IntPtr rlKernel, [MarshalAs(CvInvoke.BoolMarshalType)] bool boundaryOnForErosion, ref Point anchor);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveRlGetStructuringElement(MorphShapes shape, ref Size ksize, IntPtr rlDest);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveRlPaint(IntPtr image, IntPtr rlSrc, ref MCvScalar value);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        internal static extern bool cveRlIsRLMorphologyPossible(IntPtr rlStructuringElement);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveRlCreateRLEImage(IntPtr runs, int runCount, IntPtr rlDest, ref Size size);
    }
}
