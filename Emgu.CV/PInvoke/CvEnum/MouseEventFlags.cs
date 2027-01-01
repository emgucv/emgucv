//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------

using System;

namespace Emgu.CV.CvEnum
{
    /// <summary>
    /// The buttons and keys that are down during a mouse event. For the wheel events, the upper 16 bits are the distance, see CvInvoke.GetMouseWheelDelta
    /// </summary>
    [Flags]
    public enum MouseEventFlags
    {
        /// <summary>
        /// No button or key is down
        /// </summary>
        None = 0,
        /// <summary>
        /// The left mouse button is down
        /// </summary>
        LButton = 1,
        /// <summary>
        /// The right mouse button is down
        /// </summary>
        RButton = 2,
        /// <summary>
        /// The middle mouse button is down
        /// </summary>
        MButton = 4,
        /// <summary>
        /// The CTRL key is pressed
        /// </summary>
        CtrlKey = 8,
        /// <summary>
        /// The SHIFT key is pressed
        /// </summary>
        ShiftKey = 16,
        /// <summary>
        /// The ALT key is pressed
        /// </summary>
        AltKey = 32
    }
}
