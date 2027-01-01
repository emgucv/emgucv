//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#include "video_c.h"

//BackgroundSubtractorMOG2
cv::BackgroundSubtractorMOG2* cveBackgroundSubtractorMOG2Create(int history, float varThreshold, bool bShadowDetection, cv::BackgroundSubtractor** bgSubtractor, cv::Algorithm** algorithm, cv::Ptr<cv::BackgroundSubtractorMOG2>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		cv::Ptr<cv::BackgroundSubtractorMOG2> ptr = cv::createBackgroundSubtractorMOG2(history, varThreshold, bShadowDetection);
		*sharedPtr = new cv::Ptr<cv::BackgroundSubtractorMOG2>(ptr);
		cv::BackgroundSubtractorMOG2* bs = ptr.get();
		*bgSubtractor = dynamic_cast<cv::BackgroundSubtractor*>(bs);
		*algorithm = dynamic_cast<cv::Algorithm*>(bs);
		return bs;
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveBackgroundSubtractorMOG2Release(cv::BackgroundSubtractorMOG2** bgSubtractor, cv::Ptr<cv::BackgroundSubtractorMOG2>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		delete *sharedPtr;
		*bgSubtractor = 0;
		*sharedPtr = 0;
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//BackgroundSubtractor
void cveBackgroundSubtractorUpdate(cv::BackgroundSubtractor* bgSubtractor, cv::_InputArray* image, cv::_OutputArray* fgmask, double learningRate)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		//cv::Mat imgMat = cv::cvarrToMat(image);
		//cv::Mat fgMat = cv::cvarrToMat(fgmask);
		bgSubtractor->apply(*image, *fgmask, learningRate);
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveBackgroundSubtractorGetBackgroundImage(cv::BackgroundSubtractor* bgSubtractor, cv::_OutputArray* backgroundImage)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		bgSubtractor->getBackgroundImage(*backgroundImage);
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//BackgroundSubtractorKNN
cv::BackgroundSubtractorKNN* cveBackgroundSubtractorKNNCreate(int history, double dist2Threshold, bool detectShadows, cv::BackgroundSubtractor** bgSubtractor, cv::Algorithm** algorithm, cv::Ptr<cv::BackgroundSubtractorKNN>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		cv::Ptr<cv::BackgroundSubtractorKNN> ptr = cv::createBackgroundSubtractorKNN(history, dist2Threshold, detectShadows);

		*sharedPtr = new cv::Ptr<cv::BackgroundSubtractorKNN>(ptr);

		cv::BackgroundSubtractorKNN* bs = ptr.get();
		*bgSubtractor = dynamic_cast<cv::BackgroundSubtractor*>(bs);
		*algorithm = dynamic_cast<cv::Algorithm*>(bs);
		return bs;
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveBackgroundSubtractorKNNRelease(cv::BackgroundSubtractorKNN** bgSubtractor, cv::Ptr<cv::BackgroundSubtractorKNN>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		delete *sharedPtr;
		*bgSubtractor = 0;
		*sharedPtr = 0;
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}


cv::FarnebackOpticalFlow* cveFarnebackOpticalFlowCreate(
	int numLevels,
	double pyrScale,
	bool fastPyramids,
	int winSize,
	int numIters,
	int polyN,
	double polySigma,
	int flags,
	cv::DenseOpticalFlow** denseOpticalFlow,
	cv::Algorithm** algorithm,
	cv::Ptr<cv::FarnebackOpticalFlow>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		cv::Ptr<cv::FarnebackOpticalFlow> dof = cv::FarnebackOpticalFlow::create(
			numLevels, pyrScale, fastPyramids, winSize, numIters, polyN, polySigma, flags
		);
		*sharedPtr = new cv::Ptr<cv::FarnebackOpticalFlow>(dof);
		cv::FarnebackOpticalFlow* ptr = dof.get();
		*denseOpticalFlow = dynamic_cast<cv::DenseOpticalFlow*>(ptr);
		*algorithm = dynamic_cast<cv::Algorithm*>(ptr);
		return ptr;
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveFarnebackOpticalFlowRelease(cv::FarnebackOpticalFlow** flow, cv::Ptr<cv::FarnebackOpticalFlow>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		delete *sharedPtr;
		*flow = 0;
		*sharedPtr = 0;
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}


void cveDenseOpticalFlowCalc(cv::DenseOpticalFlow* dof, cv::_InputArray* i0, cv::_InputArray* i1, cv::_InputOutputArray* flow)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		dof->calc(*i0, *i1, *flow);
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveSparseOpticalFlowCalc(
	cv::SparseOpticalFlow* sof,
	cv::_InputArray* prevImg, cv::_InputArray* nextImg,
	cv::_InputArray* prevPts, cv::_InputOutputArray* nextPts,
	cv::_OutputArray* status,
	cv::_OutputArray* err)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		sof->calc(*prevImg, *nextImg, *prevPts, *nextPts, *status, err ? *err : dynamic_cast<cv::OutputArray>(cv::noArray()));
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::SparsePyrLKOpticalFlow* cveSparsePyrLKOpticalFlowCreate(
	cv::Size* winSize,
	int maxLevel,
	cv::TermCriteria* crit,
	int flags,
	double minEigThreshold,
	cv::SparseOpticalFlow** sparseOpticalFlow,
	cv::Algorithm** algorithm,
	cv::Ptr<cv::SparsePyrLKOpticalFlow>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		cv::Ptr<cv::SparsePyrLKOpticalFlow> sof = cv::SparsePyrLKOpticalFlow::create(
			*winSize, maxLevel, *crit, flags, minEigThreshold
		);
		*sharedPtr = new cv::Ptr<cv::SparsePyrLKOpticalFlow>(sof);
		cv::SparsePyrLKOpticalFlow* ptr = sof.get();
		*sparseOpticalFlow = dynamic_cast<cv::SparseOpticalFlow*>(ptr);
		*algorithm = dynamic_cast<cv::Algorithm*>(ptr);
		return ptr;
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveSparsePyrLKOpticalFlowRelease(cv::SparsePyrLKOpticalFlow** flow, cv::Ptr<cv::SparsePyrLKOpticalFlow>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		delete *sharedPtr;
		*flow = 0;
		*sharedPtr = 0;
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDenseOpticalFlowRelease(cv::Ptr<cv::DenseOpticalFlow>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		delete *sharedPtr;
		*sharedPtr = 0;
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveCalcOpticalFlowFarneback(
	cv::_InputArray* prev, 
	cv::_InputArray* next, 
	cv::_InputOutputArray* flow, 
	double pyrScale, 
	int levels, 
	int winSize, 
	int iterations, 
	int polyN, 
	double polySigma, 
	int flags)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		cv::calcOpticalFlowFarneback(*prev, *next, *flow, pyrScale, levels, winSize, iterations, polyN, polySigma, flags);
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveCalcOpticalFlowPyrLK(
	cv::_InputArray* prevImg, 
	cv::_InputArray* nextImg, 
	cv::_InputArray* prevPts, 
	cv::_InputOutputArray* nextPts, 
	cv::_OutputArray* status, 
	cv::_OutputArray* err, 
	cv::Size* winSize, 
	int maxLevel, 
	cv::TermCriteria* criteria, 
	int flags, 
	double minEigenThreshold)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		cv::calcOpticalFlowPyrLK(*prevImg, *nextImg, *prevPts, *nextPts, *status, *err, *winSize, maxLevel, *criteria, flags, minEigenThreshold);
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveCamShift(cv::_InputArray* probImage, cv::Rect* window, cv::TermCriteria* criteria, cv::RotatedRect* result)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		cv::Rect rect = *window;
		cv::RotatedRect rr = cv::CamShift(*probImage, rect, *criteria);
		*window = rect;
		result->center = rr.center;
		result->size = rr.size;
		result->angle = rr.angle;
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

int cveMeanShift(cv::_InputArray* probImage, cv::Rect* window, cv::TermCriteria* criteria)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		cv::Rect rect = *window;
		int result = cv::meanShift(*probImage, rect, *criteria);
		*window = rect;
		return result;
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

int cveBuildOpticalFlowPyramid(
	cv::_InputArray* img,
	cv::_OutputArray* pyramid,
	cv::Size* winSize,
	int maxLevel,
	bool withDerivatives,
	int pyrBorder,
	int derivBorder,
	bool tryReuseInputImage)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		return cv::buildOpticalFlowPyramid(*img, *pyramid, *winSize, maxLevel, withDerivatives, pyrBorder, derivBorder, tryReuseInputImage);
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

/*
void cveEstimateRigidTransform(cv::_InputArray* src, cv::_InputArray* dst, bool fullAffine, cv::Mat* result)
{
	cv::Mat r = cv::estimateRigidTransform(*src, *dst, fullAffine);
	cv::swap(r, *result);
}*/

double cveFindTransformECC(
	cv::_InputArray* templateImage, cv::_InputArray* inputImage,
	cv::_InputOutputArray* warpMatrix, int motionType,
	cv::TermCriteria* criteria,
	cv::_InputArray* inputMask)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		return cv::findTransformECC(
			*templateImage, *inputImage,
			*warpMatrix, motionType,
			*criteria,
			inputMask ? *inputMask : static_cast<cv::InputArray>(cv::noArray()));
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

double cveComputeECC(cv::_InputArray* templateImage, cv::_InputArray* inputImage, cv::_InputArray* inputMask)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		cv::InputArray mask = inputMask ? *inputMask : static_cast<cv::InputArray>(cv::noArray());
		int depth = templateImage->depth();
		if (templateImage->channels() > 1 && (depth == CV_8U || depth == CV_16U) && templateImage->type() == inputImage->type())
		{
			//OpenCV handles unsigned images correctly only if they have a single channel. With more channels, the values
			//below the mean become 0 and the result is wrong.
			cv::Mat templateFloat, inputFloat;
			templateImage->getMat().convertTo(templateFloat, CV_32F);
			inputImage->getMat().convertTo(inputFloat, CV_32F);
			return cv::computeECC(templateFloat, inputFloat, mask);
		}
		return cv::computeECC(*templateImage, *inputImage, mask);
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

double cveFindTransformECCWithMask(
	cv::_InputArray* templateImage, cv::_InputArray* inputImage,
	cv::_InputArray* templateMask, cv::_InputArray* inputMask,
	cv::_InputOutputArray* warpMatrix, int motionType,
	cv::TermCriteria* criteria, int gaussFiltSize)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		return cv::findTransformECCWithMask(
			*templateImage, *inputImage,
			templateMask ? *templateMask : static_cast<cv::InputArray>(cv::noArray()),
			inputMask ? *inputMask : static_cast<cv::InputArray>(cv::noArray()),
			*warpMatrix, motionType, *criteria, gaussFiltSize);
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

double cveFindTransformECCMultiScale(
	cv::_InputArray* reference, cv::_InputArray* sample,
	cv::Mat* warpMatrix, int motionType,
	cv::TermCriteria* criteria, std::vector<int>* itersPerLevel,
	int gaussFiltSize, int nlevels, int interpolation,
	cv::_InputArray* referenceMask, cv::_InputArray* sampleMask)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		//OpenCV writes to the first level without checking that there is one
		CV_Assert(nlevels > 0);
		cv::ECCParameters p;
		p.motionType = motionType;
		p.criteria = *criteria;
		if (itersPerLevel)
			p.itersPerLevel = *itersPerLevel;
		p.gaussFiltSize = gaussFiltSize;
		p.nlevels = nlevels;
		p.interpolation = interpolation;
		return cv::findTransformECCMultiScale(
			*reference, *sample, *warpMatrix, p,
			referenceMask ? *referenceMask : static_cast<cv::InputArray>(cv::noArray()),
			sampleMask ? *sampleMask : static_cast<cv::InputArray>(cv::noArray()));
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveReadOpticalFlow(cv::String* path, cv::Mat* flow)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		cv::Mat result = cv::readOpticalFlow(*path);
		cv::swap(result, *flow);
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

bool cveWriteOpticalFlow(cv::String* path, cv::_InputArray* flow)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		return cv::writeOpticalFlow(*path, *flow);
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(false)
}


cv::KalmanFilter* cveKalmanFilterCreate(int dynamParams, int measureParams, int controlParams, int type)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		return new cv::KalmanFilter(dynamParams, measureParams, controlParams, type);
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveKalmanFilterRelease(cv::KalmanFilter** filter)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		delete *filter;
		*filter = 0;
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

const cv::Mat* cveKalmanFilterPredict(cv::KalmanFilter* kalman, cv::Mat* control)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		return &(kalman->predict(control ? *control : cv::Mat()));
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

const cv::Mat* cveKalmanFilterCorrect(cv::KalmanFilter* kalman, cv::Mat* measurement)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		return &(kalman->correct(*measurement));
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

cv::DISOpticalFlow* cveDISOpticalFlowCreate(int preset, cv::DenseOpticalFlow** denseFlow, cv::Algorithm** algorithm, cv::Ptr<cv::DISOpticalFlow>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		cv::Ptr<cv::DISOpticalFlow> ptr = cv::DISOpticalFlow::create(preset);
		*sharedPtr = new cv::Ptr<cv::DISOpticalFlow>(ptr);
		*denseFlow = dynamic_cast<cv::DenseOpticalFlow*>(ptr.get());
		*algorithm = dynamic_cast<cv::Algorithm*>(ptr.get());
		return ptr.get();
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveDISOpticalFlowRelease(cv::DISOpticalFlow** flow, cv::Ptr<cv::DISOpticalFlow>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		delete *sharedPtr;
		*flow = 0;
		*sharedPtr = 0;
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::VariationalRefinement* cveVariationalRefinementCreate(cv::DenseOpticalFlow** denseFlow, cv::Algorithm** algorithm, cv::Ptr<cv::VariationalRefinement>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		cv::Ptr<cv::VariationalRefinement> ptr = cv::VariationalRefinement::create();
		*sharedPtr = new cv::Ptr<cv::VariationalRefinement>(ptr);
		*denseFlow = dynamic_cast<cv::DenseOpticalFlow*>(ptr.get());
		*algorithm = dynamic_cast<cv::Algorithm*>(ptr.get());
		return ptr.get();
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveVariationalRefinementRelease(cv::VariationalRefinement** flow, cv::Ptr<cv::VariationalRefinement>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		delete *sharedPtr;
		*flow = 0;
		*sharedPtr = 0;
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

/*
cv::Tracker* cveTrackerCreate(cv::String* trackerType)
{
   cv::Ptr<cv::Tracker> tracker = cv::Tracker::create(*trackerType);
   tracker.addref();
   return tracker.get();
}*/
void cveTrackerInit(cv::Tracker* tracker, cv::_InputArray* image, cv::Rect* boundingBox)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		return tracker->init(*image, *boundingBox);
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
bool cveTrackerUpdate(cv::Tracker* tracker, cv::_InputArray* image, cv::Rect* boundingBox)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		cv::Rect box;
		bool result = tracker->update(*image, box);
		*boundingBox = box;
		return result;
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(false)
}
/*
void cveTrackerRelease(cv::Tracker** tracker)
{
   delete *tracker;
   *tracker = 0;
}
*/

cv::TrackerMIL* cveTrackerMILCreate(
	float samplerInitInRadius,
	int samplerInitMaxNegNum,
	float samplerSearchWinSize,
	float samplerTrackInRadius,
	int samplerTrackMaxPosNum,
	int samplerTrackMaxNegNum,
	int featureSetNumFeatures,
	cv::Tracker** tracker,
	cv::Ptr<cv::TrackerMIL>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		cv::TrackerMIL::Params p;
		p.samplerInitInRadius = samplerInitInRadius;
		p.samplerInitMaxNegNum = samplerInitMaxNegNum;
		p.samplerSearchWinSize = samplerSearchWinSize;
		p.samplerTrackInRadius = samplerTrackInRadius;
		p.samplerTrackMaxPosNum = samplerTrackMaxPosNum;
		p.samplerTrackMaxNegNum = samplerTrackMaxNegNum;
		p.featureSetNumFeatures = featureSetNumFeatures;

		cv::Ptr<cv::TrackerMIL> ptr = cv::TrackerMIL::create(p);
		*sharedPtr = new cv::Ptr<cv::TrackerMIL>(ptr);
		*tracker = dynamic_cast<cv::Tracker*>(ptr.get());
		return ptr.get();
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveTrackerMILRelease(cv::Ptr<cv::TrackerMIL>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		delete* sharedPtr;
		*sharedPtr = 0;
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::TrackerDaSiamRPN* cveTrackerDaSiamRPNCreate(
	cv::String* model,
	cv::String* kernel_cls1,
	cv::String* kernel_r1,
	int backend,
	int target,
	cv::Tracker** tracker,
	cv::Ptr<cv::TrackerDaSiamRPN>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		cv::TrackerDaSiamRPN::Params p;
		p.model = *model;
		p.kernel_cls1 = *kernel_cls1;
		p.kernel_r1 = *kernel_r1;
		p.backend = backend;
		p.target = target;

		cv::Ptr<cv::TrackerDaSiamRPN> ptr = cv::TrackerDaSiamRPN::create(p);
		*sharedPtr = new cv::Ptr<cv::TrackerDaSiamRPN>(ptr);
		*tracker = dynamic_cast<cv::Tracker*>(ptr.get());
		return ptr.get();
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}


void cveTrackerDaSiamRPNRelease(cv::Ptr<cv::TrackerDaSiamRPN>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		delete* sharedPtr;
		*sharedPtr = 0;
	#else
		throw_no_video();
	#endif	
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::TrackerNano* cveTrackerNanoCreate(
	cv::String* backbone,
	cv::String* neckhead,
	int backend,
	int target,
	cv::Tracker** tracker,
	cv::Ptr< cv::TrackerNano >** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		cv::TrackerNano::Params p;
		p.backbone = *backbone;
		p.neckhead = *neckhead;
		p.backend = backend;
		p.target = target;

		cv::Ptr<cv::TrackerNano> ptr = cv::TrackerNano::create(p);
		*sharedPtr = new cv::Ptr<cv::TrackerNano>(ptr);
		*tracker = dynamic_cast<cv::Tracker*>(ptr.get());
		return ptr.get();
	#else
		throw_no_video();
	#endif	
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveTrackerNanoRelease(cv::Ptr< cv::TrackerNano >** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		delete* sharedPtr;
		*sharedPtr = 0;
	#else
		throw_no_video();
	#endif		
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::TrackerVit* cveTrackerVitCreate(
	cv::String* net,
	cv::Scalar* meanValue,
	cv::Scalar* stdValue,
	float trackingScoreThreshold,
	int backend,
	int target,
	cv::Tracker** tracker,
	cv::Ptr<cv::TrackerVit>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		cv::TrackerVit::Params p;
		p.net = *net;
		p.meanvalue = *meanValue;
		p.stdvalue = *stdValue;
		p.tracking_score_threshold = trackingScoreThreshold;
		p.backend = backend;
		p.target = target;

		cv::Ptr<cv::TrackerVit> ptr = cv::TrackerVit::create(p);
		*sharedPtr = new cv::Ptr<cv::TrackerVit>(ptr);
		*tracker = dynamic_cast<cv::Tracker*>(ptr.get());
		return ptr.get();
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveTrackerVitRelease(cv::Ptr<cv::TrackerVit>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_VIDEO
		delete* sharedPtr;
		*sharedPtr = 0;
	#else
		throw_no_video();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
