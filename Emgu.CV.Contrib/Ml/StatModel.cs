//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------

using System;
using Emgu.CV.ML.MlEnum;
using Emgu.Util;
using System.Runtime.InteropServices;

namespace Emgu.CV.ML
{
    /// <summary>
    /// Interface for statistical models in OpenCV ML.
    /// </summary>
    public interface IStatModel : IAlgorithm
    {
        /// <summary>
        /// Return the pointer to the StatModel object
        /// </summary>
        /// <returns>The pointer to the StatModel object</returns>
        IntPtr StatModelPtr { get; }
    }

    /// <summary>
    /// A statistic model
    /// </summary>
    public static class StatModelExtensions
    {
        /// <summary>
        /// Trains the statistical model.
        /// </summary>
        /// <param name="model">The stat model.</param>
        /// <param name="samples">The training samples.</param>
        /// <param name="layoutType">Type of the layout.</param>
        /// <param name="responses">Vector of responses associated with the training samples.</param>
        /// <returns>True if the training is successful.</returns>
        public static bool Train(this IStatModel model, IInputArray samples, DataLayoutType layoutType, IInputArray responses)
        {
            using (InputArray iaSamples = samples.GetInputArray())
            using (InputArray iaResponses = responses.GetInputArray())
            {
                bool result = MlInvoke.cveStatModelTrain(model.StatModelPtr, iaSamples, layoutType, iaResponses);
                CvInvoke.CheckError();
                return result;
            }
        }

        /// <summary>
        /// Trains the statistical model.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="trainData">The train data.</param>
        /// <param name="flags">The flags.</param>
        /// <returns>True if the training is successful.</returns>
        public static bool Train(this IStatModel model, TrainData trainData, int flags = 0)
        {
            bool result = MlInvoke.cveStatModelTrainWithData(model.StatModelPtr, trainData, flags);
            CvInvoke.CheckError();
            return result;
        }

        /// <summary>
        /// Predicts response(s) for the provided sample(s)
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="samples">The input samples, floating-point matrix.</param>
        /// <param name="results">The optional output matrix of results.</param>
        /// <param name="flags">The optional flags, model-dependent.</param>
        /// <returns>Response for the provided sample</returns>
        public static float Predict(this IStatModel model, IInputArray samples, IOutputArray results = null, int flags = 0)
        {
            using (InputArray iaSamples = samples.GetInputArray())
            using (OutputArray oaResults = results == null ? OutputArray.GetEmpty() : results.GetOutputArray())
            {
                float result = MlInvoke.cveStatModelPredict(model.StatModelPtr, iaSamples, oaResults, flags);
                CvInvoke.CheckError();
                return result;
            }
        }

        /// <summary>
        /// Get the number of variables of the training samples
        /// </summary>
        /// <param name="model">The statistic model</param>
        /// <returns>The number of variables</returns>
        public static int GetVarCount(this IStatModel model)
        {
            int result = MlInvoke.cveStatModelGetVarCount(model.StatModelPtr);
            CvInvoke.CheckError();
            return result;
        }

        /// <summary>
        /// Check if the model is trained
        /// </summary>
        /// <param name="model">The statistic model</param>
        /// <returns>True if the model is trained</returns>
        public static bool IsTrained(this IStatModel model)
        {
            bool result = MlInvoke.cveStatModelIsTrained(model.StatModelPtr);
            CvInvoke.CheckError();
            return result;
        }

        /// <summary>
        /// Check if the model is a classifier
        /// </summary>
        /// <param name="model">The statistic model</param>
        /// <returns>True if the model is a classifier, false if it is for regression</returns>
        public static bool IsClassifier(this IStatModel model)
        {
            bool result = MlInvoke.cveStatModelIsClassifier(model.StatModelPtr);
            CvInvoke.CheckError();
            return result;
        }

        /// <summary>
        /// Calculate the error of the model. The samples of the data must be rows.
        /// </summary>
        /// <param name="model">The statistic model</param>
        /// <param name="data">The data</param>
        /// <param name="test">If true, use the test samples of the data. Otherwise, or if there are none, use the training samples.</param>
        /// <param name="responses">The optional responses of the model</param>
        /// <returns>For a classifier, the percentage of the samples with a wrong class, from 0 to 100. Otherwise, the mean squared error.</returns>
        public static float CalcError(this IStatModel model, TrainData data, bool test, IOutputArray responses = null)
        {
            using (OutputArray oaResponses = responses == null ? OutputArray.GetEmpty() : responses.GetOutputArray())
            {
                float result = MlInvoke.cveStatModelCalcError(model.StatModelPtr, data, test, oaResponses);
                CvInvoke.CheckError();
                return result;
            }
        }
    }

    public static partial class MlInvoke
    {
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveStatModelGetVarCount(IntPtr model);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        internal static extern bool cveStatModelIsTrained(IntPtr model);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        internal static extern bool cveStatModelIsClassifier(IntPtr model);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern float cveStatModelCalcError(
            IntPtr model, IntPtr data,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool test,
            IntPtr responses);
    }
}
