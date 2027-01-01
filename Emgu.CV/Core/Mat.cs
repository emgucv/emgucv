//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------

using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using Emgu.Util;
using System.IO;

#if !(UNITY_ANDROID || UNITY_IOS || UNITY_WEBGL || UNITY_STANDALONE || UNITY_WSA || UNITY_EDITOR)
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
#endif

namespace Emgu.CV
{

    /// <summary>
    /// Represents a matrix object in the Emgu CV library, which is used for image processing and computer vision tasks.
    /// </summary>
    /// <remarks>
    /// This class provides a managed wrapper for the OpenCV matrix (cv::Mat) and includes functionality for creating, manipulating, and accessing matrix data.
    /// It supports various constructors for initializing matrices with specific dimensions, data types, and data sources.
    /// Additionally, it implements interfaces for serialization, equality comparison, and input/output array operations.
    /// </remarks>
    /// <example>
    /// <code>
    /// // Example of creating a Mat object
    /// Mat mat = new Mat(100, 100, CvEnum.DepthType.Cv8U, 3);
    /// </code>
    /// </example>
    [Serializable]
    [DebuggerTypeProxy(typeof(Mat.DebuggerProxy))]
#if !(UNITY_ANDROID || UNITY_IOS || UNITY_WEBGL || UNITY_STANDALONE || UNITY_WSA || UNITY_EDITOR)
    [JsonConverter(typeof(Mat.MatJsonConverter))]
    [XmlRoot("opencv_storage")]
#endif
    public partial class Mat : 
        UnmanagedObject, 
        IEquatable<Mat>, 
        IInputOutputArray,
#if !(UNITY_ANDROID || UNITY_IOS || UNITY_WEBGL || UNITY_STANDALONE || UNITY_WSA || UNITY_EDITOR)
        IXmlSerializable,
#endif
        ISerializable
    {
#if !(UNITY_ANDROID || UNITY_IOS || UNITY_WEBGL || UNITY_STANDALONE || UNITY_WSA || UNITY_EDITOR)
        /// <summary>
        /// Class used for Json Serialized the Mat class
        /// </summary>
        internal class MatJsonConverter : JsonConverter<Mat>
        {
            public static Mat ReadMat(ref Utf8JsonReader reader)
            {
                if (reader.TokenType != JsonTokenType.StartObject)
                {
                    throw new JsonException();
                }

                int rows = -1;
                int cols = -1;
                int numberOfChannels = -1;
                CvEnum.DepthType depthType = DepthType.Default;
                byte[] bytes = null;
                while (reader.Read())
                {
                    if (reader.TokenType == JsonTokenType.EndObject)
                    {
                        if (rows <= 0)
                            throw new JsonException("Invalid number of rows");
                        if (cols <= 0)
                            throw new JsonException("Invalid number of columns");
                        if (numberOfChannels <= 0)
                            throw new JsonException("Invalid number of Channels");
                        if (depthType == DepthType.Default)
                            throw new JsonException("Invalid DepthType");
                        if (bytes == null)
                            throw new JsonException("Invalid bytes");
                        Mat m = new Mat(rows, cols, depthType, numberOfChannels);
                        m.Bytes = bytes;
                        return m;
                    }

                    if (reader.TokenType == JsonTokenType.PropertyName)
                    {
                        var propertyName = reader.GetString();
                        reader.Read();
                        switch (propertyName)
                        {
                            case "Rows":
                                rows = reader.GetInt32();
                                break;
                            case "Cols":
                                cols = reader.GetInt32();
                                break;
                            case "DepthType":
                                depthType = (CvEnum.DepthType)reader.GetInt32();
                                break;
                            case "NumberOfChannels":
                                numberOfChannels = reader.GetInt32();
                                break;
                            case "Bytes":
                                bytes = reader.GetBytesFromBase64();
                                break;
                        }
                    }
                }

                throw new JsonException();
            }

            /// <inheritdoc/>
            public override Mat Read(
                ref Utf8JsonReader reader,
                Type typeToConvert,
                JsonSerializerOptions options)
            {
                return ReadMat(ref reader);
            }

            public static void WriteMat(Utf8JsonWriter writer, Mat mat)
            {
                writer.WriteStartObject();
                writer.WriteNumber("Rows", mat.Rows);
                writer.WriteNumber("Cols", mat.Cols);
                writer.WriteNumber("DepthType", (int)mat.Depth);
                writer.WriteNumber("NumberOfChannels", (int)mat.NumberOfChannels);

                writer.WriteBase64String("Bytes", mat.Bytes);
                writer.WriteEndObject();
            }

            /// <inheritdoc/>
            public override void Write(
                Utf8JsonWriter writer,
                Mat mat,
                JsonSerializerOptions options)
            {
                WriteMat(writer, mat);
            }
        }

        /// <summary>
        /// This method is required for XML serialization and returns the XML schema for the <see cref="Mat"/> class.
        /// </summary>
        /// <returns>
        /// Always returns <c>null</c> as the <see cref="Mat"/> class does not utilize a specific XML schema.
        /// </returns>
        public XmlSchema GetSchema() => null;

        private const String _xmlNodeName = "Mat";

        /// <summary>
        /// Writes the current <see cref="Mat"/> object to an <see cref="XmlWriter"/> in OpenCV-style XML format.
        /// </summary>
        /// <param name="writer">The <see cref="XmlWriter"/> to which the <see cref="Mat"/> data will be written.</param>
        /// <remarks>
        /// This method uses OpenCV's <see cref="FileStorage"/> in memory mode to generate XML data for the <see cref="Mat"/> object.
        /// Only the children of the root node in the OpenCV-style XML are written to the provided <see cref="XmlWriter"/>.
        /// If the <see cref="Mat"/> is empty, this method does nothing.
        /// </remarks>
        /// <exception cref="ArgumentNullException">Thrown if the <paramref name="writer"/> is <c>null</c>.</exception>
        public void WriteXml(XmlWriter writer)
        {
            if (this.IsEmpty)
                return;

            //String nodeName = "Mat";
            // 1. Use FileStorage in MEMORY mode to get OpenCV-style XML as a string
            using (var fs = new Emgu.CV.FileStorage(
                       "dummy.xml",
                       Emgu.CV.FileStorage.Mode.Write | Emgu.CV.FileStorage.Mode.Memory,
                       encoding: null))
            {
                // This writes:
                // <opencv_storage><NodeName type_id="opencv-matrix">...</NodeName></opencv_storage>
                fs.Write(this, _xmlNodeName);

                // Get the entire XML text produced by OpenCV
                string rawXml = fs.ReleaseAndGetString();

                // 2. Parse that XML and copy ONLY the children of <opencv_storage>
                var doc = new XmlDocument();
                doc.LoadXml(rawXml);

                XmlElement root = doc.DocumentElement; // <opencv_storage>

                // We’re already inside <opencv_storage> (our class root),
                // so write out just its children (e.g. <Mat> or <CameraMatrix>).
                foreach (XmlNode child in root.ChildNodes)
                {
                    child.WriteTo(writer);
                }
            }
        }

        /// <summary>
        /// Reads the XML representation of the <see cref="Mat"/> object from the specified <see cref="XmlReader"/>.
        /// </summary>
        /// <param name="reader">The <see cref="XmlReader"/> from which the XML data is read.</param>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the XML data cannot be parsed or the <see cref="FileStorage"/> fails to open.
        /// </exception>
        public void ReadXml(XmlReader reader)
        {
            // If element is empty: <opencv_storage />
            if (reader.IsEmptyElement)
            {
                reader.Read();
                
                return;
            }

            // 1. Read inner XML (everything inside <opencv_storage>...</opencv_storage>)
            string innerContent = reader.ReadInnerXml(); // string of child nodes

            // 2. Wrap it back into an <opencv_storage> root so FileStorage can parse it
            string wrappedXml = String.Format("<?xml version=\"1.0\" encoding=\"UTF-8\"?> <opencv_storage>{0}</opencv_storage>", innerContent);

            using (var fs = new Emgu.CV.FileStorage(
                       wrappedXml,
                       Emgu.CV.FileStorage.Mode.Read | Emgu.CV.FileStorage.Mode.Memory | FileStorage.Mode.FormatXml,
                       encoding: null))
            {
                if (!fs.IsOpened)
                    throw new InvalidOperationException("Failed to open FileStorage from XML string.");

                // Get the node and read it into the Mat
                var node = fs.GetNode(_xmlNodeName);

                // Emgu helper to convert FileNode -> Mat 
                node.ReadMat(this);   
                
            }
        }

#endif

        #region Implement ISerializable interface
        /// <summary>
        /// Constructor used to deserialize runtime serialized object
        /// </summary>
        /// <param name="info">The serialization info</param>
        /// <param name="context">The streaming context</param>
        public Mat(SerializationInfo info, StreamingContext context)
           : this()
        {
            DeserializeObjectData(info, context);
        }

        /// <summary>
        /// A function used for runtime deserailization of the object
        /// </summary>
        /// <param name="info">Serialization info</param>
        /// <param name="context">Streaming context</param>
        protected virtual void DeserializeObjectData(SerializationInfo info, StreamingContext context)
        {
            int rows = (int)info.GetValue("Rows", typeof(int));
            int cols = (int)info.GetValue("Cols", typeof(int));
            int depthType = (int)info.GetValue("DepthType", typeof(int));
            int numberOfChannels = (int)info.GetValue("NumberOfChannels", typeof(int));
            Create(rows, cols, (DepthType)depthType, numberOfChannels);
            Bytes = (Byte[])info.GetValue("Bytes", typeof(Byte[]));
        }

        /// <summary>
        /// A function used for runtime serialization of the object
        /// </summary>
        /// <param name="info">Serialization info</param>
        /// <param name="context">streaming context</param>
        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("Rows", Rows);
            info.AddValue("Cols", Cols);
            info.AddValue("DepthType", (int)Depth);
            info.AddValue("NumberOfChannels", NumberOfChannels);
            info.AddValue("Bytes", Bytes);
        }

#endregion

