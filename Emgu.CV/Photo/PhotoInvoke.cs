//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------

﻿using System;
using System.Runtime.InteropServices;
using System.Drawing;
using Emgu.CV.Util;

namespace Emgu.CV
{
   public static partial class CvInvoke
   {
      /// <summary>
      /// Reconstructs the selected image area from the pixel near the area boundary. The function may be used to remove dust and scratches from a scanned photo, or to remove undesirable objects from still images or video.
      /// </summary>
      /// <param name="src">The input 8-bit 1-channel or 3-channel image</param>
      /// <param name="mask">The inpainting mask, 8-bit 1-channel image. Non-zero pixels indicate the area that needs to be inpainted</param>
      /// <param name="dst">The output image of the same format and the same size as input</param>
      /// <param name="flags">The inpainting method</param>
      /// <param name="inpaintRadius">The radius of circular neighborhood of each point inpainted that is considered by the algorithm</param>
      public static void Inpaint(IInputArray src, IInputArray mask, IOutputArray dst, double inpaintRadius, CvEnum.InpaintType flags)
      {
         using (InputArray iaSrc = src.GetInputArray())
         using (InputArray iaMask = mask.GetInputArray())
         using (OutputArray oaDst = dst.GetOutputArray())
            cveInpaint(iaSrc, iaMask, oaDst, inpaintRadius, flags);
         CvInvoke.CheckError();
      }
      [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      private static extern void cveInpaint(IntPtr src, IntPtr mask, IntPtr dst, double inpaintRadius, CvEnum.InpaintType flags);

      /// <summary>
      /// Perform image denoising using Non-local Means Denoising algorithm: 
      /// http://www.ipol.im/pub/algo/bcm_non_local_means_denoising/ 
      /// with several computational optimizations. Noise expected to be a Gaussian white noise.
      /// </summary>
      /// <param name="src">Input 8-bit 1-channel, 2-channel or 3-channel image.</param>
      /// <param name="dst">Output image with the same size and type as src.</param>
      /// <param name="h">Parameter regulating filter strength. Big h value perfectly removes noise but also removes image details, smaller h value preserves details but also preserves some noise.</param>
      /// <param name="templateWindowSize">Size in pixels of the template patch that is used to compute weights. Should be odd.</param>
      /// <param name="searchWindowSize">Size in pixels of the window that is used to compute weighted average for given pixel. Should be odd. Affect performance linearly: greater searchWindowsSize - greater denoising time.</param>
      public static void FastNlMeansDenoising(IInputArray src, IOutputArray dst, float h = 3, int templateWindowSize = 7, int searchWindowSize = 21)
      {
         using (InputArray iaSrc = src.GetInputArray())
         using (OutputArray oaDst = dst.GetOutputArray())
            cveFastNlMeansDenoising(iaSrc, oaDst, h, templateWindowSize, searchWindowSize);
         CvInvoke.CheckError();
      }
      [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      private static extern void cveFastNlMeansDenoising(IntPtr src, IntPtr dst, float h, int templateWindowSize, int searchWindowSize);

      /// <summary>
      /// Perform image denoising using Non-local Means Denoising algorithm (modified for color image): 
      /// http://www.ipol.im/pub/algo/bcm_non_local_means_denoising/ 
      /// with several computational optimizations. Noise expected to be a Gaussian white noise.
      /// The function converts image to CIELAB colorspace and then separately denoise L and AB components with given h parameters using fastNlMeansDenoising function.
      /// </summary>
      /// <param name="src">Input 8-bit 1-channel, 2-channel or 3-channel image.</param>
      /// <param name="dst">Output image with the same size and type as src.</param>
      /// <param name="h">Parameter regulating filter strength. Big h value perfectly removes noise but also removes image details, smaller h value preserves details but also preserves some noise.</param>
      /// <param name="hColor">The same as h but for color components. For most images value equals 10 will be enought to remove colored noise and do not distort colors.</param>
      /// <param name="templateWindowSize">Size in pixels of the template patch that is used to compute weights. Should be odd.</param>
      /// <param name="searchWindowSize">Size in pixels of the window that is used to compute weighted average for given pixel. Should be odd. Affect performance linearly: greater searchWindowsSize - greater denoising time.</param>
      public static void FastNlMeansDenoisingColored(IInputArray src, IOutputArray dst, float h = 3, float hColor = 3, int templateWindowSize = 7, int searchWindowSize = 21)
      {
         using (InputArray iaSrc = src.GetInputArray())
         using (OutputArray oaDst = dst.GetOutputArray())
            cveFastNlMeansDenoisingColored(iaSrc, oaDst, h, hColor, templateWindowSize, searchWindowSize);
         CvInvoke.CheckError();
      }
      [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      private static extern void cveFastNlMeansDenoisingColored(IntPtr src, IntPtr dst, float h, float hColor, int templateWindowSize, int searchWindowSize);

      /// <summary>
      /// Denoise one image of a sequence, such as the frames of a video, using the images around it. This works better than using one image alone.
      /// </summary>
      /// <param name="srcImgs">Input 8-bit images with 1 to 4 channels, all with the same size and type (e.g. VectorOfMat)</param>
      /// <param name="dst">Output image with the same size and type as the input images</param>
      /// <param name="imgToDenoiseIndex">The index of the image to denoise</param>
      /// <param name="temporalWindowSize">The number of images to use. Should be odd. Half of them come before the image to denoise, and half of them after it, so all of these must exist.</param>
      /// <param name="h">Filter strength. A big value removes noise but also image details, a smaller value preserves details but also some noise.</param>
      /// <param name="templateWindowSize">Size in pixels of the template patch that is used to compute weights. Should be odd.</param>
      /// <param name="searchWindowSize">Size in pixels of the window that is used to compute weighted average for given pixel. Should be odd. Larger values take longer.</param>
      public static void FastNlMeansDenoisingMulti(
         IInputArrayOfArrays srcImgs,
         IOutputArray dst,
         int imgToDenoiseIndex,
         int temporalWindowSize,
         float h = 3,
         int templateWindowSize = 7,
         int searchWindowSize = 21)
      {
         FastNlMeansDenoisingMulti(srcImgs, dst, imgToDenoiseIndex, temporalWindowSize, new float[] { h }, templateWindowSize, searchWindowSize);
      }

      /// <summary>
      /// Denoise one image of a sequence, such as the frames of a video, using the images around it. This works better than using one image alone.
      /// </summary>
      /// <param name="srcImgs">Input 8-bit or 16-bit images with 1 to 4 channels, all with the same size and type (e.g. VectorOfMat). 16-bit images need the L1 norm.</param>
      /// <param name="dst">Output image with the same size and type as the input images</param>
      /// <param name="imgToDenoiseIndex">The index of the image to denoise</param>
      /// <param name="temporalWindowSize">The number of images to use. Should be odd. Half of them come before the image to denoise, and half of them after it, so all of these must exist.</param>
      /// <param name="h">Filter strength, either one value for all channels or one for each channel. A big value removes noise but also image details, a smaller value preserves details but also some noise.</param>
      /// <param name="templateWindowSize">Size in pixels of the template patch that is used to compute weights. Should be odd.</param>
      /// <param name="searchWindowSize">Size in pixels of the window that is used to compute weighted average for given pixel. Should be odd. Larger values take longer.</param>
      /// <param name="normType">The norm used to calculate the weights, L1 or L2</param>
      public static void FastNlMeansDenoisingMulti(
         IInputArrayOfArrays srcImgs,
         IOutputArray dst,
         int imgToDenoiseIndex,
         int temporalWindowSize,
         float[] h,
         int templateWindowSize = 7,
         int searchWindowSize = 21,
         CvEnum.NormType normType = CvEnum.NormType.L2)
      {
         using (InputArray iaSrcImgs = srcImgs.GetInputArray())
         using (OutputArray oaDst = dst.GetOutputArray())
         using (VectorOfFloat vh = new VectorOfFloat(h))
            cveFastNlMeansDenoisingMulti(iaSrcImgs, oaDst, imgToDenoiseIndex, temporalWindowSize, vh, templateWindowSize, searchWindowSize, normType);
         CvInvoke.CheckError();
      }

      [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      private static extern void cveFastNlMeansDenoisingMulti(
         IntPtr srcImgs,
         IntPtr dst,
         int imgToDenoiseIndex,
         int temporalWindowSize,
         IntPtr h,
         int templateWindowSize,
         int searchWindowSize,
         CvEnum.NormType normType);

      /// <summary>
      /// Denoise one color image of a sequence, such as the frames of a video, using the images around it.
      /// The images are converted to the CIELAB color space, and the brightness and the colors are denoised separately.
      /// </summary>
      /// <param name="srcImgs">Input 8-bit images with 3 channels, all with the same size (e.g. VectorOfMat)</param>
      /// <param name="dst">Output image with the same size and type as the input images</param>
      /// <param name="imgToDenoiseIndex">The index of the image to denoise</param>
      /// <param name="temporalWindowSize">The number of images to use. Should be odd. Half of them come before the image to denoise, and half of them after it, so all of these must exist.</param>
      /// <param name="h">Filter strength for the brightness. A big value removes noise but also image details, a smaller value preserves details but also some noise.</param>
      /// <param name="hColor">The same as h but for the colors</param>
      /// <param name="templateWindowSize">Size in pixels of the template patch that is used to compute weights. Should be odd.</param>
      /// <param name="searchWindowSize">Size in pixels of the window that is used to compute weighted average for given pixel. Should be odd. Larger values take longer.</param>
      public static void FastNlMeansDenoisingColoredMulti(
         IInputArrayOfArrays srcImgs,
         IOutputArray dst,
         int imgToDenoiseIndex,
         int temporalWindowSize,
         float h = 3,
         float hColor = 3,
         int templateWindowSize = 7,
         int searchWindowSize = 21)
      {
         using (InputArray iaSrcImgs = srcImgs.GetInputArray())
         using (OutputArray oaDst = dst.GetOutputArray())
            cveFastNlMeansDenoisingColoredMulti(iaSrcImgs, oaDst, imgToDenoiseIndex, temporalWindowSize, h, hColor, templateWindowSize, searchWindowSize);
         CvInvoke.CheckError();
      }

      [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      private static extern void cveFastNlMeansDenoisingColoredMulti(
         IntPtr srcImgs,
         IntPtr dst,
         int imgToDenoiseIndex,
         int temporalWindowSize,
         float h,
         float hColor,
         int templateWindowSize,
         int searchWindowSize);

      /// <summary>
      /// Load the calibration data for CorrectChromaticAberration. Create the file with OpenCV's script apps/chromatic-aberration-calibration/chromatic_calibration.py.
      /// </summary>
      /// <param name="node">The node with the calibration data, usually the root of the FileStorage</param>
      /// <param name="coefficients">Output coefficients, a matrix of type CV_32F with 4 rows</param>
      /// <param name="calibSize">The size of the images that the calibration is for</param>
      /// <param name="degree">The degree of the polynomial</param>
      public static void LoadChromaticAberrationParams(FileNode node, IOutputArray coefficients, out Size calibSize, out int degree)
      {
         calibSize = new Size();
         degree = 0;
         using (OutputArray oaCoefficients = coefficients.GetOutputArray())
            cveLoadChromaticAberrationParams(node, oaCoefficients, ref calibSize, ref degree);
         CvInvoke.CheckError();
      }

      [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      private static extern void cveLoadChromaticAberrationParams(IntPtr node, IntPtr coefficients, ref Size calibSize, ref int degree);

      /// <summary>
      /// Correct the lateral chromatic aberration of a lens: the color fringes around objects, mostly near the edges of an image.
      /// The red and blue channels are moved to match the green one.
      /// </summary>
      /// <param name="inputImage">A BGR image, or a raw Bayer image with 1 channel</param>
      /// <param name="coefficients">The coefficients from LoadChromaticAberrationParams</param>
      /// <param name="outputImage">The corrected BGR image</param>
      /// <param name="calibSize">The size of the images that the calibration is for. The input image must have this size.</param>
      /// <param name="degree">The degree of the polynomial</param>
      /// <param name="bayerPattern">How to convert a raw Bayer image to BGR, e.g. BayerBg2Bgr. Ignored for BGR images.</param>
      public static void CorrectChromaticAberration(
         IInputArray inputImage,
         IInputArray coefficients,
         IOutputArray outputImage,
         Size calibSize,
         int degree,
         CvEnum.ColorConversion? bayerPattern = null)
      {
         using (InputArray iaInputImage = inputImage.GetInputArray())
         using (InputArray iaCoefficients = coefficients.GetInputArray())
         using (OutputArray oaOutputImage = outputImage.GetOutputArray())
            cveCorrectChromaticAberration(
               iaInputImage, iaCoefficients, oaOutputImage, ref calibSize, degree, bayerPattern.HasValue ? (int)bayerPattern.Value : -1);
         CvInvoke.CheckError();
      }

      [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      private static extern void cveCorrectChromaticAberration(
         IntPtr inputImage,
         IntPtr coefficients,
         IntPtr outputImage,
         ref Size calibSize,
         int degree,
         int bayerPattern);

      /// <summary>
      /// Filtering is the fundamental operation in image and video processing. Edge-preserving smoothing filters are used in many different applications.
      /// </summary>
      /// <param name="src">Input 8-bit 3-channel image</param>
      /// <param name="dst">Output 8-bit 3-channel image</param>
      /// <param name="flags">Edge preserving filters</param>
      /// <param name="sigmaS">Range between 0 to 200</param>
      /// <param name="sigmaR">Range between 0 to 1</param>
      public static void EdgePreservingFilter(
         IInputArray src, IOutputArray dst,
         CvEnum.EdgePreservingFilterFlag flags = CvEnum.EdgePreservingFilterFlag.RecursFilter,
         float sigmaS = 60.0f,
         float sigmaR = 0.4f)
      {
         using (InputArray iaSrc = src.GetInputArray())
         using (OutputArray oaDst = dst.GetOutputArray())
            cveEdgePreservingFilter(iaSrc, oaDst, flags, sigmaS, sigmaR);
         CvInvoke.CheckError();
      }
      [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      private static extern void cveEdgePreservingFilter(IntPtr src, IntPtr dst, CvEnum.EdgePreservingFilterFlag flags, float sigmaS, float sigmaR);

      /// <summary>
      /// This filter enhances the details of a particular image.
      /// </summary>
      /// <param name="src">Input 8-bit 3-channel image</param>
      /// <param name="dst">Output image with the same size and type as src</param>
      /// <param name="sigmaS">Range between 0 to 200</param>
      /// <param name="sigmaR">Range between 0 to 1</param>
      public static void DetailEnhance(IInputArray src, IOutputArray dst, float sigmaS = 10.0f, float sigmaR = 0.15f)
      {
         using (InputArray iaSrc = src.GetInputArray())
         using (OutputArray oaDst = dst.GetOutputArray())
            cveDetailEnhance(iaSrc, oaDst, sigmaS, sigmaR);
         CvInvoke.CheckError();
      }
      [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      private static extern void cveDetailEnhance(IntPtr src, IntPtr dst, float sigmaS, float sigmaR);

      /// <summary>
      /// Pencil-like non-photorealistic line drawing
      /// </summary>
      /// <param name="src">Input 8-bit 3-channel image</param>
      /// <param name="dst1">Output 8-bit 1-channel image</param>
      /// <param name="dst2">Output image with the same size and type as src</param>
      /// <param name="sigmaS">Range between 0 to 200</param>
      /// <param name="sigmaR">Range between 0 to 1</param>
      /// <param name="shadeFactor">Range between 0 to 0.1</param>
      public static void PencilSketch(IInputArray src, IOutputArray dst1, IOutputArray dst2, float sigmaS = 60.0f, float sigmaR = 0.07f, float shadeFactor = 0.02f)
      {
         using (InputArray iaSrc = src.GetInputArray())
         using (OutputArray oaDst1 = dst1.GetOutputArray())
         using (OutputArray oaDst2 = dst2.GetOutputArray())
            cvePencilSketch(iaSrc, oaDst1, oaDst2, sigmaS, sigmaR, shadeFactor);
         CvInvoke.CheckError();
      }
      [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      private static extern void cvePencilSketch(IntPtr src, IntPtr dst1, IntPtr dst2, float sigmaS, float sigmaR, float shadeFactor);

      /// <summary>
      /// Stylization aims to produce digital imagery with a wide variety of effects not focused on photorealism. Edge-aware filters are ideal for stylization, as they can abstract regions of low contrast while preserving, or enhancing, high-contrast features.
      /// </summary>
      /// <param name="src">Input 8-bit 3-channel image.</param>
      /// <param name="dst">Output image with the same size and type as src.</param>
      /// <param name="sigmaS">Range between 0 to 200.</param>
      /// <param name="sigmaR"> Range between 0 to 1.</param>
      public static void Stylization(IInputArray src, IOutputArray dst, float sigmaS = 60, float sigmaR = 0.45f)
      {
         using (InputArray iaSrc = src.GetInputArray())
         using (OutputArray oaDst = dst.GetOutputArray())
            cveStylization(iaSrc, oaDst, sigmaS, sigmaR);
         CvInvoke.CheckError();
      }
      [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      private static extern void cveStylization(IntPtr src, IntPtr dst, float sigmaS, float sigmaR);

      /// <summary>
      /// Given an original color image, two differently colored versions of this image can be mixed seamlessly.
      /// </summary>
      /// <param name="src">Input 8-bit 3-channel image.</param>
      /// <param name="mask">Input 8-bit 1 or 3-channel image.</param>
      /// <param name="dst">Output image with the same size and type as src .</param>
      /// <param name="redMul">R-channel multiply factor. Multiplication factor is between .5 to 2.5.</param>
      /// <param name="greenMul">G-channel multiply factor. Multiplication factor is between .5 to 2.5.</param>
      /// <param name="blueMul">B-channel multiply factor. Multiplication factor is between .5 to 2.5.</param>
      public static void ColorChange(IInputArray src, IInputArray mask, IOutputArray dst, float redMul = 1.0f, float greenMul = 1.0f, float blueMul = 1.0f)
      {
         using (InputArray iaSrc = src.GetInputArray())
         using (OutputArray oaDst = dst.GetOutputArray())
         using (InputArray iaMask = mask == null ? InputArray.GetEmpty() : mask.GetInputArray())
            cveColorChange(iaSrc, iaMask, oaDst, redMul, greenMul, blueMul);
         CvInvoke.CheckError();
      }
      [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      private static extern void cveColorChange(IntPtr src, IntPtr mask, IntPtr dst, float redMul, float greenMul, float blueMul);

      /// <summary>
      /// Applying an appropriate non-linear transformation to the gradient field inside the selection and then integrating back with a Poisson solver, modifies locally the apparent illumination of an image.
      /// </summary>
      /// <param name="src">Input 8-bit 3-channel image.</param>
      /// <param name="mask">Input 8-bit 1 or 3-channel image.</param>
      /// <param name="dst">Output image with the same size and type as src.</param>
      /// <param name="alpha">Value ranges between 0-2.</param>
      /// <param name="beta">Value ranges between 0-2.</param>
      public static void IlluminationChange(IInputArray src, IInputArray mask, IOutputArray dst, float alpha = 0.2f, float beta = 0.4f)
      {
         using (InputArray iaSrc = src.GetInputArray())
         using (OutputArray oaDst = dst.GetOutputArray())
         using (InputArray iaMask = mask == null ? InputArray.GetEmpty() : mask.GetInputArray())
            cveIlluminationChange(iaSrc, iaMask, oaDst, alpha, beta);
         CvInvoke.CheckError();
      }
      [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      private static extern void cveIlluminationChange(IntPtr src, IntPtr mask, IntPtr dst, float alpha, float beta);

      /// <summary>
      /// By retaining only the gradients at edge locations, before integrating with the Poisson solver, one washes out the texture of the selected region, giving its contents a flat aspect. Here Canny Edge Detector is used.
      /// </summary>
      /// <param name="src">Input 8-bit 3-channel image.</param>
      /// <param name="mask">Input 8-bit 1 or 3-channel image.</param>
      /// <param name="dst">Output image with the same size and type as src.</param>
      /// <param name="lowThreshold">Range from 0 to 100.</param>
      /// <param name="highThreshold">Value &gt; 100</param>
      /// <param name="kernelSize">The size of the Sobel kernel to be used.</param>
      public static void TextureFlattening(IInputArray src, IInputArray mask, IOutputArray dst, float lowThreshold = 30, float highThreshold = 45, int kernelSize = 3)
      {
         using (InputArray iaSrc = src.GetInputArray())
         using (OutputArray oaDst = dst.GetOutputArray())
         using (InputArray iaMask = mask == null ? InputArray.GetEmpty() : mask.GetInputArray())
            cveTextureFlattening(iaSrc, iaMask, oaDst, lowThreshold, highThreshold, kernelSize);
         CvInvoke.CheckError();
      }
      [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      private static extern void cveTextureFlattening(IntPtr src, IntPtr mask, IntPtr dst, float lowThreshold, float highThreshold, int kernelSize);

      /// <summary>
      /// Transforms a color image to a grayscale image. It is a basic tool in digital printing, stylized black-and-white photograph rendering, and in many single channel image processing applications 
      /// </summary>
      /// <param name="src">Input 8-bit 3-channel image.</param>
      /// <param name="grayscale">Output 8-bit 1-channel image.</param>
      /// <param name="colorBoost">Output 8-bit 3-channel image.</param>
      public static void Decolor(IInputArray src, IOutputArray grayscale, IOutputArray colorBoost)
      {
         using (InputArray iaSrc = src.GetInputArray())
         using (OutputArray oaGrayscale = grayscale.GetOutputArray())
         using (OutputArray oaColorBoost = colorBoost.GetOutputArray())
         {
            cveDecolor(iaSrc, oaGrayscale, oaColorBoost);
         }
         CvInvoke.CheckError();
      }
      [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      private static extern void cveDecolor(IntPtr src, IntPtr grayscale, IntPtr colorBoost);

      /// <summary>
      /// Image editing tasks concern either global changes (color/intensity corrections, filters, deformations) or local changes concerned to a selection. Here we are interested in achieving local changes, ones that are restricted to a region manually selected (ROI), in a seamless and effortless manner. The extent of the changes ranges from slight distortions to complete replacement by novel content 
      /// </summary>
      /// <param name="src">Input 8-bit 3-channel image.</param>
      /// <param name="dst">Input 8-bit 3-channel image.</param>
      /// <param name="mask">Input 8-bit 1 or 3-channel image.</param>
      /// <param name="p">Point in dst image where object is placed.</param>
      /// <param name="blend">Output image with the same size and type as dst.</param>
      /// <param name="flags">Cloning method</param>
      public static void SeamlessClone(IInputArray src, IInputArray dst, IInputArray mask, Point p, IOutputArray blend,
         CvEnum.CloningMethod flags)
      {
         using (InputArray iaSrc = src.GetInputArray())
         using (InputArray iaDst = dst.GetInputArray())
         using (InputArray iaMask = mask.GetInputArray())
         using (OutputArray oaBlend = blend.GetOutputArray())
         {
            cveSeamlessClone(iaSrc, iaDst, iaMask, ref p, oaBlend, flags);
         }
         CvInvoke.CheckError();
      }
      [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      private static extern void cveSeamlessClone(IntPtr src, IntPtr dst, IntPtr mask, ref Point p, IntPtr blend, CvEnum.CloningMethod flags);

      /// <summary>
      /// Primal-dual algorithm is an algorithm for solving special types of variational problems (that is, finding a function to minimize some functional).
      /// As the image denoising, in particular, may be seen as the variational problem, primal-dual algorithm then can be used to perform 
      /// denoising and this is exactly what is implemented.
      /// </summary>
      /// <param name="observations">This array should contain one or more noised versions of the image that is to be restored.</param>
      /// <param name="result">Here the denoised image will be stored. There is no need to do pre-allocation of storage space, as it will be automatically allocated, if necessary.</param>
      /// <param name="lambda">Corresponds to  in the formulas above. As it is enlarged, the smooth (blurred) images are treated more favorably than detailed (but maybe more noised) ones. Roughly speaking, as it becomes smaller, the result will be more blur but more sever outliers will be removed.</param>
      /// <param name="niters">Number of iterations that the algorithm will run. Of course, as more iterations as better, but it is hard to quantitatively refine this statement, so just use the default and increase it if the results are poor.</param>
      public static void DenoiseTVL1(Mat[] observations, Mat result, double lambda, int niters)
      {
          using (Util.VectorOfMat vm = new Util.VectorOfMat(observations))
          {
              cveDenoiseTVL1(vm, result, lambda, niters);
          }
          CvInvoke.CheckError();
      }
      [DllImport(ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
      private static extern void cveDenoiseTVL1(IntPtr observations, IntPtr result, double lambda, int niters);
    }
}
