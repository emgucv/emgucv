//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------


namespace Emgu.CV.Dnn
{
    /// <summary>
    /// What a network prints while it runs
    /// </summary>
    public enum TracingMode
    {
        /// <summary>
        /// Don't print anything
        /// </summary>
        None = 0,

        /// <summary>
        /// Print all executed operations, with the content of the output tensors
        /// </summary>
        All = 1,

        /// <summary>
        /// Print all executed operations, with the types and shapes of all inputs and outputs but not their content
        /// </summary>
        Op = 2
    }
}
