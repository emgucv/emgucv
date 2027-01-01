//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Features;
using Emgu.CV.Slam;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using NUnit.Framework;

namespace Emgu.CV.Test
{
    /// <summary>
    /// Tests for the segmentation, sampling, octree and odometry classes
    /// </summary>
    [TestFixture]
    public class AutoTestPointCloud
    {
        private static Mat ToMat(IList<MCvPoint3D32f> points)
        {
            float[] flat = points.SelectMany(p => new[] { p.X, p.Y, p.Z }).ToArray();
            Mat m = new Mat(points.Count, 3, DepthType.Cv32F, 1);
            m.SetTo(flat);
            return m;
        }

        private static float[] Floats(Mat m)
        {
            float[] r = new float[(int)m.Total * m.NumberOfChannels];
            if (r.Length > 0)
                m.CopyTo(r);
            return r;
        }

        private static int[] Ints(Mat m)
        {
            int[] r = new int[(int)m.Total];
            if (r.Length > 0)
                m.CopyTo(r);
            return r;
        }

        private static double Distance(MCvPoint3D32f a, MCvPoint3D32f b)
        {
            double x = a.X - b.X, y = a.Y - b.Y, z = a.Z - b.Z;
            return Math.Sqrt(x * x + y * y + z * z);
        }

        private static MCvPoint3D32f[] RandomPoints(int count, float scale, float offset = 0)
        {
            Random r = new Random(1);
            return Enumerable.Range(0, count).Select(i => new MCvPoint3D32f(
                offset + (float)r.NextDouble() * scale,
                offset + (float)r.NextDouble() * scale,
                offset + (float)r.NextDouble() * scale)).ToArray();
        }

        private static MCvPoint3D32f[] SpherePoints(int count, float radius, float cx, float cy, float cz)
        {
            Random r = new Random(2);
            List<MCvPoint3D32f> points = new List<MCvPoint3D32f>();
            while (points.Count < count)
            {
                double x = r.NextDouble() * 2 - 1, y = r.NextDouble() * 2 - 1, z = r.NextDouble() * 2 - 1;
                double n = Math.Sqrt(x * x + y * y + z * z);
                if (n > 0.1 && n < 1)
                    points.Add(new MCvPoint3D32f((float)(cx + radius * x / n), (float)(cy + radius * y / n), (float)(cz + radius * z / n)));
            }
            return points.ToArray();
        }

        //Two perpendicular planes, z = 0 and x = 0, 20 x 20 points each
        private static MCvPoint3D32f[] TwoPlanes()
        {
            List<MCvPoint3D32f> points = new List<MCvPoint3D32f>();
            for (int i = 0; i < 20; i++)
                for (int j = 0; j < 20; j++)
                    points.Add(new MCvPoint3D32f(0.5f + i * 0.1f, j * 0.1f, 0));
            for (int i = 0; i < 20; i++)
                for (int j = 0; j < 20; j++)
                    points.Add(new MCvPoint3D32f(0, j * 0.1f, 0.5f + i * 0.1f));
            return points.ToArray();
        }

        private static Mat Neighbors(MCvPoint3D32f[] points, int k)
        {
            Mat m = new Mat(points.Length, k, DepthType.Cv32S, 1);
            m.SetTo(Enumerable.Range(0, points.Length).SelectMany(
                i => Enumerable.Range(0, points.Length).OrderBy(j => j == i ? -1 : Distance(points[i], points[j])).Take(k)).ToArray());
            return m;
        }

        [Test]
        public void TestSACSegmentationPlanes()
        {
            MCvPoint3D32f[] points = TwoPlanes();
            using (VectorOfPoint3D32F cloud = new VectorOfPoint3D32F(points))
            using (Mat labels = new Mat())
            using (Mat coefficients = new Mat())
            using (SACSegmentation sac = new SACSegmentation(SACSegmentation.ModelType.Plane, 0.01, 500))
            {
                EmguAssert.AreEqual(500, sac.MaxIterations, "MaxIterations");
                EmguAssert.AreEqual(0.01, sac.DistanceThreshold, "DistanceThreshold");
                sac.NumberOfModelsExpected = 2;
                sac.RandomGeneratorState = 5;
                EmguAssert.IsTrue(sac.RandomGeneratorState == 5, "RandomGeneratorState");
                EmguAssert.IsTrue(!sac.IsParallel, "IsParallel");

                EmguAssert.AreEqual(2, sac.Segment(cloud, labels, coefficients), "number of planes");
                EmguAssert.AreEqual(new Size(4, 2), coefficients.Size, "size of the coefficients");
                int[] l = Ints(labels);
                EmguAssert.AreEqual(points.Length, l.Length, "number of labels");
                EmguAssert.IsTrue(l.Take(400).Distinct().Count() == 1 && l.Skip(400).Distinct().Count() == 1 && l[0] != l[400] && l.Min() == 1, "labels");
                double[] c = new double[8];
                coefficients.CopyTo(c);
                int row = (l[0] - 1) * 4;
                double norm = Math.Sqrt(c[row] * c[row] + c[row + 1] * c[row + 1] + c[row + 2] * c[row + 2]);
                EmguAssert.IsTrue(Math.Abs(Math.Abs(c[row + 2] / norm) - 1) < 1e-3 && Math.Abs(c[row + 3] / norm) < 1e-2, "first plane");

                //the coefficients are optional
                EmguAssert.AreEqual(2, sac.Segment(cloud, labels), "without coefficients");
                using (Mat empty = new Mat())
                    Assert.Throws<CvException>(() => sac.Segment(empty, labels));
            }
        }

