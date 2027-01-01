//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using Emgu.Util;
using System.Diagnostics;

namespace Emgu.CV.Dnn
{
    /// <summary>
    /// This class allows to create and manipulate comprehensive artificial neural networks.
    /// </summary>
    [DebuggerTypeProxy(typeof(Net.DebuggerProxy))]
    public partial class Net : UnmanagedObject
    {
        /// <summary>
        /// Default constructor.
        /// </summary>
        public Net()
        {
            _ptr = DnnInvoke.cveDnnNetCreate();
            CvInvoke.CheckError();
        }

        internal Net(IntPtr ptr)
        {
            _ptr = ptr;
        }

        /// <summary>
        /// Sets the new value for the layer output blob.
        /// </summary>
        /// <param name="name">Descriptor of the updating layer output blob.</param>
        /// <param name="blob">Input blob</param>
        /// <param name="scaleFactor">An optional normalization scale.</param>
        /// <param name="mean">An optional mean subtraction values.</param>
        public void SetInput(IInputArray blob, String name = "", double scaleFactor = 1.0,  MCvScalar mean = new MCvScalar())
        {
            using (CvString nameStr = new CvString(name))
            using (InputArray iaBlob = blob.GetInputArray())
                DnnInvoke.cveDnnNetSetInput(_ptr, iaBlob, nameStr, scaleFactor, ref mean);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Runs forward pass for the whole network.
        /// </summary>
        /// <param name="outputName">name for layer which output is needed to get</param>
        /// <returns>blob for first output of specified layer</returns>
        public Mat Forward(String outputName = "")
        {
            using (CvString outputNameStr = new CvString(outputName))
            {
                Mat m = new Mat();
                DnnInvoke.cveDnnNetForward(_ptr, outputNameStr, m);
                CvInvoke.CheckError();
                return m;
            }
        }

        /// <summary>
        /// Runs forward pass to compute output of layer with name outputName.
        /// </summary>
        /// <param name="outputBlobs">Contains all output blobs for specified layer.</param>
        /// <param name="outputName">Name for layer which output is needed to get</param>
        public void Forward(IOutputArrayOfArrays outputBlobs, String outputName = "")
        {
            using (OutputArray oaOutputBlobs = outputBlobs.GetOutputArray())
            using (CvString outputNameStr = new CvString(outputName))
            {
                DnnInvoke.cveDnnNetForward2(_ptr, oaOutputBlobs, outputNameStr);
            }
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Runs forward pass to compute outputs of layers listed in outBlobNames.
        /// </summary>
        /// <param name="outputBlobs">Contains blobs for first outputs of specified layers.</param>
        /// <param name="outBlobNames">Names for layers which outputs are needed to get</param>
        public void Forward(IOutputArrayOfArrays outputBlobs, String[] outBlobNames)
        {
            using (OutputArray oaOutputBlobs = outputBlobs.GetOutputArray())
            using (VectorOfCvString vcs = new VectorOfCvString(outBlobNames))
                DnnInvoke.cveDnnNetForward3(_ptr, oaOutputBlobs, vcs);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Release the memory associated with this network.
        /// </summary>
        protected override void DisposeObject()
        {
            if (_ptr != IntPtr.Zero)
            {
                DnnInvoke.cveDnnNetRelease(ref _ptr);
            }
        }


        /// <summary>
        /// Return the LayerNames
        /// </summary>
        public String[] LayerNames
        {
            get
            {
                IntPtr namesPtr = DnnInvoke.cveDnnNetGetLayerNames(_ptr);
                CvInvoke.CheckError();
                using (VectorOfCvString vs = new VectorOfCvString(namesPtr, true))
                {
                    return vs.ToArray();
                }
            }
        }

        /// <summary>
        /// Converts string name of the layer to the integer identifier.
        /// </summary>
        /// <param name="layerName">The name of the layer</param>
        /// <returns>The id of the layer</returns>
        public int GetLayerId(String layerName)
        {
            using (CvString csLayerName = new CvString(layerName))
            {
                int id = DnnInvoke.cveDnnNetGetLayerId(_ptr, csLayerName);
                CvInvoke.CheckError();
                return id;
            }
        }

        /// <summary>
        /// Returns layer with specified name which the network use.
        /// </summary>
        /// <param name="layerName">The name of the layer</param>
        /// <returns>Layer with specified name which the network use.</returns>
        public Layer GetLayer(String layerName)
        {
            IntPtr sharedPtr = IntPtr.Zero;
            IntPtr ptr;
            using (CvString csLayerName = new CvString(layerName))
                ptr = DnnInvoke.cveDnnNetGetLayerByName(_ptr, csLayerName, ref sharedPtr);
            CvInvoke.CheckError();
            return new Layer(sharedPtr, ptr);
        }

        /// <summary>
        /// Returns layer with specified id which the network use.
        /// </summary>
        /// <param name="layerId">The id of the layer</param>
        /// <returns>Layer with specified id which the network use.</returns>
        public Layer GetLayer(int layerId)
        {
            IntPtr sharedPtr = IntPtr.Zero;
            IntPtr ptr = DnnInvoke.cveDnnNetGetLayerById(_ptr, layerId, ref sharedPtr);
            CvInvoke.CheckError();
            return new Layer(sharedPtr, ptr);
        }

        /// <summary>
        /// Returns indexes of layers with unconnected outputs.
        /// </summary>
        public int[] UnconnectedOutLayers
        {
            get
            {
                using (VectorOfInt vi = new VectorOfInt())
                {
                    DnnInvoke.cveDnnNetGetUnconnectedOutLayers(_ptr, vi);
                    CvInvoke.CheckError();
                    return vi.ToArray();
                }
            }
        }

        /// <summary>
        /// Returns names of layers with unconnected outputs.
        /// </summary>
        public String[] UnconnectedOutLayersNames
        {
            get
            {
                using (VectorOfCvString vi = new VectorOfCvString())
                {
                    DnnInvoke.cveDnnNetGetUnconnectedOutLayersNames(_ptr, vi);
                    CvInvoke.CheckError();
                    return vi.ToArray();
                }
            }
        }

        /// <summary>
        /// Dump net to String
        /// </summary>
        /// <returns>
        /// String with structure, hyperparameters, backend, target and fusion
        /// Call method after setInput().
        /// To see correct backend, target and fusion run after forward().
        /// </returns>
        public String Dump()
        {
            using (CvString s = new CvString())
            {
                DnnInvoke.cveDnnNetDump(_ptr, s);
                CvInvoke.CheckError();
                return s.ToString();
            }
        }

        /// <summary>
        /// Dump net structure, hyperparameters, backend, target and fusion to dot file
        /// </summary>
        /// <param name="path">Path to output file with .dot extension</param>
        public void DumpToFile(String path)
        {
            using (CvString p = new CvString(path))
                DnnInvoke.cveDnnNetDumpToFile(_ptr, p);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Enables the KV-Cache for all the attention layers. During autoregressive
        /// generation the cached key/value tensors of the previous tokens are reused,
        /// so each forward pass only needs to be fed the new token instead of the full
        /// growing sequence. Requires a model with fused attention layers loaded with
        /// the new dnn engine (e.g. an ONNX export with past key values).
        /// </summary>
        public void EnableKVCache()
        {
            DnnInvoke.cveDnnNetEnableKVCache(_ptr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Disables the KV-Cache for all the attention layers.
        /// </summary>
        public void DisableKVCache()
        {
            DnnInvoke.cveDnnNetDisableKVCache(_ptr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Resets the KV-Cache for all the attention layers. Call this before starting
        /// the generation of a new, unrelated sequence.
        /// </summary>
        public void ResetKVCache()
        {
            DnnInvoke.cveDnnNetResetKVCache(_ptr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Pre-allocates the attention KV-cache so that no page allocation happens during generation.
        /// Call after <see cref="EnableKVCache"/> and before the prefill forward pass.
        /// This is a hint, not a limit: going past <paramref name="maxSequenceLength"/> still grows the cache.
        /// <see cref="ResetKVCache"/> drops the reservation. Only models whose attention imports as a single fused op use the paged cache,
        /// otherwise OpenCV logs a warning and does nothing. Available since OpenCV 5.1.
        /// </summary>
        /// <param name="maxSequenceLength">The maximum sequence length (prompt + generated tokens) to reserve the cache for.</param>
        public void ReserveKVCache(int maxSequenceLength)
        {
            DnnInvoke.cveDnnNetReserveKVCache(_ptr, maxSequenceLength);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Connects output of the first layer to input of the second layer.
        /// </summary>
        /// <param name="outPin">Descriptor of the first layer output.</param>
        /// <param name="inPin">Descriptor of the second layer input.</param>
        /// <remarks>Descriptors have the following template &lt;layer_name&gt;[.input_number]:
        /// The first part of the template layer_name is string name of the added layer. If this part is empty then the network input pseudo layer will be used;
        /// the second optional part of the template input_number is either number of the layer input, either label one. If this part is omitted then the first layer input will be used.</remarks>
        public void Connect(String outPin, String inPin)
        {
            using (CvString csOutPin = new CvString(outPin))
            using (CvString csInPin = new CvString(inPin))
            {
                DnnInvoke.cveDnnNetConnect(_ptr, csOutPin, csInPin);
            }
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Returns overall time for inference and timings (in ticks) for layers.
        /// Indexes in returned vector correspond to layers ids. Some layers can be fused with others, in this case zero ticks count will be return for that skipped layers.
        /// Supported by DNN_BACKEND_OPENCV on DNN_TARGET_CPU only.
        /// </summary>
        /// <param name="timings">Vector for tick timings for all layers.</param>
        /// <returns>Overall ticks for model inference.</returns>
        public Int64 GetPerfProfile(VectorOfDouble timings = null)
        {
            if (timings != null)
            {
                Int64 result = DnnInvoke.cveDnnNetGetPerfProfile(_ptr, timings);
                CvInvoke.CheckError();
                return result;
            }
            else
            {
                using (VectorOfDouble vd = new VectorOfDouble())
                {
                    Int64 result = DnnInvoke.cveDnnNetGetPerfProfile(_ptr, vd);
                    CvInvoke.CheckError();
                    return result;
                }
            }
        }

        private static VectorOfInt ToVector(CvEnum.DepthType[] types, int count)
        {
            int[] values = new int[types == null ? count : types.Length];
            for (int i = 0; i < values.Length; i++)
                values[i] = (int)(types == null ? CvEnum.DepthType.Cv32F : types[i]);
            return new VectorOfInt(values);
        }

        /// <summary>
        /// Get the shapes of the inputs and outputs of the network for the given input shapes, without running it. An output shape is empty if it is only known after a forward pass.
        /// </summary>
        /// <param name="netInputShapes">The shape of each input of the network, such as { 1, 3, 224, 224 }</param>
        /// <param name="inShapes">The input shapes</param>
        /// <param name="outShapes">The output shapes, in the same order as <see cref="UnconnectedOutLayersNames"/></param>
        /// <param name="netInputTypes">The type of each input. All are 32-bit floating point if it is null.</param>
        /// <param name="layerId">The id of the layer. ONNX models only support 0, which is the whole network.</param>
        public void GetLayerShapes(
            int[][] netInputShapes,
            out int[][] inShapes,
            out int[][] outShapes,
            CvEnum.DepthType[] netInputTypes = null,
            int layerId = 0)
        {
            using (VectorOfVectorOfInt vShapes = new VectorOfVectorOfInt(netInputShapes))
            using (VectorOfInt vTypes = ToVector(netInputTypes, netInputShapes.Length))
            using (VectorOfVectorOfInt vIn = new VectorOfVectorOfInt())
            using (VectorOfVectorOfInt vOut = new VectorOfVectorOfInt())
            {
                DnnInvoke.cveDnnNetGetLayerShapes(_ptr, vShapes, vTypes, layerId, vIn, vOut);
                CvInvoke.CheckError();
                inShapes = vIn.ToArrayOfArray();
                outShapes = vOut.ToArrayOfArray();
            }
        }

        /// <summary>
        /// Get the number of floating point operations of the whole network for the given input shapes. Layers with a shape that is only known after a forward pass are not counted.
        /// </summary>
        /// <param name="netInputShapes">The shape of each input of the network, such as { 1, 3, 224, 224 }</param>
        /// <param name="netInputTypes">The type of each input. All are 32-bit floating point if it is null.</param>
        /// <returns>The number of floating point operations</returns>
        public Int64 GetFLOPS(int[][] netInputShapes, CvEnum.DepthType[] netInputTypes = null)
        {
            using (VectorOfVectorOfInt vShapes = new VectorOfVectorOfInt(netInputShapes))
            using (VectorOfInt vTypes = ToVector(netInputTypes, netInputShapes.Length))
            {
                Int64 flops = DnnInvoke.cveDnnNetGetFLOPS(_ptr, vShapes, vTypes);
                CvInvoke.CheckError();
                return flops;
            }
        }

        /// <summary>
        /// Get the number of floating point operations of one layer for the given input shapes.
        /// </summary>
        /// <param name="layerId">The id of the layer</param>
        /// <param name="netInputShapes">The shape of each input of the network, such as { 1, 3, 224, 224 }</param>
        /// <param name="netInputTypes">The type of each input. All are 32-bit floating point if it is null.</param>
        /// <returns>The number of floating point operations</returns>
        public Int64 GetFLOPS(int layerId, int[][] netInputShapes, CvEnum.DepthType[] netInputTypes = null)
        {
            using (VectorOfVectorOfInt vShapes = new VectorOfVectorOfInt(netInputShapes))
            using (VectorOfInt vTypes = ToVector(netInputTypes, netInputShapes.Length))
            {
                Int64 flops = DnnInvoke.cveDnnNetGetLayerFLOPS(_ptr, layerId, vShapes, vTypes);
                CvInvoke.CheckError();
                return flops;
            }
        }

        /// <summary>
        /// Get the different types of layers in the network.
        /// </summary>
        /// <returns>The layer types</returns>
        public String[] GetLayerTypes()
        {
            using (VectorOfCvString types = new VectorOfCvString())
            {
                DnnInvoke.cveDnnNetGetLayerTypes(_ptr, types);
                CvInvoke.CheckError();
                return types.ToArray();
            }
        }

        /// <summary>
        /// Get the number of layers of a type.
        /// </summary>
        /// <param name="layerType">The layer type. See <see cref="GetLayerTypes"/>.</param>
        /// <returns>The number of layers</returns>
        public int GetLayersCount(String layerType)
        {
            using (CvString csLayerType = new CvString(layerType))
            {
                int count = DnnInvoke.cveDnnNetGetLayersCount(_ptr, csLayerType);
                CvInvoke.CheckError();
                return count;
            }
        }

        /// <summary>
        /// Set the shape of an input. This must be done before the first forward pass.
        /// </summary>
        /// <param name="inputName">The name of the input</param>
        /// <param name="shape">The shape</param>
        public void SetInputShape(String inputName, int[] shape)
        {
            using (CvString csInputName = new CvString(inputName))
            using (VectorOfInt vShape = new VectorOfInt(shape))
                DnnInvoke.cveDnnNetSetInputShape(_ptr, csInputName, vShape);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Prepare the network for the chosen backend and target now, so that the first forward pass is not slowed down by it.
        /// </summary>
        public void FinalizeNet()
        {
            DnnInvoke.cveDnnNetFinalizeNet(_ptr);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// What the network prints while it runs
        /// </summary>
        public TracingMode TracingMode
        {
            get
            {
                TracingMode mode = (TracingMode)DnnInvoke.cveDnnNetGetTracingMode(_ptr);
                CvInvoke.CheckError();
                return mode;
            }
            set
            {
                DnnInvoke.cveDnnNetSetTracingMode(_ptr, (int)value);
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// What the network measures while it runs. Get the result with <see cref="GetPerfProfileEntries"/>.
        /// </summary>
        public ProfilingMode ProfilingMode
        {
            get
            {
                ProfilingMode mode = (ProfilingMode)DnnInvoke.cveDnnNetGetProfilingMode(_ptr);
                CvInvoke.CheckError();
                return mode;
            }
            set
            {
                DnnInvoke.cveDnnNetSetProfilingMode(_ptr, (int)value);
                CvInvoke.CheckError();
            }
        }

        /// <summary>
        /// The format of the model that the network was loaded from
        /// </summary>
        public ModelFormat ModelFormat
        {
            get
            {
                ModelFormat mode = (ModelFormat)DnnInvoke.cveDnnNetGetModelFormat(_ptr);
                CvInvoke.CheckError();
                return mode;
            }
        }

        /// <summary>
        /// Get the time that the layers used in the last forward pass, slowest first. Set <see cref="ProfilingMode"/> before the forward pass.
        /// </summary>
        /// <returns>The time of each layer or layer type, depending on <see cref="ProfilingMode"/>. It is empty if profiling is off or if there was no forward pass yet.</returns>
        public PerfProfileEntry[] GetPerfProfileEntries()
        {
            using (VectorOfCvString names = new VectorOfCvString())
            using (VectorOfCvString times = new VectorOfCvString())
            using (VectorOfCvString counts = new VectorOfCvString())
            {
                DnnInvoke.cveDnnNetGetPerfProfile2(_ptr, names, times, counts);
                CvInvoke.CheckError();
                String[] n = names.ToArray();
                String[] t = times.ToArray();
                String[] c = counts.ToArray();
                PerfProfileEntry[] entries = new PerfProfileEntry[n.Length];
                for (int i = 0; i < n.Length; i++)
                    entries[i] = new PerfProfileEntry
                    {
                        Name = n[i],
                        Milliseconds = Double.Parse(t[i], System.Globalization.CultureInfo.InvariantCulture),
                        Count = Int32.Parse(c[i], System.Globalization.CultureInfo.InvariantCulture)
                    };
                return entries;
            }
        }

        internal class DebuggerProxy
        {
            private Net _net;

            public DebuggerProxy(Net net)
            {
                _net = net;
            }

            public String Graph
            {
                get
                {
                    return _net.Dump();
                }
            }
        }
    }

    public static partial class DnnInvoke
    {
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveDnnNetCreate();

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnNetSetInput(IntPtr net, IntPtr blob, IntPtr name, double scaleFactor, ref MCvScalar mean);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnNetForward(IntPtr net, IntPtr outputName, IntPtr output);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnNetForward2(IntPtr net, IntPtr outputBlobs, IntPtr outputName);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnNetForward3(IntPtr net, IntPtr outputBlobs, IntPtr outBlobNames);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnNetRelease(ref IntPtr net);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveDnnNetGetLayerNames(IntPtr net);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveDnnNetGetLayerId(IntPtr net, IntPtr layer);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveDnnNetGetLayerByName(IntPtr net, IntPtr layerName, ref IntPtr sharedPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveDnnNetGetLayerById(IntPtr net, int layerId, ref IntPtr sharedPtr);


        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnNetGetUnconnectedOutLayers(IntPtr net, IntPtr layerIds);
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnNetGetUnconnectedOutLayersNames(IntPtr net, IntPtr layerNames);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern Int64 cveDnnNetGetPerfProfile(IntPtr net, IntPtr timings);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnNetDump(IntPtr net, IntPtr dnnString);
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnNetDumpToFile(IntPtr net, IntPtr path);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnNetEnableKVCache(IntPtr net);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnNetDisableKVCache(IntPtr net);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnNetResetKVCache(IntPtr net);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnNetReserveKVCache(IntPtr net, int maxSequenceLength);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnNetConnect(IntPtr net, IntPtr outPin, IntPtr inPin);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnNetGetLayerShapes(
            IntPtr net,
            IntPtr netInputShapes,
            IntPtr netInputTypes,
            int layerId,
            IntPtr inLayerShapes,
            IntPtr outLayerShapes);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern Int64 cveDnnNetGetFLOPS(
            IntPtr net,
            IntPtr netInputShapes,
            IntPtr netInputTypes);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern Int64 cveDnnNetGetLayerFLOPS(
            IntPtr net,
            int layerId,
            IntPtr netInputShapes,
            IntPtr netInputTypes);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnNetGetLayerTypes(
            IntPtr net,
            IntPtr layerTypes);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveDnnNetGetLayersCount(
            IntPtr net,
            IntPtr layerType);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnNetSetInputShape(
            IntPtr net,
            IntPtr inputName,
            IntPtr shape);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnNetFinalizeNet(
            IntPtr net);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveDnnNetGetTracingMode(
            IntPtr net);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnNetSetTracingMode(
            IntPtr net,
            int mode);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveDnnNetGetProfilingMode(
            IntPtr net);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnNetSetProfilingMode(
            IntPtr net,
            int mode);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveDnnNetGetModelFormat(
            IntPtr net);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveDnnNetGetPerfProfile2(
            IntPtr net,
            IntPtr names,
            IntPtr times,
            IntPtr counts);
    }
}
