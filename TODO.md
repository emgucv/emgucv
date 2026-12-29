# TODO

From a source review of `EMGUCV_5_x` at `3674134` (2026-12-28), against the pinned OpenCV 5.1 headers.
Nothing was built or run for the review, so reproduce a bug before fixing it. Open GitHub issues are
tracked on GitHub and are not repeated here.

## Bugs

- [ ] **`Qwen25` crashes natively** when a later prompt is longer than any earlier one. `Qwen3` and
      `SmolVlm2` probably share the problem. Seen on a Windows CUDA build; it did not reproduce on Linux, so
      debug it on Windows. See `Emgu.CV.Models/Dnn/Qwen25_KnownIssues.md`.

- [ ] **`RetinaFastToneMapping` barely changes the image.** OpenCV's `updateCompressionParameter()`
      (`opencv_contrib/modules/bioinspired/src/basicretinafilter.hpp`) multiplies the mean luminance by
      `_v0`, which already includes the maximum input value, so the adaptation is about 250 times too weak.
      `Retina` uses the same function, so check both before changing it.

## CI and tests

- [ ] **Fix the macOS build**, which failed on the last three pushes. Two runs never got an `xcode-27`
      runner. The third failed with MT4162: the .NET bindings need MacCatalyst 27.3, but `macos.yml`
      selects Xcode 27.2.
- [ ] **Run the unit tests on macOS and in a static Linux build.** Windows and Ubuntu run them, but the
      Ubuntu job uses the CUDA build, which links OpenCV dynamically. Debian runs only the BuildInfo demo.
- [ ] **Run the model tests on a schedule.** The tests in `AutoTestModels.cs` are skipped unless
      `-p:TestModels=true` is set.
- [ ] **Test CUDA on a real GPU.** CI only compiles it, on Ubuntu.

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

- [ ] Update the last `.bat` scripts. They are kept for now, but look out of date:
      - `platforms/windows/docker/`: pass arguments `Build_Binary.ps1` no longer accepts, and use a Visual
        Studio 2019 / OpenVINO 2021.2 image.
      - `platforms/android/docker/`: use the same Visual Studio 2019 image.
      - `miscellaneous/run_test_x64.bat`, `run_test_x86.bat` and `perf_compare/`: need Python 2.7.

## Planned work

- [ ] Wrap Granite-Docling-258M and PaddleOCR-VL-1.5: `Emgu.CV.Models/Dnn/TODO_VlmOcrModels.md`
- [ ] Dynamic iOS framework for `cvextern`: `platforms/ios/DynamicFramework-Notes.md`
- [ ] Make the model tokenizers work in Unity, which has no `System.Text.Json`: `CLAUDE.md`, "Native C++
      (Unity WebGL)"