        [Test]
        public void TestSACSegmentationSphereLimits()
        {
            using (VectorOfPoint3D32F cloud = new VectorOfPoint3D32F(SpherePoints(500, 2, 1, -1, 3)))
            using (Mat labels = new Mat())
            using (Mat coefficients = new Mat())
            using (SACSegmentation sac = new SACSegmentation(SACSegmentation.ModelType.Sphere, 0.01, 500))
            {
                EmguAssert.IsTrue(sac.SacModelType == SACSegmentation.ModelType.Sphere, "SacModelType");
                sac.SetRadiusLimits(5, 10);
                double min, max;
                sac.GetRadiusLimits(out min, out max);
                EmguAssert.IsTrue(min == 5 && max == 10, "limits");
                EmguAssert.AreEqual(0, sac.Segment(cloud, labels, coefficients), "sphere outside the limits");
                EmguAssert.IsTrue(labels.IsEmpty, "no labels without a model");

                //OpenCV would still use the earlier limits here
                sac.SetRadiusLimits(1, 3);
                EmguAssert.AreEqual(1, sac.Segment(cloud, labels, coefficients), "sphere inside the limits");
                double[] c = new double[4];
                coefficients.CopyTo(c);
                EmguAssert.IsTrue(Math.Abs(c[0] - 1) < 0.05 && Math.Abs(c[1] + 1) < 0.05 && Math.Abs(c[2] - 3) < 0.05 && Math.Abs(c[3] - 2) < 0.05,
                    "sphere " + String.Join(",", c));
            }
        }

