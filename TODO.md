# TODO

From a source review of `EMGUCV_5_x` at `3674134` (2026-12-28), against the pinned OpenCV 5.1 headers.
Nothing was built or run for the review, so reproduce a bug before fixing it. Open GitHub issues are
tracked on GitHub and are not repeated here.

## Bugs

- [ ] **Zlib errors can crash the process.** `zlib_compress2` and `zlib_uncompress`
      (`Emgu.CV.Extern/zlibCompression.cpp`) call `CV_Error` without `CVAPI_CATCH_CV_ERRORS_VOID`, so a
      buffer that is too small ends the process instead of raising `CvException`. `Z_DATA_ERROR` (corrupt
      input) falls into `default` and is treated as success. Wrap both, handle every error code, call
      `CvInvoke.CheckError()` in `Emgu.CV/Util/ZlibCompression.cs`, and add tests (there are none).
- [ ] **`CvInvoke.CalcGlobalOrientation` returns garbage.** `cveCalcGlobalOrientation`
      (`Emgu.CV.Extern/optflow/optflow_c.cpp`) is `void` and drops the result, but
      `Emgu.CV/Video/VideoInvoke.cs` declares it as returning `double`. `Emgu.CV/Optflow/MotionHistory.cs`
      uses the value.
- [ ] **OpenCL wrappers are not exception-safe.** 28 functions in `Emgu.CV.Extern/core/ocl_c.cpp` have no
      `CVAPI_CATCH_CV_ERRORS`, and many calls in `Emgu.CV/Ocl/` have no `CheckError()`.
- [ ] **Three CUDA release functions are not wrapped:** `streamRelease` (`core/cudaStream.cpp`),
      `cudaCascadeClassifierRelease` and `cudaHOGRelease` (`cudaobjdetect/`).
- [ ] **Missing `CheckError()` calls.** A scan flagged about 115 call sites; some are harmless. Start with
      `Emgu.CV/Core/UMat.cs`, `Emgu.CV/Util/VectorOfKeyPointExtra.cs`, `Emgu.CV/Ocl/` and
      `Emgu.CV.Contrib/DepthAI/`. Release calls are meant to have none (see CLAUDE.md).
- [ ] **`SimpleBlobDetector` crashes on Windows** with an access violation in `detect`.
      `TestSimpleBlobDetector` in `Emgu.CV.Test/AutoTestFeatures.cs` is disabled because of it.
- [ ] **`Qwen25` crashes natively** when a later prompt is longer than any earlier one. `Qwen3` and
      `SmolVlm2` probably share the problem. See `Emgu.CV.Models/Dnn/Qwen25_KnownIssues.md`.
- [ ] **`new Bgr565(red, green, blue)` always throws** `NotImplementedException`
      (`Emgu.CV/Color/Rgb565.cs`).

## CI and tests

- [ ] **Fix the macOS build**, which failed on the last three pushes. Two runs never got an `xcode-27`
      runner. The third failed with MT4162: the .NET bindings need MacCatalyst 27.3, but `macos.yml`
      selects Xcode 27.2.
- [ ] **Run the unit tests on Linux and macOS.** Only the Windows workflow runs them; the others run the
      BuildInfo demo.
- [ ] **Recheck disabled tests and assertions:** `AutoTestML.cs`, `TestStereoBMCorrespondence`
      (`AutoTestStereo.cs`) and `TestGetBox2DPoints` (`AutoTestImgproc.cs`).
- [ ] **Run the model tests on a schedule.** The tests in `AutoTestModels.cs` are skipped unless
      `-p:TestModels=true` is set.
- [ ] **Test CUDA on a real GPU.** CI only compiles it, on Ubuntu.
- [ ] **Add an interop check to CI** that compares native `CVAPI` declarations with C# `DllImport`
      signatures, and reports missing exception wrapping and `CheckError()` calls.

## Missing OpenCV features

Found by comparing names, so check each one before starting.

- [ ] **Calibration and geometry:** `calibrateMultiview`, `registerCameras`, `calibrateRobotWorldHandEye`,
      `calibrateCameraRO`, `undistortImagePoints`, `estimateTranslation2D`, `estimateTranslation3D`
