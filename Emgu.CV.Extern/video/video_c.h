//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#pragma once
#ifndef EMGU_VIDEO_C_H
#define EMGU_VIDEO_C_H

#include "opencv2/core.hpp"
#include "cvapi_compat.h"
#include "emgu_error.h"

#ifdef HAVE_OPENCV_VIDEO
#include "opencv2/video/video.hpp"
#else
static inline CV_NORETURN void throw_no_video() { CV_Error(cv::Error::StsBadFunc, "The library is compiled without video support. To use this module, please switch to the full Emgu CV runtime."); }
namespace cv {
	class Tracker {};
	class TrackerMIL {};
	class TrackerGOTURN {};
	class TrackerDaSiamRPN {};
	class TrackerNano {};
	class TrackerVit {};
	class BackgroundSubtractorMOG2 {};
	class BackgroundSubtractor {};
	class BackgroundSubtractorKNN {};
	class DenseOpticalFlow {};
	class FarnebackOpticalFlow {};
	class SparseOpticalFlow {};
	class SparsePyrLKOpticalFlow {};
	class KalmanFilter {};
	class DISOpticalFlow {};
	class VariationalRefinement {};
}
#endif

//BackgroundSubtractorMOG2
CVAPI(cv::BackgroundSubtractorMOG2*) cveBackgroundSubtractorMOG2Create(int history,  float varThreshold, bool bShadowDetection, cv::BackgroundSubtractor** bgSubtractor, cv::Algorithm** algorithm, cv::Ptr<cv::BackgroundSubtractorMOG2>** sharedPtr);
CVAPI(void) cveBackgroundSubtractorMOG2Release(cv::BackgroundSubtractorMOG2** bgSubtractor, cv::Ptr<cv::BackgroundSubtractorMOG2>** sharedPtr);

//BackgroundSubtractor
CVAPI(void) cveBackgroundSubtractorUpdate(cv::BackgroundSubtractor* bgSubtractor, cv::_InputArray* image, cv::_OutputArray* fgmask, double learningRate);
CVAPI(void) cveBackgroundSubtractorGetBackgroundImage(cv::BackgroundSubtractor* bgSubtractor, cv::_OutputArray* backgroundImage);


//BackgroundSubtractorKNN
CVAPI(cv::BackgroundSubtractorKNN*) cveBackgroundSubtractorKNNCreate(int history, double dist2Threshold, bool detectShadows, cv::BackgroundSubtractor** bgSubtractor, cv::Algorithm** algorithm, cv::Ptr<cv::BackgroundSubtractorKNN>** sharedPtr);
CVAPI(void) cveBackgroundSubtractorKNNRelease(cv::BackgroundSubtractorKNN** bgSubtractor, cv::Ptr<cv::BackgroundSubtractorKNN>** sharedPtr);


CVAPI(cv::FarnebackOpticalFlow*) cveFarnebackOpticalFlowCreate(
	int numLevels,
	double pyrScale,
	bool fastPyramids,
	int winSize,
	int numIters,
	int polyN,
	double polySigma,
	int flags,
	cv::DenseOpticalFlow** denseOpticalFlow,
	cv::Algorithm** algorithm,
	cv::Ptr<cv::FarnebackOpticalFlow>** sharedPtr);
CVAPI(void) cveFarnebackOpticalFlowRelease(cv::FarnebackOpticalFlow** flow, cv::Ptr<cv::FarnebackOpticalFlow>** sharedPtr);

CVAPI(void) cveDenseOpticalFlowCalc(cv::DenseOpticalFlow* dof, cv::_InputArray* i0, cv::_InputArray* i1, cv::_InputOutputArray* flow);
CVAPI(void) cveDenseOpticalFlowRelease(cv::Ptr<cv::DenseOpticalFlow>** sharedPtr);

