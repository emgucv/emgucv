//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------

using System;

namespace Emgu.CV.Dnn
{
    /// <summary>
    /// The time that a layer, or all the layers of a type, used
    /// </summary>
    public struct PerfProfileEntry
    {
        /// <summary>
        /// The name and type of the layer for <see cref="ProfilingMode.Detailed"/>, or the type of the layers for <see cref="ProfilingMode.Summary"/>
        /// </summary>
        public String Name { get; set; }

        /// <summary>
        /// The time in milliseconds
        /// </summary>
        public double Milliseconds { get; set; }

        /// <summary>
        /// The number of layers
        /// </summary>
        public int Count { get; set; }
    }
}
