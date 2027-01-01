//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using Emgu.Util;
using System.Diagnostics;
using System.Drawing;
using Emgu.CV.Dnn;

namespace Emgu.CV
{
    /// <summary>
    /// The VIT tracker is a super lightweight dnn-based general object tracker. The model is about 767KB in size.
    /// It can report how certain it is, see TrackingScore, so it can tell when the object is lost.
    /// </summary>
    public partial class TrackerVit : Tracker
    {
        private IntPtr _sharedPtr;

        /// <summary>
        /// Create a VIT tracker
        /// </summary>
        /// <param name="net">Path to the model. Model download link: https://github.com/opencv/opencv_zoo/tree/main/models/object_tracking_vittrack</param>
        /// <param name="meanValue">The mean value of each channel, for pixel values from 0 to 1. If null, (0.485, 0.456, 0.406) is used.</param>
        /// <param name="stdValue">The standard deviation of each channel, for pixel values from 0 to 1. If null, (0.229, 0.224, 0.225) is used.</param>
        /// <param name="trackingScoreThreshold">If the tracking score is lower than this, the object is considered lost and Update returns false.</param>
        /// <param name="backend">The preferred DNN backend</param>
        /// <param name="target">The preferred DNN target</param>
        public TrackerVit(
            String net,
            MCvScalar? meanValue = null,
            MCvScalar? stdValue = null,
            float trackingScoreThreshold = 0.2f,
            Dnn.Backend backend = Dnn.Backend.Default,
            Dnn.Target target = Target.Cpu)
        {
            MCvScalar mean = meanValue ?? new MCvScalar(0.485, 0.456, 0.406);
            MCvScalar std = stdValue ?? new MCvScalar(0.229, 0.224, 0.225);
            using (CvString csNet = new CvString(net))
                _ptr = CvInvoke.cveTrackerVitCreate(
                    csNet,
                    ref mean,
                    ref std,
                    trackingScoreThreshold,
                    backend,
                    target,
                    ref _trackerPtr,
                    ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Release the unmanaged resources associated with this tracker
        /// </summary>
        protected override void DisposeObject()
        {
            if (IntPtr.Zero != _ptr)
            {
                CvInvoke.cveTrackerVitRelease(ref _sharedPtr);
                _ptr = IntPtr.Zero;
            }

            base.DisposeObject();
        }
    }

    public static partial class CvInvoke
    {
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveTrackerVitCreate(
            IntPtr net,
            ref MCvScalar meanValue,
            ref MCvScalar stdValue,
            float trackingScoreThreshold,
            Dnn.Backend backend,
            Dnn.Target target,
            ref IntPtr tracker,
            ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrackerVitRelease(ref IntPtr sharedPtr);
    }
}
