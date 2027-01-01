//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------

using System;
using Emgu.CV.Util;
using Emgu.CV.ML.MlEnum;
using Emgu.Util;
using System.Runtime.InteropServices;

namespace Emgu.CV.ML
{
    /// <summary>
    /// Train data
    /// </summary>
    public partial class TrainData : Emgu.CV.Util.SharedPtrObject
    {

        /// <summary>
        /// The value that stands for a missing value of a sample
        /// </summary>
        public const float MissingValue = float.MaxValue;

        private TrainData()
        {
        }

        /// <summary>
        /// Creates training data from in-memory arrays.
        /// </summary>
        /// <param name="samples">Matrix of samples. It should have CV_32F type.</param>
        /// <param name="layoutType">Type of the layout.</param>
        /// <param name="response">Matrix of responses. If the responses are scalar, they should be stored as a single row or as a single column. The matrix should have type CV_32F or CV_32S (in the former case the responses are considered as ordered by default; in the latter case - as categorical)</param>
        /// <param name="varIdx">Vector specifying which variables to use for training. It can be an integer vector (CV_32S) containing 0-based variable indices or byte vector (CV_8U) containing a mask of active variables.</param>
        /// <param name="sampleIdx">Vector specifying which samples to use for training. It can be an integer vector (CV_32S) containing 0-based sample indices or byte vector (CV_8U) containing a mask of training samples.</param>
        /// <param name="sampleWeight">Optional vector with weights for each sample. It should have CV_32F type.</param>
        /// <param name="varType">Optional vector of type CV_8U and size &lt;number_of_variables_in_samples&gt; + &lt;number_of_variables_in_responses&gt;, containing types of each input and output variable.</param>
        public TrainData(
           IInputArray samples, DataLayoutType layoutType, IInputArray response,
           IInputArray varIdx = null, IInputArray sampleIdx = null,
           IInputArray sampleWeight = null, IInputArray varType = null
           )
        {
            using (InputArray iaSamples = samples.GetInputArray())
            using (InputArray iaResponse = response.GetInputArray())
            using (InputArray iaVarIdx = varIdx == null ? InputArray.GetEmpty() : varIdx.GetInputArray())
            using (InputArray iaSampleIdx = sampleIdx == null ? InputArray.GetEmpty() : sampleIdx.GetInputArray())
            using (InputArray iaSampleWeight = sampleWeight == null ? InputArray.GetEmpty() : sampleWeight.GetInputArray())
            using (InputArray iaVarType = varType == null ? InputArray.GetEmpty() : varType.GetInputArray())
            {
                _ptr = MlInvoke.cveTrainDataCreate(
                    iaSamples, layoutType, iaResponse, iaVarIdx, iaSampleIdx, iaSampleWeight,
                    iaVarType, ref _sharedPtr);
            }
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Get all samples, in the layout of this object
        /// </summary>
        /// <returns>The matrix. It is a copy.</returns>
        public Mat GetSamples()
        {
            Mat m = new Mat();
            MlInvoke.cveTrainDataGetSamples(_ptr, m);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Get the mask of the missing values, with the same size as the samples. Empty if there are none.
        /// </summary>
        /// <returns>The matrix. It is a copy.</returns>
        public Mat GetMissing()
        {
            Mat m = new Mat();
            MlInvoke.cveTrainDataGetMissing(_ptr, m);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Get the responses of the training samples
        /// </summary>
        /// <returns>The matrix. It is a copy.</returns>
        public Mat GetTrainResponses()
        {
            Mat m = new Mat();
            MlInvoke.cveTrainDataGetTrainResponses(_ptr, m);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Get the responses of the training samples as indices into the class labels. Empty if the responses are not categorical.
        /// </summary>
        /// <returns>The matrix. It is a copy.</returns>
        public Mat GetTrainNormCatResponses()
        {
            Mat m = new Mat();
            MlInvoke.cveTrainDataGetTrainNormCatResponses(_ptr, m);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Get the responses of the test samples. Empty if there are no test samples.
        /// </summary>
        /// <returns>The matrix. It is a copy.</returns>
        public Mat GetTestResponses()
        {
            Mat m = new Mat();
            MlInvoke.cveTrainDataGetTestResponses(_ptr, m);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Get the responses of the test samples as indices into the class labels. Empty if there are no test samples or the responses are not categorical.
        /// </summary>
        /// <returns>The matrix. It is a copy.</returns>
        public Mat GetTestNormCatResponses()
        {
            Mat m = new Mat();
            MlInvoke.cveTrainDataGetTestNormCatResponses(_ptr, m);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Get the responses of all samples
        /// </summary>
        /// <returns>The matrix. It is a copy.</returns>
        public Mat GetResponses()
        {
            Mat m = new Mat();
            MlInvoke.cveTrainDataGetResponses(_ptr, m);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Get the responses of all samples as indices into the class labels. Empty if the responses are not categorical.
        /// </summary>
        /// <returns>The matrix. It is a copy.</returns>
        public Mat GetNormCatResponses()
        {
            Mat m = new Mat();
            MlInvoke.cveTrainDataGetNormCatResponses(_ptr, m);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Get the weights of all samples
        /// </summary>
        /// <returns>The matrix. It is a copy.</returns>
        public Mat GetSampleWeights()
        {
            Mat m = new Mat();
            MlInvoke.cveTrainDataGetSampleWeights(_ptr, m);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Get the weights of the training samples
        /// </summary>
        /// <returns>The matrix. It is a copy.</returns>
        public Mat GetTrainSampleWeights()
        {
            Mat m = new Mat();
            MlInvoke.cveTrainDataGetTrainSampleWeights(_ptr, m);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Get the weights of the test samples. Empty if there are no test samples.
        /// </summary>
        /// <returns>The matrix. It is a copy.</returns>
        public Mat GetTestSampleWeights()
        {
            Mat m = new Mat();
            MlInvoke.cveTrainDataGetTestSampleWeights(_ptr, m);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Get the indices of the variables that are used. Empty if all are used.
        /// </summary>
        /// <returns>The matrix. It is a copy.</returns>
        public Mat GetVarIdx()
        {
            Mat m = new Mat();
            MlInvoke.cveTrainDataGetVarIdx(_ptr, m);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Get the types of the variables and then of the responses, one byte for each. See VarType for the values.
        /// </summary>
        /// <returns>The matrix. It is a copy.</returns>
        public Mat GetVarType()
        {
            Mat m = new Mat();
            MlInvoke.cveTrainDataGetVarType(_ptr, m);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Get a flag for each variable, which is 1 if the CSV file had text for it. Empty if the data is not from a CSV file.
        /// </summary>
        /// <returns>The matrix. It is a copy.</returns>
        public Mat GetVarSymbolFlags()
        {
            Mat m = new Mat();
            MlInvoke.cveTrainDataGetVarSymbolFlags(_ptr, m);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Get the indices of the training samples. Empty if all samples are used.
        /// </summary>
        /// <returns>The matrix. It is a copy.</returns>
        public Mat GetTrainSampleIdx()
        {
            Mat m = new Mat();
            MlInvoke.cveTrainDataGetTrainSampleIdx(_ptr, m);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Get the indices of the test samples. Empty if there are none.
        /// </summary>
        /// <returns>The matrix. It is a copy.</returns>
        public Mat GetTestSampleIdx()
        {
            Mat m = new Mat();
            MlInvoke.cveTrainDataGetTestSampleIdx(_ptr, m);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Get the test samples. Empty if there are none.
        /// </summary>
        /// <returns>The matrix. It is a copy.</returns>
        public Mat GetTestSamples()
        {
            Mat m = new Mat();
            MlInvoke.cveTrainDataGetTestSamples(_ptr, m);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Get the values that replace the missing values, for each variable and then for the responses
        /// </summary>
        /// <returns>The matrix. It is a copy.</returns>
        public Mat GetDefaultSubstValues()
        {
            Mat m = new Mat();
            MlInvoke.cveTrainDataGetDefaultSubstValues(_ptr, m);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Get the sorted class labels. Empty if the responses are not categorical.
        /// </summary>
        /// <returns>The matrix. It is a copy.</returns>
        public Mat GetClassLabels()
        {
            Mat m = new Mat();
            MlInvoke.cveTrainDataGetClassLabels(_ptr, m);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Get the start and end of each variable in the category map, as a matrix with two channels
        /// </summary>
        /// <returns>The matrix. It is a copy.</returns>
        public Mat GetCatOfs()
        {
            Mat m = new Mat();
            MlInvoke.cveTrainDataGetCatOfs(_ptr, m);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Get the category map, which has the sorted values of the categorical variables
        /// </summary>
        /// <returns>The matrix. It is a copy.</returns>
        public Mat GetCatMap()
        {
            Mat m = new Mat();
            MlInvoke.cveTrainDataGetCatMap(_ptr, m);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Get the training samples
        /// </summary>
        /// <param name="layoutType">The layout of the result</param>
        /// <param name="compressSamples">If true, only return the training samples. Otherwise, all samples can be returned.</param>
        /// <param name="compressVars">If true, only return the variables that are used. Otherwise, all variables can be returned.</param>
        /// <returns>The training samples. It is a copy.</returns>
        public Mat GetTrainSamples(DataLayoutType layoutType = DataLayoutType.RowSample, bool compressSamples = true, bool compressVars = true)
        {
            Mat m = new Mat();
            MlInvoke.cveTrainDataGetTrainSamples(_ptr, layoutType, compressSamples, compressVars, m);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Get the values of a sample
        /// </summary>
        /// <param name="sampleIdx">The index of the sample, of all samples</param>
        /// <param name="varIdx">The indices of the variables, or null for all</param>
        /// <returns>The values</returns>
        public float[] GetSample(int sampleIdx, int[] varIdx = null)
        {
            using (VectorOfInt vVarIdx = new VectorOfInt(varIdx ?? new int[0]))
            using (InputArray iaVarIdx = vVarIdx.GetInputArray())
            using (VectorOfFloat values = new VectorOfFloat())
            {
                MlInvoke.cveTrainDataGetSample(_ptr, iaVarIdx, sampleIdx, values);
                CvInvoke.CheckError();
                return values.ToArray();
            }
        }

        /// <summary>
        /// Get the values of a variable. Missing values are replaced.
        /// </summary>
        /// <param name="varIdx">The index of the variable</param>
        /// <param name="sampleIdx">The indices of the samples, or null for all</param>
        /// <returns>The values</returns>
        public float[] GetValues(int varIdx, int[] sampleIdx = null)
        {
            using (VectorOfInt vSampleIdx = new VectorOfInt(sampleIdx ?? new int[0]))
            using (InputArray iaSampleIdx = vSampleIdx.GetInputArray())
            using (VectorOfFloat values = new VectorOfFloat())
            {
                MlInvoke.cveTrainDataGetValues(_ptr, varIdx, iaSampleIdx, values);
                CvInvoke.CheckError();
                return values.ToArray();
            }
        }

        /// <summary>
        /// Get the values of a categorical variable, as indices into the sorted values of this variable
        /// </summary>
        /// <param name="varIdx">The index of the variable</param>
        /// <param name="sampleIdx">The indices of the samples, or null for all</param>
        /// <returns>The indices</returns>
        public int[] GetNormCatValues(int varIdx, int[] sampleIdx = null)
        {
            using (VectorOfInt vSampleIdx = new VectorOfInt(sampleIdx ?? new int[0]))
            using (InputArray iaSampleIdx = vSampleIdx.GetInputArray())
            using (VectorOfInt values = new VectorOfInt())
            {
                MlInvoke.cveTrainDataGetNormCatValues(_ptr, varIdx, iaSampleIdx, values);
                CvInvoke.CheckError();
                return values.ToArray();
            }
        }

        /// <summary>
        /// Get the number of different values of a categorical variable
        /// </summary>
        /// <param name="varIdx">The index of the variable</param>
        /// <returns>The number of values, or 0 if the variable is not categorical</returns>
        public int GetCatCount(int varIdx)
        {
            int result = MlInvoke.cveTrainDataGetCatCount(_ptr, varIdx);
            CvInvoke.CheckError();
            return result;
        }

        /// <summary>
        /// Get the texts of the CSV file. If a value of a sample was a text, the sample has the index into this array instead.
        /// </summary>
        /// <returns>The texts. The first one is always "?".</returns>
        public String[] GetNames()
        {
            using (VectorOfCvString names = new VectorOfCvString())
            {
                MlInvoke.cveTrainDataGetNames(_ptr, names);
                CvInvoke.CheckError();
                return names.ToArray();
            }
        }

        /// <summary>
        /// Split the samples into training and test samples
        /// </summary>
        /// <param name="count">The number of training samples. It must be less than the number of samples. With 0, all samples are for training.</param>
        /// <param name="shuffle">If true, select the training samples randomly. Otherwise, use the first ones.</param>
        public void SetTrainTestSplit(int count, bool shuffle = true)
        {
            MlInvoke.cveTrainDataSetTrainTestSplit(_ptr, count, shuffle);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Split the samples into training and test samples
        /// </summary>
        /// <param name="ratio">The part of the samples that is for training. At least one sample must be left for the test. With 0, all samples are for training.</param>
        /// <param name="shuffle">If true, select the training samples randomly. Otherwise, use the first ones.</param>
        public void SetTrainTestSplitRatio(double ratio, bool shuffle = true)
        {
            MlInvoke.cveTrainDataSetTrainTestSplitRatio(_ptr, ratio, shuffle);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Randomly select which samples are for training and for the test. The numbers don't change.
        /// </summary>
        public void ShuffleTrainTest()
        {
            MlInvoke.cveTrainDataShuffleTrainTest(_ptr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Copy some of the samples of a matrix
        /// </summary>
        /// <param name="matrix">The matrix, with one channel that is a 32-bit integer or a 32-bit or 64-bit floating point number</param>
        /// <param name="idx">The indices of the samples, 32-bit integers. If it is empty, copy all.</param>
        /// <param name="layoutType">The layout of the matrix</param>
        /// <param name="result">The samples</param>
        public static void GetSubMatrix(IInputArray matrix, IInputArray idx, DataLayoutType layoutType, IOutputArray result)
        {
            using (InputArray iaMatrix = matrix.GetInputArray())
            using (InputArray iaIdx = idx.GetInputArray())
            using (OutputArray oaResult = result.GetOutputArray())
                MlInvoke.cveTrainDataGetSubMatrix(iaMatrix, iaIdx, layoutType, oaResult);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Load the data from a CSV file. Each line is a sample, and lines that start with # are ignored.
        /// </summary>
        /// <param name="fileName">The name of the file</param>
        /// <param name="headerLineCount">The number of lines to skip at the start</param>
        /// <param name="responseStartIdx">The index of the first column with responses. -1 for the last column, or -2 if there are no responses. They are 0 then.</param>
        /// <param name="responseEndIdx">The index after the last column with responses. -1 if there is only one column.</param>
        /// <param name="varTypeSpec">The types of the columns, for example "ord[0-3,5]cat[4]", or "ord" or "cat" if all have the same type. If it is empty, columns with text are categorical, and so is the response if it only has integers.</param>
        /// <param name="delimiter">The character between the values. A space is always one, too.</param>
        /// <param name="missing">The character that stands for a missing value</param>
        /// <returns>The data</returns>
        public static TrainData LoadFromCSV(String fileName, int headerLineCount = 0, int responseStartIdx = -1, int responseEndIdx = -1, String varTypeSpec = "", char delimiter = ',', char missing = '?')
        {
            TrainData data = new TrainData();
            using (CvString csFileName = new CvString(fileName))
            using (CvString csVarTypeSpec = new CvString(varTypeSpec))
                data._ptr = MlInvoke.cveTrainDataLoadFromCSV(csFileName, headerLineCount, responseStartIdx, responseEndIdx, csVarTypeSpec, delimiter, missing, ref data._sharedPtr);
            CvInvoke.CheckError();
            return data;
        }

        /// <summary>
        /// Release the unmanaged resources
        /// </summary>
        protected override void DisposeObject()
        {
            if (IntPtr.Zero != _sharedPtr)
            {
                MlInvoke.cveTrainDataRelease(ref _sharedPtr);
                _ptr = IntPtr.Zero;
            }
        }
    }

    public static partial class MlInvoke
    {
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetSamples(IntPtr model, IntPtr result);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetMissing(IntPtr model, IntPtr result);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetTrainResponses(IntPtr model, IntPtr result);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetTrainNormCatResponses(IntPtr model, IntPtr result);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetTestResponses(IntPtr model, IntPtr result);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetTestNormCatResponses(IntPtr model, IntPtr result);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetResponses(IntPtr model, IntPtr result);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetNormCatResponses(IntPtr model, IntPtr result);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetSampleWeights(IntPtr model, IntPtr result);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetTrainSampleWeights(IntPtr model, IntPtr result);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetTestSampleWeights(IntPtr model, IntPtr result);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetVarIdx(IntPtr model, IntPtr result);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetVarType(IntPtr model, IntPtr result);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetVarSymbolFlags(IntPtr model, IntPtr result);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetTrainSampleIdx(IntPtr model, IntPtr result);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetTestSampleIdx(IntPtr model, IntPtr result);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetTestSamples(IntPtr model, IntPtr result);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetDefaultSubstValues(IntPtr model, IntPtr result);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetClassLabels(IntPtr model, IntPtr result);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetCatOfs(IntPtr model, IntPtr result);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetCatMap(IntPtr model, IntPtr result);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetTrainSamples(
            IntPtr data, DataLayoutType layout,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool compressSamples,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool compressVars,
            IntPtr result);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetSample(IntPtr data, IntPtr varIdx, int sampleIdx, IntPtr values);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetValues(IntPtr data, int varIdx, IntPtr sampleIdx, IntPtr values);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetNormCatValues(IntPtr data, int varIdx, IntPtr sampleIdx, IntPtr values);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveTrainDataGetCatCount(IntPtr data, int varIdx);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetNames(IntPtr data, IntPtr names);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataSetTrainTestSplit(
            IntPtr data, int count,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool shuffle);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataSetTrainTestSplitRatio(
            IntPtr data, double ratio,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool shuffle);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataShuffleTrainTest(IntPtr data);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTrainDataGetSubMatrix(IntPtr matrix, IntPtr idx, DataLayoutType layout, IntPtr result);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveTrainDataLoadFromCSV(IntPtr fileName, int headerLineCount, int responseStartIdx, int responseEndIdx, IntPtr varTypeSpec, int delimiter, int missing, ref IntPtr sharedPtr);
    }
}
