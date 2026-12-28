# TODO

From a source review of `EMGUCV_5_x` at `3674134` (2026-12-28), against the pinned OpenCV 5.1 headers.
Nothing was built or run for the review, so reproduce a bug before fixing it. Open GitHub issues are
tracked on GitHub and are not repeated here.

## Bugs

- [ ] **`SimpleBlobDetector` crashes** when `CollectContours` is on and a mask is used. The bug is in OpenCV:
      `detect` (`opencv/modules/features/src/blobdetector.cpp`) keeps a contour for candidates that never
      become keypoints, so the mask filter reads past the end of the keypoints. The fix is to drop those
      contours. It belongs in the `opencv` fork; then update the submodule and enable
      `TestSimpleBlobDetector` in `Emgu.CV.Test/AutoTestFeatures.cs`.
- [ ] **`Qwen25` crashes natively** when a later prompt is longer than any earlier one. `Qwen3` and
      `SmolVlm2` probably share the problem. Seen on a Windows CUDA build; it did not reproduce on Linux, so
      debug it on Windows. See `Emgu.CV.Models/Dnn/Qwen25_KnownIssues.md`.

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
- [ ] Fix C# signatures whose return type differs from native: `cveImread`,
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
