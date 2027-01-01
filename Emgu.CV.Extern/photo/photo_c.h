//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#pragma once
#ifndef EMGU_PHOTO_C_H
#define EMGU_PHOTO_C_H

#include "opencv2/core.hpp"
#include "cvapi_compat.h"
#include "emgu_error.h"

#ifdef HAVE_OPENCV_PHOTO
#include "opencv2/photo/photo.hpp"
#include "opencv2/photo/cuda.hpp"
#include "opencv2/photo/segmentation.hpp"
#else
static inline CV_NORETURN void throw_no_photo() { CV_Error(cv::Error::StsBadFunc, "The library is compiled without photo support. To use this module, please switch to the full Emgu CV runtime."); }

namespace cv
{
	class CalibrateCRF {};
	class CalibrateDebevec {};
	class CalibrateRobertson {};
	class MergeExposures {};
	class MergeDebevec {};
	class MergeMertens {};
	class MergeRobertson {};
	class Tonemap {};
	class TonemapDrago {};
	class TonemapReinhard {};
	class TonemapMantiuk {};
	class AlignExposures {};
	class AlignMTB {};

	namespace ccm {
		class ColorCorrectionModel {};
		enum CcmType {};
		enum DistanceType {};
		enum LinearizationType {};
		enum ColorSpace {};
	}

	namespace segmentation {
		class IntelligentScissorsMB {};
	}
}

#endif

CVAPI(void) cveInpaint( cv::_InputArray* src, cv::_InputArray* inpaintMask, cv::_OutputArray* dst, double inpaintRadius, int flags );

CVAPI(void) cveFastNlMeansDenoising(cv::_InputArray* src, cv::_OutputArray* dst, float h, int templateWindowSize, int searchWindowSize);

CVAPI(void) cveFastNlMeansDenoisingColored(cv::_InputArray* src, cv::_OutputArray* dst, float h, float hColor, int templateWindowSize, int searchWindowSize);

CVAPI(void) cveFastNlMeansDenoisingMulti(cv::_InputArray* srcImgs, cv::_OutputArray* dst, int imgToDenoiseIndex, int temporalWindowSize, std::vector<float>* h, int templateWindowSize, int searchWindowSize, int normType);

CVAPI(void) cveFastNlMeansDenoisingColoredMulti(cv::_InputArray* srcImgs, cv::_OutputArray* dst, int imgToDenoiseIndex, int temporalWindowSize, float h, float hColor, int templateWindowSize, int searchWindowSize);

CVAPI(void) cveLoadChromaticAberrationParams(cv::FileNode* node, cv::_OutputArray* coefficients, cv::Size* calibSize, int* degree);

CVAPI(void) cveCorrectChromaticAberration(cv::_InputArray* inputImage, cv::_InputArray* coefficients, cv::_OutputArray* outputImage, cv::Size* calibSize, int degree, int bayerPattern);

//CVAPI(void) cudaNonLocalMeans(const cv::cuda::GpuMat* src, cv::cuda::GpuMat* dst, float h, int searchWindow, int blockSize, int borderMode, cv::cuda::Stream* stream);

CVAPI(void) cveEdgePreservingFilter(cv::_InputArray* src, cv::_OutputArray* dst, int flags, float sigmaS, float sigmaR);

CVAPI(void) cveDetailEnhance(cv::_InputArray* src, cv::_OutputArray* dst, float sigmaS, float sigmaR);

CVAPI(void) cvePencilSketch(cv::_InputArray* src, cv::_OutputArray* dst1, cv::_OutputArray* dst2, float sigmaS, float sigmaR, float shadeFactor);

CVAPI(void) cveStylization(cv::_InputArray* src, cv::_OutputArray* dst, float sigmaS, float sigmaR);

CVAPI(void) cveColorChange(cv::_InputArray* src, cv::_InputArray* mask, cv::_OutputArray* dst, float redMul, float greenMul, float blueMul);

CVAPI(void) cveIlluminationChange(cv::_InputArray* src, cv::_InputArray* mask, cv::_OutputArray* dst, float alpha, float beta);

CVAPI(void) cveTextureFlattening(cv::_InputArray* src, cv::_InputArray* mask, cv::_OutputArray* dst, float lowThreshold, float highThreshold, int kernelSize);

CVAPI(void) cveDecolor(cv::_InputArray* src, cv::_OutputArray* grayscale, cv::_OutputArray* colorBoost);

