//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------


namespace Emgu.CV.Dnn
{
    /// <summary>
    /// What a network measures while it runs
    /// </summary>
    public enum ProfilingMode
    {
        /// <summary>
        /// Don't do any profiling
        /// </summary>
        None = 0,

        /// <summary>
        /// Collect the time by layer type
        /// </summary>
        Summary = 1,

        /// <summary>
        /// Collect the time of every layer
        /// </summary>
        Detailed = 2
    }
}
