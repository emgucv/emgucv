//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#include "mcc_c.h"

cv::mcc::CChecker* cveCCheckerCreate(cv::Ptr<cv::mcc::CChecker>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_OBJDETECT
		cv::Ptr<cv::mcc::CChecker> checker = cv::mcc::CChecker::create();
		*sharedPtr = new cv::Ptr<cv::mcc::CChecker>(checker);
		return (*sharedPtr)->get();
	#else
		throw_no_objdetect();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveCCheckerGetBox(cv::mcc::CChecker* checker, std::vector< cv::Point2f >* box)
{
	try
	{
	#ifdef HAVE_OPENCV_OBJDETECT
		std::vector<cv::Point2f> pts = checker->getBox();
		*box = pts;
	#else
		throw_no_objdetect();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveCCheckerSetBox(cv::mcc::CChecker* checker, std::vector< cv::Point2f >* box)
{
	try
	{
	#ifdef HAVE_OPENCV_OBJDETECT
		checker->setBox(*box);
	#else
		throw_no_objdetect();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveCCheckerGetCenter(cv::mcc::CChecker* checker, cv::Point2f* center)
{
	try
	{
	#ifdef HAVE_OPENCV_OBJDETECT
		cv::Point2f p = checker->getCenter();
		center->x = p.x;
		center->y = p.y;
	#else
		throw_no_objdetect();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveCCheckerSetCenter(cv::mcc::CChecker* checker, cv::Point2f* center)
{
	try
	{
	#ifdef HAVE_OPENCV_OBJDETECT
		cv::Point2f p = *center;
		checker->setCenter(p);
	#else
		throw_no_objdetect();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveCCheckerRelease(cv::Ptr<cv::mcc::CChecker>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_OBJDETECT
		delete* sharedPtr;
		*sharedPtr = 0;
	#else
		throw_no_objdetect();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveCCheckerGetChartsRGB(cv::mcc::CChecker* checker, cv::_OutputArray* chartsRgb, bool getStats)
{
	try
	{
	#ifdef HAVE_OPENCV_OBJDETECT
		cv::Mat m = checker->getChartsRGB(getStats);
		m.copyTo(*chartsRgb);
	#else
		throw_no_objdetect();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveCCheckerSetChartsRGB(cv::mcc::CChecker* checker, cv::Mat* chartsRgb)
{
	try
	{
	#ifdef HAVE_OPENCV_OBJDETECT
		checker->setChartsRGB(*chartsRgb);
	#else
		throw_no_objdetect();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

/*
cv::mcc::CCheckerDraw* cveCCheckerDrawCreate(
	cv::mcc::CChecker* pChecker,
	cv::Scalar* color,
	int thickness,
	cv::Ptr<cv::mcc::CCheckerDraw>** sharedPtr)
{
#ifdef HAVE_OPENCV_OBJDETECT
	cv::Ptr<cv::mcc::CChecker> cCheckerPtr(pChecker, [](cv::mcc::CChecker* p) {});
	cv::Ptr<cv::mcc::CCheckerDraw> checkerDraw = cv::mcc::CCheckerDraw::create(
		cCheckerPtr,
		*color,
		thickness);
	*sharedPtr = new cv::Ptr<cv::mcc::CCheckerDraw>(checkerDraw);
	return (*sharedPtr)->get();
#else
	throw_no_objdetect();
#endif
}

void cveCCheckerDrawDraw(cv::mcc::CCheckerDraw* ccheckerDraw, cv::_InputOutputArray* img)
{
#ifdef HAVE_OPENCV_OBJDETECT
	ccheckerDraw->draw(*img);
#else
	throw_no_objdetect();
#endif
}
void cveCCheckerDrawRelease(cv::Ptr<cv::mcc::CCheckerDraw>** sharedPtr)
{
#ifdef HAVE_OPENCV_OBJDETECT
	delete* sharedPtr;
	*sharedPtr = 0;
#else
	throw_no_objdetect();
#endif  
}

*/

cv::mcc::CCheckerDetector* cveCCheckerDetectorCreate(cv::Algorithm** algorithm, cv::Ptr<cv::mcc::CCheckerDetector>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_OBJDETECT
		cv::Ptr<cv::mcc::CCheckerDetector> checkerDetector = cv::mcc::CCheckerDetector::create();
		*sharedPtr = new cv::Ptr<cv::mcc::CCheckerDetector>(checkerDetector);
		*algorithm = dynamic_cast<cv::Algorithm*>((*sharedPtr)->get());
		return (*sharedPtr)->get();
	#else
		throw_no_objdetect();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

bool cveCCheckerDetectorProcess(
	cv::mcc::CCheckerDetector* detector,
	cv::_InputArray* image,
	std::vector< cv::Rect >* regionOfInterest,
	int nc)
{
	try
	{
	#ifdef HAVE_OPENCV_OBJDETECT
		if (regionOfInterest) {
			return detector->process(*image, *regionOfInterest, nc);
		}
		else
		{
			return detector->process(*image, nc);
		}
	#else
		throw_no_objdetect();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(false)
}


void cveCCheckerDetectorDraw(
	cv::mcc::CCheckerDetector* detector,
	cv::mcc::CChecker* pChecker,
	cv::_InputOutputArray* img,
	cv::Scalar* color,
	int thickness)
{
	try
	{
	#ifdef HAVE_OPENCV_OBJDETECT
		std::vector< cv::Ptr<cv::mcc::CChecker> > checkers;
		cv::Ptr< cv::mcc::CChecker > checkerPtr(pChecker, [](cv::mcc::CChecker* p) {});
		checkers.push_back(checkerPtr);
		detector->draw(checkers, *img, *color, thickness);
	#else
		throw_no_objdetect();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}


cv::mcc::CChecker* cveCCheckerDetectorGetBestColorChecker(cv::mcc::CCheckerDetector* detector, cv::Ptr<cv::mcc::CChecker>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_OBJDETECT
		cv::Ptr<cv::mcc::CChecker> ptr = detector->getBestColorChecker();
		if (ptr.empty())
			return 0;
		// Share the ownership, the detector drops its checkers the next time it processes an image.
		*sharedPtr = new cv::Ptr<cv::mcc::CChecker>(ptr);
		return ptr.get();
	#else
		throw_no_objdetect();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveCCheckerDetectorRelease(cv::Ptr<cv::mcc::CCheckerDetector>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_OBJDETECT
		delete* sharedPtr;
		*sharedPtr = 0;
	#else
		throw_no_objdetect();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::mcc::DetectorParametersMCC* cveDetectorParametersMCCCreate()
{
	try
	{
	#ifdef HAVE_OPENCV_OBJDETECT
		return new cv::mcc::DetectorParametersMCC();
	#else
		throw_no_objdetect();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveDetectorParametersMCCRelease(cv::mcc::DetectorParametersMCC** parameters)
{
	try
	{
	#ifdef HAVE_OPENCV_OBJDETECT
		delete* parameters;
		*parameters = 0;
	#else
		throw_no_objdetect();
	#endif	
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveCCheckerGetColorCharts(
	cv::mcc::CChecker* checker,
	std::vector< cv::Point2f >* charts)
{
	try
	{
	#ifdef HAVE_OPENCV_OBJDETECT
		*charts = checker->getColorCharts();
	#else
		throw_no_objdetect();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveCCheckerGetChartsYCbCr(
	cv::mcc::CChecker* checker,
	cv::_OutputArray* chartsYCbCr)
{
	try
	{
	#ifdef HAVE_OPENCV_OBJDETECT
		checker->getChartsYCbCr().copyTo(*chartsYCbCr);
	#else
		throw_no_objdetect();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveCCheckerSetChartsYCbCr(
	cv::mcc::CChecker* checker,
	cv::Mat* chartsYCbCr)
{
	try
	{
	#ifdef HAVE_OPENCV_OBJDETECT
		checker->setChartsYCbCr(*chartsYCbCr);
	#else
		throw_no_objdetect();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::mcc::CCheckerDetector* cveCCheckerDetectorCreateWithNet(
	cv::dnn::Net* net,
	cv::Algorithm** algorithm,
	cv::Ptr<cv::mcc::CCheckerDetector>** sharedPtr)
{
	try
	{
	#if defined(HAVE_OPENCV_OBJDETECT) && defined(HAVE_OPENCV_DNN)
		cv::Ptr<cv::mcc::CCheckerDetector> ptr = cv::mcc::CCheckerDetector::create(*net);
		*sharedPtr = new cv::Ptr<cv::mcc::CCheckerDetector>(ptr);
		*algorithm = dynamic_cast<cv::Algorithm*>(ptr.get());
		return ptr.get();
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

int cveCCheckerDetectorGetColorCheckerCount(
	cv::mcc::CCheckerDetector* detector)
{
	try
	{
	#ifdef HAVE_OPENCV_OBJDETECT
		return (int) detector->getListColorChecker().size();
	#else
		throw_no_objdetect();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

cv::mcc::CChecker* cveCCheckerDetectorGetColorChecker(
	cv::mcc::CCheckerDetector* detector,
	int index,
	cv::Ptr<cv::mcc::CChecker>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_OBJDETECT
		std::vector< cv::Ptr<cv::mcc::CChecker> > checkers = detector->getListColorChecker();
		CV_Assert(index >= 0 && index < (int) checkers.size());
		*sharedPtr = new cv::Ptr<cv::mcc::CChecker>(checkers[index]);
		return checkers[index].get();
	#else
		throw_no_objdetect();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveCCheckerDetectorGetRefColors(
	cv::mcc::CCheckerDetector* detector,
	cv::_OutputArray* colors)
{
	try
	{
	#ifdef HAVE_OPENCV_OBJDETECT
		detector->getRefColors().copyTo(*colors);
	#else
		throw_no_objdetect();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveCCheckerDetectorGetDetectionParams(
	cv::mcc::CCheckerDetector* detector,
	cv::mcc::DetectorParametersMCC* parameters)
{
	try
	{
	#ifdef HAVE_OPENCV_OBJDETECT
		*parameters = detector->getDetectionParams();
	#else
		throw_no_objdetect();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveCCheckerDetectorSetDetectionParams(
	cv::mcc::CCheckerDetector* detector,
	cv::mcc::DetectorParametersMCC* parameters)
{
	try
	{
	#ifdef HAVE_OPENCV_OBJDETECT
		// OpenCV divides by the step without checking it.
		CV_Assert(parameters->adaptiveThreshWinSizeStep > 0);
		CV_Assert(parameters->adaptiveThreshWinSizeMax >= parameters->adaptiveThreshWinSizeMin);
		detector->setDetectionParams(*parameters);
	#else
		throw_no_objdetect();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

bool cveCCheckerDetectorGetUseDnnModel(
	cv::mcc::CCheckerDetector* detector)
{
	try
	{
	#if defined(HAVE_OPENCV_OBJDETECT) && defined(HAVE_OPENCV_DNN)
		return detector->getUseDnnModel();
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

void cveCCheckerDetectorSetUseDnnModel(
	cv::mcc::CCheckerDetector* detector,
	bool useDnn)
{
	try
	{
	#if defined(HAVE_OPENCV_OBJDETECT) && defined(HAVE_OPENCV_DNN)
		detector->setUseDnnModel(useDnn);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
