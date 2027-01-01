//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------


namespace Emgu.CV.Dnn
{
    /// <summary>
    /// The format of the model that a network was loaded from
    /// </summary>
    public enum ModelFormat
    {
        /// <summary>
        /// Some generic model format
        /// </summary>
        Generic = 0,

        /// <summary>
        /// ONNX model
        /// </summary>
        Onnx = 1,

        /// <summary>
        /// TFLite model
        /// </summary>
        TFLite = 2
    }
}
