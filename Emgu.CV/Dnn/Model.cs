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
using System.Drawing;

namespace Emgu.CV.Dnn
{
    /// <summary>
    /// This class is presented high-level API for neural networks.
    /// </summary>
    public class Model : UnmanagedObject
    {
        internal Model()
        {
        }

        /// <summary>
        /// Create DNN model from network represented in one of the supported formats.
        /// </summary>
        /// <param name="model">Binary file contains trained weights.</param>
        /// <param name="config">Text file contains network configuration.</param>
        public Model(String model, String config)
        {
            using (CvString csModel = new CvString(model))
            using (CvString csConfig = new CvString(config))
            {
                _ptr = DnnInvoke.cveModelCreate(csModel, csConfig);
                CvInvoke.CheckError();
                _model = _ptr;
            }
        }

        /// <summary>
        /// Create model from deep learning network.
        /// </summary>
        /// <param name="network">DNN Network</param>
        public Model(Net network)
        {
            _ptr = DnnInvoke.cveModelCreateFromNet(network);
            CvInvoke.CheckError();
            _model = _ptr;
        }

        /// <summary>
        /// Given the input frame, create input blob, run net and return the output blobs.
        /// </summary>
        /// <param name="frame">The input image.</param>
        /// <param name="outs">Allocated output blobs, which will store results of the computation.</param>
        public void Predict(IInputArray frame, IOutputArrayOfArrays outs)
        {
            using (InputArray iaFrame = frame.GetInputArray())
            using (OutputArray oaOuts = outs.GetOutputArray())
            {
                DnnInvoke.cveModelPredict(_model, iaFrame, oaOuts);
            }
            CvInvoke.CheckError();
        }

        /// <summary>
        /// The pointer to the Model object
        /// </summary>
        protected IntPtr _model;

        /// <summary>
        /// Set scalefactor value for frame.
        /// </summary>
        /// <param name="scale">Multiplier for frame values.</param>
        public void SetInputScale(double scale)
        {
            DnnInvoke.cveModelSetInputScale(_model, scale);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Set mean value for frame.
        /// </summary>
        /// <param name="mean">Scalar with mean values which are subtracted from channels.</param>
        public void SetInputMean(MCvScalar mean)
        {
            DnnInvoke.cveModelSetInputMean(_model, ref mean);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Set input size for frame.
        /// </summary>
        /// <param name="size">New input size.</param>
        /// <remarks>If shape of the new blob less than 0, then frame size not change.</remarks>
        public void SetInputSize(Size size)
        {
            DnnInvoke.cveModelSetInputSize(_model, ref size);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Set flag crop for frame.
        /// </summary>
        /// <param name="crop">Flag which indicates whether image will be cropped after resize or not.</param>
        public void SetInputCrop(bool crop)
        {
            DnnInvoke.cveModelSetInputCrop(_model, crop);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Set flag swapRB for frame.
        /// </summary>
        /// <param name="swapRB">Flag which indicates that swap first and last channels.</param>
        public void SetInputSwapRB(bool swapRB)
        {
            DnnInvoke.cveModelSetInputSwapRB(_model, swapRB);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Set the scale factor of each channel.
        /// </summary>
        /// <param name="scale">The multipliers of the channels</param>
        public void SetInputScale(MCvScalar scale)
        {
            DnnInvoke.cveModelSetInputScale2(_model, ref scale);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Set the names of the outputs that <see cref="Predict"/> returns.
        /// </summary>
        /// <param name="outputNames">The names of the outputs</param>
        public void SetOutputNames(String[] outputNames)
        {
            using (VectorOfCvString vNames = new VectorOfCvString(outputNames))
                DnnInvoke.cveModelSetOutputNames(_model, vNames);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Enables or disables the Winograd compute branch. It can speed up 3x3 convolutions at a small loss of accuracy.
        /// </summary>
        /// <param name="useWinograd">True to enable the Winograd compute branch</param>
        public void EnableWinograd(bool useWinograd)
        {
            DnnInvoke.cveModelEnableWinograd(_model, useWinograd);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Release the memory associated with this Model.
        /// </summary>
        protected override void DisposeObject()
        {
            if (_ptr != IntPtr.Zero)
            {
                DnnInvoke.cveModelRelease(ref _ptr);
            }
            _model = IntPtr.Zero;
        }

        /// <summary>
        /// Ask network to use specific computation backend where it supported.
        /// </summary>
        /// <param name="value">The value</param>
        public void SetPreferableBackend(Backend value)
        {
            DnnInvoke.cveModelSetPreferableBackend(_model, value);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Ask network to make computations on specific target device.
        /// </summary>
        /// <param name="value">The value</param>
        public void SetPreferableTarget(Target value)
        {
            DnnInvoke.cveModelSetPreferableTarget(_model, value);
            CvInvoke.CheckError();
        }
    }

    public static partial class DnnInvoke
    {
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveModelCreate(IntPtr model, IntPtr config);
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveModelCreateFromNet(IntPtr network);
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveModelRelease(ref IntPtr model);


        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveModelPredict(IntPtr model, IntPtr frame, IntPtr outs);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveModelSetInputScale(
           IntPtr model,
           double scale);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveModelSetInputMean(
           IntPtr model,
           ref MCvScalar mean);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveModelSetInputSize(
            IntPtr model,
            ref Size size);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveModelSetInputCrop(
            IntPtr model,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool crop);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveModelSetInputSwapRB(
            IntPtr model,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool swapRB);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveModelSetPreferableBackend(IntPtr model, Backend backendId);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveModelSetPreferableTarget(IntPtr model, Target targetId);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveModelSetInputScale2(
            IntPtr model,
            ref MCvScalar scale);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveModelSetOutputNames(
            IntPtr model,
            IntPtr outputNames);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveModelEnableWinograd(
            IntPtr model,
            [MarshalAs(CvInvoke.BoolMarshalType)] bool useWinograd);
    }
}
