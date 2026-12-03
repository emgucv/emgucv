//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;


#if __ANDROID__ && __USE_ANDROID_CAMERA2__
using Android.App;
using Android.Content;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Android.OS;
using Android.Graphics;
using Android.Preferences;
//using String=System.String;
#endif

#if __IOS__
using UIKit;
using CoreGraphics;
#endif

using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Dnn;
using Emgu.CV.Face;
using Emgu.CV.Models;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using Emgu.Util;
using Environment = System.Environment;
using Point = System.Drawing.Point;

namespace Emgu.CV.Platform.Maui.UI
{
    /// <summary>
    /// Generic page that can take a IProcessAndRenderModel and apply it to images / camera stream
    /// </summary>
    public class ProcessAndRenderPage
        : ButtonTextImagePage
    {
        private VideoCapture _capture = null;
        private Mat _mat;
        private Mat _renderMat;
        private Mat _buffer;
        private String _defaultButtonText;
        private IProcessAndRenderModel _model;
        private String _deaultImage;
        // Frames being processed right now, and whether the page has been closed. The model
        // and the Mats are released only once no frame is using them.
        private int _framesInFlight;
        private volatile bool _closed;

        /// <summary>
        /// If true, the model is disposed when the page is closed (popped from the navigation
        /// stack). Default is false: the caller that created the model owns it.
        /// </summary>
        public bool DisposeModelOnClose { get; set; }

        /// <summary>
        /// The text displayed on the button that stops the camera.
        /// </summary>
        protected String _StopCameraButtonText = "Stop Camera";

        /// <summary>
        /// Get the model associated with this page
        /// </summary>
        public IProcessAndRenderModel Model
        {
            get
            {
                return _model;
            }
        }

        /// <summary>
        /// Initialize video capture
        /// </summary>
        /// <returns>True if video capture initialized</returns>
        public bool InitVideoCapture()
        {
            var openCVConfigDict = CvInvoke.ConfigDict;
            bool haveVideoio = (openCVConfigDict["HAVE_OPENCV_VIDEOIO"] != 0);
            if (haveVideoio && (
                    Microsoft.Maui.Devices.DeviceInfo.Platform == DevicePlatform.Android
                || Microsoft.Maui.Devices.DeviceInfo.Platform == DevicePlatform.MacCatalyst
                || Microsoft.Maui.Devices.DeviceInfo.Platform == DevicePlatform.WinUI))
            {
#if __ANDROID__
                if (CameraBackend == AndroidCameraBackend.AndroidCamera2)
                {
                    var context = Android.App.Application.Context;
                    var cameraManager =  (Android.Hardware.Camera2.CameraManager) context.GetSystemService(Android.Content.Context.CameraService);
                    var cameraCount = cameraManager?.GetCameraIdList()?.Length;
                    return cameraCount > 0;
                }
#endif

                if (CvInvoke.Backends.Length > 0)
                {
                    if (Microsoft.Maui.Devices.DeviceInfo.Platform == DevicePlatform.Android)
                    {
                        _capture = new VideoCapture(0, VideoCapture.API.Android);
                    }
                    else
                    {
                        _capture = new VideoCapture();
                    }
                    if (_capture.IsOpened)
                    {
                        _capture.ImageGrabbed += _capture_ImageGrabbed;
                        return true;
                    }
                    else
                    {
                        _capture.Dispose();
                        _capture = null;
                    }
                }

            }
            return false;
        }

        /// <summary>
        /// Determines the default camera option based on the device platform.
        /// </summary>
        /// <returns>
        /// Returns true if the device platform is iOS, otherwise it initializes video capture and returns the result of that operation.
        /// </returns>
        protected override bool GetDefaultCameraOption()
        {
            if (Microsoft.Maui.Devices.DeviceInfo.Platform == DevicePlatform.iOS)
                return true;
            else
                return InitVideoCapture();
        }

        /// <summary>
        /// Create a Generic page that can take a IProcessAndRenderModel and apply it to images / camera stream
        /// </summary>
        /// <param name="model">The IProcessAndRenderModel</param>
        /// <param name="defaultButtonText">The text to be displayed on the button</param>
        /// <param name="defaultImage">The default image file name to use for processing. If set to null, it will use realtime camera stream instead.</param>
        /// <param name="defaultLabelText">The text to be displayed on the label</param>
        /// <param name="additionalButtons">Additional buttons to be added to the page if needed</param>
        public ProcessAndRenderPage(
            IProcessAndRenderModel model,
            String defaultButtonText,
            String defaultImage,
            String defaultLabelText = null,
            Microsoft.Maui.Controls.Button[] additionalButtons = null
            )
            : base(additionalButtons)
        {
#if __IOS__
            AllowAvCaptureSession = true;
            outputRecorder.BufferReceived += OutputRecorder_BufferReceived;
#endif
            _deaultImage = defaultImage;

            // The module name (passed as defaultButtonText) now lives in the
            // navigation bar title so it is shown exactly once. The action
            // button uses a generic verb instead of repeating the name.
            this.Title = defaultButtonText;
            _defaultButtonText = (defaultImage == null) ? "Open Camera" : "Run";

            var button = this.GetButton();
            button.Text = _defaultButtonText;
            button.Clicked += OnButtonClicked;

            // Only show the description label when it adds information beyond
            // the module name (otherwise it is redundant with the nav title).
            var label = this.GetLabel();
            if (String.IsNullOrWhiteSpace(defaultLabelText)
                || String.Equals(defaultLabelText.Trim(), (defaultButtonText ?? String.Empty).Trim(), StringComparison.OrdinalIgnoreCase))
            {
                label.Text = String.Empty;
                label.IsVisible = false;
            }
            else
            {
                label.Text = defaultLabelText;
            }

            _model = model;

            Picker.SelectedIndexChanged += Picker_SelectedIndexChanged;
        }

#if __IOS__

        //private int _counter = 0;
        private void OutputRecorder_BufferReceived(object sender, OutputRecorder.BufferReceivedEventArgs e)
        {
            Interlocked.Increment(ref _framesInFlight);
            if (_closed)
            {
                Interlocked.Decrement(ref _framesInFlight);
                return;
            }
            if (_mat == null)
                _mat = new Mat();
            try
            {
                //_counter++;
                #region read image into _mat
                var sampleBuffer = e.Buffer;
                using (CoreVideo.CVPixelBuffer pixelBuffer = sampleBuffer.GetImageBuffer() as CoreVideo.CVPixelBuffer)
                {
                    pixelBuffer.ToArray(_mat, ImreadModes.ColorBgr);
                }
                #endregion

                if (_renderMat == null)
                    _renderMat = new Mat();

                using (InputArray iaImage = _mat.GetInputArray())
                    iaImage.CopyTo(_renderMat);

                String msg = _model.ProcessAndRender(_mat, _renderMat);
                SetImage(_renderMat);
                SetMessage(msg);

            }
            catch (Exception exception)
            {
                Console.WriteLine(exception);
                SetImage(null);
                SetMessage(exception.Message);
            }
            finally
            {
                Interlocked.Decrement(ref _framesInFlight);
            }
        }
#endif

        private void Picker_SelectedIndexChanged(object sender, EventArgs e)
        {
            _model.Clear();
        }

        private bool ProcessFrame(IInputArray m)
        {
            Interlocked.Increment(ref _framesInFlight);
            if (_closed)
            {
                Interlocked.Decrement(ref _framesInFlight);
                return false;
            }
            if (_renderMat == null)
                _renderMat = new Mat();

            try
            {
                String msg;
                if (_model.RenderMethod == RenderType.Update)
                {
                    if (_buffer == null)
                        _buffer = new Mat();
                    using (InputArray iaM = m.GetInputArray())
                    {
                        iaM.CopyTo(_buffer);
                        msg = _model.ProcessAndRender(m, _buffer);
                        _buffer.CopyTo(_renderMat);
                    }
                }
                else
                {
                    msg = _model.ProcessAndRender(m, _renderMat);
                }

                SetImage(_renderMat);
                SetMessage(msg);
                return true;
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception);
                SetImage(null);
                SetMessage(exception.Message);
#if DEBUG
                throw;
#else
                return false;
#endif

            }
            finally
            {
                Interlocked.Decrement(ref _framesInFlight);
            }
        }