        /// <summary>
        /// Gets or sets the data as byte array.
        /// </summary>
        /// <value>
        /// The bytes.
        /// </value>
        private byte[] Bytes
        {
            get
            {
                if (IsEmpty)
                    return null;
                byte[] data = new byte[Total.ToInt32() * ElementSize];
                /*
                GCHandle handle = GCHandle.Alloc(data, GCHandleType.Pinned);
                MatInvoke.cveMatCopyDataTo(this, handle.AddrOfPinnedObject());
                handle.Free();*/
                CopyTo(data);
                return data;
            }
            set
            {
                /*
                Debug.Assert(value.Length == Total.ToInt32() * ElementSize, String.Format("Invalid byte length, expecting {0} but was {1}", Total.ToInt32() * ElementSize, value.Length));
                GCHandle handle = GCHandle.Alloc(value, GCHandleType.Pinned);
                MatInvoke.cveMatCopyDataFrom(this, handle.AddrOfPinnedObject());
                handle.Free();*/
                SetTo(value);
            }
        }

        /// <summary>
        /// Copy data from this Mat to the managed array
        /// </summary>
        /// <typeparam name="T">The type of managed data array</typeparam>
        /// <param name="data">The managed array where data will be copied to.</param>
        public void CopyTo<T>(T[] data)
        {
            Debug.Assert(Toolbox.SizeOf<T>() * data.Length >= Total.ToInt32() * ElementSize,
               String.Format("Insufficient data size, required at least {0}, but was {1} ", Total.ToInt32() * ElementSize / Toolbox.SizeOf<T>(), data.Length));
            GCHandle handle = GCHandle.Alloc(data, GCHandleType.Pinned);
            MatInvoke.cveMatCopyDataTo(this, handle.AddrOfPinnedObject());
            handle.Free();
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Copy data from managed array to this Mat
        /// </summary>
        /// <typeparam name="T">The type of managed data array</typeparam>
        /// <param name="data">The managed array where data will be copied from</param>
        public void SetTo<T>(T[] data)
        {
            Debug.Assert(data.Length == Total.ToInt32() * ElementSize / Toolbox.SizeOf<T>(), String.Format("Invalid data length, expecting array of size {0} but got array of size {1}", Total.ToInt32() * ElementSize / Toolbox.SizeOf<T>(), data.Length));
            //Debug.Assert(CvInvoke.GetDepthType(typeof(T)) == this.Depth, String.Format("Array type {0} do not match Mat data type {1}.", typeof(T), this.Depth));
            GCHandle handle = GCHandle.Alloc(data, GCHandleType.Pinned);
            MatInvoke.cveMatCopyDataFrom(this, handle.AddrOfPinnedObject());
            handle.Free();
            CvInvoke.CheckError();
        }

        internal bool _needDispose;

        /// <summary>
        /// An object that owns the memory this Mat header points to (for example a CudaHostMem), kept here so it stays alive as long as the header.
        /// </summary>
        internal object _parent;

        internal Mat(IntPtr ptr, bool needDispose, bool useCustomMemAllocator = false)
        {
            _ptr = ptr;
            _needDispose = needDispose;
            /*
            if (useCustomMemAllocator)
            {
               InitActionPtr();
               _memoryAllocator = MatInvoke.cvMatUseCustomAllocator(_ptr, AllocateCallback, DeallocateCallback, _allocateDataActionPtr, _freeDataActionPtr);
            }*/
        }

        /// <summary>
        /// Create an empty cv::Mat
        /// </summary>
        public Mat()
           : this(CvInvoke.CheckError(MatInvoke.cveMatCreate()), true, true)
        {
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Create a mat of the specific type.
        /// </summary>
        /// <param name="rows">Number of rows in a 2D array.</param>
        /// <param name="cols">Number of columns in a 2D array.</param>
        /// <param name="type">Mat element type</param>
        /// <param name="channels">Number of channels</param>
        public Mat(int rows, int cols, CvEnum.DepthType type, int channels)
           : this()
        {
            Create(rows, cols, type, channels);
        }

        /// <summary>
        /// Create a mat of the specific type.
        /// </summary>
        /// <param name="size">Size of the Mat</param>
        /// <param name="type">Mat element type</param>
        /// <param name="channels">Number of channels</param>
        public Mat(Size size, CvEnum.DepthType type, int channels)
           : this(size.Height, size.Width, type, channels)
        {
        }

        /// <summary>
        /// Create a Mat header from existing data
        /// </summary>
        /// <param name="rows">Number of rows in a 2D array.</param>
        /// <param name="cols">Number of columns in a 2D array.</param>
        /// <param name="type">Mat element type</param>
        /// <param name="channels">Number of channels</param>
        /// <param name="data">Pointer to the user data. Matrix constructors that take data and step parameters do not allocate matrix data. Instead, they just initialize the matrix header that points to the specified data, which means that no data is copied. This operation is very efficient and can be used to process external data using OpenCV functions. The external data is not automatically deallocated, so you should take care of it.</param>
        /// <param name="step">Number of bytes each matrix row occupies. The value should include the padding bytes at the end of each row, if any.</param>
        public Mat(int rows, int cols, CvEnum.DepthType type, int channels, IntPtr data, int step)
           : this(CvInvoke.CheckError(MatInvoke.cveMatCreateWithData(rows, cols, CvInvoke.MakeType(type, channels), data, new IntPtr(step))), true, false)
        {
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Create a Mat with any number of dimensions, and allocate its memory. The values are not initialized.
        /// </summary>
        /// <param name="sizes">The size of each dimension</param>
        /// <param name="type">Mat element type</param>
        /// <param name="channels">Number of channels</param>
        public Mat(int[] sizes, CvEnum.DepthType type, int channels)
           : this()
        {
            Create(sizes, type, channels);
        }

        /// <summary>
        /// Create multi-dimension mat using existing data.
        /// </summary>
        /// <param name="sizes">The sizes of each dimension</param>
        /// <param name="type">The type of data</param>
        /// <param name="data">The pointer to the unmanaged data</param>
        /// <param name="steps">The steps</param>
        public Mat(int[] sizes, CvEnum.DepthType type, IntPtr data, IntPtr[] steps = null)
           : this(MatInvoke.cveMatCreateMultiDimWithData(sizes, type, data, steps), true, false)
        {
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Create a Mat header from existing data
        /// </summary>
        /// <param name="size">Size of the Mat</param>
        /// <param name="type">Mat element type</param>
        /// <param name="channels">Number of channels</param>
        /// <param name="data">Pointer to the user data. Matrix constructors that take data and step parameters do not allocate matrix data. Instead, they just initialize the matrix header that points to the specified data, which means that no data is copied. This operation is very efficient and can be used to process external data using OpenCV functions. The external data is not automatically deallocated, so you should take care of it.</param>
        /// <param name="step">Number of bytes each matrix row occupies. The value should include the padding bytes at the end of each row, if any.</param>
        public Mat(Size size, CvEnum.DepthType type, int channels, IntPtr data, int step)
           : this(size.Height, size.Width, type, channels, data, step)
        {
        }

        /// <summary>
        /// Load the Mat from file
        /// </summary>
        /// <param name="fileName">The name of the file</param>
        /// <param name="loadType">File loading method</param>
#if NET5_0_OR_GREATER
        [UnconditionalSuppressMessage("Trimming", "IL2026",
            Justification = "NativeMatFileIO.ReadFileToMat is only reached here as a narrow platform-specific (iOS/macOS PNG) or Unicode-path fallback. If reflection-discovered readers are trimmed away, ReadFileToMat simply returns false and this constructor throws a clear ArgumentException instead of behaving unpredictably.")]
#endif
        public Mat(String fileName, CvEnum.ImreadModes loadType = ImreadModes.ColorBgr)
           : this(CvInvoke.CheckError(MatInvoke.cveMatCreate()), true, false)
        {
            CvInvoke.CheckError();

            FileInfo fi = new FileInfo(fileName);
            if (!fi.Exists)
            {
                throw new ArgumentException(String.Format("File {0} do not exist", fileName));
            }

            String extension = fi.Extension.ToLower();

            //Open CV's libpng doesn't seem to be able to handle png in iOS
            //Use CGImage to load png
            if (extension.Equals(".png") &&
                (Emgu.Util.Platform.OperationSystem == Emgu.Util.Platform.OS.IOS ||
                 Emgu.Util.Platform.OperationSystem == Emgu.Util.Platform.OS.MacOS))
            {
                bool success = Emgu.CV.NativeMatFileIO.ReadFileToMat(fileName, this, loadType);
                if (success)
                    return;
            }

            using (CvString s = new CvString(fileName))
            {
                CvInvoke.cveImread(s, loadType, this);
                CvInvoke.CheckError();

                if (this.IsEmpty) //failed to load in the first attempt
                {
                    //try again to see if this is a Unicode issue in the file name. 
                    //Work around for Open CV ticket:
                    //https://github.com/Itseez/opencv/issues/4292
                    //https://github.com/Itseez/opencv/issues/4866

                    byte[] raw = File.ReadAllBytes(fileName);
                    CvInvoke.Imdecode(raw, loadType, this);

                    if (IsEmpty)
                    {
                        //try again to load with Native implementation
                        bool success = Emgu.CV.NativeMatFileIO.ReadFileToMat(fileName, this, loadType);
                        if (!success)
                            throw new ArgumentException(String.Format("Unable to decode file: {0}", fileName));
                    }
                }
            }
        }

        /// <summary>
        /// Create a mat header for the specific ROI
        /// </summary>
        /// <param name="mat">The mat where the new Mat header will share data from</param>
        /// <param name="roi">The region of interest</param>
        public Mat(Mat mat, Rectangle roi)
           : this(CvInvoke.CheckError(MatInvoke.cveMatCreateFromRect(mat.Ptr, ref roi)), true, true)
        {
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Create a mat header for the specific ROI
        /// </summary>
        /// <param name="mat">The mat where the new Mat header will share data from</param>
        /// <param name="rowRange">The region of interest</param>
        /// <param name="colRange">The region of interest</param>
        public Mat(Mat mat, Emgu.CV.Structure.Range rowRange, Emgu.CV.Structure.Range colRange)
           : this(CvInvoke.CheckError(MatInvoke.cveMatCreateFromRange(mat.Ptr, ref rowRange, ref colRange)), true, true)
        {
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Convert this Mat to UMat
        /// </summary>
        /// <param name="access">Access type</param>
        /// <param name="usageFlags">Usage flags</param>
        /// <returns>The UMat</returns>
        public UMat GetUMat(CvEnum.AccessType access, UMat.Usage usageFlags = UMat.Usage.Default)
        {
            IntPtr ptr = MatInvoke.cveMatGetUMat(Ptr, access, usageFlags);
            CvInvoke.CheckError();
            return new UMat(ptr, true);
        }

        /// <summary>
        /// Allocates new array data if needed.
        /// </summary>
        /// <param name="rows">New number of rows.</param>
        /// <param name="cols">New number of columns.</param>
        /// <param name="type">New matrix element depth type.</param>
        /// <param name="channels">New matrix number of channels</param>
        public void Create(int rows, int cols, CvEnum.DepthType type, int channels)
        {
            MatInvoke.cveMatCreateData(_ptr, rows, cols, CvInvoke.MakeType(type, channels));
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Allocates new array data with any number of dimensions if needed.
        /// </summary>
        /// <param name="sizes">The new size of each dimension</param>
        /// <param name="type">New matrix element depth type.</param>
        /// <param name="channels">New matrix number of channels</param>
        public void Create(int[] sizes, CvEnum.DepthType type, int channels)
        {
            MatInvoke.cveMatCreateMultiDimData(_ptr, sizes.Length, sizes, type, channels);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// The size of this matrix
        /// </summary>
        public Size Size
        {
            get
            {
                Size s = new Size();
                MatInvoke.cveMatGetSize(_ptr, ref s);
                CvInvoke.CheckError();
                return s;
            }
        }

        /// <summary>
        /// The number of rows
        /// </summary>
        public int Rows
        {
            get
            {
                return Size.Height;
            }
        }

        /// <summary>
        /// The number of columns
        /// </summary>
        public int Cols
        {
            get
            {
                return Size.Width;
            }
        }

        /// <summary>
        /// Get a pointer to the raw data given the specific index
        /// </summary>
        /// <param name="index">The index to the Mat data</param>
        /// <returns>A pointer to the raw data given the specific index</returns>
        public IntPtr GetDataPointer(params int[] index)
        {
            if (index.Length == 0)
                return DataPointer;
            int[] indices = new int[Dims];
            Array.Copy(index, indices, index.Length);
            GCHandle handle = GCHandle.Alloc(indices, GCHandleType.Pinned);
            IntPtr result = MatInvoke.cveMatGetDataPointer2(Ptr, handle.AddrOfPinnedObject());
            handle.Free();
            CvInvoke.CheckError();
            return result;
        }

        /// <summary>
        /// Get a copy of the data values as an array
        /// </summary>
        /// <param name="multiDimensional">If true, a multi-dimensional array is returned, shaped [rows, cols] with a trailing [channels] dimension for multi-channel data (e.g. byte[,,] for a color image). If false, a flat one-dimensional array is returned.</param>
        /// <returns>A copy of the data values as an array</returns>
        public Array GetData(bool multiDimensional = true)
        {
            if (IsEmpty)
                return null;

            Type t = CvInvoke.GetDepthType(this.Depth);
            if (t == null)
                return null;

            Array array;
            int byteSize = this.Total.ToInt32() * this.ElementSize;

            if (multiDimensional)
            {
                int[] dim = this.SizeOfDimension;
                int numberOfChannels = this.NumberOfChannels;
                if (numberOfChannels == 1)
                    array = Array.CreateInstance(t, dim);
                else
                {
                    int[] newDim = new int[dim.Length + 1];
                    Array.Copy(dim, newDim, dim.Length);
                    newDim[newDim.Length - 1] = numberOfChannels;
                    array = Array.CreateInstance(t, newDim);
                }
            }
            else
            {
                int len = byteSize / Marshal.SizeOf(t);
                array = Array.CreateInstance(t, len);
            }

            GCHandle handle = GCHandle.Alloc(array, GCHandleType.Pinned);
            if (this.IsContinuous)
            {
                // Special Mat that hold none-image data.
                // e.g. inference results from DNN
                CvInvoke.cveMemcpy(handle.AddrOfPinnedObject(), DataPointer, byteSize);
            }
            else if (this.Width > 0 && this.Height > 0 && this.Dims <= 3)
            {
                // Typical Mat holding image data
                using (Mat dst = new Mat(
                           this.Size,
                           this.Depth,
                           this.NumberOfChannels,
                           handle.AddrOfPinnedObject(),
                           byteSize / Height))
                {
                    this.CopyTo(dst);
                }
            }
            else
            {
                throw new Exception("Unable to convert into Data object. Mat is neither continues, or matching a known Mat format.");
            }

            handle.Free();
            return array;
        }

        /// <summary>
        /// Gets the binary data from the specific indices.
        /// </summary>
        /// <param name="indices">The indices.</param>
        /// <returns>The raw data in byte</returns>
        /// <exception cref="System.NotImplementedException">Indices of length more than 2 is not implemented</exception>
        public byte[] GetRawData(params int[] indices)
        {
            switch (indices.Length)
            {
                case 0:
                    return Bytes;
                case 1:
                    if (IsEmpty)
                        return null;
                    int row = indices[0];

                    byte[] data = new byte[Cols * ElementSize];
                    GCHandle handle = GCHandle.Alloc(data, GCHandleType.Pinned);
                    using (Mat matRow = Row(row))
                    using (Mat m = new Mat(1, Cols, Depth, NumberOfChannels, handle.AddrOfPinnedObject(), Cols * ElementSize))
                    {
                        matRow.CopyTo(m);
                    }
                    handle.Free();
                    return data;
                case 2:
                    if (IsEmpty)
                        return null;
                    int rowIdx = indices[0];
                    int colIdx = indices[1];

                    byte[] rawData = new byte[ElementSize];
                    Marshal.Copy(new IntPtr(DataPointer.ToInt64() + rowIdx * Step + colIdx * rawData.Length), rawData, 0, rawData.Length);
                    return rawData;

                default:
                    throw new NotImplementedException(String.Format("GetRawData with indices size {0} is not implemented", indices.Length));
            }

        }

        /// <summary>
        /// Step
        /// </summary>
        public int Step
        {
            get
            {
                int result = (int)MatInvoke.cveMatGetStep(_ptr);
                CvInvoke.CheckError();
                return result;
            }
        }


        /// <summary>
        /// The size of the elements in this matrix
        /// </summary>
        public int ElementSize
        {
            get
            {
                int result = MatInvoke.cveMatGetElementSize(_ptr);
                CvInvoke.CheckError();
                return result;
            }
        }

        /// <summary>
        /// Copy the data in this cv::Mat to an output array
        /// </summary>
        /// <param name="m">The output array to copy to</param>
        /// <param name="mask">Operation mask. Its non-zero elements indicate which matrix elements need to be copied.</param>
        public void CopyTo(IOutputArray m, IInputArray mask = null)
        {
            using (OutputArray oaM = m.GetOutputArray())
            using (InputArray iaMask = mask == null ? InputArray.GetEmpty() : mask.GetInputArray())
                MatInvoke.cveMatCopyTo(Ptr, oaM, iaMask);
            CvInvoke.CheckError();
        }

        internal class MatWithHandle : Mat
        {
            private GCHandle _handle;

            public MatWithHandle(GCHandle handle, Size s, DepthType dt, int channels, int step)
               : base(s, dt, channels, handle.AddrOfPinnedObject(), step)
            {
                _handle = handle;
            }

            protected override void ReleaseManagedResources()
            {
                base.ReleaseManagedResources();
                _handle.Free();
            }
        }

        /*
        internal static MatWithHandle PrepareArrayForCopy(DepthType dt, Size s, int channels, Array data)
        {
           int dimension = data.Rank;
           int length0 = data.GetLength(0);
           if (dimension == 1)
           {
              if (data is byte[])
              {
                 int elementSize =
                 (dt == DepthType.Cv64F)
                    ? 8
                    : (dt == DepthType.Cv32S || dt == DepthType.Cv32F)
                       ? 4
                       : (dt == DepthType.Cv16S || dt == DepthType.Cv16U)
                          ? 2
                          : 1;
                 if (length0 != s.Width * s.Height * channels * elementSize)
                    throw new Exception(String.Format(
                       "The total length of data ({0} bytes) does not match that of the Mat ({1} bytes)",
                       length0, s.Width * s.Height * channels * elementSize));
              }
              else if (length0 != s.Width * s.Height * channels)
                 throw new Exception(String.Format(
                    "The total length of data ({0}) does not match that of the Mat ({1})",
                    length0, s.Width * s.Height * channels));
           }
           else //dimension > 1
           {
              if (length0 != s.Height)
                 throw new Exception(String.Format(
                    "The number of rows in data ({0}) does not match that of the Mat ({1})",
                    length0, s.Height));

              if (data.GetLength(1) != s.Width)
                 throw new Exception(String.Format(
                    "The number of cols in data ({0}) does not match that of the Mat ({1})",
                    data.GetLength(1), s.Width));

              if (dimension == 2 && (channels != 1))
              {
                 throw new Exception(String.Format(
                    "A 3 dimension data array is required for Mat that contains {0} channels", channels));
              }

              if (dimension == 3)
              {
                 if (data.GetLength(2) != channels)
                    throw new Exception(
                       String.Format(
                          "The size of the 3rd dimension in data ({0}) does not match that of the number of channels of the Mat ({1})",
                          data.GetLength(2), channels));
              }
              else if (dimension > 3)
              {
                 throw new Exception(String.Format("The dimension of the data ({0}) is too high.", dimension));
              }
           }

           int step;
           if ((data is double[] || data is double[,] || data is double[, ,]) && dt == DepthType.Cv64F)
           {
              step = sizeof(double) * s.Width * channels;
           }
           else if ((data is byte[] || data is byte[,] || data is byte[, ,]) && dt == DepthType.Cv8U)
           {
              step = sizeof(byte) * s.Width * channels;
           }
           else if ((data is float[] || data is float[,] || data is float[, ,]) && dt == DepthType.Cv32F)
           {
              step = sizeof(float) * s.Width * channels;
           }
           else if ((data is int[] || data is int[,] || data is int[, ,]) && dt == DepthType.Cv32S)
           {
              step = sizeof(int) * s.Width * channels;
           }
           else if ((data is UInt16[] || data is UInt16[,] || data is UInt16[, ,]) && dt == DepthType.Cv16U)
           {
              step = sizeof(UInt16) * s.Width * channels;
           }
           else if ((data is Int16[] || data is Int16[,] || data is Int16[, ,]) && dt == DepthType.Cv16S)
           {
              step = sizeof(Int16) * s.Width * channels;
           }
           else
           {
              throw new Exception(String.Format("The type of data doesn't match the type of the Mat ({0}).", dt));
           }

           GCHandle handle = GCHandle.Alloc(data, GCHandleType.Pinned);
           return new MatWithHandle(handle, s, dt, channels, step);
        }

        /// <summary>
        /// Copies the values of the Mat to <paramref name="data"/>.
        /// </summary>
        /// <param name="data">The data storage, must match the size of the Mat</param>
        public void CopyTo(Array data)
        {
           if (IsEmpty)
           {
              throw new Exception("The Mat is empty");
           }

           using (MatWithHandle m = PrepareArrayForCopy(Depth, Size, NumberOfChannels, data))
              CopyTo(m);
        }*/

        /// <summary>
        /// Converts an array to another data type with optional scaling.
        /// </summary>
        /// <param name="m">Output matrix; if it does not have a proper size or type before the operation, it is reallocated.</param>
        /// <param name="rtype">Desired output matrix type or, rather, the depth since the number of channels are the same as the input has; if rtype is negative, the output matrix will have the same type as the input.</param>
        /// <param name="alpha">Optional scale factor.</param>
        /// <param name="beta">Optional delta added to the scaled values.</param>
        public void ConvertTo(IOutputArray m, CvEnum.DepthType rtype, double alpha = 1.0, double beta = 0.0)
        {
            using (OutputArray oaM = m.GetOutputArray())
                MatInvoke.cveMatConvertTo(Ptr, oaM, rtype, alpha, beta);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Changes the shape and/or the number of channels of a 2D matrix without copying the data.
        /// </summary>
        /// <param name="cn">New number of channels. If the parameter is 0, the number of channels remains the same.</param>
        /// <param name="rows">New number of rows. If the parameter is 0, the number of rows remains the same.</param>
        /// <returns>A new mat header that has different shape</returns>
        public Mat Reshape(int cn, int rows = 0)
        {
            IntPtr ptr = MatInvoke.cveMatReshape(Ptr, cn, rows);
            CvInvoke.CheckError();
            return new Mat(ptr, true, false);
        }

        /// <summary>
        /// Changes the shape and/or the number of channels of a matrix without copying the data.
        /// </summary>
        /// <param name="cn">New number of channels. If the parameter is 0, the number of channels remains the same.</param>
        /// <param name="newDims">Array with new matrix size by all dimensions. If some sizes are zero, the original sizes in those dimensions are presumed.</param>
        /// <returns>A new mat header that has different shape</returns>
        public Mat Reshape(int cn, int[] newDims)
        {
            GCHandle handle = GCHandle.Alloc(newDims, GCHandleType.Pinned);
            IntPtr ptr;
            try
            {
                ptr = MatInvoke.cveMatReshape2(Ptr, cn, newDims.Length, handle.AddrOfPinnedObject());
            }
            finally
            {
                handle.Free();
            }
            CvInvoke.CheckError();
            return new Mat(ptr, true, false);
        }

        /// <summary>
        /// Release all the unmanaged memory associated with this object.
        /// </summary>
        protected override void DisposeObject()
        {
            if (_needDispose && _ptr != IntPtr.Zero)
                MatInvoke.cveMatRelease(ref _ptr);

            //base.DisposeObject();

        }

        /// <summary>
        /// Pointer to the InputArray
        /// </summary>
        /// <returns>The input array</returns>
        public InputArray GetInputArray()
        {
            return new InputArray(MatInvoke.cveInputArrayFromMat(_ptr), this);
        }

        /// <summary>
        /// Pointer to the OutputArray
        /// </summary>
        /// <returns>The output array</returns>
        public OutputArray GetOutputArray()
        {
            return new OutputArray(MatInvoke.cveOutputArrayFromMat(_ptr), this);
        }

        /// <summary>
        /// Pointer to the InputOutputArray
        /// </summary>
        /// <returns>The input output array</returns>
        public InputOutputArray GetInputOutputArray()
        {
            return new InputOutputArray(MatInvoke.cveInputOutputArrayFromMat(_ptr), this);
        }


        /// <summary>
        /// Get the width of the mat
        /// </summary>
        public int Width
        {
            get
            {
                return Size.Width;
            }
        }

        /// <summary>
        /// Get the height of the mat.
        /// </summary>
        public int Height
        {
            get
            {
                return Size.Height;
            }
        }

        /// <summary>
        /// Get the minimum and maximum value across all channels of the mat
        /// </summary>
        /// <returns>The range that contains the minimum and maximum values</returns>
        public RangeF GetValueRange()
        {
            double minVal = 0, maxVal = 0;
            Point minLoc = new Point(), maxLoc = new Point();
            if (NumberOfChannels == 1)
            {
                CvInvoke.MinMaxLoc(this, ref minVal, ref maxVal, ref minLoc, ref maxLoc);
            }
            else
            {
                using (Mat tmp = Reshape(1))
                {
                    CvInvoke.MinMaxLoc(tmp, ref minVal, ref maxVal, ref minLoc, ref maxLoc);
                }
            }
            return new RangeF((float)minVal, (float)maxVal);
        }

        internal static DepthType GetDepthTypeFromArray(Array data)
        {
            int dimension = data.Rank;

            if (dimension == 1)
            {
                return
                   data is byte[]
                      ? DepthType.Cv8U
                      : data is UInt16[]
                         ? DepthType.Cv16U
                         : data is Int16[]
                            ? DepthType.Cv16S
                            : data is float[]
                               ? DepthType.Cv32F
                               : data is int[]
                                  ? DepthType.Cv32S
                                  : data is double[]
                                     ? DepthType.Cv64F
                                     : DepthType.Default;
            }
            else if (dimension == 2)
            {
                return
                   data is byte[,]
                      ? DepthType.Cv8U
                      : data is UInt16[,]
                         ? DepthType.Cv16U
                         : data is Int16[,]
                            ? DepthType.Cv16S
                            : data is float[,]
                               ? DepthType.Cv32F
                               : data is int[,]
                                  ? DepthType.Cv32S
                                  : data is double[,]
                                     ? DepthType.Cv64F
                                     : DepthType.Default;
            }
            else if (dimension == 3)
            {
                return
                   data is byte[,,]
                      ? DepthType.Cv8U
                      : data is UInt16[,,]
                         ? DepthType.Cv16U
                         : data is Int16[,,]
                            ? DepthType.Cv16S
                            : data is float[,,]
                               ? DepthType.Cv32F
                               : data is int[,,]
                                  ? DepthType.Cv32S
                                  : data is double[,,]
                                     ? DepthType.Cv64F
                                     : DepthType.Default;
            }
            else
            {
                return DepthType.Default;
            }

        }

        /*
        /// <summary>
        /// Copies the values of the <paramref name="data"/> to Mat.
        /// </summary>
        /// <param name="data">The data storage, must match the size of the Mat</param>
        public void SetTo(Array data)
        {
           if (IsEmpty)
           {
              int dimension = data.Rank;

              DepthType dt = GetDepthTypeFromArray(data);
              if (dt == DepthType.Default)
                 throw new Exception("The specific data type is not supported.");

              if (dimension == 1)
              {
                 this.Create(data.GetLength(0), 1, dt, 1);
              } else if (dimension == 2)
              {
                 this.Create(data.GetLength(0), data.GetLength(1), dt, 1);
              } else if (dimension == 3)
              {
                 this.Create(data.GetLength(0), data.GetLength(1), dt, 1);
              }
              else
              {
                 throw new Exception("The Mat has to be pre-allocated");
              } 
           }

           using (MatWithHandle m = PrepareArrayForCopy(Depth, Size, NumberOfChannels, data))
              m.CopyTo(this);
        }*/

        /// <summary>
        /// Set the mat to the specific value
        /// </summary>
        /// <param name="value">The value to set to</param>
        /// <param name="mask">Optional mask</param>
        public void SetTo(MCvScalar value, IInputArray mask = null)
        {
            //using (ScalarArray ia = new ScalarArray(value))
            //{
            //    SetTo(ia, mask);
            //}
            using (InputArray iaMask = mask == null ? InputArray.GetEmpty() : mask.GetInputArray())
                MatInvoke.cveMatSetToScalar(Ptr, ref value, iaMask);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Set the mat to the specific value
        /// </summary>
        /// <param name="value">The value to set to</param>
        /// <param name="mask">Optional mask</param>
        public void SetTo(IInputArray value, IInputArray mask = null)
        {
            using (InputArray iaValue = value.GetInputArray())
            using (InputArray iaMask = mask == null ? InputArray.GetEmpty() : mask.GetInputArray())
                MatInvoke.cveMatSetTo(Ptr, iaValue, iaMask);
            CvInvoke.CheckError();
        }

        /// <summary>
        /// Returns an identity matrix of the specified size and type.
        /// </summary>
        /// <param name="rows">Number of rows.</param>
        /// <param name="cols">Number of columns.</param>
        /// <param name="type">Mat element type</param>
        /// <param name="channels">Number of channels</param>
        /// <returns>An identity matrix of the specified size and type.</returns>
        public static Mat Eye(int rows, int cols, CvEnum.DepthType type, int channels)
        {
            Mat m = new Mat();
            MatInvoke.cveMatEye(rows, cols, CvInvoke.MakeType(type, channels), m.Ptr);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Extracts a diagonal from a matrix. The method makes a new header for the specified matrix diagonal. The new matrix is represented as a single-column matrix. Similarly to Mat::row and Mat::col, this is an O(1) operation.
        /// </summary>
        /// <param name="d">Index of the diagonal, with the following values: d=0 is the main diagonal; d &lt; 0 is a diagonal from the lower half. For example, d=-1 means the diagonal is set immediately below the main one; d &gt; 0 is a diagonal from the upper half. For example, d=1 means the diagonal is set immediately above the main one.</param>
        /// <returns>A diagonal from a matrix</returns>
        public Mat Diag(int d = 0)
        {
            Mat m = new Mat();
            MatInvoke.cveMatDiag(Ptr, d, m);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Transposes a matrix.
        /// </summary>
        /// <returns>The transposes of the matrix.</returns>
        public Mat T()
        {
            Mat m = new Mat();
            MatInvoke.cveMatT(Ptr, m);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Returns a zero array of the specified size and type.
        /// </summary>
        /// <param name="rows">Number of rows.</param>
        /// <param name="cols">Number of columns.</param>
        /// <param name="type">Mat element type</param>
        /// <param name="channels">Number of channels</param>
        /// <returns>A zero array of the specified size and type.</returns>
        public static Mat Zeros(int rows, int cols, CvEnum.DepthType type, int channels)
        {
            Mat m = new Mat();
            MatInvoke.cveMatZeros(rows, cols, CvInvoke.MakeType(type, channels), m.Ptr);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Returns an array of all 1's of the specified size and type.
        /// </summary>
        /// <param name="rows">Number of rows.</param>
        /// <param name="cols">Number of columns.</param>
        /// <param name="type">Mat element type</param>
        /// <param name="channels">Number of channels</param>
        /// <returns>An array of all 1's of the specified size and type.</returns>
        public static Mat Ones(int rows, int cols, CvEnum.DepthType type, int channels)
        {
            Mat m = new Mat();
            MatInvoke.cveMatOnes(rows, cols, CvInvoke.MakeType(type, channels), m.Ptr);
            CvInvoke.CheckError();
            return m;
        }

        /// <summary>
        /// Returns the min / max location and values for the image
        /// </summary>
        /// <param name="maxLocations">The maximum locations for each channel </param>
        /// <param name="maxValues">The maximum values for each channel</param>
        /// <param name="minLocations">The minimum locations for each channel</param>
        /// <param name="minValues">The minimum values for each channel</param>
        public void MinMax(out double[] minValues, out double[] maxValues, out Point[] minLocations, out Point[] maxLocations)
        {
            CvInvoke.MinMax(this, out minValues, out maxValues, out minLocations, out maxLocations);
        }

        /// <summary>
        /// Creates a matrix header for the specified matrix row.
        /// </summary>
        /// <param name="y">A 0-based row index.</param>
        /// <returns>A matrix header for the specified matrix row.</returns>
        public Mat Row(int y)
        {
            return new Mat(this, new Emgu.CV.Structure.Range(y, y + 1), Emgu.CV.Structure.Range.All);
        }

        /// <summary>
        /// Creates a matrix header for the specified matrix column.
        /// </summary>
        /// <param name="x">A 0-based column index.</param>
        /// <returns>A matrix header for the specified matrix column.</returns>
        public Mat Col(int x)
        {
            return new Mat(this, Emgu.CV.Structure.Range.All, new Emgu.CV.Structure.Range(x, x + 1));
        }

        /// <summary>
        /// Save this image to the specific file. 
        /// </summary>
        /// <param name="fileName">The name of the file to be saved to</param>
        /// <remarks>The image format is chosen depending on the filename extension, see cvLoadImage. Only 8-bit single-channel or 3-channel (with 'BGR' channel order) images can be saved using this function. If the format, depth or channel order is different, use cvCvtScale and cvCvtColor to convert it before saving, or use universal cvSave to save the image to XML or YAML format.</remarks>
#if NET5_0_OR_GREATER
        [UnconditionalSuppressMessage("Trimming", "IL2026",
            Justification = "NativeMatFileIO.WriteMatToFile is only reached here as a fallback when CvInvoke.Imwrite fails or throws. If reflection-discovered writers are trimmed away, WriteMatToFile simply returns false and the original exception is rethrown instead of behaving unpredictably.")]
#endif
        public void Save(string fileName)
        {
            //bool opencvSaveSuccess = true;
            Exception e = null;
            try
            {
                //save the image using OpenCV
                if (!CvInvoke.Imwrite(fileName, this))
                {
                    e = new Exception("Unable to save image");
                }
            }
            catch (Exception excpt)
            {
                e = excpt;
            }

            if (e != null)
            {
                //try to load with Native implementation
                if (Emgu.CV.NativeMatFileIO.WriteMatToFile(this, fileName))
                    return;

                throw e;
            }
        }

        /// <summary>
        /// Make a clone of the current Mat
        /// </summary>
        /// <returns>A clone of the current Mat</returns>
        public Mat Clone()
        {
            Mat c = new Mat();
            CopyTo(c);
            return c;
        }

        /// <summary> 
        /// Split current Image into an array of gray scale images where each element 
        /// in the array represent a single color channel of the original image
        /// </summary>
        /// <returns> 
        /// An array of gray scale images where each element in the array represent a single color channel of the original image 
        /// </returns>
        public Mat[] Split()
        {
            Mat[] mats = new Mat[NumberOfChannels];
            Size s = this.Size;
            DepthType d = this.Depth;
            for (int i = 0; i < mats.Length; i++)
            {
                mats[i] = new Mat(s, d, 1);
            }
            using (VectorOfMat vm = new VectorOfMat(mats))
            {
                CvInvoke.Split(this, vm);
            }
            return mats;
        }

        /// <summary>
        /// Compares two Mats and check if they are equal
        /// </summary>
        /// <param name="other">The other mat to compare with</param>
        /// <returns>True if the two Mats are equal</returns>
        public bool Equals(Mat other)
        {
            if (other == null)
                return false;
            if (!(Size.Equals(other.Size) && NumberOfChannels == other.NumberOfChannels && Depth == other.Depth))
                return false;

            using (Mat cmpResult = new Mat())
            {
                CvInvoke.Compare(this, other, cmpResult, CmpType.NotEqual);
                using (Mat reshaped = cmpResult.Reshape(1))
                    return CvInvoke.CountNonZero(reshaped) == 0;
            }
        }

        /// <summary>
        /// Computes a dot-product of two vectors.
        /// </summary>
        /// <param name="m">Another dot-product operand</param>
        /// <returns>The dot-product of two vectors.</returns>
        public double Dot(IInputArray m)
        {
            double result;
            using (InputArray iaM = m.GetInputArray())
                result = MatInvoke.cveMatDot(Ptr, iaM);
            CvInvoke.CheckError();
            return result;
        }

        /// <summary>
        /// Computes a cross-product of two 3-element vectors.
        /// </summary>
        /// <param name="m">Another cross-product operand.</param>
        /// <returns>Cross-product of two 3-element vectors.</returns>
        public Mat Cross(IInputArray m)
        {
            Mat result = new Mat();
            using (InputArray iaM = m.GetInputArray())
                MatInvoke.cveMatCross(Ptr, iaM, result);
            CvInvoke.CheckError();
            return result;
        }

        /// <summary>
        /// Get an array of the size of the dimensions. e.g. if the mat is 9x10x11, the array of {9, 10, 11} will be returned.
        /// </summary>
        public int[] SizeOfDimension
        {
            get
            {
                int[] sizes = new int[Dims];
                GCHandle handle = GCHandle.Alloc(sizes, GCHandleType.Pinned);
                try
                {
                    MatInvoke.cveMatGetSizeOfDimension(_ptr, handle.AddrOfPinnedObject());
                    CvInvoke.CheckError();
                }
                finally
                {
                    handle.Free();
                }
                return sizes;
            }
        }

#if UNSAFE_ALLOWED
        /// <summary>
        /// Returns a memory span that wraps the underlying memory buffer.
        /// </summary>
        /// <param name="size">The size of the Span. If it is less than or equals to 0, the full span is used.</param>
        /// <typeparam name="T">The type of the elements in the span.</typeparam>
        /// <returns>A memory span that wraps the underlying memory buffer.</returns>
        public Span<T> GetSpan<T>(int size = 0) where T : struct
        {
            if (!IsContinuous)
                throw new NotSupportedException(
                    "To create a Span, the Mat's memory must be continuous. This Mat does not use continuous memory.");
            
            int maxSize = this.Total.ToInt32() * this.ElementSize / Marshal.SizeOf<T>();
            if (size <= 0)
            {
                size = maxSize;
            } else if (size > maxSize)
            {
                throw new NotSupportedException(
                    String.Format("The maximum size allowed for this Mat is {0}", maxSize));
            }

            unsafe
            {
                return new Span<T>(this.DataPointer.ToPointer(), size);
            }

        }
#endif


        #region Operator overload

        /// <summary>
        /// Perform an element wise AND operation on the two mats
        /// </summary>
        /// <param name="mat1">The first mat to AND</param>
        /// <param name="mat2">The second mat to AND</param>
        /// <returns>The result of the AND operation</returns>
        public static Mat operator &(Mat mat1, Mat mat2)
        {
            Mat m = new Mat();
            CvInvoke.BitwiseAnd(mat1, mat2, m);
            return m;
        }

        /// <summary>
        /// Perform an element wise AND operation using a mat and a scalar
        /// </summary>
        /// <param name="mat1">The first image to AND</param>
        /// <param name="val">The value to AND</param>
        /// <returns>The result of the AND operation</returns>
        public static Mat operator &(Mat mat1, double val)
        {
            using (ScalarArray saVal = new ScalarArray(val))
            {
                Mat m = new Mat();
                CvInvoke.BitwiseAnd(mat1, saVal, m);
                return m;
            }
        }


        /// <summary>
        /// Perform an element wise AND operation using a mat and a color
        /// </summary>
        /// <param name="mat1">The first mat to AND</param>
        /// <param name="val">The value to AND</param>
        /// <returns>The result of the AND operation</returns>
        public static Mat operator &(double val, Mat mat1)
        {
            return mat1 & val;
        }

        /// <summary>
        /// Perform an element wise AND operation using a mat and a scalar
        /// </summary>
        /// <param name="mat1">The first mat to AND</param>
        /// <param name="val">The value to AND</param>
        /// <returns>The result of the AND operation</returns>
        public static Mat operator &(Mat mat1, MCvScalar val)
        {
            using (ScalarArray saVal = new ScalarArray(val))
            {
                Mat m = new Mat();
                CvInvoke.BitwiseAnd(mat1, saVal, m);
                return m;
            }
        }

        /// <summary>
        /// Perform an element wise AND operation using a mat and a scalar
        /// </summary>
        /// <param name="mat1">The first mat to AND</param>
        /// <param name="val">The scalar to AND</param>
        /// <returns>The result of the AND operation</returns>
        public static Mat operator &(MCvScalar val, Mat mat1)
        {
            return mat1 & val;
        }

        /// <summary> Perform an element wise OR operation with another mat and return the result</summary>
        /// <param name="mat1">The first mat to apply bitwise OR operation</param>
        /// <param name="mat2">The second mat to apply bitwise OR operation</param>
        /// <returns> The result of the OR operation</returns>
        public static Mat operator |(Mat mat1, Mat mat2)
        {
            Mat m = new Mat();
            CvInvoke.BitwiseOr(mat1, mat2, m);
            return m;
        }

        /// <summary> 
        /// Perform an binary OR operation with some value
        /// </summary>
        /// <param name="mat1">The mat to OR</param>
        /// <param name="val"> The color to OR</param>
        /// <returns> The result of the OR operation</returns>
        public static Mat operator |(Mat mat1, double val)
        {
            using (ScalarArray saVal = new ScalarArray(val))
            {
                Mat m = new Mat();
                CvInvoke.BitwiseOr(mat1, saVal, m);
                return m;
            }
        }

        /// <summary> 
        /// Perform an binary OR operation with some color
        /// </summary>
        /// <param name="mat1">The mat to OR</param>
        /// <param name="val"> The color to OR</param>
        /// <returns> The result of the OR operation</returns>
        public static Mat operator |(double val, Mat mat1)
        {
            return mat1 | val;
        }

        /// <summary> 
        /// Perform an binary OR operation with some scalar
        /// </summary>
        /// <param name="mat1">The mat to OR</param>
        /// <param name="val"> The value to OR</param>
        /// <returns> The result of the OR operation</returns>
        public static Mat operator |(Mat mat1, MCvScalar val)
        {
            using (ScalarArray saVal = new ScalarArray(val))
            {
                Mat m = new Mat();
                CvInvoke.BitwiseOr(mat1, saVal, m);
                return m;
            }
        }

        /// <summary> 
        /// Perform an binary OR operation with some scalar
        /// </summary>
        /// <param name="mat1">The mat to OR</param>
        /// <param name="val"> The color to OR</param>
        /// <returns> The result of the OR operation</returns>
        public static Mat operator |(MCvScalar val, Mat mat1)
        {
            return mat1 | val;
        }

        /// <summary>Compute the complement Mat</summary>
        /// <param name="mat">The mat to be inverted</param>
        /// <returns>The complement image</returns>
        public static Mat operator ~(Mat mat)
        {
            Mat invert = new Mat();
            CvInvoke.BitwiseNot(mat, invert);
            return invert;
        }

        /// <summary>
        /// Element wise add <paramref name="mat1"/> with <paramref name="mat2"/>
        /// </summary>
        /// <param name="mat1">The first image to be added</param>
        /// <param name="mat2">The second image to be added</param>
        /// <returns>The sum of the two images</returns>
        public static Mat operator +(Mat mat1, Mat mat2)
        {
            Mat m = new Mat();
            CvInvoke.Add(mat1, mat2, m);
            return m;
        }

        /// <summary>
        /// Element wise add <paramref name="mat1"/> with <paramref name="value"/>
        /// </summary>
        /// <param name="mat1">The mat to be added</param>
        /// <param name="value">The value to be added</param>
        /// <returns>The mat plus the value</returns>
        public static Mat operator +(double value, Mat mat1)
        {
            return mat1 + value;
        }

        /// <summary>
        /// Element wise add <paramref name="mat"/> with <paramref name="value"/>
        /// </summary>
        /// <param name="mat">The mat to be added</param>
        /// <param name="value">The value to be added</param>
        /// <returns>The images plus the value</returns>
        public static Mat operator +(Mat mat, double value)
        {
            using (ScalarArray saVal = new ScalarArray(value))
            {
                Mat m = new Mat();
                CvInvoke.Add(mat, saVal, m);
                return m;
            }
        }

        /// <summary>
        /// Element wise add <paramref name="mat"/> with <paramref name="value"/>
        /// </summary>
        /// <param name="mat">The mat to be added</param>
        /// <param name="value">The value to be added</param>
        /// <returns>The mat plus the value</returns>
        public static Mat operator +(Mat mat, MCvScalar value)
        {
            using (ScalarArray saVal = new ScalarArray(value))
            {
                Mat m = new Mat();
                CvInvoke.Add(mat, saVal, m);
                return m;
            }
        }

        /// <summary>
        /// Element wise add <paramref name="mat"/> with <paramref name="value"/>
        /// </summary>
        /// <param name="mat">The mat to be added</param>
        /// <param name="value">The color to be added</param>
        /// <returns>The images plus the color</returns>
        public static Mat operator +(MCvScalar value, Mat mat)
        {
            return mat + value;
        }

        /// <summary>
        /// Element wise subtract another mat from the current mat
        /// </summary>
        /// <param name="mat1">The mat to be subtracted from.</param>
        /// <param name="mat2">The second image to be subtracted from <paramref name="mat1"/></param>
        /// <returns> The result of element wise subtracting img2 from <paramref name="mat1"/> </returns>
        public static Mat operator -(Mat mat1, Mat mat2)
        {
            Mat m = new Mat();
            CvInvoke.Subtract(mat1, mat2, m);
            return m;
        }

        /// <summary>
        /// Element wise subtract another mat from the current mat
        /// </summary>
        /// <param name="mat">The mat to be subtracted</param>
        /// <param name="value">The value to be subtracted</param>
        /// <returns> The result of element wise subtracting <paramref name="value"/> from <paramref name="mat"/> </returns>
        public static Mat operator -(Mat mat, MCvScalar value)
        {
            using (ScalarArray saValue = new ScalarArray(value))
            {
                Mat m = new Mat();
                CvInvoke.Subtract(mat, saValue, m);
                return m;
            }
        }

        /// <summary>
        /// Element wise subtract value from the current mat
        /// </summary>
        /// <param name="mat">The mat to be subtracted</param>
        /// <param name="value">The color to be subtracted</param>
        /// <returns> <paramref name="value"/> - <paramref name="mat"/> </returns>
        public static Mat operator -(MCvScalar value, Mat mat)
        {
            using (ScalarArray saValue = new ScalarArray(value))
            {
                Mat m = new Mat();
                CvInvoke.Subtract(saValue, mat, m);
                return m;
            }
        }

        /// <summary>
        /// <paramref name="value"/> - <paramref name="mat"/>
        /// </summary>
        /// <param name="mat">The mat to be subtracted</param>
        /// <param name="value">The value to be subtracted</param>
        /// <returns> <paramref name="value"/> - <paramref name="mat"/> </returns>
        public static Mat operator -(double value, Mat mat)
        {
            using (ScalarArray saValue = new ScalarArray(value))
            {
                Mat m = new Mat();
                CvInvoke.Subtract(saValue, mat, m);
                return m;
            }
        }

        /// <summary>
        /// Element wise subtract value from the current mat
        /// </summary>
        /// <param name="mat">The mat to be subtracted</param>
        /// <param name="value">The value to be subtracted</param>
        /// <returns> <paramref name="mat"/> - <paramref name="value"/>   </returns>
        public static Mat operator -(Mat mat, double value)
        {
            using (ScalarArray saValue = new ScalarArray(value))
            {
                Mat m = new Mat();
                CvInvoke.Subtract(mat, saValue, m);
                return m;
            }
        }

        /// <summary>
        ///  <paramref name="mat"/> * <paramref name="scale"/>
        /// </summary>
        /// <param name="mat">The mat</param>
        /// <param name="scale">The multiplication scale</param>
        /// <returns><paramref name="mat"/> * <paramref name="scale"/></returns>
        public static Mat operator *(Mat mat, double scale)
        {
            using (ScalarArray saValue = new ScalarArray(scale))
            {
                Mat m = new Mat();
                CvInvoke.Multiply(mat, saValue, m);
                return m;
            }
        }

        /// <summary>
        ///   <paramref name="scale"/>*<paramref name="mat"/>
        /// </summary>
        /// <param name="mat">The mat</param>
        /// <param name="scale">The multiplication scale</param>
        /// <returns><paramref name="scale"/>*<paramref name="mat"/></returns>
        public static Mat operator *(double scale, Mat mat)
        {
            return mat * scale;
        }

        /// <summary>
        ///  <paramref name="mat"/> / <paramref name="scale"/>
        /// </summary>
        /// <param name="mat">The mat</param>
        /// <param name="scale">The division scale</param>
        /// <returns><paramref name="mat"/> / <paramref name="scale"/></returns>
        public static Mat operator /(Mat mat, double scale)
        {
            return mat * (1.0 / scale);
        }

        /// <summary>
        ///   <paramref name="scale"/> / <paramref name="mat"/>
        /// </summary>
        /// <param name="mat">The mat</param>
        /// <param name="scale">The scale</param>
        /// <returns><paramref name="scale"/> / <paramref name="mat"/></returns>
        public static Mat operator /(double scale, Mat mat)
        {
            using (ScalarArray saScale = new ScalarArray(scale))
            {
                Mat m = new Mat();
                CvInvoke.Divide(saScale, mat, m);
                return m;
            }
        }

#endregion

        internal class DebuggerProxy
        {
            private Mat _v;

            public DebuggerProxy(Mat v)
            {
                _v = v;
            }

            public Array Data
            {
                get
                {
                    return _v.GetData(true);
                }
            }

            /*
            public Mat Mat
            {
                get
                {
                    return _v;
                }
            }*/
        }
    }

    internal static class MatInvoke
    {
        static MatInvoke()
        {
            CvInvoke.Init();
        }

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveInputArrayFromMat(IntPtr mat);
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveOutputArrayFromMat(IntPtr mat);
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveInputOutputArrayFromMat(IntPtr mat);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveMatCreate();
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveMatRelease(ref IntPtr mat);
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveMatGetSize(IntPtr mat, ref Size s);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveMatCopyTo(IntPtr mat, IntPtr m, IntPtr mask);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern int cveMatGetElementSize(IntPtr mat);


        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveMatGetDataPointer2(IntPtr mat, IntPtr indices);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveMatGetStep(IntPtr mat);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveMatCreateData(IntPtr mat, int row, int cols, int type);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveMatCreateMultiDimData(IntPtr mat, int ndims, int[] sizes, CvEnum.DepthType depth, int channels);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveMatCreateWithData(int rows, int cols, int type, IntPtr data, IntPtr step);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveMatCreateFromRect(IntPtr mat, ref Rectangle roi);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveMatCreateFromRange(IntPtr mat, ref Emgu.CV.Structure.Range rowRange, ref Emgu.CV.Structure.Range colRange);

        /*
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal extern static IntPtr cvMatCreateFromFile(
           [MarshalAs(CvInvoke.StringMarshalType)]
           String fileName,
           CvEnum.ImreadModes flag
           );
        */
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveMatGetUMat(IntPtr mat, CvEnum.AccessType access, UMat.Usage usageFlags);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveMatSetTo(IntPtr mat, IntPtr value, IntPtr mask);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveMatSetToScalar(IntPtr mat, ref MCvScalar value, IntPtr mask);

        //[DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        //internal extern static IntPtr cveMatUseCustomAllocator(IntPtr mat, MatDataAllocatorInvoke.MatAllocateCallback allocator, MatDataAllocatorInvoke.MatDeallocateCallback deallocator, IntPtr allocateDataActionPtr, IntPtr freeDataActionPtr);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveMatConvertTo(IntPtr mat, IntPtr outArray, CvEnum.DepthType rtype, double alpha, double beta);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveMatReshape(IntPtr mat, int cn, int rows);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern IntPtr cveMatReshape2(IntPtr mat, int cn, int newndims, IntPtr newsz);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern double cveMatDot(IntPtr mat, IntPtr m);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveMatCross(IntPtr mat, IntPtr m, IntPtr result);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveMatCopyDataTo(IntPtr mat, IntPtr dest);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveMatCopyDataFrom(IntPtr mat, IntPtr source);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveMatGetSizeOfDimension(IntPtr mat, IntPtr sizes);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        private static extern IntPtr cveMatCreateMultiDimWithData(int ndims, IntPtr sizes, CvEnum.DepthType type, IntPtr data,
           IntPtr steps);

        internal static IntPtr cveMatCreateMultiDimWithData(int[] sizes, CvEnum.DepthType type, IntPtr data,
           IntPtr[] steps)
        {
            GCHandle sizesHandle = GCHandle.Alloc(sizes, GCHandleType.Pinned);

            try
            {
                if (steps == null)
                {
                    IntPtr result = cveMatCreateMultiDimWithData(sizes.Length, sizesHandle.AddrOfPinnedObject(), type, data,
                       IntPtr.Zero);
                    CvInvoke.CheckError();
                    return result;
                }
                else
                {
                    GCHandle stepsHandle = GCHandle.Alloc(steps, GCHandleType.Pinned);
                    try
                    {
                        IntPtr result = cveMatCreateMultiDimWithData(sizes.Length, sizesHandle.AddrOfPinnedObject(), type, data, stepsHandle.AddrOfPinnedObject());
                        CvInvoke.CheckError();
                        return result;
                    }
                    finally
                    {
                        stepsHandle.Free();
                    }

                }
            }
            finally
            {
                sizesHandle.Free();
            }
        }

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveMatEye(int rows, int cols, int type, IntPtr m);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveMatDiag(IntPtr src, int d, IntPtr dst);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveMatT(IntPtr src, IntPtr dst);

        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveMatZeros(int rows, int cols, int type, IntPtr dst);
        [DllImport(CvInvoke.ExternLibrary, CallingConvention = CvInvoke.CvCallingConvention)]
        internal static extern void cveMatOnes(int rows, int cols, int type, IntPtr dst);

    }
}

