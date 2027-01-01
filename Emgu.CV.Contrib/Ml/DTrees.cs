//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------

using System;
using Emgu.CV;
using Emgu.Util;

namespace Emgu.CV.ML
{
    /// <summary>
    /// Decision Trees 
    /// </summary>
    public partial class DTrees : UnmanagedObject, ITreeModel
    {
        private IntPtr _sharedPtr;

        private IntPtr _statModelPtr;
        private IntPtr _algorithmPtr;

        /// <summary>
        /// Predict options
        /// </summary>
        public enum Flags
        {
            /// <summary>
            /// Predict auto
            /// </summary>
            PredictAuto = 0,
            /// <summary>
            /// Predict sum
            /// </summary>
            PredictSum = (1 << 8),
            /// <summary>
            /// Predict max vote
            /// </summary>
            PredictMaxVote = (2 << 8),
            /// <summary>
            /// Predict mask
            /// </summary>
            PredictMask = (3 << 8)
        }

        /// <summary>
        /// A node of a decision tree
        /// </summary>
        public struct Node
        {
            /// <summary>
            /// The value of the node: the class label for a classifier, or the estimated value
            /// </summary>
            public double Value;

            /// <summary>
            /// The index of the class, if the model is a classifier
            /// </summary>
            public int ClassIdx;

            /// <summary>
            /// The index of the parent node, or -1 for the root
            /// </summary>
            public int Parent;

            /// <summary>
            /// The index of the left child node, or -1 if there is none
            /// </summary>
            public int Left;

            /// <summary>
            /// The index of the right child node, or -1 if there is none
            /// </summary>
            public int Right;

            /// <summary>
            /// The direction for a missing value: -1 for left, or 1 for right
            /// </summary>
            public int DefaultDir;

            /// <summary>
            /// The index of the first split, or -1 if there is none
            /// </summary>
            public int Split;
        }

        /// <summary>
        /// A split of a node
        /// </summary>
        public struct Split
        {
            /// <summary>
            /// The index of the variable
            /// </summary>
            public int VarIdx;

            /// <summary>
            /// If true, the left and right sides are swapped
            /// </summary>
            public bool Inversed;

            /// <summary>
            /// The quality of the split
            /// </summary>
            public float Quality;

            /// <summary>
            /// The index of the next split of the node, or -1 if there is none
            /// </summary>
            public int Next;

            /// <summary>
            /// The threshold, if the variable is ordered. Smaller or equal values are on the left side.
            /// </summary>
            public float C;

            /// <summary>
            /// The start of the bit set in the result of GetSubsets, if the variable is categorical
            /// </summary>
            public int SubsetOfs;
        }

        /// <summary>
        /// Create a default decision tree
        /// </summary>
        public DTrees()
        {
            _ptr = MlInvoke.cveDTreesCreate(ref _statModelPtr, ref _algorithmPtr, ref _sharedPtr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Release the decision tree and all the memory associate with it
        /// </summary>
        protected override void DisposeObject()
        {
            if (IntPtr.Zero != _ptr)
            {
                MlInvoke.cveDTreesRelease(ref _ptr, ref _sharedPtr);
                _statModelPtr = IntPtr.Zero;
                _algorithmPtr = IntPtr.Zero;
            }
        }

        IntPtr IStatModel.StatModelPtr
        {
            get { return _statModelPtr; }
        }

        IntPtr IAlgorithm.AlgorithmPtr
        {
            get { return _algorithmPtr; }
        }
    }
}
