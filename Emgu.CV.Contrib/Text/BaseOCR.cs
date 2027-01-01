//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------

using System;
using System.Drawing;
using System.Runtime.InteropServices;
using Emgu.CV.Util;

namespace Emgu.CV.Text
{
    /// <summary>
    /// The base class of the text recognizers of the Open CV text module.
    /// </summary>
    public abstract class BaseOCR : SharedPtrObject
    {
        /// <summary>
        /// A part of the recognized text
        /// </summary>
        public class Word
        {
            internal Word(Rectangle region, String text, float confidence)
            {
                Region = region;
                Text = text;
                Confidence = confidence;
            }

            /// <summary>
            /// The area of the image that has the word
            /// </summary>
            public Rectangle Region { get; private set; }

            /// <summary>
            /// The recognized text
            /// </summary>
            public String Text { get; private set; }

            /// <summary>
            /// The confidence. It depends on the recognizer and the length of the word, so only compare it with other results for the same word.
            /// </summary>
            public float Confidence { get; private set; }
        }

        /// <summary>
        /// Recognize the text of an image
        /// </summary>
        /// <param name="image">The image. See the class for the supported types.</param>
        /// <param name="mask">The optional mask. See the class for its meaning.</param>
        /// <returns>The recognized text, with a space between the words. Empty if there is none.</returns>
        public String Run(IInputArray image, IInputArray mask = null)
        {
            Word[] words;
            return Run(image, mask, out words);
        }

        /// <summary>
        /// Recognize the text of an image
        /// </summary>
        /// <param name="image">The image. See the class for the supported types.</param>
        /// <param name="mask">The mask, or null for none. See the class for its meaning.</param>
        /// <param name="words">The recognized words</param>
        /// <returns>The recognized text, with a space between the words. Empty if there is none.</returns>
        public String Run(IInputArray image, IInputArray mask, out Word[] words)
        {
            using (InputArray iaImage = image.GetInputArray())
            using (InputArray iaMask = mask == null ? InputArray.GetEmpty() : mask.GetInputArray())
            using (CvString text = new CvString())
            using (VectorOfRect rects = new VectorOfRect())
            using (VectorOfCvString texts = new VectorOfCvString())
            using (VectorOfFloat confidences = new VectorOfFloat())
            {
                TextInvoke.cveBaseOCRRun(_ptr, iaImage, iaMask, text, rects, texts, confidences);
                OCRClassifierCallbacks.CheckError();
                Rectangle[] rectArray = rects.ToArray();
                String[] textArray = texts.ToArray();
                float[] confidenceArray = confidences.ToArray();
                words = new Word[rectArray.Length];
                for (int i = 0; i < words.Length; i++)
                    words[i] = new Word(rectArray[i], textArray[i] ?? String.Empty, confidenceArray[i]);
                return text.ToString() ?? String.Empty;
            }
        }

        /// <summary>
        /// Release the unmanaged memory associated with this recognizer
        /// </summary>
        protected override void DisposeObject()
        {
            if (_sharedPtr != IntPtr.Zero)
            {
                TextInvoke.cveBaseOCRRelease(ref _sharedPtr);
                _ptr = IntPtr.Zero;
            }
        }
    }

    public static partial class TextInvoke
    {
        /// <summary>
        /// Create a table with the probability that one character follows another one, from a list of words. OCRHMMDecoder and OCRBeamSearchDecoder use it.
        /// </summary>
        /// <param name="vocabulary">The characters. Only ASCII characters are supported.</param>
        /// <param name="lexicon">The words that are expected in the images. They can only have characters of the vocabulary.</param>
        /// <param name="transitionProbabilities">The table, 64-bit floating point. It has one row for the first and one column for the second character.</param>
        public static void CreateOCRHMMTransitionsTable(String vocabulary, String[] lexicon, IOutputArray transitionProbabilities)
        {
            using (CvString csVocabulary = new CvString(vocabulary))
            using (VectorOfCvString vLexicon = new VectorOfCvString(lexicon))
            using (OutputArray oaTransitionProbabilities = transitionProbabilities.GetOutputArray())
                cveCreateOCRHMMTransitionsTable(csVocabulary, vLexicon, oaTransitionProbabilities);
            CvInvoke.CheckError();
        }

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveCreateOCRHMMTransitionsTable(IntPtr vocabulary, IntPtr lexicon, IntPtr transitionProbabilities);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveBaseOCRRun(IntPtr ocr, IntPtr image, IntPtr mask, IntPtr text, IntPtr rects, IntPtr texts, IntPtr confidences);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveBaseOCRRelease(ref IntPtr sharedPtr);
    }
}
