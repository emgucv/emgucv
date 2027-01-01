//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------

using System;
using System.Drawing;
using System.Runtime.InteropServices;
using Emgu.CV.Util;
using Emgu.Util;

namespace Emgu.CV.DnnObjdetect
{
    /// <summary>
    /// An object that InferBbox has found
    /// </summary>
    public struct InferBboxDetection
    {
        /// <summary>
        /// The bounding box, in an image of 416 x 416 pixels
        /// </summary>
        public Rectangle Region;

        /// <summary>
        /// The index of the class, from 0 to 19
        /// </summary>
        public int ClassId;

        /// <summary>
        /// The name of the class, for example "person"
        /// </summary>
        public String Label;

        /// <summary>
        /// The probability of the class
        /// </summary>
        public float Score;
    }

    /// <summary>
    /// Turns the output of the SqueezeDet network from OpenCV's dnn_objdetect module into detections. It only works for
    /// that network: images of 416 x 416 pixels, a grid of 23 x 23 cells with 9 anchors each, and the 20 classes of
    /// PASCAL VOC.
    /// </summary>
    public class InferBbox : UnmanagedObject
    {
        /// <summary>
        /// Create a new InferBbox from the network's output.
        /// </summary>
        /// <param name="deltaBbox">The relative coordinates of the bounding boxes, a 23 x 23 x 36 Mat of type Cv32F</param>
        /// <param name="classScores">The probability of each class, a 4761 x 20 Mat of type Cv32F</param>
        /// <param name="confScores">The confidence scores, a 23 x 23 x 9 Mat of type Cv32F</param>
        public InferBbox(Mat deltaBbox, Mat classScores, Mat confScores)
        {
            _ptr = DnnObjdetectInvoke.cveInferBboxCreate(deltaBbox, classScores, confScores);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Get the detections. Boxes of the same class that overlap are removed.
        /// </summary>
        /// <param name="thresh">The smallest probability of a detection</param>
        /// <returns>The detections</returns>
        public InferBboxDetection[] Filter(double thresh = 0.8)
        {
            using (VectorOfRect boxes = new VectorOfRect())
            using (VectorOfInt classIds = new VectorOfInt())
            using (VectorOfCvString labels = new VectorOfCvString())
            using (VectorOfFloat scores = new VectorOfFloat())
            {
                DnnObjdetectInvoke.cveInferBboxFilter(_ptr, thresh, boxes, classIds, labels, scores);
                CvInvoke.CheckError();
                InferBboxDetection[] result = new InferBboxDetection[boxes.Size];
                for (int i = 0; i < result.Length; i++)
                {
                    result[i].Region = boxes[i];
                    result[i].ClassId = classIds[i];
                    using (CvString label = labels[i])
                        result[i].Label = label.ToString();
                    result[i].Score = scores[i];
                }
                return result;
            }
        }

        /// <summary>
        /// Release the unmanaged memory associated with this InferBbox
        /// </summary>
        protected override void DisposeObject()
        {
            if (_ptr != IntPtr.Zero)
                DnnObjdetectInvoke.cveInferBboxRelease(ref _ptr);
        }
    }

    internal static class DnnObjdetectInvoke
    {
        static DnnObjdetectInvoke()
        {
            CvInvoke.Init();
        }

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveInferBboxCreate(IntPtr deltaBbox, IntPtr classScores, IntPtr confScores);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveInferBboxFilter(
            IntPtr inferBbox,
            double thresh,
            IntPtr boxes,
            IntPtr classIds,
            IntPtr labels,
            IntPtr scores);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveInferBboxRelease(ref IntPtr inferBbox);
    }
}
