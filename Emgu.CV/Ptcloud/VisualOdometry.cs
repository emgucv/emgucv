//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------

using System;
using System.Runtime.InteropServices;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using Emgu.Util;

namespace Emgu.CV.Slam
{
    /// <summary>
    /// The parameters of a <see cref="VisualOdometry"/>
    /// </summary>
    public partial class OdometryParams : UnmanagedObject
    {
        /// <summary>
        /// Create the default parameters
        /// </summary>
        public OdometryParams()
        {
            _ptr = SlamInvoke.cveOdometryParamsCreate();
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Release the unmanaged memory associated with this object
        /// </summary>
        protected override void DisposeObject()
        {
            if (_ptr != IntPtr.Zero)
            {
                SlamInvoke.cveOdometryParamsRelease(ref _ptr);
            }
        }
    }

    /// <summary>
    /// Tracks the movement of a single camera and builds a map of 3D points. The scale is unknown: all positions have
    /// the same unknown unit.
    /// </summary>
    public class VisualOdometry : SharedPtrObject
    {
        /// <summary>
        /// The state of the tracking
        /// </summary>
        public enum OdometryState
        {
            /// <summary>
            /// No frame yet
            /// </summary>
            NotInitialized = 0,

            /// <summary>
            /// Waiting for a frame that is far enough from the first one
            /// </summary>
            Initializing = 1,

            /// <summary>
            /// The map exists and the camera is tracked
            /// </summary>
            Tracking = 2
        }

        // The native object uses these, so they must stay alive
        private Emgu.CV.Features.Feature2D _detector;
        private Emgu.CV.Features.DescriptorMatcher _matcher;

