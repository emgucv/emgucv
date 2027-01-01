//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------

using System;
using System.Drawing;
using System.Runtime.InteropServices;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.Util;
using Emgu.CV;
using Emgu.CV.Util;

namespace Emgu.CV.XImgproc
{
    /// <summary>
    /// The operator that an EdgeDrawing uses to compute the gradient
    /// </summary>
    public enum GradientOperatorType
    {
        /// <summary>
        /// Prewitt
        /// </summary>
        Prewitt = 0,

        /// <summary>
        /// Sobel
        /// </summary>
        Sobel = 1,

        /// <summary>
        /// Scharr
        /// </summary>
        Scharr = 2,

        /// <summary>
        /// The operator of the line segment detector (LSD)
        /// </summary>
        Lsd = 3
    }

    /// <summary>
    /// The parameters of an EdgeDrawing. Get them from EdgeDrawing.Parameters, which has the default values, change them and set them again.
    /// </summary>
    public class EdgeDrawingParameters
    {
        internal EdgeDrawingParameters()
        {
        }

        /// <summary>
        /// If true, use the parameter free mode. The gradient and anchor thresholds are not used then.
        /// </summary>
        public bool PFmode { get; set; }

        /// <summary>
        /// The operator that computes the gradient
        /// </summary>
        public GradientOperatorType EdgeDetectionOperator { get; set; }

        /// <summary>
        /// The threshold for the gradient
        /// </summary>
        public int GradientThresholdValue { get; set; }

        /// <summary>
        /// The threshold to choose the anchors
        /// </summary>
        public int AnchorThresholdValue { get; set; }

        /// <summary>
        /// The distance between two rows or columns to search for anchors, at least 1
        /// </summary>
        public int ScanInterval { get; set; }

        /// <summary>
        /// The minimum number of pixels of an edge segment
        /// </summary>
        public int MinPathLength { get; set; }

        /// <summary>
        /// If true, the gradient is |x| + |y|. Otherwise it is the square root of x^2 + y^2.
        /// </summary>
        public bool SumFlag { get; set; }

        /// <summary>
        /// If true, use the number of false alarms to check the lines and the ellipses
        /// </summary>
        public bool NFAValidation { get; set; }

        /// <summary>
        /// The minimum length of a line. If it is negative, it is computed from the size of the image.
        /// </summary>
        public int MinLineLength { get; set; }

        /// <summary>
        /// The sigma of the Gaussian filter that smooths the image
        /// </summary>
        public float Sigma { get; set; }

        /// <summary>
        /// The maximum distance between two lines to merge them
        /// </summary>
        public double MaxDistanceBetweenTwoLines { get; set; }

        /// <summary>
        /// The maximum error of a line fit
        /// </summary>
        public double LineFitErrorThreshold { get; set; }

        /// <summary>
        /// The maximum error to validate a line or an ellipse
        /// </summary>
        public double MaxErrorThreshold { get; set; }
    }

    /// <summary>
    /// Class implementing the ED (EdgeDrawing)
    /// </summary>
    public class EdgeDrawing : SharedPtrObject, IAlgorithm
    {
        private IntPtr _algorithm;

        /// <summary>
        /// Pointer to cv::Algorithm
        /// </summary>
        public IntPtr AlgorithmPtr
        {
            get { return _algorithm; }
        }

        
        /// <summary>
        /// Create a new Edge Drawing object using default parameters.
        /// </summary>
        public EdgeDrawing()
		{
            _ptr = XImgprocInvoke.cveEdgeDrawingCreate(ref _algorithm, ref _sharedPtr);
            CvInvoke.CheckError();
		}
        

