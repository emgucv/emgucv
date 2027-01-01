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
    /// A DFT operator that keeps its CUFFT plan, so it is faster than <see cref="CudaInvoke.Dft"/> when many images of the same size are transformed.
    /// </summary>
    public class CudaDFT : SharedPtrObject
    {
        private Size _dftSize;
        private DxtType _flags;

        /// <summary>
        /// Create a DFT operator.
        /// </summary>
        /// <param name="dftSize">The image size.</param>
        /// <param name="flags">
        /// Optional flags. Rows, Scale, Inverse, ComplexInput and RealOutput are supported.
        /// Use ComplexInput when the source has 2 channels. A real (1 channel) source always gives a packed complex result, so RealOutput can only be used together with ComplexInput.
        /// </param>
        public CudaDFT(Size dftSize, DxtType flags = DxtType.Forward)
        {
            _dftSize = dftSize;
            _flags = flags;
            _ptr = CudaInvoke.cudaDFTCreate(ref dftSize, flags, ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// The image size this operator was created for
        /// </summary>
        public Size DftSize
        {
            get { return _dftSize; }
        }

        /// <summary>
        /// The flags this operator was created with
        /// </summary>
        public DxtType Flags
        {
            get { return _flags; }
        }

        /// <summary>
        /// Computes an FFT of a given image.
        /// </summary>
        /// <param name="image">Source image of the size given to the constructor: 1 channel 32-bit float, or 2 channels when the operator was created with ComplexInput. For ComplexInput | RealOutput the source is packed and only needs width / 2 + 1 columns.</param>
        /// <param name="result">Result image.</param>
        /// <param name="stream">Use a Stream to call the function asynchronously (non-blocking) or null to call the function synchronously (blocking).</param>
        public void Compute(IInputArray image, IOutputArray result, Stream stream = null)
        {
            using (InputArray iaImage = image.GetInputArray())
            using (OutputArray oaResult = result.GetOutputArray())
            {
                CudaInvoke.cudaDFTCompute(_ptr, ref _dftSize, _flags, iaImage, oaResult, stream);
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// Release all the unmanaged memory associated with this DFT operator
        /// </summary>
        protected override void DisposeObject()
        {
            if (IntPtr.Zero != _sharedPtr)
            {
                CudaInvoke.cudaDFTRelease(ref _sharedPtr);
                _ptr = IntPtr.Zero;
            }
        }
    }

    public static partial class CudaInvoke
    {
        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cudaDFTCreate(ref Size dftSize, DxtType flags, ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cudaDFTCompute(IntPtr dft, ref Size dftSize, DxtType flags, IntPtr image, IntPtr result, IntPtr stream);

        [DllImport(CvInvoke.ExternCudaLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cudaDFTRelease(ref IntPtr dft);
    }
}
