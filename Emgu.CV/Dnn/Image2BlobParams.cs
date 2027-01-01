//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------

using System;
using System.Drawing;
using Emgu.CV.Structure;
using Emgu.CV.Util;

namespace Emgu.CV.Dnn
{
    /// <summary>
    /// How an image is fitted to the size of a blob
    /// </summary>
    public enum ImagePaddingMode
    {
        /// <summary>
        /// Resize the image to the size of the blob. The aspect ratio can change.
        /// </summary>
        Null = 0,

        /// <summary>
        /// Resize the image with the same aspect ratio so that it covers the blob, and crop the center
        /// </summary>
        CropCenter = 1,

        /// <summary>
        /// Resize the image with the same aspect ratio so that it fits in the blob, and fill the rest with the border value
        /// </summary>
        Letterbox = 2
    }

    /// <summary>
    /// The order of the dimensions of a blob
    /// </summary>
    public enum DataLayout
    {
        /// <summary>
        /// Images, channels, height, width
        /// </summary>
        Nchw = 2,

        /// <summary>
        /// Images, height, width, channels
        /// </summary>
        Nhwc = 4
    }

    /// <summary>
    /// How to convert an image to a blob. See <see cref="DnnInvoke.BlobFromImageWithParams(IInputArray, Image2BlobParams)"/>.
    /// </summary>
    public class Image2BlobParams
    {
        /// <summary>
        /// The multiplier of each channel. The mean is subtracted first. The default is 1 for all channels.
        /// </summary>
        public MCvScalar ScaleFactor { get; set; } = new MCvScalar(1.0, 1.0, 1.0, 1.0);

        /// <summary>
        /// The width and height of the blob. If it is empty, the size of the image is used.
        /// </summary>
        public Size Size { get; set; }

        /// <summary>
        /// The values that are subtracted from the channels. They are in the order of the channels of the blob, so (mean-R, mean-G, mean-B) for a BGR image if <see cref="SwapRB"/> is true.
        /// </summary>
        public MCvScalar Mean { get; set; }

        /// <summary>
        /// If true, the first and the third channel are swapped. This is not supported for images with 4 channels if the layout is NHWC.
        /// </summary>
        public bool SwapRB { get; set; }

        /// <summary>
        /// The depth of the blob, either Cv32F or Cv8U. Cv8U can't be combined with a scale factor or mean.
        /// </summary>
        public CvEnum.DepthType Ddepth { get; set; } = CvEnum.DepthType.Cv32F;

        /// <summary>
        /// The order of the dimensions of the blob
        /// </summary>
        public DataLayout DataLayout { get; set; } = DataLayout.Nchw;

        /// <summary>
        /// How the image is fitted to the size of the blob
        /// </summary>
        public ImagePaddingMode PaddingMode { get; set; } = ImagePaddingMode.Null;

        /// <summary>
        /// The color of the border for <see cref="ImagePaddingMode.Letterbox"/>
        /// </summary>
        public MCvScalar BorderValue { get; set; }

        /// <summary>
        /// The interpolation for the resize
        /// </summary>
        public CvEnum.Inter Interpolation { get; set; } = CvEnum.Inter.Linear;

        /// <summary>
        /// Convert a rectangle in the blob, such as a detected object, to the original image.
        /// </summary>
        /// <param name="blobRect">The rectangle in the blob</param>
        /// <param name="imageSize">The size of the original image</param>
        /// <returns>The rectangle in the original image</returns>
        public Rectangle BlobRectToImageRect(Rectangle blobRect, Size imageSize)
        {
            return BlobRectsToImageRects(new[] { blobRect }, imageSize)[0];
        }

        /// <summary>
        /// Convert rectangles in the blob, such as detected objects, to the original image.
        /// </summary>
        /// <param name="blobRects">The rectangles in the blob</param>
        /// <param name="imageSize">The size of the original image</param>
        /// <returns>The rectangles in the original image</returns>
        public Rectangle[] BlobRectsToImageRects(Rectangle[] blobRects, Size imageSize)
        {
            using (VectorOfRect vBlobRects = new VectorOfRect(blobRects))
            using (VectorOfRect vImageRects = new VectorOfRect())
            {
                Size size = Size;
                DnnInvoke.cveDnnBlobRectsToImageRects(vBlobRects, vImageRects, ref imageSize, ref size, (int)PaddingMode);
                CvInvoke.CheckError();
                return vImageRects.ToArray();
            }
        }
    }
}