        /// <summary>
        /// The parameters. Each call of the getter returns a copy, so set the property again after you changed it.
        /// </summary>
        public EdgeDrawingParameters Parameters
        {
            get
            {
                int[] intParams = new int[9];
                double[] doubleParams = new double[4];
                XImgprocInvoke.cveEdgeDrawingGetParams(_ptr, intParams, doubleParams);
                CvInvoke.CheckError();
                return new EdgeDrawingParameters()
                {
                    PFmode = intParams[0] != 0,
                    EdgeDetectionOperator = (GradientOperatorType)intParams[1],
                    GradientThresholdValue = intParams[2],
                    AnchorThresholdValue = intParams[3],
                    ScanInterval = intParams[4],
                    MinPathLength = intParams[5],
                    SumFlag = intParams[6] != 0,
                    NFAValidation = intParams[7] != 0,
                    MinLineLength = intParams[8],
                    Sigma = (float)doubleParams[0],
                    MaxDistanceBetweenTwoLines = doubleParams[1],
                    LineFitErrorThreshold = doubleParams[2],
                    MaxErrorThreshold = doubleParams[3]
                };
            }
            set
            {
                int[] intParams = new int[]
                {
                    value.PFmode ? 1 : 0,
                    (int)value.EdgeDetectionOperator,
                    value.GradientThresholdValue,
                    value.AnchorThresholdValue,
                    value.ScanInterval,
                    value.MinPathLength,
                    value.SumFlag ? 1 : 0,
                    value.NFAValidation ? 1 : 0,
                    value.MinLineLength
                };
                double[] doubleParams = new double[]
                {
                    value.Sigma,
                    value.MaxDistanceBetweenTwoLines,
                    value.LineFitErrorThreshold,
                    value.MaxErrorThreshold
                };
                XImgprocInvoke.cveEdgeDrawingSetParams(_ptr, intParams, doubleParams);
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// Get the edge segments of the last image
        /// </summary>
        /// <returns>The pixels of each segment</returns>
        public Point[][] GetSegments()
        {
            using (VectorOfVectorOfPoint segments = new VectorOfVectorOfPoint())
            {
                XImgprocInvoke.cveEdgeDrawingGetSegments(_ptr, segments);
                CvInvoke.CheckError();
                return segments.ToArrayOfArray();
            }
        }

        /// <summary>
        /// Get the segment that each line of the last call of DetectLines belongs to
        /// </summary>
        /// <returns>For each line, the index into the result of GetSegments</returns>
        public int[] GetSegmentIndicesOfLines()
        {
            using (VectorOfInt indices = new VectorOfInt())
            {
                XImgprocInvoke.cveEdgeDrawingGetSegmentIndicesOfLines(_ptr, indices);
                CvInvoke.CheckError();
                return indices.ToArray();
            }
        }

        /// <inheritdoc />
        protected override void DisposeObject()
        {
            if (_sharedPtr != IntPtr.Zero)
            {
                XImgprocInvoke.cveEdgeDrawingRelease(ref _sharedPtr);
                _ptr = IntPtr.Zero;
                _algorithm = IntPtr.Zero;
            }
        }

        /// <summary>
        /// Detects edges and prepares them to detect lines and ellipses.
        /// </summary>
        /// <param name="src">Input image</param>
        public void DetectEdges(IInputArray src)
        {
            using (InputArray iaSrc = src.GetInputArray())
                XImgprocInvoke.cveEdgeDrawingDetectEdges(_ptr, iaSrc);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Get the edge image
        /// </summary>
        /// <param name="dst">The output edge image</param>
        public void GetEdgeImage(IOutputArray dst)
        {
            using (OutputArray oaDst = dst.GetOutputArray())
                XImgprocInvoke.cveEdgeDrawingGetEdgeImage(_ptr, oaDst);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Get the gradient image
        /// </summary>
        /// <param name="dst">The output gradient image</param>
        public void GetGradientImage(IOutputArray dst)
        {
            using (OutputArray oaDst = dst.GetOutputArray())
                XImgprocInvoke.cveEdgeDrawingGetGradientImage(_ptr, oaDst);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Detects lines.
        /// </summary>
        /// <param name="dst">Output Vec&lt;4f&gt; contains start point and end point of detected lines.</param>
        public void DetectLines(IOutputArray dst)
        {
            using (OutputArray oaDst = dst.GetOutputArray())
                XImgprocInvoke.cveEdgeDrawingDetectLines(_ptr, oaDst);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Detects circles and ellipses.
        /// </summary>
        /// <param name="dst">Output Vec&lt;6d&gt; contains center point and perimeter for circles.</param>
        public void DetectEllipses(IOutputArray dst)
        {
            using (OutputArray oaDst = dst.GetOutputArray())
                XImgprocInvoke.cveEdgeDrawingDetectEllipses(_ptr, oaDst);
            CvInvoke.CheckError();
        }
    }

    public static partial class XImgprocInvoke
    {
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveEdgeDrawingCreate(
	        ref IntPtr algorithm,
	        ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveEdgeDrawingDetectEdges(
            IntPtr edgeDrawing, 
            IntPtr src);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveEdgeDrawingGetEdgeImage(IntPtr edgeDrawing, IntPtr dst);


        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveEdgeDrawingGetGradientImage(IntPtr edgeDrawing, IntPtr dst);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveEdgeDrawingDetectLines(IntPtr edgeDrawing, IntPtr lines);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveEdgeDrawingDetectEllipses(IntPtr edgeDrawing, IntPtr ellipses);
        
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveEdgeDrawingRelease(ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveEdgeDrawingGetParams(IntPtr edgeDrawing, [In, Out] int[] intParams, [In, Out] double[] doubleParams);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveEdgeDrawingSetParams(IntPtr edgeDrawing, [In] int[] intParams, [In] double[] doubleParams);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveEdgeDrawingGetSegments(IntPtr edgeDrawing, IntPtr segments);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveEdgeDrawingGetSegmentIndicesOfLines(IntPtr edgeDrawing, IntPtr indices);
    }
}
