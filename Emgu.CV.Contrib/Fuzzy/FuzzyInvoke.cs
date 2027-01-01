//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;
using Emgu.CV.Structure;
using Emgu.CV.Text;
using Emgu.CV.Util;
using Emgu.Util;
using System.Diagnostics;

namespace Emgu.CV.Fuzzy
{
   /// <summary>
   /// The module brings implementation of the image processing algorithms based on fuzzy mathematics.
   /// </summary>
   public static partial class FuzzyInvoke
   {
      static FuzzyInvoke()
      {
         CvInvoke.Init();
      }

      /// <summary>
      /// Function type
      /// </summary>
      public enum Function
      {
         /// <summary>
         /// Linear
         /// </summary>
         Linear = 1,
         /// <summary>
         /// Sinus. Open CV does not implement it, so functions that get it throw an exception.
         /// </summary>
         Sinus = 2
      }

      /// <summary>
      /// Inpaint algorithm
      /// </summary>
      public enum InpaintAlgorithm
      {
         /// <summary>
         /// One step algorithm. If an unknown area is larger than the radius, a part of it is NaN in the result.
         /// </summary>
         OneStep = 1,
         /// <summary>
         /// Algorithm automaticaly increasing radius of the basic function.
         /// </summary>
         MultiStep = 2,
         /// <summary>
         /// Iterative algorithm running in more steps using partial computations.
         /// </summary>
         Iterative = 3
      }