CVAPI(void) cveSparseOpticalFlowCalc(
	cv::SparseOpticalFlow* sof,  
	cv::_InputArray* prevImg, cv::_InputArray* nextImg,
	cv::_InputArray* prevPts, cv::_InputOutputArray* nextPts,
	cv::_OutputArray* status,
	cv::_OutputArray* err);

CVAPI(cv::SparsePyrLKOpticalFlow*) cveSparsePyrLKOpticalFlowCreate(
	cv::Size* winSize,
	int maxLevel, 
    cv::TermCriteria* crit,
	int flags,
	double minEigThreshold,
	cv::SparseOpticalFlow** sparseOpticalFlow,
	cv::Algorithm** algorithm,
	cv::Ptr<cv::SparsePyrLKOpticalFlow>** sharedPtr);
CVAPI(void) cveSparsePyrLKOpticalFlowRelease(cv::SparsePyrLKOpticalFlow** flow, cv::Ptr<cv::SparsePyrLKOpticalFlow>** sharedPtr);


CVAPI(void) cveCalcOpticalFlowFarneback(
	cv::_InputArray* prev, 
	cv::_InputArray* next, 
	cv::_InputOutputArray* flow, 
	double pyrScale, 
	int levels, 
	int winSize, 
	int iterations, 
	int polyN, 
	double polySigma, 
	int flags);
CVAPI(void) cveCalcOpticalFlowPyrLK(
	cv::_InputArray* prevImg, 
	cv::_InputArray* nextImg, 
	cv::_InputArray* prevPts, 
	cv::_InputOutputArray* nextPts, 
	cv::_OutputArray* status, 
	cv::_OutputArray* err, 
	cv::Size* winSize, 
	int maxLevel, 
	cv::TermCriteria* criteria, 
	int flags, 
	double minEigenThreshold);

CVAPI(void) cveCamShift( cv::_InputArray* probImage, cv::Rect* window, cv::TermCriteria* criteria, cv::RotatedRect* result);

CVAPI(int) cveMeanShift( cv::_InputArray* probImage, cv::Rect* window, cv::TermCriteria* criteria );

CVAPI(int) cveBuildOpticalFlowPyramid(
	cv::_InputArray* img, 
	cv::_OutputArray* pyramid,
	cv::Size* winSize, 
	int maxLevel, 
	bool withDerivatives,
	int pyrBorder,
	int derivBorder,
	bool tryReuseInputImage);

//CVAPI(void) cveEstimateRigidTransform(cv::_InputArray* src, cv::_InputArray* dst, bool fullAffine, cv::Mat* result);

CVAPI(double) cveFindTransformECC(cv::_InputArray* templateImage, cv::_InputArray* inputImage,
	cv::_InputOutputArray* warpMatrix, int motionType,
	cv::TermCriteria* criteria,
	cv::_InputArray* inputMask);

CVAPI(double) cveComputeECC(cv::_InputArray* templateImage, cv::_InputArray* inputImage, cv::_InputArray* inputMask);

CVAPI(double) cveFindTransformECCWithMask(
	cv::_InputArray* templateImage, cv::_InputArray* inputImage,
	cv::_InputArray* templateMask, cv::_InputArray* inputMask,
	cv::_InputOutputArray* warpMatrix, int motionType,
	cv::TermCriteria* criteria, int gaussFiltSize);

CVAPI(double) cveFindTransformECCMultiScale(
	cv::_InputArray* reference, cv::_InputArray* sample,
	cv::Mat* warpMatrix, int motionType,
	cv::TermCriteria* criteria, std::vector<int>* itersPerLevel,
	int gaussFiltSize, int nlevels, int interpolation,
	cv::_InputArray* referenceMask, cv::_InputArray* sampleMask);

CVAPI(void) cveReadOpticalFlow(cv::String* path, cv::Mat* flow);

CVAPI(bool) cveWriteOpticalFlow(cv::String* path, cv::_InputArray* flow);

CVAPI(cv::KalmanFilter*) cveKalmanFilterCreate(int dynamParams, int measureParams, int controlParams, int type);

CVAPI(void) cveKalmanFilterRelease(cv::KalmanFilter** filter);

