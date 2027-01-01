//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using Emgu.Util;
using System.Diagnostics;

namespace Emgu.CV.Dnn
{
    /// <summary>
    /// This class represents high-level API for classification models.
    /// </summary>
    public partial class ClassificationModel : Model
    {
        /// <summary>
        /// Create a new classification model
        /// </summary>
        /// <param name="model">Binary file contains trained weights.</param>
        /// <param name="config">Text file contains network configuration.</param>
        public ClassificationModel(String model, String config = null)
        {
            using (CvString csModel = new CvString(model))
            using (CvString csConfig = new CvString(config))
            {
                _ptr = DnnInvoke.cveDnnClassificationModelCreate1(
                    csModel,
                    csConfig,
                    ref _model);
            }
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Create model from deep learning network.
        /// </summary>
        /// <param name="net">DNN Network</param>
        public ClassificationModel(Net net)
        {
            _ptr = DnnInvoke.cveDnnClassificationModelCreate2(
                net,
                ref _model);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Given the input frame, create input blob, run net and return top-1 prediction.
        /// </summary>
        /// <param name="frame">The input image.</param>
        /// <param name="classId">The top label.</param>
        /// <param name="conf">The confident of the classification.</param>
        public void Classify(
            IInputArray frame,
            out int classId,
            out float conf)
        {
            classId = -1;
            conf = 0;

            using (InputArray iaFrame = frame.GetInputArray())
            {
                DnnInvoke.cveDnnClassificationModelClassify(
                    _ptr,
                    iaFrame,
                    ref classId,
                    ref conf);
            }
            CvInvoke.CheckError();
        }

        /// <summary>
        /// If true, the softmax function is applied to the output of the network, so that the confidence is between 0 and 1. The default is false.
        /// </summary>
        public bool EnableSoftmaxPostProcessing
        {
            get
            {
                bool result = DnnInvoke.cveDnnClassificationModelGetEnableSoftmaxPostProcessing(_ptr);
                CvInvoke.CheckError();
                return result;
            }
            set
            {
                DnnInvoke.cveDnnClassificationModelSetEnableSoftmaxPostProcessing(_ptr, value);
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// Release the memory associated with this detection model.
        /// </summary>
        protected override void DisposeObject()
        {
            if (_ptr != IntPtr.Zero)
            {
                DnnInvoke.cveDnnClassificationModelRelease(ref _ptr);
            }
            _model = IntPtr.Zero;

        }

    }

    public static partial class DnnInvoke
    {

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveDnnClassificationModelCreate1(IntPtr model, IntPtr config, ref IntPtr baseModel);
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveDnnClassificationModelCreate2(IntPtr network, ref IntPtr baseModel);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnClassificationModelRelease(ref IntPtr model);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnClassificationModelClassify(
            IntPtr classificationModel,
            IntPtr frame,
            ref int classId,
            ref float conf);


        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        internal static extern bool cveDnnClassificationModelGetEnableSoftmaxPostProcessing(
            IntPtr classificationModel);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnClassificationModelSetEnableSoftmaxPostProcessing(
            IntPtr classificationModel,
            [MarshalAs(CvInvoke.BoolMarshalType)] bool enable);
    }
}
