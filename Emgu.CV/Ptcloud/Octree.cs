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


namespace Emgu.CV
{
    /// <summary>
    /// Represents a spatial partitioning data structure that organizes 3D point clouds using an octree for efficient
    /// spatial queries and operations.
    /// </summary>
    /// <remarks>An octree recursively subdivides 3D space into eight octants, enabling efficient management
    /// and querying of large point cloud datasets. This class manages unmanaged resources and should be disposed of
    /// properly to release native memory. Thread safety is not guaranteed; synchronize access if used from multiple
    /// threads.</remarks>
    public class Octree : SharedPtrObject
    {
        private readonly bool _hasColor;
        private int _count;
        // OpenCV crashes when the last point is deleted. The native tree then keeps this point, and the searches ignore it.
        private MCvPoint3D32f _placeholder;

        /// <summary>
        /// Creates an octree from a point cloud up to the specified depth.
        /// </summary>
        /// <param name="pointCloud">The input point cloud, not empty.</param>
        /// <param name="maxDepth">The maximum depth of the octree, from 1 to 30.</param>
        public Octree(VectorOfPoint3D32F pointCloud, int maxDepth)
            : this(pointCloud, maxDepth, null)
        {
        }

        /// <summary>
        /// Creates an octree from a point cloud up to the specified depth.
        /// </summary>
        /// <param name="pointCloud">The input point cloud, not empty: a vector of 3D points, or a 32-bit float Mat of size Nx3 or 3xN</param>
        /// <param name="maxDepth">The maximum depth of the octree, from 1 to 30.</param>
        /// <param name="colors">The optional color of each point, 3 floats each, in the same layout as the points</param>
        public Octree(IInputArray pointCloud, int maxDepth, IInputArray colors = null)
        {
            if (maxDepth <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxDepth), "The depth must be greater than 0");
            _hasColor = Create(pointCloud, maxDepth, 0, colors);
        }

        /// <summary>
        /// Creates an octree from a point cloud with the specified size of the smallest cells.
        /// </summary>
        /// <param name="pointCloud">The input point cloud, not empty: a vector of 3D points, or a 32-bit float Mat of size Nx3 or 3xN</param>
        /// <param name="resolution">The size of the smallest cells</param>
        /// <param name="colors">The optional color of each point, 3 floats each, in the same layout as the points</param>
        public Octree(IInputArray pointCloud, double resolution, IInputArray colors = null)
        {
            _hasColor = Create(pointCloud, 0, resolution, colors);
        }

        private bool Create(IInputArray pointCloud, int maxDepth, double resolution, IInputArray colors)
        {
            using (InputArray iaPointCloud = pointCloud.GetInputArray())
            using (InputArray iaColors = colors == null ? InputArray.GetEmpty() : colors.GetInputArray())
            {
                _ptr = CvInvoke.cveOctreeCreate(iaPointCloud, maxDepth, resolution, iaColors, ref _sharedPtr, ref _count);
                CvInvoke.CheckError();
                return colors != null && !iaColors.IsEmpty;
            }
        }

        /// <summary>
        /// The number of points in the octree
        /// </summary>
        public int Count
        {
            get { return _count; }
        }

        /// <summary>
        /// Add a point
        /// </summary>
        /// <param name="point">The point</param>
        /// <param name="color">The color of the point. It is only used if the octree was created with colors.</param>
        /// <returns>False if the point is outside the octree. It is then not added.</returns>
        public bool InsertPoint(MCvPoint3D32f point, MCvPoint3D32f color = new MCvPoint3D32f())
        {
            bool result = true;
            if (_count > 0 || !point.Equals(_placeholder))
            {
                result = CvInvoke.cveOctreeInsertPoint(_ptr, ref point, ref color);
                CvInvoke.CheckError();
                if (result && _count == 0)
                {
                    MCvPoint3D32f unused = new MCvPoint3D32f();
                    CvInvoke.cveOctreeDeletePoint(_ptr, ref _placeholder, 2, ref unused);
                    CvInvoke.CheckError();
                }
            }
            if (result)
                _count++;
            return result;
        }

        /// <summary>
        /// Delete all points with these coordinates. This is not possible in an octree with colors, because OpenCV
        /// would then return the wrong colors for other points.
        /// </summary>
        /// <param name="point">The point</param>
        /// <returns>False if there is no such point</returns>
        public bool DeletePoint(MCvPoint3D32f point)
        {
            if (_hasColor)
                throw new InvalidOperationException("Points can't be deleted from an octree with colors");
            if (_count == 0)
                return false;
            int deleted = CvInvoke.cveOctreeDeletePoint(_ptr, ref point, _count, ref _placeholder);
            CvInvoke.CheckError();
            _count -= deleted;
            return deleted > 0;
        }