CVAPI(const cv::Mat*) cveKalmanFilterPredict(cv::KalmanFilter* kalman, cv::Mat* control);

CVAPI(const cv::Mat*) cveKalmanFilterCorrect(cv::KalmanFilter* kalman, cv::Mat* measurement);

CVAPI(cv::DISOpticalFlow*) cveDISOpticalFlowCreate(int preset, cv::DenseOpticalFlow** denseFlow, cv::Algorithm** algorithm, cv::Ptr<cv::DISOpticalFlow>** sharedPtr);
CVAPI(void) cveDISOpticalFlowRelease(cv::DISOpticalFlow** flow, cv::Ptr<cv::DISOpticalFlow>** sharedPtr);

CVAPI(cv::VariationalRefinement*) cveVariationalRefinementCreate(cv::DenseOpticalFlow** denseFlow, cv::Algorithm** algorithm, cv::Ptr<cv::VariationalRefinement>** sharedPtr);
CVAPI(void) cveVariationalRefinementRelease(cv::VariationalRefinement** flow, cv::Ptr<cv::VariationalRefinement>** sharedPtr);

//CVAPI(cv::Tracker*) cveTrackerCreate(cv::String* trackerType);
CVAPI(void) cveTrackerInit(cv::Tracker* tracker, cv::_InputArray* image, cv::Rect* boundingBox);
CVAPI(bool) cveTrackerUpdate(cv::Tracker* tracker, cv::_InputArray* image, cv::Rect* boundingBox);
//CVAPI(void) cveTrackerRelease(cv::Tracker** tracker);

CVAPI(cv::TrackerMIL*) cveTrackerMILCreate(
	float samplerInitInRadius,
	int samplerInitMaxNegNum,
	float samplerSearchWinSize,
	float samplerTrackInRadius,
	int samplerTrackMaxPosNum,
	int samplerTrackMaxNegNum,
	int featureSetNumFeatures,
	cv::Tracker** tracker,
	cv::Ptr<cv::TrackerMIL>** sharedPtr);
CVAPI(void) cveTrackerMILRelease(cv::Ptr<cv::TrackerMIL>** sharedPtr);

/*
CVAPI(cv::TrackerGOTURN*) cveTrackerGOTURNCreate(
	cv::Tracker** tracker, 
	cv::Ptr<cv::TrackerGOTURN>** sharedPtr,
	cv::String* modelTxt,
	cv::String* modelBin);
CVAPI(void) cveTrackerGOTURNRelease(cv::Ptr<cv::TrackerGOTURN>** sharedPtr);
*/

CVAPI(cv::TrackerDaSiamRPN*) cveTrackerDaSiamRPNCreate(
	cv::String* model,
	cv::String* kernel_cls1,
	cv::String* kernel_r1,
	int backend,
	int target,
	cv::Tracker** tracker,
	cv::Ptr< cv::TrackerDaSiamRPN >** sharedPtr);
CVAPI(void) cveTrackerDaSiamRPNRelease(cv::Ptr< cv::TrackerDaSiamRPN >** sharedPtr);


CVAPI(cv::TrackerNano*) cveTrackerNanoCreate(
	cv::String* backbone,
	cv::String* neckhead,
	int backend,
	int target,
	cv::Tracker** tracker,
	cv::Ptr< cv::TrackerNano >** sharedPtr);
CVAPI(void) cveTrackerNanoRelease(cv::Ptr< cv::TrackerNano >** sharedPtr);

CVAPI(cv::TrackerVit*) cveTrackerVitCreate(
	cv::String* net,
	cv::Scalar* meanValue,
	cv::Scalar* stdValue,
	float trackingScoreThreshold,
	int backend,
	int target,
	cv::Tracker** tracker,
	cv::Ptr<cv::TrackerVit>** sharedPtr);

CVAPI(void) cveTrackerVitRelease(cv::Ptr<cv::TrackerVit>** sharedPtr);

#endif