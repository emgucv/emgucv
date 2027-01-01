//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using Emgu.CV.Util;

namespace Emgu.CV.Text
{
    /// <summary>
    /// Connects the character classifiers that are written in C# to the native code. The native code only gets static
    /// functions and a number for each classifier, and releases the number when no decoder needs it anymore.
    /// </summary>
    internal static class OCRClassifierCallbacks
    {
        [UnmanagedFunctionPointer(CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        internal delegate bool NativeHmmEvaluate(IntPtr image, IntPtr classes, IntPtr confidences, IntPtr userData);

        [UnmanagedFunctionPointer(CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        internal delegate bool NativeBeamSearchEvaluate(IntPtr image, IntPtr probabilities, IntPtr windowCount, IntPtr userData);

        [UnmanagedFunctionPointer(CvInvoke.CvCallingConvention)]
        internal delegate void NativeRelease(IntPtr userData);

        internal static readonly NativeHmmEvaluate OnHmmEvaluate = HmmEvaluateHandler;
        internal static readonly NativeBeamSearchEvaluate OnBeamSearchEvaluate = BeamSearchEvaluateHandler;
        internal static readonly NativeRelease OnRelease = ReleaseHandler;

        private static readonly object _lock = new object();
        private static readonly Dictionary<int, Delegate> _handlers = new Dictionary<int, Delegate>();
        private static int _lastId;

        //The native code calls the classifier in the thread that called the decoder
        [ThreadStatic]
        private static Exception _error;

        internal static IntPtr Add(Delegate handler)
        {
            if (handler == null)
                throw new ArgumentNullException("handler");
            lock (_lock)
            {
                _lastId++;
                _handlers.Add(_lastId, handler);
                return new IntPtr(_lastId);
            }
        }

        /// <summary>
        /// Throw the exception of a classifier if there was one, otherwise the error of the native code if there was one.
        /// </summary>
        internal static void CheckError()
        {
            Exception error = _error;
            _error = null;
            try
            {
                CvInvoke.CheckError();
            }
            catch (CvException) when (error != null)
            {
            }
            if (error != null)
                ExceptionDispatchInfo.Capture(error).Throw();
        }

        private static Delegate Find(IntPtr userData)
        {
            lock (_lock)
                return _handlers[userData.ToInt32()];
        }

        //An exception can not pass through the native code, it would end the process. Keep it for CheckError.
#if UNITY_WSA || UNITY_ANDROID || UNITY_STANDALONE || UNITY_IOS || UNITY_WEBGL
        [AOT.MonoPInvokeCallback(typeof(NativeHmmEvaluate))]
#endif
        private static bool HmmEvaluateHandler(IntPtr image, IntPtr classes, IntPtr confidences, IntPtr userData)
        {
            try
            {
                OCRHMMClassifier.EvaluateCallback handler = (OCRHMMClassifier.EvaluateCallback)Find(userData);
                int[] classArray;
                double[] confidenceArray;
                using (Mat m = new Mat(image, false))
                    handler(m, out classArray, out confidenceArray);
                using (VectorOfInt vClasses = new VectorOfInt(classes, false))
                using (VectorOfDouble vConfidences = new VectorOfDouble(confidences, false))
                {
                    if (classArray != null && classArray.Length > 0)
                        vClasses.Push(classArray);
                    if (confidenceArray != null && confidenceArray.Length > 0)
                        vConfidences.Push(confidenceArray);
                }
                return true;
            }
            catch (Exception e)
            {
                _error = e;
                return false;
            }
        }

#if UNITY_WSA || UNITY_ANDROID || UNITY_STANDALONE || UNITY_IOS || UNITY_WEBGL
        [AOT.MonoPInvokeCallback(typeof(NativeBeamSearchEvaluate))]
#endif
        private static bool BeamSearchEvaluateHandler(IntPtr image, IntPtr probabilities, IntPtr windowCount, IntPtr userData)
        {
            try
            {
                OCRBeamSearchClassifier.EvaluateCallback handler = (OCRBeamSearchClassifier.EvaluateCallback)Find(userData);
                double[][] windows;
                using (Mat m = new Mat(image, false))
                    windows = handler(m);
                if (windows == null)
                    windows = new double[0][];
                using (VectorOfDouble vProbabilities = new VectorOfDouble(probabilities, false))
                {
                    foreach (double[] window in windows)
                    {
                        if (window == null || window.Length == 0 || window.Length != windows[0].Length)
                            throw new InvalidOperationException("The classifier must return the same number of probabilities for each window.");
                        vProbabilities.Push(window);
                    }
                }
                Marshal.WriteInt32(windowCount, windows.Length);
                return true;
            }
            catch (Exception e)
            {
                _error = e;
                return false;
            }
        }

#if UNITY_WSA || UNITY_ANDROID || UNITY_STANDALONE || UNITY_IOS || UNITY_WEBGL
        [AOT.MonoPInvokeCallback(typeof(NativeRelease))]
#endif
        private static void ReleaseHandler(IntPtr userData)
        {
            lock (_lock)
                _handlers.Remove(userData.ToInt32());
        }
    }
}
