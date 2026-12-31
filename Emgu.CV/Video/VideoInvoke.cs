//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------

using System;
using System.Runtime.InteropServices;
using System.Drawing;
using Emgu.CV.Structure;
using Emgu.CV.Util;

namespace Emgu.CV
{
    public static partial class CvInvoke
    {
        /// <summary>
        /// Implements CAMSHIFT object tracking algorithm ([Bradski98]). First, it finds an object center using cvMeanShift and, after that, calculates the object size and orientation. 
        /// </summary>
        /// <param name="probImage">Back projection of object histogram </param>
        /// <param name="window">Initial search window</param>
        /// <param name="criteria">Criteria applied to determine when the window search should be finished</param>
        /// <returns>Circumscribed box for the object, contains object size and orientation</returns>
        public static RotatedRect CamShift(
           IInputArray probImage,
           ref Rectangle window,
           MCvTermCriteria criteria)
        {
            RotatedRect box = new RotatedRect();
            using (InputArray iaProbImage = probImage.GetInputArray())
            {
                cveCamShift(iaProbImage, ref window, ref criteria, ref box);
            }
            CheckError();
            return box;
        }

        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveCamShift(
           IntPtr probImage,
           ref Rectangle window,
           ref MCvTermCriteria criteria,
           ref RotatedRect box);

