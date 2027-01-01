//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#include "cudastereo_c.h"

cv::cuda::StereoBM* cudaStereoBMCreate(int numDisparities, int blockSize, cv::Ptr<cv::cuda::StereoBM>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDASTEREO
		cv::Ptr<cv::cuda::StereoBM> ptr = cv::cuda::createStereoBM(numDisparities, blockSize);
		*sharedPtr = new cv::Ptr<cv::cuda::StereoBM>(ptr);
		return (*sharedPtr)->get();
	#else
		throw_no_cudastereo();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cudaStereoBMFindStereoCorrespondence(cv::cuda::StereoBM* stereo, cv::_InputArray* left, cv::_InputArray* right, cv::_OutputArray* disparity, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDASTEREO
		stereo->compute(*left, *right, *disparity, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudastereo();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaStereoBMRelease(cv::Ptr<cv::cuda::StereoBM>** stereoBM)
{
	try
	{
#ifdef HAVE_OPENCV_CUDASTEREO
		delete *stereoBM;
		*stereoBM = 0;
#else
		throw_no_cudastereo();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::cuda::StereoConstantSpaceBP* cudaStereoConstantSpaceBPCreate(int ndisp, int iters, int levels, int nr_plane, cv::Ptr<cv::cuda::StereoConstantSpaceBP>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDASTEREO
		cv::Ptr<cv::cuda::StereoConstantSpaceBP> ptr = cv::cuda::createStereoConstantSpaceBP(ndisp, iters, levels, nr_plane, CV_32F);
		*sharedPtr = new cv::Ptr<cv::cuda::StereoConstantSpaceBP>(ptr);
		return ptr.get();
	#else
		throw_no_cudastereo();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cudaStereoConstantSpaceBPFindStereoCorrespondence(cv::cuda::StereoConstantSpaceBP* stereo, cv::_InputArray* left, cv::_InputArray* right, cv::_OutputArray* disparity, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDASTEREO
		stereo->compute(*left, *right, *disparity, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudastereo();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaStereoConstantSpaceBPRelease(cv::Ptr<cv::cuda::StereoConstantSpaceBP>** stereo)
{
	try
	{
#ifdef HAVE_OPENCV_CUDASTEREO
		delete *stereo;
		*stereo = 0;
#else
		throw_no_cudastereo();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::cuda::DisparityBilateralFilter* cudaDisparityBilateralFilterCreate(int ndisp, int radius, int iters, cv::Ptr<cv::cuda::DisparityBilateralFilter>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDASTEREO
		cv::Ptr<cv::cuda::DisparityBilateralFilter> ptr = cv::cuda::createDisparityBilateralFilter(ndisp, radius, iters);
		*sharedPtr = new cv::Ptr<cv::cuda::DisparityBilateralFilter>(ptr);
		return ptr.get();
	#else
		throw_no_cudastereo();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cudaDisparityBilateralFilterApply(cv::cuda::DisparityBilateralFilter* filter, cv::_InputArray* disparity, cv::_InputArray* image, cv::_OutputArray* dst, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDASTEREO
		filter->apply(*disparity, *image, *dst, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudastereo();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaDisparityBilateralFilterRelease(cv::Ptr<cv::cuda::DisparityBilateralFilter>** filter)
{
	try
	{
#ifdef HAVE_OPENCV_CUDASTEREO
		delete *filter;
		*filter = 0;
#else
		throw_no_cudastereo();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaDrawColorDisp(cv::_InputArray* srcDisp, cv::_OutputArray* dstDisp, int ndisp, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDASTEREO
		cv::cuda::drawColorDisp(*srcDisp, *dstDisp, ndisp, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudastereo();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::cuda::StereoBeliefPropagation* cudaStereoBeliefPropagationCreate(int ndisp, int iters, int levels, int msgType, cv::Ptr<cv::cuda::StereoBeliefPropagation>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDASTEREO
		if (ndisp <= 0 || iters <= 0 || levels <= 0)
			CV_Error(cv::Error::StsOutOfRange, "ndisp, iters and levels must be positive");
		if (msgType != CV_32F && msgType != CV_16S)
			CV_Error(cv::Error::StsBadArg, "The message type must be CV_32F or CV_16S");
		cv::Ptr<cv::cuda::StereoBeliefPropagation> ptr = cv::cuda::createStereoBeliefPropagation(ndisp, iters, levels, msgType);
		*sharedPtr = new cv::Ptr<cv::cuda::StereoBeliefPropagation>(ptr);
		return (*sharedPtr)->get();
	#else
		throw_no_cudastereo();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cudaStereoBeliefPropagationCompute(cv::cuda::StereoBeliefPropagation* stereo, cv::_InputArray* left, cv::_InputArray* right, cv::_OutputArray* disparity, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDASTEREO
		if (left->empty() || right->empty())
			CV_Error(cv::Error::StsBadArg, "The left and right images must not be empty");
		stereo->compute(*left, *right, *disparity, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudastereo();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaStereoBeliefPropagationComputeData(cv::cuda::StereoBeliefPropagation* stereo, cv::_InputArray* data, cv::_OutputArray* disparity, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDASTEREO
		if (data->empty())
			CV_Error(cv::Error::StsBadArg, "The data cost must not be empty");
		stereo->compute(*data, *disparity, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudastereo();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaStereoBeliefPropagationEstimateRecommendedParams(int width, int height, int* ndisp, int* iters, int* levels)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDASTEREO
		if (width <= 0 || height <= 0)
			CV_Error(cv::Error::StsBadSize, "The width and height must be positive");
		cv::cuda::StereoBeliefPropagation::estimateRecommendedParams(width, height, *ndisp, *iters, *levels);
	#else
		throw_no_cudastereo();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaStereoBeliefPropagationRelease(cv::Ptr<cv::cuda::StereoBeliefPropagation>** stereo)
{
	try
	{
#ifdef HAVE_OPENCV_CUDASTEREO
		delete *stereo;
		*stereo = 0;
#else
		throw_no_cudastereo();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::cuda::StereoSGM* cudaStereoSGMCreate(int minDisparity, int numDisparities, int p1, int p2, int uniquenessRatio, int mode, cv::Ptr<cv::cuda::StereoSGM>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDASTEREO
		if (numDisparities != 64 && numDisparities != 128 && numDisparities != 256)
			CV_Error(cv::Error::StsBadArg, "The number of disparities must be 64, 128 or 256");
		if (mode != cv::cuda::StereoSGM::MODE_HH && mode != cv::cuda::StereoSGM::MODE_HH4)
			CV_Error(cv::Error::StsBadArg, "The mode must be MODE_HH or MODE_HH4");
		cv::Ptr<cv::cuda::StereoSGM> ptr = cv::cuda::createStereoSGM(minDisparity, numDisparities, p1, p2, uniquenessRatio, mode);
		*sharedPtr = new cv::Ptr<cv::cuda::StereoSGM>(ptr);
		return (*sharedPtr)->get();
	#else
		throw_no_cudastereo();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cudaStereoSGMCompute(cv::cuda::StereoSGM* stereo, cv::_InputArray* left, cv::_InputArray* right, cv::_OutputArray* disparity, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDASTEREO
		if (left->empty() || right->empty())
			CV_Error(cv::Error::StsBadArg, "The left and right images must not be empty");
		stereo->compute(*left, *right, *disparity, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudastereo();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaStereoSGMRelease(cv::Ptr<cv::cuda::StereoSGM>** stereo)
{
	try
	{
#ifdef HAVE_OPENCV_CUDASTEREO
		delete *stereo;
		*stereo = 0;
#else
		throw_no_cudastereo();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaReprojectImageTo3D(cv::_InputArray* disp, cv::_OutputArray* xyzw, cv::_InputArray* Q, int dstCn, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDASTEREO
		if (disp->empty())
			CV_Error(cv::Error::StsBadArg, "The disparity is empty");
		// cv::cuda::reprojectImageTo3D needs a continuous CV_32F matrix, and cv::stereoRectify returns a CV_64F one.
		cv::Mat q = Q->getMat();
		if (q.rows != 4 || q.cols != 4 || q.channels() != 1 || (q.depth() != CV_32F && q.depth() != CV_64F))
			CV_Error(cv::Error::StsBadArg, "Q must be a 4x4 single channel matrix of CV_32F or CV_64F");
		cv::Mat q32;
		q.convertTo(q32, CV_32F);
		cv::cuda::reprojectImageTo3D(*disp, *xyzw, q32, dstCn, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudastereo();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