        [Test]
        public void TestNormalEstimateAndRegionGrowing()
        {
            MCvPoint3D32f[] points = TwoPlanes();
            using (VectorOfPoint3D32F cloud = new VectorOfPoint3D32F(points))
            using (Mat nnIdx = Neighbors(points, 8))
            using (Mat normals = new Mat())
            using (Mat curvatures = new Mat())
            using (Mat normals2 = new Mat())
            using (Mat labels = new Mat())
            using (VectorOfVectorOfInt regions = new VectorOfVectorOfInt())
            using (RegionGrowing3D rg = new RegionGrowing3D())
            {
                CvInvoke.NormalEstimate(normals, curvatures, cloud, nnIdx);
                float[] n = Floats(normals);
                EmguAssert.IsTrue(Enumerable.Range(0, 400).All(i => Math.Abs(Math.Abs(n[3 * i + 2]) - 1) < 1e-3), "normals of z = 0");
                EmguAssert.IsTrue(Enumerable.Range(400, 400).All(i => Math.Abs(Math.Abs(n[3 * i]) - 1) < 1e-3), "normals of x = 0");
                EmguAssert.IsTrue(Floats(curvatures).All(c => Math.Abs(c) < 1e-3), "curvatures");

                //OpenCV finds the neighbors
                CvInvoke.NormalEstimate(normals2, curvatures, cloud, null, 8);
                float[] n2 = Floats(normals2);
                EmguAssert.IsTrue(Enumerable.Range(0, 400).All(i => Math.Abs(Math.Abs(n2[3 * i + 2]) - 1) < 1e-3), "normals without neighbors");
                Assert.Throws<CvException>(() => CvInvoke.NormalEstimate(normals2, curvatures, cloud));

                EmguAssert.AreEqual(2, rg.Segment(regions, labels, cloud, normals, nnIdx), "number of regions");
                EmguAssert.IsTrue(regions.Size == 2 && regions[0].Size == 400 && regions[1].Size == 400, "regions");
                int[] l = Ints(labels);
                EmguAssert.IsTrue(l.Take(400).Distinct().Count() == 1 && l.Skip(400).Distinct().Count() == 1 && l[0] != l[400], "labels");

                //A second, smaller point cloud. OpenCV would use the seeds of the first one.
                MCvPoint3D32f[] small = points.Take(100).ToArray();
                using (VectorOfPoint3D32F cloud2 = new VectorOfPoint3D32F(small))
                using (Mat nnIdx2 = Neighbors(small, 5))
                using (Mat normalsSmall = new Mat(normals, new Rectangle(0, 0, 3, 100)))
                    EmguAssert.AreEqual(1, rg.Segment(regions, labels, cloud2, normalsSmall, nnIdx2), "second point cloud");

                //seeds and curvatures
                using (VectorOfInt seeds = new VectorOfInt(new[] { 450 }))
                    rg.SetSeeds(seeds);
                EmguAssert.AreEqual(1, rg.Segment(regions, labels, cloud, normals, nnIdx), "one seed");
                EmguAssert.IsTrue(Ints(labels)[450] == 1 && Ints(labels)[0] == 0, "labels with one seed");
                using (Mat high = new Mat(points.Length, 1, DepthType.Cv32F, 1))
                {
                    high.SetTo(new MCvScalar(1));
                    rg.SetCurvatures(high);
                    EmguAssert.AreEqual(0, rg.Segment(regions, labels, cloud, normals, nnIdx), "curvature above the threshold");
                    rg.CurvatureThreshold = 2;
                    EmguAssert.AreEqual(1, rg.Segment(regions, labels, cloud, normals, nnIdx), "curvature below the threshold");
                }

                rg.MinSize = 500;
                EmguAssert.AreEqual(0, rg.Segment(regions, labels, cloud, normals, nnIdx), "MinSize");

                //bad indexes must raise an error instead of a crash
                using (VectorOfInt seeds = new VectorOfInt(new[] { 100000000 }))
                    rg.SetSeeds(seeds);
                Assert.Throws<CvException>(() => rg.Segment(regions, labels, cloud, normals, nnIdx));
                using (RegionGrowing3D rg2 = new RegionGrowing3D())
                {
                    nnIdx.SetTo(new MCvScalar(100000000));
                    Assert.Throws<CvException>(() => rg2.Segment(regions, labels, cloud, normals, nnIdx));
                    Assert.Throws<CvException>(() => rg2.SmoothnessThreshold = 2);
                }
            }
        }

        [Test]
        public void TestPointCloudSampling()
        {
            MCvPoint3D32f[] points = RandomPoints(500, 10);
            HashSet<MCvPoint3D32f> all = new HashSet<MCvPoint3D32f>(points);
            using (VectorOfPoint3D32F cloud = new VectorOfPoint3D32F(points))
            using (Mat flags = new Mat())
            using (VectorOfPoint3D32F sampled = new VectorOfPoint3D32F())
            using (Mat sampledMat = new Mat())
            using (RNG rng = new RNG(7))
            using (Mat empty = new Mat())
            {
                int count = CvInvoke.VoxelGridSampling(flags, cloud, 5, 5, 5);
                EmguAssert.IsTrue(count >= 8 && count < 30, "voxel grid: " + count);
                EmguAssert.IsTrue((int)flags.Total == points.Length && CvInvoke.CountNonZero(flags) == count, "voxel grid flags");
                Assert.Throws<CvException>(() => CvInvoke.VoxelGridSampling(flags, empty, 5, 5, 5));
                Assert.Throws<CvException>(() => CvInvoke.VoxelGridSampling(flags, cloud, 0, 5, 5));

                CvInvoke.RandomSampling(sampled, cloud, 50);
                EmguAssert.IsTrue(sampled.Size == 50 && sampled.ToArray().Distinct().Count() == 50 && sampled.ToArray().All(all.Contains), "random sampling");
                CvInvoke.RandomSampling(sampledMat, cloud, 0.2f, rng);
                EmguAssert.AreEqual(new Size(3, 100), sampledMat.Size, "random sampling with a scale");
                Assert.Throws<CvException>(() => CvInvoke.RandomSampling(sampled, cloud, 501));

                EmguAssert.AreEqual(20, CvInvoke.FarthestPointSampling(flags, cloud, 20, 0, rng), "farthest point sampling");
                byte[] f = new byte[points.Length];
                flags.CopyTo(f);
                MCvPoint3D32f[] far = points.Where((p, i) => f[i] != 0).ToArray();
                EmguAssert.AreEqual(20, far.Length, "farthest point flags");
                EmguAssert.IsTrue(far.All(p => far.Count(q => Distance(p, q) < 2) == 1), "the points are far from each other");
                EmguAssert.AreEqual(50, CvInvoke.FarthestPointSampling(flags, cloud, 0.1f), "farthest point sampling with a scale");
                EmguAssert.IsTrue(CvInvoke.FarthestPointSampling(flags, cloud, 100, 8) < 20, "distance limit");
            }
        }

