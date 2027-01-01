//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using Emgu.Util;
using System.Diagnostics;
using System.Drawing;
using Emgu.CV.CvEnum;

namespace Emgu.CV.Dnn
{
    /// <summary>
    /// Specifies the type of deep neural network (DNN) engine to be used for processing.
    /// </summary>
    public enum EngineType
    {
        /// <summary>
        /// Automatically select the engine. Currently resolves to <see cref="OpenCV"/>.
        /// </summary>
        Auto = 0,
        /// <summary>
        /// Use OpenCV's built-in DNN engine. It runs on the CPU, and since OpenCV 5.1 it also supports
        /// <see cref="Backend.Cuda"/> in a build with CUDA and cuDNN. The CUDA path is all or nothing: a model runs on the GPU only if
        /// every operation in it has a CUDA implementation, otherwise the whole model silently runs on the CPU.
        /// </summary>
        OpenCV = 1,
        /// <summary>
        /// Use the ONNX Runtime wrapper (ONNX only, requires build with WITH_ONNXRUNTIME=ON).
        /// </summary>
        Ort = 2
    };

    /// <summary>
    /// Entry points to the Open CV Dnn module
    /// </summary>
    public static partial class DnnInvoke
    {
        static DnnInvoke()
        {
            CvInvoke.Init();
        }

        /// <summary>
        /// Creates 4-dimensional blob from image. Optionally resizes and crops image from center, subtract mean values, scales values by scalefactor, swap Blue and Red channels.
        /// </summary>
        /// <param name="image">Input image (with 1- or 3-channels).</param>
        /// <param name="scaleFactor">Multiplier for image values.</param>
        /// <param name="size">Spatial size for output image</param>
        /// <param name="mean">Scalar with mean values which are subtracted from channels. Values are intended to be in (mean-R, mean-G, mean-B) order if image has BGR ordering and swapRB is true.</param>
        /// <param name="swapRB">Flag which indicates that swap first and last channels in 3-channel image is necessary.</param>
        /// <param name="crop">Flag which indicates whether image will be cropped after resize or not</param>
        /// <param name="ddepth">Depth of output blob. Choose CV_32F or CV_8U.</param>
        /// <param name="interpolation">The resize interpolation mode (OpenCV 5.1). Use Inter.LinearExact for a bit-exact resize.</param>
        /// <returns>4-dimensional Mat with NCHW dimensions order.</returns>
        public static Mat BlobFromImage(
            IInputArray image, 
            double scaleFactor = 1.0, 
            Size size = new Size(), 
            MCvScalar mean = new MCvScalar(), 
            bool swapRB = false, 
            bool crop = false,
            CvEnum.DepthType ddepth = CvEnum.DepthType.Cv32F,
            CvEnum.Inter interpolation = CvEnum.Inter.Linear)
        {
            Mat blob = new Mat();
            BlobFromImage(image, blob, scaleFactor, size, mean, swapRB, crop, ddepth, interpolation);
            return blob;
        }

        /// <summary>
        /// Creates 4-dimensional blob from image. Optionally resizes and crops image from center, subtract mean values, scales values by scalefactor, swap Blue and Red channels.
        /// </summary>
        /// <param name="image">Input image (with 1- or 3-channels).</param>
        /// <param name="blob">4-dimensional output array with NCHW dimensions order.</param>
        /// <param name="scaleFactor">Multiplier for image values.</param>
        /// <param name="size">Spatial size for output image</param>
        /// <param name="mean">Scalar with mean values which are subtracted from channels. Values are intended to be in (mean-R, mean-G, mean-B) order if image has BGR ordering and swapRB is true.</param>
        /// <param name="swapRB">Flag which indicates that swap first and last channels in 3-channel image is necessary.</param>
        /// <param name="crop">Flag which indicates whether image will be cropped after resize or not</param>
        /// <param name="ddepth">Depth of output blob. Choose CV_32F or CV_8U.</param>
        /// <param name="interpolation">The resize interpolation mode (OpenCV 5.1). Use Inter.LinearExact for a bit-exact resize.</param>
        public static void BlobFromImage(
            IInputArray image, 
            IOutputArray blob, 
            double scaleFactor = 1.0, 
            Size size = new Size(), 
            MCvScalar mean = new MCvScalar(), 
            bool swapRB = false, 
            bool crop = false,
            CvEnum.DepthType ddepth = CvEnum.DepthType.Cv32F,
            CvEnum.Inter interpolation = CvEnum.Inter.Linear)
        {
            using (InputArray iaImage = image.GetInputArray())
            using (OutputArray oaBlob = blob.GetOutputArray())
                cveDnnBlobFromImage(iaImage, oaBlob, scaleFactor, ref size, ref mean, swapRB, crop, ddepth, (int)interpolation);
            CvInvoke.CheckError();
        }

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveDnnBlobFromImage(
            IntPtr image,
            IntPtr blob,
            double scaleFactor,
            ref Size size,
            ref MCvScalar mean,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool swapRB,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool crop,
            CvEnum.DepthType ddepth,
            int interpolation);

