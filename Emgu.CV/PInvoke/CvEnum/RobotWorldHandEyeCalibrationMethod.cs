//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------

using System;

namespace Emgu.CV.CvEnum
{
    /// <summary>
    /// Robot-World/Hand-Eye calibration method
    /// </summary>
    public enum RobotWorldHandEyeCalibrationMethod
    {
        /// <summary>
        /// Solving the robot-world/hand-eye calibration problem using the kronecker product
        /// </summary>
        Shah = 0,
        /// <summary>
        /// Simultaneous robot-world and hand-eye calibration using dual-quaternions and kronecker product
        /// </summary>
        Li = 1
    }
}
