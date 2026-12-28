//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#include "ocl_c.h"


void oclGetPlatformsInfo(std::vector<cv::ocl::PlatformInfo>* oclPlatforms)
{
	try
	{
		cv::ocl::getPlatfomsInfo(*oclPlatforms);
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}


bool cveHaveOpenCL()
{
	try
	{
		return cv::ocl::haveOpenCL();
	}
	CVAPI_CATCH_CV_ERRORS(false)
}
bool cveUseOpenCL()
{
	try
	{
		return cv::ocl::useOpenCL();
	}
	CVAPI_CATCH_CV_ERRORS(false)
}
void cveSetUseOpenCL(bool flag)
{
	try
	{
		return cv::ocl::setUseOpenCL(flag);
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveOclFinish()
{
	try
	{
		cv::ocl::finish();
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//----------------------------------------------------------------------------
//
//  OclPlatformInfo
//
//----------------------------------------------------------------------------

void oclPlatformInfoGetVersion(cv::ocl::PlatformInfo* oclPlatformInfo, cv::String* platformVersion)
{
	try
	{
		*platformVersion = oclPlatformInfo->version();
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void oclPlatformInfoGetName(cv::ocl::PlatformInfo* oclPlatformInfo, cv::String* platformName)
{
	try
	{
		*platformName = oclPlatformInfo->name();
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void oclPlatformInfoGetVender(cv::ocl::PlatformInfo* oclPlatformInfo, cv::String* platformVender)
{
	try
	{
		*platformVender = oclPlatformInfo->vendor();
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

int oclPlatformInfoDeviceNumber(cv::ocl::PlatformInfo* platformInfo)
{
	try
	{
		return platformInfo->deviceNumber();
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void oclPlatformInfoGetDevice(cv::ocl::PlatformInfo* platformInfo, cv::ocl::Device* device, int d)
{
	try
	{
		platformInfo->getDevice(*device, d);
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void oclPlatformInfoRelease(cv::ocl::PlatformInfo** platformInfo)
{
	try
	{
		delete* platformInfo;
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//----------------------------------------------------------------------------
//
//  OclDeviceInfo
//
//----------------------------------------------------------------------------
cv::ocl::Device* oclDeviceCreate()
{
	try
	{
		return new cv::ocl::Device();
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
const cv::ocl::Device* oclDeviceGetDefault()
{
	try
	{
		return  &cv::ocl::Device::getDefault();
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void oclDeviceRelease(cv::ocl::Device** device)
{
	try
	{
		delete* device;
		*device = 0;
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//----------------------------------------------------------------------------
//
//  OclContext
//
//----------------------------------------------------------------------------
cv::ocl::Context* oclContextCreate()
{
	try
	{
		return new cv::ocl::Context();
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
cv::ocl::Context* oclContextGetDefault()
{
	try
	{
		return &cv::ocl::Context::getDefault();
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void oclContextRelease(cv::ocl::Context** context)
{
	try
	{
		delete* context;
		*context = 0;
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
const cv::ocl::Program* oclContextGetProg(
	cv::ocl::Context* context,
	cv::ocl::ProgramSource* prog,
	cv::String* buildopt,
	cv::String* errmsg)
{
	try
	{
		cv::String tmp;
		errmsg = errmsg ? errmsg : &tmp;
		cv::ocl::Program program = context->getProg(*prog, *buildopt, *errmsg);
		cv::ocl::Program* p = new cv::ocl::Program(program);
		return p;
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

//----------------------------------------------------------------------------
//
//  OclProgram
//
//----------------------------------------------------------------------------
cv::ocl::Program* oclProgramCreate()
{
	try
	{
		return new cv::ocl::Program();
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void oclProgramRelease(cv::ocl::Program** program)
{
	try
	{
		delete* program;
		*program = 0;
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void oclProgramGetBinary(cv::ocl::Program* program, std::vector<char>* binary)
{
	try
	{
		program->getBinary(*binary);
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//----------------------------------------------------------------------------
//
//  OclProgramSource
//
//----------------------------------------------------------------------------
cv::ocl::ProgramSource* oclProgramSourceCreate(cv::String* source)
{
	try
	{
		return new cv::ocl::ProgramSource(*source);
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void oclProgramSourceRelease(cv::ocl::ProgramSource** programSource)
{
	try
	{
		delete* programSource;
		*programSource = 0;
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
const cv::String* oclProgramSourceGetSource(cv::ocl::ProgramSource* programSource)
{
	try
	{
		return &programSource->source();
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

//----------------------------------------------------------------------------
//
//  OclKernel
//
//----------------------------------------------------------------------------
cv::ocl::Kernel* oclKernelCreateDefault()
{
	try
	{
		return new cv::ocl::Kernel();
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
bool oclKernelCreate(cv::ocl::Kernel* kernel, cv::String* kname, cv::ocl::ProgramSource* source, cv::String* buildOpts, cv::String* errmsg)
{
	try
	{
		return kernel->create(kname->c_str(), *source, *buildOpts, errmsg);
	}
	CVAPI_CATCH_CV_ERRORS(false)
}
void oclKernelRelease(cv::ocl::Kernel** kernel)
{
	try
	{
		delete* kernel;
		*kernel = 0;
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
int oclKernelSetImage2D(cv::ocl::Kernel* kernel, int i, cv::ocl::Image2D* image2D)
{
	try
	{
		return kernel->set(i, *image2D);
	}
	CVAPI_CATCH_CV_ERRORS(-1)
}
int oclKernelSetUMat(cv::ocl::Kernel* kernel, int i, cv::UMat* umat)
{
	try
	{
		return kernel->set(i, *umat);
	}
	CVAPI_CATCH_CV_ERRORS(-1)
}
int oclKernelSet(cv::ocl::Kernel* kernel, int i, void* value, int size)
{
	try
	{
		return kernel->set(i, value, static_cast<size_t>(size));
	}
	CVAPI_CATCH_CV_ERRORS(-1)
}
int oclKernelSetKernelArg(cv::ocl::Kernel* kernel, int i, cv::ocl::KernelArg* kernelArg)
{
	try
	{
		return kernel->set(i, *kernelArg);
	}
	CVAPI_CATCH_CV_ERRORS(-1)
}
bool oclKernelRun(cv::ocl::Kernel* kernel, int dims, size_t* globalsize, size_t* localsize, bool sync, cv::ocl::Queue* q)
{
	try
	{
		return kernel->run(dims, globalsize, localsize, sync, q ? *q : cv::ocl::Queue());
	}
	CVAPI_CATCH_CV_ERRORS(false)
}
//----------------------------------------------------------------------------
//
//  OclImage2D
//
//----------------------------------------------------------------------------
cv::ocl::Image2D* oclImage2DFromUMat(cv::UMat* src, bool norm, bool alias)
{
	try
	{
		cv::ocl::Image2D* img2d = new cv::ocl::Image2D(*src, norm, alias);
		return img2d;
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void oclImage2DRelease(cv::ocl::Image2D** image2D)
{
	try
	{
		delete* image2D;
		*image2D = 0;
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//----------------------------------------------------------------------------
//
//  OclKernelArg
//
//----------------------------------------------------------------------------
cv::ocl::KernelArg* oclKernelArgCreate(int flags, cv::UMat* m, int wscale, int iwscale, const void* obj, size_t sz)
{
	try
	{
		return new cv::ocl::KernelArg(flags, m, wscale, iwscale, obj, sz);
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void oclKernelArgRelease(cv::ocl::KernelArg** k)
{
	try
	{
		delete* k;
		*k = 0;
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//----------------------------------------------------------------------------
//
//  OclQueue
//
//----------------------------------------------------------------------------
cv::ocl::Queue* oclQueueCreate()
{
	try
	{
		return new cv::ocl::Queue();
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void oclQueueFinish(cv::ocl::Queue* queue)
{
	try
	{
		queue->finish();
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void oclQueueRelease(cv::ocl::Queue** queue)
{
	try
	{
		delete* queue;
		*queue = 0;
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}


void oclTypeToString(int type, cv::String* str)
{
	try
	{
		const char* s = cv::ocl::typeToStr(type);
		*str = s;
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}