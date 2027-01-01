//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------

using System;
using System.Drawing;
using System.Runtime.InteropServices;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using Emgu.Util;

namespace Emgu.CV
{
    /// <summary>
    /// Finds an arbitrary template in a grayscale image using the Generalized Hough Transform
    /// </summary>
    public abstract partial class GeneralizedHough : SharedPtrObject, IAlgorithm
    {
        /// <summary>
        /// Pointer to the unmanaged Algorithm object
        /// </summary>
        protected IntPtr _algorithmPtr;

        /// <summary>
        /// Pointer to the unmanaged Algorithm object
        /// </summary>
        public IntPtr AlgorithmPtr { get { return _algorithmPtr; } }

        /// <summary>
        /// Set the template to search for
        /// </summary>
        /// <param name="templ">The template, an 8-bit single-channel image</param>
        /// <param name="templCenter">The point of the template whose position is reported. If null, the center of the template is used.</param>
        public void SetTemplate(IInputArray templ, Point? templCenter = null)
        {
            Point center = templCenter ?? new Point(-1, -1);
            using (InputArray iaTempl = templ.GetInputArray())
                CvInvoke.cveGeneralizedHoughSetTemplate(_ptr, iaTempl, ref center);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Set the template to search for, using edges and derivatives that are already computed
        /// </summary>
        /// <param name="edges">The edges of the template, an 8-bit single-channel image</param>
        /// <param name="dx">The x derivative of the template, of type CV_32F</param>
        /// <param name="dy">The y derivative of the template, of type CV_32F</param>
        /// <param name="templCenter">The point of the template whose position is reported. If null, the center of the template is used.</param>
        public void SetTemplate(IInputArray edges, IInputArray dx, IInputArray dy, Point? templCenter = null)
        {
            Point center = templCenter ?? new Point(-1, -1);
            using (InputArray iaEdges = edges.GetInputArray())
            using (InputArray iaDx = dx.GetInputArray())
            using (InputArray iaDy = dy.GetInputArray())
                CvInvoke.cveGeneralizedHoughSetTemplateEdges(_ptr, iaEdges, iaDx, iaDy, ref center);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Find the template in an image. Set the template first.
        /// </summary>
        /// <param name="image">The image to search, 8-bit single-channel</param>
        /// <param name="positions">The objects found, a vector of 4 float values for each object: x, y, scale and rotation angle in degrees. It is empty if nothing is found.</param>
        /// <param name="votes">Optional output votes, a vector of 3 int values for each object: the votes for the position, the scale and the angle.</param>
        public void Detect(IInputArray image, IOutputArray positions, IOutputArray votes = null)
        {
            using (InputArray iaImage = image.GetInputArray())
            using (OutputArray oaPositions = positions.GetOutputArray())
            using (OutputArray oaVotes = votes == null ? OutputArray.GetEmpty() : votes.GetOutputArray())
                CvInvoke.cveGeneralizedHoughDetect(_ptr, iaImage, oaPositions, oaVotes);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Find the template in an image, using edges and derivatives that are already computed. Set the template first.
        /// </summary>
        /// <param name="edges">The edges of the image, an 8-bit single-channel image</param>
        /// <param name="dx">The x derivative of the image, of type CV_32F</param>
        /// <param name="dy">The y derivative of the image, of type CV_32F</param>
        /// <param name="positions">The objects found, a vector of 4 float values for each object: x, y, scale and rotation angle in degrees. It is empty if nothing is found.</param>
        /// <param name="votes">Optional output votes, a vector of 3 int values for each object: the votes for the position, the scale and the angle.</param>
        public void Detect(IInputArray edges, IInputArray dx, IInputArray dy, IOutputArray positions, IOutputArray votes = null)
        {
            using (InputArray iaEdges = edges.GetInputArray())
            using (InputArray iaDx = dx.GetInputArray())
            using (InputArray iaDy = dy.GetInputArray())
            using (OutputArray oaPositions = positions.GetOutputArray())
            using (OutputArray oaVotes = votes == null ? OutputArray.GetEmpty() : votes.GetOutputArray())
                CvInvoke.cveGeneralizedHoughDetectEdges(_ptr, iaEdges, iaDx, iaDy, oaPositions, oaVotes);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Release the unmanaged memory associated with this object
        /// </summary>
        protected override void DisposeObject()
        {
            if (_sharedPtr != IntPtr.Zero)
            {
                CvInvoke.cveGeneralizedHoughRelease(ref _sharedPtr);
                _ptr = IntPtr.Zero;
                _algorithmPtr = IntPtr.Zero;
            }
        }
    }

    /// <summary>
    /// Finds an arbitrary template in a grayscale image using the Generalized Hough Transform.
    /// It detects the position only. The template must have the same size and orientation in the image.
    /// </summary>
    public partial class GeneralizedHoughBallard : GeneralizedHough
    {
        /// <summary>
        /// Create a detector that runs on the CPU
        /// </summary>
        public GeneralizedHoughBallard()
        {
            _ptr = CvInvoke.cveGeneralizedHoughBallardCreate(ref _algorithmPtr, ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Used by derived classes that create the unmanaged object themselves
        /// </summary>
        /// <param name="ptr">Pointer to the unmanaged object</param>
        /// <param name="algorithmPtr">Pointer to the unmanaged Algorithm object</param>
        /// <param name="sharedPtr">Pointer to the shared pointer to the unmanaged object</param>
        protected GeneralizedHoughBallard(IntPtr ptr, IntPtr algorithmPtr, IntPtr sharedPtr)
        {
            _ptr = ptr;
            _algorithmPtr = algorithmPtr;
            _sharedPtr = sharedPtr;
        }
    }

    /// <summary>
    /// Finds an arbitrary template in a grayscale image using the Generalized Hough Transform.
    /// It detects the position, scale and rotation. It is much slower than GeneralizedHoughBallard.
    /// </summary>
    public partial class GeneralizedHoughGuil : GeneralizedHough
    {
        /// <summary>
        /// Create a detector that runs on the CPU
        /// </summary>
        public GeneralizedHoughGuil()
        {
            _ptr = CvInvoke.cveGeneralizedHoughGuilCreate(ref _algorithmPtr, ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Used by derived classes that create the unmanaged object themselves
        /// </summary>
        /// <param name="ptr">Pointer to the unmanaged object</param>
        /// <param name="algorithmPtr">Pointer to the unmanaged Algorithm object</param>
        /// <param name="sharedPtr">Pointer to the shared pointer to the unmanaged object</param>
        protected GeneralizedHoughGuil(IntPtr ptr, IntPtr algorithmPtr, IntPtr sharedPtr)
        {
            _ptr = ptr;
            _algorithmPtr = algorithmPtr;
            _sharedPtr = sharedPtr;
        }
    }

    public static partial class CvInvoke
    {
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveGeneralizedHoughBallardCreate(ref IntPtr algorithm, ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveGeneralizedHoughGuilCreate(ref IntPtr algorithm, ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveGeneralizedHoughRelease(ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveGeneralizedHoughSetTemplate(IntPtr detector, IntPtr templ, ref Point templCenter);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveGeneralizedHoughSetTemplateEdges(IntPtr detector, IntPtr edges, IntPtr dx, IntPtr dy, ref Point templCenter);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveGeneralizedHoughDetect(IntPtr detector, IntPtr image, IntPtr positions, IntPtr votes);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveGeneralizedHoughDetectEdges(IntPtr detector, IntPtr edges, IntPtr dx, IntPtr dy, IntPtr positions, IntPtr votes);
    }
}
