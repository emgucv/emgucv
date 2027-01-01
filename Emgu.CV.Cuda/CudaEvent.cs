//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using Emgu.Util;

namespace Emgu.CV.Cuda
{
    /// <summary>
    /// A CUDA event: a marker in the work of a <see cref="Stream"/>, used to wait for a point in the stream or to measure the time between two points.
    /// </summary>
    public class CudaEvent : UnmanagedObject
    {
        /// <summary>
        /// The flags for the creation of an event
        /// </summary>
        [Flags]
        public enum CreateFlags
        {
            /// <summary>
            /// Default event flag
            /// </summary>
            Default = 0x00,
            /// <summary>
            /// Event uses blocking synchronization
            /// </summary>
            BlockingSync = 0x01,
            /// <summary>
            /// Event will not record timing data
            /// </summary>
            DisableTiming = 0x02,
            /// <summary>
            /// Event is suitable for interprocess use. DisableTiming must be set
            /// </summary>
            Interprocess = 0x04
        }

        /// <summary>
        /// Create an event
        /// </summary>
        /// <param name="flags">The flags for the creation of the event</param>
        public CudaEvent(CreateFlags flags = CreateFlags.Default)
        {
            _ptr = CudaInvoke.cudaEventCreate(flags);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Records the event: it completes when all the work submitted to the stream before this call is done.
        /// </summary>
        /// <param name="stream">The stream. Use null for the default stream.</param>
        public void Record(Stream stream = null)
        {
            CudaInvoke.cudaEventRecord(_ptr, stream);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// True if the work captured by the last <see cref="Record"/> is done. Also true if the event was never recorded.
        /// </summary>
        public bool Completed
        {
            get
            {
                bool result = CudaInvoke.cudaEventQueryIfComplete(_ptr);
                CvInvoke.CheckError();
                return result;
            }
        }

        /// <summary>
        /// Waits until the work captured by the last <see cref="Record"/> is done
        /// </summary>
        public void WaitForCompletion()
        {
            CudaInvoke.cudaEventWaitForCompletion(_ptr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Computes the elapsed time between two events. Both events must have been recorded, without the DisableTiming flag.
        /// </summary>
        /// <param name="start">The starting event</param>
        /// <param name="end">The ending event</param>
        /// <returns>The elapsed time in milliseconds</returns>
        public static float ElapsedTime(CudaEvent start, CudaEvent end)
        {
            float result = CudaInvoke.cudaEventElapsedTime(start, end);
            CvInvoke.CheckError();
            return result;
        }

        /// <summary>
        /// Release the event
        /// </summary>
        protected override void DisposeObject()
        {
            if (_ptr != IntPtr.Zero)
                CudaInvoke.cudaEventRelease(ref _ptr);
        }
    }

    public static partial class CudaInvoke
    {
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cudaEventCreate(CudaEvent.CreateFlags flags);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cudaEventRelease(ref IntPtr e);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cudaEventRecord(IntPtr e, IntPtr stream);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        internal static extern bool cudaEventQueryIfComplete(IntPtr e);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cudaEventWaitForCompletion(IntPtr e);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern float cudaEventElapsedTime(IntPtr start, IntPtr end);
    }
}
