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
    /// Object that can compute the normals in an image. It is an object as it can cache data for speed efficiency
    /// </summary>
    public partial class RgbdNormals : SharedPtrObject
    {
        /// <summary>
        /// Rgbd method
        /// </summary>
        public enum Method
        {
            /// <summary>
            /// FALS (the fastest)
            /// </summary>
            Fals = 0,
            /// <summary>
            /// Linemod
            /// </summary>
            Linemod = 1,
            /// <summary>
            /// SRI
            /// </summary>
            Sri = 2,
            /// <summary>
            /// Cross product
            /// </summary>
            CrossProduct = 3
        }

        /// <summary>
        /// Create a new RgbdNormals object that can compute the normals in an image.
        /// </summary>
        /// <param name="rows">The number of rows of the depth image normals will be computed on</param>
        /// <param name="cols">The number of cols of the depth image normals will be computed on</param>
        /// <param name="depth">The depth of the normals (only CV_32F or CV_64F)</param>
        /// <param name="k">The calibration matrix to use</param>
        /// <param name="windowSize">The window size to compute the normals: can only be 1,3,5 or 7</param>
        /// <param name="method">The methods to use</param>
        public RgbdNormals(
            int rows,
            int cols,
            DepthType depth,
            IInputArray k,
            int windowSize = 5,
            Method method = Method.Fals)
        {
            IntPtr algorithmPtr = IntPtr.Zero;
            using (InputArray iaK = k.GetInputArray())
            {
                _ptr = CvInvoke.cveRgbdNormalsCreate(
                    rows,
                    cols,
                    depth,
                    iaK,
                    windowSize,
                    method,
                    ref algorithmPtr,
                    ref _sharedPtr
                );
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// Given a set of 3d points in a depth image, compute the normals at each point.
        /// </summary>
        /// <param name="points">A rows x cols x 3 matrix of CV_32F/CV64F or a rows x cols x 1 CV_U16S</param>
        /// <param name="normals">A rows x cols x 3 matrix</param>
        public void Apply(
            IInputArray points,
            IOutputArray normals)
        {
            using (InputArray iaPoints = points.GetInputArray())
            using (OutputArray oaNormals = normals.GetOutputArray())
            {
                CvInvoke.cveRgbdNormalsApply(
                    _ptr,
                    iaPoints,
                    oaNormals);
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// Set the camera matrix
        /// </summary>
        /// <param name="k">The 3x3 camera matrix</param>
        public void SetK(IInputArray k)
        {
            using (InputArray iaK = k.GetInputArray())
            {
                CvInvoke.cveRgbdNormalsSetK(_ptr, iaK);
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// Get the camera matrix
        /// </summary>
        /// <param name="k">The 3x3 camera matrix</param>
        public void GetK(IOutputArray k)
        {
            using (OutputArray oaK = k.GetOutputArray())
            {
                CvInvoke.cveRgbdNormalsGetK(_ptr, oaK);
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// The depth of the normals
        /// </summary>
        public DepthType Depth
        {
            get
            {
                DepthType result = (DepthType)CvInvoke.cveRgbdNormalsGetDepth(_ptr);
                CvInvoke.CheckError();
                return result;
            }
        }

        /// <summary>
        /// The method for the normals
        /// </summary>
        public Method NormalMethod
        {
            get
            {
                Method result = (Method)CvInvoke.cveRgbdNormalsGetMethod(_ptr);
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
                CvInvoke.cveRgbdNormalsRelease(ref _sharedPtr);
                _ptr = IntPtr.Zero;
            }
        }
    }

    /// <summary>
    /// Provide interfaces to the Open CV functions
    /// </summary>
    public static partial class CvInvoke
    {

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveRgbdNormalsCreate(
            int rows,
            int cols,
            DepthType depth,
            IntPtr K,
            int windowSize,
            RgbdNormals.Method method,
            ref IntPtr algorithm,
            ref IntPtr sharedPtr
        );

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveRgbdNormalsRelease(ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveRgbdNormalsApply(
            IntPtr rgbdNormals,
            IntPtr points,
            IntPtr normals);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveRgbdNormalsGetK(IntPtr rgbdNormals, IntPtr val);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveRgbdNormalsSetK(IntPtr rgbdNormals, IntPtr val);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveRgbdNormalsGetDepth(IntPtr rgbdNormals);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveRgbdNormalsGetMethod(IntPtr rgbdNormals);
    }
}
