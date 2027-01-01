//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using Emgu.Util;

namespace Emgu.CV.Cuda
{
    /// <summary>
    /// Encapculates Cuda Stream. Provides interface for async coping.
    /// Passed to each function that supports async kernel execution.
    /// Reference counting is enabled
    /// </summary>
    public partial class Stream : UnmanagedObject
    {
        /// <summary>
        /// Create a new Cuda Stream
        /// </summary>
        public Stream()
        {
            _ptr = CudaInvoke.streamCreate();
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Create a new Cuda Stream
        /// </summary>
        /// <param name="flag">The cuda flags argument that determine the behaviors of the stream</param>
        public Stream(int flag)
        {
            _ptr = CudaInvoke.streamCreateWithFlag(flag);
            CvInvoke.CheckError();
        }

        private Stream(IntPtr ptr, bool wrap)
        {
            _ptr = ptr;
        }

        /// <summary>
        /// Create a Stream from an existing CUDA Runtime API stream (cudaStream_t), for example one created by another library.
        /// The CUDA stream is not created or destroyed by the returned Stream: it must stay valid for as long as the returned Stream is used.
        /// </summary>
        /// <param name="cudaStream">The CUDA stream (the value of a cudaStream_t, for example <see cref="CudaPtr"/> of another Stream)</param>
        /// <returns>A Stream that uses the CUDA stream</returns>
        public static Stream Wrap(IntPtr cudaStream)
        {
            IntPtr ptr = CudaInvoke.streamWrap(new UIntPtr(unchecked((ulong)cudaStream.ToInt64())));
            CvInvoke.CheckError();
            return new Stream(ptr, true);
        }

        /// <summary>
        /// Wait for the completion
        /// </summary>
        public void WaitForCompletion()
        {
            CudaInvoke.streamWaitForCompletion(_ptr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Check if the stream is completed
        /// </summary>
        public bool Completed
        {
            get
            {
                var result = CudaInvoke.streamQueryIfComplete(_ptr);
                CvInvoke.CheckError();
                return result;
            }
        }

        /*
        /// <summary>
        /// Copy the src GpuMat to dst GpuMat asyncronously
        /// </summary>
        /// <typeparam name="TDepth">The type of depth for the GpuMat</typeparam>
        /// <param name="src">The source matrix</param>
        /// <param name="dst">The destination matrix. Must be the same size and same number of channels</param>
        public void Copy<TDepth>(GpuMat<TDepth> src, GpuMat<TDepth> dst) where TDepth : new()
        {
           GpuInvoke.streamEnqueueCopy(_ptr, src, dst);
        }*/

        /// <summary>
        /// Release the stream
        /// </summary>
        protected override void DisposeObject()
        {
            if (!IntPtr.Zero.Equals(_ptr))
                CudaInvoke.streamRelease(ref _ptr);
        }
    }

    public static partial class CudaInvoke
    {
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr streamCreate();

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr streamCreateWithFlag(int flag);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr streamWrap(UIntPtr cudaStreamMemoryAddress);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void streamRelease(ref IntPtr stream);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void streamWaitForCompletion(IntPtr stream);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        internal static extern bool streamQueryIfComplete(IntPtr stream);
        /*
        [DllImport(CvInvoke.EXTERN_GPU_LIBRARY, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void streamEnqueueCopy(IntPtr stream, IntPtr src, IntPtr dst);
         */
    }
}
