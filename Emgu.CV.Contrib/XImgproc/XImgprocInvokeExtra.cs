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
    public static partial class XImgprocInvoke
    {
        /// <summary>
        /// Find ellipses in an image. This is fast, and works for images with overlapping ellipses.
        /// </summary>
        /// <param name="image">The image, 8-bit with 1 or 3 channels</param>
        /// <param name="ellipses">One element for each ellipse. Floating point values with 6 channels, x and y of the center, the two radii, the score and the angle in radians.</param>
        /// <param name="scoreThreshold">The minimum score of an ellipse</param>
        /// <param name="reliabilityThreshold">The minimum reliability of an ellipse</param>
        /// <param name="centerDistanceThreshold">The maximum distance between the centers of the arcs of an ellipse, as a part of the diagonal of the image</param>
        public static void FindEllipses(IInputArray image, IOutputArray ellipses, float scoreThreshold = 0.7f, float reliabilityThreshold = 0.5f, float centerDistanceThreshold = 0.05f)
        {
            using (InputArray iaImage = image.GetInputArray())
            using (OutputArray oaEllipses = ellipses.GetOutputArray())
                cveFindEllipses(iaImage, oaEllipses, scoreThreshold, reliabilityThreshold, centerDistanceThreshold);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Resample a closed contour, so that all its points have the same distance
        /// </summary>
        /// <param name="src">The contour, as one row or column of points</param>
        /// <param name="dst">The new contour, one column of floating point values with 2 channels</param>
        /// <param name="nbElt">The number of points of the new contour</param>
        public static void ContourSampling(IInputArray src, IOutputArray dst, int nbElt)
        {
            using (InputArray iaSrc = src.GetInputArray())
            using (OutputArray oaDst = dst.GetOutputArray())
                cveContourSampling(iaSrc, oaDst, nbElt);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Compute the Fourier descriptors of a closed contour
        /// </summary>
        /// <param name="src">The contour, as one row or column of points</param>
        /// <param name="dst">The descriptors, one column with 2 channels</param>
        /// <param name="nbElt">The number of points that the contour is resampled to. By default, the next number that is fast to compute.</param>
        /// <param name="nbFD">The number of descriptors to return, which must be even. By default all of them. If you set it, the result does not have the first descriptor, which is the center of the contour.</param>
        public static void FourierDescriptor(IInputArray src, IOutputArray dst, int nbElt = -1, int nbFD = -1)
        {
            using (InputArray iaSrc = src.GetInputArray())
            using (OutputArray oaDst = dst.GetOutputArray())
                cveFourierDescriptor(iaSrc, oaDst, nbElt, nbFD);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Transform a contour or its Fourier descriptors
        /// </summary>
        /// <param name="src">The contour, or its Fourier descriptors</param>
        /// <param name="t">The transformation, from ContourFitting.EstimateTransformation</param>
        /// <param name="dst">The points of the new contour</param>
        /// <param name="fdContour">If true, <paramref name="src"/> has Fourier descriptors</param>
        public static void TransformFD(IInputArray src, IInputArray t, IOutputArray dst, bool fdContour = true)
        {
            using (InputArray iaSrc = src.GetInputArray())
            using (InputArray iaT = t.GetInputArray())
            using (OutputArray oaDst = dst.GetOutputArray())
                cveTransformFD(iaSrc, iaT, oaDst, fdContour);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Convert a color image to a quaternion image
        /// </summary>
        /// <param name="img">The image with 3 channels. 8-bit or floating point.</param>
        /// <param name="qimg">Quaternion image, 64-bit floating point with 4 channels</param>
        public static void CreateQuaternionImage(IInputArray img, IOutputArray qimg)
        {
            using (InputArray iaImg = img.GetInputArray())
            using (OutputArray oaQimg = qimg.GetOutputArray())
                cveCreateQuaternionImage(iaImg, oaQimg);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Compute the conjugate of each quaternion
        /// </summary>
        /// <param name="qimg">Quaternion image, 64-bit floating point with 4 channels. It can also be 32-bit.</param>
        /// <param name="qcimg">The result</param>
        public static void Qconj(IInputArray qimg, IOutputArray qcimg)
        {
            using (InputArray iaQimg = qimg.GetInputArray())
            using (OutputArray oaQcimg = qcimg.GetOutputArray())
                cveQconj(iaQimg, oaQcimg);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Divide each quaternion by its modulus
        /// </summary>
        /// <param name="qimg">Quaternion image, 64-bit floating point with 4 channels</param>
        /// <param name="qnimg">The result</param>
        public static void Qunitary(IInputArray qimg, IOutputArray qnimg)
        {
            using (InputArray iaQimg = qimg.GetInputArray())
            using (OutputArray oaQnimg = qnimg.GetOutputArray())
                cveQunitary(iaQimg, oaQnimg);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Multiply the quaternions of two images
        /// </summary>
        /// <param name="src1">Quaternion image, 64-bit floating point with 4 channels</param>
        /// <param name="src2">Quaternion image, 64-bit floating point with 4 channels. One of the images can have a single pixel.</param>
        /// <param name="dst">The result</param>
        public static void Qmultiply(IInputArray src1, IInputArray src2, IOutputArray dst)
        {
            using (InputArray iaSrc1 = src1.GetInputArray())
            using (InputArray iaSrc2 = src2.GetInputArray())
            using (OutputArray oaDst = dst.GetOutputArray())
                cveQmultiply(iaSrc1, iaSrc2, oaDst);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Discrete Fourier transform of a quaternion image
        /// </summary>
        /// <param name="img">Quaternion image, 64-bit floating point with 4 channels. The width and the height must be sizes from CvInvoke.GetOptimalDFTSize.</param>
        /// <param name="qimg">The result</param>
        /// <param name="flags">Forward or Inverse</param>
        /// <param name="sideLeft">If true, the hypercomplex exponential is multiplied on the left</param>
        public static void Qdft(IInputArray img, IOutputArray qimg, DxtType flags, bool sideLeft)
        {
            using (InputArray iaImg = img.GetInputArray())
            using (OutputArray oaQimg = qimg.GetOutputArray())
                cveQdft(iaImg, oaQimg, flags, sideLeft);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Find a color template in a color image
        /// </summary>
        /// <param name="img">The image with 3 channels</param>
        /// <param name="templ">The template with 3 channels</param>
        /// <param name="result">How well the template matches at each position. It can be larger than the image. The positions are counted from the right and the bottom, so for a maximum at (x, y) the template is at (result.Width - x, result.Height - y), modulo the size.</param>
        public static void ColorMatchTemplate(IInputArray img, IInputArray templ, IOutputArray result)
        {
            using (InputArray iaImg = img.GetInputArray())
            using (InputArray iaTempl = templ.GetInputArray())
            using (OutputArray oaResult = result.GetOutputArray())
                cveColorMatchTemplate(iaImg, iaTempl, oaResult);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Smooth an image, but keep its edges
        /// </summary>
        /// <param name="src">The image, 8-bit with 3 channels</param>
        /// <param name="dst">The result</param>
        /// <param name="d">The size of the neighborhood of each pixel, at least 3</param>
        /// <param name="threshold">The largest color difference inside an area that is not an edge. Usually from 20 to 50.</param>
        public static void EdgePreservingFilter(IInputArray src, IOutputArray dst, int d, double threshold)
        {
            using (InputArray iaSrc = src.GetInputArray())
            using (OutputArray oaDst = dst.GetOutputArray())
                cveXimgprocEdgePreservingFilter(iaSrc, oaDst, d, threshold);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Compute the affine transformation that normalizes the position, the size, the rotation and the skew of the shape in an image
        /// </summary>
        /// <param name="image">The image, with one channel</param>
        /// <param name="t">The transformation, 2x3 and 64-bit floating point. Use it with CvInvoke.WarpAffine.</param>
        public static void PeiLinNormalization(IInputArray image, IOutputArray t)
        {
            using (InputArray iaImage = image.GetInputArray())
            using (OutputArray oaT = t.GetOutputArray())
                cvePeiLinNormalization(iaImage, oaT);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Fast bilateral solver. It makes an image smooth, except at the edges of a guide image, and uses a confidence for each pixel.
        /// It is only available if Open CV was built with Eigen.
        /// </summary>
        /// <param name="guide">The guide image. 8-bit with 1 or 3 channels.</param>
        /// <param name="src">The image to filter, with up to 4 channels</param>
        /// <param name="confidence">The confidence of each pixel, with one channel. From 0 to 255 for an 8-bit image, and from 0 to 1 for a floating point one.</param>
        /// <param name="dst">The result</param>
        /// <param name="sigmaSpatial">The bandwidth in space, in pixels</param>
        /// <param name="sigmaLuma">The bandwidth of the brightness</param>
        /// <param name="sigmaChroma">The bandwidth of the color. Not used for a guide with one channel.</param>
        /// <param name="lambda">How smooth the result is</param>
        /// <param name="numIter">The number of iterations of the solver</param>
        /// <param name="maxTol">The solver stops when the error is less than this</param>
        public static void FastBilateralSolverFilter(IInputArray guide, IInputArray src, IInputArray confidence, IOutputArray dst, double sigmaSpatial = 8, double sigmaLuma = 8, double sigmaChroma = 8, double lambda = 128.0, int numIter = 25, double maxTol = 1e-5)
        {
            using (InputArray iaGuide = guide.GetInputArray())
            using (InputArray iaSrc = src.GetInputArray())
            using (InputArray iaConfidence = confidence.GetInputArray())
            using (OutputArray oaDst = dst.GetOutputArray())
                cveFastBilateralSolverFilter(iaGuide, iaSrc, iaConfidence, oaDst, sigmaSpatial, sigmaLuma, sigmaChroma, lambda, numIter, maxTol);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Make a disparity map visible
        /// </summary>
        /// <param name="src">The disparity map, 16-bit signed or floating point, in units of 1/16 pixel</param>
        /// <param name="dst">The 8-bit image</param>
        /// <param name="scale">The values are multiplied by this</param>
        public static void GetDisparityVis(IInputArray src, IOutputArray dst, double scale = 1.0)
        {
            using (InputArray iaSrc = src.GetInputArray())
            using (OutputArray oaDst = dst.GetOutputArray())
                cveGetDisparityVis(iaSrc, oaDst, scale);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Read a correct disparity map from an image of the MPI-Sintel or the Middlebury data set
        /// </summary>
        /// <param name="srcPath">The name of the file</param>
        /// <param name="dst">The disparity map, 16-bit signed in units of 1/16 pixel</param>
        /// <returns>False if the file could not be read</returns>
        public static bool ReadGT(String srcPath, IOutputArray dst)
        {
            bool success;
            using (CvString csSrcPath = new CvString(srcPath))
            using (OutputArray oaDst = dst.GetOutputArray())
                success = cveReadGT(csSrcPath, oaDst);
            CvInvoke.CheckError();
            return success;
        }

        /// <summary>
        /// Compute the mean square error of a disparity map
        /// </summary>
        /// <param name="gt">The correct disparity map</param>
        /// <param name="src">The disparity map to check</param>
        /// <param name="roi">The area to check</param>
        /// <returns>The mean square error</returns>
        public static double ComputeMSE(IInputArray gt, IInputArray src, Rectangle roi)
        {
            double result;
            using (InputArray iaGt = gt.GetInputArray())
            using (InputArray iaSrc = src.GetInputArray())
                result = cveComputeMSE(iaGt, iaSrc, ref roi);
            CvInvoke.CheckError();
            return result;
        }

        /// <summary>
        /// Compute how many pixels of a disparity map are wrong
        /// </summary>
        /// <param name="gt">The correct disparity map</param>
        /// <param name="src">The disparity map to check</param>
        /// <param name="roi">The area to check</param>
        /// <param name="thresh">A pixel is wrong if its error is at least this, in units of 1/16 pixel</param>
        /// <returns>The part of the wrong pixels, in percent</returns>
        public static double ComputeBadPixelPercent(IInputArray gt, IInputArray src, Rectangle roi, int thresh = 24)
        {
            double result;
            using (InputArray iaGt = gt.GetInputArray())
            using (InputArray iaSrc = src.GetInputArray())
                result = cveComputeBadPixelPercent(iaGt, iaSrc, ref roi, thresh);
            CvInvoke.CheckError();
            return result;
        }

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveFindEllipses(IntPtr image, IntPtr ellipses, float scoreThreshold, float reliabilityThreshold, float centerDistanceThreshold);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveContourSampling(IntPtr src, IntPtr dst, int nbElt);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveFourierDescriptor(IntPtr src, IntPtr dst, int nbElt, int nbFD);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTransformFD(IntPtr src, IntPtr t, IntPtr dst, [MarshalAs(CvInvoke.BoolMarshalType)] bool fdContour);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveCreateQuaternionImage(IntPtr img, IntPtr qimg);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveQconj(IntPtr qimg, IntPtr qcimg);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveQunitary(IntPtr qimg, IntPtr qnimg);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveQmultiply(IntPtr src1, IntPtr src2, IntPtr dst);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveQdft(IntPtr img, IntPtr qimg, DxtType flags, [MarshalAs(CvInvoke.BoolMarshalType)] bool sideLeft);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveColorMatchTemplate(IntPtr img, IntPtr templ, IntPtr result);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveXimgprocEdgePreservingFilter(IntPtr src, IntPtr dst, int d, double threshold);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cvePeiLinNormalization(IntPtr image, IntPtr t);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveFastBilateralSolverFilter(IntPtr guide, IntPtr src, IntPtr confidence, IntPtr dst, double sigmaSpatial, double sigmaLuma, double sigmaChroma, double lambda, int numIter, double maxTol);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveGetDisparityVis(IntPtr src, IntPtr dst, double scale);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        internal static extern bool cveReadGT(IntPtr srcPath, IntPtr dst);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern double cveComputeMSE(IntPtr gt, IntPtr src, ref Rectangle roi);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern double cveComputeBadPixelPercent(IntPtr gt, IntPtr src, ref Rectangle roi, int thresh);
    }
}
