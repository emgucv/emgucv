//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------
using System;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Hfs;
using Emgu.CV.Util;

#if VS_TEST
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TestAttribute = Microsoft.VisualStudio.TestTools.UnitTesting.TestMethodAttribute;
using TestFixture = Microsoft.VisualStudio.TestTools.UnitTesting.TestClassAttribute;
#elif NETFX_CORE
using Microsoft.VisualStudio.TestPlatform.UnitTestFramework;
using TestAttribute = Microsoft.VisualStudio.TestPlatform.UnitTestFramework.TestMethodAttribute;
using TestFixture = Microsoft.VisualStudio.TestPlatform.UnitTestFramework.TestClassAttribute;
#else
using NUnit.Framework;
#endif

namespace Emgu.CV.Test
{
    [TestFixture]
    public class AutoTestHfs
    {
        /// <summary>
        /// When OpenCV is built with CUDA, HfsSegment needs a GPU even for the CPU functions. Skip the test without one.
        /// </summary>
        private static HfsSegment CreateHfsSegment(Mat image)
        {
            try
            {
                return new HfsSegment(image.Height, image.Width);
            }
            catch (CvException e) when (e.Message.Contains("no CUDA-capable device"))
            {
                Assert.Inconclusive("HfsSegment needs a GPU in a CUDA build.");
                throw;
            }
        }

        [Test]
        public void TestHfsSegmentCpu()
        {
            using (Mat image = EmguAssert.LoadMat("lena.jpg", ImreadModes.ColorBgr))
            using (HfsSegment hfs = CreateHfsSegment(image))
            using (Mat segmented = hfs.PerformSegmentCpu(image, true))
            {
                EmguAssert.IsTrue(!segmented.IsEmpty, "HfsSegment.PerformSegmentCpu output should not be empty");
                EmguAssert.AreEqual(image.Size, segmented.Size);
            }
        }

        [Test]
        public void TestHfsSegmentCpuIndexMap()
        {
            using (Mat image = EmguAssert.LoadMat("lena.jpg", ImreadModes.ColorBgr))
            using (HfsSegment hfs = CreateHfsSegment(image))
            using (Mat indexMap = hfs.PerformSegmentCpu(image, false))
            {
                EmguAssert.IsTrue(!indexMap.IsEmpty, "HfsSegment.PerformSegmentCpu index-map output should not be empty");
                EmguAssert.AreEqual(image.Size, indexMap.Size);
                EmguAssert.AreEqual(DepthType.Cv16U, indexMap.Depth);
            }
        }
    }
}