        /// <summary>
        /// Creates 4-dimensional blob from series of images. Optionally resizes and crops images from center, subtract mean values, scales values by scalefactor, swap Blue and Red channels.
        /// </summary>
        /// <param name="images">Input images (all with 1- or 3-channels).</param>
        /// <param name="scaleFactor">Multiplier for images values.</param>
        /// <param name="size">Spatial size for output image</param>
        /// <param name="mean">Scalar with mean values which are subtracted from channels. Values are intended to be in (mean-R, mean-G, mean-B) order if image has BGR ordering and swapRB is true.</param>
        /// <param name="swapRB">Flag which indicates that swap first and last channels in 3-channel image is necessary.</param>
        /// <param name="crop">Flag which indicates whether image will be cropped after resize or not</param>
        /// <param name="ddepth">Depth of output blob. Choose CV_32F or CV_8U.</param>
        /// <param name="interpolation">The resize interpolation mode (OpenCV 5.1). Use Inter.LinearExact for a bit-exact resize.</param>
        /// <returns>Input image is resized so one side after resize is equal to corresponding dimension in size and another one is equal or larger. Then, crop from the center is performed.</returns>
        public static Mat BlobFromImages(
            Mat[] images, 
            double scaleFactor = 1.0, 
            Size size = new Size(), 
            MCvScalar mean = new MCvScalar(), 
            bool swapRB = false, 
            bool crop = false,
            CvEnum.DepthType ddepth = CvEnum.DepthType.Cv32F,
            CvEnum.Inter interpolation = CvEnum.Inter.Linear)
        {
            Mat blob = new Mat();
            using (VectorOfMat vm = new VectorOfMat(images))
            {
                BlobFromImages(vm, blob, scaleFactor, size, mean, swapRB, crop, ddepth, interpolation);
            }
            return blob;
        }

        /// <summary>
        /// Creates 4-dimensional blob from series of images. Optionally resizes and crops images from center, subtract mean values, scales values by scale factor, swap Blue and Red channels.
        /// </summary>
        /// <param name="images">input images (all with 1-, 3- or 4-channels).</param>
        /// <param name="blob">4-dimensional OutputArray with NCHW dimensions order.</param>
        /// <param name="scaleFactor">multiplier for images values.</param>
        /// <param name="size">spatial size for output image</param>
        /// <param name="mean">scalar with mean values which are subtracted from channels. Values are intended to be in (mean-R, mean-G, mean-B) order if image has BGR ordering and swapRB is true.</param>
        /// <param name="swapRB">flag which indicates that swap first and last channels in 3-channel image is necessary.</param>
        /// <param name="crop">	flag which indicates whether image will be cropped after resize or not</param>
        /// <param name="ddepth">Depth of output blob. Choose CV_32F or CV_8U.</param>
        /// <param name="interpolation">The resize interpolation mode (OpenCV 5.1). Use Inter.LinearExact for a bit-exact resize.</param>
        public static void BlobFromImages(
            IInputArrayOfArrays images, 
            IOutputArray blob, 
            double scaleFactor = 1.0, 
            Size size = new Size(), 
            MCvScalar mean = new MCvScalar(), 
            bool swapRB = false, 
            bool crop = false,
            CvEnum.DepthType ddepth = CvEnum.DepthType.Cv32F,
            CvEnum.Inter interpolation = CvEnum.Inter.Linear)
        {
            using (InputArray iaImages = images.GetInputArray())
            using (OutputArray oaBlob = blob.GetOutputArray())
            {
                cveDnnBlobFromImages(iaImages, oaBlob, scaleFactor, ref size, ref mean, swapRB, crop, ddepth, (int)interpolation);
            }
            CvInvoke.CheckError();
        }

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveDnnBlobFromImages(
            IntPtr images,
            IntPtr blob,
            double scalefactor,
            ref Size size,
            ref MCvScalar mean,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool swapRB,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool crop,
            CvEnum.DepthType ddepth,
            int interpolation);