        private void _capture_ImageGrabbed(object sender, EventArgs e)
        {
            VideoCapture capture = _capture;
            if (_closed || capture == null)
                return;
            if (_mat == null)
                _mat = new Mat();
            capture.Retrieve(_mat);

            ProcessFrame(_mat);

        }

        // Stops the camera if it is running. Safe to call when it is not.
        private void StopCamera()
        {
            var button = GetButton();
            if (!button.Text.Equals(_StopCameraButtonText))
                return;
#if __ANDROID__
            if (CameraBackend == AndroidCameraBackend.AndroidCamera2)
                StopCapture();
            else
            {
                _capture?.Stop();
                _capture?.Dispose();
                _capture = null;
            }
#elif __IOS__
            this.StopCaptureSession();
#else
            _capture?.Stop();
            _capture?.Dispose();
            _capture = null;
#endif
            button.Text = _defaultButtonText;
            Picker.IsEnabled = true;
        }

        /// <summary>
        /// Stops the camera and releases the frame buffers when the page is closed for good,
        /// and the model too if <see cref="DisposeModelOnClose"/> is set.
        /// </summary>
        /// <param name="args">The navigation arguments</param>
        protected override async void OnNavigatedFrom(NavigatedFromEventArgs args)
        {
            base.OnNavigatedFrom(args);
            if (_closed || Navigation.NavigationStack.Contains(this) || Navigation.ModalStack.Contains(this))
                return;
            _closed = true;
            try
            {
                StopCamera();
                // A frame may still be inside the model on a background thread.
                while (Volatile.Read(ref _framesInFlight) > 0)
                    await Task.Delay(20);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
#if __IOS__
            outputRecorder.BufferReceived -= OutputRecorder_BufferReceived;
#endif
            if (_capture != null)
            {
                _capture.ImageGrabbed -= _capture_ImageGrabbed;
                _capture.Dispose();
                _capture = null;
            }
            _mat?.Dispose();
            _mat = null;
            _renderMat?.Dispose();
            _renderMat = null;
            _buffer?.Dispose();
            _buffer = null;
            if (DisposeModelOnClose)
            {
                (_model as IDisposable)?.Dispose();
                _model = null;
            }
        }

        /// <summary>
        /// Function to call when the button is clicked
        /// </summary>
        /// <param name="sender">The sender</param>
        /// <param name="args">Additional arguments</param>
        protected virtual async void OnButtonClicked(Object sender, EventArgs args)
        {
            var button = GetButton();

            if (button.Text.Equals(_StopCameraButtonText))
            {
                StopCamera();
                return;
            }
            else
            {
                Picker.IsEnabled = false;
            }

            Mat[] images;
            if (_deaultImage == null)
            {
                //Force to use Camera
                images = new Mat[0];
            }
            else
            {
                images = await LoadImages(new string[] { _deaultImage });

                if (images == null || (images.Length > 0 && images[0] == null))
                    return;
            }

            SetMessage("Please wait while we initialize the model...");
            SetImage(null);

            Picker p = this.Picker;
            // Counted as in flight so that closing the page waits for it before releasing the model.
            Interlocked.Increment(ref _framesInFlight);
            try
            {
                string pickerSelection = (p.IsVisible && p.SelectedIndex >= 0) ? p.Items[p.SelectedIndex].ToString() : null;
                await Task.Run(() => _model.Init(DownloadManager_OnDownloadProgressChanged, pickerSelection));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                SetImage(null);
                SetMessage(String.Format("Failed to initialize model: {0}", ex.Message));
                Picker.IsEnabled = true;
                return;
            }
            finally
            {
                Interlocked.Decrement(ref _framesInFlight);
            }

            if (_closed)
                return;

            if (!_model.Initialized)
            {
                String failMsg = "Failed to initialize model";
                Console.WriteLine(failMsg);
                SetImage(null);
                SetMessage(failMsg);
                return;
            }
            else
            {
                SetMessage("Model initialized");
            }

            if (images.Length == 0)
            {
#if __ANDROID__
                PermissionStatus status = await Permissions.CheckStatusAsync<Permissions.Camera>();
                if (status != PermissionStatus.Granted)
                {
                    status = await Permissions.RequestAsync<Permissions.Camera>();
                    if (status != PermissionStatus.Granted)
                    {
                        SetMessage("Failed to get camera permission.");
                        return;
                    }
                }
                if (_closed)
                    return;

                if (CameraBackend == AndroidCameraBackend.AndroidCamera2)
                {
                    StartCapture(
                        async delegate (Object captureSender, Mat m)
                        {
                            //Skip the frame if busy, 
                            //Otherwise too many frames arriving and will eventually saturated the memory.
                            if (!IsAndroidCamera2Busy)
                            {
                                IsAndroidCamera2Busy = true;
                                try
                                {
                                    //This run on the main thread, using the async pattern with the ProcessFrame is required,
                                    //otherwise it will freeze up the main thread/app.
                                    await Task.Run(
                                        () =>
                                        {
                                            ProcessFrame(m); 
                                        });
                                }
                                finally
                                {
                                    IsAndroidCamera2Busy = false;
                                }
                            }
                        },
                        -1,
                        _preferredCameraId
                        );
                } else
                {
                    //Handle video
                    if (_capture == null)
                    {
                        InitVideoCapture();
                    }

                    if (_capture != null)
                        _capture.Start();
                }
#elif __IOS__
                CheckVideoPermissionAndStart();
#else
                //Handle video
                if (_capture == null)
                {
                    SetMessage("Initializing camera, please wait...");
                    await Task.Run(() => { this.InitVideoCapture(); });
                    SetMessage("Camera initialized.");

                }

                if (_closed)
                {
                    _capture?.Dispose();
                    _capture = null;
                    return;
                }
                if (_capture != null)
                    _capture.Start();

#endif
                button.Text = _StopCameraButtonText;
            }
            else
            {
                ProcessFrame(images[0]);
                Picker.IsEnabled = true;
                /*
                if (_renderMat == null)
                    _renderMat = new Mat();
                images[0].CopyTo(_renderMat);

                try
                {
                    String message = _model.ProcessAndRender(images[0], _renderMat);

                    SetImage(_renderMat);
                    SetMessage(message);
                    Picker.IsEnabled = true;
                }
                catch (Exception exception)
                {
                    Console.WriteLine(exception);
                    SetImage(null);
                    SetMessage(exception.Message);

#if DEBUG
                    throw;
#endif
                }*/
            }
        }

        private static String ByteToSizeStr(long byteCount)
        {
            if (byteCount < 1024)
            {
                return String.Format("{0} B", byteCount);
            }
            else if (byteCount < 1024 * 1024)
            {
                return String.Format("{0} KB", byteCount / 1024);
            }
            else
            {
                return String.Format("{0} MB", byteCount / (1024 * 1024));
            }
        }

        /// <summary>
        /// Function to call when the model download progress has been changed
        /// </summary>
        /// <param name="totalBytesToReceive">The total number of bytes to be received</param>
        /// <param name="bytesReceived">The bytes received so far</param>
        /// <param name="progressPercentage">The download progress percentage</param>
        protected void DownloadManager_OnDownloadProgressChanged(long? totalBytesToReceive, long bytesReceived, double? progressPercentage)
        {
            String msg;
            if (totalBytesToReceive != null)
                msg = String.Format("{0} of {1} downloaded ({2}%)", ByteToSizeStr(bytesReceived), ByteToSizeStr(totalBytesToReceive.Value), progressPercentage);
            else
                msg = String.Format("{0} downloaded", ByteToSizeStr(bytesReceived));
            SetMessage(msg);
        }

    }
}
