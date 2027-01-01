//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------

using System;
using System.Runtime.InteropServices;
using System.Diagnostics;
using Emgu.CV.Structure;
using Emgu.Util;

namespace Emgu.CV.ML
{
    /// <summary>
    /// ML implements logistic regression, which is a probabilistic classification technique. 
    /// </summary>
    public partial class LogisticRegression : UnmanagedObject, IStatModel
    {
        private IntPtr _sharedPtr;

        private IntPtr _statModelPtr;
        private IntPtr _algorithmPtr;

        /// <summary>
        /// Specifies the kind of training method used.
        /// </summary>
        public enum TrainType
        {
            /// <summary>
            /// Batch method
            /// </summary>
            Batch,
            /// <summary>
            /// Set MiniBatchSize to a positive integer when using this method.
            /// </summary>
            MiniBatch
        }

        /// <summary>
        /// Specifies the kind of regularization to be applied. 
        /// </summary>
        public enum RegularizationMethod
        {
            /// <summary>
            /// Regularization disabled.
            /// </summary>
            Disable = -1,
            /// <summary>
            /// L1 norm
            /// </summary>
            L1 = 0,
            /// <summary>
            /// L2 norm
            /// </summary>
            L2 = 1
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LogisticRegression"/> class.
        /// </summary>
        public LogisticRegression()
        {
            _ptr = MlInvoke.cveLogisticRegressionCreate(ref _statModelPtr, ref _algorithmPtr, ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Return the pointer to the StatModel object
        /// </summary>
        public IntPtr StatModelPtr
        {
            get { return _statModelPtr; }
        }

        /// <summary>
        /// Return the pointer to the algorithm object
        /// </summary>
        public IntPtr AlgorithmPtr
        {
            get { return _algorithmPtr; }
        }

        /// <summary>
        /// Get the trained parameters, with one row for two classes, or otherwise one row for each class
        /// </summary>
        /// <returns>The matrix. It is a copy.</returns>
        public Mat GetLearntThetas()
        {
            Mat m = new Mat();
            MlInvoke.cveLogisticRegressionGetLearntThetas(_ptr, m);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Release the unmanaged resources
        /// </summary>
        protected override void DisposeObject()
        {
            if (_ptr != IntPtr.Zero)
            {
                MlInvoke.cveLogisticRegressionRelease(ref _ptr, ref _sharedPtr);
                _statModelPtr = IntPtr.Zero;
                _algorithmPtr = IntPtr.Zero;
            }
        }
    }

    public static partial class MlInvoke
    {
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveLogisticRegressionGetLearntThetas(IntPtr model, IntPtr result);
    }
}
