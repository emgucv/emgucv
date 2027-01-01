//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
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
    /// Finds planes or spheres in a 3D point cloud with RANSAC
    /// </summary>
    public partial class SACSegmentation : SharedPtrObject
    {
        /// <summary>
        /// The shape to find
        /// </summary>
        public enum ModelType
        {
            /// <summary>
            /// A plane. Its coefficients are a, b, c, d in ax + by + cz + d = 0.
            /// </summary>
            Plane = 0,

            /// <summary>
            /// A sphere. Its coefficients are the x, y and z of the center, and the radius.
            /// </summary>
            Sphere = 1
        }

        /// <summary>
        /// Create a segmentation object
        /// </summary>
        /// <param name="modelType">The shape to find</param>
        /// <param name="threshold">A point belongs to a model if its distance to the model is less than this</param>
        /// <param name="maxIterations">The maximum number of iterations</param>
        public SACSegmentation(ModelType modelType = ModelType.Plane, double threshold = 0.5, int maxIterations = 1000)
        {
            _ptr = CvInvoke.cveSACSegmentationCreate(modelType, threshold, maxIterations, ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Find the models
        /// </summary>
        /// <param name="points">The point cloud: a vector of 3D points, or a 32-bit float Mat of size Nx3 or 3xN</param>
        /// <param name="labels">The model number of each point, starting from 1. 0 means that the point belongs to no model. It is empty if no model is found.</param>
        /// <param name="modelsCoefficients">The optional 64-bit float coefficients, one row for each model. See <see cref="ModelType"/>.</param>
        /// <returns>The number of models found</returns>
        public int Segment(IInputArray points, IOutputArray labels, IOutputArray modelsCoefficients = null)
        {
            using (InputArray iaPoints = points.GetInputArray())
            using (OutputArray oaLabels = labels.GetOutputArray())
            using (OutputArray oaModelsCoefficients = modelsCoefficients == null ? OutputArray.GetEmpty() : modelsCoefficients.GetOutputArray())
            {
                int result = CvInvoke.cveSACSegmentationSegment(_ptr, iaPoints, oaLabels, oaModelsCoefficients);
                CvInvoke.CheckError();
                return result;
            }
        }

        /// <summary>
        /// The shape to find
        /// </summary>
        public ModelType SacModelType
        {
            get
            {
                ModelType result = (ModelType)CvInvoke.cveSACSegmentationGetModelType(_ptr);
                CvInvoke.CheckError();
                return result;
            }
            set
            {
                CvInvoke.cveSACSegmentationSetModelType(_ptr, (int)value);
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// Limit the radius of the spheres to find. The limits are not used for planes.
        /// </summary>
        /// <param name="radiusMin">The smallest radius</param>
        /// <param name="radiusMax">The largest radius</param>
        public void SetRadiusLimits(double radiusMin, double radiusMax)
        {
            CvInvoke.cveSACSegmentationSetRadiusLimits(_ptr, radiusMin, radiusMax);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Get the limits for the radius of the spheres to find
        /// </summary>
        /// <param name="radiusMin">The smallest radius</param>
        /// <param name="radiusMax">The largest radius</param>
        public void GetRadiusLimits(out double radiusMin, out double radiusMax)
        {
            radiusMin = 0;
            radiusMax = 0;
            CvInvoke.cveSACSegmentationGetRadiusLimits(_ptr, ref radiusMin, ref radiusMax);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// If true, use several threads. The result can then differ from run to run.
        /// </summary>
        public bool IsParallel
        {
            get
            {
                bool result = CvInvoke.cveSACSegmentationGetParallel(_ptr);
                CvInvoke.CheckError();
                return result;
            }
            set
            {
                CvInvoke.cveSACSegmentationSetParallel(_ptr, value);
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
                CvInvoke.cveSACSegmentationRelease(ref _sharedPtr);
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
        internal static extern IntPtr cveSACSegmentationCreate(SACSegmentation.ModelType modelType, double threshold, int maxIterations, ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveSACSegmentationRelease(ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveSACSegmentationSegment(IntPtr sac, IntPtr inputPts, IntPtr labels, IntPtr modelsCoefficients);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveSACSegmentationGetModelType(IntPtr sac);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveSACSegmentationSetModelType(IntPtr sac, int modelType);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveSACSegmentationGetRadiusLimits(IntPtr sac, ref double radiusMin, ref double radiusMax);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveSACSegmentationSetRadiusLimits(IntPtr sac, double radiusMin, double radiusMax);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        internal static extern bool cveSACSegmentationGetParallel(IntPtr sac);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveSACSegmentationSetParallel(IntPtr sac, [MarshalAs(CvInvoke.BoolMarshalType)] bool isParallel);
    }
}
