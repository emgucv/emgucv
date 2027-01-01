//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------

using System;

namespace Emgu.CV.CvEnum
{
    /// <summary>
    /// The type of a mouse event in a HighGUI window
    /// </summary>
    public enum MouseEventType
    {
        /// <summary>
        /// The mouse pointer has moved over the window
        /// </summary>
        MouseMove = 0,
        /// <summary>
        /// The left mouse button is pressed
        /// </summary>
        LButtonDown = 1,
        /// <summary>
        /// The right mouse button is pressed
        /// </summary>
        RButtonDown = 2,
        /// <summary>
        /// The middle mouse button is pressed
        /// </summary>
        MButtonDown = 3,
        /// <summary>
        /// The left mouse button is released
        /// </summary>
        LButtonUp = 4,
        /// <summary>
        /// The right mouse button is released
        /// </summary>
        RButtonUp = 5,
        /// <summary>
        /// The middle mouse button is released
        /// </summary>
        MButtonUp = 6,
        /// <summary>
        /// The left mouse button is double clicked
        /// </summary>
        LButtonDoubleClick = 7,
        /// <summary>
        /// The right mouse button is double clicked
        /// </summary>
        RButtonDoubleClick = 8,
        /// <summary>
        /// The middle mouse button is double clicked
        /// </summary>
        MButtonDoubleClick = 9,
        /// <summary>
        /// The wheel has moved. Use CvInvoke.GetMouseWheelDelta to get the distance
        /// </summary>
        MouseWheel = 10,
        /// <summary>
        /// The horizontal wheel has moved. Use CvInvoke.GetMouseWheelDelta to get the distance
        /// </summary>
        MouseHWheel = 11
    }
}
