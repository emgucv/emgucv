//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------

using System;
using System.Runtime.InteropServices;
using Emgu.CV.Util;

namespace Emgu.CV.ML
{
    /// <summary>
    /// A statistic model that consists of decision trees
    /// </summary>
    public interface ITreeModel : IStatModel
    {
    }

    /// <summary>
    /// Extension methods for the models that consist of decision trees
    /// </summary>
    public static class TreeModelExtensions
    {
        /// <summary>
        /// Get the weights of the classes
        /// </summary>
        /// <param name="model">The tree model</param>
        /// <returns>The weights. Empty if all classes have the same weight.</returns>
        public static Mat GetPriors(this ITreeModel model)
        {
            Mat m = new Mat();
            MlInvoke.cveTreeModelGetPriors(model.StatModelPtr, m);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Set the weights of the classes. The training uses them.
        /// </summary>
        /// <param name="model">The tree model</param>
        /// <param name="priors">A vector with the weight of each class, in the order of the sorted class labels. Null if all classes have the same weight.</param>
        public static void SetPriors(this ITreeModel model, IInputArray priors)
        {
            using (InputArray iaPriors = priors == null ? InputArray.GetEmpty() : priors.GetInputArray())
                MlInvoke.cveTreeModelSetPriors(model.StatModelPtr, iaPriors);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Get the indices of the root nodes, one for each tree
        /// </summary>
        /// <param name="model">The tree model</param>
        /// <returns>The indices</returns>
        public static int[] GetRoots(this ITreeModel model)
        {
            using (VectorOfInt v = new VectorOfInt())
            {
                MlInvoke.cveTreeModelGetRoots(model.StatModelPtr, v);
                CvInvoke.CheckError();
                return v.ToArray();
            }
        }

        /// <summary>
        /// Get the bit sets of the splits of categorical variables. See DTrees.Split.SubsetOfs.
        /// </summary>
        /// <param name="model">The tree model</param>
        /// <returns>The bit sets</returns>
        public static int[] GetSubsets(this ITreeModel model)
        {
            using (VectorOfInt v = new VectorOfInt())
            {
                MlInvoke.cveTreeModelGetSubsets(model.StatModelPtr, v);
                CvInvoke.CheckError();
                return v.ToArray();
            }
        }

        /// <summary>
        /// Get the nodes of all trees
        /// </summary>
        /// <param name="model">The tree model</param>
        /// <returns>The nodes</returns>
        public static DTrees.Node[] GetNodes(this ITreeModel model)
        {
            using (VectorOfDouble vValues = new VectorOfDouble())
            using (VectorOfInt vFields = new VectorOfInt())
            {
                MlInvoke.cveTreeModelGetNodes(model.StatModelPtr, vValues, vFields);
                CvInvoke.CheckError();
                double[] values = vValues.ToArray();
                int[] fields = vFields.ToArray();
                DTrees.Node[] nodes = new DTrees.Node[values.Length];
                for (int i = 0, j = 0; i < nodes.Length; i++, j += 6)
                {
                    nodes[i].Value = values[i];
                    nodes[i].ClassIdx = fields[j];
                    nodes[i].Parent = fields[j + 1];
                    nodes[i].Left = fields[j + 2];
                    nodes[i].Right = fields[j + 3];
                    nodes[i].DefaultDir = fields[j + 4];
                    nodes[i].Split = fields[j + 5];
                }
                return nodes;
            }
        }

        /// <summary>
        /// Get the splits of all nodes
        /// </summary>
        /// <param name="model">The tree model</param>
        /// <returns>The splits</returns>
        public static DTrees.Split[] GetSplits(this ITreeModel model)
        {
            using (VectorOfFloat vValues = new VectorOfFloat())
            using (VectorOfInt vFields = new VectorOfInt())
            {
                MlInvoke.cveTreeModelGetSplits(model.StatModelPtr, vValues, vFields);
                CvInvoke.CheckError();
                float[] values = vValues.ToArray();
                int[] fields = vFields.ToArray();
                DTrees.Split[] splits = new DTrees.Split[values.Length / 2];
                for (int i = 0; i < splits.Length; i++)
                {
                    splits[i].Quality = values[2 * i];
                    splits[i].C = values[2 * i + 1];
                    splits[i].VarIdx = fields[4 * i];
                    splits[i].Inversed = fields[4 * i + 1] != 0;
                    splits[i].Next = fields[4 * i + 2];
                    splits[i].SubsetOfs = fields[4 * i + 3];
                }
                return splits;
            }
        }
    }

    public static partial class MlInvoke
    {
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTreeModelGetPriors(IntPtr model, IntPtr priors);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTreeModelSetPriors(IntPtr model, IntPtr priors);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTreeModelGetRoots(IntPtr model, IntPtr roots);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTreeModelGetSubsets(IntPtr model, IntPtr subsets);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTreeModelGetNodes(IntPtr model, IntPtr values, IntPtr fields);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveTreeModelGetSplits(IntPtr model, IntPtr values, IntPtr fields);
    }
}
