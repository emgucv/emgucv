//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------

using System;
using System.Runtime.InteropServices;
using Emgu.CV.Util;

namespace Emgu.CV.Text
{
    /// <summary>
    /// Finds and recognizes characters for an OCRBeamSearchDecoder.
    /// </summary>
    public class OCRBeamSearchClassifier : SharedPtrObject
    {
        /// <summary>
        /// Recognizes the characters of a word. It usually moves a window from left to right over the image, and a window doesn't need to have a complete character.
        /// </summary>
        /// <param name="image">The image of the word, 8-bit with one channel. It can only be used during the call.</param>
        /// <returns>For each window, the probability of each character of the vocabulary</returns>
        public delegate double[][] EvaluateCallback(Mat image);

        /// <summary>
        /// Load a classifier from a file
        /// </summary>
        /// <param name="fileName">The file with the model. Open CV has the model OCRBeamSearch_CNN_model_data.xml.gz in the samples folder of the text module. Its vocabulary is OCRHMMClassifier.DefaultVocabulary.</param>
        public OCRBeamSearchClassifier(String fileName)
        {
            using (CvString csFileName = new CvString(fileName))
                _ptr = TextInvoke.cveOCRBeamSearchClassifierLoad(csFileName, ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Create a classifier that calls a function
        /// </summary>
        /// <param name="evaluate">The function that recognizes the characters. If it throws an exception, the decoder throws it, too.</param>
        public OCRBeamSearchClassifier(EvaluateCallback evaluate)
        {
            _ptr = TextInvoke.cveOCRBeamSearchClassifierCreate(OCRClassifierCallbacks.OnBeamSearchEvaluate, OCRClassifierCallbacks.OnRelease, OCRClassifierCallbacks.Add(evaluate), ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Recognize the characters of a word
        /// </summary>
        /// <param name="image">The image of the word, 8-bit with 1 or 3 channels</param>
        /// <returns>For each window, the probability of each character of the vocabulary</returns>
        public double[][] Evaluate(IInputArray image)
        {
            using (InputArray iaImage = image.GetInputArray())
            using (VectorOfDouble vProbabilities = new VectorOfDouble())
            {
                int windowCount = 0;
                TextInvoke.cveOCRBeamSearchClassifierEvaluate(_ptr, iaImage, vProbabilities, ref windowCount);
                OCRClassifierCallbacks.CheckError();
                double[] probabilities = vProbabilities.ToArray();
                double[][] windows = new double[windowCount][];
                for (int i = 0; i < windowCount; i++)
                {
                    windows[i] = new double[probabilities.Length / windowCount];
                    Array.Copy(probabilities, i * windows[i].Length, windows[i], 0, windows[i].Length);
                }
                return windows;
            }
        }

        /// <summary>
        /// Release the unmanaged memory associated with this classifier. Decoders that use it still work.
        /// </summary>
        protected override void DisposeObject()
        {
            if (_sharedPtr != IntPtr.Zero)
            {
                TextInvoke.cveOCRBeamSearchClassifierRelease(ref _sharedPtr);
                _ptr = IntPtr.Zero;
            }
        }
    }

    /// <summary>
    /// Recognizes a single word with a beam search. The image is 8-bit with 1 or 3 channels, and the characters don't
    /// need to be separated. The image should be wider than high, but only show one word. If it is more than about 20 times
    /// as wide as high, the search takes very long. The mask is ignored.
    /// </summary>
    public class OCRBeamSearchDecoder : BaseOCR
    {
        /// <summary>
        /// Create the decoder
        /// </summary>
        /// <param name="classifier">The character classifier. It can be disposed after this call.</param>
        /// <param name="vocabulary">The characters in the order of the classes of the classifier. Only ASCII characters are supported. Use OCRHMMClassifier.DefaultVocabulary for the model that Open CV provides.</param>
        /// <param name="transitionProbabilities">The table with the probability that one character follows another one. See TextInvoke.CreateOCRHMMTransitionsTable. Open CV has a table for English words, OCRHMM_transitions_table.xml.</param>
        /// <param name="beamSize">The number of candidates that the search keeps. A smaller number is faster but less accurate.</param>
        public OCRBeamSearchDecoder(OCRBeamSearchClassifier classifier, String vocabulary, IInputArray transitionProbabilities, int beamSize = 500)
        {
            using (CvString csVocabulary = new CvString(vocabulary))
            using (InputArray iaTransitionProbabilities = transitionProbabilities.GetInputArray())
                _ptr = TextInvoke.cveOCRBeamSearchDecoderCreate(classifier.SharedPtr, csVocabulary, iaTransitionProbabilities, beamSize, ref _sharedPtr);
            CvInvoke.CheckError();
        }
    }

    public static partial class TextInvoke
    {
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveOCRBeamSearchClassifierLoad(IntPtr fileName, ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveOCRBeamSearchClassifierCreate(OCRClassifierCallbacks.NativeBeamSearchEvaluate evaluate, OCRClassifierCallbacks.NativeRelease release, IntPtr userData, ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveOCRBeamSearchClassifierEvaluate(IntPtr classifier, IntPtr image, IntPtr probabilities, ref int windowCount);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveOCRBeamSearchClassifierRelease(ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveOCRBeamSearchDecoderCreate(IntPtr classifier, IntPtr vocabulary, IntPtr transitionProbabilities, int beamSize, ref IntPtr sharedPtr);
    }
}