        /// <summary>
        /// Creates a 4-dimensional blob from an image, with options such as a letterbox resize or a scale factor for each channel.
        /// </summary>
        /// <param name="image">The image, with 1, 3 or 4 channels</param>
        /// <param name="blob">The output blob</param>
        /// <param name="param">How to convert the image. The defaults are used if it is null.</param>
        public static void BlobFromImageWithParams(IInputArray image, IOutputArray blob, Image2BlobParams param = null)
        {
            param = param ?? new Image2BlobParams();
            MCvScalar scaleFactor = param.ScaleFactor;
            Size size = param.Size;
            MCvScalar mean = param.Mean;
            MCvScalar borderValue = param.BorderValue;
            using (InputArray iaImage = image.GetInputArray())
            using (OutputArray oaBlob = blob.GetOutputArray())
                cveDnnBlobFromImageWithParams(
                    iaImage,
                    oaBlob,
                    ref scaleFactor,
                    ref size,
                    ref mean,
                    param.SwapRB,
                    (int)param.Ddepth,
                    (int)param.DataLayout,
                    (int)param.PaddingMode,
                    ref borderValue,
                    (int)param.Interpolation);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Creates a 4-dimensional blob from an image, with options such as a letterbox resize or a scale factor for each channel.
        /// </summary>
        /// <param name="image">The image, with 1, 3 or 4 channels</param>
        /// <param name="param">How to convert the image. The defaults are used if it is null.</param>
        /// <returns>The blob</returns>
        public static Mat BlobFromImageWithParams(IInputArray image, Image2BlobParams param = null)
        {
            Mat blob = new Mat();
            BlobFromImageWithParams(image, blob, param);
            return blob;
        }

        /// <summary>
        /// Creates a 4-dimensional blob from images, with options such as a letterbox resize or a scale factor for each channel.
        /// </summary>
        /// <param name="images">The images, all with the same depth and number of channels (1, 3 or 4)</param>
        /// <param name="blob">The output blob</param>
        /// <param name="param">How to convert the image. The defaults are used if it is null.</param>
        public static void BlobFromImagesWithParams(IInputArrayOfArrays images, IOutputArray blob, Image2BlobParams param = null)
        {
            param = param ?? new Image2BlobParams();
            MCvScalar scaleFactor = param.ScaleFactor;
            Size size = param.Size;
            MCvScalar mean = param.Mean;
            MCvScalar borderValue = param.BorderValue;
            using (InputArray iaImage = images.GetInputArray())
            using (OutputArray oaBlob = blob.GetOutputArray())
                cveDnnBlobFromImagesWithParams(
                    iaImage,
                    oaBlob,
                    ref scaleFactor,
                    ref size,
                    ref mean,
                    param.SwapRB,
                    (int)param.Ddepth,
                    (int)param.DataLayout,
                    (int)param.PaddingMode,
                    ref borderValue,
                    (int)param.Interpolation);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Creates a 4-dimensional blob from images, with options such as a letterbox resize or a scale factor for each channel.
        /// </summary>
        /// <param name="images">The images, all with the same depth and number of channels (1, 3 or 4)</param>
        /// <param name="param">How to convert the image. The defaults are used if it is null.</param>
        /// <returns>The blob</returns>
        public static Mat BlobFromImagesWithParams(Mat[] images, Image2BlobParams param = null)
        {
            Mat blob = new Mat();
            using (VectorOfMat vm = new VectorOfMat(images))
                BlobFromImagesWithParams(vm, blob, param);
            return blob;
        }

        /// <summary>
        /// Performs non maximum suppression for each class separately.
        /// </summary>
        /// <param name="bboxes">A set of bounding boxes to apply NMS.</param>
        /// <param name="scores">A set of corresponding confidences.</param>
        /// <param name="classIds">A set of corresponding class ids. Boxes of different classes never suppress each other.</param>
        /// <param name="scoreThreshold">A threshold used to filter boxes by score.</param>
        /// <param name="nmsThreshold">A threshold used in non maximum suppression.</param>
        /// <param name="eta">A coefficient in adaptive threshold</param>
        /// <param name="topK">If &gt;0, keep at most top_k picked indices.</param>
        /// <returns>The indices of the boxes to keep after NMS</returns>
        public static int[] NMSBoxesBatched(
            Rectangle[] bboxes,
            float[] scores,
            int[] classIds,
            float scoreThreshold,
            float nmsThreshold,
            float eta = 1.0f,
            int topK = 0)
        {
            using (VectorOfRect vBoxes = new VectorOfRect(bboxes))
            using (VectorOfFloat vScores = new VectorOfFloat(scores))
            using (VectorOfInt vClassIds = new VectorOfInt(classIds))
            using (VectorOfInt indices = new VectorOfInt())
            {
                NMSBoxesBatched(vBoxes, vScores, vClassIds, scoreThreshold, nmsThreshold, indices, eta, topK);
                return indices.ToArray();
            }
        }

        /// <summary>
        /// Performs non maximum suppression for each class separately.
        /// </summary>
        /// <param name="bboxes">A set of bounding boxes to apply NMS.</param>
        /// <param name="scores">A set of corresponding confidences.</param>
        /// <param name="classIds">A set of corresponding class ids. Boxes of different classes never suppress each other.</param>
        /// <param name="scoreThreshold">A threshold used to filter boxes by score.</param>
        /// <param name="nmsThreshold">A threshold used in non maximum suppression.</param>
        /// <param name="indices">The kept indices of bboxes after NMS.</param>
        /// <param name="eta">A coefficient in adaptive threshold</param>
        /// <param name="topK">If &gt;0, keep at most top_k picked indices.</param>
        public static void NMSBoxesBatched(
            VectorOfRect bboxes,
            VectorOfFloat scores,
            VectorOfInt classIds,
            float scoreThreshold,
            float nmsThreshold,
            VectorOfInt indices,
            float eta = 1.0f,
            int topK = 0)
        {
            cveDnnNMSBoxesBatched(bboxes, scores, classIds, scoreThreshold, nmsThreshold, indices, eta, topK);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Parse a 4D blob and output the images it contains as 2D arrays through a simpler data structure (std::vector&lt;cv::Mat&gt;).
        /// </summary>
        /// <param name="blob">4 dimensional array (images, channels, height, width) in floating point precision (CV_32F) from which you would like to extract the images.</param>
        /// <param name="images">Array of 2D Mat containing the images extracted from the blob in floating point precision (CV_32F). They are non normalized neither mean added. The number of returned images equals the first dimension of the blob (batch size). Every image has a number of channels equals to the second dimension of the blob (depth).</param>
        public static void ImagesFromBlob(Mat blob, IOutputArrayOfArrays images)
        {
            using (OutputArray oaImages = images.GetOutputArray())
            {
                cveDnnImagesFromBlob(blob, oaImages);
            }
            CvInvoke.CheckError();
        }

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveDnnImagesFromBlob(IntPtr blob, IntPtr images);


        /// <summary>
        /// Reads a network model stored in the TensorFlow Lite (TFLite) framework's format.
        /// </summary>
        /// <param name="model">
        /// The file path to the TFLite model.
        /// </param>
        /// <param name="engine">Select DNN engine to be used. Auto resolves to the OpenCV engine.</param>
        /// <returns>
        /// A <see cref="Net"/> object representing the loaded network.
        /// </returns>
        /// <remarks>
        /// This method loads a pre-trained neural network model stored in the TFLite format.
        /// The model can then be used for inference or further processing.
        /// </remarks>
        public static Net ReadNetFromTFLite(String model, EngineType engine = EngineType.Auto)
        {
            using (CvString modelStr = new CvString(model))
            {
                IntPtr netPtr = cveReadNetFromTFLite(modelStr, engine);
                CvInvoke.CheckError();
                return new Net(netPtr);
            }
        }
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern IntPtr cveReadNetFromTFLite(IntPtr model, EngineType engine);

        /// <summary>
        /// Reads a network model stored in TFLite framework's format.
        /// </summary>
        /// <param name="model">buffer containing the content of the tflite file</param>
        /// <param name="engine">Select DNN engine to be used. Auto resolves to the OpenCV engine.</param>
        /// <returns>Net object</returns>
        public static Net ReadNetFromTFLite(byte[] model, EngineType engine = EngineType.Auto)
        {
            GCHandle modelHandle = GCHandle.Alloc(model, GCHandleType.Pinned);

            try
            {
                IntPtr netPtr = cveReadNetFromTFLite2(
                    modelHandle.AddrOfPinnedObject(),
                    model.Length,
                    engine);
                CvInvoke.CheckError();
                return new Net(netPtr);
            }
            finally
            {
                modelHandle.Free();
            }

        }
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern IntPtr cveReadNetFromTFLite2(IntPtr bufferModel, int lenModel, EngineType engine);

        /*
        /// <summary>
        /// Reads a network model stored in Torch7 framework's format.
        /// </summary>
        /// <param name="model">Path to the file, dumped from Torch by using torch.save() function.</param>
        /// <param name="isBinary">Specifies whether the network was serialized in ascii mode or binary.</param>
        /// <param name="evaluate">Specifies testing phase of network. If true, it's similar to evaluate() method in Torch.</param>
        /// <returns>Net object.</returns>
        public static Net ReadNetFromTorch(String model, bool isBinary=true, bool evaluate=true)
        {
            using (CvString modelStr = new CvString(model))
            {
                return new Net(cveReadNetFromTorch(modelStr, isBinary, evaluate));
            }
        }

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern IntPtr cveReadNetFromTorch(
            IntPtr model,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool isBinary,
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool evaluate);

        /// <summary>
        /// Loads blob which was serialized as torch.Tensor object of Torch7 framework.
        /// </summary>
        /// <param name="fileName">The file name</param>
        /// <param name="isBinary">Specifies whether the blob was serialized in ascii mode or binary.</param>
        /// <returns>The tensor</returns>
        public static Mat ReadTorchBlob(String fileName, bool isBinary=true)
        {
            Mat tensor = new Mat();
            using (CvString csFileName = new CvString(fileName))
            {
                cveReadTorchBlob(csFileName, isBinary, tensor);
            }
            return tensor;
        }
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveReadTorchBlob(IntPtr filename, bool isBinary, IntPtr tensor);
        */


        /// <summary>
        /// Reads a network model ONNX.
        /// </summary>
        /// <param name="onnxFile">Path to the .onnx file with text description of the network architecture.</param>
        /// <param name="engine">Select DNN engine to be used. Auto resolves to the OpenCV engine.</param>
        /// <returns>Network object that ready to do forward, throw an exception in failure cases.</returns>
        public static Net ReadNetFromONNX(String onnxFile, EngineType engine = EngineType.Auto)
        {
            using (CvString csOnnxFile = new CvString(onnxFile))
            {
                IntPtr netPtr = cveReadNetFromONNX(csOnnxFile, engine);
                CvInvoke.CheckError();
                return new Net(netPtr);
            }
        }
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern IntPtr cveReadNetFromONNX(IntPtr onnxFile, EngineType engine);

        /// <summary>
        /// Reads a network model from ONNX in-memory buffer.
        /// </summary>
        /// <param name="model">Memory address of the first byte of the buffer.</param>
        /// <param name="engine">Select DNN engine to be used. Auto resolves to the OpenCV engine.</param>
        /// <returns>Net object</returns>
        public static Net ReadNetFromONNX(byte[] model, EngineType engine = EngineType.Auto)
        {
            GCHandle modelHandle = GCHandle.Alloc(model, GCHandleType.Pinned);
            
            try
            {
                IntPtr netPtr = cveReadNetFromONNX2(
                    modelHandle.AddrOfPinnedObject(),
                    model.Length,
                    engine);
                CvInvoke.CheckError();
                return new Net(netPtr);
            }
            finally
            {
                modelHandle.Free();

            }

        }
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern IntPtr cveReadNetFromONNX2(IntPtr bufferModel, int lenModel, EngineType engine);

        /// <summary>
        /// Creates blob from .pb file.
        /// </summary>
        /// <param name="path">Path to the .pb file with input tensor.</param>
        /// <returns>The blob</returns>
        public static Mat ReadTensorFromONNX(String path)
        {
            Mat m = new Mat();
            using (CvString csPath = new CvString(path))
            {
                cveReadTensorFromONNX(csPath, m);
            }
            CvInvoke.CheckError();
            return m;
        }
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveReadTensorFromONNX(IntPtr path, IntPtr tensor);

        /// <summary>
        /// Read deep learning network represented in one of the supported formats.
        /// </summary>
        /// <param name="model">
        /// Binary file contains trained weights. The following file extensions are expected for models from different frameworks:
        ///    *.tflite (TensorFlow Lite)
        ///    *.onnx (ONNX, https://onnx.ai/)</param>
        /// <param name="config">Optional network configuration file; not used by the supported formats.</param>
        /// <param name="framework">Explicit framework name tag to determine a format.</param>
        /// <param name="engine">Select DNN engine to be used. Auto resolves to the OpenCV engine.</param>
        /// <returns>Net object.</returns>
        public static Net ReadNet(String model, String config = null, String framework = null, EngineType engine = EngineType.Auto)
        {
            using (CvString modelStr = new CvString(model))
            using (CvString configStr = new CvString(config == null ? String.Empty : config))
            using (CvString frameworkStr = new CvString(framework == null ? String.Empty : framework))
            {
                IntPtr netPtr = cveReadNet(modelStr, configStr, frameworkStr, engine);
                CvInvoke.CheckError();
                return new Net(netPtr);
            }
        }
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern IntPtr cveReadNet(IntPtr model, IntPtr config, IntPtr framework, EngineType engine);





        /// <summary>
        /// Performs non maximum suppression given boxes and corresponding scores.
        /// </summary>
        /// <param name="bboxes">A set of bounding boxes to apply NMS.</param>
        /// <param name="scores">A set of corresponding confidences.</param>
        /// <param name="scoreThreshold">A threshold used to filter boxes by score.</param>
        /// <param name="nmsThreshold">A threshold used in non maximum suppression.</param>
        /// <param name="eta">A coefficient in adaptive threshold</param>
        /// <param name="topK">If &gt;0, keep at most top_k picked indices.</param>
        /// <returns>The indices of the boxes to keep after NMS</returns>
        public static int[] NMSBoxes(Rectangle[] bboxes, float[] scores, float scoreThreshold, float nmsThreshold, float eta = 1.0f, int topK = 0)
        {
            using(VectorOfRect vBoxes = new VectorOfRect(bboxes))
            using(VectorOfFloat vScores = new VectorOfFloat(scores))
            using (VectorOfInt indices = new VectorOfInt())
            {
                NMSBoxes(vBoxes, vScores, scoreThreshold, nmsThreshold, indices, eta, topK);
                return indices.ToArray();
            }
        }

        /// <summary>
        /// Performs non maximum suppression given boxes and corresponding scores.
        /// </summary>
        /// <param name="bboxes">A set of bounding boxes to apply NMS.</param>
        /// <param name="scores">A set of corresponding confidences.</param>
        /// <param name="scoreThreshold">A threshold used to filter boxes by score.</param>
        /// <param name="nmsThreshold">A threshold used in non maximum suppression.</param>
        /// <param name="indices">The kept indices of bboxes after NMS.</param>
        /// <param name="eta">A coefficient in adaptive threshold</param>
        /// <param name="topK">If &gt;0, keep at most top_k picked indices.</param>
        public static void NMSBoxes(VectorOfRect bboxes, VectorOfFloat scores, float scoreThreshold, float nmsThreshold, VectorOfInt indices, float eta=1.0f, int topK=0)
        {
            cveDnnNMSBoxes(bboxes, scores, scoreThreshold, nmsThreshold, indices, eta, topK);
            CvInvoke.CheckError();
        }

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveDnnNMSBoxes(
            IntPtr bboxes,
            IntPtr scores,
            float scoreThreshold,
            float nmsThreshold,
            IntPtr indices,
            float eta,
            int topK);

        /// <summary>
        /// Performs non maximum suppression given boxes and corresponding scores.
        /// </summary>
        /// <param name="bboxes">A set of bounding boxes to apply NMS.</param>
        /// <param name="scores">A set of corresponding confidences.</param>
        /// <param name="scoreThreshold">A threshold used to filter boxes by score.</param>
        /// <param name="nmsThreshold">A threshold used in non maximum suppression.</param>
        /// <param name="eta">A coefficient in adaptive threshold</param>
        /// <param name="topK">If &gt;0, keep at most top_k picked indices.</param>
        /// <returns>The indices of the boxes to keep after NMS</returns>
        public static int[] NMSBoxes(RotatedRect[] bboxes, float[] scores, float scoreThreshold, float nmsThreshold, float eta = 1.0f, int topK = 0)
        {
            using (VectorOfRotatedRect vBoxes = new VectorOfRotatedRect(bboxes))
            using (VectorOfFloat vScores = new VectorOfFloat(scores))
            using (VectorOfInt indices = new VectorOfInt())
            {
                NMSBoxes(vBoxes, vScores, scoreThreshold, nmsThreshold, indices, eta, topK);
                return indices.ToArray();
            }
        }

        /// <summary>
        /// Performs non maximum suppression given boxes and corresponding scores.
        /// </summary>
        /// <param name="bboxes">A set of bounding boxes to apply NMS.</param>
        /// <param name="scores">A set of corresponding confidences.</param>
        /// <param name="scoreThreshold">A threshold used to filter boxes by score.</param>
        /// <param name="nmsThreshold">A threshold used in non maximum suppression.</param>
        /// <param name="indices">The kept indices of bboxes after NMS.</param>
        /// <param name="eta">A coefficient in adaptive threshold</param>
        /// <param name="topK">If &gt;0, keep at most top_k picked indices.</param>
        public static void NMSBoxes(VectorOfRotatedRect bboxes, VectorOfFloat scores, float scoreThreshold, float nmsThreshold, VectorOfInt indices, float eta = 1.0f, int topK = 0)
        {
            cveDnnNMSBoxes2(bboxes, scores, scoreThreshold, nmsThreshold, indices, eta, topK);
            CvInvoke.CheckError();
        }

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveDnnNMSBoxes2(
            IntPtr bboxes,
            IntPtr scores,
            float scoreThreshold,
            float nmsThreshold,
            IntPtr indices,
            float eta,
            int topK);

        /// <summary>
        /// Performs soft non maximum suppression given boxes and corresponding scores. Reference: https://arxiv.org/abs/1704.04503
        /// </summary>
        /// <param name="bboxes">A set of bounding boxes to apply Soft NMS.</param>
        /// <param name="scores">A set of corresponding confidences.</param>
        /// <param name="updatedScores">A set of corresponding updated confidences.</param>
        /// <param name="scoreThreshold">A threshold used to filter boxes by score.</param>
        /// <param name="nmsThreshold">A threshold used in non maximum suppression.</param>
        /// <param name="indices">The kept indices of bboxes after NMS.</param>
        /// <param name="topK">Keep at most <paramref name="topK"/> picked indices.</param>
        /// <param name="sigma">Parameter of Gaussian weighting.</param>
        /// <param name="method">Gaussian or linear.</param>
        public static void SoftNMSBoxes(
            VectorOfRect bboxes, 
            VectorOfFloat scores, 
            VectorOfFloat updatedScores,
            float scoreThreshold, 
            float nmsThreshold, 
            VectorOfInt indices, 
            int topK = 0,
            float sigma = 0.5f, 
            SoftNMSMethod method = SoftNMSMethod.Gaussian)
        {
            cveDnnSoftNMSBoxes(bboxes, scores, updatedScores, scoreThreshold, nmsThreshold, indices, topK, sigma, method);
            CvInvoke.CheckError();
        }

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveDnnSoftNMSBoxes(
            IntPtr bboxes,
            IntPtr scores,
            IntPtr updatedScores,
            float scoreThreshold,
            float nmsThreshold,
            IntPtr indices,
            int topK,
            float sigma,
            SoftNMSMethod method);

        /// <summary>
        /// Get the list of available DNN Backends
        /// </summary>
        public static BackendTargetPair[] AvailableBackends
        {
            get
            {
                if (Emgu.Util.Platform.OperationSystem == Emgu.Util.Platform.OS.Android)
                {
                    //TODO: removed this once Open CV Android's cveDnnGetAvailableBackends is fixed.
                    return new BackendTargetPair[] {new BackendTargetPair(Backend.OpenCV, Target.Cpu)};
                }
                else
                {
                    using (VectorOfInt viBackends = new VectorOfInt())
                    using (VectorOfInt viTargets = new VectorOfInt())
                    {
                        cveDnnGetAvailableBackends(viBackends, viTargets);
                        CvInvoke.CheckError();
                        int[] backendArr = viBackends.ToArray();
                        int[] targetArr = viTargets.ToArray();

                        BackendTargetPair[] availableBackends = new BackendTargetPair[backendArr.Length];
                        for (int i = 0; i < backendArr.Length; i++)
                        {
                            availableBackends[i] =
                                new BackendTargetPair((Backend) backendArr[i], (Target) targetArr[i]);
                        }

                        return availableBackends;
                    }
                }
            }
        }

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveDnnGetAvailableBackends(IntPtr backends, IntPtr targets);

        /// <summary>
        /// Get the list of ONNX Runtime execution providers available in this build.
        /// </summary>
        /// <returns>The list of ONNX Runtime execution provider names (e.g. "CPUExecutionProvider", "CUDAExecutionProvider"). Returns an empty array if this build of cvextern was compiled without ONNX Runtime support.</returns>
        public static String[] GetAvailableOnnxProviders()
        {
            using (VectorOfCvString providers = new VectorOfCvString())
            {
                cveDnnGetAvailableOnnxProviders(providers);
                CvInvoke.CheckError();
                return providers.ToArray();
            }
        }

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveDnnGetAvailableOnnxProviders(IntPtr providers);

        /// <summary>
        /// Enables detailed logging of the DNN model loading with CV DNN API. Diagnostic mode provides detailed logging of the model loading stage to explore
        /// potential problems(ex.: not implemented layer type).
        /// </summary>
        /// <param name="isDiagnosticsMode">Indicates whether diagnostic mode should be set.</param>
        /// <remarks>In diagnostic mode series of assertions will be skipped, it can lead to the
        /// expected application crash.</remarks>
        public static void EnableModelDiagnostics(bool isDiagnosticsMode)
        {
            cveDnnEnableModelDiagnostics(isDiagnosticsMode);
            CvInvoke.CheckError();
        }

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern void cveDnnEnableModelDiagnostics(
            [MarshalAs(CvInvoke.BoolMarshalType)]
            bool isDiagnosticsMode);

        /*
        /// <summary>
        /// Checks if the current system has CUDA (Compute Unified Device Architecture) support enabled for DNN.
        /// </summary>
        /// <returns>
        /// A boolean value indicating whether CUDA is available on the system for DNN.
        /// Returns <c>true</c> if CUDA is supported; otherwise, <c>false</c>.
        /// </returns>
        public static bool HaveCUDA()
        {
            return cveDnnHaveCUDA();
        }
        
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        [return: MarshalAs(CvInvoke.BoolMarshalType)]
        private static extern  bool cveDnnHaveCUDA();
        */

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnBlobFromImageWithParams(
            IntPtr image,
            IntPtr blob,
            ref MCvScalar scalefactor,
            ref Size size,
            ref MCvScalar mean,
            [MarshalAs(CvInvoke.BoolMarshalType)] bool swapRB,
            int ddepth,
            int dataLayout,
            int paddingMode,
            ref MCvScalar borderValue,
            int interpolation);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnBlobFromImagesWithParams(
            IntPtr images,
            IntPtr blob,
            ref MCvScalar scalefactor,
            ref Size size,
            ref MCvScalar mean,
            [MarshalAs(CvInvoke.BoolMarshalType)] bool swapRB,
            int ddepth,
            int dataLayout,
            int paddingMode,
            ref MCvScalar borderValue,
            int interpolation);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnBlobRectsToImageRects(
            IntPtr blobRects,
            IntPtr imageRects,
            ref Size imageSize,
            ref Size size,
            int paddingMode);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnNMSBoxesBatched(
            IntPtr bboxes,
            IntPtr scores,
            IntPtr classIds,
            float scoreThreshold,
            float nmsThreshold,
            IntPtr indices,
            float eta,
            int topK);
    }
}
