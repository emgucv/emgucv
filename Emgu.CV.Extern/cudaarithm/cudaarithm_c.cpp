//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#include "cudaarithm_c.h"

#ifdef HAVE_OPENCV_CUDAARITHM
// The reductions (sum, minMax and the others) pick their implementation from a table indexed by the depth and the
// number of channels of the source, without checking them first.
static void checkReductionSource(cv::_InputArray* src, int maxChannels)
{
	if (src->depth() > CV_64F)
		CV_Error(cv::Error::StsUnsupportedFormat, "The depth of the source is not supported");
	if (src->channels() > maxChannels)
		CV_Error(cv::Error::BadNumChannels, "The source has too many channels");
}

enum ScalarOperation { SCALAR_ARITHM, SCALAR_COMPARE, SCALAR_MIN_MAX, SCALAR_BITWISE };

// When one of the two sources is a scalar (the *WithScalar functions of OpenCV), the implementation is picked from a
// table indexed by the depth and the number of channels of the other source. OpenCV only checks them with
// CV_DbgAssert, which does nothing in a release build.
static void checkScalarOperands(cv::_InputArray* src1, cv::_InputArray* src2, cv::_InputArray* mask, ScalarOperation operation)
{
	bool isScalar1 = src1->kind() == cv::_InputArray::MATX;
	bool isScalar2 = src2->kind() == cv::_InputArray::MATX;
	if (isScalar1 == isScalar2)
		return;
	cv::_InputArray* src = isScalar1 ? src2 : src1;
	int cn = src->channels();
	int depth = src->depth();
	if (depth > CV_64F)
		CV_Error(cv::Error::StsUnsupportedFormat, "The depth of the source is not supported");
	switch (operation)
	{
	case SCALAR_MIN_MAX:
		if (cn != 1)
			CV_Error(cv::Error::BadNumChannels, "With a scalar, the source must have a single channel");
		break;
	case SCALAR_BITWISE:
		if (depth > CV_32F)
			CV_Error(cv::Error::StsUnsupportedFormat, "With a scalar, the depth of the source must not be CV_64F");
		if (cn != 1 && cn != 3 && cn != 4)
			CV_Error(cv::Error::BadNumChannels, "With a scalar, the source must have 1, 3 or 4 channels");
		if (mask && !mask->empty())
			CV_Error(cv::Error::StsBadMask, "A mask is not supported with a scalar");
		break;
	default:
		if (cn > 4)
			CV_Error(cv::Error::BadNumChannels, "With a scalar, the source must not have more than 4 channels");
		break;
	}
}

// cv::cuda::DFT does not compare the source with the size of its plan. CUFFT reads as many elements as the plan
// needs, so a smaller source would be read past its end.
static void checkDftSource(cv::_InputArray* src, cv::Size dftSize, int flags)
{
	cv::Size srcSize = src->size();
	if (dftSize == cv::Size())
		dftSize = srcSize;
	if (dftSize.width <= 0 || dftSize.height <= 0)
		CV_Error(cv::Error::StsBadSize, "The size of the DFT must be positive");

	bool is1d = (dftSize.height == 1) || (dftSize.width == 1);
	bool isRowDft = (flags & cv::DFT_ROWS) != 0;
	cv::Size planSize = dftSize;
	if (is1d && !isRowDft)
	{
		planSize.width = std::max(dftSize.width, dftSize.height);
		planSize.height = std::min(dftSize.width, dftSize.height);
	}

	bool isComplexInput = (flags & cv::DFT_COMPLEX_INPUT) != 0;
	bool isRealOutput = (flags & cv::DFT_REAL_OUTPUT) != 0;
	// A complex source of a complex-to-real transform is packed: it only has width / 2 + 1 columns.
	size_t needed = (isComplexInput && isRealOutput)
		? (size_t)(planSize.width / 2 + 1) * (size_t)planSize.height
		: (size_t)planSize.width * (size_t)planSize.height;
	size_t available = (srcSize.width <= 0 || srcSize.height <= 0) ? 0 : (size_t)srcSize.width * (size_t)srcSize.height;
	if (available < needed)
		CV_Error(cv::Error::StsBadSize, "The source is smaller than the size of the DFT");
}
#endif
#include "opencv2/core/opengl.hpp"

