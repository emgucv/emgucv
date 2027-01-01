//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------

using System;
using System.Drawing;
using System.Runtime.InteropServices;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using Emgu.Util;

namespace Emgu.CV
{
    /// <summary>
    /// Finds line segments in a grayscale image. It needs no edge detection and little tuning.
    /// </summary>
    public class LineSegmentDetector : SharedPtrObject, IAlgorithm
    {
        /// <summary>
        /// How the lines found are refined
        /// </summary>
        public enum RefineMode
        {
            /// <summary>
            /// No refinement applied
            /// </summary>
            None = 0,
            /// <summary>
            /// Standard refinement is applied. E.g. breaking arches into smaller straighter line approximations.
            /// </summary>
            Standard = 1,
            /// <summary>
            /// Advanced refinement. The number of false alarms is calculated, and lines are refined through increase of precision, decrement in size, etc.
            /// </summary>
            Advanced = 2
        }

        private IntPtr _algorithmPtr;

        /// <summary>
        /// Pointer to the unmanaged Algorithm object
        /// </summary>
        public IntPtr AlgorithmPtr { get { return _algorithmPtr; } }

        /// <summary>
        /// Create a line segment detector. The default values work well for most images.
        /// </summary>
        /// <param name="refine">The way found lines will be refined</param>
        /// <param name="scale">The scale of the image that will be used to find the lines. Range (0..1].</param>
        /// <param name="sigmaScale">Sigma for Gaussian filter. It is computed as sigma = sigmaScale/scale.</param>
        /// <param name="quant">Bound to the quantization error on the gradient norm.</param>
        /// <param name="angleThreshold">Gradient angle tolerance in degrees.</param>
        /// <param name="logEps">Detection threshold: -log10(NFA) &gt; logEps. Used only with the Advanced refinement.</param>
        /// <param name="densityThreshold">Minimal density of aligned region points in the enclosing rectangle.</param>
        /// <param name="nBins">Number of bins in pseudo-ordering of gradient modulus.</param>
        public LineSegmentDetector(
            RefineMode refine = RefineMode.Standard,
            double scale = 0.8,
            double sigmaScale = 0.6,
            double quant = 2.0,
            double angleThreshold = 22.5,
            double logEps = 0,
            double densityThreshold = 0.7,
            int nBins = 1024)
        {
            _ptr = CvInvoke.cveLineSegmentDetectorCreate(
                refine, scale, sigmaScale, quant, angleThreshold, logEps, densityThreshold, nBins, ref _algorithmPtr, ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Find the line segments in an image
        /// </summary>
        /// <param name="image">8-bit single-channel image</param>
        /// <returns>The line segments found. Their direction depends on the gradient.</returns>
        public LineSegment2DF[] Detect(IInputArray image)
        {
            using (Mat lines = new Mat())
            {
                Detect(image, lines);
                float[] values = new float[lines.Total.ToInt32() * 4];
                if (values.Length > 0)
                    lines.CopyTo(values);
                LineSegment2DF[] segments = new LineSegment2DF[values.Length / 4];
                for (int i = 0; i < segments.Length; i++)
                    segments[i] = new LineSegment2DF(
                        new PointF(values[i * 4], values[i * 4 + 1]),
                        new PointF(values[i * 4 + 2], values[i * 4 + 3]));
                return segments;
            }
        }

        /// <summary>
        /// Find the line segments in an image
        /// </summary>
        /// <param name="image">8-bit single-channel image</param>
        /// <param name="lines">The line segments found, a vector of 4 float values for each line: x1, y1, x2, y2. Their direction depends on the gradient.</param>
        /// <param name="width">Optional output width of each line</param>
        /// <param name="precision">Optional output precision of each line</param>
        /// <param name="nfa">Optional output number of false alarms of each line, as -log10(NFA). The bigger the value, the better the detection. Only set with the Advanced refinement.</param>
        public void Detect(IInputArray image, IOutputArray lines, IOutputArray width = null, IOutputArray precision = null, IOutputArray nfa = null)
        {
            using (InputArray iaImage = image.GetInputArray())
            using (OutputArray oaLines = lines.GetOutputArray())
            using (OutputArray oaWidth = width == null ? OutputArray.GetEmpty() : width.GetOutputArray())
            using (OutputArray oaPrecision = precision == null ? OutputArray.GetEmpty() : precision.GetOutputArray())
            using (OutputArray oaNfa = nfa == null ? OutputArray.GetEmpty() : nfa.GetOutputArray())
                CvInvoke.cveLineSegmentDetectorDetect(_ptr, iaImage, oaLines, oaWidth, oaPrecision, oaNfa);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Draw line segments on an image, in red
        /// </summary>
        /// <param name="image">The image to draw on, with 1 or 3 channels. An image with 1 channel is converted to 3 channels.</param>
        /// <param name="lines">The lines from Detect</param>
        public void DrawSegments(IInputOutputArray image, IInputArray lines)
        {
            using (InputOutputArray ioaImage = image.GetInputOutputArray())
            using (InputArray iaLines = lines.GetInputArray())
                CvInvoke.cveLineSegmentDetectorDrawSegments(_ptr, ioaImage, iaLines);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Compare two groups of lines
        /// </summary>
        /// <param name="size">The size of the image where the lines were found</param>
        /// <param name="lines1">The first group of lines</param>
        /// <param name="lines2">The second group of lines</param>
        /// <param name="image">Optional 8-bit image with 3 channels. The first group is drawn on it in blue, and the second one in red.</param>
        /// <returns>The number of pixels that are only part of one of the groups</returns>
        public int CompareSegments(Size size, IInputArray lines1, IInputArray lines2, IInputOutputArray image = null)
        {
            using (InputArray iaLines1 = lines1.GetInputArray())
            using (InputArray iaLines2 = lines2.GetInputArray())
            using (InputOutputArray ioaImage = image == null ? InputOutputArray.GetEmpty() : image.GetInputOutputArray())
            {
                int result = CvInvoke.cveLineSegmentDetectorCompareSegments(_ptr, ref size, iaLines1, iaLines2, ioaImage);
                CvInvoke.CheckError();
                return result;
            }
        }

        /// <summary>
        /// Release the unmanaged memory associated with this object
        /// </summary>
        protected override void DisposeObject()
        {
            if (_sharedPtr != IntPtr.Zero)
            {
                CvInvoke.cveLineSegmentDetectorRelease(ref _sharedPtr);
                _ptr = IntPtr.Zero;
                _algorithmPtr = IntPtr.Zero;
            }
        }
    }

    public static partial class CvInvoke
    {
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveLineSegmentDetectorCreate(
            LineSegmentDetector.RefineMode refine,
            double scale,
            double sigmaScale,
            double quant,
            double angTh,
            double logEps,
            double densityTh,
            int nBins,
            ref IntPtr algorithm,
            ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveLineSegmentDetectorRelease(ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveLineSegmentDetectorDetect(IntPtr detector, IntPtr image, IntPtr lines, IntPtr width, IntPtr prec, IntPtr nfa);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveLineSegmentDetectorDrawSegments(IntPtr detector, IntPtr image, IntPtr lines);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveLineSegmentDetectorCompareSegments(IntPtr detector, ref Size size, IntPtr lines1, IntPtr lines2, IntPtr image);
    }
}
