//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#include "core_cuda_c.h"

/*
#if !defined (HAVE_CUDA) || defined (CUDA_DISABLER)
void cv::cuda::matchTemplate(const GpuMat&, const GpuMat&, GpuMat&, int, MatchTemplateBuf&, Stream&)
{
CV_Error(CV_GpuNotSupported, "The library is compiled without GPU support");
}
#endif
*/

//----------------------------------------------------------------------------
//
//  Cuda Device Info
//
//----------------------------------------------------------------------------

int cudaGetCudaEnabledDeviceCount()
{
	try
	{
		return cv::cuda::getCudaEnabledDeviceCount();
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cudaSetDevice(int deviceId)
{
	try
	{
		cv::cuda::setDevice(deviceId);
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

int cudaGetDevice()
{
	try
	{
		return cv::cuda::getDevice();
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cudaResetDevice()
{
	try
	{
		cv::cuda::resetDevice();
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::cuda::DeviceInfo* cudaDeviceInfoCreate(int* deviceId)
{
	try
	{
		if (*deviceId < 0)
			*deviceId = cv::cuda::getDevice();

		return new cv::cuda::DeviceInfo(*deviceId);
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cudaDeviceInfoRelease(cv::cuda::DeviceInfo** di)
{
	try
	{
		delete* di;
		*di = 0;
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaDeviceInfoDeviceName(cv::cuda::DeviceInfo* device, char* name, int maxSizeInBytes)
{
	try
	{
		std::string dName = device->name();
		strncpy(name, dName.c_str(), maxSizeInBytes);
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaDeviceInfoComputeCapability(cv::cuda::DeviceInfo* device, int* major, int* minor)
{
	try
	{
		*major = device->majorVersion();
		*minor = device->minorVersion();
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

int cudaDeviceInfoMultiProcessorCount(cv::cuda::DeviceInfo* device)
{
	try
	{
		return device->multiProcessorCount();
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cudaDeviceInfoFreeMemInfo(cv::cuda::DeviceInfo* info, size_t* free)
{
	try
	{
		*free = info->freeMemory();
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaDeviceInfoTotalMemInfo(cv::cuda::DeviceInfo* info, size_t* total)
{
	try
	{
		*total = info->totalMemory();
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

bool cudaDeviceInfoSupports(cv::cuda::DeviceInfo* device, cv::cuda::FeatureSet feature)
{
	try
	{
		return device->supports(feature);
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

bool cudaDeviceInfoIsCompatible(cv::cuda::DeviceInfo* device)
{
	try
	{
		return device->isCompatible();
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

void cudaPrintCudaDeviceInfo(int device)
{
	try
	{
		cv::cuda::printCudaDeviceInfo(device);
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaPrintShortCudaDeviceInfo(int device)
{
	try
	{
		cv::cuda::printShortCudaDeviceInfo(device);
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//----------------------------------------------------------------------------
//
//  Gpu Module Info
//
//----------------------------------------------------------------------------

bool targetArchsBuildWith(cv::cuda::FeatureSet featureSet)
{
	try
	{
		return cv::cuda::TargetArchs::builtWith(featureSet);
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

bool targetArchsHas(int major, int minor)
{
	try
	{
		return cv::cuda::TargetArchs::has(major, minor);
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

bool targetArchsHasPtx(int major, int minor)
{
	try
	{
		return cv::cuda::TargetArchs::hasPtx(major, minor);
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

bool targetArchsHasBin(int major, int minor)
{
	try
	{
		return cv::cuda::TargetArchs::hasBin(major, minor);
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

bool targetArchsHasEqualOrLessPtx(int major, int minor)
{
	try
	{
		return cv::cuda::TargetArchs::hasBin(major, minor);
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

bool targetArchsHasEqualOrGreater(int major, int minor)
{
	try
	{
		return cv::cuda::TargetArchs::hasEqualOrGreater(major, minor);
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

bool targetArchsHasEqualOrGreaterPtx(int major, int minor)
{
	try
	{
		return cv::cuda::TargetArchs::hasEqualOrGreaterPtx(major, minor);
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

bool targetArchsHasEqualOrGreaterBin(int major, int minor)
{
	try
	{
		return cv::cuda::TargetArchs::hasEqualOrGreaterBin(major, minor);
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

//----------------------------------------------------------------------------
//
//  GpuMat
//
//----------------------------------------------------------------------------

cv::cuda::GpuMat* gpuMatCreateDefault()
{
	try
	{
		return new cv::cuda::GpuMat();
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

cv::cuda::GpuMat* gpuMatCreateFromData(int rows, int cols, int type, void* data, int step)
{
	try
	{
		// cv::cuda::GpuMat only checks the step with CV_DbgAssert, and nothing else.
		if (rows < 0 || cols < 0)
			CV_Error(cv::Error::StsBadSize, "The number of rows and columns must not be negative");
		if (type < 0 || type != (type & cv::Mat::TYPE_MASK))
			CV_Error(cv::Error::StsBadArg, "Invalid matrix type");
		if (step < 0 || (step != 0 && rows > 1 && (size_t)step < (size_t)cols * CV_ELEM_SIZE(type)))
			CV_Error(cv::Error::BadStep, "The step is smaller than a row");
		if (!data && rows > 0 && cols > 0)
			CV_Error(cv::Error::StsNullPtr, "The data pointer is null");
		return new cv::cuda::GpuMat(rows, cols, type, data, step);
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void gpuMatCreate(cv::cuda::GpuMat* m, int rows, int cols, int type)
{
	try
	{
		m->create(rows, cols, type);
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}



cv::cuda::GpuMat* gpuMatCreateContinuous(int rows, int cols, int type)
{
	try
	{
		cv::cuda::GpuMat* result = new cv::cuda::GpuMat();
		cv::cuda::createContinuous(rows, cols, type, *result);
		return result;
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

cv::cuda::GpuMat* gpuMatGetRegion(cv::cuda::GpuMat* other, cv::Range* rowRange, cv::Range* colRange)
{
	try
	{
		return new cv::cuda::GpuMat(*other, *rowRange, *colRange);
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void gpuMatRelease(cv::cuda::GpuMat** mat)
{
	try
	{
		delete* mat;
		*mat = 0;
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::cuda::GpuMat* gpuMatCreateFromInputArray(cv::_InputArray* arr)
{
	try
	{
		return new cv::cuda::GpuMat(*arr);
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void gpuMatGetSize(cv::cuda::GpuMat* gpuMat, cv::Size* size)
{
	try
	{
		cv::Size s = gpuMat->size();
		size->width = s.width;
		size->height = s.height;
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}


void gpuMatUpload(cv::cuda::GpuMat* gpuMat, cv::_InputArray* arr, cv::cuda::Stream* stream)
{
	try
	{
		if (stream)
			gpuMat->upload(*arr, *stream);
		else
			gpuMat->upload(*arr);
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void gpuMatDownload(cv::cuda::GpuMat* gpuMat, cv::_OutputArray* arr, cv::cuda::Stream* stream)
{
	try
	{
		if (stream)
			gpuMat->download(*arr, *stream);
		else
			gpuMat->download(*arr);
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}


void gpuMatConvertTo(const cv::cuda::GpuMat* src, cv::_OutputArray* dst, int rtype, double alpha, double beta, cv::cuda::Stream* stream)
{
	try
	{
		src->convertTo(*dst, rtype, alpha, beta, stream ? *stream : cv::cuda::Stream::Null());
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void gpuMatCopyTo(const cv::cuda::GpuMat* src, cv::_OutputArray* dst, const cv::_InputArray* mask, cv::cuda::Stream* stream)
{
	try
	{
		if (mask)
			src->copyTo(*dst, *mask, stream ? *stream : cv::cuda::Stream::Null());
		else
			src->copyTo(*dst, stream ? *stream : cv::cuda::Stream::Null());
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void gpuMatSetTo(cv::cuda::GpuMat* mat, const cv::Scalar* s, cv::_InputArray* mask, cv::cuda::Stream* stream)
{
	try
	{
		if (mask)
			mat->setTo(*s, *mask, stream ? *stream : cv::cuda::Stream::Null());
		else
			mat->setTo(*s, stream ? *stream : cv::cuda::Stream::Null());
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void gpuMatReshape(const cv::cuda::GpuMat* src, cv::cuda::GpuMat* dst, int cn, int rows)
{
	try
	{
		cv::cuda::GpuMat tmp = src->reshape(cn, rows);
		dst->swap(tmp);
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::cuda::GpuMat* gpuMatGetSubRect(const cv::cuda::GpuMat* arr, cv::Rect* rect)
{
	try
	{
		return new cv::cuda::GpuMat(*arr, *rect);
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void gpuMatGetCudaPtr(const cv::cuda::GpuMat* mat, void** data, size_t* step)
{
	try
	{
		*data = mat->data;
		*step = mat->step;
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//----------------------------------------------------------------------------
//
//  HostMem
//
//----------------------------------------------------------------------------

static cv::cuda::HostMem::AllocType checkHostMemAllocType(int allocType)
{
	if (allocType != cv::cuda::HostMem::PAGE_LOCKED && allocType != cv::cuda::HostMem::SHARED && allocType != cv::cuda::HostMem::WRITE_COMBINED)
		CV_Error(cv::Error::StsBadFlag, "Invalid alloc type");
	return static_cast<cv::cuda::HostMem::AllocType>(allocType);
}

// cv::cuda::HostMem::create only checks these with CV_DbgAssert.
static void checkHostMemSize(int rows, int cols, int type)
{
	if (rows < 0 || cols < 0)
		CV_Error(cv::Error::StsBadSize, "The number of rows and columns must not be negative");
	if (type < 0 || type != (type & cv::Mat::TYPE_MASK))
		CV_Error(cv::Error::StsBadArg, "Invalid matrix type");
}

cv::cuda::HostMem* cudaHostMemCreate(int allocType)
{
	try
	{
		return new cv::cuda::HostMem(checkHostMemAllocType(allocType));
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

cv::cuda::HostMem* cudaHostMemCreateWithSize(int rows, int cols, int type, int allocType)
{
	try
	{
		checkHostMemSize(rows, cols, type);
		return new cv::cuda::HostMem(rows, cols, type, checkHostMemAllocType(allocType));
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

cv::cuda::HostMem* cudaHostMemCreateFromInputArray(cv::_InputArray* arr, int allocType)
{
	try
	{
		return new cv::cuda::HostMem(*arr, checkHostMemAllocType(allocType));
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

cv::cuda::HostMem* cudaHostMemCreateCopy(cv::cuda::HostMem* hostMem)
{
	try
	{
		//A new header for the same memory. It holds its own reference.
		return new cv::cuda::HostMem(*hostMem);
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cudaHostMemRelease(cv::cuda::HostMem** hostMem)
{
	try
	{
		delete *hostMem;
		*hostMem = 0;
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaHostMemAllocate(cv::cuda::HostMem* hostMem, int rows, int cols, int type)
{
	try
	{
		checkHostMemSize(rows, cols, type);
		hostMem->create(rows, cols, type);
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::cuda::HostMem* cudaHostMemClone(cv::cuda::HostMem* hostMem)
{
	try
	{
		return new cv::cuda::HostMem(hostMem->clone());
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

cv::cuda::HostMem* cudaHostMemReshape(cv::cuda::HostMem* hostMem, int cn, int rows)
{
	try
	{
		if (hostMem->empty())
			CV_Error(cv::Error::StsBadArg, "The HostMem is empty");
		if (cn < 0 || cn > CV_CN_MAX || rows < 0)
			CV_Error(cv::Error::StsOutOfRange, "Bad number of channels or rows");
		return new cv::cuda::HostMem(hostMem->reshape(cn, rows));
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cudaHostMemCreateMatHeader(cv::cuda::HostMem* hostMem, cv::Mat* header)
{
	try
	{
		if (hostMem->empty())
		{
			header->release();
			return;
		}
		cv::Mat m = hostMem->createMatHeader();
		cv::swap(m, *header);
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaHostMemCreateGpuMatHeader(cv::cuda::HostMem* hostMem, cv::cuda::GpuMat* header)
{
	try
	{
		if (hostMem->empty())
			CV_Error(cv::Error::StsBadArg, "The HostMem is empty");
		cv::cuda::GpuMat m = hostMem->createGpuMatHeader();
		header->swap(m);
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaHostMemGetInfo(cv::cuda::HostMem* hostMem, int* rows, int* cols, int* type, size_t* step, uchar** data, int* allocType, bool* isContinuous)
{
	try
	{
		*rows = hostMem->rows;
		*cols = hostMem->cols;
		*type = hostMem->type();
		*step = hostMem->step;
		*data = hostMem->data;
		*allocType = static_cast<int>(hostMem->alloc_type);
		*isContinuous = hostMem->isContinuous();
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::_InputArray* cudaInputArrayFromHostMem(cv::cuda::HostMem* hostMem)
{
	try
	{
		return new cv::_InputArray(*hostMem);
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

cv::_OutputArray* cudaOutputArrayFromHostMem(cv::cuda::HostMem* hostMem)
{
	try
	{
		return new cv::_OutputArray(*hostMem);
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

cv::_InputOutputArray* cudaInputOutputArrayFromHostMem(cv::cuda::HostMem* hostMem)
{
	try
	{
		return new cv::_InputOutputArray(*hostMem);
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cudaRegisterPageLocked(cv::Mat* m)
{
	try
	{
		if (m->empty())
			CV_Error(cv::Error::StsBadArg, "The Mat is empty");
		cv::cuda::registerPageLocked(*m);
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaUnregisterPageLocked(cv::Mat* m)
{
	try
	{
		if (m->empty())
			CV_Error(cv::Error::StsBadArg, "The Mat is empty");
		cv::cuda::unregisterPageLocked(*m);
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//----------------------------------------------------------------------------
//
//  Event
//
//----------------------------------------------------------------------------

cv::cuda::Event* cudaEventCreate(int flags)
{
	try
	{
		const int allFlags = cv::cuda::Event::BLOCKING_SYNC | cv::cuda::Event::DISABLE_TIMING | cv::cuda::Event::INTERPROCESS;
		if (flags < 0 || (flags & ~allFlags) != 0)
			CV_Error(cv::Error::StsBadFlag, "Invalid event flags");
		return new cv::cuda::Event(static_cast<cv::cuda::Event::CreateFlags>(flags));
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cudaEventRelease(cv::cuda::Event** e)
{
	try
	{
		delete *e;
		*e = 0;
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaEventRecord(cv::cuda::Event* e, cv::cuda::Stream* stream)
{
	try
	{
		e->record(stream ? *stream : cv::cuda::Stream::Null());
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

bool cudaEventQueryIfComplete(cv::cuda::Event* e)
{
	try
	{
		return e->queryIfComplete();
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

void cudaEventWaitForCompletion(cv::cuda::Event* e)
{
	try
	{
		e->waitForCompletion();
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

float cudaEventElapsedTime(cv::cuda::Event* start, cv::cuda::Event* end)
{
	try
	{
		return cv::cuda::Event::elapsedTime(*start, *end);
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

//----------------------------------------------------------------------------
//
//  BufferPool
//
//----------------------------------------------------------------------------

void cudaSetBufferPoolUsage(bool on)
{
	try
	{
		cv::cuda::setBufferPoolUsage(on);
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cudaSetBufferPoolConfig(int deviceId, size_t stackSize, int stackCount)
{
	try
	{
		// The pool of a device is looked up by its index, which is only checked in debug builds.
		if (deviceId >= cv::cuda::getCudaEnabledDeviceCount())
			CV_Error(cv::Error::StsOutOfRange, "There is no device with this id");
		if (stackCount < 0)
			CV_Error(cv::Error::StsOutOfRange, "The number of stacks must not be negative");
		cv::cuda::setBufferPoolConfig(deviceId, stackSize, stackCount);
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::cuda::BufferPool* cudaBufferPoolCreate(cv::cuda::Stream* stream)
{
	try
	{
		return new cv::cuda::BufferPool(*stream);
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cudaBufferPoolRelease(cv::cuda::BufferPool** pool)
{
	try
	{
		delete *pool;
		*pool = 0;
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::cuda::GpuMat* cudaBufferPoolGetBuffer(cv::cuda::BufferPool* pool, int rows, int cols, int type)
{
	try
	{
		if (rows < 0 || cols < 0)
			CV_Error(cv::Error::StsBadSize, "The number of rows and columns must not be negative");
		if (type < 0 || type != (type & cv::Mat::TYPE_MASK))
			CV_Error(cv::Error::StsBadArg, "Invalid matrix type");
		return new cv::cuda::GpuMat(pool->getBuffer(rows, cols, type));
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

//----------------------------------------------------------------------------
//
//  Other
//
//----------------------------------------------------------------------------

cv::cuda::Stream* streamWrap(size_t cudaStreamMemoryAddress)
{
	try
	{
		return new cv::cuda::Stream(cv::cuda::wrapStream(cudaStreamMemoryAddress));
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cudaEnsureSizeIsEnough(int rows, int cols, int type, cv::_OutputArray* arr)
{
	try
	{
		if (rows < 0 || cols < 0)
			CV_Error(cv::Error::StsBadSize, "The number of rows and columns must not be negative");
		if (type < 0 || type != (type & cv::Mat::TYPE_MASK))
			CV_Error(cv::Error::StsBadArg, "Invalid matrix type");
		cv::cuda::ensureSizeIsEnough(rows, cols, type, *arr);
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
