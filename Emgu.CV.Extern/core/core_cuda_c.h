//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#pragma once
#ifndef EMGU_CORE_CUDA_C_H
#define EMGU_CORE_CUDA_C_H

//#include "opencv2/cuda.hpp"
#include "opencv2/core/cuda.hpp"
#include "opencv2/core.hpp"
#include "cvapi_compat.h"
#include "emgu_c.h"

//----------------------------------------------------------------------------
//
//  Gpu Device Info
//
//----------------------------------------------------------------------------

CVAPI(int) cudaGetCudaEnabledDeviceCount();

CVAPI(void) cudaSetDevice(int deviceId);

CVAPI(int) cudaGetDevice();

CVAPI(void) cudaResetDevice();

CVAPI(cv::cuda::DeviceInfo*) cudaDeviceInfoCreate(int* deviceId);

CVAPI(void) cudaDeviceInfoRelease(cv::cuda::DeviceInfo** di);

CVAPI(void) cudaDeviceInfoDeviceName(cv::cuda::DeviceInfo* device, char* name, int maxSizeInBytes);

CVAPI(void) cudaDeviceInfoComputeCapability(cv::cuda::DeviceInfo* device, int* major, int* minor);

CVAPI(int) cudaDeviceInfoMultiProcessorCount(cv::cuda::DeviceInfo* device);

CVAPI(void) cudaDeviceInfoFreeMemInfo(cv::cuda::DeviceInfo* info, size_t* free);

CVAPI(void) cudaDeviceInfoTotalMemInfo(cv::cuda::DeviceInfo* info, size_t* total);

CVAPI(bool) cudaDeviceInfoSupports(cv::cuda::DeviceInfo* device, cv::cuda::FeatureSet feature);

CVAPI(bool) cudaDeviceInfoIsCompatible(cv::cuda::DeviceInfo* device);

CVAPI(void) cudaPrintCudaDeviceInfo(int device);

CVAPI(void) cudaPrintShortCudaDeviceInfo(int device);

//----------------------------------------------------------------------------
//
//  Gpu Module Info
//
//----------------------------------------------------------------------------

CVAPI(bool) targetArchsBuildWith(cv::cuda::FeatureSet featureSet);

CVAPI(bool) targetArchsHas(int major, int minor);

CVAPI(bool) targetArchsHasPtx(int major, int minor);

CVAPI(bool) targetArchsHasBin(int major, int minor);

CVAPI(bool) targetArchsHasEqualOrLessPtx(int major, int minor);

CVAPI(bool) targetArchsHasEqualOrGreater(int major, int minor);

CVAPI(bool) targetArchsHasEqualOrGreaterPtx(int major, int minor);

CVAPI(bool) targetArchsHasEqualOrGreaterBin(int major, int minor);

//----------------------------------------------------------------------------
//
//  GpuMat
//
//----------------------------------------------------------------------------

CVAPI(cv::cuda::GpuMat*) gpuMatCreateDefault();

CVAPI(cv::cuda::GpuMat*) gpuMatCreateFromData(int rows, int cols, int type, void* data, int step);

CVAPI(void) gpuMatCreate(cv::cuda::GpuMat* m, int rows, int cols, int type);

CVAPI(cv::cuda::GpuMat*) gpuMatCreateContinuous(int rows, int cols, int type);

CVAPI(cv::cuda::GpuMat*) gpuMatGetRegion(cv::cuda::GpuMat* other, cv::Range* rowRange, cv::Range* colRange);

CVAPI(void) gpuMatRelease(cv::cuda::GpuMat** mat);

CVAPI(cv::cuda::GpuMat*) gpuMatCreateFromInputArray(cv::_InputArray* arr);

CVAPI(void) gpuMatGetSize(cv::cuda::GpuMat* gpuMat, cv::Size* size);

CVAPI(void) gpuMatUpload(cv::cuda::GpuMat* gpuMat, cv::_InputArray* arr, cv::cuda::Stream* stream);

CVAPI(void) gpuMatDownload(cv::cuda::GpuMat* gpuMat, cv::_OutputArray* arr, cv::cuda::Stream* stream);

CVAPI(void) gpuMatConvertTo(const cv::cuda::GpuMat* src, cv::_OutputArray* dst, int rtype, double alpha, double beta, cv::cuda::Stream* stream);

CVAPI(void) gpuMatCopyTo(const cv::cuda::GpuMat* src, cv::_OutputArray* dst, const cv::_InputArray* mask, cv::cuda::Stream* stream);

CVAPI(void) gpuMatSetTo(cv::cuda::GpuMat* mat, const cv::Scalar* s, cv::_InputArray* mask, cv::cuda::Stream* stream);

CVAPI(void) gpuMatReshape(const cv::cuda::GpuMat* src, cv::cuda::GpuMat* dst, int cn, int rows);

