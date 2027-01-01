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
    /// Divides a 3D point cloud into smooth regions. A region grows from a seed point to the neighbors with a similar normal.
    /// </summary>
    public partial class RegionGrowing3D : SharedPtrObject
    {
        /// <summary>
        /// Create a region growing object
        /// </summary>
        public RegionGrowing3D()
        {
            _ptr = CvInvoke.cveRegionGrowing3DCreate(ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Find the regions
        /// </summary>
        /// <param name="regionsIdx">The indexes of the points in each region</param>
        /// <param name="labels">The region number of each point, starting from 1. 0 means that the point belongs to no region.</param>
        /// <param name="points">The point cloud: a vector of 3D points, or a 32-bit float Mat of size Nx3 or 3xN</param>
        /// <param name="normals">The normal of each point, for example from <see cref="CvInvoke.NormalEstimate"/></param>
        /// <param name="nnIdx">The indexes of the nearest neighbors of each point: a 32-bit integer Mat with one row for each point, or a vector of such rows. The first neighbor must be the point itself. A negative index ends the row.</param>
        /// <returns>The number of regions found</returns>
        public int Segment(VectorOfVectorOfInt regionsIdx, IOutputArray labels, IInputArray points, IInputArray normals, IInputArrayOfArrays nnIdx)
        {
            using (OutputArray oaLabels = labels.GetOutputArray())
            using (InputArray iaPoints = points.GetInputArray())
            using (InputArray iaNormals = normals.GetInputArray())
            using (InputArray iaNnIdx = nnIdx.GetInputArray())
            {
                int result = CvInvoke.cveRegionGrowing3DSegment(_ptr, regionsIdx, oaLabels, iaPoints, iaNormals, iaNnIdx);
                CvInvoke.CheckError();
                return result;
            }
        }

        /// <summary>
        /// Set the points to start from. By default, all points are used, starting with the one with the lowest curvature if the curvatures are set.
        /// </summary>
        /// <param name="seeds">The 32-bit integer indexes of the points</param>
        public void SetSeeds(IInputArray seeds)
        {
            using (InputArray iaSeeds = seeds.GetInputArray())
            {
                CvInvoke.cveRegionGrowing3DSetSeeds(_ptr, iaSeeds);
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// Set the curvature of each point. Points above <see cref="CurvatureThreshold"/> are then not used.
        /// </summary>
        /// <param name="curvatures">The curvatures, for example from <see cref="CvInvoke.NormalEstimate"/></param>
        public void SetCurvatures(IInputArray curvatures)
        {
            using (InputArray iaCurvatures = curvatures.GetInputArray())
            {
                CvInvoke.cveRegionGrowing3DSetCurvatures(_ptr, iaCurvatures);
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
                CvInvoke.cveRegionGrowing3DRelease(ref _sharedPtr);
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
        internal static extern IntPtr cveRegionGrowing3DCreate(ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveRegionGrowing3DRelease(ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveRegionGrowing3DSegment(IntPtr regionGrowing, IntPtr regionsIdx, IntPtr labels, IntPtr inputPts, IntPtr normals, IntPtr nnIdx);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveRegionGrowing3DSetSeeds(IntPtr regionGrowing, IntPtr seeds);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveRegionGrowing3DSetCurvatures(IntPtr regionGrowing, IntPtr curvatures);
    }
}
