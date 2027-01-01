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
    public static partial class CvInvoke
    {
        /// <summary>
        /// Reduce a point cloud to about one point for each cell of a 3D grid
        /// </summary>
        /// <param name="sampledPointFlags">An 8-bit flag for each point: 1 if the point is kept, otherwise 0</param>
        /// <param name="points">The point cloud: a vector of 3D points, or a 32-bit float Mat of size Nx3 or 3xN</param>
        /// <param name="length">The size of a cell along X</param>
        /// <param name="width">The size of a cell along Y</param>
        /// <param name="height">The size of a cell along Z</param>
        /// <returns>The number of points kept</returns>
        public static int VoxelGridSampling(IOutputArray sampledPointFlags, IInputArray points, float length, float width, float height)
        {
            using (OutputArray oaFlags = sampledPointFlags.GetOutputArray())
            using (InputArray iaPoints = points.GetInputArray())
            {
                int result = cveVoxelGridSampling(oaFlags, iaPoints, length, width, height);
                CvInvoke.CheckError();
                return result;
            }
        }

        /// <summary>
        /// Select random points from a point cloud
        /// </summary>
        /// <param name="sampledPoints">The selected points</param>
        /// <param name="points">The point cloud: a vector of 3D points, or a 32-bit float Mat of size Nx3 or 3xN</param>
        /// <param name="sampledPointsSize">The number of points to select. It must be less than the number of points.</param>
        /// <param name="rng">The optional random number generator</param>
        public static void RandomSampling(IOutputArray sampledPoints, IInputArray points, int sampledPointsSize, RNG rng = null)
        {
            using (OutputArray oaSampledPoints = sampledPoints.GetOutputArray())
            using (InputArray iaPoints = points.GetInputArray())
            {
                cveRandomSampling(oaSampledPoints, iaPoints, sampledPointsSize, rng == null ? IntPtr.Zero : rng.Ptr);
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// Select a random part of a point cloud
        /// </summary>
        /// <param name="sampledPoints">The selected points</param>
        /// <param name="points">The point cloud: a vector of 3D points, or a 32-bit float Mat of size Nx3 or 3xN</param>
        /// <param name="sampledScale">The part of the points to select, between 0 and 1</param>
        /// <param name="rng">The optional random number generator</param>
        public static void RandomSampling(IOutputArray sampledPoints, IInputArray points, float sampledScale, RNG rng = null)
        {
            using (OutputArray oaSampledPoints = sampledPoints.GetOutputArray())
            using (InputArray iaPoints = points.GetInputArray())
            {
                cveRandomSampling2(oaSampledPoints, iaPoints, sampledScale, rng == null ? IntPtr.Zero : rng.Ptr);
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// Select points that are far from each other. Each step adds the point that is the farthest from the points selected so far.
        /// </summary>
        /// <param name="sampledPointFlags">An 8-bit flag for each point: 1 if the point is selected, otherwise 0</param>
        /// <param name="points">The point cloud: a vector of 3D points, or a 32-bit float Mat of size Nx3 or 3xN</param>
        /// <param name="sampledPointsSize">The number of points to select. It must be less than the number of points.</param>
        /// <param name="distLowerLimit">Stop when the farthest point is closer than this</param>
        /// <param name="rng">The optional random number generator, used to choose the first point</param>
        /// <returns>The number of points selected</returns>
        public static int FarthestPointSampling(IOutputArray sampledPointFlags, IInputArray points, int sampledPointsSize, float distLowerLimit = 0, RNG rng = null)
        {
            using (OutputArray oaFlags = sampledPointFlags.GetOutputArray())
            using (InputArray iaPoints = points.GetInputArray())
            {
                int result = cveFarthestPointSampling(oaFlags, iaPoints, sampledPointsSize, distLowerLimit, rng == null ? IntPtr.Zero : rng.Ptr);
                CvInvoke.CheckError();
                return result;
            }
        }

        /// <summary>
        /// Select points that are far from each other. Each step adds the point that is the farthest from the points selected so far.
        /// </summary>
        /// <param name="sampledPointFlags">An 8-bit flag for each point: 1 if the point is selected, otherwise 0</param>
        /// <param name="points">The point cloud: a vector of 3D points, or a 32-bit float Mat of size Nx3 or 3xN</param>
        /// <param name="sampledScale">The part of the points to select, between 0 and 1</param>
        /// <param name="distLowerLimit">Stop when the farthest point is closer than this</param>
        /// <param name="rng">The optional random number generator, used to choose the first point</param>
        /// <returns>The number of points selected</returns>
        public static int FarthestPointSampling(IOutputArray sampledPointFlags, IInputArray points, float sampledScale, float distLowerLimit = 0, RNG rng = null)
        {
            using (OutputArray oaFlags = sampledPointFlags.GetOutputArray())
            using (InputArray iaPoints = points.GetInputArray())
            {
                int result = cveFarthestPointSampling2(oaFlags, iaPoints, sampledScale, distLowerLimit, rng == null ? IntPtr.Zero : rng.Ptr);
                CvInvoke.CheckError();
                return result;
            }
        }

        /// <summary>
        /// Estimate the normal and the curvature of each point from its nearest neighbors
        /// </summary>
        /// <param name="normals">The normal of each point. It can point to either side of the surface.</param>
        /// <param name="curvatures">The curvature of each point</param>
        /// <param name="points">The point cloud: a vector of 3D points, or a 32-bit float Mat of size Nx3 or 3xN</param>
        /// <param name="nnIdx">The indexes of the nearest neighbors of each point: a 32-bit integer Mat with one row for each point, or a vector of such rows. The first neighbor must be the point itself. If null, OpenCV finds the neighbors.</param>
        /// <param name="maxNeighborNum">The number of neighbors to use, including the point itself. 0 means all in <paramref name="nnIdx"/>. It must be at least 2 if <paramref name="nnIdx"/> is null.</param>
        public static void NormalEstimate(IOutputArray normals, IOutputArray curvatures, IInputArray points, IInputArrayOfArrays nnIdx = null, int maxNeighborNum = 0)
        {
            using (OutputArray oaNormals = normals.GetOutputArray())
            using (OutputArray oaCurvatures = curvatures.GetOutputArray())
            using (InputArray iaPoints = points.GetInputArray())
            using (InputArray iaNnIdx = nnIdx == null ? InputArray.GetEmpty() : nnIdx.GetInputArray())
            {
                cveNormalEstimate(oaNormals, oaCurvatures, iaPoints, iaNnIdx, maxNeighborNum);
                CvInvoke.CheckError();
            }
        }

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveVoxelGridSampling(IntPtr sampledPointFlags, IntPtr inputPts, float length, float width, float height);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveRandomSampling(IntPtr sampledPts, IntPtr inputPts, int sampledPtsSize, IntPtr rng);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveRandomSampling2(IntPtr sampledPts, IntPtr inputPts, float sampledScale, IntPtr rng);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveFarthestPointSampling(IntPtr sampledPointFlags, IntPtr inputPts, int sampledPtsSize, float distLowerLimit, IntPtr rng);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveFarthestPointSampling2(IntPtr sampledPointFlags, IntPtr inputPts, float sampledScale, float distLowerLimit, IntPtr rng);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveNormalEstimate(IntPtr normals, IntPtr curvatures, IntPtr inputPts, IntPtr nnIdx, int maxNeighborNum);
    }
}
