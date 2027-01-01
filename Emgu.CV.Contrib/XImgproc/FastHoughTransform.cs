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

namespace Emgu.CV.XImgproc
{
    /// <summary>
    /// The angles that a fast Hough transform uses, in degrees
    /// </summary>
    public enum HoughAngleRange
    {
        /// <summary>
        /// From 0 to 45
        /// </summary>
        From0To45 = 0,

        /// <summary>
        /// From 45 to 90
        /// </summary>
        From45To90 = 1,

        /// <summary>
        /// From 90 to 135
        /// </summary>
        From90To135 = 2,

        /// <summary>
        /// From 315 to 0
        /// </summary>
        From315To0 = 3,

        /// <summary>
        /// From 315 to 45. Only for HoughPoint2Line.
        /// </summary>
        From315To45 = 4,

        /// <summary>
        /// From 45 to 135. Only for HoughPoint2Line.
        /// </summary>
        From45To135 = 5,

        /// <summary>
        /// From 315 to 135, all the directions
        /// </summary>
        From315To135 = 6,

        /// <summary>
        /// Around the horizontal direction
        /// </summary>
        CenteredHorizontal = 7,

        /// <summary>
        /// Around the vertical direction
        /// </summary>
        CenteredVertical = 8
    }

    /// <summary>
    /// How a fast Hough transform combines the pixels of a line
    /// </summary>
    public enum HoughOperation
    {
        /// <summary>
        /// The minimum
        /// </summary>
        Min = 0,

        /// <summary>
        /// The maximum
        /// </summary>
        Max = 1,

        /// <summary>
        /// The sum
        /// </summary>
        Add = 2,

        /// <summary>
        /// The mean
        /// </summary>
        Average = 3
    }

    /// <summary>
    /// If a fast Hough transform shifts its result
    /// </summary>
    public enum HoughDeskew
    {
        /// <summary>
        /// Do not shift the result
        /// </summary>
        Raw = 0,

        /// <summary>
        /// Shift the rows so that the lines of the image give a connected area
        /// </summary>
        Deskew = 1
    }

    public static partial class XImgprocInvoke
    {
        /// <summary>
        /// Fast Hough transform
        /// </summary>
        /// <param name="src">The image</param>
        /// <param name="dst">The result. Each pixel is a line of the image.</param>
        /// <param name="dstMatDepth">The depth of the result</param>
        /// <param name="angleRange">The angles of the lines</param>
        /// <param name="op">How to combine the pixels of a line</param>
        /// <param name="makeSkew">If the result is shifted</param>
        public static void FastHoughTransform(IInputArray src, IOutputArray dst, DepthType dstMatDepth, HoughAngleRange angleRange = HoughAngleRange.From315To135, HoughOperation op = HoughOperation.Add, HoughDeskew makeSkew = HoughDeskew.Deskew)
        {
            using (InputArray iaSrc = src.GetInputArray())
            using (OutputArray oaDst = dst.GetOutputArray())
                cveFastHoughTransform(iaSrc, oaDst, dstMatDepth, angleRange, op, makeSkew);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Get the line in the image that belongs to a point in the result of FastHoughTransform
        /// </summary>
        /// <param name="houghPoint">The point in the result</param>
        /// <param name="srcSize">The size of the image</param>
        /// <param name="angleRange">The same value as for FastHoughTransform</param>
        /// <param name="makeSkew">The same value as for FastHoughTransform</param>
        /// <param name="ignoreBorders">If true, the ends of the line can be outside the image. If false, the line is cut at the borders, and a point that does not belong to any line is an error.</param>
        /// <returns>The line</returns>
        public static LineSegment2D HoughPoint2Line(Point houghPoint, Size srcSize, HoughAngleRange angleRange = HoughAngleRange.From315To135, HoughDeskew makeSkew = HoughDeskew.Deskew, bool ignoreBorders = true)
        {
            Point p1 = new Point();
            Point p2 = new Point();
            cveHoughPoint2Line(ref houghPoint, ref srcSize, angleRange, makeSkew, ignoreBorders ? 1 : 0, ref p1, ref p2);
            CvInvoke.CheckError();
            return new LineSegment2D(p1, p2);
        }

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveFastHoughTransform(IntPtr src, IntPtr dst, DepthType dstMatDepth, HoughAngleRange angleRange, HoughOperation op, HoughDeskew makeSkew);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveHoughPoint2Line(ref Point houghPoint, ref Size srcSize, HoughAngleRange angleRange, HoughDeskew makeSkew, int rules, ref Point p1, ref Point p2);
    }
}
