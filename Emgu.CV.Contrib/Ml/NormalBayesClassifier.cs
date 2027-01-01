//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------

using System;
using System.Runtime.InteropServices;
using Emgu.Util;

namespace Emgu.CV.ML
{
    /// <summary>
    /// A Normal Bayes Classifier
    /// </summary>
    public class NormalBayesClassifier : UnmanagedObject, IStatModel
    {
        private IntPtr _sharedPtr;

        private IntPtr _statModelPtr;
        private IntPtr _algorithmPtr;

        /// <summary>
        /// Create a normal Bayes classifier
        /// </summary>
        public NormalBayesClassifier()
        {
            _ptr = MlInvoke.cveNormalBayesClassifierDefaultCreate(ref _statModelPtr, ref _algorithmPtr, ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Predict the classes of samples and their probabilities
        /// </summary>
        /// <param name="samples">The samples, 32-bit floating point with one sample in each row</param>
        /// <param name="results">The class of each sample, 32-bit integer</param>
        /// <param name="probabilities">The probability of each class, 32-bit floating point with a row for each sample and a column for each class. Open CV doesn't scale them, so the sum is not 1.</param>
        /// <param name="flags">1 to get the index of the class instead of its label, otherwise 0</param>
        /// <returns>Always 0. Use the results instead.</returns>
        public float PredictProb(IInputArray samples, IOutputArray results, IOutputArray probabilities, int flags = 0)
        {
            using (InputArray iaSamples = samples.GetInputArray())
            using (OutputArray oaResults = results.GetOutputArray())
            using (OutputArray oaProbabilities = probabilities.GetOutputArray())
            {
                float result = MlInvoke.cveNormalBayesClassifierPredictProb(_ptr, iaSamples, oaResults, oaProbabilities, flags);
                CvInvoke.CheckError();
                return result;
            }
        }

        /// <summary>
        /// Release the memory associated with this classifier
        /// </summary>
        protected override void DisposeObject()
        {
            if (_ptr != IntPtr.Zero)
            {
                MlInvoke.cveNormalBayesClassifierRelease(ref _ptr, ref _sharedPtr);
                _statModelPtr = IntPtr.Zero;
                _algorithmPtr = IntPtr.Zero;
            }
        }

        IntPtr IStatModel.StatModelPtr
        {
            get { return _statModelPtr; }
        }

        IntPtr IAlgorithm.AlgorithmPtr
        {
            get { return _algorithmPtr; }
        }
    }

    public static partial class MlInvoke
    {
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern float cveNormalBayesClassifierPredictProb(IntPtr classifier, IntPtr samples, IntPtr results, IntPtr probabilities, int flags);
    }
}
