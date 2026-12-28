//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------

using System;
using Emgu.CV;

namespace Emgu.CV.Structure
{
    /// <summary> 
    /// Defines a Bgr565 (Blue Green Red) color
    /// </summary>
    /// <remarks>
    /// The color is stored as the two bytes of the packed 16-bit pixel that OpenCV uses, low byte first: 5 bits of
    /// blue, 6 bits of green and 5 bits of red. Channel values range from 0 to 255 and are rounded down to a
    /// multiple of 8 (red and blue) or 4 (green).
    /// </remarks>
    [ColorInfo(ConversionCodename = "Bgr565")]
    public struct Bgr565 : IColor, IEquatable<Bgr565>
    {
        /// <summary>
        /// The two bytes of the packed pixel, low byte first
        /// </summary>
        private MCvScalar _scalar;

        /// <summary> Create a Bgr565 color using the specific values</summary>
        /// <param name="red"> The red value for this color, 0-255 </param>
        /// <param name="green"> The green value for this color, 0-255 </param>
        /// <param name="blue"> The blue value for this color, 0-255 </param>
        public Bgr565(double red, double green, double blue)
        {
            _scalar = Pack(red, green, blue);
        }

        private static int ToByte(double value)
        {
            return (int)Math.Max(0, Math.Min(255, Math.Round(value)));
        }

        private static MCvScalar Pack(double red, double green, double blue)
        {
            int packed = (ToByte(blue) >> 3) | ((ToByte(green) >> 2) << 5) | ((ToByte(red) >> 3) << 11);
            return new MCvScalar(packed & 0xFF, packed >> 8);
        }

        private int Packed
        {
            get { return ToByte(_scalar.V0) | (ToByte(_scalar.V1) << 8); }
        }

#if UNITY_ANDROID || UNITY_IOS || UNITY_STANDALONE || UNITY_WSA || UNITY_EDITOR
        /// <summary>
        /// Create a Bgr565 color using the System.Drawing.Color
        /// </summary>
        /// <param name="winColor">System.Drawing.Color</param>
        public Bgr565(UnityEngine.Color winColor)
            : this(winColor.r * 255.0, winColor.g * 255.0, winColor.b * 255.0)
        {
        }
#else
        /// <summary>
        /// Create a Bgr565 color using the System.Drawing.Color
        /// </summary>
        /// <param name="winColor">System.Drawing.Color</param>
        public Bgr565(System.Drawing.Color winColor) 
            : this(winColor.R, winColor.G, winColor.B)
        {
        }
#endif

        /// <summary> Get or set the intensity of the red color channel </summary>
        [DisplayColor(0, 0, 255)]
        public double Red { get { return (Packed >> 11) << 3; } set { _scalar = Pack(value, Green, Blue); } }

        /// <summary> Get or set the intensity of the green color channel </summary>
        [DisplayColor(0, 255, 0)]
        public double Green { get { return ((Packed >> 5) & 0x3F) << 2; } set { _scalar = Pack(Red, value, Blue); } }

        /// <summary> Get or set the intensity of the blue color channel </summary>
        [DisplayColor(255, 0, 0)]
        public double Blue { get { return (Packed & 0x1F) << 3; } set { _scalar = Pack(Red, Green, value); } }

        #region IEquatable<Bgr565> Members
        /// <summary>
        /// Return true if the two color equals
        /// </summary>
        /// <param name="other">The other color to compare with</param>
        /// <returns>true if the two color equals</returns>
        public bool Equals(Bgr565 other)
        {
            return MCvScalar.Equals(other.MCvScalar);
        }

        #endregion

        #region IColor Members
        /// <summary>
        /// Get the dimension of this color
        /// </summary>
        public int Dimension
        {
            get { return 2; }
        }

        /// <summary>
        /// Get or Set the equivalent MCvScalar value
        /// </summary>
        public MCvScalar MCvScalar
        {
            get
            {
                return _scalar;
            }
            set
            {
                _scalar = value;
            }
        }
        #endregion

        /// <summary>
        /// Represent this color as a String
        /// </summary>
        /// <returns>The string representation of this color</returns>
        public override string ToString()
        {
            return String.Format("[{0},{1},{2}]", Red, Green, Blue);
        }
    }
}
