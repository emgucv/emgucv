//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#include "fuzzy_c.h"

#ifdef HAVE_OPENCV_FUZZY
namespace
{
	// OpenCV divides by the radius of the kernel, and crashes if it is 0
	void checkKernel(const cv::_InputArray& kernel)
	{
		CV_Assert(kernel.cols() >= 3 && kernel.rows() >= 3 && "The kernel must have at least 3 rows and 3 columns");
	}

	void checkFunction(int function, int radius)
	{
		CV_CheckEQ(function, static_cast<int>(cv::ft::LINEAR), "OpenCV only implements the linear function");
		CV_CheckGT(radius, 0, "The radius must be positive");
	}

	cv::Mat checkMask(const cv::_InputArray* mask, const cv::Size& size)
	{
		cv::Mat m;
		if (mask)
			m = mask->getMat();
		CV_Assert(m.empty() || (m.channels() == 1 && m.elemSize1() == 1 && m.size() == size));
		return m;
	}

	void checkFLInput(const cv::_InputArray& matrix, int radius)
	{
		// OpenCV reads any image as 8-bit, and the sums overflow if the radius is larger than 53
		CV_Assert(!matrix.empty() && matrix.type() == CV_8UC3);
		CV_Assert(radius >= 1 && radius <= 53);
	}

	// OpenCV writes to the output before it has read all of the input, so they can't share the data
	cv::Mat copyInput(const cv::_InputArray& input)
	{
		CV_Assert(!input.empty());
		return input.getMat().clone();
	}
}
#endif