CVAPI(void) cveSeamlessClone(cv::_InputArray* src, cv::_InputArray* dst, cv::_InputArray* mask, cv::Point* p, cv::_OutputArray* blend, int flags);

CVAPI(void) cveDenoiseTVL1(const std::vector< cv::Mat >* observations, cv::Mat* result, double lambda, int niters);

///CalibrateCRF
CVAPI(void) cveCalibrateCRFProcess(cv::CalibrateCRF* calibrateCRF, cv::_InputArray* src, cv::_OutputArray* dst, cv::_InputArray* times);

CVAPI(cv::CalibrateDebevec*) cveCalibrateDebevecCreate(int samples, float lambda, bool random, cv::CalibrateCRF** calibrateCRF, cv::Ptr<cv::CalibrateDebevec>** sharedPtr);
CVAPI(void) cveCalibrateDebevecRelease(cv::CalibrateDebevec** calibrateDebevec, cv::Ptr<cv::CalibrateDebevec>** sharedPtr);

CVAPI(cv::CalibrateRobertson*) cveCalibrateRobertsonCreate(int maxIter, float threshold, cv::CalibrateCRF** calibrateCRF, cv::Ptr<cv::CalibrateRobertson>** sharedPtr);
CVAPI(void) cveCalibrateRobertsonRelease(cv::CalibrateRobertson** calibrateRobertson, cv::Ptr<cv::CalibrateRobertson>** sharedPtr);

//MergeExposures
CVAPI(void) cveMergeExposuresProcess(
   cv::MergeExposures* mergeExposures, 
   cv::_InputArray* src, cv::_OutputArray* dst,
   cv::_InputArray* times, cv::_InputArray* response);

CVAPI(cv::MergeDebevec*) cveMergeDebevecCreate(cv::MergeExposures** merge, cv::Ptr<cv::MergeDebevec>** sharedPtr);
CVAPI(void) cveMergeDebevecRelease(cv::MergeDebevec** merge, cv::Ptr<cv::MergeDebevec>** sharedPtr);

CVAPI(cv::MergeMertens*) cveMergeMertensCreate(float contrastWeight, float saturationWeight, float exposureWeight, cv::MergeExposures** merge, cv::Ptr<cv::MergeMertens>** sharedPtr);
CVAPI(void) cveMergeMertensRelease(cv::MergeMertens** merge, cv::Ptr<cv::MergeMertens>** sharedPtr);

CVAPI(cv::MergeRobertson*) cveMergeRobertsonCreate(cv::MergeExposures** merge, cv::Ptr<cv::MergeRobertson>** sharedPtr);
CVAPI(void) cveMergeRobertsonRelease(cv::MergeRobertson** merge, cv::Ptr<cv::MergeRobertson>** sharedPtr);

//Tonemap
CVAPI(void) cveTonemapProcess(cv::Tonemap* tonemap, cv::_InputArray* src, cv::_OutputArray* dst);
CVAPI(cv::Tonemap*) cveTonemapCreate(float gamma, cv::Algorithm** algorithm, cv::Ptr<cv::Tonemap>** sharedPtr);
CVAPI(void) cveTonemapRelease(cv::Tonemap** tonemap, cv::Ptr<cv::Tonemap>** sharedPtr);

CVAPI(cv::TonemapDrago*) cveTonemapDragoCreate(float gamma, float saturation, float bias, cv::Tonemap** tonemap, cv::Algorithm** algorithm, cv::Ptr<cv::TonemapDrago>** sharedPtr);
CVAPI(void) cveTonemapDragoRelease(cv::TonemapDrago** tonemap, cv::Ptr<cv::TonemapDrago>** sharedPtr);

CVAPI(cv::TonemapReinhard*) cveTonemapReinhardCreate(float gamma, float intensity, float lightAdapt, float colorAdapt, cv::Tonemap** tonemap, cv::Algorithm** algorithm, cv::Ptr<cv::TonemapReinhard>** sharedPtr);
CVAPI(void) cveTonemapReinhardRelease(cv::TonemapReinhard** tonemap, cv::Ptr<cv::TonemapReinhard>** sharedPtr);

