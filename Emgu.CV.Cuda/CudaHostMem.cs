//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------

using System;
using System.Drawing;
using System.Runtime.InteropServices;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using Emgu.Util;

namespace Emgu.CV.Cuda
{
    /// <summary>
    /// A host (CPU) memory block allocated by CUDA. Page-locked memory makes uploads and downloads faster and is needed for
    /// asynchronous (<see cref="Stream"/>) transfers to really run in the background.
    /// It can be passed to functions as an input or output array, for example <see cref="GpuMat.Download"/> and <see cref="GpuMat.Upload"/>.
    /// </summary>
    public class CudaHostMem : UnmanagedObject, IInputOutputArray
    {
        /// <summary>
        /// The type of the memory allocation
        /// </summary>
        public enum AllocType
        {
            /// <summary>
            /// Page-locked memory. It can't be swapped out by the operating system, so allocating a lot of it reduces the memory left for everything else.
            /// </summary>
            PageLocked = 1,
            /// <summary>
            /// Page-locked memory that is also mapped to the device address space. Only available when the device can map host memory, see <see cref="CreateGpuMatHeader"/>.
            /// </summary>
            Shared = 2,
            /// <summary>
            /// Write-combined page-locked memory: fast to write and to transfer to the device, slow to read on the host.
            /// </summary>
            WriteCombined = 4
        }

