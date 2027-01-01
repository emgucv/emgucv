//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------

using System;
using System.Runtime.InteropServices;
using Emgu.CV.Util;

namespace Emgu.CV.Text
{
    /// <summary>
    /// Recognizes single characters for an OCRHMMDecoder.
    /// </summary>
    public class OCRHMMClassifier : SharedPtrObject
    {
        /// <summary>
        /// The type of a classifier that is loaded from a file
        /// </summary>
        public enum ClassifierType
        {
            /// <summary>
            /// K-nearest neighbors. It needs a binary image with a white character. Open CV has the model OCRHMM_knn_model_data.xml.gz.
            /// </summary>
            Knn = 0,

            /// <summary>
            /// A neural network. It needs an 8-bit image with 1 or 3 channels. Open CV has the model OCRBeamSearch_CNN_model_data.xml.gz.
            /// </summary>
            Cnn = 1
        }

        /// <summary>
        /// Recognizes a single character
        /// </summary>
        /// <param name="image">The image of the character. It can only be used during the call.</param>
        /// <param name="classes">The possible characters as indices into the vocabulary, the most likely one first. At least one is needed.</param>
        /// <param name="confidences">The probability of each of them</param>
        public delegate void EvaluateCallback(Mat image, out int[] classes, out double[] confidences);

        /// <summary>
        /// The vocabulary of the models that Open CV provides
        /// </summary>
        public const String DefaultVocabulary = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        /// <summary>
        /// Load a classifier from a file
        /// </summary>
        /// <param name="fileName">The file with the model. Open CV has models in the samples folder of the text module.</param>
        /// <param name="type">The type of the classifier</param>
        public OCRHMMClassifier(String fileName, ClassifierType type)
        {
            using (CvString csFileName = new CvString(fileName))
                _ptr = TextInvoke.cveOCRHMMClassifierLoad(csFileName, type, ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Create a classifier that calls a function
        /// </summary>
        /// <param name="evaluate">The function that recognizes a character. If it throws an exception, the decoder throws it, too.</param>
        public OCRHMMClassifier(EvaluateCallback evaluate)
        {
            _ptr = TextInvoke.cveOCRHMMClassifierCreate(OCRClassifierCallbacks.OnHmmEvaluate, OCRClassifierCallbacks.OnRelease, OCRClassifierCallbacks.Add(evaluate), ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Recognize a single character
        /// </summary>
        /// <param name="image">The image of the character</param>
        /// <param name="classes">The possible characters as indices into the vocabulary, the most likely one first. Empty if there is no character.</param>
        /// <param name="confidences">The probability of each of them</param>
        public void Evaluate(IInputArray image, out int[] classes, out double[] confidences)
        {
            using (InputArray iaImage = image.GetInputArray())
            using (VectorOfInt vClasses = new VectorOfInt())
            using (VectorOfDouble vConfidences = new VectorOfDouble())
            {
                TextInvoke.cveOCRHMMClassifierEvaluate(_ptr, iaImage, vClasses, vConfidences);
                OCRClassifierCallbacks.CheckError();
                classes = vClasses.ToArray();
                confidences = vConfidences.ToArray();
            }
        }

        /// <summary>
        /// Release the unmanaged memory associated with this classifier. Decoders that use it still work.
        /// </summary>
        protected override void DisposeObject()
        {
            if (_sharedPtr != IntPtr.Zero)
            {
                TextInvoke.cveOCRHMMClassifierRelease(ref _sharedPtr);
                _ptr = IntPtr.Zero;
            }
        }
    }

    /// <summary>
    /// Recognizes a line of text with a hidden Markov model. Each character must be a separate white area of a binary
    /// image with one channel. This is the image itself, or the mask if there is one. Use the mask for the CNN classifier,
    /// so it can use the original image.
    /// </summary>
    public class OCRHMMDecoder : BaseOCR
    {
        /// <summary>
        /// Create the decoder
        /// </summary>
        /// <param name="classifier">The character classifier. It can be disposed after this call.</param>
        /// <param name="vocabulary">The characters in the order of the classes of the classifier. At most 62 ASCII characters. Use OCRHMMClassifier.DefaultVocabulary for the models that Open CV provides.</param>
        /// <param name="transitionProbabilities">The table with the probability that one character follows another one. See TextInvoke.CreateOCRHMMTransitionsTable. Open CV has a table for English words, OCRHMM_transitions_table.xml.</param>
        /// <param name="emissionProbabilities">The optional table with the probability that a character is recognized as another one, for the first character. 64-bit floating point, with one row and column for each character. By default, the identity matrix.</param>
        public OCRHMMDecoder(OCRHMMClassifier classifier, String vocabulary, IInputArray transitionProbabilities, IInputArray emissionProbabilities = null)
        {
            using (CvString csVocabulary = new CvString(vocabulary))
            using (InputArray iaTransitionProbabilities = transitionProbabilities.GetInputArray())
            using (InputArray iaEmissionProbabilities = emissionProbabilities == null ? InputArray.GetEmpty() : emissionProbabilities.GetInputArray())
                _ptr = TextInvoke.cveOCRHMMDecoderCreate(classifier.SharedPtr, csVocabulary, iaTransitionProbabilities, iaEmissionProbabilities, ref _sharedPtr);
            CvInvoke.CheckError();
        }
    }

    public static partial class TextInvoke
    {
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveOCRHMMClassifierLoad(IntPtr fileName, OCRHMMClassifier.ClassifierType type, ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveOCRHMMClassifierCreate(OCRClassifierCallbacks.NativeHmmEvaluate evaluate, OCRClassifierCallbacks.NativeRelease release, IntPtr userData, ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveOCRHMMClassifierEvaluate(IntPtr classifier, IntPtr image, IntPtr classes, IntPtr confidences);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveOCRHMMClassifierRelease(ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveOCRHMMDecoderCreate(IntPtr classifier, IntPtr vocabulary, IntPtr transitionProbabilities, IntPtr emissionProbabilities, ref IntPtr sharedPtr);
    }
}
