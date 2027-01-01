#include "stereo_c.h"

//StereoSGBM
cv::StereoSGBM* cveStereoSGBMCreate(
	int minDisparity, int numDisparities, int blockSize,
	int P1, int P2, int disp12MaxDiff,
	int preFilterCap, int uniquenessRatio,
	int speckleWindowSize, int speckleRange,
	int mode, cv::StereoMatcher** stereoMatcher,
	cv::Ptr<cv::StereoSGBM>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_STEREO
		cv::Ptr<cv::StereoSGBM> ptr = cv::StereoSGBM::create(minDisparity, numDisparities, blockSize, P1, P2, disp12MaxDiff, preFilterCap, uniquenessRatio, speckleWindowSize, speckleRange, mode);
		*sharedPtr = new cv::Ptr<cv::StereoSGBM>(ptr);
		cv::StereoSGBM* result = ptr.get();
		*stereoMatcher = dynamic_cast<cv::StereoMatcher*>(result);
		return result;
	#else
		throw_no_stereo();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveStereoSGBMRelease(cv::Ptr<cv::StereoSGBM>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_STEREO
		delete* sharedPtr;
		*sharedPtr = 0;
#else
		throw_no_stereo();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//StereoBM
cv::StereoBM* cveStereoBMCreate(int numberOfDisparities, int blockSize, cv::StereoMatcher** stereoMatcher, cv::Ptr<cv::StereoBM>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_STEREO
		cv::Ptr<cv::StereoBM> ptr = cv::StereoBM::create(numberOfDisparities, blockSize);
		*sharedPtr = new cv::Ptr<cv::StereoBM>(ptr);
		*stereoMatcher = dynamic_cast<cv::StereoMatcher*>(ptr.get());
		return ptr.get();
	#else
		throw_no_stereo();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveStereoBMRelease(cv::Ptr<cv::StereoBM>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_STEREO
		delete* sharedPtr;
		*sharedPtr = 0;
	#else
		throw_no_stereo();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//StereoMatcher
void cveStereoMatcherCompute(cv::StereoMatcher* disparitySolver, cv::_InputArray* left, cv::_InputArray* right, cv::_OutputArray* disparity)
{
	try
	{
	#ifdef HAVE_OPENCV_STEREO
		disparitySolver->compute(*left, *right, *disparity);
	#else
		throw_no_stereo();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveStereoMatcherRelease(cv::Ptr<cv::StereoMatcher>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_STEREO
		delete* sharedPtr;
		*sharedPtr = 0;
#else
		throw_no_stereo();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

bool cveStereoRectifyUncalibrated(cv::_InputArray* points1, cv::_InputArray* points2, cv::_InputArray* f, cv::Size* imgSize, cv::_OutputArray* h1, cv::_OutputArray* h2, double threshold)
{
	try
	{
	#ifdef HAVE_OPENCV_STEREO
		return cv::stereoRectifyUncalibrated(*points1, *points2, *f, *imgSize, *h1, *h2, threshold);
	#else
		throw_no_stereo();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

void cveStereoRectify(
	cv::_InputArray* cameraMatrix1, cv::_InputArray* distCoeffs1,
	cv::_InputArray* cameraMatrix2, cv::_InputArray* distCoeffs2,
	cv::Size* imageSize, cv::_InputArray* r, cv::_InputArray* t,
	cv::_OutputArray* r1, cv::_OutputArray* r2,
	cv::_OutputArray* p1, cv::_OutputArray* p2,
	cv::_OutputArray* q, int flags,
	double alpha, cv::Size* newImageSize,
	cv::Rect* validPixROI1, cv::Rect* validPixROI2)
{
	try
	{
	#ifdef HAVE_OPENCV_STEREO
		cv::Rect rect1, rect2;
		cv::stereoRectify(*cameraMatrix1, *distCoeffs1, *cameraMatrix2, *distCoeffs2, *imageSize, *r, *t, *r1, *r2,
			*p1, *p2, *q, flags, alpha, *newImageSize, &rect1, &rect2);
		*validPixROI1 = rect1;
		*validPixROI2 = rect2;
	#else
		throw_no_stereo();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveGetValidDisparityROI(cv::Rect* roi1, cv::Rect* roi2, int minDisparity, int numberOfDisparities, int blockSize, cv::Rect* result)
{
	try
	{
	#ifdef HAVE_OPENCV_STEREO
		*result = cv::getValidDisparityROI(*roi1, *roi2, minDisparity, numberOfDisparities, blockSize);
	#else
		throw_no_stereo();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveValidateDisparity(cv::_InputOutputArray* disparity, cv::_InputArray* cost, int minDisparity, int numberOfDisparities, int disp12MaxDiff)
{
	try
	{
	#ifdef HAVE_OPENCV_STEREO
		cv::validateDisparity(*disparity, *cost, minDisparity, numberOfDisparities, disp12MaxDiff);
	#else
		throw_no_stereo();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
