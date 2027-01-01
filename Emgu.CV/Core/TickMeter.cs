//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------

using System;
using System.Runtime.InteropServices;
using Emgu.Util;

namespace Emgu.CV
{
    /// <summary>
    /// Measures the time of an operation that is repeated, such as processing the frames of a video.
    /// Call Start before and Stop after the operation.
    /// </summary>
    public partial class TickMeter : UnmanagedObject
    {
        /// <summary>
        /// Create a TickMeter
        /// </summary>
        public TickMeter()
        {
            _ptr = CvInvoke.cveTickMeterCreate();
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Start measuring
        /// </summary>
        public void Start()
        {
            CvInvoke.cveTickMeterStart(_ptr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Stop measuring, and add the time since Start to the total time. It does nothing if Start was not called.
        /// </summary>
        public void Stop()
        {
            CvInvoke.cveTickMeterStop(_ptr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Set the total time and the counter to 0
        /// </summary>
        public void Reset()
        {
            CvInvoke.cveTickMeterReset(_ptr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Release the unmanaged resources
        /// </summary>
        protected override void DisposeObject()
        {
            if (_ptr != IntPtr.Zero)
                CvInvoke.cveTickMeterRelease(ref _ptr);
        }
    }

    public static partial class CvInvoke
    {
        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveTickMeterCreate();

        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTickMeterStart(IntPtr tickMeter);

        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTickMeterStop(IntPtr tickMeter);

        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTickMeterReset(IntPtr tickMeter);

        [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTickMeterRelease(ref IntPtr tickMeter);
    }
}
