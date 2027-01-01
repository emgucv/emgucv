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
    /// Allocates temporary GpuMat buffers for the work of a <see cref="Stream"/>.
    /// When the memory pool is enabled (<see cref="CudaInvoke.SetBufferPoolUsage"/>), the buffers come from a stack of memory that the stream reserved, which is much faster than a normal allocation.
    /// The stack has to be released in the reverse order of the allocations, so the pool owns its buffers: release them with <see cref="ReleaseBuffer"/> (last one first), <see cref="ReleaseBuffers"/> or by disposing the pool. Disposing a buffer itself does nothing.
    /// </summary>
    public class CudaBufferPool : UnmanagedObject
    {
        private class Buffer : GpuMat
        {
            public Buffer(IntPtr ptr)
                : base(ptr, false)
            {
            }

            public void ReleaseMemory()
            {
                if (_ptr != IntPtr.Zero)
                    CudaInvoke.gpuMatRelease(ref _ptr);
            }
        }

        private List<Buffer> _buffers = new List<Buffer>();

        /// <summary>
        /// Gets the buffer pool of the given stream
        /// </summary>
        /// <param name="stream">The stream</param>
        public CudaBufferPool(Stream stream)
        {
            if (stream == null)
                throw new ArgumentNullException("stream");
            _ptr = CudaInvoke.cudaBufferPoolCreate(stream);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Allocates a new GpuMat of the given size and type. If the memory pool is not enabled, or the stack of the stream is full, the memory is allocated in the normal way.
        /// The GpuMat is owned by the pool: it is valid until it is released by <see cref="ReleaseBuffer"/>, <see cref="ReleaseBuffers"/> or the disposal of the pool. Do not keep a GpuMat made from it (a region, a reshape) longer than that.
        /// </summary>
        /// <param name="rows">The number of rows</param>
        /// <param name="cols">The number of columns</param>
        /// <param name="depthType">The depth type</param>
        /// <param name="channels">The number of channels</param>
        /// <returns>The buffer</returns>
        public GpuMat GetBuffer(int rows, int cols, DepthType depthType, int channels)
        {
            IntPtr ptr = CudaInvoke.cudaBufferPoolGetBuffer(_ptr, rows, cols, CvInvoke.MakeType(depthType, channels));
            CvInvoke.CheckError();
            Buffer buffer = new Buffer(ptr);
            _buffers.Add(buffer);
            return buffer;
        }

        /// <summary>
        /// Allocates a new GpuMat of the given size and type. See <see cref="GetBuffer(int, int, DepthType, int)"/>.
        /// </summary>
        /// <param name="size">The size</param>
        /// <param name="depthType">The depth type</param>
        /// <param name="channels">The number of channels</param>
        /// <returns>The buffer</returns>
        public GpuMat GetBuffer(Size size, DepthType depthType, int channels)
        {
            return GetBuffer(size.Height, size.Width, depthType, channels);
        }

        /// <summary>
        /// The number of buffers that are not released yet
        /// </summary>
        public int BufferCount
        {
            get { return _buffers.Count; }
        }

        /// <summary>
        /// Releases the buffer that was allocated last. The buffers have to be released in the reverse order of their allocation.
        /// </summary>
        /// <param name="buffer">The buffer to release. It must be the last buffer returned by GetBuffer that is not released yet.</param>
        public void ReleaseBuffer(GpuMat buffer)
        {
            if (_buffers.Count == 0 || !Object.ReferenceEquals(_buffers[_buffers.Count - 1], buffer))
                throw new InvalidOperationException("The buffers of a CudaBufferPool must be released in the reverse order of their allocation.");
            _buffers[_buffers.Count - 1].ReleaseMemory();
            _buffers.RemoveAt(_buffers.Count - 1);
        }

        /// <summary>
        /// Releases all the buffers, last one first. The GpuMat objects returned by GetBuffer must not be used after this.
        /// </summary>
        public void ReleaseBuffers()
        {
            for (int i = _buffers.Count - 1; i >= 0; i--)
                _buffers[i].ReleaseMemory();
            _buffers.Clear();
        }

        /// <summary>
        /// Release all the buffers and the pool
        /// </summary>
        protected override void DisposeObject()
        {
            if (_buffers != null)
                ReleaseBuffers();
            if (_ptr != IntPtr.Zero)
                CudaInvoke.cudaBufferPoolRelease(ref _ptr);
        }
    }

    public static partial class CudaInvoke
    {
        /// <summary>
        /// Enables or disables the memory pool of the streams. It is disabled by default.
        /// This must be called before the streams that should use the pool are created: a stream reserves its stack of memory when it is created.
        /// </summary>
        /// <param name="on">True to enable the memory pool</param>
        public static void SetBufferPoolUsage(bool on)
        {
            cudaSetBufferPoolUsage(on);
            CvInvoke.CheckError();
        }
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cudaSetBufferPoolUsage(
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool on);

        /// <summary>
        /// Sets the size of the memory pool of a device: <paramref name="stackCount"/> stacks of <paramref name="stackSize"/> bytes, one stack for each stream. The default is 5 stacks of 10 MB.
        /// This releases the current memory of the pool. Only call it when no Stream that was created with the memory pool enabled is alive and no buffer from a CudaBufferPool is in use, normally once at the start of the program.
        /// </summary>
        /// <param name="deviceId">The device, or -1 for all the devices</param>
        /// <param name="stackSize">The size of a stack in bytes</param>
        /// <param name="stackCount">The number of stacks</param>
        public static void SetBufferPoolConfig(int deviceId, ulong stackSize, int stackCount)
        {
            cudaSetBufferPoolConfig(deviceId, new UIntPtr(stackSize), stackCount);
            CvInvoke.CheckError();
        }
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cudaSetBufferPoolConfig(int deviceId, UIntPtr stackSize, int stackCount);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cudaBufferPoolCreate(IntPtr stream);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cudaBufferPoolRelease(ref IntPtr pool);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cudaBufferPoolGetBuffer(IntPtr pool, int rows, int cols, int type);

        /// <summary>
        /// Page-locks the memory of a Mat and maps it for the device, which makes uploads from it and downloads to it faster. Call <see cref="UnregisterPageLocked"/> before the memory of the Mat is released.
        /// </summary>
        /// <param name="m">The Mat. It must be continuous, and not already page-locked (for example a header of a <see cref="CudaHostMem"/>).</param>
        public static void RegisterPageLocked(Mat m)
        {
            cudaRegisterPageLocked(m);
            CvInvoke.CheckError();
        }
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cudaRegisterPageLocked(IntPtr m);

        /// <summary>
        /// Unmaps the memory of a Mat and makes it pageable again.
        /// </summary>
        /// <param name="m">A Mat that was given to <see cref="RegisterPageLocked"/></param>
        public static void UnregisterPageLocked(Mat m)
        {
            cudaUnregisterPageLocked(m);
            CvInvoke.CheckError();
        }
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cudaUnregisterPageLocked(IntPtr m);

        /// <summary>
        /// Makes sure that the array is at least as large as the given size, with the given type. If the memory that it already has is large enough, it is reused without a new allocation.
        /// </summary>
        /// <param name="rows">The minimum number of rows</param>
        /// <param name="cols">The minimum number of columns</param>
        /// <param name="depthType">The depth type</param>
        /// <param name="channels">The number of channels</param>
        /// <param name="arr">The array: a GpuMat, a CudaHostMem or a Mat</param>
        public static void EnsureSizeIsEnough(int rows, int cols, DepthType depthType, int channels, IOutputArray arr)
        {
            using (OutputArray oaArr = arr.GetOutputArray())
            {
                cudaEnsureSizeIsEnough(rows, cols, CvInvoke.MakeType(depthType, channels), oaArr);
                CvInvoke.CheckError();
            }
        }
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cudaEnsureSizeIsEnough(int rows, int cols, int type, IntPtr arr);
    }
}