        [Test]
        public void TestVoxelGridEdge()
        {
            //Three points in three cells. OpenCV puts the last two in the same cell.
            MCvPoint3D32f[] points = { new MCvPoint3D32f(0, 0, 0), new MCvPoint3D32f(2, 0, 0), new MCvPoint3D32f(0, 1, 0) };
            using (VectorOfPoint3D32F cloud = new VectorOfPoint3D32F(points))
            using (Mat flags = new Mat())
            {
                EmguAssert.AreEqual(3, CvInvoke.VoxelGridSampling(flags, cloud, 1, 1, 1), "number of cells");
                EmguAssert.IsTrue((int)flags.Total == 3 && CvInvoke.CountNonZero(flags) == 3, "flags");
                EmguAssert.AreEqual(1, CvInvoke.VoxelGridSampling(flags, cloud, 3, 3, 3), "one cell");
            }
        }

        [Test]
        public void TestOctreeSearch()
        {
            foreach (float scale in new[] { 0.01f, 0.3f, 1f, 3f, 100f })
            {
                MCvPoint3D32f[] points = RandomPoints(300, scale, -scale / 3);
                MCvPoint3D32f query = new MCvPoint3D32f(scale / 4, scale / 5, scale / 6);
                MCvPoint3D32f[] sorted = points.OrderBy(p => Distance(p, query)).ToArray();
                float radius = (float)(Distance(sorted[24], query) + Distance(sorted[25], query)) / 2;
                using (VectorOfPoint3D32F cloud = new VectorOfPoint3D32F(points))
                using (Mat cloudMat = ToMat(points))
                using (Mat transposed = new Mat())
                using (Octree byDepth = new Octree(cloud, 8))
                using (Octree byResolution = new Octree(cloudMat, scale / 50.0))
                using (VectorOfPoint3D32F found = new VectorOfPoint3D32F())
                using (VectorOfFloat dists = new VectorOfFloat())
                {
                    CvInvoke.Transpose(cloudMat, transposed);
                    using (Octree fromTransposed = new Octree(transposed, 5))
                    foreach (Octree tree in new[] { byDepth, byResolution, fromTransposed })
                    {
                        EmguAssert.AreEqual(300, tree.Count, "Count");
                        EmguAssert.IsTrue(points.All(tree.IsPointInBound), "points in bound");
                        tree.KNNSearch(query, 10, found, dists);
                        EmguAssert.IsTrue(found.ToArray().SequenceEqual(sorted.Take(10)), "nearest points at scale " + scale);
                        double d = Distance(sorted[9], query);
                        EmguAssert.IsTrue(Math.Abs(dists[9] - d * d) < 1e-4 * d * d, "distances");
                        EmguAssert.AreEqual(25, tree.RadiusNNSearch(query, radius, found, dists), "radius search at scale " + scale);
                        EmguAssert.IsTrue(new HashSet<MCvPoint3D32f>(found.ToArray()).SetEquals(sorted.Take(25)), "points within the radius");
                    }
                }
            }
        }

