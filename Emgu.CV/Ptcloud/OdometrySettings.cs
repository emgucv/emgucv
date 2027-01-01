//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------

using System;
using System.Runtime.InteropServices;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using Emgu.Util;

namespace Emgu.CV
{
    /// <summary>
    /// The settings of an <see cref="Odometry"/>. They are copied when the odometry is created, so later changes have no effect on it.
    /// </summary>
    public partial class OdometrySettings : UnmanagedObject
    {
        /// <summary>
        /// Create the default settings
        /// </summary>
        public OdometrySettings()
        {
            _ptr = CvInvoke.cveOdometrySettingsCreate();
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Set the camera matrix
        /// </summary>
        /// <param name="cameraMatrix">The 3x3 camera matrix. An empty one restores the default.</param>
        public void SetCameraMatrix(IInputArray cameraMatrix)
        {
            using (InputArray iaCameraMatrix = cameraMatrix.GetInputArray())
            {
                CvInvoke.cveOdometrySettingsSetCameraMatrix(_ptr, iaCameraMatrix);
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// Get the camera matrix
        /// </summary>
        /// <param name="cameraMatrix">The 3x3 camera matrix</param>
        public void GetCameraMatrix(IOutputArray cameraMatrix)
        {
            using (OutputArray oaCameraMatrix = cameraMatrix.GetOutputArray())
            {
                CvInvoke.cveOdometrySettingsGetCameraMatrix(_ptr, oaCameraMatrix);
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// The number of iterations for each pyramid level. An empty array restores the default.
        /// </summary>
        public int[] IterCounts
        {
            get
            {
                using (VectorOfInt v = new VectorOfInt())
                {
                    CvInvoke.cveOdometrySettingsGetIterCounts(_ptr, v);
                    CvInvoke.CheckError();
                    return v.ToArray();
                }
            }
            set
            {
                using (VectorOfInt v = new VectorOfInt(value))
                {
                    CvInvoke.cveOdometrySettingsSetIterCounts(_ptr, v);
                    CvInvoke.CheckError();
                }
            }
        }

        /// <summary>
        /// The smallest image gradient of a pixel to use, for each pyramid level. It needs the same length as <see cref="IterCounts"/>.
        /// An empty array restores the default.
        /// </summary>
        public float[] MinGradientMagnitudes
        {
            get
            {
                using (VectorOfFloat v = new VectorOfFloat())
                {
                    CvInvoke.cveOdometrySettingsGetMinGradientMagnitudes(_ptr, v);
                    CvInvoke.CheckError();
                    return v.ToArray();
                }
            }
            set
            {
                using (VectorOfFloat v = new VectorOfFloat(value))
                {
                    CvInvoke.cveOdometrySettingsSetMinGradientMagnitudes(_ptr, v);
                    CvInvoke.CheckError();
                }
            }
        }

        /// <summary>
        /// The method for the normals
        /// </summary>
        public RgbdNormals.Method NormalMethod
        {
            get
            {
                RgbdNormals.Method result = (RgbdNormals.Method)CvInvoke.cveOdometrySettingsGetNormalMethod(_ptr);
                CvInvoke.CheckError();
                return result;
            }
            set
            {
                CvInvoke.cveOdometrySettingsSetNormalMethod(_ptr, (int)value);
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// Release the unmanaged memory associated with this object
        /// </summary>
        protected override void DisposeObject()
        {
            if (_ptr != IntPtr.Zero)
            {
                CvInvoke.cveOdometrySettingsRelease(ref _ptr);
            }
        }
    }

    /// <summary>
    /// Provide interfaces to the Open CV functions
    /// </summary>
    public static partial class CvInvoke
    {
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveOdometrySettingsCreate();

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveOdometrySettingsRelease(ref IntPtr settings);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveOdometrySettingsSetCameraMatrix(IntPtr settings, IntPtr val);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveOdometrySettingsGetCameraMatrix(IntPtr settings, IntPtr val);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveOdometrySettingsSetIterCounts(IntPtr settings, IntPtr val);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveOdometrySettingsGetIterCounts(IntPtr settings, IntPtr val);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveOdometrySettingsSetMinGradientMagnitudes(IntPtr settings, IntPtr val);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveOdometrySettingsGetMinGradientMagnitudes(IntPtr settings, IntPtr val);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveOdometrySettingsGetNormalMethod(IntPtr settings);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveOdometrySettingsSetNormalMethod(IntPtr settings, int val);
    }
}
