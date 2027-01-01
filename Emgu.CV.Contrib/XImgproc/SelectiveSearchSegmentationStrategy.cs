//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------

using System;
using System.Drawing;
using System.Runtime.InteropServices;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using Emgu.Util;

namespace Emgu.CV.XImgproc
{
    /// <summary>
    /// How similar two regions are, for <see cref="SelectiveSearchSegmentation"/>. The most similar regions are merged first.
    /// </summary>
    public abstract class SelectiveSearchSegmentationStrategy : SharedPtrObject
    {
        internal enum StrategyType
        {
            Color = 0,
            Size = 1,
            Texture = 2,
            Fill = 3,
            Multiple = 4
        }

        internal SelectiveSearchSegmentationStrategy(StrategyType type)
        {
            _ptr = XImgprocInvoke.cveSelectiveSearchSegmentationStrategyCreate(type, ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Release the unmanaged memory associated with this object
        /// </summary>
        protected override void DisposeObject()
        {
            if (_sharedPtr != IntPtr.Zero)
            {
                XImgprocInvoke.cveSelectiveSearchSegmentationStrategyRelease(ref _sharedPtr);
                _ptr = IntPtr.Zero;
            }
        }
    }

    /// <summary>
    /// Regions are similar if they have similar colors
    /// </summary>
    public class SelectiveSearchSegmentationStrategyColor : SelectiveSearchSegmentationStrategy
    {
        /// <summary>
        /// Create the strategy
        /// </summary>
        public SelectiveSearchSegmentationStrategyColor()
            : base(StrategyType.Color)
        {
        }
    }

    /// <summary>
    /// Small regions are more similar, so that they are merged first
    /// </summary>
    public class SelectiveSearchSegmentationStrategySize : SelectiveSearchSegmentationStrategy
    {
        /// <summary>
        /// Create the strategy
        /// </summary>
        public SelectiveSearchSegmentationStrategySize()
            : base(StrategyType.Size)
        {
        }
    }

    /// <summary>
    /// Regions are similar if they have a similar texture
    /// </summary>
    public class SelectiveSearchSegmentationStrategyTexture : SelectiveSearchSegmentationStrategy
    {
        /// <summary>
        /// Create the strategy
        /// </summary>
        public SelectiveSearchSegmentationStrategyTexture()
            : base(StrategyType.Texture)
        {
        }
    }

    /// <summary>
    /// Regions are similar if they fit into each other
    /// </summary>
    public class SelectiveSearchSegmentationStrategyFill : SelectiveSearchSegmentationStrategy
    {
        /// <summary>
        /// Create the strategy
        /// </summary>
        public SelectiveSearchSegmentationStrategyFill()
            : base(StrategyType.Fill)
        {
        }
    }

    /// <summary>
    /// The weighted mean of several strategies
    /// </summary>
    public class SelectiveSearchSegmentationStrategyMultiple : SelectiveSearchSegmentationStrategy
    {
        /// <summary>
        /// Create a strategy without any other ones. Add at least one with AddStrategy before you use it.
        /// </summary>
        public SelectiveSearchSegmentationStrategyMultiple()
            : base(StrategyType.Multiple)
        {
        }

        /// <summary>
        /// Create a strategy from other ones, with the same weight for each
        /// </summary>
        /// <param name="strategies">The strategies</param>
        public SelectiveSearchSegmentationStrategyMultiple(params SelectiveSearchSegmentationStrategy[] strategies)
            : base(StrategyType.Multiple)
        {
            foreach (SelectiveSearchSegmentationStrategy strategy in strategies)
                AddStrategy(strategy, 1.0f / strategies.Length);
        }

        /// <summary>
        /// Add a strategy. It can be disposed after this call.
        /// </summary>
        /// <param name="strategy">The strategy. It must not contain this one.</param>
        /// <param name="weight">The weight, greater than 0</param>
        public void AddStrategy(SelectiveSearchSegmentationStrategy strategy, float weight)
        {
            XImgprocInvoke.cveSelectiveSearchSegmentationStrategyMultipleAddStrategy(_ptr, strategy.SharedPtr, weight);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Remove all the strategies
        /// </summary>
        public void ClearStrategies()
        {
            XImgprocInvoke.cveSelectiveSearchSegmentationStrategyMultipleClearStrategies(_ptr);
            CvInvoke.CheckError();
        }
    }

    /// <summary>
    /// Provide interfaces to the Open CV functions
    /// </summary>
    public static partial class XImgprocInvoke
    {
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveSelectiveSearchSegmentationStrategyCreate(SelectiveSearchSegmentationStrategy.StrategyType type, ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveSelectiveSearchSegmentationStrategyMultipleAddStrategy(IntPtr multiple, IntPtr strategy, float weight);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveSelectiveSearchSegmentationStrategyMultipleClearStrategies(IntPtr multiple);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveSelectiveSearchSegmentationStrategyRelease(ref IntPtr sharedPtr);
    }
}
