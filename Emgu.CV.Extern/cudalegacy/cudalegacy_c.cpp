//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#include "cudalegacy_c.h"


//----------------------------------------------------------------------------
//
//  Cuda BackgroundSubtractorGMG
//
//----------------------------------------------------------------------------
CVAPI(cv::cuda::BackgroundSubtractorGMG*) cudaBackgroundSubtractorGMGCreate(
	int initializationFrames,
	double decisionThreshold,
	cv::Ptr<cv::cuda::BackgroundSubtractorGMG>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDALEGACY
		cv::Ptr<cv::cuda::BackgroundSubtractorGMG> ptr = cv::cuda::createBackgroundSubtractorGMG(initializationFrames, decisionThreshold);
		*sharedPtr = new cv::Ptr<cv::cuda::BackgroundSubtractorGMG>(ptr);
		return ptr.get();
	#else
		throw_no_cudalegacy();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cudaBackgroundSubtractorGMGApply(cv::cuda::BackgroundSubtractorGMG* gmg, cv::_InputArray* frame, cv::_OutputArray* fgMask, double learningRate, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDALEGACY
		gmg->apply(*frame, *fgMask, learningRate, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudalegacy();
	#endif	
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cudaBackgroundSubtractorGMGRelease(cv::Ptr<cv::cuda::BackgroundSubtractorGMG>** gmg)
{
	try
	{
#ifdef HAVE_OPENCV_CUDALEGACY
		delete *gmg;
		*gmg = 0;
#else
		throw_no_cudalegacy();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}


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
	cv::Ptr<cv::cuda::BackgroundSubtractorFGD>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDALEGACY
		cv::cuda::FGDParams p;
		p.Lc = Lc;
		p.N1c = N1c;
		p.N2c = N2c;
		p.Lcc = Lcc;
		p.N1cc = N1cc;
		p.N2cc = N2cc;
		p.is_obj_without_holes = isObjWithoutHoles;
		p.perform_morphing = performMorphing;
		p.alpha1 = alpha1;
		p.alpha2 = alpha2;
		p.alpha3 = alpha3;
		p.delta = delta;
		p.T = T;
		p.minArea = minArea;
		cv::Ptr<cv::cuda::BackgroundSubtractorFGD> fgdPtr = cv::cuda::createBackgroundSubtractorFGD(p);
		*sharedPtr = new cv::Ptr<cv::cuda::BackgroundSubtractorFGD>(fgdPtr);
		return fgdPtr.get();
	#else
	throw_no_cudalegacy();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cudaBackgroundSubtractorFGDApply(cv::cuda::BackgroundSubtractorFGD* fgd, cv::_InputArray* frame, cv::_OutputArray* fgMask, double learningRate)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDALEGACY
		fgd->apply(*frame, *fgMask, learningRate);
	#else
	throw_no_cudalegacy();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cudaBackgroundSubtractorFGDRelease(cv::Ptr<cv::cuda::BackgroundSubtractorFGD>** fgd)
{
	try
	{
#ifdef HAVE_OPENCV_CUDALEGACY
		delete *fgd;
		*fgd = 0;
#else
		throw_no_cudalegacy();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::cuda::ImagePyramid* cudaImagePyramidCreate(cv::_InputArray* img, int nLayers, cv::cuda::Stream* stream, cv::Ptr<cv::cuda::ImagePyramid>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDALEGACY
		if (img->empty())
			CV_Error(cv::Error::StsBadArg, "The image is empty");
		cv::Ptr<cv::cuda::ImagePyramid> ptr = cv::cuda::createImagePyramid(*img, nLayers, stream ? *stream : cv::cuda::Stream::Null());
		*sharedPtr = new cv::Ptr<cv::cuda::ImagePyramid>(ptr);
		return (*sharedPtr)->get();
	#else
		throw_no_cudalegacy();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cudaImagePyramidGetLayer(cv::cuda::ImagePyramid* pyramid, cv::_OutputArray* outImg, cv::Size* outRoi, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDALEGACY
		pyramid->getLayer(*outImg, *outRoi, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudalegacy();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaImagePyramidRelease(cv::Ptr<cv::cuda::ImagePyramid>** pyramid)
{
	try
	{
#ifdef HAVE_OPENCV_CUDALEGACY
		delete *pyramid;
		*pyramid = 0;
#else
		throw_no_cudalegacy();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaCalcOpticalFlowBM(
	cv::cuda::GpuMat* prev, cv::cuda::GpuMat* curr, cv::Size* blockSize, cv::Size* shiftSize, cv::Size* maxRange, bool usePrevious,
	cv::cuda::GpuMat* velx, cv::cuda::GpuMat* vely, cv::cuda::GpuMat* buf, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDALEGACY
		// cv::cuda::calcOpticalFlowBM divides by the shift size and sizes its search pattern from the maximum range,
		// without checking any of the three sizes.
		if (prev->empty())
			CV_Error(cv::Error::StsBadArg, "The previous image is empty");
		if (blockSize->width <= 0 || blockSize->height <= 0 || blockSize->width > prev->cols || blockSize->height > prev->rows)
			CV_Error(cv::Error::StsBadSize, "The block size must be positive and not larger than the image");
		if (shiftSize->width <= 0 || shiftSize->height <= 0)
			CV_Error(cv::Error::StsBadSize, "The shift size must be positive");
		// The offsets of the search pattern are stored as short
		if (maxRange->width < 0 || maxRange->height < 0 || maxRange->width > 1024 || maxRange->height > 1024)
			CV_Error(cv::Error::StsOutOfRange, "The maximum range must be between 0 and 1024");
		if (usePrevious)
		{
			cv::Size velSize((prev->cols - blockSize->width + shiftSize->width) / shiftSize->width, (prev->rows - blockSize->height + shiftSize->height) / shiftSize->height);
			if (velx->size() != velSize || vely->size() != velSize || velx->type() != CV_32FC1 || vely->type() != CV_32FC1)
				CV_Error(cv::Error::StsBadArg, "To use the previous velocity, velx and vely must hold the result of an earlier call with the same sizes");
		}
		cv::cuda::calcOpticalFlowBM(*prev, *curr, *blockSize, *shiftSize, *maxRange, usePrevious, *velx, *vely, *buf, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudalegacy();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