        /// <summary>
        /// Iterates to find the object center given its back projection and initial position of search window. The iterations are made until the search window center moves by less than the given value and/or until the function has done the maximum number of iterations. 
        /// </summary>
        /// <param name="probImage">Back projection of object histogram</param>
        /// <param name="window">Initial search window</param>
        /// <param name="criteria">Criteria applied to determine when the window search should be finished. </param>
        /// <returns>The number of iterations made</returns>
        public static int MeanShift(
           IInputArray probImage,
           ref Rectangle window,
           MCvTermCriteria criteria)
        {
            int result;
            using (InputArray iaProbImage = probImage.GetInputArray())
                result = cveMeanShift(iaProbImage, ref window, ref criteria);
            CheckError();
            return result;
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern int cveMeanShift(
           IntPtr probImage,
           ref Rectangle window,
           ref MCvTermCriteria criteria);

        /// <summary>
        /// Constructs the image pyramid which can be passed to calcOpticalFlowPyrLK.
        /// </summary>
        /// <param name="img">8-bit input image.</param>
        /// <param name="pyramid">Output pyramid.</param>
        /// <param name="winSize">Window size of optical flow algorithm. Must be not less than winSize argument of calcOpticalFlowPyrLK. It is needed to calculate required padding for pyramid levels.</param>
        /// <param name="maxLevel">0-based maximal pyramid level number.</param>
        /// <param name="withDerivatives">Set to precompute gradients for the every pyramid level. If pyramid is constructed without the gradients then calcOpticalFlowPyrLK will calculate them internally.</param>
        /// <param name="pyrBorder">The border mode for pyramid layers.</param>
        /// <param name="derivBorder">The border mode for gradients.</param>
        /// <param name="tryReuseInputImage">put ROI of input image into the pyramid if possible. You can pass false to force data copying.</param>
        /// <returns>Number of levels in constructed pyramid. Can be less than maxLevel.</returns>
        public static int BuildOpticalFlowPyramid(
            IInputArray img,
            IOutputArrayOfArrays pyramid,
            Size winSize,
            int maxLevel,
            bool withDerivatives = true,
            CvEnum.BorderType pyrBorder = CvEnum.BorderType.Reflect101,
            CvEnum.BorderType derivBorder = CvEnum.BorderType.Constant,
            bool tryReuseInputImage = true)
        {
            int result;
            using (InputArray iaImage = img.GetInputArray())
            using (OutputArray oaPyramid = pyramid.GetOutputArray())
            {
                result = cveBuildOpticalFlowPyramid(iaImage, oaPyramid, ref winSize, maxLevel, withDerivatives, pyrBorder, derivBorder, tryReuseInputImage);
            }
            CheckError();
            return result;
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern int cveBuildOpticalFlowPyramid(
            IntPtr img,
            IntPtr pyramid,
            ref Size winSize,
            int maxLevel,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool withDerivatives,
            CvEnum.BorderType pyrBorder,
            CvEnum.BorderType derivBorder,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool tryReuseInputImage);

        #region motion history
        /// <summary>
        /// Updates the motion history image as following:
        /// mhi(x,y)=timestamp  if silhouette(x,y)!=0
        ///         0          if silhouette(x,y)=0 and mhi(x,y)&lt;timestamp-duration
        ///         mhi(x,y)   otherwise
        /// That is, MHI pixels where motion occurs are set to the current timestamp, while the pixels where motion happened far ago are cleared. 
        /// </summary>
        /// <param name="silhouette">Silhouette mask that has non-zero pixels where the motion occurs. </param>
        /// <param name="mhi">Motion history image, that is updated by the function (single-channel, 32-bit floating-point) </param>
        /// <param name="timestamp">Current time in milliseconds or other units. </param>
        /// <param name="duration">Maximal duration of motion track in the same units as timestamp. </param>
        public static void UpdateMotionHistory(IInputArray silhouette, IInputOutputArray mhi, double timestamp, double duration)
        {
            using (InputArray iaSilhouette = silhouette.GetInputArray())
            using (InputOutputArray ioaMhi = mhi.GetInputOutputArray())
                cveUpdateMotionHistory(iaSilhouette, ioaMhi, timestamp, duration);
            CvInvoke.CheckError();
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveUpdateMotionHistory(
            IntPtr silhouette,
            IntPtr mhi,
            double timestamp,
            double duration);

        /// <summary>
        /// Calculates the derivatives Dx and Dy of mhi and then calculates gradient orientation as:
        ///orientation(x,y)=arctan(Dy(x,y)/Dx(x,y))
        ///where both Dx(x,y)' and Dy(x,y)' signs are taken into account (as in cvCartToPolar function). After that mask is filled to indicate where the orientation is valid (see delta1 and delta2 description). 
        /// </summary>
        /// <param name="mhi">Motion history image</param>
        /// <param name="mask">Mask image; marks pixels where motion gradient data is correct. Output parameter.</param>
        /// <param name="orientation">Motion gradient orientation image; contains angles from 0 to ~360. </param>
        /// <param name="delta1">The function finds minimum (m(x,y)) and maximum (M(x,y)) mhi values over each pixel (x,y) neihborhood and assumes the gradient is valid only if min(delta1,delta2) &lt;= M(x,y)-m(x,y) &lt;= max(delta1,delta2). </param>
        /// <param name="delta2">The function finds minimum (m(x,y)) and maximum (M(x,y)) mhi values over each pixel (x,y) neihborhood and assumes the gradient is valid only if min(delta1,delta2) &lt;= M(x,y)-m(x,y) &lt;= max(delta1,delta2).</param>
        /// <param name="apertureSize">Aperture size of derivative operators used by the function: CV_SCHARR, 1, 3, 5 or 7 (see cvSobel). </param>
        public static void CalcMotionGradient(
           IInputArray mhi,
           IOutputArray mask,
           IOutputArray orientation,
           double delta1,
           double delta2,
           int apertureSize = 3)
        {
            using (InputArray iaMhi = mhi.GetInputArray())
            using (OutputArray oaMask = mask.GetOutputArray())
            using (OutputArray oaOrientation = orientation.GetOutputArray())
                cveCalcMotionGradient(iaMhi, oaMask, oaOrientation, delta1, delta2, apertureSize);
            CvInvoke.CheckError();
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveCalcMotionGradient(
            IntPtr mhi,
            IntPtr mask,
            IntPtr orientation,
            double delta1,
            double delta2,
            int apertureSize);

        /// <summary>
        /// Finds all the motion segments and marks them in segMask with individual values each (1,2,...). It also returns a sequence of CvConnectedComp structures, one per each motion components. After than the motion direction for every component can be calculated with cvCalcGlobalOrientation using extracted mask of the particular component (using cvCmp) 
        /// </summary>
        /// <param name="mhi">Motion history image</param>
        /// <param name="segMask">Image where the mask found should be stored, single-channel, 32-bit floating-point</param>
        /// <param name="timestamp">Current time in milliseconds or other units</param>
        /// <param name="segThresh">Segmentation threshold; recommended to be equal to the interval between motion history "steps" or greater</param>
        /// <param name="boundingRects">Vector containing ROIs of motion connected components.</param>
        public static void SegmentMotion(
           IInputArray mhi,
           IOutputArray segMask,
           VectorOfRect boundingRects,
           double timestamp,
           double segThresh)
        {
            using (InputArray iaMhi = mhi.GetInputArray())
            using (OutputArray oaSegMask = segMask.GetOutputArray())
            {
                cveSegmentMotion(iaMhi, oaSegMask, boundingRects, timestamp, segThresh);
            }
            CvInvoke.CheckError();
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveSegmentMotion(
            IntPtr mhi,
            IntPtr segMask,
            IntPtr boundingRects,
            double timestamp,
            double segThresh);

        /// <summary>
        /// Calculates the general motion direction in the selected region and returns the angle between 0 and 360. At first the function builds the orientation histogram and finds the basic orientation as a coordinate of the histogram maximum. After that the function calculates the shift relative to the basic orientation as a weighted sum of all orientation vectors: the more recent is the motion, the greater is the weight. The resultant angle is a circular sum of the basic orientation and the shift. 
        /// </summary>
        /// <param name="orientation">Motion gradient orientation image; calculated by the function cvCalcMotionGradient.</param>
        /// <param name="mask">Mask image. It may be a conjunction of valid gradient mask, obtained with cvCalcMotionGradient and mask of the region, whose direction needs to be calculated. </param>
        /// <param name="mhi">Motion history image.</param>
        /// <param name="timestamp">Current time in milliseconds or other units, it is better to store time passed to cvUpdateMotionHistory before and reuse it here, because running cvUpdateMotionHistory and cvCalcMotionGradient on large images may take some time.</param>
        /// <param name="duration">Maximal duration of motion track in milliseconds, the same as in cvUpdateMotionHistory</param>
        /// <returns>The angle</returns>
        public static double CalcGlobalOrientation(
           IInputArray orientation,
           IInputArray mask,
           IInputArray mhi,
           double timestamp,
           double duration)
        {
            using (InputArray iaOrientation = orientation.GetInputArray())
            using (InputArray iaMask = mask.GetInputArray())
            using (InputArray iaMhi = mhi.GetInputArray())
            {
                double result = cveCalcGlobalOrientation(iaOrientation, iaMask, iaMhi, timestamp, duration);
                CvInvoke.CheckError();
                return result;
            }
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern double cveCalcGlobalOrientation(IntPtr orientation, IntPtr mask, IntPtr mhi, double timestamp, double duration);
        #endregion

        #region optical flow
        /// <summary>
        /// Calculates optical flow for a sparse feature set using iterative Lucas-Kanade method in pyramids
        /// </summary>
        /// <param name="prev">First frame, at time t</param>
        /// <param name="curr">Second frame, at time t + dt </param>
        /// <param name="prevFeatures">Array of points for which the flow needs to be found</param>
        /// <param name="winSize">Size of the search window of each pyramid level</param>
        /// <param name="level">Maximal pyramid level number. If 0 , pyramids are not used (single level), if 1 , two levels are used, etc</param>
        /// <param name="criteria">Specifies when the iteration process of finding the flow for each point on each pyramid level should be stopped</param>
        /// <param name="flags">Flags</param>
        /// <param name="currFeatures">Array of 2D points containing calculated new positions of input features in the second image</param>
        /// <param name="status">Array. Every element of the array is set to 1 if the flow for the corresponding feature has been found, 0 otherwise</param>
        /// <param name="trackError">Array of double numbers containing difference between patches around the original and moved points</param>
        /// <param name="minEigThreshold">the algorithm calculates the minimum eigen value of a 2x2 normal matrix of optical flow equations (this matrix is called a spatial gradient matrix in [Bouguet00]), divided by number of pixels in a window; if this value is less than minEigThreshold, then a corresponding feature is filtered out and its flow is not processed, so it allows to remove bad points and get a performance boost.</param>
        public static void CalcOpticalFlowPyrLK(
           IInputArray prev,
           IInputArray curr,
           PointF[] prevFeatures,
           Size winSize,
           int level,
           MCvTermCriteria criteria,
           out PointF[] currFeatures,
           out Byte[] status,
           out float[] trackError,
           Emgu.CV.CvEnum.LKFlowFlag flags = CvEnum.LKFlowFlag.Default,
           double minEigThreshold = 1.0e-4)
        {
            using (Util.VectorOfPointF prevPts = new Util.VectorOfPointF())
            using (Util.VectorOfPointF nextPts = new Util.VectorOfPointF())
            using (Util.VectorOfByte statusVec = new Util.VectorOfByte())
            using (Util.VectorOfFloat errorVec = new Util.VectorOfFloat())
            {
                prevPts.Push(prevFeatures);

                CalcOpticalFlowPyrLK(
                   prev,
                   curr,
                   prevPts,
                   nextPts,
                   statusVec,
                   errorVec,
                   winSize,
                   level,
                   criteria,
                   flags,
                   minEigThreshold);
                status = statusVec.ToArray();
                trackError = errorVec.ToArray();
                currFeatures = nextPts.ToArray();
            }
        }
        /// <summary>
        /// Implements sparse iterative version of Lucas-Kanade optical flow in pyramids ([Bouguet00]). It calculates coordinates of the feature points on the current video frame given their coordinates on the previous frame. The function finds the coordinates with sub-pixel accuracy. 
        /// </summary>
        /// <remarks>Both parameters prev_pyr and curr_pyr comply with the following rules: if the image pointer is 0, the function allocates the buffer internally, calculates the pyramid, and releases the buffer after processing. Otherwise, the function calculates the pyramid and stores it in the buffer unless the flag CV_LKFLOW_PYR_A[B]_READY is set. The image should be large enough to fit the Gaussian pyramid data. After the function call both pyramids are calculated and the readiness flag for the corresponding image can be set in the next call (i.e., typically, for all the image pairs except the very first one CV_LKFLOW_PYR_A_READY is set). </remarks>
        /// <param name="prevImg">First frame, at time t. </param>
        /// <param name="nextImg">Second frame, at time t + dt .</param>
        /// <param name="prevPts">Array of points for which the flow needs to be found. </param>
        /// <param name="nextPts">Array of 2D points containing calculated new positions of input </param>
        /// <param name="winSize">Size of the search window of each pyramid level.</param>
        /// <param name="maxLevel">Maximal pyramid level number. If 0 , pyramids are not used (single level), if 1 , two levels are used, etc. </param>
        /// <param name="status">Array. Every element of the array is set to 1 if the flow for the corresponding feature has been found, 0 otherwise.</param>
        /// <param name="err">Array of double numbers containing difference between patches around the original and moved points. Optional parameter; can be NULL </param>
        /// <param name="criteria">Specifies when the iteration process of finding the flow for each point on each pyramid level should be stopped.</param>
        /// <param name="flags">Miscellaneous flags</param>
        /// <param name="minEigThreshold">the algorithm calculates the minimum eigen value of a 2x2 normal matrix of optical flow equations (this matrix is called a spatial gradient matrix in [Bouguet00]), divided by number of pixels in a window; if this value is less than minEigThreshold, then a corresponding feature is filtered out and its flow is not processed, so it allows to remove bad points and get a performance boost.</param>
        public static void CalcOpticalFlowPyrLK(
           IInputArray prevImg,
           IInputArray nextImg,
           IInputArray prevPts,
           IInputOutputArray nextPts,
           IOutputArray status,
           IOutputArray err,
           Size winSize,
           int maxLevel,
           MCvTermCriteria criteria,
           CvEnum.LKFlowFlag flags = CvEnum.LKFlowFlag.Default,
           double minEigThreshold = 1.0e-4)
        {
            using (InputArray iaPrevImg = prevImg.GetInputArray())
            using (InputArray iaNextImg = nextImg.GetInputArray())
            using (InputArray iaPrevPts = prevPts.GetInputArray())
            using (InputOutputArray ioaNextPts = nextPts.GetInputOutputArray())
            using (OutputArray oaStatus = status.GetOutputArray())
            using (OutputArray oaErr = err.GetOutputArray())
                cveCalcOpticalFlowPyrLK(iaPrevImg, iaNextImg, iaPrevPts, ioaNextPts, oaStatus, oaErr, ref winSize, maxLevel, ref criteria, flags, minEigThreshold);
            CheckError();
        }

        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveCalcOpticalFlowPyrLK(
           IntPtr prevImg,
           IntPtr nextImg,
           IntPtr prevPts,
           IntPtr nextPts,
           IntPtr status,
           IntPtr err,
           ref Size winSize,
           int maxLevel,
           ref MCvTermCriteria criteria,
           CvEnum.LKFlowFlag flags,
           double minEigenThreshold);

        /*
        /// <summary>
        /// Computes dense optical flow using Gunnar Farneback's algorithm
        /// </summary>
        /// <param name="prev0">The first 8-bit single-channel input image</param>
        /// <param name="next0">The second input image of the same size and the same type as prevImg</param>
        /// <param name="flowX">The computed flow image for x-velocity; will have the same size as prevImg</param>
        /// <param name="flowY">The computed flow image for y-velocity; will have the same size as prevImg</param>
        /// <param name="pyrScale">Specifies the image scale (!1) to build the pyramids for each image. pyrScale=0.5 means the classical pyramid, where each next layer is twice smaller than the previous</param>
        /// <param name="levels">The number of pyramid layers, including the initial image. levels=1 means that no extra layers are created and only the original images are used</param>
        /// <param name="winSize">The averaging window size; The larger values increase the algorithm robustness to image noise and give more chances for fast motion detection, but yield more blurred motion field</param>
        /// <param name="iterations">The number of iterations the algorithm does at each pyramid level</param>
        /// <param name="polyN">Size of the pixel neighborhood used to find polynomial expansion in each pixel. The larger values mean that the image will be approximated with smoother surfaces, yielding more robust algorithm and more blurred motion field. Typically, poly n=5 or 7</param>
        /// <param name="polySigma">Standard deviation of the Gaussian that is used to smooth derivatives that are used as a basis for the polynomial expansion. For poly n=5 you can set poly sigma=1.1, for poly n=7 a good value would be poly sigma=1.5</param>
        /// <param name="flags">The operation flags</param>
        public static void CalcOpticalFlowFarneback(
           Image<Gray, Byte> prev0,
           Image<Gray, Byte> next0,
           Image<Gray, Single> flowX,
           Image<Gray, Single> flowY,
           double pyrScale,
           int levels,
           int winSize,
           int iterations,
           int polyN,
           double polySigma,
           CvEnum.OpticalflowFarnebackFlag flags)
        {
            using (Mat flow0 = new Mat(prev0.Height, prev0.Width, CvEnum.DepthType.Cv32F, 2))
            using (Util.VectorOfMat vm = new Util.VectorOfMat(flowX.Mat, flowY.Mat))
            {
                if ((int)(flags & Emgu.CV.CvEnum.OpticalflowFarnebackFlag.UseInitialFlow) != 0)
                {  //use initial flow
                    CvInvoke.Merge(vm, flow0);
                }

                CvInvoke.CalcOpticalFlowFarneback(prev0, next0, flow0, pyrScale, levels, winSize, iterations, polyN, polySigma, flags);
                CvInvoke.Split(flow0, vm);
            }
        }*/

        /// <summary>
        /// Computes dense optical flow using Gunnar Farneback's algorithm
        /// </summary>
        /// <param name="prev0">The first 8-bit single-channel input image</param>
        /// <param name="next0">The second input image of the same size and the same type as prevImg</param>
        /// <param name="flow">The computed flow image; will have the same size as prevImg and type CV 32FC2</param>
        /// <param name="pyrScale">Specifies the image scale (!1) to build the pyramids for each image. pyrScale=0.5 means the classical pyramid, where each next layer is twice smaller than the previous</param>
        /// <param name="levels">The number of pyramid layers, including the initial image. levels=1 means that no extra layers are created and only the original images are used</param>
        /// <param name="winSize">The averaging window size; The larger values increase the algorithm robustness to image noise and give more chances for fast motion detection, but yield more blurred motion field</param>
        /// <param name="iterations">The number of iterations the algorithm does at each pyramid level</param>
        /// <param name="polyN">Size of the pixel neighborhood used to find polynomial expansion in each pixel. The larger values mean that the image will be approximated with smoother surfaces, yielding more robust algorithm and more blurred motion field. Typically, poly n=5 or 7</param>
        /// <param name="polySigma">Standard deviation of the Gaussian that is used to smooth derivatives that are used as a basis for the polynomial expansion. For poly n=5 you can set poly sigma=1.1, for poly n=7 a good value would be poly sigma=1.5</param>
        /// <param name="flags">The operation flags</param>
        public static void CalcOpticalFlowFarneback(
           IInputArray prev0,
           IInputArray next0,
           IInputOutputArray flow,
           double pyrScale,
           int levels,
           int winSize,
           int iterations,
           int polyN,
           double polySigma,
           CvEnum.OpticalflowFarnebackFlag flags)
        {
            using (InputArray iaPrev0 = prev0.GetInputArray())
            using (InputArray iaNext0 = next0.GetInputArray())
            using (InputOutputArray ioaFlow = flow.GetInputOutputArray())
                cveCalcOpticalFlowFarneback(iaPrev0, iaNext0, ioaFlow, pyrScale, levels, winSize, iterations, polyN, polySigma, flags);
            CheckError();
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveCalcOpticalFlowFarneback(
           IntPtr prev0,
           IntPtr next0,
           IntPtr flow0,
           double pyrScale,
           int levels,
           int winSize,
           int iterations,
           int polyN,
           double polySigma,
           CvEnum.OpticalflowFarnebackFlag flags);

        #endregion

        /// <summary>
        /// Finds the geometric transform (warp) between two images in terms of the ECC criterion
        /// </summary>
        /// <param name="templateImage">single-channel template image; CV_8U or CV_32F array.</param>
        /// <param name="inputImage">single-channel input image which should be warped with the final warpMatrix in order to provide an image similar to templateImage, same type as temlateImage.</param>
        /// <param name="warpMatrix">floating-point 2×3 or 3×3 mapping matrix (warp).</param>
        /// <param name="motionType">Specifying the type of motion. Use Affine for default</param>
        /// <param name="criteria">specifying the termination criteria of the ECC algorithm; criteria.epsilon defines the threshold of the increment in the correlation coefficient between two iterations (a negative criteria.epsilon makes criteria.maxcount the only termination criterion). Default values can use 50 iteration and 0.001 eps.</param>
        /// <param name="inputMask">An optional mask to indicate valid values of inputImage.</param>
        /// <returns>The final enhanced correlation coefficient, that is the correlation coefficient between the template image and the final warped input image.</returns>
        public static double FindTransformECC(
            IInputArray templateImage, IInputArray inputImage,
            IInputOutputArray warpMatrix, CvEnum.MotionType motionType,
            MCvTermCriteria criteria,
            IInputArray inputMask = null)
        {
            using (InputArray iaTemplateImage = templateImage.GetInputArray())
            using (InputArray iaInputImage = inputImage.GetInputArray())
            using (InputOutputArray ioaWarpMatrix = warpMatrix.GetInputOutputArray())
            using (InputArray iaInputMask = inputMask == null ? InputArray.GetEmpty() : inputMask.GetInputArray())
            {
                double result = cveFindTransformECC(iaTemplateImage, iaInputImage, ioaWarpMatrix, motionType, ref criteria, iaInputMask);
                CheckError();
                return result;
            }
        }

        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern double cveFindTransformECC(IntPtr templateImage, IntPtr inputImage,
            IntPtr warpMatrix, CvEnum.MotionType motionType,
            ref MCvTermCriteria criteria,
            IntPtr inputMask);

        /// <summary>
        /// Computes the Enhanced Correlation Coefficient (ECC) between two images
        /// </summary>
        /// <param name="templateImage">Template image; 1 or 3 channels, CV_8U, CV_16U, CV_32F or CV_64F.</param>
        /// <param name="inputImage">Image to compare with the template; same size and type as templateImage.</param>
        /// <param name="inputMask">Optional single-channel mask of the region to compare.</param>
        /// <returns>The similarity, from -1 to 1. Changes in brightness and contrast don't affect it.</returns>
        public static double ComputeECC(IInputArray templateImage, IInputArray inputImage, IInputArray inputMask = null)
        {
            using (InputArray iaTemplateImage = templateImage.GetInputArray())
            using (InputArray iaInputImage = inputImage.GetInputArray())
            using (InputArray iaInputMask = inputMask == null ? InputArray.GetEmpty() : inputMask.GetInputArray())
            {
                double result = cveComputeECC(iaTemplateImage, iaInputImage, iaInputMask);
                CheckError();
                return result;
            }
        }

        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern double cveComputeECC(IntPtr templateImage, IntPtr inputImage, IntPtr inputMask);

        /// <summary>
        /// Finds the geometric transform (warp) between two images in terms of the ECC criterion, using only the pixels that are valid in both images
        /// </summary>
        /// <param name="templateImage">Template image; 1 or 3 channels, CV_8U, CV_16U, CV_32F or CV_64F.</param>
        /// <param name="inputImage">Input image which should be warped with the final warpMatrix in order to provide an image similar to templateImage, same type as templateImage.</param>
        /// <param name="templateMask">Single-channel 8-bit mask of the valid pixels of templateImage. If null, all of them are valid.</param>
        /// <param name="inputMask">Single-channel 8-bit mask of the valid pixels of inputImage. If null, all of them are valid.</param>
        /// <param name="warpMatrix">Input/output 2x3 or 3x3 mapping matrix (warp) of type CV_32F. If empty, the search starts from the identity.</param>
        /// <param name="motionType">The type of motion</param>
        /// <param name="criteria">Termination criteria. If null, it stops after 50 iterations, or when the correlation changes by less than 1e-6.</param>
        /// <param name="gaussFiltSize">Size of the Gaussian blur filter used for smoothing the images and masks. It must be odd.</param>
        /// <returns>The final enhanced correlation coefficient, that is the correlation coefficient between the template image and the final warped input image.</returns>
        public static double FindTransformECCWithMask(
            IInputArray templateImage,
            IInputArray inputImage,
            IInputArray templateMask,
            IInputArray inputMask,
            IInputOutputArray warpMatrix,
            CvEnum.MotionType motionType = CvEnum.MotionType.Affine,
            MCvTermCriteria? criteria = null,
            int gaussFiltSize = 5)
        {
            MCvTermCriteria termCriteria = criteria ?? new MCvTermCriteria(50, 1e-6);
            using (InputArray iaTemplateImage = templateImage.GetInputArray())
            using (InputArray iaInputImage = inputImage.GetInputArray())
            using (InputArray iaTemplateMask = templateMask == null ? InputArray.GetEmpty() : templateMask.GetInputArray())
            using (InputArray iaInputMask = inputMask == null ? InputArray.GetEmpty() : inputMask.GetInputArray())
            using (InputOutputArray ioaWarpMatrix = warpMatrix.GetInputOutputArray())
            {
                double result = cveFindTransformECCWithMask(
                    iaTemplateImage, iaInputImage, iaTemplateMask, iaInputMask, ioaWarpMatrix, motionType, ref termCriteria, gaussFiltSize);
                CheckError();
                return result;
            }
        }

        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern double cveFindTransformECCWithMask(
            IntPtr templateImage,
            IntPtr inputImage,
            IntPtr templateMask,
            IntPtr inputMask,
            IntPtr warpMatrix,
            CvEnum.MotionType motionType,
            ref MCvTermCriteria criteria,
            int gaussFiltSize);

        /// <summary>
        /// Finds the geometric transform (warp) between two images in terms of the ECC criterion, using image pyramids.
        /// It can handle larger displacements than FindTransformECC.
        /// </summary>
        /// <param name="reference">Single-channel reference image. It is converted to CV_8U, so the values must be from 0 to 255.</param>
        /// <param name="sample">Single-channel image which should be warped with the final warpMatrix in order to provide an image similar to reference. It is converted to CV_8U, so the values must be from 0 to 255.</param>
        /// <param name="warpMatrix">Input/output 2x3 or 3x3 mapping matrix (warp), CV_32F or CV_64F. If empty, the search starts from the identity.</param>
        /// <param name="motionType">The type of motion</param>
        /// <param name="criteria">Termination criteria for each level. If null, it stops after 50 iterations, or when the correlation changes by less than 1e-6.</param>
        /// <param name="itersPerLevel">The maximum number of iterations of each pyramid level, starting from the full-size image. If null, the number from criteria is used for each level.</param>
        /// <param name="gaussFiltSize">Size of the Gaussian blur filter. It must be odd, or 0 for no filter.</param>
        /// <param name="nlevels">The number of levels in the pyramid</param>
        /// <param name="interpolation">The interpolation method, Nearest or Linear</param>
        /// <param name="referenceMask">Optional single-channel mask of the valid pixels of reference. Use 255 for valid pixels.</param>
        /// <param name="sampleMask">Optional single-channel mask of the valid pixels of sample. Use 255 for valid pixels.</param>
        /// <returns>The final enhanced correlation coefficient, that is the correlation coefficient between the reference image and the final warped sample image.</returns>
        public static double FindTransformECCMultiScale(
            IInputArray reference,
            IInputArray sample,
            Mat warpMatrix,
            CvEnum.MotionType motionType = CvEnum.MotionType.Affine,
            MCvTermCriteria? criteria = null,
            int[] itersPerLevel = null,
            int gaussFiltSize = 5,
            int nlevels = 4,
            CvEnum.Inter interpolation = CvEnum.Inter.Linear,
            IInputArray referenceMask = null,
            IInputArray sampleMask = null)
        {
            MCvTermCriteria termCriteria = criteria ?? new MCvTermCriteria(50, 1e-6);
            using (InputArray iaReference = reference.GetInputArray())
            using (InputArray iaSample = sample.GetInputArray())
            using (VectorOfInt vIters = new VectorOfInt(itersPerLevel ?? new int[0]))
            using (InputArray iaReferenceMask = referenceMask == null ? InputArray.GetEmpty() : referenceMask.GetInputArray())
            using (InputArray iaSampleMask = sampleMask == null ? InputArray.GetEmpty() : sampleMask.GetInputArray())
            {
                double result = cveFindTransformECCMultiScale(
                    iaReference, iaSample, warpMatrix, motionType, ref termCriteria, vIters,
                    gaussFiltSize, nlevels, interpolation, iaReferenceMask, iaSampleMask);
                CheckError();
                return result;
            }
        }

        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern double cveFindTransformECCMultiScale(
            IntPtr reference,
            IntPtr sample,
            IntPtr warpMatrix,
            CvEnum.MotionType motionType,
            ref MCvTermCriteria criteria,
            IntPtr itersPerLevel,
            int gaussFiltSize,
            int nlevels,
            CvEnum.Inter interpolation,
            IntPtr referenceMask,
            IntPtr sampleMask);

        /// <summary>
        /// Read an optical flow field from a .flo file
        /// </summary>
        /// <param name="path">Path to the file</param>
        /// <returns>The flow field, of type CV_32FC2: the horizontal and vertical flow of each pixel. It is empty if the file can't be read.</returns>
        public static Mat ReadOpticalFlow(String path)
        {
            Mat flow = new Mat();
            using (CvString csPath = new CvString(path))
                cveReadOpticalFlow(csPath, flow);
            CheckError();
            return flow;
        }

        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveReadOpticalFlow(IntPtr path, IntPtr flow);

        /// <summary>
        /// Write an optical flow field to a .flo file
        /// </summary>
        /// <param name="path">Path to the file</param>
        /// <param name="flow">The flow field, of type CV_32FC2: the horizontal and vertical flow of each pixel.</param>
        /// <returns>True if successful. False if the file can't be written, or the flow field has the wrong type.</returns>
        public static bool WriteOpticalFlow(String path, IInputArray flow)
        {
            using (CvString csPath = new CvString(path))
            using (InputArray iaFlow = flow.GetInputArray())
            {
                bool result = cveWriteOpticalFlow(csPath, iaFlow);
                CheckError();
                return result;
            }
        }

        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        private static extern bool cveWriteOpticalFlow(IntPtr path, IntPtr flow);

        /*
        /// <summary>
        /// Estimate rigid transformation between 2 point sets.
        /// </summary>
        /// <param name="sourcePoints">The points from the source image</param>
        /// <param name="destinationPoints">The corresponding points from the destination image</param>
        /// <param name="fullAffine">Indicates if full affine should be performed</param>
        /// <returns>If success, the 2x3 rotation matrix that defines the Affine transform. Otherwise null is returned.</returns>
        public static Mat EstimateRigidTransform(PointF[] sourcePoints, PointF[] destinationPoints, bool fullAffine)
        {
            using (VectorOfPointF srcVec = new VectorOfPointF(sourcePoints))
            using (VectorOfPointF dstVec = new VectorOfPointF(destinationPoints))
                return EstimateRigidTransform(srcVec, dstVec, fullAffine);
        }

        /// <summary>
        /// Estimate rigid transformation between 2 images or 2 point sets.
        /// </summary>
        /// <param name="src">First image or 2D point set (as a 2 channel Matrix&lt;float&gt;)</param>
        /// <param name="dst">First image or 2D point set (as a 2 channel Matrix&lt;float&gt;)</param>
        /// <param name="fullAffine">Indicates if full affine should be performed</param>
        /// <returns>The resulting Matrix&lt;double&gt; that represent the affine transformation</returns>
        public static Mat EstimateRigidTransform(IInputArray src, IInputArray dst, bool fullAffine)
        {
            Mat result = new Mat();
            using (InputArray iaSrc = src.GetInputArray())
            using (InputArray iaDst = dst.GetInputArray())
                cveEstimateRigidTransform(iaSrc, iaDst, fullAffine, result);
            return result;
        }
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern bool cveEstimateRigidTransform(
           IntPtr src,
           IntPtr dst,
           [MarshalAs(CvInvoke.BoolToIntMarshalType)]
         bool fullAffine,
           IntPtr result);*/
    }
}