void cveFtCreateKernel(cv::_InputArray* A, cv::_InputArray* B, cv::_OutputArray* kernel, int chn)
{
	try
	{
	#ifdef HAVE_OPENCV_FUZZY
		cv::ft::createKernel(*A, *B, *kernel, chn);
	#else
		throw_no_fuzzy();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveFtcreateKernelFromFunction(int function, int radius, cv::_OutputArray* kernel, int chn)
{
	try
	{
	#ifdef HAVE_OPENCV_FUZZY
		checkFunction(function, radius);
		cv::ft::createKernel(function, radius, *kernel, chn);
	#else
		throw_no_fuzzy();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveFtInpaint(cv::Mat* image, cv::Mat* mask, cv::Mat* output, int radius, int function, int algorithm)
{
	try
	{
	#ifdef HAVE_OPENCV_FUZZY
		checkFunction(function, radius);
		CV_Assert(algorithm == cv::ft::ONE_STEP || algorithm == cv::ft::MULTI_STEP || algorithm == cv::ft::ITERATIVE);
		const cv::_InputArray maskArray(*mask);
		const cv::Mat m = checkMask(&maskArray, image->size()).clone();
		// OpenCV never returns if all the pixels are unknown
		CV_Assert(!m.empty() && cv::countNonZero(m) > 0 && "The mask must have at least one known pixel");
		cv::ft::inpaint(copyInput(*image), m, *output, radius, function, algorithm);
	#else
		throw_no_fuzzy();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveFtFilter(cv::Mat* image, cv::Mat* kernel, cv::Mat* output)
{
	try
	{
	#ifdef HAVE_OPENCV_FUZZY
		checkKernel(*kernel);
		cv::ft::filter(copyInput(*image), *kernel, *output);
	#else
		throw_no_fuzzy();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveFtFT02DComponents(cv::_InputArray* matrix, cv::_InputArray* kernel, cv::_OutputArray* components, cv::_InputArray* mask)
{
	try
	{
	#ifdef HAVE_OPENCV_FUZZY
		checkKernel(*kernel);
		const cv::Mat m = checkMask(mask, matrix->size());
		cv::ft::FT02D_components(copyInput(*matrix), *kernel, *components, m);
	#else
		throw_no_fuzzy();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveFtFT02DInverseFT(cv::_InputArray* components, cv::_InputArray* kernel, cv::_OutputArray* output, int width, int height)
{
	try
	{
	#ifdef HAVE_OPENCV_FUZZY
		checkKernel(*kernel);
		CV_Assert(components->type() == CV_32FC1 && width > 0 && height > 0);
		cv::ft::FT02D_inverseFT(copyInput(*components), *kernel, *output, width, height);
	#else
		throw_no_fuzzy();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveFtFT02DProcess(cv::_InputArray* matrix, cv::_InputArray* kernel, cv::_OutputArray* output, cv::_InputArray* mask)
{
	try
	{
	#ifdef HAVE_OPENCV_FUZZY
		checkKernel(*kernel);
		const cv::Mat m = checkMask(mask, matrix->size());
		cv::ft::FT02D_process(copyInput(*matrix), *kernel, *output, m);
	#else
		throw_no_fuzzy();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
int cveFtFT02DIteration(cv::_InputArray* matrix, cv::_InputArray* kernel, cv::_OutputArray* output, cv::_InputArray* mask, cv::_OutputArray* maskOutput, bool firstStop)
{
	try
	{
	#ifdef HAVE_OPENCV_FUZZY
		checkKernel(*kernel);
		const cv::Mat m = checkMask(mask, matrix->size()).clone();
		CV_Assert(!m.empty());
		return cv::ft::FT02D_iteration(copyInput(*matrix), *kernel, *output, m, maskOutput ? *maskOutput : static_cast<const cv::_OutputArray&>(cv::noArray()), firstStop);
	#else
		throw_no_fuzzy();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveFtFT02DFLProcess(cv::_InputArray* matrix, int radius, cv::_OutputArray* output)
{
	try
	{
	#ifdef HAVE_OPENCV_FUZZY
		checkFLInput(*matrix, radius);
		cv::ft::FT02D_FL_process(*matrix, radius, *output);
	#else
		throw_no_fuzzy();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveFtFT02DFLProcessFloat(cv::_InputArray* matrix, int radius, cv::_OutputArray* output)
{
	try
	{
	#ifdef HAVE_OPENCV_FUZZY
		checkFLInput(*matrix, radius);
		cv::ft::FT02D_FL_process_float(*matrix, radius, *output);
	#else
		throw_no_fuzzy();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveFtFT12DComponents(cv::_InputArray* matrix, cv::_InputArray* kernel, cv::_OutputArray* components)
{
	try
	{
	#ifdef HAVE_OPENCV_FUZZY
		checkKernel(*kernel);
		cv::ft::FT12D_components(copyInput(*matrix), *kernel, *components);
	#else
		throw_no_fuzzy();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveFtFT12DPolynomial(cv::_InputArray* matrix, cv::_InputArray* kernel, cv::_OutputArray* c00, cv::_OutputArray* c10, cv::_OutputArray* c01, cv::_OutputArray* components, cv::_InputArray* mask)
{
	try
	{
	#ifdef HAVE_OPENCV_FUZZY
		checkKernel(*kernel);
		const cv::Mat m = checkMask(mask, matrix->size());
		cv::ft::FT12D_polynomial(copyInput(*matrix), *kernel, *c00, *c10, *c01, *components, m);
	#else
		throw_no_fuzzy();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveFtFT12DCreatePolynomMatrixVertical(int radius, cv::_OutputArray* matrix, int chn)
{
	try
	{
	#ifdef HAVE_OPENCV_FUZZY
		CV_Assert(radius > 0 && chn > 0);
		cv::ft::FT12D_createPolynomMatrixVertical(radius, *matrix, chn);
	#else
		throw_no_fuzzy();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveFtFT12DCreatePolynomMatrixHorizontal(int radius, cv::_OutputArray* matrix, int chn)
{
	try
	{
	#ifdef HAVE_OPENCV_FUZZY
		CV_Assert(radius > 0 && chn > 0);
		cv::ft::FT12D_createPolynomMatrixHorizontal(radius, *matrix, chn);
	#else
		throw_no_fuzzy();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveFtFT12DProcess(cv::_InputArray* matrix, cv::_InputArray* kernel, cv::_OutputArray* output, cv::_InputArray* mask)
{
	try
	{
	#ifdef HAVE_OPENCV_FUZZY
		checkKernel(*kernel);
		const cv::Mat m = checkMask(mask, matrix->size());
		cv::ft::FT12D_process(copyInput(*matrix), *kernel, *output, m);
	#else
		throw_no_fuzzy();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveFtFT12DInverseFT(cv::_InputArray* components, cv::_InputArray* kernel, cv::_OutputArray* output, int width, int height)
{
	try
	{
	#ifdef HAVE_OPENCV_FUZZY
		checkKernel(*kernel);
		CV_Assert(components->type() == CV_32FC1 && width > 0 && height > 0);
		cv::ft::FT12D_inverseFT(copyInput(*components), *kernel, *output, width, height);
	#else
		throw_no_fuzzy();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