        [Test]
        public void TestOctreeEdit()
        {
            MCvPoint3D32f a = new MCvPoint3D32f(1, 1, 1), b = new MCvPoint3D32f(1, 2, 3), c = new MCvPoint3D32f(1.5f, 1.5f, 1.5f);
            using (VectorOfPoint3D32F cloud = new VectorOfPoint3D32F(new[] { a, b, b }))
            using (Octree tree = new Octree(cloud, 4))
            using (VectorOfPoint3D32F found = new VectorOfPoint3D32F())
            using (VectorOfFloat dists = new VectorOfFloat())
            {
                EmguAssert.IsTrue(!tree.InsertPoint(new MCvPoint3D32f(100, 0, 0)), "point outside");
                EmguAssert.IsTrue(!tree.IsPointInBound(new MCvPoint3D32f(100, 0, 0)), "not in bound");
                EmguAssert.IsTrue(!tree.DeletePoint(c), "no such point");
                EmguAssert.IsTrue(tree.InsertPoint(c) && tree.Count == 4, "insert");
                tree.KNNSearch(c, 1, found);
                EmguAssert.IsTrue(found.Size == 1 && found[0].Equals(c), "inserted point");
                tree.KNNSearch(c, 100, found);
                EmguAssert.AreEqual(4, found.Size, "k above the number of points");
                EmguAssert.IsTrue(tree.DeletePoint(b) && tree.Count == 2, "both equal points are deleted");
                EmguAssert.IsTrue(tree.DeletePoint(a) && tree.DeletePoint(c) && tree.Count == 0, "all deleted");

                //OpenCV crashes here
                tree.KNNSearch(c, 5, found, dists);
                EmguAssert.IsTrue(found.Size == 0 && dists.Size == 0, "empty tree");
                tree.GetPointCloud(found);
                EmguAssert.AreEqual(0, found.Size, "empty point cloud");
                EmguAssert.IsTrue(tree.InsertPoint(a), "insert again");
                tree.KNNSearch(c, 5, found);
                EmguAssert.AreEqual(1, found.Size, "after inserting again");
                EmguAssert.IsTrue(tree.Count == 1 && found[0].Equals(a), "only the new point");

                //empty the tree many times, with every point of a grid as the next one
                for (int i = 0; i < 125; i++)
                {
                    MCvPoint3D32f next = new MCvPoint3D32f(1 + (i % 5) * 0.5f, 1 + (i / 5 % 5) * 0.5f, 1 + (i / 25) * 0.5f);
                    tree.KNNSearch(next, 5, found);
                    EmguAssert.IsTrue(found.Size == 1 && tree.DeletePoint(found[0]) && !tree.DeletePoint(next), "delete " + i);
                    EmguAssert.IsTrue(tree.RadiusNNSearch(next, 100, found) == 0 && tree.Count == 0, "empty " + i);
                    EmguAssert.IsTrue(tree.InsertPoint(next), "insert " + i);
                    EmguAssert.IsTrue(tree.RadiusNNSearch(next, 100, found) == 1 && found[0].Equals(next), "one point " + i);
                }

                Assert.Throws<CvException>(() => tree.KNNSearch(c, 0, found));
                Assert.Throws<CvException>(() => tree.RadiusNNSearch(c, -1, found));
                using (Mat colors = new Mat())
                    Assert.Throws<CvException>(() => tree.RadiusNNSearch(c, 1, found, null, colors));
            }

            //one point, or only equal points
            using (VectorOfPoint3D32F cloud = new VectorOfPoint3D32F(new[] { a, a }))
            using (Octree tree = new Octree(cloud, 3))
            using (VectorOfPoint3D32F found = new VectorOfPoint3D32F())
            {
                tree.KNNSearch(b, 5, found);
                EmguAssert.AreEqual(2, found.Size, "equal points");
            }

            using (VectorOfPoint3D32F empty = new VectorOfPoint3D32F())
            using (VectorOfPoint3D32F nan = new VectorOfPoint3D32F(new[] { a, new MCvPoint3D32f(float.NaN, 0, 0) }))
            using (VectorOfPoint3D32F far = new VectorOfPoint3D32F(new[] { new MCvPoint3D32f(1e9f, 0, 0) }))
            using (VectorOfPoint3D32F one = new VectorOfPoint3D32F(new[] { a }))
            {
                Assert.Throws<CvException>(() => new Octree(empty, 3));
                Assert.Throws<CvException>(() => new Octree(nan, 3));
                Assert.Throws<CvException>(() => new Octree(far, 3));
                Assert.Throws<CvException>(() => new Octree(one, 31));
                Assert.Throws<CvException>(() => new Octree(one, 0.0));
                Assert.Throws<ArgumentOutOfRangeException>(() => new Octree(one, 0));
            }
        }

        [Test]
        public void TestOctreeColors()
        {
            MCvPoint3D32f[] points = { new MCvPoint3D32f(0, 0, 0), new MCvPoint3D32f(0.01f, 0, 0), new MCvPoint3D32f(5, 5, 5) };
            MCvPoint3D32f[] colors = { new MCvPoint3D32f(10, 0, 0), new MCvPoint3D32f(20, 0, 0), new MCvPoint3D32f(0, 0, 90) };
            using (VectorOfPoint3D32F cloud = new VectorOfPoint3D32F(points))
            using (VectorOfPoint3D32F cloudColors = new VectorOfPoint3D32F(colors))
            using (Octree tree = new Octree(cloud, 1.0, cloudColors))
            using (VectorOfPoint3D32F p = new VectorOfPoint3D32F())
            using (VectorOfPoint3D32F c = new VectorOfPoint3D32F())
            {
                tree.GetPointCloud(p, c);
                EmguAssert.AreEqual(2, p.Size, "number of cells");
                MCvPoint3D32f[] centers = p.ToArray();
                int far = Distance(centers[0], points[2]) < 1 ? 0 : 1;
                EmguAssert.IsTrue(Distance(centers[far], points[2]) < 1 && Distance(centers[1 - far], points[0]) < 1, "centers");
                EmguAssert.IsTrue(c[far].Equals(colors[2]) && Distance(c[1 - far], new MCvPoint3D32f(15, 0, 0)) < 1e-4, "mean colors");
                EmguAssert.AreEqual(1, tree.RadiusNNSearch(points[2], 1, p, null, c), "radius");
                EmguAssert.IsTrue(c[0].Equals(colors[2]), "color");
                Assert.Throws<InvalidOperationException>(() => tree.DeletePoint(points[0]));
                Assert.Throws<CvException>(() => new Octree(cloud, 1.0, p));
            }
        }