        /// <summary>
        /// Create an empty HostMem
        /// </summary>
        /// <param name="allocType">The type of the memory allocation</param>
        public CudaHostMem(AllocType allocType = AllocType.PageLocked)
        {
            _ptr = CudaInvoke.cudaHostMemCreate(allocType);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Create a HostMem of the given size
        /// </summary>
        /// <param name="rows">The number of rows</param>
        /// <param name="cols">The number of columns</param>
        /// <param name="depthType">The depth type</param>
        /// <param name="channels">The number of channels</param>
        /// <param name="allocType">The type of the memory allocation</param>
        public CudaHostMem(int rows, int cols, DepthType depthType, int channels, AllocType allocType = AllocType.PageLocked)
        {
            _ptr = CudaInvoke.cudaHostMemCreateWithSize(rows, cols, CvInvoke.MakeType(depthType, channels), allocType);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Create a HostMem with a copy of the data of a host array
        /// </summary>
        /// <param name="arr">The host array (for example a Mat) to copy the data from</param>
        /// <param name="allocType">The type of the memory allocation</param>
        public CudaHostMem(IInputArray arr, AllocType allocType = AllocType.PageLocked)
        {
            using (InputArray iaArr = arr.GetInputArray())
            {
                _ptr = CudaInvoke.cudaHostMemCreateFromInputArray(iaArr, allocType);
                CvInvoke.CheckError();
            }
        }

        private CudaHostMem(IntPtr ptr)
        {
            _ptr = ptr;
        }

        /// <summary>
        /// Allocates new memory unless the HostMem already has the specified size and type. Mat and GpuMat headers created earlier keep the old memory alive and keep pointing to it.
        /// </summary>
        /// <param name="rows">The number of rows</param>
        /// <param name="cols">The number of columns</param>
        /// <param name="depthType">The depth type</param>
        /// <param name="channels">The number of channels</param>
        public void Create(int rows, int cols, DepthType depthType, int channels)
        {
            CudaInvoke.cudaHostMemAllocate(_ptr, rows, cols, CvInvoke.MakeType(depthType, channels));
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Returns a deep copy, i.e. the data is copied
        /// </summary>
        /// <returns>A deep copy</returns>
        public CudaHostMem Clone()
        {
            IntPtr ptr = CudaInvoke.cudaHostMemClone(_ptr);
            CvInvoke.CheckError();
            return new CudaHostMem(ptr);
        }

        /// <summary>
        /// Creates another HostMem header for the same data, with a different number of channels and/or a different number of rows. The memory is released when the last header is disposed.
        /// </summary>
        /// <param name="channels">The new number of channels. Use 0 to keep the number of channels.</param>
        /// <param name="rows">The new number of rows. Use 0 to keep the number of rows.</param>
        /// <returns>The new header</returns>
        public CudaHostMem Reshape(int channels, int rows = 0)
        {
            IntPtr ptr = CudaInvoke.cudaHostMemReshape(_ptr, channels, rows);
            CvInvoke.CheckError();
            return new CudaHostMem(ptr);
        }

        private CudaHostMem CreateReference()
        {
            IntPtr ptr = CudaInvoke.cudaHostMemCreateCopy(_ptr);
            CvInvoke.CheckError();
            return new CudaHostMem(ptr);
        }

        /// <summary>
        /// Returns a Mat header for the HostMem data. No data is copied.
        /// The Mat keeps its own reference to the memory, so it stays valid after this HostMem is disposed or reallocated with <see cref="Create"/>.
        /// A Mat copied from the header natively (for example a region of it) does not keep the memory alive: keep the returned Mat as long as such a copy is used.
        /// </summary>
        /// <returns>A Mat header for the HostMem data. It is empty if the HostMem is empty.</returns>
        public Mat CreateMatHeader()
        {
            CudaHostMem reference = CreateReference();
            Mat header = new Mat();
            try
            {
                CudaInvoke.cudaHostMemCreateMatHeader(reference, header);
                CvInvoke.CheckError();
            }
            catch
            {
                header.Dispose();
                reference.Dispose();
                throw;
            }
            header._parent = reference;
            return header;
        }

        /// <summary>
        /// Maps the host memory to the device address space and returns a GpuMat header for it. No data is copied.
        /// This only works if the memory was allocated with <see cref="AllocType.Shared"/> and the device can map host memory.
        /// The GpuMat keeps its own reference to the memory, so it stays valid after this HostMem is disposed.
        /// </summary>
        /// <returns>A GpuMat header for the HostMem data.</returns>
        public GpuMat CreateGpuMatHeader()
        {
            CudaHostMem reference = CreateReference();
            GpuMat header = new GpuMat();
            try
            {
                CudaInvoke.cudaHostMemCreateGpuMatHeader(reference, header);
                CvInvoke.CheckError();
            }
            catch
            {
                header.Dispose();
                reference.Dispose();
                throw;
            }
            header._parent = reference;
            return header;
        }

        private void GetInfo(out int rows, out int cols, out int type, out UIntPtr step, out IntPtr data, out AllocType allocType, out bool isContinuous)
        {
            rows = 0;
            cols = 0;
            type = 0;
            step = UIntPtr.Zero;
            data = IntPtr.Zero;
            allocType = AllocType.PageLocked;
            isContinuous = false;
            CudaInvoke.cudaHostMemGetInfo(_ptr, ref rows, ref cols, ref type, ref step, ref data, ref allocType, ref isContinuous);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// The size: width == number of columns, height == number of rows
        /// </summary>
        public Size Size
        {
            get
            {
                GetInfo(out int rows, out int cols, out int type, out UIntPtr step, out IntPtr data, out AllocType allocType, out bool isContinuous);
                return new Size(cols, rows);
            }
        }

        /// <summary>
        /// The depth type
        /// </summary>
        public DepthType Depth
        {
            get
            {
                GetInfo(out int rows, out int cols, out int type, out UIntPtr step, out IntPtr data, out AllocType allocType, out bool isContinuous);
                return (DepthType)(type & 0x1f);
            }
        }

        /// <summary>
        /// The number of channels
        /// </summary>
        public int NumberOfChannels
        {
            get
            {
                GetInfo(out int rows, out int cols, out int type, out UIntPtr step, out IntPtr data, out AllocType allocType, out bool isContinuous);
                return (type >> 5) + 1;
            }
        }

        /// <summary>
        /// The number of bytes in a row, including padding
        /// </summary>
        public int Step
        {
            get
            {
                GetInfo(out int rows, out int cols, out int type, out UIntPtr step, out IntPtr data, out AllocType allocType, out bool isContinuous);
                return (int)step.ToUInt64();
            }
        }

        /// <summary>
        /// Pointer to the beginning of the data. It is only valid while this HostMem, or a header created from it, is alive.
        /// </summary>
        public IntPtr DataPointer
        {
            get
            {
                GetInfo(out int rows, out int cols, out int type, out UIntPtr step, out IntPtr data, out AllocType allocType, out bool isContinuous);
                return data;
            }
        }

        /// <summary>
        /// The type of the memory allocation
        /// </summary>
        public AllocType AllocationType
        {
            get
            {
                GetInfo(out int rows, out int cols, out int type, out UIntPtr step, out IntPtr data, out AllocType allocType, out bool isContinuous);
                return allocType;
            }
        }

        /// <summary>
        /// True if the data is continuous (no padding at the end of a row)
        /// </summary>
        public bool IsContinuous
        {
            get
            {
                GetInfo(out int rows, out int cols, out int type, out UIntPtr step, out IntPtr data, out AllocType allocType, out bool isContinuous);
                return isContinuous;
            }
        }

        /// <summary>
        /// True if no memory is allocated
        /// </summary>
        public bool IsEmpty
        {
            get
            {
                GetInfo(out int rows, out int cols, out int type, out UIntPtr step, out IntPtr data, out AllocType allocType, out bool isContinuous);
                return data == IntPtr.Zero;
            }
        }

        /// <summary>
        /// Pointer to the InputArray
        /// </summary>
        /// <returns>The input array</returns>
        public InputArray GetInputArray()
        {
            IntPtr ptr = CudaInvoke.cudaInputArrayFromHostMem(_ptr);
            CvInvoke.CheckError();
            return new InputArray(ptr, this);
        }

        /// <summary>
        /// Pointer to the OutputArray
        /// </summary>
        /// <returns>The output array</returns>
        public OutputArray GetOutputArray()
        {
            IntPtr ptr = CudaInvoke.cudaOutputArrayFromHostMem(_ptr);
            CvInvoke.CheckError();
            return new OutputArray(ptr, this);
        }

        /// <summary>
        /// Pointer to the InputOutputArray
        /// </summary>
        /// <returns>The input output array</returns>
        public InputOutputArray GetInputOutputArray()
        {
            IntPtr ptr = CudaInvoke.cudaInputOutputArrayFromHostMem(_ptr);
            CvInvoke.CheckError();
            return new InputOutputArray(ptr, this);
        }

        /// <summary>
        /// Release this reference to the memory. The memory itself is freed when the last header that refers to it is released.
        /// </summary>
        protected override void DisposeObject()
        {
            if (_ptr != IntPtr.Zero)
                CudaInvoke.cudaHostMemRelease(ref _ptr);
        }
    }

    public static partial class CudaInvoke
    {
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cudaHostMemCreate(CudaHostMem.AllocType allocType);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cudaHostMemCreateWithSize(int rows, int cols, int type, CudaHostMem.AllocType allocType);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cudaHostMemCreateFromInputArray(IntPtr arr, CudaHostMem.AllocType allocType);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cudaHostMemCreateCopy(IntPtr hostMem);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cudaHostMemRelease(ref IntPtr hostMem);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cudaHostMemAllocate(IntPtr hostMem, int rows, int cols, int type);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cudaHostMemClone(IntPtr hostMem);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cudaHostMemReshape(IntPtr hostMem, int cn, int rows);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cudaHostMemCreateMatHeader(IntPtr hostMem, IntPtr header);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cudaHostMemCreateGpuMatHeader(IntPtr hostMem, IntPtr header);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cudaHostMemGetInfo(
            IntPtr hostMem, ref int rows, ref int cols, ref int type, ref UIntPtr step, ref IntPtr data, ref CudaHostMem.AllocType allocType,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            ref bool isContinuous);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cudaInputArrayFromHostMem(IntPtr hostMem);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cudaOutputArrayFromHostMem(IntPtr hostMem);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cudaInputOutputArrayFromHostMem(IntPtr hostMem);
    }
}