void cudaExp(cv::_InputArray* a, cv::_OutputArray* b, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::exp(*a, *b, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaPow(cv::_InputArray* src, double power, cv::_OutputArray* dst, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::pow(*src, power, *dst, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaLog(cv::_InputArray* a, cv::_OutputArray* b, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::log(*a, *b, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaMagnitude(cv::_InputArray* x, cv::_InputArray* y, cv::_OutputArray* magnitude, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::magnitude(*x, *y, *magnitude, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaMagnitudeSqr(cv::_InputArray* x, cv::_InputArray* y, cv::_OutputArray* magnitude, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::magnitudeSqr(*x, *y, *magnitude, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaPhase(cv::_InputArray* x, cv::_InputArray* y, cv::_OutputArray* angle, bool angleInDegrees, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::phase(*x, *y, *angle, angleInDegrees, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaCartToPolar(cv::_InputArray* x, cv::_InputArray* y, cv::_OutputArray* magnitude, cv::_OutputArray* angle, bool angleInDegrees, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::cartToPolar(*x, *y, *magnitude, *angle, angleInDegrees, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaPolarToCart(cv::_InputArray* magnitude, cv::_InputArray* angle, cv::_OutputArray* x, cv::_OutputArray* y, bool angleInDegrees, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::polarToCart(*magnitude, *angle, *x, *y, angleInDegrees, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaMerge(std::vector< cv::cuda::GpuMat >* src, cv::_OutputArray* dst, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::merge(*src, *dst, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//only support single channel gpuMat
void cudaMinMaxLoc(cv::_InputArray* src, double* minVal, double* maxVal, cv::Point* minLoc, cv::Point* maxLoc, cv::_InputArray* mask)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		checkReductionSource(src, 1);
		cv::Point minimunLoc, maximunLoc;
		cv::_InputArray maskMat = mask ? *mask : (cv::_InputArray) cv::noArray();
		cv::cuda::minMaxLoc(*src, minVal, maxVal, &minimunLoc, &maximunLoc, maskMat);
		maxLoc->x = maximunLoc.x; maxLoc->y = maximunLoc.y;
		minLoc->x = minimunLoc.x; minLoc->y = minimunLoc.y;
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaFindMinMaxLoc(cv::_InputArray* src, cv::_OutputArray* minMaxVals, cv::_OutputArray* loc, cv::_InputArray* mask, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		checkReductionSource(src, 1);
		cv::cuda::findMinMaxLoc(*src, *minMaxVals, *loc, mask ? *mask : (cv::_InputArray) cv::noArray(), stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}


void cudaMeanStdDev(cv::_InputArray* mtx, cv::Scalar* mean, cv::Scalar* stddev)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::Scalar meanVal, stdDevVal;

		cv::cuda::meanStdDev(*mtx, meanVal, stdDevVal);

		memcpy(mean->val, meanVal.val, sizeof(double) * 4);
		memcpy(stddev->val, stdDevVal.val, sizeof(double) * 4);
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

double cudaNorm1(cv::_InputArray* src1, int normType, cv::_InputArray* mask)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		return cv::cuda::norm(*src1, normType, mask ? *mask : (cv::_InputArray) cv::noArray());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
double cudaNorm2(cv::_InputArray* src1, cv::_InputArray* src2, int normType)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		return src2 ? cv::cuda::norm(*src1, *src2, normType) : cv::cuda::norm(*src1, normType);
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cudaCalcNorm(cv::_InputArray* src, cv::_OutputArray* dst, int normType, cv::_InputArray* mask, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::calcNorm(*src, *dst, normType, mask ? *mask : (cv::_InputArray) cv::noArray(), stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cudaCalcNormDiff(cv::_InputArray* src1, cv::_InputArray* src2, cv::_OutputArray* dst, int normType, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::calcNormDiff(*src1, *src2, *dst, normType, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaAbsSum(cv::_InputArray* src, cv::Scalar* sum, cv::_InputArray* mask)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		checkReductionSource(src, 4);
		*sum = cv::cuda::absSum(*src, mask ? *mask : (cv::_InputArray) cv::noArray());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cudaCalcAbsSum(cv::_InputArray* src, cv::_OutputArray* dst, cv::_InputArray* mask, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		checkReductionSource(src, 4);
		cv::cuda::calcAbsSum(*src, *dst, mask ? *mask : (cv::_InputArray) cv::noArray(), stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cudaSqrSum(cv::_InputArray* src, cv::Scalar* sqrSum, cv::_InputArray* mask)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		checkReductionSource(src, 4);
		*sqrSum = cv::cuda::sqrSum(*src, mask ? *mask : (cv::_InputArray) cv::noArray());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cudaCalcSqrSum(cv::_InputArray* src, cv::_OutputArray* dst, cv::_InputArray* mask, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		checkReductionSource(src, 4);
		cv::cuda::calcSqrSum(*src, *dst, mask ? *mask : (cv::_InputArray) cv::noArray(), stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

int cudaCountNonZero1(cv::_InputArray* src)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		return cv::cuda::countNonZero(*src);
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cudaCountNonZero2(cv::_InputArray* src, cv::_OutputArray* dst, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::countNonZero(*src, *dst, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaReduce(cv::_InputArray* mtx, cv::_OutputArray* vec, int dim, int reduceOp, int dType, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::reduce(*mtx, *vec, dim, reduceOp, dType, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaBitwiseNot(cv::_InputArray* src, cv::_OutputArray* dst, cv::_InputArray* mask, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::bitwise_not(*src, *dst, mask ? *mask : (cv::_InputArray) cv::noArray(), stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaBitwiseAnd(cv::_InputArray* src1, cv::_InputArray* src2, cv::_OutputArray* dst, cv::_InputArray* mask, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		checkScalarOperands(src1, src2, mask, SCALAR_BITWISE);
		cv::cuda::bitwise_and(*src1, *src2, *dst, mask ? *mask : (cv::_InputArray) cv::noArray(), stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaBitwiseOr(cv::_InputArray* src1, cv::_InputArray* src2, cv::_OutputArray* dst, cv::_InputArray* mask, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		checkScalarOperands(src1, src2, mask, SCALAR_BITWISE);
		cv::cuda::bitwise_or(*src1, *src2, *dst, mask ? *mask : (cv::_InputArray) cv::noArray(), stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaBitwiseXor(cv::_InputArray* src1, cv::_InputArray* src2, cv::_OutputArray* dst, cv::_InputArray* mask, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		checkScalarOperands(src1, src2, mask, SCALAR_BITWISE);
		cv::cuda::bitwise_xor(*src1, *src2, *dst, mask ? *mask : (cv::_InputArray) cv::noArray(), stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaMin(cv::_InputArray* src1, cv::_InputArray* src2, cv::_OutputArray* dst, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		checkScalarOperands(src1, src2, 0, SCALAR_MIN_MAX);
		cv::cuda::min(*src1, *src2, *dst, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaMax(cv::_InputArray* src1, cv::_InputArray* src2, cv::_OutputArray* dst, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		checkScalarOperands(src1, src2, 0, SCALAR_MIN_MAX);
		cv::cuda::max(*src1, *src2, *dst, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaGemm(cv::_InputArray* src1, cv::_InputArray* src2, double alpha,
	cv::_InputArray* src3, double beta, cv::_OutputArray* dst, int flags, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::gemm(*src1, *src2, alpha, src3 ? *src3 : static_cast<cv::InputArray>(cv::noArray()), beta, *dst, flags, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaLShift(cv::_InputArray* a, cv::Scalar* scale, cv::_OutputArray* c, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::lshift(*a, static_cast<cv::Scalar>(*scale), *c, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaRShift(cv::_InputArray* a, cv::Scalar* scale, cv::_OutputArray* c, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::rshift(*a, static_cast<cv::Scalar>(*scale), *c, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaAdd(cv::_InputArray* a, cv::_InputArray* b, cv::_OutputArray* c, cv::_InputArray* mask, int dtype, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		checkScalarOperands(a, b, 0, SCALAR_ARITHM);
		cv::cuda::add(*a, *b, *c, mask ? *mask : (cv::_InputArray) cv::noArray(), dtype, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaSubtract(cv::_InputArray* a, cv::_InputArray* b, cv::_OutputArray* c, cv::_InputArray* mask, int dtype, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		checkScalarOperands(a, b, 0, SCALAR_ARITHM);
		cv::cuda::subtract(*a, *b, *c, mask ? *mask : (cv::_InputArray) cv::noArray(), dtype, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaMultiply(cv::_InputArray* a, cv::_InputArray* b, cv::_OutputArray* c, double scale, int dtype, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		checkScalarOperands(a, b, 0, SCALAR_ARITHM);
		cv::cuda::multiply(*a, *b, *c, scale, dtype, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaDivide(cv::_InputArray* a, cv::_InputArray* b, cv::_OutputArray* c, double scale, int dtype, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		checkScalarOperands(a, b, 0, SCALAR_ARITHM);
		cv::cuda::divide(*a, *b, *c, scale, dtype, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaAddWeighted(cv::_InputArray* src1, double alpha, cv::_InputArray* src2, double beta, double gamma, cv::_OutputArray* dst, int dtype, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::addWeighted(*src1, alpha, *src2, beta, gamma, *dst, dtype, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaAbsdiff(cv::_InputArray* a, cv::_InputArray* b, cv::_OutputArray* c, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		checkScalarOperands(a, b, 0, SCALAR_ARITHM);
		cv::cuda::absdiff(*a, *b, *c, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaAbs(cv::_InputArray* src, cv::_OutputArray* dst, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::abs(*src, *dst, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaSqr(cv::_InputArray* src, cv::_OutputArray* dst, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::sqr(*src, *dst, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaSqrt(cv::_InputArray* src, cv::_OutputArray* dst, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::sqrt(*src, *dst, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaCompare(cv::_InputArray* a, cv::_InputArray* b, cv::_OutputArray* c, int cmpop, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		if (cmpop < cv::CMP_EQ || cmpop > cv::CMP_NE)
			CV_Error(cv::Error::StsBadArg, "Unknown comparison operation");
		checkScalarOperands(a, b, 0, SCALAR_COMPARE);
		cv::cuda::compare(*a, *b, *c, cmpop, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

double cudaThreshold(cv::_InputArray* src, cv::_OutputArray* dst, double thresh, double maxval, int type, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		return cv::cuda::threshold(*src, *dst, thresh, maxval, type, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cudaCopyMakeBorder(cv::_InputArray* src, cv::_OutputArray* dst, int top, int bottom, int left, int right, int gpuBorderType, const cv::Scalar* value, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::copyMakeBorder(*src, *dst, top, bottom, left, right, gpuBorderType, *value, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaIntegral(cv::_InputArray* src, cv::_OutputArray* sum, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::integral(*src, *sum, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaSqrIntegral(cv::_InputArray* src, cv::_OutputArray* sqrSum, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::sqrIntegral(*src, *sqrSum, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaDft(cv::_InputArray* src, cv::_OutputArray* dst, cv::Size* dftSize, int flags, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		int dftFlags = flags | (dst->channels() == 1 ? cv::DFT_REAL_OUTPUT : 0);
		checkDftSource(src, *dftSize, dftFlags);
		cv::cuda::dft(*src, *dst, *dftSize, dftFlags, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaMulAndScaleSpectrums(cv::_InputArray* src1, cv::_InputArray* src2, cv::_OutputArray* dst, int flags, float scale, bool conjB, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::mulAndScaleSpectrums(*src1, *src2, *dst, flags, scale, conjB, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaMulSpectrums(cv::_InputArray* src1, cv::_InputArray* src2, cv::_OutputArray* dst, int flags, bool conjB, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::mulSpectrums(*src1, *src2, *dst, flags, conjB, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaFlip(cv::_InputArray* src, cv::_OutputArray* dst, int flipcode, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::flip(*src, *dst, flipcode, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaSplit(cv::_InputArray* src, std::vector< cv::cuda::GpuMat >* dst, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::split(*src, *dst, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::cuda::LookUpTable* cudaLookUpTableCreate(cv::_InputArray* lut, cv::Ptr<cv::cuda::LookUpTable>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::Ptr<cv::cuda::LookUpTable> ptr = cv::cuda::createLookUpTable(*lut);
		*sharedPtr = new cv::Ptr<cv::cuda::LookUpTable>(ptr);
		return ptr.get();
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cudaLookUpTableTransform(cv::cuda::LookUpTable* lut, cv::_InputArray* image, cv::_OutputArray* dst, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		lut->transform(*image, *dst, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cudaLookUpTableRelease(cv::Ptr<cv::cuda::LookUpTable>** lut)
{
	try
	{
#ifdef HAVE_OPENCV_CUDAARITHM
		delete* lut;
		*lut = 0;
#else
		throw_no_cudaarithm();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaTranspose(cv::_InputArray* src1, cv::_OutputArray* dst, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::transpose(*src1, *dst, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaNormalize(cv::_InputArray* src, cv::_OutputArray* dst, double alpha, double beta,
	int norm_type, int dtype, cv::_InputArray* mask, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::normalize(*src, *dst, alpha, beta, norm_type, dtype, mask ? *mask : (cv::_InputArray) cv::noArray(), stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaSetGlDevice(int device)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::setGlDevice(device);
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::cuda::Convolution* cudaConvolutionCreate(cv::Size* userBlockSize, cv::Ptr<cv::cuda::Convolution>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::Ptr<cv::cuda::Convolution> ptr = cv::cuda::createConvolution(*userBlockSize);
		*sharedPtr = new cv::Ptr<cv::cuda::Convolution>(ptr);
		return ptr.get();
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cudaConvolutionConvolve(cv::cuda::Convolution* convolution, cv::_InputArray* image, cv::_InputArray* templ, cv::_OutputArray* result, bool ccorr, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		convolution->convolve(*image, *templ, *result, ccorr, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cudaConvolutionRelease(cv::Ptr<cv::cuda::Convolution>** convolution)
{
	try
	{
#ifdef HAVE_OPENCV_CUDAARITHM
		delete* convolution;
		*convolution = 0;
#else
		throw_no_cudaarithm();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaInRange(cv::_InputArray* src, cv::Scalar* lowerb, cv::Scalar* upperb, cv::_OutputArray* dst, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::inRange(*src, *lowerb, *upperb, *dst, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif	
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaMinMax(cv::_InputArray* src, double* minVal, double* maxVal, cv::_InputArray* mask)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		checkReductionSource(src, 1);
		if (src->empty())
			CV_Error(cv::Error::StsBadArg, "The source is empty");
		cv::cuda::minMax(*src, minVal, maxVal, mask ? *mask : (cv::InputArray) cv::noArray());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::cuda::DFT* cudaDFTCreate(cv::Size* dftSize, int flags, cv::Ptr<cv::cuda::DFT>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		if (dftSize->width <= 0 || dftSize->height <= 0)
			CV_Error(cv::Error::StsBadSize, "The size of the DFT must be positive");
		cv::Ptr<cv::cuda::DFT> ptr = cv::cuda::createDFT(*dftSize, flags);
		*sharedPtr = new cv::Ptr<cv::cuda::DFT>(ptr);
		return (*sharedPtr)->get();
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cudaDFTCompute(cv::cuda::DFT* dft, cv::Size* dftSize, int flags, cv::_InputArray* image, cv::_OutputArray* result, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		checkDftSource(image, *dftSize, flags);
		dft->compute(*image, *result, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaDFTRelease(cv::Ptr<cv::cuda::DFT>** dft)
{
	try
	{
#ifdef HAVE_OPENCV_CUDAARITHM
		delete *dft;
		*dft = 0;
#else
		throw_no_cudaarithm();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaSum(cv::_InputArray* src, cv::Scalar* sum, cv::_InputArray* mask)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		checkReductionSource(src, 4);
		*sum = cv::cuda::sum(*src, mask ? *mask : (cv::InputArray) cv::noArray());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaCalcSum(cv::_InputArray* src, cv::_OutputArray* dst, cv::_InputArray* mask, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		checkReductionSource(src, 4);
		cv::cuda::calcSum(*src, *dst, mask ? *mask : (cv::InputArray) cv::noArray(), stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaFindMinMax(cv::_InputArray* src, cv::_OutputArray* dst, cv::_InputArray* mask, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		checkReductionSource(src, 1);
		if (src->empty())
			CV_Error(cv::Error::StsBadArg, "The source is empty");
		cv::cuda::findMinMax(*src, *dst, mask ? *mask : (cv::InputArray) cv::noArray(), stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaRectStdDev(cv::_InputArray* src, cv::_InputArray* sqr, cv::_OutputArray* dst, cv::Rect* rect, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDAARITHM
		cv::cuda::Stream& s = stream ? *stream : cv::cuda::Stream::Null();
		cv::cuda::GpuMat srcMat = src->getGpuMat();
		cv::cuda::GpuMat sqrMat = sqr->getGpuMat();
		if (srcMat.type() != CV_32SC1 || sqrMat.type() != CV_64FC1)
			CV_Error(cv::Error::StsUnsupportedFormat, "The sum must be CV_32SC1 and the squared sum CV_64FC1");
		if (srcMat.size() != sqrMat.size())
			CV_Error(cv::Error::StsUnmatchedSizes, "The sum and the squared sum must have the same size");

		// NPP computes the result at (x, y) from the window that starts at (x + rect.x, y + rect.y), for every pixel
		// of the region it is given. cv::cuda::rectStdDev gives it the whole image, so the windows of the last
		// columns and rows would be read past the end of the two sources. Only compute the part where the window
		// stays inside them.
		int64 width = (int64)srcMat.cols - rect->x - rect->width;
		int64 height = (int64)srcMat.rows - rect->y - rect->height;
		if (rect->x < 0 || rect->y < 0 || rect->width <= 0 || rect->height <= 0 || width <= 0 || height <= 0)
			CV_Error(cv::Error::StsOutOfRange, "The rectangle must be inside the source, and not reach its last column and row");

		dst->create(srcMat.size(), CV_32FC1);
		cv::cuda::GpuMat dstMat = dst->getGpuMat();
		dstMat.setTo(cv::Scalar::all(0), s);
		cv::Rect roi(0, 0, (int)width, (int)height);
		cv::cuda::GpuMat dstRoi = dstMat(roi);
		cv::cuda::rectStdDev(srcMat(roi), sqrMat(roi), dstRoi, *rect, s);
	#else
		throw_no_cudaarithm();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
