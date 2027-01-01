//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#pragma once
#ifndef EMGU_CUDAWARPING_C_H
#define EMGU_CUDAWARPING_C_H

#include "opencv2/opencv_modules.hpp"
#include "opencv2/core.hpp"
#include "cvapi_compat.h"
#include "emgu_error.h"

#ifdef HAVE_OPENCV_CUDAWARPING
#include "opencv2/cudaarithm.hpp"
#include "opencv2/cudawarping.hpp"
#include "opencv2/core/cuda.hpp"
//#include "opencv2/core/types_c.h"
#include "emgu_c.h"
#else
static inline CV_NORETURN void throw_no_cudawarping() { CV_Error(cv::Error::StsBadFunc, "The library is compiled without CUDA Warping support. To use this module, please switch to the Emgu CV runtime with CUDA support."); }
#endif

CVAPI(void) cudaPyrDown(cv::_InputArray* src, cv::_OutputArray* dst, cv::cuda::Stream* stream);

CVAPI(void) cudaPyrUp(cv::_InputArray* src, cv::_OutputArray* dst, cv::cuda::Stream* stream);

CVAPI(void) cudaWarpAffine(cv::_InputArray* src, cv::_OutputArray* dst, cv::_InputArray* M, cv::Size* dSize, int flags, int borderMode, cv::Scalar* borderValue, cv::cuda::Stream* stream);

CVAPI(void) cudaWarpPerspective(cv::_InputArray* src, cv::_OutputArray* dst,  cv::_InputArray* M, cv::Size* size, int flags, int borderMode, cv::Scalar* borderValue, cv::cuda::Stream* stream);

CVAPI(void) cudaRemap(cv::_InputArray* src, cv::_OutputArray* dst, cv::_InputArray* xmap, cv::_InputArray* ymap, int interpolation, int borderMode, cv::Scalar* borderValue, cv::cuda::Stream* stream);

CVAPI(void) cudaResize(cv::_InputArray* src, cv::_OutputArray* dst, cv::Size* dsize, double fx, double fy, int interpolation, cv::cuda::Stream* stream);

CVAPI(void) cudaRotate(cv::_InputArray* src, cv::_OutputArray* dst, cv::Size* dSize, double angle, double xShift, double yShift, int interpolation, cv::cuda::Stream* s);

CVAPI(void) cudaBuildWarpAffineMaps(cv::_InputArray* M, bool inverse, cv::Size* dsize, cv::_OutputArray* xmap, cv::_OutputArray* ymap, cv::cuda::Stream* stream);

CVAPI(void) cudaBuildWarpPerspectiveMaps(cv::_InputArray* M, bool inverse, cv::Size* dsize, cv::_OutputArray* xmap, cv::_OutputArray* ymap, cv::cuda::Stream* stream);

#endif