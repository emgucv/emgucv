//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------

using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;
using Emgu.CV.Structure;

namespace Emgu.CV.Util
{
   public partial class VectorOfKeyPoint : Emgu.CV.Util.UnmanagedVector, IInputArray, IOutputArray, IInputOutputArray
   {
 
      /// <summary>
      /// Remove keypoints within borderPixels of an image edge.
      /// </summary>
      /// <param name="imageSize">Image size</param>
      /// <param name="borderSize">Border size in pixel</param>
      public void FilterByImageBorder(Size imageSize, int borderSize)
      {
         VectorOfKeyPointFilterByImageBorder(Ptr, imageSize, borderSize);
         CvInvoke.CheckError();
      }

      /// <summary>
      /// Remove keypoints of sizes out of range.
      /// </summary>
      /// <param name="minSize">Minimum size</param>
      /// <param name="maxSize">Maximum size</param>
      public void FilterByKeypointSize(float minSize, float maxSize)
      {
         VectorOfKeyPointFilterByKeypointSize(Ptr, minSize, maxSize);
         CvInvoke.CheckError();
      }

      /// <summary>
      /// Remove keypoints from some image by mask for pixels of this image.
      /// </summary>
      /// <param name="mask">The mask</param>
      public void FilterByPixelsMask(Mat mask)
      {
         VectorOfKeyPointFilterByPixelsMask(Ptr, mask);
         CvInvoke.CheckError();
      }

      [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      internal static extern void VectorOfKeyPointFilterByImageBorder(IntPtr keypoints, Size imageSize, int borderSize);

      [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      internal static extern void VectorOfKeyPointFilterByKeypointSize(IntPtr keypoints, float minSize, float maxSize);

      [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      internal static extern void VectorOfKeyPointFilterByPixelsMask(IntPtr keypoints, IntPtr mask);

   }
}