CVAPI(cv::cuda::GpuMat*) gpuMatGetSubRect(const cv::cuda::GpuMat* arr, cv::Rect* rect);

CVAPI(void) gpuMatGetCudaPtr(const cv::cuda::GpuMat* mat, void** data, size_t* step);

//----------------------------------------------------------------------------
//
//  Stream
//
//----------------------------------------------------------------------------
CVAPI(cv::cuda::Stream*) streamCreate();

CVAPI(cv::cuda::Stream*) streamCreateWithFlag(int flag);

CVAPI(void) streamRelease(cv::cuda::Stream** stream);

CVAPI(void) streamWaitForCompletion(cv::cuda::Stream* stream);

CVAPI(bool) streamQueryIfComplete(cv::cuda::Stream* stream);

//CVAPI(void) streamEnqueueCopy(cv::cuda::Stream* stream, cv::cuda::GpuMat* src, cv::cuda::GpuMat* dst);

//----------------------------------------------------------------------------
//
//  HostMem
//
//----------------------------------------------------------------------------
CVAPI(cv::cuda::HostMem*) cudaHostMemCreate(int allocType);

CVAPI(cv::cuda::HostMem*) cudaHostMemCreateWithSize(int rows, int cols, int type, int allocType);

CVAPI(cv::cuda::HostMem*) cudaHostMemCreateFromInputArray(cv::_InputArray* arr, int allocType);

CVAPI(cv::cuda::HostMem*) cudaHostMemCreateCopy(cv::cuda::HostMem* hostMem);

CVAPI(void) cudaHostMemRelease(cv::cuda::HostMem** hostMem);

CVAPI(void) cudaHostMemAllocate(cv::cuda::HostMem* hostMem, int rows, int cols, int type);

CVAPI(cv::cuda::HostMem*) cudaHostMemClone(cv::cuda::HostMem* hostMem);

CVAPI(cv::cuda::HostMem*) cudaHostMemReshape(cv::cuda::HostMem* hostMem, int cn, int rows);

CVAPI(void) cudaHostMemCreateMatHeader(cv::cuda::HostMem* hostMem, cv::Mat* header);

CVAPI(void) cudaHostMemCreateGpuMatHeader(cv::cuda::HostMem* hostMem, cv::cuda::GpuMat* header);

CVAPI(void) cudaHostMemGetInfo(cv::cuda::HostMem* hostMem, int* rows, int* cols, int* type, size_t* step, uchar** data, int* allocType, bool* isContinuous);

CVAPI(cv::_InputArray*) cudaInputArrayFromHostMem(cv::cuda::HostMem* hostMem);

CVAPI(cv::_OutputArray*) cudaOutputArrayFromHostMem(cv::cuda::HostMem* hostMem);

CVAPI(cv::_InputOutputArray*) cudaInputOutputArrayFromHostMem(cv::cuda::HostMem* hostMem);

CVAPI(void) cudaRegisterPageLocked(cv::Mat* m);

CVAPI(void) cudaUnregisterPageLocked(cv::Mat* m);

//----------------------------------------------------------------------------
//
//  Event
//
//----------------------------------------------------------------------------
CVAPI(cv::cuda::Event*) cudaEventCreate(int flags);

CVAPI(void) cudaEventRelease(cv::cuda::Event** e);

CVAPI(void) cudaEventRecord(cv::cuda::Event* e, cv::cuda::Stream* stream);

CVAPI(bool) cudaEventQueryIfComplete(cv::cuda::Event* e);

CVAPI(void) cudaEventWaitForCompletion(cv::cuda::Event* e);

CVAPI(float) cudaEventElapsedTime(cv::cuda::Event* start, cv::cuda::Event* end);

//----------------------------------------------------------------------------
//
//  BufferPool
//
//----------------------------------------------------------------------------
CVAPI(void) cudaSetBufferPoolUsage(bool on);

CVAPI(void) cudaSetBufferPoolConfig(int deviceId, size_t stackSize, int stackCount);

CVAPI(cv::cuda::BufferPool*) cudaBufferPoolCreate(cv::cuda::Stream* stream);

CVAPI(void) cudaBufferPoolRelease(cv::cuda::BufferPool** pool);

CVAPI(cv::cuda::GpuMat*) cudaBufferPoolGetBuffer(cv::cuda::BufferPool* pool, int rows, int cols, int type);

//----------------------------------------------------------------------------
//
//  Other
//
//----------------------------------------------------------------------------
CVAPI(cv::cuda::Stream*) streamWrap(size_t cudaStreamMemoryAddress);

CVAPI(void) cudaEnsureSizeIsEnough(int rows, int cols, int type, cv::_OutputArray* arr);




#endif