//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------

using System;

namespace Emgu.CV.CvEnum
{
    /// <summary>
    /// The mapping used by WarpPolar
    /// </summary>
    public enum WarpPolarMode
    {
        /// <summary>
        /// Linear polar mapping
        /// </summary>
        Linear = 0,
        /// <summary>
        /// Semilog polar mapping. It shows the area around the center in more detail.
        /// </summary>
        Log = 256
    }
}
