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


namespace Emgu.CV
{
    /// <summary>
    /// Base class for computation of odometry.
    /// </summary>
    public class Odometry : UnmanagedObject
    {
        /// <summary>
        /// Set a type of data which odometry will use
        /// </summary>
        public enum OdometryType
        {
            /// <summary>
            /// Only depth data
            /// </summary>
            Depth = 0,
            /// <summary>
            /// Only rgb image
            /// </summary>
            Rgb = 1,
            /// <summary>
            /// Only depth and rgb data simultaneously
            /// </summary>
            RgbDepth = 2
        };

        /// <summary>
        /// The type of the algorithm
        /// </summary>
        public enum OdometryAlgoType
        {
            /// <summary>
            /// Accurate but slower
            /// </summary>
            Common = 0,
            /// <summary>
            /// Less accurate but faster
            /// </summary>
            Fast = 1
        }

        /// <summary>
        /// Create an Odometry instance.
        /// </summary>
        /// <param name="odometryType">The type of data to use</param>
        /// <param name="settings">The settings. They are copied.</param>
        /// <param name="algoType">The type of the algorithm</param>
        public Odometry(OdometryType odometryType, OdometrySettings settings, OdometryAlgoType algoType = OdometryAlgoType.Common)
        {
            _ptr = CvInvoke.cveOdometryCreate2(odometryType, settings, algoType);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Create an Odometry instance.
        /// </summary>
        /// <param name="odometryType">The type of data to use</param>
        public Odometry(OdometryType odometryType)
        {
            _ptr = CvInvoke.cveOdometryCreate((int)odometryType);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Compute the movement of the camera between two frames
        /// </summary>
        /// <param name="srcFrame">Src frame, original image.</param>
        /// <param name="dstFrame">Dst frame, rotated image.</param>
        /// <param name="rt">Rigid transformation, which will be calculated, in form: { R_11 R_12 R_13 t_1 R_21 R_22 R_23 t_2 R_31 R_32 R_33 t_3 0 0 0 1 }</param>
        /// <returns>True if successful.</returns>
        public bool Compute(
            IInputArray srcFrame,
            IInputArray dstFrame,
            IOutputArray rt)
        {
            using (InputArray iaSrcFrame = srcFrame.GetInputArray())
            using (InputArray iaDstFrame = dstFrame.GetInputArray())
            using (OutputArray oaRt = rt.GetOutputArray())
            {
                var result = CvInvoke.cveOdometryCompute1(
                    _ptr,
                    iaSrcFrame,
                    iaDstFrame,
                    oaRt);
                CvInvoke.CheckError();
                return result;
            }
        }

        /// <summary>
        /// Compute the movement of the camera between two frames
        /// </summary>
        /// <param name="srcDepthFrame">Src depth, original.</param>
        /// <param name="srcRGBFrame">Src frame, original image.</param>
        /// <param name="dstDepthFrame">Dst depth, rotated.</param>
        /// <param name="dstRGBFrame">Dst frame, rotated image.</param>
        /// <param name="rt">Rigid transformation, which will be calculated, in form: { R_11 R_12 R_13 t_1 R_21 R_22 R_23 t_2 R_31 R_32 R_33 t_3 0 0 0 1 }</param>
        /// <returns>True if successful.</returns>
        public bool Compute(
            IInputArray srcDepthFrame,
            IInputArray srcRGBFrame,
            IInputArray dstDepthFrame,
            IInputArray dstRGBFrame,
            IOutputArray rt)
        {
            using (InputArray iaSrcDepthFrame = srcDepthFrame.GetInputArray())
            using (InputArray iaSrcRGBFrame = srcRGBFrame.GetInputArray())
            using (InputArray iaDstDepthFrame = dstDepthFrame.GetInputArray())
            using (InputArray iaDstRGBFrame = dstRGBFrame.GetInputArray())
            using (OutputArray oaRt = rt.GetOutputArray())
            {
                var result = CvInvoke.cveOdometryCompute2(
                    _ptr,
                    iaSrcDepthFrame,
                    iaSrcRGBFrame,
                    iaDstDepthFrame,
                    iaDstRGBFrame,
                    oaRt);
                CvInvoke.CheckError();
                return result;
            }
        }

        /// <summary>
        /// Prepare a frame that is used as both the source and the destination
        /// </summary>
        /// <param name="frame">The frame</param>
        public void PrepareFrame(OdometryFrame frame)
        {
            CvInvoke.cveOdometryPrepareFrame(_ptr, frame);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Prepare two frames before <see cref="Compute(OdometryFrame, OdometryFrame, IOutputArray)"/>
        /// </summary>
        /// <param name="srcFrame">The source frame</param>
        /// <param name="dstFrame">The destination frame</param>
        public void PrepareFrames(OdometryFrame srcFrame, OdometryFrame dstFrame)
        {
            CvInvoke.cveOdometryPrepareFrames(_ptr, srcFrame, dstFrame);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Compute the movement of the camera between two frames. This is faster than with images if a frame is used
        /// several times.
        /// </summary>
        /// <param name="srcFrame">The source frame, prepared with <see cref="PrepareFrames"/> or <see cref="PrepareFrame"/></param>
        /// <param name="dstFrame">The destination frame, prepared in the same way</param>
        /// <param name="rt">The 4x4 rigid transformation from the source to the destination</param>
        /// <returns>True if successful.</returns>
        public bool Compute(OdometryFrame srcFrame, OdometryFrame dstFrame, IOutputArray rt)
        {
            using (OutputArray oaRt = rt.GetOutputArray())
            {
                bool result = CvInvoke.cveOdometryComputeFrames(_ptr, srcFrame, dstFrame, oaRt);
                CvInvoke.CheckError();
                return result;
            }
        }

        /// <summary>
        /// Release the unmanaged memory associated with this object
        /// </summary>
        protected override void DisposeObject()
        {
            if (_ptr != IntPtr.Zero)
            {
                CvInvoke.cveOdometryRelease(ref _ptr);
            }
        }
    }

    /// <summary>
    /// Provide interfaces to the Open CV functions
    /// </summary>
    public static partial class CvInvoke
    {

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveOdometryCreate(int odometryType);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveOdometryRelease(ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        internal static extern bool cveOdometryCompute1(
            IntPtr odometry,
            IntPtr srcFrame,
            IntPtr dstFrame,
            IntPtr rt);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        internal static extern bool cveOdometryCompute2(
            IntPtr odometry,
            IntPtr srcDepthFrame,
            IntPtr srcRGBFrame,
            IntPtr dstDepthFrame,
            IntPtr dstRGBFrame,
            IntPtr rt);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveOdometryCreate2(Odometry.OdometryType odometryType, IntPtr settings, Odometry.OdometryAlgoType algoType);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveOdometryPrepareFrame(IntPtr odometry, IntPtr frame);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveOdometryPrepareFrames(IntPtr odometry, IntPtr srcFrame, IntPtr dstFrame);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        internal static extern bool cveOdometryComputeFrames(IntPtr odometry, IntPtr srcFrame, IntPtr dstFrame, IntPtr rt);
    }
}