CVAPI(cv::TonemapMantiuk*) cveTonemapMantiukCreate(float gamma, float scale, float saturation, cv::Tonemap** tonemap, cv::Algorithm** algorithm, cv::Ptr<cv::TonemapMantiuk>** sharedPtr);
CVAPI(void) cveTonemapMantiukRelease(cv::TonemapMantiuk** tonemap, cv::Ptr<cv::TonemapMantiuk>** sharedPtr);

//AlignExposures
CVAPI(void) cveAlignExposuresProcess(cv::AlignExposures* alignExposures, cv::_InputArray* src, std::vector<cv::Mat>* dst, cv::_InputArray* times, cv::_InputArray* response);

CVAPI(cv::AlignMTB*) cveAlignMTBCreate(int maxBits, int excludeRange, bool cut, cv::AlignExposures** alignExposures, cv::Ptr<cv::AlignMTB>** sharedPtr);
CVAPI(void) cveAlignMTBRelease(cv::AlignMTB** alignExposures, cv::Ptr<cv::AlignMTB>** sharedPtr);

//cuda photo module
CVAPI(void) cudaNonLocalMeans(
	cv::_InputArray* src, 
	cv::_OutputArray* dst,
	float h,
	int searchWindow,
	int blockSize,
	int borderMode,
	cv::cuda::Stream* stream);

CVAPI(void) cudaFastNlMeansDenoising(
	cv::_InputArray* src, 
	cv::_OutputArray* dst,
	float h,
	int searchWindow,
	int blockSize,
	cv::cuda::Stream* stream);

CVAPI(void) cudaFastNlMeansDenoisingColored(
	cv::_InputArray* src, 
	cv::_OutputArray* dst,
	float hLuminance, 
	float photoRender,
	int searchWindow,
	int blockSize,
	cv::cuda::Stream* stream);


CVAPI(cv::ccm::ColorCorrectionModel*) cveColorCorrectionModelCreate1(cv::Mat* src, int constColor);
CVAPI(cv::ccm::ColorCorrectionModel*) cveColorCorrectionModelCreate2(cv::Mat* src, cv::Mat* colors, int refCs);
CVAPI(cv::ccm::ColorCorrectionModel*) cveColorCorrectionModelCreate3(cv::Mat* src, cv::Mat* colors, int refCs, cv::Mat* colored);

CVAPI(void) cveColorCorrectionModelRelease(cv::ccm::ColorCorrectionModel** ccm);
CVAPI(void) cveColorCorrectionModelCompute(cv::ccm::ColorCorrectionModel* ccm, cv::Mat* result);
//CVAPI(void) cveColorCorrectionModelGetCCM(cv::ccm::ColorCorrectionModel* ccm, cv::_OutputArray* result);
CVAPI(void) cveColorCorrectionModelCorrectImage(cv::ccm::ColorCorrectionModel* ccm, cv::_InputArray* img, cv::_OutputArray* result, bool islinear);

//IntelligentScissorsMB
CVAPI(cv::segmentation::IntelligentScissorsMB*) cveIntelligentScissorsMBCreate();
CVAPI(void) cveIntelligentScissorsMBRelease(cv::segmentation::IntelligentScissorsMB** ptr);
CVAPI(void) cveIntelligentScissorsMBSetWeights(
	cv::segmentation::IntelligentScissorsMB* ptr,
	float weightNonEdge,
	float weightGradientDirection,
	float weightGradientMagnitude);
CVAPI(void) cveIntelligentScissorsMBSetEdgeFeatureCannyParameters(
	cv::segmentation::IntelligentScissorsMB* ptr,
	double threshold1,
	double threshold2,
	int apertureSize,
	bool L2gradient);
CVAPI(void) cveIntelligentScissorsMBApplyImage(cv::segmentation::IntelligentScissorsMB* ptr, cv::_InputArray* image);
CVAPI(void) cveIntelligentScissorsMBApplyImageFeatures(
	cv::segmentation::IntelligentScissorsMB* ptr,
	cv::_InputArray* nonEdge,
	cv::_InputArray* gradientDirection,
	cv::_InputArray* gradientMagnitude,
	cv::_InputArray* image);
CVAPI(void) cveIntelligentScissorsMBBuildMap(cv::segmentation::IntelligentScissorsMB* ptr, cv::Point* sourcePt);
CVAPI(void) cveIntelligentScissorsMBGetContour(
	cv::segmentation::IntelligentScissorsMB* ptr,
	cv::Point* targetPt,
	cv::_OutputArray* contour,
	bool backward);

#endif