- [ ] **Image processing:** `LineSegmentDetector`, `GeneralizedHough` (CPU and CUDA), `warpPolar`,
      `preCornerDetect`, `cornerMinEigenVal`, `HoughLinesPointSet`, `phaseCorrelateIterative`
- [ ] **Core:** `TickMeter`, `batchDistance`, `eigenNonSymmetric`, `transposeND`, CUDA `HostMem`
- [ ] **DNN:** `blobFromImageWithParams`, `NMSBoxesBatched`, `Net.forwardAsync`, `Net.getLayerShapes`,
      `Net.getFLOPS`
- [ ] **Video:** `TrackerVit`, `findTransformECCWithMask`, `findTransformECCMultiScale`, `computeECC`,
      `readOpticalFlow`, `writeOpticalFlow`
- [ ] **Photo and image files:** `fastNlMeansDenoisingMulti`, `fastNlMeansDenoisingColoredMulti`,
      `correctChromaticAberration`, `imcount`
- [ ] **HighGUI:** `moveWindow`, `resizeWindow`, `getWindowImageRect`, trackbars, `waitKeyEx`
- [ ] **Point clouds:** `VisualOdometry`, `SACSegmentation`, `RegionGrowing3D`, `normalEstimate`,
      `findPlanes`, and the `show*` viewer functions
- [ ] **Stereo:** `validateDisparity`, `getValidDisparityROI`, more `StereoBM` properties
- [ ] **Object detection:** missing members of `ArucoDetector`, `CharucoBoard`, `Dictionary`,
      `BarcodeDetector`, `QRCodeDetector` and `CCheckerDetector`
- [ ] **CUDA:** `StereoSGM`, `StereoBeliefPropagation`, `createDFT`, `minMax`, the scalar arithmetic
      functions
- [ ] **Contrib:** most of `fuzzy`, the `text` OCR decoders, the rest of `ximgproc` (`findEllipses`,
      `ContourFitting`, `FastHoughTransform`, selective search strategies), more `ml` accessors
- [ ] **C# wrapper for `dnn_objdetect`.** `cveInferBbox*` exists in the native library but nothing calls it.

## Cleanup

- [ ] Delete `Emgu.CV.Extern/nonfree/`. It is never compiled; the live code is in `xfeatures2d/`.
- [ ] Remove header declarations with no implementation: `cveLogPolar`, `cveLinearPolar`,
      `oclPlatformInfoGetProperties`.
- [ ] Remove or rewrite `TbbTaskScheduler` (`Emgu.CV/Util/`, `Emgu.CV.Extern/tbb.cpp`). It relies on
      `tbb::task_scheduler_init`, which oneTBB removed.
- [ ] Stop tracking the generated files `Emgu.CV/Features/MSER.g.cs` and
      `Emgu.CV/Photo/IntelligentScissorsMB.g.cs`.
- [ ] Fix C# signatures whose return type differs from native: `cveImread`, `oclQueueFinish`,
      `cveColorCorrectionModelRelease`, `cveFastLineDetectorDetect`, `cveFastLineDetectorDrawSegments`,
      `cveEigen`.
- [ ] Update `SECURITY.md`, which still names `EMGUCV_5_0` and 5.0.x.
- [ ] Update `CLAUDE.md`, which still says `reg`, `bgsegm` and `xphoto` have unwrapped `*Release` functions.
- [ ] Decide whether to keep UWP support.
- [ ] Replace the remaining `.bat` scripts in `miscellaneous/`, `Emgu.CV.Unity/` and `platforms/` with
      PowerShell, as was done for the Windows native builds.

## Planned work

- [ ] Wrap Granite-Docling-258M and PaddleOCR-VL-1.5: `Emgu.CV.Models/Dnn/TODO_VlmOcrModels.md`
- [ ] Dynamic iOS framework for `cvextern`: `platforms/ios/DynamicFramework-Notes.md`
- [ ] Make the model tokenizers work in Unity, which has no `System.Text.Json`: `CLAUDE.md`, "Native C++
      (Unity WebGL)"
