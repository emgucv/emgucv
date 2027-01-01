//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#pragma once
#ifndef EMGU_CUDALEGACY_C_H
#define EMGU_CUDLEGACY_C_H

#include "opencv2/opencv_modules.hpp"
#include "opencv2/core.hpp"
#include "cvapi_compat.h"
#include "emgu_error.h"

#ifdef HAVE_OPENCV_CUDALEGACY
//#include "opencv2/cuda.hpp"
#include "opencv2/cudalegacy.hpp"
#include "opencv2/core/cuda.hpp"
//#include "opencv2/core/types_c.h"
#include "emgu_c.h"
#else
static inline CV_NORETURN void throw_no_cudalegacy() { CV_Error(cv::Error::StsBadFunc, "The library is compiled without CUDA Legacy support. To use this module, please switch to the Emgu CV runtime with CUDA support."); }
namespace cv
{
	namespace cuda
	{
		class BackgroundSubtractorGMG
		{
		};

		class BackgroundSubtractorFGD
		{
			
		};

		class ImagePyramid
		{
		};
	}
}
#endif

//----------------------------------------------------------------------------
//
//  Cuda GMG
//
//----------------------------------------------------------------------------
CVAPI(cv::cuda::BackgroundSubtractorGMG*) cudaBackgroundSubtractorGMGCreate(
	int initializationFrames,
	double decisionThreshold,
	cv::Ptr<cv::cuda::BackgroundSubtractorGMG>** sharedPtr);
CVAPI(void) cudaBackgroundSubtractorGMGApply(cv::cuda::BackgroundSubtractorGMG* gmg, cv::_InputArray* frame, cv::_OutputArray* fgMask, double learningRate, cv::cuda::Stream* stream);
CVAPI(void) cudaBackgroundSubtractorGMGRelease(cv::Ptr<cv::cuda::BackgroundSubtractorGMG>** gmg);

//----------------------------------------------------------------------------
//
//  Cuda BackgroundSubtractorFGD
//
//----------------------------------------------------------------------------
CVAPI(cv::cuda::BackgroundSubtractorFGD*) cudaBackgroundSubtractorFGDCreate(
	int Lc,
	int N1c,
	int N2c,
	int Lcc,
	int N1cc,
	int N2cc,
	bool isObjWithoutHoles,
	int performMorphing,
	float alpha1,
	float alpha2,
	float alpha3,
	float delta,
	float T,
	float minArea,
	cv::Ptr<cv::cuda::BackgroundSubtractorFGD>** sharedPtr);
CVAPI(void) cudaBackgroundSubtractorFGDApply(cv::cuda::BackgroundSubtractorFGD* fgd, cv::_InputArray* frame, cv::_OutputArray* fgMask, double learningRate);
CVAPI(void) cudaBackgroundSubtractorFGDRelease(cv::Ptr<cv::cuda::BackgroundSubtractorFGD>** fgd);

//----------------------------------------------------------------------------
//
//  Cuda ImagePyramid
//
//----------------------------------------------------------------------------
CVAPI(cv::cuda::ImagePyramid*) cudaImagePyramidCreate(cv::_InputArray* img, int nLayers, cv::cuda::Stream* stream, cv::Ptr<cv::cuda::ImagePyramid>** sharedPtr);
CVAPI(void) cudaImagePyramidGetLayer(cv::cuda::ImagePyramid* pyramid, cv::_OutputArray* outImg, cv::Size* outRoi, cv::cuda::Stream* stream);
CVAPI(void) cudaImagePyramidRelease(cv::Ptr<cv::cuda::ImagePyramid>** pyramid);

CVAPI(void) cudaCalcOpticalFlowBM(
	cv::cuda::GpuMat* prev, cv::cuda::GpuMat* curr, cv::Size* blockSize, cv::Size* shiftSize, cv::Size* maxRange, bool usePrevious,
	cv::cuda::GpuMat* velx, cv::cuda::GpuMat* vely, cv::cuda::GpuMat* buf, cv::cuda::Stream* stream);

#endif

