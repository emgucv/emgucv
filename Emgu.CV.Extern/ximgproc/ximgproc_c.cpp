//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#include "ximgproc_c.h"

#ifdef HAVE_OPENCV_XIMGPROC
namespace
{
	// Get the points of a contour, or its descriptors, as one column. OpenCV reads out of bounds for one row.
	cv::Mat contourColumn(const cv::_InputArray& contour)
	{
		const cv::Mat m = contour.getMat();
		CV_Assert(!m.empty() && m.dims <= 2 && m.channels() == 2 && (m.rows == 1 || m.cols == 1));
		return m.rows == 1 ? m.reshape(2, m.cols) : m;
	}

	// Get the matches whose start is in the image, and only the first one for each pixel. OpenCV checks neither.
	void filterMatches(const cv::_InputArray& fromPoints, const cv::_InputArray& toPoints, const cv::Size& size, float rounding,
		std::vector<cv::Point2f>& from, std::vector<cv::Point2f>& to)
	{
		const cv::Mat fromMat = fromPoints.getMat(), toMat = toPoints.getMat();
		const int count = fromMat.checkVector(2, CV_32F, false);
		CV_Assert(count > 0 && toMat.checkVector(2, CV_32F, false) == count);
		std::vector<cv::Point2f> allFrom, allTo;
		fromMat.reshape(2, fromMat.rows == 1 ? 1 : count).copyTo(allFrom);
		toMat.reshape(2, toMat.rows == 1 ? 1 : count).copyTo(allTo);

		cv::Mat used = cv::Mat::zeros(size, CV_8UC1);
		for (int i = 0; i < count; i++)
		{
			const cv::Point2f& p = allFrom[i];
			CV_Assert(p.x >= 0 && p.y >= 0 && p.x < size.width && p.y < size.height && "The start of a match is outside the image");
			CV_Assert(std::isfinite(allTo[i].x) && std::isfinite(allTo[i].y));
			uchar& flag = used.at<uchar>(
				std::min(static_cast<int>(p.y + rounding), size.height - 1),
				std::min(static_cast<int>(p.x + rounding), size.width - 1));
			if (flag)
				continue;
			flag = 1;
			from.push_back(p);
			to.push_back(allTo[i]);
		}
	}

	// OpenCV doesn't check if the image is large enough for the superpixels, and crashes or never returns if it isn't
	void checkSeedsSize(int width, int height, int superpixels, int levels)
	{
		CV_Assert(width > 0 && height > 0);
		const int count = std::max(superpixels, 10);
		const int rows = static_cast<int>(std::sqrt(static_cast<float>(count) * height / width));
		const int cols = static_cast<int>(static_cast<int64>(rows) * width / height);
		bool valid = rows > 0 && cols > 0;
		if (valid)
		{
			const float blockWidth = static_cast<float>(width) / cols;
			const float blockHeight = static_cast<float>(height) / rows;
			// The number of levels that OpenCV uses
			int shift = std::min(std::max(levels, 2), 30) - 1;
			while (shift > 0 && (blockWidth / (1 << shift) < 1.f || blockHeight / (1 << shift) < 1.f))
				shift--;
			valid = shift > 0
				&& ((width / cvCeil(blockWidth / (1 << shift))) >> shift) > 0
				&& ((height / cvCeil(blockHeight / (1 << shift))) >> shift) > 0;
		}
		CV_Assert(valid && "The image is too small for this number of superpixels");
	}

	void checkLscSize(const cv::Size& size, int regionSize)
	{
		CV_CheckGT(regionSize, 0, "The region size must be positive");
		CV_Assert(!size.empty());
		const int count = static_cast<int>(static_cast<double>(size.area()) / (static_cast<double>(regionSize) * regionSize));
		const int cols = static_cast<int>(std::sqrt(count * (static_cast<double>(size.width) / size.height)));
		CV_Assert(cols > 0 && cols <= size.width && count / cols > 0 && count / cols <= size.height && "The region size is too large for the image");
	}

	void checkSlicSize(const cv::Size& size, int algorithm, int regionSize)
	{
		const int minSize = std::min(size.width, size.height);
		CV_CheckGT(regionSize, algorithm == cv::ximgproc::MSLIC ? 1 : 0, "The region size is too small");
		CV_Assert(regionSize / 2 < minSize && regionSize <= 2 * static_cast<int64>(minSize) && "The region size is too large for the image");
		CV_Assert((algorithm != cv::ximgproc::MSLIC || static_cast<double>(regionSize) * regionSize <= size.area()) && "The region size is too large for the image");
	}

	cv::Mat checkCostMap(const cv::_InputArray& costMap)
	{
		const cv::Mat m = costMap.getMat();
		CV_Assert(m.empty() || (m.type() == CV_32FC1 && cv::checkRange(m, true, nullptr, 0, FLT_MAX)));
		return m;
	}

	cv::Mat toBgr(const cv::_InputArray& image)
	{
		cv::Mat result;
		if (image.channels() == 1)
			cv::cvtColor(image, result, cv::COLOR_GRAY2BGR);
		else
			result = image.getMat();
		return result;
	}

	// Get a run-length encoded image as one column. OpenCV doesn't check it, and writes out of bounds for a wrong one.
	cv::Mat checkRuns(const cv::_InputArray& rlImage)
	{
		cv::Mat m = rlImage.getMat();
		const int count = m.checkVector(3, CV_32S, false);
		CV_Check(count, count > 0, "This is not a run-length encoded image");
		if (!m.isContinuous())
			m = m.clone();
		m = m.reshape(3, count);
		const int limit = 1 << 24;
		const cv::Point3i* runs = m.ptr<cv::Point3i>();
		CV_Assert(runs[0].x >= 0 && runs[0].y >= 0 && runs[0].x <= limit && runs[0].y <= limit);
		for (int i = 1; i < count; i++)
		{
			const cv::Point3i& run = runs[i];
			CV_Assert(run.x >= -limit && run.x <= run.y && run.y <= limit && std::abs(run.z) <= limit);
			CV_Assert((i == 1 || runs[i - 1].z < run.z || (runs[i - 1].z == run.z && runs[i - 1].y < run.x)) && "The runs must be sorted and must not overlap");
		}
		return m;
	}

	cv::Mat checkKernelRuns(const cv::_InputArray& rlKernel)
	{
		const cv::Mat m = checkRuns(rlKernel);
		CV_Assert(m.rows > 1 && cv::ximgproc::rl::isRLMorphologyPossible(m) && "The structuring element must have exactly one run in each of its rows");
		return m;
	}

	// The color and texture strategies reuse their histograms if the number of the image is the same as in the last
	// call. The numbers start again for each call of process, so the histograms could be the ones of another image.
	class UncachedStrategy CV_FINAL : public cv::ximgproc::segmentation::SelectiveSearchSegmentationStrategy
	{
	public:
		explicit UncachedStrategy(const cv::Ptr<cv::ximgproc::segmentation::SelectiveSearchSegmentationStrategy>& strategy) : _strategy(strategy) {}
		void setImage(cv::InputArray img, cv::InputArray regions, cv::InputArray sizes, int) CV_OVERRIDE { _strategy->setImage(img, regions, sizes, -1); }
		float get(int r1, int r2) CV_OVERRIDE { return _strategy->get(r1, r2); }
		void merge(int r1, int r2) CV_OVERRIDE { _strategy->merge(r1, r2); }
	private:
		cv::Ptr<cv::ximgproc::segmentation::SelectiveSearchSegmentationStrategy> _strategy;
	};

	cv::ximgproc::segmentation::SelectiveSearchSegmentationStrategyMultiple* toMultiple(cv::ximgproc::segmentation::SelectiveSearchSegmentationStrategy* strategy)
	{
		cv::ximgproc::segmentation::SelectiveSearchSegmentationStrategyMultiple* multiple =
			dynamic_cast<cv::ximgproc::segmentation::SelectiveSearchSegmentationStrategyMultiple*>(strategy);
		CV_Assert(multiple);
		return multiple;
	}
}
#endif