        [Test]
        public void TestOctreeColorOfEachPoint()
        {
            MCvPoint3D32f[] points = RandomPoints(200, 3, -7);
            using (VectorOfPoint3D32F cloud = new VectorOfPoint3D32F(points))
            using (VectorOfPoint3D32F p = new VectorOfPoint3D32F())
            using (VectorOfPoint3D32F c = new VectorOfPoint3D32F())
                //the color of each point is its position
                for (int depth = 1; depth <= 12; depth++)
                    using (Octree tree = new Octree(cloud, depth, cloud))
                    {
                        EmguAssert.AreEqual(200, tree.RadiusNNSearch(points[0], 100, p, null, c), "all points");
                        EmguAssert.IsTrue(p.ToArray().SequenceEqual(c.ToArray()), "colors at depth " + depth);
                    }
        }

        [Test]
        public void TestFindPlanes()
        {
            //A flat wall at z = 2 on the left and one at z = 3 on the right
            using (Mat depth = new Mat(240, 320, DepthType.Cv32F, 1))
            using (Mat k = new Mat(3, 3, DepthType.Cv32F, 1))
            using (Mat points = new Mat())
            using (Mat normals = new Mat())
            using (Mat mask = new Mat())
            using (Mat coefficients = new Mat())
            {
                k.SetTo(new float[] { 300, 0, 160, 0, 300, 120, 0, 0, 1 });
                depth.SetTo(new MCvScalar(2));
                using (Mat right = new Mat(depth, new Rectangle(160, 0, 160, 240)))
                    right.SetTo(new MCvScalar(3));
                CvInvoke.DepthTo3d(depth, k, points);
                using (RgbdNormals rgbdNormals = new RgbdNormals(240, 320, DepthType.Cv32F, k))
                {
                    EmguAssert.IsTrue(rgbdNormals.Rows == 240 && rgbdNormals.Cols == 320 && rgbdNormals.WindowSize == 5
                        && rgbdNormals.Depth == DepthType.Cv32F && rgbdNormals.NormalMethod == RgbdNormals.Method.Fals, "RgbdNormals");
                    using (Mat k2 = new Mat())
                    {
                        rgbdNormals.GetK(k2);
                        rgbdNormals.SetK(k2);
                        EmguAssert.IsTrue(CvInvoke.Norm(k, k2, NormType.L1) < 1e-6, "K");
                    }
                    rgbdNormals.Apply(points, normals);
                }

                foreach (Mat n in new[] { null, normals })
                {
                    CvInvoke.FindPlanes(points, n, mask, coefficients);
                    EmguAssert.AreEqual(2, (int)coefficients.Total * coefficients.NumberOfChannels / 4, "number of planes");
                    float[] c = Floats(coefficients);
                    double[] d = { Math.Abs(c[3] / c[2]), Math.Abs(c[7] / c[6]) };
                    EmguAssert.IsTrue(Math.Abs(d.Min() - 2) < 0.02 && Math.Abs(d.Max() - 3) < 0.02, "distances");
                    byte[] m = new byte[240 * 320];
                    mask.CopyTo(m);
                    EmguAssert.IsTrue(m[120 * 320 + 60] < 2 && m[120 * 320 + 260] < 2 && m[120 * 320 + 60] != m[120 * 320 + 260], "mask");
                }

                //no plane: the old coefficients must not remain
                CvInvoke.FindPlanes(points, null, mask, coefficients, 40, 1000000);
                EmguAssert.IsTrue(coefficients.IsEmpty, "no plane");

                Assert.Throws<CvException>(() => CvInvoke.FindPlanes(points, null, mask, coefficients, 0));
                using (Mat empty = new Mat())
                    Assert.Throws<CvException>(() => CvInvoke.FindPlanes(empty, null, mask, coefficients));
                using (Mat smaller = new Mat(normals, new Rectangle(0, 0, 100, 100)))
                    Assert.Throws<CvException>(() => CvInvoke.FindPlanes(points, smaller, mask, coefficients));
            }
        }