        /// <summary>
        /// Create a visual odometry
        /// </summary>
        /// <param name="detector">The feature detector. Don't dispose it before this object. For binary features such as ORB, also raise <see cref="OdometryParams.DescProjThresh"/>.</param>
        /// <param name="matcher">The matcher for its descriptors. Don't dispose it before this object.</param>
        /// <param name="cameraMatrix">The 3x3 camera matrix</param>
        /// <param name="distCoeffs">The optional distortion coefficients</param>
        /// <param name="parameters">The optional parameters. They are copied.</param>
        public VisualOdometry(
            Emgu.CV.Features.Feature2D detector,
            Emgu.CV.Features.DescriptorMatcher matcher,
            IInputArray cameraMatrix,
            IInputArray distCoeffs = null,
            OdometryParams parameters = null)
        {
            _detector = detector;
            _matcher = matcher;
            using (InputArray iaCameraMatrix = cameraMatrix.GetInputArray())
            using (InputArray iaDistCoeffs = distCoeffs == null ? InputArray.GetEmpty() : distCoeffs.GetInputArray())
            {
                _ptr = SlamInvoke.cveVisualOdometryCreate(
                    detector.Feature2DPtr,
                    matcher.DescriptorMatcherPtr,
                    iaCameraMatrix,
                    iaDistCoeffs,
                    parameters == null ? IntPtr.Zero : parameters.Ptr,
                    ref _sharedPtr);
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// Process the next frame of the video
        /// </summary>
        /// <param name="image">The image</param>
        /// <returns>True if the position of the camera was found. It is false for the first frames, until <see cref="State"/> is Tracking.</returns>
        public bool ProcessFrame(IInputArray image)
        {
            using (InputArray iaImage = image.GetInputArray())
            {
                bool result = SlamInvoke.cveVisualOdometryProcessFrame(_ptr, iaImage);
                CvInvoke.CheckError();
                return result;
            }
        }

        /// <summary>
        /// Remove the map and start again
        /// </summary>
        public void Reset()
        {
            SlamInvoke.cveVisualOdometryReset(_ptr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// The state of the tracking
        /// </summary>
        public OdometryState State
        {
            get
            {
                OdometryState result = (OdometryState)SlamInvoke.cveVisualOdometryGetState(_ptr);
                CvInvoke.CheckError();
                return result;
            }
        }

        /// <summary>
        /// The number of keyframes in the map
        /// </summary>
        public int NumKeyframes
        {
            get
            {
                int result = (int)SlamInvoke.cveVisualOdometryGetNumKeyframes(_ptr);
                CvInvoke.CheckError();
                return result;
            }
        }

        /// <summary>
        /// The number of 3D points in the map
        /// </summary>
        public int NumMapPoints
        {
            get
            {
                int result = (int)SlamInvoke.cveVisualOdometryGetNumMapPoints(_ptr);
                CvInvoke.CheckError();
                return result;
            }
        }

        /// <summary>
        /// Get the last position of the camera
        /// </summary>
        /// <param name="pose">The 4x4 64-bit float transformation from the world to the camera</param>
        public void GetLastPose(IOutputArray pose)
        {
            using (OutputArray oaPose = pose.GetOutputArray())
            {
                SlamInvoke.cveVisualOdometryGetLastPose(_ptr, oaPose);
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// Get all positions of the camera so far
        /// </summary>
        /// <param name="poses">The 4x4 64-bit float transformations from the world to the camera</param>
        public void GetTrajectory(VectorOfMat poses)
        {
            SlamInvoke.cveVisualOdometryGetTrajectory(_ptr, poses);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Get the 3D points of the map
        /// </summary>
        /// <returns>The 3D points, in the coordinates of the world</returns>
        public MCvPoint3D32f[] GetMapPoints()
        {
            using (VectorOfPoint3D32F points = new VectorOfPoint3D32F())
            {
                SlamInvoke.cveVisualOdometryGetMapPoints(_ptr, points);
                CvInvoke.CheckError();
                return points.ToArray();
            }
        }

        /// <summary>
        /// Get the parameters
        /// </summary>
        /// <param name="parameters">Receives a copy of the parameters</param>
        public void GetParams(OdometryParams parameters)
        {
            SlamInvoke.cveVisualOdometryGetParams(_ptr, parameters);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Set the parameters
        /// </summary>
        /// <param name="parameters">The parameters. They are copied.</param>
        public void SetParams(OdometryParams parameters)
        {
            SlamInvoke.cveVisualOdometrySetParams(_ptr, parameters);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Release the unmanaged memory associated with this object
        /// </summary>
        protected override void DisposeObject()
        {
            if (_sharedPtr != IntPtr.Zero)
            {
                SlamInvoke.cveVisualOdometryRelease(ref _sharedPtr);
                _ptr = IntPtr.Zero;
                _detector = null;
                _matcher = null;
            }
        }
    }

    /// <summary>
    /// Provide interfaces to the Open CV functions
    /// </summary>
    public static partial class SlamInvoke
    {
        static SlamInvoke()
        {
            CvInvoke.Init();
        }

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveOdometryParamsCreate();

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveOdometryParamsRelease(ref IntPtr parameters);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveVisualOdometryCreate(IntPtr detector, IntPtr matcher, IntPtr cameraMatrix, IntPtr distCoeffs, IntPtr parameters, ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveVisualOdometryRelease(ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        internal static extern bool cveVisualOdometryProcessFrame(IntPtr odometry, IntPtr image);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveVisualOdometryReset(IntPtr odometry);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveVisualOdometryGetState(IntPtr odometry);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveVisualOdometryGetNumKeyframes(IntPtr odometry);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveVisualOdometryGetNumMapPoints(IntPtr odometry);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveVisualOdometryGetLastPose(IntPtr odometry, IntPtr pose);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveVisualOdometryGetTrajectory(IntPtr odometry, IntPtr poses);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveVisualOdometryGetMapPoints(IntPtr odometry, IntPtr points);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveVisualOdometryGetParams(IntPtr odometry, IntPtr parameters);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveVisualOdometrySetParams(IntPtr odometry, IntPtr parameters);
    }
}