void cveDtFilter(cv::_InputArray* guide, cv::_InputArray* src, cv::_OutputArray* dst, double sigmaSpatial, double sigmaColor, int mode, int numIters)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::dtFilter(*guide, *src, *dst, sigmaSpatial, sigmaColor, mode, numIters);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveGuidedFilter(cv::_InputArray* guide, cv::_InputArray* src, cv::_OutputArray* dst, int radius, double eps, int dDepth, double scale)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::guidedFilter(*guide, *src, *dst, radius, eps, dDepth, scale);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveAmFilter(cv::_InputArray* joint, cv::_InputArray* src, cv::_OutputArray* dst, double sigmaS, double sigmaR, bool adjustOutliers)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::amFilter(*joint, *src, *dst, sigmaS, sigmaR, adjustOutliers);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveJointBilateralFilter(cv::_InputArray* joint, cv::_InputArray* src, cv::_OutputArray* dst, int d, double sigmaColor, double sigmaSpace, int borderType)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::jointBilateralFilter(*joint, *src, *dst, d, sigmaColor, sigmaSpace, borderType);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveBilateralTextureFilter(cv::_InputArray* src, cv::_OutputArray* dst, int fr, int numIter, double sigmaAlpha, double sigmaAvg)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::bilateralTextureFilter(*src, *dst, fr, numIter, sigmaAlpha, sigmaAvg);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveRollingGuidanceFilter(cv::_InputArray* src, cv::_OutputArray* dst, int d, double sigmaColor, double sigmaSpace, int numOfIter, int borderType)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::rollingGuidanceFilter(*src, *dst, d, sigmaColor, sigmaSpace, numOfIter, borderType);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveFastGlobalSmootherFilter(cv::_InputArray* guide, cv::_InputArray* src, cv::_OutputArray* dst, double lambda, double sigmaColor, double lambdaAttenuation, int numIter)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::fastGlobalSmootherFilter(*guide, *src, *dst, lambda, sigmaColor, lambdaAttenuation, numIter);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveL0Smooth(cv::_InputArray* src, cv::_OutputArray* dst, double lambda, double kappa)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::l0Smooth(*src, *dst, lambda, kappa);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveNiBlackThreshold(cv::_InputArray* src, cv::_OutputArray* dst, double maxValue, int type, int blockSize, double k, int binarizationMethod, double r)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::niBlackThreshold(*src, *dst, maxValue, type, blockSize, k, binarizationMethod, r);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveCovarianceEstimation(cv::_InputArray* src, cv::_OutputArray* dst, int windowRows, int windowCols)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::covarianceEstimation(*src, *dst, windowRows, windowCols);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::ximgproc::DTFilter* cveDTFilterCreate(cv::_InputArray* guide, double sigmaSpatial, double sigmaColor, int mode, int numIters, cv::Ptr<cv::ximgproc::DTFilter>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::Ptr<cv::ximgproc::DTFilter> ptr = cv::ximgproc::createDTFilter(*guide, sigmaSpatial, sigmaColor, mode, numIters);
		*sharedPtr = new cv::Ptr<cv::ximgproc::DTFilter>(ptr);
		return ptr.get();
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveDTFilterFilter(cv::ximgproc::DTFilter* filter, cv::_InputArray* src, cv::_OutputArray* dst, int dDepth)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		filter->filter(*src, *dst, dDepth);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveDTFilterRelease(cv::ximgproc::DTFilter** filter, cv::Ptr<cv::ximgproc::DTFilter>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		delete *sharedPtr;
		*filter = 0;
		*sharedPtr = 0;
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::ximgproc::RFFeatureGetter* cveRFFeatureGetterCreate(cv::Ptr<cv::ximgproc::RFFeatureGetter>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::Ptr<cv::ximgproc::RFFeatureGetter> ptr = cv::ximgproc::createRFFeatureGetter();
		*sharedPtr = new cv::Ptr<cv::ximgproc::RFFeatureGetter>(ptr);
		return ptr.get();
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveRFFeatureGetterRelease(cv::ximgproc::RFFeatureGetter** getter, cv::Ptr<cv::ximgproc::RFFeatureGetter>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		delete *sharedPtr;
		*getter = 0;
		*sharedPtr = 0;
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}


cv::ximgproc::StructuredEdgeDetection* cveStructuredEdgeDetectionCreate(cv::String* model, cv::ximgproc::RFFeatureGetter* howToGetFeatures, cv::Ptr<cv::ximgproc::StructuredEdgeDetection>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::Ptr<cv::ximgproc::RFFeatureGetter> getterPtr(howToGetFeatures, [](cv::ximgproc::RFFeatureGetter*){});
		cv::Ptr<cv::ximgproc::StructuredEdgeDetection> ptr = cv::ximgproc::createStructuredEdgeDetection(*model, getterPtr);
		*sharedPtr = new cv::Ptr<cv::ximgproc::StructuredEdgeDetection>(ptr);
		return ptr.get();
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveStructuredEdgeDetectionDetectEdges(cv::ximgproc::StructuredEdgeDetection* detection, cv::_InputArray* src, cv::_OutputArray* dst)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		detection->detectEdges(*src, *dst);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveStructuredEdgeDetectionComputeOrientation(cv::ximgproc::StructuredEdgeDetection* detection, cv::_InputArray* src, cv::_OutputArray* dst)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		detection->computeOrientation(*src, *dst);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveStructuredEdgeDetectionEdgesNms(cv::ximgproc::StructuredEdgeDetection* detection, cv::_InputArray* edgeImage, cv::_InputArray* orientationImage, cv::_OutputArray* dst, int r, int s, float m, bool isParallel)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		detection->edgesNms(*edgeImage, *orientationImage, *dst, r, s, m, isParallel);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveStructuredEdgeDetectionRelease(cv::ximgproc::StructuredEdgeDetection** detection, cv::Ptr<cv::ximgproc::StructuredEdgeDetection>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		delete *sharedPtr;
		*detection = 0;
		*sharedPtr = 0;
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::ximgproc::SuperpixelSEEDS* cveSuperpixelSEEDSCreate(
	int imageWidth, int imageHeight, int imageChannels,
	int numSuperpixels, int numLevels, int prior,
	int histogramBins, bool doubleStep,
	cv::Ptr<cv::ximgproc::SuperpixelSEEDS>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		checkSeedsSize(imageWidth, imageHeight, numSuperpixels, numLevels);
		CV_Assert(imageChannels > 0 && histogramBins > 0);
		cv::Ptr<cv::ximgproc::SuperpixelSEEDS> ptr = cv::ximgproc::createSuperpixelSEEDS(imageWidth, imageHeight, imageChannels, numSuperpixels, numLevels, prior, histogramBins, doubleStep);
		*sharedPtr = new cv::Ptr<cv::ximgproc::SuperpixelSEEDS>(ptr);
		return ptr.get();
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
int cveSuperpixelSEEDSGetNumberOfSuperpixels(cv::ximgproc::SuperpixelSEEDS* seeds)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		return seeds->getNumberOfSuperpixels();
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveSuperpixelSEEDSGetLabels(cv::ximgproc::SuperpixelSEEDS* seeds, cv::_OutputArray* labelsOut)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		seeds->getLabels(*labelsOut);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveSuperpixelSEEDSGetLabelContourMask(cv::ximgproc::SuperpixelSEEDS* seeds, cv::_OutputArray* image, bool thickLine)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		seeds->getLabelContourMask(*image, thickLine);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveSuperpixelSEEDSIterate(cv::ximgproc::SuperpixelSEEDS* seeds, cv::_InputArray* img, int numIterations)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		seeds->iterate(*img, numIterations);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveSuperpixelSEEDSRelease(cv::ximgproc::SuperpixelSEEDS** seeds, cv::Ptr<cv::ximgproc::SuperpixelSEEDS>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		delete *sharedPtr;
		*seeds = 0;
		*sharedPtr = 0;
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}


cv::ximgproc::SuperpixelLSC* cveSuperpixelLSCCreate(cv::_InputArray* image, int regionSize, float ratio, cv::Ptr<cv::ximgproc::SuperpixelLSC>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		checkLscSize(image->size(), regionSize);
		cv::Ptr<cv::ximgproc::SuperpixelLSC> ptr = cv::ximgproc::createSuperpixelLSC(*image, regionSize, ratio);
		*sharedPtr = new cv::Ptr < cv::ximgproc::SuperpixelLSC>(ptr);
		return ptr.get();
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
int cveSuperpixelLSCGetNumberOfSuperpixels(cv::ximgproc::SuperpixelLSC* lsc)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		return lsc->getNumberOfSuperpixels();
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveSuperpixelLSCIterate(cv::ximgproc::SuperpixelLSC* lsc, int numIterations)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		lsc->iterate(numIterations);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveSuperpixelLSCGetLabels(cv::ximgproc::SuperpixelLSC* lsc, cv::_OutputArray* labelsOut)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		lsc->getLabels(*labelsOut);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveSuperpixelLSCGetLabelContourMask(cv::ximgproc::SuperpixelLSC* lsc, cv::_OutputArray* image, bool thickLine)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		lsc->getLabelContourMask(*image, thickLine);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveSuperpixelLSCEnforceLabelConnectivity(cv::ximgproc::SuperpixelLSC* lsc, int minElementSize)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		lsc->enforceLabelConnectivity(minElementSize);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveSuperpixelLSCRelease(cv::ximgproc::SuperpixelLSC** lsc, cv::Ptr<cv::ximgproc::SuperpixelLSC>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		delete *sharedPtr;
		*lsc = 0;
		*sharedPtr = 0;
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}


cv::ximgproc::SuperpixelSLIC* cveSuperpixelSLICCreate(cv::_InputArray* image, int algorithm, int regionSize, float ruler, cv::Ptr<cv::ximgproc::SuperpixelSLIC>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		checkSlicSize(image->size(), algorithm, regionSize);
		cv::Ptr<cv::ximgproc::SuperpixelSLIC> ptr = cv::ximgproc::createSuperpixelSLIC(*image, algorithm, regionSize, ruler);
		*sharedPtr = new cv::Ptr<cv::ximgproc::SuperpixelSLIC>(ptr);
		return ptr.get();
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
int cveSuperpixelSLICGetNumberOfSuperpixels(cv::ximgproc::SuperpixelSLIC* slic)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		return slic->getNumberOfSuperpixels();
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveSuperpixelSLICIterate(cv::ximgproc::SuperpixelSLIC* slic, int numIterations)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		slic->iterate(numIterations);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveSuperpixelSLICGetLabels(cv::ximgproc::SuperpixelSLIC* slic, cv::_OutputArray* labelsOut)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		slic->getLabels(*labelsOut);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveSuperpixelSLICGetLabelContourMask(cv::ximgproc::SuperpixelSLIC* slic, cv::_OutputArray* image, bool thickLine)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		slic->getLabelContourMask(*image, thickLine);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveSuperpixelSLICEnforceLabelConnectivity(cv::ximgproc::SuperpixelSLIC* slic, int minElementSize)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		slic->enforceLabelConnectivity(minElementSize);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveSuperpixelSLICRelease(cv::ximgproc::SuperpixelSLIC** slic, cv::Ptr<cv::ximgproc::SuperpixelSLIC>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		delete *sharedPtr;
		*slic = 0;
		*sharedPtr = 0;
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}


cv::ximgproc::segmentation::GraphSegmentation* cveGraphSegmentationCreate(double sigma, float k, int minSize, cv::Ptr<cv::ximgproc::segmentation::GraphSegmentation>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::Ptr<cv::ximgproc::segmentation::GraphSegmentation> ptr = cv::ximgproc::segmentation::createGraphSegmentation(sigma, k, minSize);
		*sharedPtr = new cv::Ptr<cv::ximgproc::segmentation::GraphSegmentation>(ptr);
		return ptr.get();
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveGraphSegmentationProcessImage(cv::ximgproc::segmentation::GraphSegmentation* segmentation, cv::_InputArray* src, cv::_OutputArray* dst)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		segmentation->processImage(*src, *dst);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveGraphSegmentationRelease(cv::ximgproc::segmentation::GraphSegmentation** segmentation, cv::Ptr<cv::ximgproc::segmentation::GraphSegmentation>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		delete *sharedPtr;
		*segmentation = 0;
		*sharedPtr = 0;
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveWeightedMedianFilter(cv::_InputArray* joint, cv::_InputArray* src, cv::_OutputArray* dst, int r, double sigma, cv::ximgproc::WMFWeightType weightType, cv::Mat* mask)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::weightedMedianFilter(*joint, *src, *dst, r, sigma, weightType, mask ? *mask : cv::Mat());
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}


cv::ximgproc::segmentation::SelectiveSearchSegmentation* cveSelectiveSearchSegmentationCreate(cv::Ptr<cv::ximgproc::segmentation::SelectiveSearchSegmentation>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::Ptr<cv::ximgproc::segmentation::SelectiveSearchSegmentation> ptr = cv::ximgproc::segmentation::createSelectiveSearchSegmentation();
		*sharedPtr = new cv::Ptr<cv::ximgproc::segmentation::SelectiveSearchSegmentation>(ptr);
		return ptr.get();
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveSelectiveSearchSegmentationSetBaseImage(cv::ximgproc::segmentation::SelectiveSearchSegmentation* segmentation, cv::_InputArray* image)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		segmentation->setBaseImage(image->getMat().clone()); // OpenCV keeps the image
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveSelectiveSearchSegmentationSwitchToSingleStrategy(cv::ximgproc::segmentation::SelectiveSearchSegmentation* segmentation, int k, float sigma)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		segmentation->switchToSingleStrategy(k, sigma);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveSelectiveSearchSegmentationSwitchToSelectiveSearchFast(cv::ximgproc::segmentation::SelectiveSearchSegmentation* segmentation, int baseK, int incK, float sigma)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		segmentation->switchToSelectiveSearchFast(baseK, incK, sigma);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveSelectiveSearchSegmentationSwitchToSelectiveSearchQuality(cv::ximgproc::segmentation::SelectiveSearchSegmentation* segmentation, int baseK, int incK, float sigma)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		segmentation->switchToSelectiveSearchQuality(baseK, incK, sigma);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveSelectiveSearchSegmentationAddImage(cv::ximgproc::segmentation::SelectiveSearchSegmentation* segmentation, cv::_InputArray* img)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		segmentation->addImage(img->getMat().clone()); // OpenCV keeps the image
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveSelectiveSearchSegmentationProcess(cv::ximgproc::segmentation::SelectiveSearchSegmentation* segmentation, std::vector<cv::Rect>* rects)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		segmentation->process(*rects);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveSelectiveSearchSegmentationRelease(cv::ximgproc::segmentation::SelectiveSearchSegmentation** segmentation, cv::Ptr<cv::ximgproc::segmentation::SelectiveSearchSegmentation>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		delete *sharedPtr;
		*segmentation = 0;
		*sharedPtr = 0;
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveGradientPaillouY(cv::_InputArray* op, cv::_OutputArray* dst, double alpha, double omega)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::GradientPaillouY(*op, *dst, alpha, omega);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveGradientPaillouX(cv::_InputArray* op, cv::_OutputArray* dst, double alpha, double omega)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::GradientPaillouX(*op, *dst, alpha, omega);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveGradientDericheY(cv::_InputArray* op, cv::_OutputArray* dst, double alphaDerive, double alphaMean)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::GradientDericheY(*op, *dst, alphaDerive, alphaMean);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveGradientDericheX(cv::_InputArray* op, cv::_OutputArray* dst, double alphaDerive, double alphaMean)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::GradientDericheX(*op, *dst, alphaDerive, alphaMean);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}


void cveThinning(cv::_InputArray* src, cv::_OutputArray* dst, int thinningType)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::thinning(*src, *dst, thinningType);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveAnisotropicDiffusion(cv::_InputArray* src, cv::_OutputArray* dst, float alpha, float K, int niters)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::anisotropicDiffusion(*src, *dst, alpha, K, niters);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}


cv::ximgproc::FastLineDetector* cveFastLineDetectorCreate(
	int length_threshold,
	float distance_threshold,
	double canny_th1,
	double canny_th2,
	int canny_aperture_size,
	bool do_merge,
	cv::Ptr<cv::ximgproc::FastLineDetector>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::Ptr<cv::ximgproc::FastLineDetector> ptr =
			cv::ximgproc::createFastLineDetector(
				length_threshold,
				distance_threshold,
				canny_th1,
				canny_th2,
				canny_aperture_size,
				do_merge);
		*sharedPtr = new cv::Ptr<cv::ximgproc::FastLineDetector>(ptr);
		return ptr.get();
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveFastLineDetectorDetect(cv::ximgproc::FastLineDetector* fld, cv::_InputArray* image, cv::_OutputArray* lines)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		fld->detect(*image, *lines);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveFastLineDetectorDrawSegments(cv::ximgproc::FastLineDetector* fld, cv::_InputOutputArray* image, cv::_InputArray* lines, bool draw_arrow)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		fld->drawSegments(*image, *lines, draw_arrow);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveFastLineDetectorRelease(cv::Ptr<cv::ximgproc::FastLineDetector>** fld)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		delete *fld;
		*fld = 0;
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveBrightEdges(cv::Mat* original, cv::Mat* edgeview, int contrast, int shortrange, int longrange)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::BrightEdges(*original, *edgeview, contrast, shortrange, longrange);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::ximgproc::DisparityWLSFilter* cveCreateDisparityWLSFilter(cv::StereoMatcher* matcherLeft, cv::ximgproc::DisparityFilter** disparityFilter, cv::Algorithm** algorithm, cv::Ptr<cv::ximgproc::DisparityWLSFilter>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::Ptr<cv::StereoMatcher> sm = cv::Ptr<cv::StereoMatcher>(matcherLeft, [](cv::StereoMatcher*) {});
		cv::Ptr<cv::ximgproc::DisparityWLSFilter> filter = cv::ximgproc::createDisparityWLSFilter(sm);
		*sharedPtr = new cv::Ptr<cv::ximgproc::DisparityWLSFilter>(filter);
		*disparityFilter = (*sharedPtr)->dynamicCast<cv::ximgproc::DisparityFilter>();
		*algorithm = (*sharedPtr)->dynamicCast<cv::Algorithm>();
		return (*sharedPtr)->get();
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
cv::StereoMatcher* cveCreateRightMatcher(cv::StereoMatcher* matcherLeft, cv::Ptr<cv::StereoMatcher>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::Ptr<cv::StereoMatcher> ml = cv::Ptr<cv::StereoMatcher>(matcherLeft, [](cv::StereoMatcher*) {});
		cv::Ptr<cv::StereoMatcher> sm = cv::ximgproc::createRightMatcher(ml);
		*sharedPtr = new cv::Ptr<cv::StereoMatcher>(sm);
		return (*sharedPtr)->get();
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
cv::ximgproc::DisparityWLSFilter* cveCreateDisparityWLSFilterGeneric(bool use_confidence, cv::ximgproc::DisparityFilter** disparityFilter, cv::Algorithm** algorithm, cv::Ptr<cv::ximgproc::DisparityWLSFilter>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::Ptr<cv::ximgproc::DisparityWLSFilter> filter = cv::ximgproc::createDisparityWLSFilterGeneric(use_confidence);
		*sharedPtr = new cv::Ptr<cv::ximgproc::DisparityWLSFilter>(filter);
		*disparityFilter = (*sharedPtr)->dynamicCast<cv::ximgproc::DisparityFilter>();
		*algorithm = (*sharedPtr)->dynamicCast<cv::Algorithm>();
		return (*sharedPtr)->get();
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveDisparityWLSFilterRelease(cv::Ptr<cv::ximgproc::DisparityWLSFilter>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		delete *sharedPtr;
		*sharedPtr = 0;
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDisparityFilterFilter(
	cv::ximgproc::DisparityFilter* disparityFilter,
	cv::_InputArray* disparity_map_left, cv::_InputArray* left_view, cv::_OutputArray* filtered_disparity_map,
	cv::_InputArray* disparity_map_right, cv::Rect* ROI, cv::_InputArray* right_view)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		disparityFilter->filter(
			*disparity_map_left, 
			*left_view, 
			*filtered_disparity_map, 
			(disparity_map_right && (!disparity_map_right->empty())) ? *disparity_map_right : cv::Mat(),
			*ROI, 
			(right_view && (!right_view->empty()) ? *right_view : cv::Mat()));
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::ximgproc::RidgeDetectionFilter* cveRidgeDetectionFilterCreate(
	int ddepth,
	int dx,
	int dy,
	int ksize,
	int outDtype,
	double scale,
	double delta,
	int borderType,
	cv::Algorithm** algorithm,
	cv::Ptr<cv::ximgproc::RidgeDetectionFilter>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::Ptr<cv::ximgproc::RidgeDetectionFilter> filter = cv::ximgproc::RidgeDetectionFilter::create(
			ddepth,
			dx,
			dy,
			ksize,
			outDtype,
			scale,
			delta,
			borderType);
		*sharedPtr = new cv::Ptr<cv::ximgproc::RidgeDetectionFilter>(filter);
		*algorithm = (*sharedPtr)->dynamicCast<cv::Algorithm>();
		return (*sharedPtr)->get();
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveRidgeDetectionFilterRelease(cv::Ptr<cv::ximgproc::RidgeDetectionFilter>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		delete *sharedPtr;
		*sharedPtr = 0;
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveRidgeDetectionFilterGetRidgeFilteredImage(cv::ximgproc::RidgeDetectionFilter* ridgeDetection, cv::_InputArray* img, cv::_OutputArray* out)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		ridgeDetection->getRidgeFilteredImage(*img, *out);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::ximgproc::EdgeBoxes* cveEdgeBoxesCreate(
	float alpha,
	float beta,
	float eta,
	float minScore,
	int   maxBoxes,
	float edgeMinMag,
	float edgeMergeThr,
	float clusterMinMag,
	float maxAspectRatio,
	float minBoxArea,
	float gamma,
	float kappa,
	cv::Algorithm** algorithm,
	cv::Ptr<cv::ximgproc::EdgeBoxes>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::Ptr<cv::ximgproc::EdgeBoxes> ptr = cv::ximgproc::createEdgeBoxes(
			alpha, beta, eta, minScore, maxBoxes, edgeMinMag, edgeMergeThr, clusterMinMag, maxAspectRatio, minBoxArea, gamma, kappa);
		*sharedPtr = new cv::Ptr<cv::ximgproc::EdgeBoxes>(ptr);
		*algorithm = (*sharedPtr)->dynamicCast<cv::Algorithm>();
		return (*sharedPtr)->get();
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveEdgeBoxesGetBoundingBoxes(cv::ximgproc::EdgeBoxes* edgeBoxes, cv::_InputArray* edgeMap, cv::_InputArray* orientationMap, std::vector<cv::Rect>* boxes, cv::_OutputArray* scores)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		CV_Assert(edgeMap->channels() == 1 && orientationMap->channels() == 1 && !edgeMap->empty() && edgeMap->sameSize(*orientationMap));
		CV_Assert(edgeMap->cols() + edgeMap->rows() < 20000);
		CV_Assert(edgeBoxes->getAlpha() > 0 && edgeBoxes->getAlpha() < 1 && edgeBoxes->getMaxAspectRatio() >= 1 && edgeBoxes->getMinBoxArea() >= 1);
		edgeBoxes->getBoundingBoxes(*edgeMap, *orientationMap, *boxes, scores ? *scores : static_cast<cv::OutputArray>(cv::noArray()));
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveEdgeBoxesRelease(cv::Ptr<cv::ximgproc::EdgeBoxes>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		delete *sharedPtr;
		*sharedPtr = 0;
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::ximgproc::EdgeDrawing* cveEdgeDrawingCreate(
	cv::Algorithm** algorithm,
	cv::Ptr<cv::ximgproc::EdgeDrawing>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::Ptr<cv::ximgproc::EdgeDrawing> ptr = cv::ximgproc::createEdgeDrawing();
		*sharedPtr = new cv::Ptr<cv::ximgproc::EdgeDrawing>(ptr);
		*algorithm = (*sharedPtr)->dynamicCast<cv::Algorithm>();
		return (*sharedPtr)->get();
	#else
		throw_no_ximgproc();
	#endif	
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveEdgeDrawingDetectEdges(cv::ximgproc::EdgeDrawing* edgeDrawing, cv::_InputArray* src)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		// OpenCV keeps using the pixels in detectLines and detectEllipses, and needs them without gaps between the rows
		edgeDrawing->detectEdges(src->getMat().clone());
	#else
		throw_no_ximgproc();
	#endif		
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveEdgeDrawingGetEdgeImage(cv::ximgproc::EdgeDrawing* edgeDrawing, cv::_OutputArray* dst)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		edgeDrawing->getEdgeImage(*dst);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveEdgeDrawingGetGradientImage(cv::ximgproc::EdgeDrawing* edgeDrawing, cv::_OutputArray* dst)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		edgeDrawing->getGradientImage(*dst);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveEdgeDrawingDetectLines(cv::ximgproc::EdgeDrawing* edgeDrawing, cv::_OutputArray* lines)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		edgeDrawing->detectLines(*lines);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveEdgeDrawingDetectEllipses(cv::ximgproc::EdgeDrawing* edgeDrawing, cv::_OutputArray* ellipses)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		edgeDrawing->detectEllipses(*ellipses);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveEdgeDrawingRelease(cv::Ptr<cv::ximgproc::EdgeDrawing>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		delete* sharedPtr;
		*sharedPtr = 0;
	#else
		throw_no_ximgproc();
	#endif	
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::ximgproc::ScanSegment* cveScanSegmentCreate(
	int imageWidth,
	int imageHeight,
	int numSuperpixels,
	int slices,
	bool mergeSmall,
	cv::Algorithm** algorithm,
	cv::Ptr< cv::ximgproc::ScanSegment >** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::Ptr<cv::ximgproc::ScanSegment> ptr = cv::ximgproc::createScanSegment(imageWidth, imageHeight, numSuperpixels, slices, mergeSmall);
		*sharedPtr = new cv::Ptr<cv::ximgproc::ScanSegment>(ptr);
		*algorithm = (*sharedPtr)->dynamicCast<cv::Algorithm>();
		return (*sharedPtr)->get();
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveScanSegmentIterate(cv::ximgproc::ScanSegment* scanSegment, cv::_InputArray* img)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		scanSegment->iterate(*img);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveScanSegmentGetLabels(cv::ximgproc::ScanSegment* scanSegment, cv::_OutputArray* labelsOut)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		scanSegment->getLabels(*labelsOut);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveScanSegmentGetLabelContourMask(cv::ximgproc::ScanSegment* scanSegment, cv::_OutputArray* image, bool thickLine)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		scanSegment->getLabelContourMask(*image, thickLine);
	#else
		throw_no_ximgproc();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveScanSegmentRelease(cv::Ptr<cv::ximgproc::ScanSegment>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		delete* sharedPtr;
		*sharedPtr = 0;
	#else
		throw_no_ximgproc();
	#endif	
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveRadonTransform(
	cv::_InputArray* src,
	cv::_OutputArray* dst,
	double theta,
	double startAngle,
	double endAngle,
	bool crop,
	bool norm)
{
	try
	{
	#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::RadonTransform(*src, *dst, theta, startAngle, endAngle, crop, norm);
	#else
		throw_no_ximgproc();
	#endif	
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveFindEllipses(cv::_InputArray* image, cv::_OutputArray* ellipses, float scoreThreshold, float reliabilityThreshold, float centerDistanceThreshold)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::findEllipses(*image, *ellipses, scoreThreshold, reliabilityThreshold, centerDistanceThreshold);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveFastHoughTransform(cv::_InputArray* src, cv::_OutputArray* dst, int dstMatDepth, int angleRange, int op, int makeSkew)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::FastHoughTransform(*src, *dst, dstMatDepth, angleRange, op, makeSkew);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveHoughPoint2Line(cv::Point* houghPoint, cv::Size* srcSize, int angleRange, int makeSkew, int rules, cv::Point* p1, cv::Point* p2)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		CV_Assert(srcSize->width > 0 && srcSize->height > 0 && houghPoint->x >= 0);
		// OpenCV only uses the size of the image, so there is no need to allocate one
		uchar unused = 0;
		const cv::Mat srcInfo(1, 1, CV_8UC1, &unused);
		cv::Mat header = srcInfo;
		header.rows = srcSize->height;
		header.cols = srcSize->width;
		const cv::Vec4i line = cv::ximgproc::HoughPoint2Line(*houghPoint, header, angleRange, makeSkew, rules);
		*p1 = cv::Point(line[0], line[1]);
		*p2 = cv::Point(line[2], line[3]);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveContourSampling(cv::_InputArray* src, cv::_OutputArray* dst, int nbElt)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::contourSampling(contourColumn(*src), *dst, nbElt);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveFourierDescriptor(cv::_InputArray* src, cv::_OutputArray* dst, int nbElt, int nbFD)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		// For an odd number, OpenCV leaves half of the result uninitialized
		CV_Check(nbFD, nbFD == -1 || nbFD % 2 == 0, "The number of descriptors must be even");
		cv::ximgproc::fourierDescriptor(contourColumn(*src), *dst, nbElt, nbFD);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTransformFD(cv::_InputArray* src, cv::_InputArray* t, cv::_OutputArray* dst, bool fdContour)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		// OpenCV changes the descriptors in place, so pass a copy
		cv::ximgproc::transformFD(contourColumn(*src).clone(), t->getMat(), *dst, fdContour);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::ximgproc::ContourFitting* cveContourFittingCreate(int ctr, int fd, cv::Ptr<cv::ximgproc::ContourFitting>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		cv::Ptr<cv::ximgproc::ContourFitting> p = cv::ximgproc::createContourFitting(ctr, fd);
		*sharedPtr = new cv::Ptr<cv::ximgproc::ContourFitting>(p);
		return p.get();
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

double cveContourFittingEstimateTransformation(cv::ximgproc::ContourFitting* contourFitting, cv::_InputArray* src, cv::_InputArray* dst, cv::_OutputArray* alphaPhiST, bool fdContour)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		CV_CheckGE(contourFitting->getFDSize(), 1, "The number of descriptors must be positive");
		CV_CheckLE(contourFitting->getFDSize(), contourFitting->getCtrSize() / 2 - 1, "The number of descriptors is too large for the number of contour points");
		const cv::Mat srcMat = contourColumn(*src);
		const cv::Mat dstMat = contourColumn(*dst);
		if (fdContour)
		{
			CV_CheckEQ(srcMat.rows, contourFitting->getCtrSize(), "The number of descriptors must be equal to CtrSize");
			CV_CheckEQ(dstMat.rows, contourFitting->getCtrSize(), "The number of descriptors must be equal to CtrSize");
		}
		double dist = 0;
		contourFitting->estimateTransformation(srcMat, dstMat, *alphaPhiST, dist, fdContour);
		return dist;
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveContourFittingRelease(cv::Ptr<cv::ximgproc::ContourFitting>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		delete *sharedPtr;
		*sharedPtr = nullptr;
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveCreateQuaternionImage(cv::_InputArray* img, cv::_OutputArray* qimg)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::createQuaternionImage(*img, *qimg);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveQconj(cv::_InputArray* qimg, cv::_OutputArray* qcimg)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::qconj(*qimg, *qcimg);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveQunitary(cv::_InputArray* qimg, cv::_OutputArray* qnimg)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::qunitary(*qimg, *qnimg);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveQmultiply(cv::_InputArray* src1, cv::_InputArray* src2, cv::_OutputArray* dst)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::qmultiply(*src1, *src2, *dst);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveQdft(cv::_InputArray* img, cv::_OutputArray* qimg, int flags, bool sideLeft)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::qdft(*img, *qimg, flags, sideLeft);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveColorMatchTemplate(cv::_InputArray* img, cv::_InputArray* templ, cv::_OutputArray* result)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::colorMatchTemplate(*img, *templ, *result);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveXimgprocEdgePreservingFilter(cv::_InputArray* src, cv::_OutputArray* dst, int d, double threshold)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::edgePreservingFilter(*src, *dst, d, threshold);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cvePeiLinNormalization(cv::_InputArray* image, cv::_OutputArray* t)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		cv::Mat(cv::ximgproc::PeiLinNormalization(*image)).copyTo(*t);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveFastBilateralSolverFilter(cv::_InputArray* guide, cv::_InputArray* src, cv::_InputArray* confidence, cv::_OutputArray* dst, double sigmaSpatial, double sigmaLuma, double sigmaChroma, double lambda, int numIter, double maxTol)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		CV_Assert(sigmaSpatial > 0 && sigmaLuma > 0 && sigmaChroma > 0);
		cv::ximgproc::fastBilateralSolverFilter(*guide, *src, *confidence, *dst, sigmaSpatial, sigmaLuma, sigmaChroma, lambda, numIter, maxTol);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::ximgproc::FastBilateralSolverFilter* cveFastBilateralSolverFilterCreate(cv::_InputArray* guide, double sigmaSpatial, double sigmaLuma, double sigmaChroma, double lambda, int numIter, double maxTol, cv::Ptr<cv::ximgproc::FastBilateralSolverFilter>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		cv::Ptr<cv::ximgproc::FastBilateralSolverFilter> p = cv::ximgproc::createFastBilateralSolverFilter(*guide, sigmaSpatial, sigmaLuma, sigmaChroma, lambda, numIter, maxTol);
		*sharedPtr = new cv::Ptr<cv::ximgproc::FastBilateralSolverFilter>(p);
		return p.get();
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveFastBilateralSolverFilterFilter(cv::ximgproc::FastBilateralSolverFilter* filter, cv::_InputArray* src, cv::_InputArray* confidence, cv::_OutputArray* dst)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		filter->filter(*src, *confidence, *dst);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveFastBilateralSolverFilterRelease(cv::Ptr<cv::ximgproc::FastBilateralSolverFilter>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		delete *sharedPtr;
		*sharedPtr = nullptr;
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::ximgproc::FastGlobalSmootherFilter* cveFastGlobalSmootherFilterCreate(cv::_InputArray* guide, double lambda, double sigmaColor, double lambdaAttenuation, int numIter, cv::Ptr<cv::ximgproc::FastGlobalSmootherFilter>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		cv::Ptr<cv::ximgproc::FastGlobalSmootherFilter> p = cv::ximgproc::createFastGlobalSmootherFilter(*guide, lambda, sigmaColor, lambdaAttenuation, numIter);
		*sharedPtr = new cv::Ptr<cv::ximgproc::FastGlobalSmootherFilter>(p);
		return p.get();
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveFastGlobalSmootherFilterFilter(cv::ximgproc::FastGlobalSmootherFilter* filter, cv::_InputArray* src, cv::_OutputArray* dst)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		filter->filter(*src, *dst);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveFastGlobalSmootherFilterRelease(cv::Ptr<cv::ximgproc::FastGlobalSmootherFilter>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		delete *sharedPtr;
		*sharedPtr = nullptr;
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::ximgproc::GuidedFilter* cveGuidedFilterCreate(cv::_InputArray* guide, int radius, double eps, double scale, cv::Ptr<cv::ximgproc::GuidedFilter>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		cv::Ptr<cv::ximgproc::GuidedFilter> p = cv::ximgproc::createGuidedFilter(*guide, radius, eps, scale);
		*sharedPtr = new cv::Ptr<cv::ximgproc::GuidedFilter>(p);
		return p.get();
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveGuidedFilterFilter(cv::ximgproc::GuidedFilter* filter, cv::_InputArray* src, cv::_OutputArray* dst, int dDepth)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		filter->filter(*src, *dst, dDepth);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveGuidedFilterRelease(cv::Ptr<cv::ximgproc::GuidedFilter>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		delete *sharedPtr;
		*sharedPtr = nullptr;
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::ximgproc::AdaptiveManifoldFilter* cveAdaptiveManifoldFilterCreate(double sigmaS, double sigmaR, bool adjustOutliers, cv::Ptr<cv::ximgproc::AdaptiveManifoldFilter>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		cv::Ptr<cv::ximgproc::AdaptiveManifoldFilter> p = cv::ximgproc::createAMFilter(sigmaS, sigmaR, adjustOutliers);
		*sharedPtr = new cv::Ptr<cv::ximgproc::AdaptiveManifoldFilter>(p);
		return p.get();
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveAdaptiveManifoldFilterFilter(cv::ximgproc::AdaptiveManifoldFilter* filter, cv::_InputArray* src, cv::_OutputArray* dst, cv::_InputArray* joint)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		filter->filter(*src, *dst, joint ? *joint : static_cast<cv::InputArray>(cv::noArray()));
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveAdaptiveManifoldFilterCollectGarbage(cv::ximgproc::AdaptiveManifoldFilter* filter)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		filter->collectGarbage();
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveAdaptiveManifoldFilterRelease(cv::Ptr<cv::ximgproc::AdaptiveManifoldFilter>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		delete *sharedPtr;
		*sharedPtr = nullptr;
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::ximgproc::EdgeAwareInterpolator* cveEdgeAwareInterpolatorCreate(cv::Ptr<cv::ximgproc::EdgeAwareInterpolator>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		cv::Ptr<cv::ximgproc::EdgeAwareInterpolator> p = cv::ximgproc::createEdgeAwareInterpolator();
		*sharedPtr = new cv::Ptr<cv::ximgproc::EdgeAwareInterpolator>(p);
		return p.get();
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveEdgeAwareInterpolatorSetCostMap(cv::ximgproc::EdgeAwareInterpolator* interpolator, cv::_InputArray* costMap)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		interpolator->setCostMap(checkCostMap(*costMap));
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveEdgeAwareInterpolatorInterpolate(cv::ximgproc::EdgeAwareInterpolator* interpolator, cv::_InputArray* fromImage, cv::_InputArray* fromPoints, cv::_InputArray* toPoints, cv::_OutputArray* denseFlow)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		const cv::Size size = fromImage->size();
		CV_Assert(size.width > 1 && size.height > 1);
		std::vector<cv::Point2f> from, to;
		filterMatches(*fromPoints, *toPoints, size, 0.5f, from, to);
		// OpenCV needs K different matches for each pixel, and reads out of bounds if there are fewer
		const int k = interpolator->getK();
		const int usedK = std::min(k, static_cast<int>(from.size()));
		CV_CheckGE(usedK, 3, "K must be at least 3, and there must be at least 3 matches with different positions");
		interpolator->setK(usedK);
		try
		{
			interpolator->interpolate(*fromImage, from, cv::noArray(), to, *denseFlow);
		}
		catch (...)
		{
			interpolator->setK(k);
			// OpenCV only removes the cost map, which it has changed, if there is no error
			interpolator->setCostMap(cv::Mat());
			throw;
		}
		interpolator->setK(k);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveEdgeAwareInterpolatorRelease(cv::Ptr<cv::ximgproc::EdgeAwareInterpolator>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		delete *sharedPtr;
		*sharedPtr = nullptr;
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::ximgproc::RICInterpolator* cveRICInterpolatorCreate(cv::Ptr<cv::ximgproc::RICInterpolator>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		cv::Ptr<cv::ximgproc::RICInterpolator> p = cv::ximgproc::createRICInterpolator();
		*sharedPtr = new cv::Ptr<cv::ximgproc::RICInterpolator>(p);
		return p.get();
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveRICInterpolatorSetCostMap(cv::ximgproc::RICInterpolator* interpolator, cv::_InputArray* costMap)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		interpolator->setCostMap(checkCostMap(*costMap));
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveRICInterpolatorInterpolate(cv::ximgproc::RICInterpolator* interpolator, cv::_InputArray* fromImage, cv::_InputArray* fromPoints, cv::_InputArray* toImage, cv::_InputArray* toPoints, cv::_OutputArray* denseFlow)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		const cv::Size size = fromImage->size();
		CV_Assert(size.width > 1 && size.height > 1);
		std::vector<cv::Point2f> from, to;
		filterMatches(*fromPoints, *toPoints, size, 0.0f, from, to);
		const int matchCount = static_cast<int>(from.size());
		const int k = interpolator->getK();
		const int superpixelNNCnt = interpolator->getSuperpixelNNCnt();
		CV_CheckGE(k, 2, "K must be at least 2");
		CV_CheckGE(superpixelNNCnt, 1, "SuperpixelNNCnt must be positive");
		CV_CheckGE(matchCount, 2, "There must be at least 2 matches with different positions");
		CV_CheckGE(interpolator->getSuperpixelSize(), 2, "SuperpixelSize must be at least 2");
		CV_CheckLE(interpolator->getSuperpixelSize(), 2 * std::min(size.width, size.height), "SuperpixelSize is too large for the image");
		// OpenCV can't use an image with one channel here
		cv::Mat fromBgr = toBgr(*fromImage);
		cv::Mat toBgrImage;
		if (toImage && !toImage->empty())
			toBgrImage = toBgr(*toImage);
		if (interpolator->getUseVariationalRefinement())
			CV_CheckEQ(toBgrImage.size(), size, "The images must have the same size");
		// OpenCV needs SuperpixelNNCnt matches that can be reached from each superpixel, and reads out of bounds
		// if there are fewer. Keeping at least that many neighbors for each match makes sure that they exist.
		const int usedNNCnt = std::min(superpixelNNCnt, matchCount);
		const int usedK = std::max(k, usedNNCnt);
		// OpenCV searches them with a heap that has only one entry for each match, but it can add a match more than
		// once, and then it fails. A match is ignored if a later one has the same position, so copies of the first match
		// in front of it make the heap larger and don't change the result. The limit keeps the memory use reasonable.
		const int64 heapSize = std::min<int64>(1 + static_cast<int64>(usedNNCnt) * usedK, (1 << 25) / usedK);
		if (heapSize > matchCount)
		{
			const size_t copies = static_cast<size_t>(heapSize - matchCount);
			from.insert(from.begin(), copies, cv::Point2f(from[0]));
			to.insert(to.begin(), copies, cv::Point2f(to[0]));
		}
		interpolator->setSuperpixelNNCnt(usedNNCnt);
		interpolator->setK(usedK);
		try
		{
			interpolator->interpolate(fromBgr, from, toBgrImage, to, *denseFlow);
		}
		catch (...)
		{
			interpolator->setSuperpixelNNCnt(superpixelNNCnt);
			interpolator->setK(k);
			// OpenCV only removes the cost map, which it has changed, if there is no error
			interpolator->setCostMap(cv::Mat());
			throw;
		}
		interpolator->setSuperpixelNNCnt(superpixelNNCnt);
		interpolator->setK(k);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveRICInterpolatorRelease(cv::Ptr<cv::ximgproc::RICInterpolator>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		delete *sharedPtr;
		*sharedPtr = nullptr;
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveSelectiveSearchSegmentationClearImages(cv::ximgproc::segmentation::SelectiveSearchSegmentation* segmentation)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		segmentation->clearImages();
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveSelectiveSearchSegmentationAddGraphSegmentation(cv::ximgproc::segmentation::SelectiveSearchSegmentation* segmentation, cv::Ptr<cv::ximgproc::segmentation::GraphSegmentation>* graphSegmentation)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		segmentation->addGraphSegmentation(*graphSegmentation);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveSelectiveSearchSegmentationClearGraphSegmentations(cv::ximgproc::segmentation::SelectiveSearchSegmentation* segmentation)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		segmentation->clearGraphSegmentations();
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveSelectiveSearchSegmentationAddStrategy(cv::ximgproc::segmentation::SelectiveSearchSegmentation* segmentation, cv::Ptr<cv::ximgproc::segmentation::SelectiveSearchSegmentationStrategy>* strategy)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		segmentation->addStrategy(cv::makePtr<UncachedStrategy>(*strategy));
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveSelectiveSearchSegmentationClearStrategies(cv::ximgproc::segmentation::SelectiveSearchSegmentation* segmentation)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		segmentation->clearStrategies();
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::ximgproc::segmentation::SelectiveSearchSegmentationStrategy* cveSelectiveSearchSegmentationStrategyCreate(int type, cv::Ptr<cv::ximgproc::segmentation::SelectiveSearchSegmentationStrategy>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		cv::Ptr<cv::ximgproc::segmentation::SelectiveSearchSegmentationStrategy> p;
		switch (type)
		{
		case 0: p = cv::ximgproc::segmentation::createSelectiveSearchSegmentationStrategyColor(); break;
		case 1: p = cv::ximgproc::segmentation::createSelectiveSearchSegmentationStrategySize(); break;
		case 2: p = cv::ximgproc::segmentation::createSelectiveSearchSegmentationStrategyTexture(); break;
		case 3: p = cv::ximgproc::segmentation::createSelectiveSearchSegmentationStrategyFill(); break;
		case 4: p = cv::ximgproc::segmentation::createSelectiveSearchSegmentationStrategyMultiple(); break;
		default: CV_Error(cv::Error::StsBadArg, "Unknown strategy type");
		}
		*sharedPtr = new cv::Ptr<cv::ximgproc::segmentation::SelectiveSearchSegmentationStrategy>(p);
		return p.get();
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveSelectiveSearchSegmentationStrategyMultipleAddStrategy(cv::ximgproc::segmentation::SelectiveSearchSegmentationStrategy* multiple, cv::Ptr<cv::ximgproc::segmentation::SelectiveSearchSegmentationStrategy>* strategy, float weight)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		CV_CheckGT(weight, 0.0f, "The weight must be positive");
		CV_Assert(multiple != strategy->get() && "A strategy can't contain itself");
		toMultiple(multiple)->addStrategy(*strategy, weight);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveSelectiveSearchSegmentationStrategyMultipleClearStrategies(cv::ximgproc::segmentation::SelectiveSearchSegmentationStrategy* multiple)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		toMultiple(multiple)->clearStrategies();
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveSelectiveSearchSegmentationStrategyRelease(cv::Ptr<cv::ximgproc::segmentation::SelectiveSearchSegmentationStrategy>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		delete *sharedPtr;
		*sharedPtr = nullptr;
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveEdgeDrawingGetParams(cv::ximgproc::EdgeDrawing* edgeDrawing, int* intParams, double* doubleParams)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		const cv::ximgproc::EdgeDrawing::Params& p = edgeDrawing->params;
		intParams[0] = p.PFmode;
		intParams[1] = p.EdgeDetectionOperator;
		intParams[2] = p.GradientThresholdValue;
		intParams[3] = p.AnchorThresholdValue;
		intParams[4] = p.ScanInterval;
		intParams[5] = p.MinPathLength;
		intParams[6] = p.SumFlag;
		intParams[7] = p.NFAValidation;
		intParams[8] = p.MinLineLength;
		doubleParams[0] = p.Sigma;
		doubleParams[1] = p.MaxDistanceBetweenTwoLines;
		doubleParams[2] = p.LineFitErrorThreshold;
		doubleParams[3] = p.MaxErrorThreshold;
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveEdgeDrawingSetParams(cv::ximgproc::EdgeDrawing* edgeDrawing, int* intParams, double* doubleParams)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		CV_CheckGE(intParams[4], 1, "ScanInterval must be positive");
		cv::ximgproc::EdgeDrawing::Params p;
		p.PFmode = intParams[0] != 0;
		p.EdgeDetectionOperator = intParams[1];
		p.GradientThresholdValue = intParams[2];
		p.AnchorThresholdValue = intParams[3];
		p.ScanInterval = intParams[4];
		p.MinPathLength = intParams[5];
		p.SumFlag = intParams[6] != 0;
		p.NFAValidation = intParams[7] != 0;
		p.MinLineLength = intParams[8];
		p.Sigma = static_cast<float>(doubleParams[0]);
		p.MaxDistanceBetweenTwoLines = doubleParams[1];
		p.LineFitErrorThreshold = doubleParams[2];
		p.MaxErrorThreshold = doubleParams[3];
		edgeDrawing->setParams(p);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveEdgeDrawingGetSegments(cv::ximgproc::EdgeDrawing* edgeDrawing, std::vector<std::vector<cv::Point> >* segments)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		*segments = edgeDrawing->getSegments();
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveEdgeDrawingGetSegmentIndicesOfLines(cv::ximgproc::EdgeDrawing* edgeDrawing, std::vector<int>* indices)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		*indices = edgeDrawing->getSegmentIndicesOfLines();
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDisparityWLSFilterGetConfidenceMap(cv::ximgproc::DisparityWLSFilter* filter, cv::_OutputArray* confidenceMap)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		filter->getConfidenceMap().copyTo(*confidenceMap);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDisparityWLSFilterGetROI(cv::ximgproc::DisparityWLSFilter* filter, cv::Rect* roi)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		*roi = filter->getROI();
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

bool cveReadGT(cv::String* srcPath, cv::_OutputArray* dst)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		cv::Mat result;
		if (cv::ximgproc::readGT(*srcPath, result) != 0)
			return false;
		result.copyTo(*dst);
		return true;
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

double cveComputeMSE(cv::_InputArray* gt, cv::_InputArray* src, cv::Rect* roi)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		return cv::ximgproc::computeMSE(*gt, *src, *roi);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

double cveComputeBadPixelPercent(cv::_InputArray* gt, cv::_InputArray* src, cv::Rect* roi, int thresh)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		return cv::ximgproc::computeBadPixelPercent(*gt, *src, *roi, thresh);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveGetDisparityVis(cv::_InputArray* src, cv::_OutputArray* dst, double scale)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		cv::Mat result;
		cv::ximgproc::getDisparityVis(*src, result, scale);
		result.copyTo(*dst);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveRFFeatureGetterGetFeatures(cv::ximgproc::RFFeatureGetter* getter, cv::Mat* src, cv::Mat* features, int gnrmRad, int gsmthRad, int shrink, int outNum, int gradNum)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		CV_CheckTypeEQ(src->type(), CV_32FC3, "The image must have 3 channels of floating point values");
		CV_Assert(gnrmRad >= 0 && gsmthRad >= 0 && shrink > 0 && gradNum > 0);
		CV_Assert(src->cols >= shrink && src->rows >= shrink && src->cols > 1 && src->rows > 1);
		CV_Check(outNum, outNum > 0 && outNum <= std::min(3 + 2 * (gradNum + 1), CV_CN_MAX), "The number of output channels must be from 1 to 2 * gradNum + 5");
		getter->getFeatures(*src, *features, gnrmRad, gsmthRad, shrink, outNum, gradNum);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveRlThreshold(cv::_InputArray* src, cv::_OutputArray* rlDest, double thresh, int type)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::rl::threshold(*src, *rlDest, thresh, type);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveRlDilate(cv::_InputArray* rlSrc, cv::_OutputArray* rlDest, cv::_InputArray* rlKernel, cv::Point* anchor)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::rl::dilate(checkRuns(*rlSrc), *rlDest, checkKernelRuns(*rlKernel), *anchor);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveRlErode(cv::_InputArray* rlSrc, cv::_OutputArray* rlDest, cv::_InputArray* rlKernel, bool boundaryOn, cv::Point* anchor)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::rl::erode(checkRuns(*rlSrc), *rlDest, checkKernelRuns(*rlKernel), boundaryOn, *anchor);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveRlMorphologyEx(cv::_InputArray* rlSrc, cv::_OutputArray* rlDest, int op, cv::_InputArray* rlKernel, bool boundaryOnForErosion, cv::Point* anchor)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		CV_Check(op, op >= cv::MORPH_ERODE && op <= cv::MORPH_BLACKHAT, "Unsupported operation");
		cv::ximgproc::rl::morphologyEx(checkRuns(*rlSrc), *rlDest, op, checkKernelRuns(*rlKernel), boundaryOnForErosion, *anchor);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveRlGetStructuringElement(int shape, cv::Size* ksize, cv::_OutputArray* rlDest)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::rl::getStructuringElement(shape, *ksize).copyTo(*rlDest);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveRlPaint(cv::_InputOutputArray* image, cv::_InputArray* rlSrc, cv::Scalar* value)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		cv::ximgproc::rl::paint(*image, checkRuns(*rlSrc), *value);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

bool cveRlIsRLMorphologyPossible(cv::_InputArray* rlStructuringElement)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		const cv::Mat runs = checkRuns(*rlStructuringElement);
		// OpenCV also says yes for an element without pixels, but it crashes when it uses one
		return runs.rows > 1 && cv::ximgproc::rl::isRLMorphologyPossible(runs);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

void cveRlCreateRLEImage(cv::Point3i* runs, int runCount, cv::_OutputArray* rlDest, cv::Size* size)
{
	try
	{
#ifdef HAVE_OPENCV_XIMGPROC
		CV_Assert(runCount >= 0 && size->width >= 0 && size->height >= 0);
		std::vector<cv::Point3i> sorted(runs, runs + runCount);
		std::sort(sorted.begin(), sorted.end(), [](const cv::Point3i& a, const cv::Point3i& b) { return a.z != b.z ? a.z < b.z : a.x < b.x; });
		// The other functions need runs that don't touch each other
		std::vector<cv::Point3i> merged;
		for (const cv::Point3i& run : sorted)
		{
			CV_CheckLE(run.x, run.y, "The first column of a run must not be after the last one");
			if (!merged.empty() && merged.back().z == run.z && run.x <= merged.back().y + 1)
				merged.back().y = std::max(merged.back().y, run.y);
			else
				merged.push_back(run);
		}
		cv::Mat result;
		cv::ximgproc::rl::createRLEImage(merged, result, *size);
		checkRuns(result);
		result.copyTo(*rlDest);
#else
		throw_no_ximgproc();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
