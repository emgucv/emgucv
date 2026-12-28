//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#include "optflow_c.h"
#include <memory>

void cveUpdateMotionHistory(cv::_InputArray* silhouette, cv::_InputOutputArray* mhi, double timestamp, double duration)
{
	try
	{
	#ifdef HAVE_OPENCV_OPTFLOW
	   cv::motempl::updateMotionHistory(*silhouette, *mhi, timestamp, duration);
	#else
		throw_no_optflow();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveCalcMotionGradient(cv::_InputArray* mhi, cv::_OutputArray* mask, cv::_OutputArray* orientation, double delta1, double delta2, int apertureSize)
{
	try
	{
	#ifdef HAVE_OPENCV_OPTFLOW
	   cv::motempl::calcMotionGradient(*mhi, *mask, *orientation, delta1, delta2, apertureSize);
	#else
		throw_no_optflow();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
double cveCalcGlobalOrientation(cv::_InputArray* orientation, cv::_InputArray* mask, cv::_InputArray* mhi, double timestamp, double duration)
{
	try
	{
	#ifdef HAVE_OPENCV_OPTFLOW
	   return cv::motempl::calcGlobalOrientation(*orientation, *mask, *mhi, timestamp, duration);
	#else
		throw_no_optflow();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveSegmentMotion(cv::_InputArray* mhi, cv::_OutputArray* segmask, std::vector< cv::Rect >* boundingRects, double timestamp, double segThresh)
{
	try
	{
	#ifdef HAVE_OPENCV_OPTFLOW
	   cv::motempl::segmentMotion(*mhi, *segmask, *boundingRects, timestamp, segThresh);
	#else
		throw_no_optflow();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::DenseOpticalFlow* cveOptFlowDeepFlowCreate(cv::Algorithm** algorithm, cv::Ptr<cv::DenseOpticalFlow>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_OPTFLOW
		cv::Ptr<cv::DenseOpticalFlow> ptr = cv::optflow::createOptFlow_DeepFlow();
		*sharedPtr = new cv::Ptr<cv::DenseOpticalFlow>(ptr);
		cv::DenseOpticalFlow* flowPtr = (*sharedPtr)->get();
		*algorithm = dynamic_cast<cv::Algorithm*>(flowPtr);
		return flowPtr;
	#else
		throw_no_optflow();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}


cv::DenseOpticalFlow* cveOptFlowPCAFlowCreate(cv::Algorithm** algorithm, cv::Ptr<cv::DenseOpticalFlow>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_OPTFLOW
		cv::Ptr<cv::DenseOpticalFlow> ptr = cv::optflow::createOptFlow_PCAFlow();
		*sharedPtr = new cv::Ptr<cv::DenseOpticalFlow>(ptr);
		cv::DenseOpticalFlow* flowPtr = (*sharedPtr)->get();
		*algorithm = dynamic_cast<cv::Algorithm*>(flowPtr);
		return flowPtr;
	#else
		throw_no_optflow();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}


cv::optflow::DualTVL1OpticalFlow* cveDenseOpticalFlowCreateDualTVL1(cv::DenseOpticalFlow** denseOpticalFlow, cv::Algorithm** algorithm, cv::Ptr<cv::optflow::DualTVL1OpticalFlow>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_OPTFLOW
		cv::Ptr<cv::optflow::DualTVL1OpticalFlow> dof = cv::optflow::createOptFlow_DualTVL1();
		*sharedPtr = new cv::Ptr<cv::optflow::DualTVL1OpticalFlow>(dof);
		cv::optflow::DualTVL1OpticalFlow* ptr = (*sharedPtr)->get();
		*denseOpticalFlow = dynamic_cast<cv::DenseOpticalFlow*>(ptr);
		*algorithm = dynamic_cast<cv::Algorithm*>(ptr);
		return ptr;
	#else
		throw_no_optflow();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveDualTVL1OpticalFlowRelease(cv::Ptr<cv::optflow::DualTVL1OpticalFlow>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_OPTFLOW
		delete *sharedPtr;
		*sharedPtr = 0;
#else
		throw_no_optflow();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::optflow::RLOFOpticalFlowParameter* cveRLOFOpticalFlowParameterCreate()
{
	try
	{
	#ifdef HAVE_OPENCV_OPTFLOW
		return new cv::optflow::RLOFOpticalFlowParameter();
	#else
		throw_no_optflow();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveRLOFOpticalFlowParameterRelease(cv::optflow::RLOFOpticalFlowParameter** p)
{
	try
	{
#ifdef HAVE_OPENCV_OPTFLOW
		delete *p;
		*p = 0;
#else
		throw_no_optflow();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::optflow::DenseRLOFOpticalFlow* cveDenseRLOFOpticalFlowCreate(
	cv::optflow::RLOFOpticalFlowParameter* rlofParameter,
	float forwardBackwardThreshold,
	cv::Size* gridStep,
	int interpType,
	int epicK,
	float epicSigma,
	float epicLambda,
	bool usePostProc,
	float fgsLambda,
	float fgsSigma,
	cv::DenseOpticalFlow** denseOpticalFlow,
	cv::Algorithm** algorithm,
	cv::Ptr<cv::optflow::DenseRLOFOpticalFlow>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_OPTFLOW
		cv::Ptr<cv::optflow::RLOFOpticalFlowParameter> pPtr(rlofParameter, [](cv::optflow::RLOFOpticalFlowParameter* p) {});
		cv::Ptr<cv::optflow::DenseRLOFOpticalFlow> rlof = cv::optflow::DenseRLOFOpticalFlow::create(
			pPtr,
			forwardBackwardThreshold,
			*gridStep,
		 	static_cast<cv::optflow::InterpolationType>(interpType),
			epicK,
			epicSigma,
			epicLambda,
			usePostProc,
			fgsLambda,
			fgsSigma);
		*sharedPtr = new cv::Ptr<cv::optflow::DenseRLOFOpticalFlow>(rlof);
		cv::optflow::DenseRLOFOpticalFlow* ptr = (*sharedPtr)->get();
		*denseOpticalFlow = dynamic_cast<cv::optflow::DenseRLOFOpticalFlow*>(ptr);
		*algorithm = dynamic_cast<cv::Algorithm*>(ptr);
		return ptr;
	#else
		throw_no_optflow();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveDenseRLOFOpticalFlowRelease(cv::Ptr<cv::optflow::DenseRLOFOpticalFlow>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_OPTFLOW
		delete *sharedPtr;
		*sharedPtr = 0;
#else
		throw_no_optflow();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}


cv::optflow::SparseRLOFOpticalFlow* cveSparseRLOFOpticalFlowCreate(
	cv::optflow::RLOFOpticalFlowParameter* rlofParameter,
	float forwardBackwardThreshold,
	cv::SparseOpticalFlow** sparseOpticalFlow,
	cv::Algorithm** algorithm,
	cv::Ptr<cv::optflow::SparseRLOFOpticalFlow>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_OPTFLOW
		cv::Ptr<cv::optflow::RLOFOpticalFlowParameter> pPtr(rlofParameter, [](cv::optflow::RLOFOpticalFlowParameter* p) {});
		cv::Ptr<cv::optflow::SparseRLOFOpticalFlow> rlof = cv::optflow::SparseRLOFOpticalFlow::create(
			pPtr,
			forwardBackwardThreshold);
		*sharedPtr = new cv::Ptr<cv::optflow::SparseRLOFOpticalFlow>(rlof);
		cv::optflow::SparseRLOFOpticalFlow* ptr = (*sharedPtr)->get();
		*sparseOpticalFlow = dynamic_cast<cv::optflow::SparseRLOFOpticalFlow*>(ptr);
		*algorithm = dynamic_cast<cv::Algorithm*>(ptr);
		return ptr;
	#else
		throw_no_optflow();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveSparseRLOFOpticalFlowRelease(cv::Ptr<cv::optflow::SparseRLOFOpticalFlow>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_OPTFLOW
		delete *sharedPtr;
		*sharedPtr = 0;
#else
		throw_no_optflow();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}