        [Test]
        public void TestOdometryFramesAndSettings()
        {
            //A curved surface, seen by a camera that moves along z
            Func<float, Mat> render = z =>
            {
                float[] d = new float[240 * 320];
                for (int y = 0; y < 240; y++)
                    for (int x = 0; x < 320; x++)
                        d[y * 320 + x] = 1.5f + z + 0.1f * (float)(Math.Sin(x * 0.05) + Math.Cos(y * 0.04));
                Mat m = new Mat(240, 320, DepthType.Cv32F, 1);
                m.SetTo(d);
                return m;
            };
            using (OdometrySettings settings = new OdometrySettings())
            using (Mat k = new Mat(3, 3, DepthType.Cv64F, 1))
            using (Mat k2 = new Mat())
            using (Mat depth0 = render(0))
            using (Mat depth1 = render(0.02f))
            using (Mat rt = new Mat())
            using (Mat rt2 = new Mat())
            {
                k.SetTo(new double[] { 300, 0, 160, 0, 300, 120, 0, 0, 1 });
                settings.SetCameraMatrix(k);
                settings.GetCameraMatrix(k2);
                EmguAssert.AreEqual(300f, Floats(k2)[0], "camera matrix");
                int levels = settings.IterCounts.Length;
                EmguAssert.IsTrue(levels > 0 && settings.MinGradientMagnitudes.Length == levels, "default levels");
                settings.IterCounts = new[] { 7, 8, 9 };
                settings.MinGradientMagnitudes = new[] { 1f, 2f, 3f };
                EmguAssert.IsTrue(settings.IterCounts.SequenceEqual(new[] { 7, 8, 9 }) && settings.MinGradientMagnitudes.SequenceEqual(new[] { 1f, 2f, 3f }), "levels");
                settings.MaxDepth = 5;
                settings.NormalMethod = RgbdNormals.Method.CrossProduct;
                EmguAssert.IsTrue(settings.MaxDepth == 5 && settings.NormalMethod == RgbdNormals.Method.CrossProduct, "settings");
                settings.NormalMethod = RgbdNormals.Method.Fals;

                foreach (Odometry.OdometryAlgoType algo in new[] { Odometry.OdometryAlgoType.Common, Odometry.OdometryAlgoType.Fast })
                    using (Odometry odometry = new Odometry(Odometry.OdometryType.Depth, settings, algo))
                    using (OdometryFrame frame0 = new OdometryFrame(depth0))
                    using (OdometryFrame frame1 = new OdometryFrame(depth1))
                    {
                        Assert.Throws<CvException>(() => odometry.Compute(frame0, frame1, rt));
                        odometry.PrepareFrames(frame0, frame1);
                        EmguAssert.IsTrue(odometry.Compute(frame0, frame1, rt), "compute from frames");
                        EmguAssert.IsTrue(odometry.Compute(depth0, depth1, rt2), "compute from images");
                        EmguAssert.IsTrue(CvInvoke.Norm(rt, rt2, NormType.L1) < 1e-3, "same result");
                        double[] t = new double[16];
                        rt.CopyTo(t);
                        EmguAssert.IsTrue(Math.Abs(t[11] - 0.02) < 0.005 && Math.Abs(t[0] - 1) < 1e-2, "movement: " + String.Join(",", t));
                        odometry.PrepareFrame(frame0);
                        EmguAssert.IsTrue(odometry.Compute(frame0, frame0, rt), "same frame");
                    }

                //OpenCV reads past the end of the shorter list
                settings.MinGradientMagnitudes = new[] { 1f };
                Assert.Throws<CvException>(() => new Odometry(Odometry.OdometryType.RgbDepth, settings));
            }
        }

        [Test]
        public void TestVolumeSettingsExtra()
        {
            using (VolumeSettings settings = new VolumeSettings(VolumeType.HashTsdf))
            {
                settings.GradientDeltaFactor = 0.25f;
                settings.VolumeUnitHideThreshold = 33;
                EmguAssert.IsTrue(settings.GradientDeltaFactor == 0.25f && settings.VolumeUnitHideThreshold == 33, "settings");
            }
        }

        //Textured strips at different depths, seen by a camera at x
        private static Mat RenderStrips(Mat[] textures, double[] depths, double cameraX)
        {
            Mat image = new Mat(480, 640, DepthType.Cv8U, 1);
            int height = 480 / depths.Length;
            for (int i = 0; i < depths.Length; i++)
                using (Mat shift = new Mat(2, 3, DepthType.Cv64F, 1))
                using (Mat strip = new Mat())
                using (Mat target = new Mat(image, new Rectangle(0, i * height, 640, height)))
                {
                    shift.SetTo(new double[] { 1, 0, -300 - 500 * cameraX / depths[i], 0, 1, 0 });
                    CvInvoke.WarpAffine(textures[i], strip, shift, new Size(640, height));
                    strip.CopyTo(target);
                }
            return image;
        }

