//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#include "cudawarping_c.h"


void cudaPyrDown(cv::_InputArray* src, cv::_OutputArray* dst, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAWARPING
		cv::cuda::pyrDown(*src, *dst, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudawarping();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaPyrUp(cv::_InputArray* src, cv::_OutputArray* dst, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAWARPING
		cv::cuda::pyrUp(*src, *dst, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudawarping();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaWarpAffine(cv::_InputArray* src, cv::_OutputArray* dst, cv::_InputArray* M, cv::Size* dSize, int flags, int borderMode, cv::Scalar* borderValue, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAWARPING
		cv::cuda::warpAffine(*src, *dst, *M, *dSize, flags, borderMode, *borderValue, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudawarping();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaWarpPerspective(cv::_InputArray* src, cv::_OutputArray* dst, cv::_InputArray* M, cv::Size* size, int flags, int borderMode, cv::Scalar* borderValue, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAWARPING
		cv::cuda::warpPerspective(*src, *dst, *M, *size, flags, borderMode, *borderValue, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudawarping();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaRemap(cv::_InputArray* src, cv::_OutputArray* dst, cv::_InputArray* xmap, cv::_InputArray* ymap, int interpolation, int borderMode, cv::Scalar* borderValue, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAWARPING
		cv::cuda::remap(*src, *dst, *xmap, *ymap, interpolation, borderMode, *borderValue, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudawarping();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaResize(cv::_InputArray* src, cv::_OutputArray* dst, cv::Size* dsize, double fx, double fy, int interpolation, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAWARPING
			cv::cuda::resize(*src, *dst, *dsize, fx, fy, interpolation, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudawarping();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaRotate(cv::_InputArray* src, cv::_OutputArray* dst, cv::Size* dSize, double angle, double xShift, double yShift, int interpolation, cv::cuda::Stream* s)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAWARPING
		cv::cuda::rotate(*src, *dst, *dSize, angle, xShift, yShift, interpolation, s ? *s : cv::cuda::Stream::Null());
	#else
		throw_no_cudawarping();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

#ifdef HAVE_OPENCV_CUDAWARPING
// The build*Maps functions only check the number of rows and columns of the matrix. With more than one channel the
// coefficients sent to the device would be left uninitialized.
static void checkWarpMapArguments(cv::_InputArray* M, cv::Size* dsize)
{
	if (M->channels() != 1 || (M->depth() != CV_32F && M->depth() != CV_64F))
		CV_Error(cv::Error::StsUnsupportedFormat, "The transformation matrix must be a single channel matrix of CV_32F or CV_64F");
	if (dsize->width <= 0 || dsize->height <= 0)
		CV_Error(cv::Error::StsBadSize, "The size of the maps must be positive");
}
#endif

void cudaBuildWarpAffineMaps(cv::_InputArray* M, bool inverse, cv::Size* dsize, cv::_OutputArray* xmap, cv::_OutputArray* ymap, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAWARPING
		checkWarpMapArguments(M, dsize);
		cv::cuda::buildWarpAffineMaps(*M, inverse, *dsize, *xmap, *ymap, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudawarping();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaBuildWarpPerspectiveMaps(cv::_InputArray* M, bool inverse, cv::Size* dsize, cv::_OutputArray* xmap, cv::_OutputArray* ymap, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAWARPING
		checkWarpMapArguments(M, dsize);
		cv::cuda::buildWarpPerspectiveMaps(*M, inverse, *dsize, *xmap, *ymap, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudawarping();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
