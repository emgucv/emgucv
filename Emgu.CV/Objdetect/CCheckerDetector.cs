//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------

using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using Emgu.Util;

namespace Emgu.CV.Mcc
{
    /// <summary>
    /// A class to find the positions of the ColorCharts in the image.
    /// </summary>
    public partial class CCheckerDetector : SharedPtrObject, IAlgorithm
    {
        private IntPtr _algorithmPtr;

        /// <summary>
        /// Create a new CCheckerDetector.
        /// </summary>
        public CCheckerDetector()
        {
            _ptr = MccInvoke.cveCCheckerDetectorCreate(ref _algorithmPtr, ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Pointer to the native algorithm object
        /// </summary>
        public IntPtr AlgorithmPtr
        {
            get { return _algorithmPtr; }
        }

        /// <summary>
        /// Get the best color checker. By the best it means the one
        /// detected with the highest confidence.
        /// </summary>
        public CChecker BestColorChecker
        {
            get
            {
                IntPtr sharedPtr = IntPtr.Zero;
                IntPtr ptr = MccInvoke.cveCCheckerDetectorGetBestColorChecker(_ptr, ref sharedPtr);
                CvInvoke.CheckError();
                if (ptr == IntPtr.Zero)
                    return null;
                return new CChecker(ptr, sharedPtr);
            }
        }

        /// <summary>
        /// Create a CCheckerDetector that uses a neural network to find the approximate position of the charts.
        /// </summary>
        /// <param name="net">The neural network</param>
        public CCheckerDetector(Emgu.CV.Dnn.Net net)
        {
            _ptr = MccInvoke.cveCCheckerDetectorCreateWithNet(net, ref _algorithmPtr, ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Get all the color checkers that the last call of Process found.
        /// </summary>
        /// <returns>The color checkers</returns>
        public CChecker[] GetListColorChecker()
        {
            int count = MccInvoke.cveCCheckerDetectorGetColorCheckerCount(_ptr);
            CvInvoke.CheckError();
            CChecker[] checkers = new CChecker[count];
            for (int i = 0; i < count; i++)
            {
                IntPtr sharedPtr = IntPtr.Zero;
                IntPtr ptr = MccInvoke.cveCCheckerDetectorGetColorChecker(_ptr, i, ref sharedPtr);
                CvInvoke.CheckError();
                checkers[i] = new CChecker(ptr, sharedPtr);
            }
            return checkers;
        }

        /// <summary>
        /// Get the reference colors of the current type of color chart.
        /// </summary>
        /// <param name="colors">The output array with one row per patch and the values 0 to 255 as three 32-bit integers</param>
        public void GetRefColors(IOutputArray colors)
        {
            using (OutputArray oaColors = colors.GetOutputArray())
                MccInvoke.cveCCheckerDetectorGetRefColors(_ptr, oaColors);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Get the detection parameters.
        /// </summary>
        /// <returns>A copy of the detection parameters. Use <see cref="SetDetectionParams"/> to apply changes.</returns>
        public DetectorParametersMCC GetDetectionParams()
        {
            DetectorParametersMCC parameters = new DetectorParametersMCC();
            MccInvoke.cveCCheckerDetectorGetDetectionParams(_ptr, parameters);
            CvInvoke.CheckError();
            return parameters;
        }

        /// <summary>
        /// Set the detection parameters.
        /// </summary>
        /// <param name="parameters">The detection parameters</param>
        public void SetDetectionParams(DetectorParametersMCC parameters)
        {
            MccInvoke.cveCCheckerDetectorSetDetectionParams(_ptr, parameters);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Use the neural network for the detection. This has no effect if the detector was created without one.
        /// </summary>
        public bool UseDnnModel
        {
            get
            {
                bool result = MccInvoke.cveCCheckerDetectorGetUseDnnModel(_ptr);
                CvInvoke.CheckError();
                return result;
            }
            set
            {
                MccInvoke.cveCCheckerDetectorSetUseDnnModel(_ptr, value);
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// Release the unmanaged memory associated with this object
        /// </summary>
        protected override void DisposeObject()
        {
            if (_sharedPtr != IntPtr.Zero)
            {
                MccInvoke.cveCCheckerDetectorRelease(ref _sharedPtr);
                _ptr = IntPtr.Zero;
            }
        }

        /// <summary>
        /// Find the ColorCharts in the given image. The found charts are not returned but instead stored in the
        /// detector, these can be accessed later on using BestColorChecker
        /// and GetListColorChecker()
        /// </summary>
        /// <param name="image">Image in color space BGR</param>
        /// <param name="nc">Number of charts in the image, if you don't know the exact then keeping this number high helps.</param>
        /// <param name="regionOfInterest">Regions of image to look for the chart, if it is empty, charts are looked for in the entire image</param>
        /// <returns>true if at least one chart is detected, otherwise false</returns>
        public bool Process(
            IInputArray image, 
            VectorOfRect regionOfInterest = null,
            int nc = 1)
        {
            bool result;
            using (InputArray iaImage = image.GetInputArray())
            {
                result = MccInvoke.cveCCheckerDetectorProcess(
                    _ptr,
                    iaImage,
                    regionOfInterest ?? IntPtr.Zero,
                    nc);
            }
            CvInvoke.CheckError();
            return result;
        }

        /// <summary>
        /// Draws the specified color checker on the provided image.
        /// </summary>
        /// <param name="pChecker">
        /// The <see cref="CChecker"/> object representing the color checker to be drawn.
        /// </param>
        /// <param name="img">
        /// The image on which the color checker will be drawn. This parameter must implement <see cref="IInputOutputArray"/>.
        /// </param>
        /// <param name="color">
        /// The color of the drawn checker, specified as an <see cref="MCvScalar"/>.
        /// </param>
        /// <param name="thickness">
        /// The thickness of the lines used to draw the checker.
        /// </param>
        public void Draw(
            CChecker pChecker,
            IInputOutputArray img,
            MCvScalar color,
            int thickness)
        {
            using (InputOutputArray ioaImg = img.GetInputOutputArray())
            {
                MccInvoke.cveCCheckerDetectorDraw(_ptr, pChecker, ioaImg, ref color, thickness);
            }
            CvInvoke.CheckError();
        }
    }


    /// <summary>
    /// Class that contains entry points for the Mcc module.
    /// </summary>
    public static partial class MccInvoke
    {

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveCCheckerDetectorCreate(ref IntPtr algorithm, ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        internal static extern bool cveCCheckerDetectorProcess(
            IntPtr detector,
            IntPtr image,
            IntPtr regionOfInterest,
            int nc);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveCCheckerDetectorDraw(
            IntPtr detector,
            IntPtr pChecker,
            IntPtr img,
            ref MCvScalar color,
            int thickness);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveCCheckerDetectorGetBestColorChecker(IntPtr detector, ref IntPtr sharedPtr);
        

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveCCheckerDetectorRelease(ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveCCheckerDetectorCreateWithNet(
            IntPtr net,
            ref IntPtr algorithm,
            ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveCCheckerDetectorGetColorCheckerCount(
            IntPtr detector);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveCCheckerDetectorGetColorChecker(
            IntPtr detector,
            int index,
            ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveCCheckerDetectorGetRefColors(
            IntPtr detector,
            IntPtr colors);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveCCheckerDetectorGetDetectionParams(
            IntPtr detector,
            IntPtr parameters);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveCCheckerDetectorSetDetectionParams(
            IntPtr detector,
            IntPtr parameters);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        internal static extern bool cveCCheckerDetectorGetUseDnnModel(
            IntPtr detector);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveCCheckerDetectorSetUseDnnModel(
            IntPtr detector,
            [MarshalAs(CvInvoke.BoolMarshalType)] bool useDnn);
    }
}
