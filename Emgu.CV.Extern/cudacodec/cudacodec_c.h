//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#pragma once
#ifndef EMGU_CUDACODEC_C_H
#define EMGU_CUDACODEC_C_H

#include "opencv2/opencv_modules.hpp"
#include "opencv2/core.hpp"
#include "cvapi_compat.h"
#include "emgu_error.h"

#ifdef HAVE_OPENCV_CUDACODEC

#include "opencv2/cudacodec.hpp"
#include "opencv2/core/cuda.hpp"
//#include "opencv2/core/types_c.h"
#include "emgu_c.h"

#else
static inline CV_NORETURN void throw_no_cudacodec() { CV_Error(cv::Error::StsBadFunc, "The library is compiled without CUDA Codec support. To use this module, please switch to the Emgu CV runtime with CUDA support."); }


namespace cv
{
	namespace cudacodec
	{
		class VideoWriter
		{
		};

		class VideoReader
		{
		};

		class NVSurfaceToColorConverter
		{
		};

		enum Codec
		{
		};

		enum ColorFormat
		{
		};

		struct FormatInfo
		{
		};
	}
}
#endif

//----------------------------------------------------------------------------
//
//  CudaVideoWriter
//
//----------------------------------------------------------------------------

CVAPI(cv::cudacodec::VideoWriter*) cudaVideoWriterCreate(
	cv::String* fileName, 
	cv::Size* frameSize, 
	cv::cudacodec::Codec codec, 
	double fps, 
	cv::cudacodec::ColorFormat colorFormat, 
	cv::cuda::Stream* stream, 
	cv::Ptr<cv::cudacodec::VideoWriter>** sharedPtr);
CVAPI(void) cudaVideoWriterDelete(cv::Ptr<cv::cudacodec::VideoWriter>** writer);
CVAPI(void) cudaVideoWriterRelease(cv::cudacodec::VideoWriter* writer);
CVAPI(void) cudaVideoWriterWrite(cv::cudacodec::VideoWriter* writer, cv::_InputArray* frame);

//----------------------------------------------------------------------------
//
//  CudaVideoReader
//
//----------------------------------------------------------------------------

CVAPI(cv::cudacodec::VideoReader*) cudaVideoReaderCreate(cv::String* fileName, cv::Ptr<cv::cudacodec::VideoReader>** sharedPtr);
CVAPI(void) cudaVideoReaderRelease(cv::Ptr<cv::cudacodec::VideoReader>** reader);
CVAPI(bool) cudaVideoReaderNextFrame(cv::cudacodec::VideoReader* reader, cv::cuda::GpuMat* frame, cv::cuda::Stream* stream);
CVAPI(void) cudaVideoReaderFormat(cv::cudacodec::VideoReader* reader, cv::cudacodec::FormatInfo* formatInfo);

//----------------------------------------------------------------------------
//
//  NVSurfaceToColorConverter
//
//----------------------------------------------------------------------------
CVAPI(cv::cudacodec::NVSurfaceToColorConverter*) cudaNVSurfaceToColorConverterCreate(int colorSpace, bool videoFullRangeFlag, cv::Ptr<cv::cudacodec::NVSurfaceToColorConverter>** sharedPtr);
CVAPI(bool) cudaNVSurfaceToColorConverterConvert(cv::cudacodec::NVSurfaceToColorConverter* converter, cv::_InputArray* yuv, cv::_OutputArray* color, int surfaceFormat, int outputFormat, int bitDepth, bool planar, cv::cuda::Stream* stream);
CVAPI(void) cudaNVSurfaceToColorConverterRelease(cv::Ptr<cv::cudacodec::NVSurfaceToColorConverter>** converter);

CVAPI(void) cudaMapHist(cv::cuda::GpuMat* hist, cv::Mat* histFull);


#endif