        [Test]
        public void TestVisualOdometry()
        {
            double[] depths = { 4, 9, 5, 12, 6, 10, 4.5, 8 };
            Mat[] textures = new Mat[depths.Length];
            using (RNG rng = new RNG(3))
                for (int i = 0; i < textures.Length; i++)
                {
                    textures[i] = new Mat(480 / depths.Length, 1800, DepthType.Cv8U, 1);
                    using (ScalarArray low = new ScalarArray(0))
                    using (ScalarArray high = new ScalarArray(255))
                        rng.Fill(textures[i], RNG.DistType.Uniform, low, high);
                    CvInvoke.GaussianBlur(textures[i], textures[i], new Size(0, 0), 2);
                    CvInvoke.Normalize(textures[i], textures[i], 0, 255, NormType.MinMax);
                }

            using (ORB detector = new ORB(2000))
            using (BFMatcher matcher = new BFMatcher(DistanceType.Hamming, true))
            using (Mat k = new Mat(3, 3, DepthType.Cv64F, 1))
            using (OdometryParams parameters = new OdometryParams())
            {
                k.SetTo(new double[] { 500, 0, 320, 0, 500, 240, 0, 0, 1 });
                EmguAssert.IsTrue(parameters.MinInitInliers == 40 && parameters.LocalMapRadius == 7, "default parameters");
                parameters.DescProjThresh = 60;
                using (VisualOdometry odometry = new VisualOdometry(detector, matcher, k, null, parameters))
                using (OdometryParams copy = new OdometryParams())
                using (VectorOfMat trajectory = new VectorOfMat())
                using (Mat pose = new Mat())
                {
                    odometry.GetParams(copy);
                    EmguAssert.AreEqual(60.0, copy.DescProjThresh, "parameters");
                    EmguAssert.IsTrue(odometry.State == VisualOdometry.OdometryState.NotInitialized, "first state");
                    EmguAssert.AreEqual(0, odometry.GetMapPoints().Length, "empty map");

                    double[] positions = { 0, 0.5, 0.6, 0.7, 0.8, 0.9, 1.0 };
                    List<double> found = new List<double>();
                    foreach (double x in positions)
                        using (Mat image = RenderStrips(textures, depths, x))
                        {
                            bool ok = odometry.ProcessFrame(image);
                            EmguAssert.AreEqual(x > 0, ok, "frame at " + x);
                            odometry.GetLastPose(pose);
                            double[] t = new double[16];
                            pose.CopyTo(t);
                            found.Add(-t[3]);
                            EmguAssert.IsTrue(Math.Abs(t[7]) < 0.1 * Math.Abs(t[3]) + 1e-9 && Math.Abs(t[0] - 1) < 0.01, "pose " + String.Join(",", t));
                        }

                    //the scale is unknown, so compare with the first movement
                    for (int i = 2; i < positions.Length; i++)
                        EmguAssert.IsTrue(Math.Abs(found[i] / found[1] - positions[i] / positions[1]) < 0.1, "position " + i + ": " + found[i] / found[1]);

                    EmguAssert.IsTrue(odometry.State == VisualOdometry.OdometryState.Tracking, "tracking");
                    EmguAssert.IsTrue(odometry.NumKeyframes >= 2, "keyframes");
                    EmguAssert.IsTrue(odometry.NumMapPoints > 50, "map points");
                    MCvPoint3D32f[] map = odometry.GetMapPoints();
                    EmguAssert.IsTrue(map.Length > 50 && map.Count(p => p.Z > 0) > 0.95 * map.Length, "map");
                    odometry.GetTrajectory(trajectory);
                    EmguAssert.IsTrue(trajectory.Size >= 5 && trajectory[0].Size == new Size(4, 4), "trajectory: " + trajectory.Size);

                    odometry.SetParams(copy);
                    odometry.Reset();
                    EmguAssert.IsTrue(odometry.State == VisualOdometry.OdometryState.NotInitialized && odometry.NumMapPoints == 0, "reset");
                    using (Mat empty = new Mat())
                        EmguAssert.IsTrue(!odometry.ProcessFrame(empty), "empty image");
                }

                using (Mat bad = new Mat(2, 2, DepthType.Cv64F, 1))
                    Assert.Throws<CvException>(() => new VisualOdometry(detector, matcher, bad));
            }
            foreach (Mat t in textures)
                t.Dispose();
        }
    }
}