        /// <summary>
        /// Check if a point is inside the cube of the octree. The cube is larger than the point cloud.
        /// </summary>
        /// <param name="point">The point</param>
        /// <returns>True if the point is inside</returns>
        public bool IsPointInBound(MCvPoint3D32f point)
        {
            bool result = CvInvoke.cveOctreeIsPointInBound(_ptr, ref point);
            CvInvoke.CheckError();
            return result;
        }

        /// <summary>
        /// Get a reduced point cloud: the center of each of the smallest cells that contains a point
        /// </summary>
        /// <param name="points">The centers</param>
        /// <param name="colors">The optional mean color of each cell. It is empty if the octree was created without colors.</param>
        public void GetPointCloud(IOutputArray points, IOutputArray colors = null)
        {
            if (_count == 0)
            {
                RadiusNNSearch(_placeholder, 0, points);
                if (colors != null)
                    RadiusNNSearch(_placeholder, 0, colors);
                return;
            }

            using (OutputArray oaPoints = points.GetOutputArray())
            using (OutputArray oaColors = colors == null ? OutputArray.GetEmpty() : colors.GetOutputArray())
            {
                CvInvoke.cveOctreeGetPointCloud(_ptr, oaPoints, oaColors);
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// Find all points within a radius
        /// </summary>
        /// <param name="query">The center of the search</param>
        /// <param name="radius">The radius. If it is close to 0, points can be missed because of rounding.</param>
        /// <param name="points">The points found, in no particular order</param>
        /// <param name="squareDists">The optional squared distance of each point found</param>
        /// <param name="colors">The optional color of each point found. The octree must have been created with colors.</param>
        /// <returns>The number of points found</returns>
        public int RadiusNNSearch(MCvPoint3D32f query, float radius, IOutputArray points, IOutputArray squareDists = null, IOutputArray colors = null)
        {
            if (_count == 0)
                query = new MCvPoint3D32f(float.NaN, float.NaN, float.NaN); // finds nothing, not even the placeholder

            using (OutputArray oaPoints = points.GetOutputArray())
            using (OutputArray oaColors = colors == null ? OutputArray.GetEmpty() : colors.GetOutputArray())
            using (OutputArray oaSquareDists = squareDists == null ? OutputArray.GetEmpty() : squareDists.GetOutputArray())
            {
                int result = CvInvoke.cveOctreeRadiusNNSearch(_ptr, ref query, radius, oaPoints, oaColors, oaSquareDists);
                CvInvoke.CheckError();
                return result;
            }
        }

        /// <summary>
        /// Find the nearest points
        /// </summary>
        /// <param name="query">The center of the search</param>
        /// <param name="k">The number of points to find</param>
        /// <param name="points">The points found, the nearest one first. There are fewer than <paramref name="k"/> if the octree has fewer points.</param>
        /// <param name="squareDists">The optional squared distance of each point found</param>
        public void KNNSearch(MCvPoint3D32f query, int k, IOutputArray points, IOutputArray squareDists = null)
        {
            if (_count == 0 && k > 0)
            {
                // The radius search returns the same empty result
                RadiusNNSearch(query, 0, points, squareDists);
                return;
            }

            using (OutputArray oaPoints = points.GetOutputArray())
            using (OutputArray oaSquareDists = squareDists == null ? OutputArray.GetEmpty() : squareDists.GetOutputArray())
            {
                CvInvoke.cveOctreeKNNSearch(_ptr, ref query, k, oaPoints, oaSquareDists);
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
                CvInvoke.cveOctreeRelease(ref _sharedPtr);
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
        internal static extern IntPtr cveOctreeCreate(IntPtr pointCloud, int maxDepth, double resolution, IntPtr colors, ref IntPtr sharedPtr, ref int count);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveOctreeRelease(ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        internal static extern bool cveOctreeInsertPoint(IntPtr octree, ref MCvPoint3D32f point, ref MCvPoint3D32f color);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveOctreeDeletePoint(IntPtr octree, ref MCvPoint3D32f point, int pointCount, ref MCvPoint3D32f placeholder);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        internal static extern bool cveOctreeIsPointInBound(IntPtr octree, ref MCvPoint3D32f point);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveOctreeGetPointCloud(IntPtr octree, IntPtr points, IntPtr colors);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveOctreeRadiusNNSearch(IntPtr octree, ref MCvPoint3D32f query, float radius, IntPtr points, IntPtr colors, IntPtr squareDists);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveOctreeKNNSearch(IntPtr octree, ref MCvPoint3D32f query, int k, IntPtr points, IntPtr squareDists);
    }
}
