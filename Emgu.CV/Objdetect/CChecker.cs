//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.       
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
    /// This class contains the information about the detected checkers,i.e, their type, the corners of the chart, the color profile, the cost, centers chart, etc.
    /// </summary>
    public partial class CChecker : SharedPtrObject
    {
        /// <summary>
        /// The type of checker
        /// </summary>
        public enum ColorChart
        {
            /// <summary>
            /// Standard Macbeth Chart with 24 squares
            /// </summary>
            MCC24 = 0,
            /// <summary>
            /// DigitalSG with 140 squares
            /// </summary>
            SG140,
            /// <summary>
            /// DKK color chart with 12 squares and 6 rectangle
            /// </summary>
            Vinyl18,   

        };

        internal CChecker(IntPtr ptr, IntPtr sharedPtr)
        {
            _ptr = ptr;
            _sharedPtr = sharedPtr;
        }

        /// <summary>
        /// Create a new CChecker
        /// </summary>
        public CChecker()
        {
            _ptr = MccInvoke.cveCCheckerCreate(ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Get or Set the points that forms a box for the CChecker.
        /// </summary>
        public PointF[] Box
        {
            get
            {
                using (VectorOfPointF vp = new VectorOfPointF())
                {
                    MccInvoke.cveCCheckerGetBox(_ptr, vp);
                    CvInvoke.CheckError();
                    return vp.ToArray();
                }
            }
            set
            {
                using (VectorOfPointF vp = new VectorOfPointF(value))
                {
                    MccInvoke.cveCCheckerSetBox(_ptr, vp);
                }
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// Get or Set the center of the CChecker
        /// </summary>
        public PointF Center
        {
            get
            {
                PointF p = new PointF();
                MccInvoke.cveCCheckerGetCenter(_ptr, ref p);
                CvInvoke.CheckError();
                return p;
            }
            set
            {
                MccInvoke.cveCCheckerSetCenter(_ptr, ref value);
                CvInvoke.CheckError();
            }
        }


        /// <summary>
        /// Get the RGB charts
        /// </summary>
        /// <param name="chartsRgb">The RGB charts</param>
        public void GetChartsRGB(IOutputArray chartsRgb)
        {
            GetChartsRGB(chartsRgb, true);
        }

        /// <summary>
        /// Get the RGB charts
        /// </summary>
        /// <param name="chartsRgb">The RGB charts</param>
        /// <param name="getStats">If true, the output has the statistics of each color channel of each patch: number of pixels, mean, standard deviation, maximum and minimum. If false, it only has the mean color of each patch, as an array with three channels.</param>
        public void GetChartsRGB(IOutputArray chartsRgb, bool getStats)
        {
            using (OutputArray oaChartsRgb = chartsRgb.GetOutputArray())
            {
                MccInvoke.cveCCheckerGetChartsRGB(_ptr, oaChartsRgb, getStats);
            }
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Set the RGB charts
        /// </summary>
        /// <param name="chartsRgb">The RGB charts</param>
        public void SetChartsRGB(Mat chartsRgb)
        {
            MccInvoke.cveCCheckerSetChartsRGB(_ptr, chartsRgb);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Get the position of the color patches, four corners per patch. This is computed from <see cref="Box"/>, which must have four points, and the type of the chart.
        /// </summary>
        /// <returns>The corners of the central part of the patches</returns>
        public PointF[] GetColorCharts()
        {
            using (VectorOfPointF vp = new VectorOfPointF())
            {
                MccInvoke.cveCCheckerGetColorCharts(_ptr, vp);
                CvInvoke.CheckError();
                return vp.ToArray();
            }
        }

        /// <summary>
        /// Get the YCbCr charts
        /// </summary>
        /// <param name="chartsYCbCr">The YCbCr charts</param>
        public void GetChartsYCbCr(IOutputArray chartsYCbCr)
        {
            using (OutputArray oaChartsYCbCr = chartsYCbCr.GetOutputArray())
                MccInvoke.cveCCheckerGetChartsYCbCr(_ptr, oaChartsYCbCr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Set the YCbCr charts
        /// </summary>
        /// <param name="chartsYCbCr">The YCbCr charts</param>
        public void SetChartsYCbCr(Mat chartsYCbCr)
        {
            MccInvoke.cveCCheckerSetChartsYCbCr(_ptr, chartsYCbCr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Release the unmanaged memory associated with this object
        /// </summary>
        protected override void DisposeObject()
        {
            if (_sharedPtr != IntPtr.Zero)
            {
                MccInvoke.cveCCheckerRelease(ref _sharedPtr);
                _ptr = IntPtr.Zero;
            }
        }
    }


    /// <summary>
    /// Class that contains entry points for the Mcc module.
    /// </summary>
    public static partial class MccInvoke
    {
        static MccInvoke()
        {
            CvInvoke.Init();
        }

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveCCheckerCreate(ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveCCheckerRelease(ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveCCheckerGetBox(IntPtr checker, IntPtr box);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveCCheckerSetBox(IntPtr checker, IntPtr box);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveCCheckerGetCenter(IntPtr checker, ref PointF center);
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveCCheckerSetCenter(IntPtr checker, ref PointF center);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveCCheckerGetChartsRGB(
            IntPtr checker,
            IntPtr chartsRgb,
            [MarshalAs(CvInvoke.BoolMarshalType)] bool getStats);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveCCheckerSetChartsRGB(IntPtr checker, IntPtr chartsRgb);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveCCheckerGetColorCharts(
            IntPtr checker,
            IntPtr charts);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveCCheckerGetChartsYCbCr(
            IntPtr checker,
            IntPtr chartsYCbCr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveCCheckerSetChartsYCbCr(
            IntPtr checker,
            IntPtr chartsYCbCr);
    }
}