      /// <summary>
      /// Creates kernel from basic functions.
      /// </summary>
      /// <param name="A">Basic function used in axis x.</param>
      /// <param name="B">Basic function used in axis y.</param>
      /// <param name="kernel">Final 32-b kernel derived from A and B.</param>
      /// <param name="chn">Number of kernel channels.</param>
      public static void CreateKernel(IInputArray A, IInputArray B, IOutputArray kernel, int chn = 1)
      {
         using (InputArray iaA = A.GetInputArray())
         using (InputArray iaB = B.GetInputArray())
         using (OutputArray oaKernel = kernel.GetOutputArray())
         {
            cveFtCreateKernel(iaA, iaB, oaKernel, chn);
         }
         CvInvoke.CheckError();
      }
      [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      internal static extern void cveFtCreateKernel(IntPtr A, IntPtr B, IntPtr kernel, int chn);

      /// <summary>
      /// Creates kernel from general functions.
      /// </summary>
      /// <param name="function">Function type</param>
      /// <param name="radius">Radius of the basic function.</param>
      /// <param name="kernel">Final 32-b kernel.</param>
      /// <param name="chn">Number of kernel channels.</param>
      public static void CreateKernel(Function function, int radius, IOutputArray kernel, int chn = 1)
      {
         using (OutputArray oaKernel = kernel.GetOutputArray())
            cveFtcreateKernelFromFunction(function, radius, oaKernel, chn);
         CvInvoke.CheckError();
      }
      [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      internal static extern void cveFtcreateKernelFromFunction(Function function, int radius, IntPtr kernel, int chn);

      /// <summary>
      /// Image inpainting.
      /// </summary>
      /// <param name="image">Input image.</param>
      /// <param name="mask">Mask used for unwanted area marking, 8-bit with one channel. Pixels with the value 0 are unknown. At least one pixel must be known.</param>
      /// <param name="output">Output 32-bit image.</param>
      /// <param name="radius">Radius of the basic function.</param>
      /// <param name="function">Function type</param>
      /// <param name="algorithm">Algorithm type</param>
      public static void Inpaint(Mat image, Mat mask, Mat output, int radius = 2, Function function = Function.Linear, InpaintAlgorithm algorithm = InpaintAlgorithm.OneStep)
      {
         cveFtInpaint(image, mask, output, radius, function, algorithm);
         CvInvoke.CheckError();
      }
      [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      internal static extern void cveFtInpaint(IntPtr image, IntPtr mask, IntPtr output, int radius, Function function, InpaintAlgorithm algorithm);

      /// <summary>
      /// Image filtering.
      /// </summary>
      /// <param name="image">Input image.</param>
      /// <param name="kernel">Final 32-b kernel.</param>
      /// <param name="output">Output 32-bit image.</param>
      public static void Filter(Mat image, Mat kernel, Mat output)
      {
         cveFtFilter(image, kernel, output);
         CvInvoke.CheckError();
      }
      [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      internal static extern void cveFtFilter(IntPtr image, IntPtr kernel, IntPtr output);

      /// <summary>
      /// Compute the components of an array with the direct F0-transform. The radius of the kernel should be at least 2. Where the kernel only covers ignored pixels, the result is NaN.
      /// </summary>
      /// <param name="matrix">The input array</param>
      /// <param name="kernel">The kernel. Use CreateKernel to create it.</param>
      /// <param name="components">The components, 32-bit floating point</param>
      /// <param name="mask">The optional mask, 8-bit with one channel. Pixels with the value 0 are ignored.</param>
      public static void FT02DComponents(IInputArray matrix, IInputArray kernel, IOutputArray components, IInputArray mask = null)
      {
         using (InputArray iaMatrix = matrix.GetInputArray())
         using (InputArray iaKernel = kernel.GetInputArray())
         using (OutputArray oaComponents = components.GetOutputArray())
         using (InputArray iaMask = mask == null ? InputArray.GetEmpty() : mask.GetInputArray())
            cveFtFT02DComponents(iaMatrix, iaKernel, oaComponents, iaMask);
         CvInvoke.CheckError();
      }
      [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      internal static extern void cveFtFT02DComponents(IntPtr matrix, IntPtr kernel, IntPtr components, IntPtr mask);

      /// <summary>
      /// Compute the inverse F0-transform
      /// </summary>
      /// <param name="components">The components, 32-bit floating point with one channel</param>
      /// <param name="kernel">The kernel, with one channel. Use CreateKernel to create it.</param>
      /// <param name="output">The output array, 32-bit floating point</param>
      /// <param name="width">The width of the output array</param>
      /// <param name="height">The height of the output array</param>
      public static void FT02DInverseFT(IInputArray components, IInputArray kernel, IOutputArray output, int width, int height)
      {
         using (InputArray iaComponents = components.GetInputArray())
         using (InputArray iaKernel = kernel.GetInputArray())
         using (OutputArray oaOutput = output.GetOutputArray())
            cveFtFT02DInverseFT(iaComponents, iaKernel, oaOutput, width, height);
         CvInvoke.CheckError();
      }
      [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      internal static extern void cveFtFT02DInverseFT(IntPtr components, IntPtr kernel, IntPtr output, int width, int height);

      /// <summary>
      /// Compute the F0-transform and its inverse in one step. The radius of the kernel should be at least 2. Where the kernel only covers ignored pixels, the result is NaN.
      /// </summary>
      /// <param name="matrix">The input array</param>
      /// <param name="kernel">The kernel. Use CreateKernel to create it.</param>
      /// <param name="output">The output array, 32-bit floating point</param>
      /// <param name="mask">The optional mask, 8-bit with one channel. Pixels with the value 0 are ignored.</param>
      public static void FT02DProcess(IInputArray matrix, IInputArray kernel, IOutputArray output, IInputArray mask = null)
      {
         using (InputArray iaMatrix = matrix.GetInputArray())
         using (InputArray iaKernel = kernel.GetInputArray())
         using (OutputArray oaOutput = output.GetOutputArray())
         using (InputArray iaMask = mask == null ? InputArray.GetEmpty() : mask.GetInputArray())
            cveFtFT02DProcess(iaMatrix, iaKernel, oaOutput, iaMask);
         CvInvoke.CheckError();
      }
      [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      internal static extern void cveFtFT02DProcess(IntPtr matrix, IntPtr kernel, IntPtr output, IntPtr mask);

      /// <summary>
      /// Compute the F0-transform and its inverse in one step, and get the components that could not be computed because all of their pixels are ignored. Inpaint uses this function.
      /// </summary>
      /// <param name="matrix">The input array</param>
      /// <param name="kernel">The kernel. Use CreateKernel to create it.</param>
      /// <param name="output">The output array, 32-bit floating point</param>
      /// <param name="mask">The mask, 8-bit with one channel. Pixels with the value 0 are ignored.</param>
      /// <param name="maskOutput">The mask for the next iteration. Pixels that are still unknown have the value 0. Can be null.</param>
      /// <param name="firstStop">If true, stop at the first component that cannot be computed. The output arrays are not useful then.</param>
      /// <returns>The number of components that could not be computed. If <paramref name="firstStop"/> is true, -1 if there is one.</returns>
      public static int FT02DIteration(IInputArray matrix, IInputArray kernel, IOutputArray output, IInputArray mask, IOutputArray maskOutput, bool firstStop)
      {
         using (InputArray iaMatrix = matrix.GetInputArray())
         using (InputArray iaKernel = kernel.GetInputArray())
         using (OutputArray oaOutput = output.GetOutputArray())
         using (InputArray iaMask = mask.GetInputArray())
         using (OutputArray oaMaskOutput = maskOutput == null ? OutputArray.GetEmpty() : maskOutput.GetOutputArray())
         {
            int result = cveFtFT02DIteration(iaMatrix, iaKernel, oaOutput, iaMask, oaMaskOutput, firstStop);
            CvInvoke.CheckError();
            return result;
         }
      }
      [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      internal static extern int cveFtFT02DIteration(IntPtr matrix, IntPtr kernel, IntPtr output, IntPtr mask, IntPtr maskOutput, [MarshalAs(CvInvoke.BoolMarshalType)] bool firstStop);

      /// <summary>
      /// Compute the F0-transform and its inverse with the linear function. This is about 10 times faster than FT02DProcess, but less accurate.
      /// </summary>
      /// <param name="matrix">The image, 8-bit with 3 channels</param>
      /// <param name="radius">The radius of the linear function, from 1 to 53</param>
      /// <param name="output">The output image, 8-bit</param>
      public static void FT02DFLProcess(IInputArray matrix, int radius, IOutputArray output)
      {
         using (InputArray iaMatrix = matrix.GetInputArray())
         using (OutputArray oaOutput = output.GetOutputArray())
            cveFtFT02DFLProcess(iaMatrix, radius, oaOutput);
         CvInvoke.CheckError();
      }
      [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      internal static extern void cveFtFT02DFLProcess(IntPtr matrix, int radius, IntPtr output);

      /// <summary>
      /// Compute the F0-transform and its inverse with the linear function. This is about 9 times faster than FT02DProcess, and more accurate than FT02DFLProcess.
      /// </summary>
      /// <param name="matrix">The image, 8-bit with 3 channels</param>
      /// <param name="radius">The radius of the linear function, from 1 to 53</param>
      /// <param name="output">The output image, 32-bit floating point</param>
      public static void FT02DFLProcessFloat(IInputArray matrix, int radius, IOutputArray output)
      {
         using (InputArray iaMatrix = matrix.GetInputArray())
         using (OutputArray oaOutput = output.GetOutputArray())
            cveFtFT02DFLProcessFloat(iaMatrix, radius, oaOutput);
         CvInvoke.CheckError();
      }
      [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      internal static extern void cveFtFT02DFLProcessFloat(IntPtr matrix, int radius, IntPtr output);

      /// <summary>
      /// Compute the components of an array with the direct F1-transform. The radius of the kernel should be at least 2.
      /// </summary>
      /// <param name="matrix">The input array, with one channel</param>
      /// <param name="kernel">The kernel, with one channel. Use CreateKernel to create it.</param>
      /// <param name="components">The components, 32-bit floating point. Each component has the size of the kernel.</param>
      public static void FT12DComponents(IInputArray matrix, IInputArray kernel, IOutputArray components)
      {
         using (InputArray iaMatrix = matrix.GetInputArray())
         using (InputArray iaKernel = kernel.GetInputArray())
         using (OutputArray oaComponents = components.GetOutputArray())
            cveFtFT12DComponents(iaMatrix, iaKernel, oaComponents);
         CvInvoke.CheckError();
      }
      [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      internal static extern void cveFtFT12DComponents(IntPtr matrix, IntPtr kernel, IntPtr components);

      /// <summary>
      /// Compute the components of the F1-transform and their elements. The radius of the kernel should be at least 2. Where the kernel only covers ignored pixels, the result is NaN.
      /// </summary>
      /// <param name="matrix">The input array, with one channel</param>
      /// <param name="kernel">The kernel, with one channel. Use CreateKernel to create it.</param>
      /// <param name="c00">The average value of each component</param>
      /// <param name="c10">The average change of each component from left to right</param>
      /// <param name="c01">The average change of each component from top to bottom</param>
      /// <param name="components">The components, 32-bit floating point. Each component has the size of the kernel.</param>
      /// <param name="mask">The optional mask, 8-bit with one channel. Pixels with the value 0 are ignored.</param>
      public static void FT12DPolynomial(IInputArray matrix, IInputArray kernel, IOutputArray c00, IOutputArray c10, IOutputArray c01, IOutputArray components, IInputArray mask = null)
      {
         using (InputArray iaMatrix = matrix.GetInputArray())
         using (InputArray iaKernel = kernel.GetInputArray())
         using (OutputArray oaC00 = c00.GetOutputArray())
         using (OutputArray oaC10 = c10.GetOutputArray())
         using (OutputArray oaC01 = c01.GetOutputArray())
         using (OutputArray oaComponents = components.GetOutputArray())
         using (InputArray iaMask = mask == null ? InputArray.GetEmpty() : mask.GetInputArray())
            cveFtFT12DPolynomial(iaMatrix, iaKernel, oaC00, oaC10, oaC01, oaComponents, iaMask);
         CvInvoke.CheckError();
      }
      [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      internal static extern void cveFtFT12DPolynomial(IntPtr matrix, IntPtr kernel, IntPtr c00, IntPtr c10, IntPtr c01, IntPtr components, IntPtr mask);

      /// <summary>
      /// Create the vertical matrix that the F1-transform uses to compute the gradient. Each value is the horizontal distance from the center.
      /// </summary>
      /// <param name="radius">The radius of the basic function</param>
      /// <param name="matrix">The vertical matrix, 16-bit signed</param>
      /// <param name="chn">The number of channels</param>
      public static void FT12DCreatePolynomMatrixVertical(int radius, IOutputArray matrix, int chn = 1)
      {
         using (OutputArray oaMatrix = matrix.GetOutputArray())
            cveFtFT12DCreatePolynomMatrixVertical(radius, oaMatrix, chn);
         CvInvoke.CheckError();
      }
      [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      internal static extern void cveFtFT12DCreatePolynomMatrixVertical(int radius, IntPtr matrix, int chn);

      /// <summary>
      /// Create the horizontal matrix that the F1-transform uses to compute the gradient. Each value is the vertical distance from the center.
      /// </summary>
      /// <param name="radius">The radius of the basic function</param>
      /// <param name="matrix">The horizontal matrix, 16-bit signed</param>
      /// <param name="chn">The number of channels</param>
      public static void FT12DCreatePolynomMatrixHorizontal(int radius, IOutputArray matrix, int chn = 1)
      {
         using (OutputArray oaMatrix = matrix.GetOutputArray())
            cveFtFT12DCreatePolynomMatrixHorizontal(radius, oaMatrix, chn);
         CvInvoke.CheckError();
      }
      [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      internal static extern void cveFtFT12DCreatePolynomMatrixHorizontal(int radius, IntPtr matrix, int chn);

      /// <summary>
      /// Compute the F1-transform and its inverse in one step. The radius of the kernel should be at least 2. Where the kernel only covers ignored pixels, the result is NaN.
      /// </summary>
      /// <param name="matrix">The input array</param>
      /// <param name="kernel">The kernel. Use CreateKernel to create it.</param>
      /// <param name="output">The output array, 32-bit floating point</param>
      /// <param name="mask">The optional mask, 8-bit with one channel. Pixels with the value 0 are ignored.</param>
      public static void FT12DProcess(IInputArray matrix, IInputArray kernel, IOutputArray output, IInputArray mask = null)
      {
         using (InputArray iaMatrix = matrix.GetInputArray())
         using (InputArray iaKernel = kernel.GetInputArray())
         using (OutputArray oaOutput = output.GetOutputArray())
         using (InputArray iaMask = mask == null ? InputArray.GetEmpty() : mask.GetInputArray())
            cveFtFT12DProcess(iaMatrix, iaKernel, oaOutput, iaMask);
         CvInvoke.CheckError();
      }
      [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      internal static extern void cveFtFT12DProcess(IntPtr matrix, IntPtr kernel, IntPtr output, IntPtr mask);

      /// <summary>
      /// Compute the inverse F1-transform
      /// </summary>
      /// <param name="components">The components, 32-bit floating point with one channel</param>
      /// <param name="kernel">The kernel that was used to compute the components</param>
      /// <param name="output">The output array, 32-bit floating point</param>
      /// <param name="width">The width of the output array</param>
      /// <param name="height">The height of the output array</param>
      public static void FT12DInverseFT(IInputArray components, IInputArray kernel, IOutputArray output, int width, int height)
      {
         using (InputArray iaComponents = components.GetInputArray())
         using (InputArray iaKernel = kernel.GetInputArray())
         using (OutputArray oaOutput = output.GetOutputArray())
            cveFtFT12DInverseFT(iaComponents, iaKernel, oaOutput, width, height);
         CvInvoke.CheckError();
      }
      [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      internal static extern void cveFtFT12DInverseFT(IntPtr components, IntPtr kernel, IntPtr output, int width, int height);
   }
}
