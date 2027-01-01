//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#include "cudacodec_c.h"

//----------------------------------------------------------------------------
//
//  CudaVideoWritter
//
//----------------------------------------------------------------------------

cv::cudacodec::VideoWriter* cudaVideoWriterCreate(cv::String* fileName, cv::Size* frameSize, cv::cudacodec::Codec codec, double fps, cv::cudacodec::ColorFormat colorFormat, cv::cuda::Stream* stream, cv::Ptr<cv::cudacodec::VideoWriter>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDACODEC
		cv::Ptr<cv::cudacodec::VideoWriter> ptr = cv::cudacodec::createVideoWriter(*fileName, *frameSize, codec, fps, colorFormat, 0, stream ? *stream : cv::cuda::Stream::Null());
		*sharedPtr = new cv::Ptr<cv::cudacodec::VideoWriter>(ptr);
		return ptr.get();
	#else
		throw_no_cudacodec();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cudaVideoWriterDelete(cv::Ptr<cv::cudacodec::VideoWriter>** writer)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDACODEC
		delete* writer;
		*writer = 0;
	#else
		throw_no_cudacodec();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cudaVideoWriterRelease(cv::cudacodec::VideoWriter* writer)
{
	try
	{
#ifdef HAVE_OPENCV_CUDACODEC
		writer->release();
#else
		throw_no_cudacodec();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cudaVideoWriterWrite(cv::cudacodec::VideoWriter* writer, cv::_InputArray* frame)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDACODEC
		writer->write(*frame);
	#else
		throw_no_cudacodec();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//----------------------------------------------------------------------------
//
//  CudaVideoReader
//
//----------------------------------------------------------------------------

cv::cudacodec::VideoReader* cudaVideoReaderCreate(cv::String* fileName, cv::Ptr<cv::cudacodec::VideoReader>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDACODEC
		cv::Ptr<cv::cudacodec::VideoReader> ptr = cv::cudacodec::createVideoReader(*fileName);
		*sharedPtr = new cv::Ptr<cv::cudacodec::VideoReader>(ptr);
		return ptr.get();
	#else
		throw_no_cudacodec();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cudaVideoReaderRelease(cv::Ptr<cv::cudacodec::VideoReader>** reader)
{
	try
	{
#ifdef HAVE_OPENCV_CUDACODEC
		delete* reader;
		*reader = 0;
#else
		throw_no_cudacodec();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
bool cudaVideoReaderNextFrame(cv::cudacodec::VideoReader* reader, cv::cuda::GpuMat* frame, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDACODEC
		return reader->nextFrame(*frame, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudacodec();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(false)
}
void cudaVideoReaderFormat(cv::cudacodec::VideoReader* reader, cv::cudacodec::FormatInfo* formatInfo)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDACODEC
		cv::cudacodec::FormatInfo fi = reader->format();
		memcpy(formatInfo, &fi, sizeof(cv::cudacodec::FormatInfo));
	#else
		throw_no_cudacodec();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::cudacodec::NVSurfaceToColorConverter* cudaNVSurfaceToColorConverterCreate(int colorSpace, bool videoFullRangeFlag, cv::Ptr<cv::cudacodec::NVSurfaceToColorConverter>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDACODEC
		cv::Ptr<cv::cudacodec::NVSurfaceToColorConverter> ptr = cv::cudacodec::createNVSurfaceToColorConverter(static_cast<cv::cudacodec::ColorSpaceStandard>(colorSpace), videoFullRangeFlag);
		*sharedPtr = new cv::Ptr<cv::cudacodec::NVSurfaceToColorConverter>(ptr);
		return (*sharedPtr)->get();
	#else
		throw_no_cudacodec();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

bool cudaNVSurfaceToColorConverterConvert(cv::cudacodec::NVSurfaceToColorConverter* converter, cv::_InputArray* yuv, cv::_OutputArray* color, int surfaceFormat, int outputFormat, int bitDepth, bool planar, cv::cuda::Stream* stream)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDACODEC
		// The converter takes the height of the image and the size of a sample from the surface format, and only
		// checks that the surface is CV_8U or CV_16U with an even number of columns. With a surface of the wrong
		// depth or the wrong number of rows, the device code would read past the end of it.
		if (yuv->empty())
			CV_Error(cv::Error::StsBadArg, "The surface is empty");
		if (yuv->channels() != 1)
			CV_Error(cv::Error::BadNumChannels, "The surface must have a single channel");
		int depth = yuv->depth();
		switch (surfaceFormat)
		{
		case cv::cudacodec::SF_NV12:
		case cv::cudacodec::SF_YUV444:
			if (depth != CV_8U)
				CV_Error(cv::Error::StsUnsupportedFormat, "A NV12 or YUV444 surface must be CV_8U");
			break;
		case cv::cudacodec::SF_P016:
		case cv::cudacodec::SF_YUV444_16Bit:
			if (depth != CV_16U)
				CV_Error(cv::Error::StsUnsupportedFormat, "A P016 or 16 bit YUV444 surface must be CV_16U");
			break;
		default:
			CV_Error(cv::Error::StsBadArg, "Unknown surface format");
		}
		// NV12 and P016: the Y plane followed by half as many rows of UV. YUV444: three planes.
		if (yuv->rows() % 3 != 0)
			CV_Error(cv::Error::StsBadSize, "The number of rows of the surface must be a multiple of 3");
		if (yuv->cols() % 2 != 0)
			CV_Error(cv::Error::StsBadSize, "The number of columns of the surface must be even");
		if (bitDepth != cv::cudacodec::EIGHT && bitDepth != cv::cudacodec::SIXTEEN && bitDepth != cv::cudacodec::UNCHANGED)
			CV_Error(cv::Error::StsBadArg, "Unknown bit depth");
		return converter->convert(*yuv, *color, static_cast<cv::cudacodec::SurfaceFormat>(surfaceFormat), static_cast<cv::cudacodec::ColorFormat>(outputFormat),
			static_cast<cv::cudacodec::BitDepth>(bitDepth), planar, stream ? *stream : cv::cuda::Stream::Null());
	#else
		throw_no_cudacodec();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

void cudaNVSurfaceToColorConverterRelease(cv::Ptr<cv::cudacodec::NVSurfaceToColorConverter>** converter)
{
	try
	{
#ifdef HAVE_OPENCV_CUDACODEC
		delete *converter;
		*converter = 0;
#else
		throw_no_cudacodec();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaMapHist(cv::cuda::GpuMat* hist, cv::Mat* histFull)
{
	try
	{
	#ifdef HAVE_OPENCV_CUDACODEC
		// cv::cudacodec::MapHist reads and writes the bins as int, without checking the type or the size.
		if (hist->type() != CV_32SC1 || hist->rows != 1 || hist->cols < 1)
			CV_Error(cv::Error::StsBadArg, "The histogram must be a single row of CV_32SC1");
		cv::cudacodec::MapHist(*hist, *histFull);
	#else
		throw_no_cudacodec();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
