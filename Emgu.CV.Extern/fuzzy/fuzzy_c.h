//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#pragma once
#ifndef EMGU_FUZZY_C_H
#define EMGU_FUZZY_C_H

#include "opencv2/opencv_modules.hpp"
#include "opencv2/core/core.hpp"
#include "cvapi_compat.h"
#include "emgu_error.h"

#ifdef HAVE_OPENCV_FUZZY
#include "opencv2/fuzzy.hpp"
#else

static inline CV_NORETURN void throw_no_fuzzy() { CV_Error(cv::Error::StsBadFunc, "The library is compiled without Fuzzy support. To use this module, please switch to the full Emgu CV runtime."); }

#endif

CVAPI(void) cveFtCreateKernel(cv::_InputArray* A, cv::_InputArray* B, cv::_OutputArray* kernel, int chn);
CVAPI(void) cveFtcreateKernelFromFunction(int function, int radius, cv::_OutputArray* kernel, int chn);

CVAPI(void) cveFtInpaint(cv::Mat* image, cv::Mat* mask, cv::Mat* output, int radius, int function, int algorithm);
CVAPI(void) cveFtFilter(cv::Mat* image, cv::Mat* kernel, cv::Mat* output);

CVAPI(void) cveFtFT02DComponents(cv::_InputArray* matrix, cv::_InputArray* kernel, cv::_OutputArray* components, cv::_InputArray* mask);
CVAPI(void) cveFtFT02DInverseFT(cv::_InputArray* components, cv::_InputArray* kernel, cv::_OutputArray* output, int width, int height);
CVAPI(void) cveFtFT02DProcess(cv::_InputArray* matrix, cv::_InputArray* kernel, cv::_OutputArray* output, cv::_InputArray* mask);
CVAPI(int) cveFtFT02DIteration(cv::_InputArray* matrix, cv::_InputArray* kernel, cv::_OutputArray* output, cv::_InputArray* mask, cv::_OutputArray* maskOutput, bool firstStop);
CVAPI(void) cveFtFT02DFLProcess(cv::_InputArray* matrix, int radius, cv::_OutputArray* output);
CVAPI(void) cveFtFT02DFLProcessFloat(cv::_InputArray* matrix, int radius, cv::_OutputArray* output);
CVAPI(void) cveFtFT12DComponents(cv::_InputArray* matrix, cv::_InputArray* kernel, cv::_OutputArray* components);
CVAPI(void) cveFtFT12DPolynomial(cv::_InputArray* matrix, cv::_InputArray* kernel, cv::_OutputArray* c00, cv::_OutputArray* c10, cv::_OutputArray* c01, cv::_OutputArray* components, cv::_InputArray* mask);
CVAPI(void) cveFtFT12DCreatePolynomMatrixVertical(int radius, cv::_OutputArray* matrix, int chn);
CVAPI(void) cveFtFT12DCreatePolynomMatrixHorizontal(int radius, cv::_OutputArray* matrix, int chn);
CVAPI(void) cveFtFT12DProcess(cv::_InputArray* matrix, cv::_InputArray* kernel, cv::_OutputArray* output, cv::_InputArray* mask);
CVAPI(void) cveFtFT12DInverseFT(cv::_InputArray* components, cv::_InputArray* kernel, cv::_OutputArray* output, int width, int height);
#endif
