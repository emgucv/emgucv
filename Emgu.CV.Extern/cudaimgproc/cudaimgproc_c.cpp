//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#include "cudaimgproc_c.h"

void cudaBlendLinear(
	cv::_InputArray* img1, cv::_InputArray* img2,
	cv::_InputArray* weights1, cv::_InputArray* weights2,
	cv::_OutputArray* result, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		cv::cuda::blendLinear(*img1, *img2, *weights1, *weights2, *result, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaCvtColor(cv::_InputArray* src, cv::_OutputArray* dst, int code, int dcn, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		cv::cuda::cvtColor(*src, *dst, code, dcn, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaimgproc();
	#endif	
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaDemosaicing(cv::_InputArray* src, cv::_OutputArray* dst, int code, int dcn, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		cv::cuda::demosaicing(*src, *dst, code, dcn, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaSwapChannels(cv::_InputOutputArray* image, const int* dstOrder, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		cv::cuda::swapChannels(*image, dstOrder, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaAlphaComp(cv::_InputArray* img1, cv::_InputArray* img2, cv::_OutputArray* dst, int alphaOp, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		cv::cuda::alphaComp(*img1, *img2, *dst, alphaOp, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaMeanShiftFiltering(cv::_InputArray* src, cv::_OutputArray* dst, int sp, int sr,
	cv::TermCriteria* criteria, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		cv::cuda::meanShiftFiltering(*src, *dst, sp, sr, *criteria, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaMeanShiftProc(cv::_InputArray* src, cv::_OutputArray* dstr, cv::_OutputArray* dstsp, int sp, int sr,
	cv::TermCriteria* criteria, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		cv::cuda::meanShiftProc(*src, *dstr, *dstsp, sp, sr, *criteria, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaMeanShiftSegmentation(cv::_InputArray* src, cv::_OutputArray* dst, int sp, int sr, int minsize,
	cv::TermCriteria* criteria, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		cv::cuda::meanShiftSegmentation(*src, *dst, sp, sr, minsize, *criteria, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaCalcHist(cv::_InputArray* src, cv::_OutputArray* hist, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		cv::cuda::calcHist(*src, *hist, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaEqualizeHist(cv::_InputArray* src, cv::_OutputArray* dst, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		cv::cuda::equalizeHist(*src, *dst, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaHistEven(cv::_InputArray* src, cv::_OutputArray* hist, int histSize, int lowerLevel, int upperLevel, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		cv::cuda::histEven(*src, *hist, histSize, lowerLevel, upperLevel, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaHistRange(cv::_InputArray* src, cv::_OutputArray* hist, cv::_InputArray* levels, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		cv::cuda::histRange(*src, *hist, *levels, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaBilateralFilter(cv::_InputArray* src, cv::_OutputArray* dst, int kernelSize, float sigmaColor, float sigmaSpatial, int borderMode, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		cv::cuda::bilateralFilter(*src, *dst, kernelSize, sigmaColor, sigmaSpatial, borderMode, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//----------------------------------------------------------------------------
//
//  CudaCLAHE
//
//----------------------------------------------------------------------------
cv::cuda::CLAHE* cudaCLAHECreate(double clipLimit, cv::Size* tileGridSize, cv::Ptr<cv::cuda::CLAHE>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		cv::Size s(tileGridSize->width, tileGridSize->height);
		cv::Ptr<cv::cuda::CLAHE> ptr = cv::cuda::createCLAHE(clipLimit, s);
		*sharedPtr = new cv::Ptr<cv::cuda::CLAHE>(ptr);
		return (*sharedPtr)->get();
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cudaCLAHEApply(cv::cuda::CLAHE* clahe, cv::_InputArray* src, cv::_OutputArray* dst, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		clahe->apply(*src, *dst, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cudaCLAHERelease(cv::Ptr<cv::cuda::CLAHE>** clahe)
{
	try
	{
#ifdef HAVE_OPENCV_CUDAIMGPROC
		delete *clahe;
		*clahe = 0;
#else
		throw_no_cudaimgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//----------------------------------------------------------------------------
//
//  CannyEdgeDetector
//
//----------------------------------------------------------------------------
cv::cuda::CannyEdgeDetector* cudaCreateCannyEdgeDetector(double lowThreshold, double highThreshold, int apertureSize, bool L2gradient, cv::Ptr<cv::cuda::CannyEdgeDetector>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		cv::Ptr<cv::cuda::CannyEdgeDetector> ptr = cv::cuda::createCannyEdgeDetector(lowThreshold, highThreshold, apertureSize, L2gradient);
		*sharedPtr = new cv::Ptr<cv::cuda::CannyEdgeDetector>(ptr);
		return (*sharedPtr)->get();
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cudaCannyEdgeDetectorDetect(cv::cuda::CannyEdgeDetector* detector, cv::_InputArray* src, cv::_OutputArray* edges, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		detector->detect(*src, *edges, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cudaCannyEdgeDetectorRelease(cv::Ptr<cv::cuda::CannyEdgeDetector>** detector)
{
	try
	{
#ifdef HAVE_OPENCV_CUDAIMGPROC
		delete *detector;
		*detector = 0;
#else
		throw_no_cudaimgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//----------------------------------------------------------------------------
//
//  GpuTemplateMatching
//
//----------------------------------------------------------------------------
cv::cuda::TemplateMatching* cudaTemplateMatchingCreate(int srcType, int method, cv::Size* blockSize, cv::Ptr<cv::cuda::TemplateMatching>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		cv::Size s(blockSize->width, blockSize->height);
		cv::Ptr<cv::cuda::TemplateMatching> ptr = cv::cuda::createTemplateMatching(srcType, method, s);
		*sharedPtr = new cv::Ptr<cv::cuda::TemplateMatching>(ptr);
		return (*sharedPtr)->get();
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cudaTemplateMatchingMatch(cv::cuda::TemplateMatching* tm, cv::_InputArray* image, cv::_InputArray* templ, cv::_OutputArray* result, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		tm->match(*image, *templ, *result, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaTemplateMatchingRelease(cv::Ptr<cv::cuda::TemplateMatching>** tm)
{
	try
	{
#ifdef HAVE_OPENCV_CUDAIMGPROC
		delete *tm;
		*tm = 0;
#else
		throw_no_cudaimgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//----------------------------------------------------------------------------
//
//  CudaHoughLinesDetector
//
//----------------------------------------------------------------------------
cv::cuda::HoughLinesDetector* cudaHoughLinesDetectorCreate(float rho, float theta, int threshold, bool doSort, int maxLines, cv::Ptr<cv::cuda::HoughLinesDetector>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		cv::Ptr<cv::cuda::HoughLinesDetector> ptr = cv::cuda::createHoughLinesDetector(rho, theta, threshold, doSort, maxLines);
		*sharedPtr = new cv::Ptr<cv::cuda::HoughLinesDetector>(ptr);
		return (*sharedPtr)->get();
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cudaHoughLinesDetectorDetect(cv::cuda::HoughLinesDetector* detector, cv::_InputArray* src, cv::_OutputArray* lines, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		detector->detect(*src, *lines, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cudaHoughLinesDetectorRelease(cv::Ptr<cv::cuda::HoughLinesDetector>** detector)
{
	try
	{
#ifdef HAVE_OPENCV_CUDAIMGPROC
		delete *detector;
		*detector = 0;
#else
		throw_no_cudaimgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//----------------------------------------------------------------------------
//
//  CudaGeneralizedHough
//
//----------------------------------------------------------------------------
cv::GeneralizedHough* cudaGeneralizedHoughBallardCreate(cv::Algorithm** algorithm, cv::Ptr<cv::GeneralizedHough>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		cv::Ptr<cv::GeneralizedHoughBallard> ptr = cv::cuda::createGeneralizedHoughBallard();
		*sharedPtr = new cv::Ptr<cv::GeneralizedHough>(ptr);
		*algorithm = static_cast<cv::Algorithm*>(ptr.get());
		//The managed code uses the same pointer for the base class and the derived class
		CV_Assert(static_cast<void*>(static_cast<cv::GeneralizedHough*>(ptr.get())) == static_cast<void*>(ptr.get()));
		return (*sharedPtr)->get();
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
cv::GeneralizedHough* cudaGeneralizedHoughGuilCreate(cv::Algorithm** algorithm, cv::Ptr<cv::GeneralizedHough>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		cv::Ptr<cv::GeneralizedHoughGuil> ptr = cv::cuda::createGeneralizedHoughGuil();
		*sharedPtr = new cv::Ptr<cv::GeneralizedHough>(ptr);
		*algorithm = static_cast<cv::Algorithm*>(ptr.get());
		//The managed code uses the same pointer for the base class and the derived class
		CV_Assert(static_cast<void*>(static_cast<cv::GeneralizedHough*>(ptr.get())) == static_cast<void*>(ptr.get()));
		return (*sharedPtr)->get();
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

//----------------------------------------------------------------------------
//
//  CudaHoughSegmentDetector
//
//----------------------------------------------------------------------------
cv::cuda::HoughSegmentDetector* cudaHoughSegmentDetectorCreate(float rho, float theta, int minLineLength, int maxLineGap, int maxLines, cv::Ptr<cv::cuda::HoughSegmentDetector>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		cv::Ptr<cv::cuda::HoughSegmentDetector> ptr = cv::cuda::createHoughSegmentDetector(rho, theta, minLineLength, maxLineGap, maxLines);
		*sharedPtr = new cv::Ptr<cv::cuda::HoughSegmentDetector>(ptr);
		return ptr.get();
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cudaHoughSegmentDetectorDetect(cv::cuda::HoughSegmentDetector* detector, cv::_InputArray* src, cv::_OutputArray* lines, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		detector->detect(*src, *lines, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cudaHoughSegmentDetectorRelease(cv::Ptr<cv::cuda::HoughSegmentDetector>** detector)
{
	try
	{
#ifdef HAVE_OPENCV_CUDAIMGPROC
		delete *detector;
		*detector = 0;
#else
		throw_no_cudaimgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//----------------------------------------------------------------------------
//
//  CudaHoughCirclesDetector
//
//----------------------------------------------------------------------------
cv::cuda::HoughCirclesDetector* cudaHoughCirclesDetectorCreate(float dp, float minDist, int cannyThreshold, int votesThreshold, int minRadius, int maxRadius, int maxCircles, cv::Ptr<cv::cuda::HoughCirclesDetector>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		cv::Ptr<cv::cuda::HoughCirclesDetector> ptr = cv::cuda::createHoughCirclesDetector(dp, minDist, cannyThreshold, votesThreshold, minRadius, maxRadius, maxCircles);
		*sharedPtr = new cv::Ptr<cv::cuda::HoughCirclesDetector>(ptr);
		return ptr.get();
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cudaHoughCirclesDetectorDetect(cv::cuda::HoughCirclesDetector* detector, cv::_InputArray* src, cv::_OutputArray* circles, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		detector->detect(*src, *circles, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cudaHoughCirclesDetectorRelease(cv::Ptr<cv::cuda::HoughCirclesDetector>** detector)
{
	try
	{
#ifdef HAVE_OPENCV_CUDAIMGPROC
		delete *detector;
		*detector = 0;
#else
		throw_no_cudaimgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaGammaCorrection(cv::_InputArray* src, cv::_OutputArray* dst, bool forward, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		cv::cuda::gammaCorrection(*src, *dst, forward, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaConnectedComponents(cv::_InputArray* image, cv::_OutputArray* labels, int connectivity, int ltype, int ccltype)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		if (image->empty())
			CV_Error(cv::Error::StsBadArg, "The image is empty");
		cv::cuda::connectedComponents(*image, *labels, connectivity, ltype, static_cast<cv::cuda::ConnectedComponentsAlgorithmsTypes>(ccltype));
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

#ifdef HAVE_OPENCV_CUDAIMGPROC
static cv::cuda::MomentsOrder checkMomentsOrder(int order)
{
	if (order != cv::cuda::FIRST_ORDER_MOMENTS && order != cv::cuda::SECOND_ORDER_MOMENTS && order != cv::cuda::THIRD_ORDER_MOMENTS)
		CV_Error(cv::Error::StsOutOfRange, "The order of the moments must be 1, 2 or 3");
	return static_cast<cv::cuda::MomentsOrder>(order);
}

// cv::cuda::spatialMoments only checks the depth of the source.
static void checkMomentsSource(cv::_InputArray* src, int momentsType)
{
	if (src->empty())
		CV_Error(cv::Error::StsBadArg, "The source is empty");
	if (src->channels() != 1)
		CV_Error(cv::Error::BadNumChannels, "The source must have a single channel");
	if (momentsType != CV_32F && momentsType != CV_64F)
		CV_Error(cv::Error::StsBadArg, "The type of the moments must be CV_32F or CV_64F");
}
#endif

int cudaNumMoments(int order)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		return cv::cuda::numMoments(checkMomentsOrder(order));
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cudaSpatialMoments(cv::_InputArray* src, cv::_OutputArray* moments, bool binaryImage, int order, int momentsType, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		cv::cuda::MomentsOrder momentsOrder = checkMomentsOrder(order);
		checkMomentsSource(src, momentsType);
		cv::cuda::spatialMoments(*src, *moments, binaryImage, momentsOrder, momentsType, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaMoments(cv::_InputArray* src, bool binaryImage, int order, int momentsType, cv::Moments* moments)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		cv::cuda::MomentsOrder momentsOrder = checkMomentsOrder(order);
		checkMomentsSource(src, momentsType);
		*moments = cv::cuda::moments(*src, binaryImage, momentsOrder, momentsType);
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaConvertSpatialMoments(cv::Mat* spatialMoments, int order, int momentsType, cv::Moments* moments)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		cv::cuda::MomentsOrder momentsOrder = checkMomentsOrder(order);
		// cv::cuda::convertSpatialMoments reads the elements without any check of the type or the size.
		if (momentsType != CV_32F && momentsType != CV_64F)
			CV_Error(cv::Error::StsBadArg, "The type of the moments must be CV_32F or CV_64F");
		if (spatialMoments->type() != momentsType)
			CV_Error(cv::Error::StsUnsupportedFormat, "The spatial moments do not have the given type");
		if (spatialMoments->dims > 2 || !spatialMoments->isContinuous() || spatialMoments->total() < (size_t)cv::cuda::numMoments(momentsOrder))
			CV_Error(cv::Error::StsBadSize, "The spatial moments have too few elements for the given order");
		*moments = cv::cuda::convertSpatialMoments(spatialMoments->reshape(1, 1), momentsOrder, momentsType);
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaEvenLevels(cv::_OutputArray* levels, int nLevels, int lowerLevel, int upperLevel, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAIMGPROC
		if (nLevels < 2)
			CV_Error(cv::Error::StsOutOfRange, "There must be at least 2 levels");
		if (lowerLevel >= upperLevel)
			CV_Error(cv::Error::StsOutOfRange, "The lower level must be less than the upper level");
		cv::cuda::evenLevels(*levels, nLevels, lowerLevel, upperLevel, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaimgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
