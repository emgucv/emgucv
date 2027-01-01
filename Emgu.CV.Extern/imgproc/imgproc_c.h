//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#pragma once
#ifndef EMGU_IMGPROC_C_H
#define EMGU_IMGPROC_C_H

#include "opencv2/core.hpp"
#include "cvapi_compat.h"
#include "opencv2/imgproc/imgproc.hpp"
//#include "opencv2/imgproc/imgproc_c.h"
//#include "opencv2/imgproc/types_c.h"
#include "emgu_c.h"

//CVAPI(IplImage*) cvGetImageSubRect(IplImage* image, CvRect* rect);

//GrabCut
CVAPI(void) cveGrabCut(cv::_InputArray* img, cv::_InputOutputArray* mask, cv::Rect* rect, cv::_InputOutputArray* bgdModel, cv::_InputOutputArray* fgdModel, int iterCount, int flag);

CVAPI(void) cveFilter2D(cv::_InputArray* src, cv::_OutputArray* dst, cv::_InputArray* kernel, cv::Point* anchor, double delta, int borderType );

CVAPI(void) cveSepFilter2D(cv::_InputArray* src, cv::_OutputArray* dst, int ddepth,	cv::_InputArray* kernelX, cv::_InputArray* kernelY, cv::Point* anchor,	double delta, int borderType);

CVAPI(void) cveBlendLinear(cv::_InputArray* src1, cv::_InputArray* src2, cv::_InputArray* weights1, cv::_InputArray* weights2, cv::_OutputArray* dst);

CVAPI(void) cveAlphaComposite(cv::_InputArray* overlay, cv::_InputArray* background, cv::_OutputArray* dst, int op, bool premultiplied);
CVAPI(void) cveCLAHE(cv::_InputArray* src, double clipLimit, cv::Size* tileGridSize, cv::_OutputArray* dst);

//CVAPI(void) cveAdaptiveBilateralFilter(cv::_InputArray* src, cv::_OutputArray* dst, CvSize* ksize, double sigmaSpace, double maxSigmaColor, CvPoint* anchor, int borderType);

CVAPI(void) cveErode(cv::_InputArray* src, cv::_OutputArray* dst, cv::_InputArray* kernel, cv::Point* anchor, int iterations, int borderType, cv::Scalar* borderValue);

CVAPI(void) cveDilate(cv::_InputArray* src, cv::_OutputArray* dst, cv::_InputArray* kernel, cv::Point* anchor, int iterations, int borderType, cv::Scalar* borderValue);
CVAPI(void) cveGetStructuringElement(cv::Mat* mat, int shape, cv::Size* ksize, cv::Point* anchor);
CVAPI(void) cveMorphologyEx(cv::_InputArray* src, cv::_OutputArray* dst, int op, cv::_InputArray* kernel, cv::Point* anchor, int iterations, int borderType, cv::Scalar* borderValue);

CVAPI(void) cveSobel(cv::_InputArray* src, cv::_OutputArray* dst, int ddepth, int dx, int dy, int ksize, double scale, double delta, int borderType);
CVAPI(void) cveSpatialGradient(cv::_InputArray* src, cv::_OutputArray* dx, cv::_OutputArray* dy, int ksize, int borderType);
CVAPI(void) cveScharr(cv::_InputArray* src, cv::_OutputArray* dst, int ddepth, int dx, int dy, double scale, double delta, int borderType);
CVAPI(void) cveLaplacian(cv::_InputArray* src, cv::_OutputArray* dst, int ddepth, int ksize, double scale, double delta, int borderType);
CVAPI(void) cvePyrUp(cv::_InputArray* src, cv::_OutputArray* dst, cv::Size* size, int borderType);
CVAPI(void) cvePyrDown(cv::_InputArray* src, cv::_OutputArray* dst, cv::Size* size, int borderType);
CVAPI(void) cveBuildPyramid(cv::_InputArray* src, cv::_OutputArray* dst, int maxlevel, int borderType);

CVAPI(void) cveCanny(cv::_InputArray* image, cv::_OutputArray* edges, double threshold1, double threshold2, int apertureSize, bool L2gradient);
CVAPI(void) cveCanny2(cv::_InputArray* dx, cv::_InputArray* dy, cv::_OutputArray* edges, double threshold1, double threshold2, bool L2gradient);

CVAPI(void) cveCornerEigenValsAndVecs(cv::_InputArray* src, cv::_OutputArray* dst, int blockSize, int ksize, int borderType);

CVAPI(void) cveCornerHarris(cv::_InputArray* src, cv::_OutputArray* dst, int blockSize, int ksize, double k, int borderType);
CVAPI(void) cveCornerMinEigenVal(cv::_InputArray* src, cv::_OutputArray* dst, int blockSize, int ksize, int borderType);
CVAPI(void) cvePreCornerDetect(cv::_InputArray* src, cv::_OutputArray* dst, int ksize, int borderType);
CVAPI(double) cveThreshold(cv::_InputArray* src, cv::_OutputArray* dst, double thresh, double maxval, int type);
CVAPI(double) cveThresholdWithMask(
	cv::_InputArray* src, 
	cv::_InputOutputArray* dst, 
	cv::_InputArray* mask,
	double thresh, 
	double maxval, 
	int type);
CVAPI(void) cveWatershed(cv::_InputArray* image, cv::_InputOutputArray* markers);
CVAPI(void) cveAdaptiveThreshold(cv::_InputArray* src, cv::_OutputArray* dst, double maxValue, int adaptiveMethod, int thresholdType, int blockSize, double c);
CVAPI(void) cveCvtColor(
	cv::_InputArray* src,
	cv::_OutputArray* dst,
	int code,
	int dstCn,
	int hint);
CVAPI(void) cveCvtColorTwoPlane(
	cv::_InputArray* src1,
	cv::_InputArray* src2,
	cv::_OutputArray* dst,
	int code,
	int hint);
CVAPI(void) cveDemosaicing(cv::_InputArray* src, cv::_OutputArray* dst, int code, int dstCn);
CVAPI(void) cveCopyMakeBorder(cv::_InputArray* src, cv::_OutputArray* dst, int top, int bottom, int left, int right, int borderType, cv::Scalar* value);

CVAPI(void) cveIntegral(cv::_InputArray* src, cv::_OutputArray* sum, cv::_OutputArray* sqsum, cv::_OutputArray* tilted, int sdepth, int sqdepth);
CVAPI(int) cveFloodFill(cv::_InputOutputArray* image, cv::_InputOutputArray* mask, cv::Point* seedPoint, cv::Scalar* newVal, cv::Rect* rect, cv::Scalar* loDiff, cv::Scalar* upDiff, int flags);
CVAPI(void) cvePyrMeanShiftFiltering(cv::_InputArray* src, cv::_OutputArray* dst, double sp, double sr, int maxLevel, cv::TermCriteria* termCrit);

CVAPI(void) cveEqualizeHist(cv::_InputArray* src, cv::_OutputArray* dst);

CVAPI(void) cveAccumulate(cv::_InputArray* src, cv::_InputOutputArray* dst, cv::_InputArray* mask);
CVAPI(void) cveAccumulateSquare(cv::_InputArray* src, cv::_InputOutputArray* dst, cv::_InputArray* mask);
CVAPI(void) cveAccumulateProduct(cv::_InputArray* src1, cv::_InputArray* src2, cv::_InputOutputArray* dst, cv::_InputArray* mask);
CVAPI(void) cveAccumulateWeighted(cv::_InputArray* src, cv::_InputOutputArray* dst, double alpha, cv::_InputArray* mask);
CVAPI(void) cvePhaseCorrelate(cv::_InputArray* src1, cv::_InputArray* src2, cv::_InputArray* window, double* response, cv::Point2d* result);
CVAPI(void) cvePhaseCorrelateIterative(cv::_InputArray* src1, cv::_InputArray* src2, int l2Size, int maxIters, cv::Point2d* result);
CVAPI(void) cveCreateHanningWindow(cv::_OutputArray* dst, cv::Size* winSize, int type);

CVAPI(void) cveResize(cv::_InputArray* src, cv::_OutputArray* dst, cv::Size* dsize, double fx, double fy, int interpolation);
CVAPI(void) cveWarpAffine(cv::_InputArray* src, cv::_OutputArray* dst, cv::_InputArray* m, cv::Size* dsize, int flags, int borderMode, cv::Scalar* borderValue);
CVAPI(void) cveWarpPolar(cv::_InputArray* src, cv::_OutputArray* dst, cv::Size* dsize, cv::Point2f* center, double maxRadius, int flags);
CVAPI(void) cveWarpPerspective(cv::_InputArray* src, cv::_OutputArray* dst, cv::_InputArray* m, cv::Size* dsize, int flags, int borderMode, cv::Scalar* borderValue);

CVAPI(void) cveRemap(cv::_InputArray* src, cv::_OutputArray* dst, cv::_InputArray* map1, cv::_InputArray* map2, int interpolation, int borderMode, cv::Scalar* borderValue);
CVAPI(void) cveRepeat(cv::_InputArray* src, int ny, int nx, cv::_OutputArray* dst);
CVAPI(void) cveHoughCircles(cv::_InputArray* image, cv::_OutputArray* circles, int method, double dp, double minDist, double param1, double param2, int minRadius, int maxRadius);
CVAPI(void) cveHoughLines(
		cv::_InputArray* image,
		cv::_OutputArray* lines,
		double rho,
		double theta,
		int threshold,
		double srn,
		double stn,
		double minTheta,
		double maxTheta,
		bool useEdgeVal
		);
CVAPI(void) cveHoughLinesP(cv::_InputArray* image, cv::_OutputArray* lines, double rho, double theta, int threshold, double minLineLength, double maxGap);
CVAPI(void) cveHoughLinesPointSet(
	cv::_InputArray* points, cv::_OutputArray* lines, int linesMax, int threshold,
	double minRho, double maxRho, double rhoStep,
	double minTheta, double maxTheta, double thetaStep);

CVAPI(void) cveMatchTemplate(cv::_InputArray* image, cv::_InputArray* templ, cv::_OutputArray* result, int method, cv::_InputArray* mask);
CVAPI(void) cveCornerSubPix(cv::_InputArray* image, cv::_InputOutputArray* corners, cv::Size* winSize, cv::Size* zeroZone, cv::TermCriteria* criteria);

CVAPI(void) cveConvertMaps(cv::_InputArray* map1, cv::_InputArray* map2, cv::_OutputArray* dstmap1, cv::_OutputArray* dstmap2, int dstmap1Type, bool nninterpolation);

CVAPI(float) cveEMD(cv::_InputArray* signature1, cv::_InputArray* signature2, int distType, cv::_InputArray* cost, float* lowerBound, cv::_OutputArray* flow);

CVAPI(void) cveCalcHist( cv::_InputArray* images, const std::vector<int>* channels, cv::_InputArray* mask, cv::_OutputArray* hist, std::vector<int>* histSize, std::vector<float>* ranges, bool accumulate );
CVAPI(void) cveCalcBackProject(cv::_InputArray* images, const std::vector<int>* channels, cv::_InputArray* hist, cv::_OutputArray* dst, const std::vector<float>* ranges, double scale );
CVAPI(double) cveCompareHist(cv::_InputArray* h1, cv::_InputArray* h2, int method);

CVAPI(void) cveFindContours(cv::_InputOutputArray* image, cv::_OutputArray* contours, cv::_OutputArray* hierarchy, int mode, int method, cv::Point* offset);
CVAPI(void) cveFindContoursLinkRuns(cv::_InputArray* image, cv::_OutputArray* contours, cv::_OutputArray* hierarchy);
CVAPI(void) cveDrawContours(
	cv::_InputOutputArray* image, 
	cv::_InputArray* contours, 
	int contourIdx, 
	cv::Scalar* color, 
	int thickness, 
	int lineType, 
	cv::_InputArray* hierarchy, 
	int maxLevel, 
	cv::Point* offset);
CVAPI(void) cveGaussianBlur(
	cv::_InputArray* src, 
	cv::_OutputArray* dst, 
	cv::Size* ksize, 
	double sigmaX, 
	double sigmaY, 
	int borderType, 
	int hint);
CVAPI(void) cveBlur(cv::_InputArray* src, cv::_OutputArray* dst, cv::Size* kSize, cv::Point* anchor, int borderType);
CVAPI(void) cveStackBlur(cv::_InputArray* src, cv::_OutputArray* dst, cv::Size* ksize);
CVAPI(void) cveMedianBlur(cv::_InputArray* src, cv::_OutputArray* dst, int ksize);
CVAPI(void) cveBoxFilter(cv::_InputArray* src, cv::_OutputArray* dst, int ddepth, cv::Size* ksize, cv::Point* anchor, bool normailize, int borderType);
CVAPI(void) cveSqrBoxFilter(cv::_InputArray* _src, cv::_OutputArray* _dst, int ddepth, cv::Size* ksize, cv::Point* anchor, bool normalize, int borderType);
CVAPI(void) cveBilateralFilter(cv::_InputArray* src, cv::_OutputArray* dst, int d, double sigmaColor, double sigmaSpace, int borderType);

//LineIterator
CVAPI(cv::LineIterator*) cveLineIteratorCreate(
	cv::Mat* img, 
	cv::Point* pt1, 
	cv::Point* pt2,
	int connectivity, 
	bool leftToRight);
CVAPI(uchar*) cveLineIteratorGetDataPointer(cv::LineIterator* iterator);
CVAPI(void) cveLineIteratorPos(cv::LineIterator* iterator, cv::Point* pos);
CVAPI(void) cveLineIteratorMoveNext(cv::LineIterator* iterator);
CVAPI(void) cveLineIteratorRelease(cv::LineIterator** iterator);
CVAPI(void) cveLineIteratorSampleLine(
	cv::Mat* img,
	cv::Point* pt1,
	cv::Point* pt2,
	int connectivity,
	bool leftToRight, 
	cv::Mat* result);

//Drawing
CVAPI(void) cveLine(cv::_InputOutputArray* img, cv::Point* p1, cv::Point* p2, cv::Scalar* color, int thickness, int lineType, int shift);

CVAPI(void) cveArrowedLine(cv::_InputOutputArray* img, cv::Point* pt1, cv::Point* pt2, cv::Scalar* color, int thickness, int lineType, int shift, double tipLength);

CVAPI(void) cveRectangle(cv::_InputOutputArray* img, cv::Rect* rect, cv::Scalar* color, int thickness, int lineType, int shift);

CVAPI(void) cveCircle(cv::_InputOutputArray* img, cv::Point* center, int radius, cv::Scalar* color, int thickness, int lineType, int shift);

CVAPI(void) cvePutText(cv::_InputOutputArray* img, cv::String* text, cv::Point* org, int fontFace, double fontScale, cv::Scalar* color, int thickness, int lineType, bool bottomLeftOrigin);

CVAPI(void) cveGetTextSize(cv::String* text, int fontFace, double fontScale, int thickness, int* baseLine, cv::Size* size);

CVAPI(void) cveFillConvexPoly(cv::_InputOutputArray* img, cv::_InputArray* points, const cv::Scalar* color, int lineType, int shift);

CVAPI(void) cveFillPoly(cv::_InputOutputArray* img, cv::_InputArray* pts, const cv::Scalar* color, int lineType, int shift, cv::Point* offset);

CVAPI(void) cvePolylines(cv::_InputOutputArray* img, cv::_InputArray* pts,
                   bool isClosed, const cv::Scalar* color,
                   int thickness, int lineType, int shift );

CVAPI(void) cveEllipse1(
	cv::_InputOutputArray* img, 
	cv::Point* center, 
	cv::Size* axes,
	double angle, 
	double startAngle, 
	double endAngle,
	const cv::Scalar* color, 
	int thickness, 
	int lineType, 
	int shift);

CVAPI(void) cveEllipse2(
	cv::_InputOutputArray* img,
	cv::RotatedRect* box,
	cv::Scalar* color,
	int thickness,
	int lineType);

CVAPI(void) cveDrawMarker(
	cv::_InputOutputArray* img, 
	cv::Point* position, 
	cv::Scalar* color,
	int markerType, 
	int markerSize, 
	int thickness,
	int lineType);

//color map
CVAPI(void) cveApplyColorMap1(cv::_InputArray* src, cv::_OutputArray* dst, int colorMap);
CVAPI(void) cveApplyColorMap2(cv::_InputArray* src, cv::_OutputArray* dst, cv::_InputArray userColorMap);

CVAPI(void) cveDistanceTransform(cv::_InputArray* src, cv::_OutputArray* dst, cv::_OutputArray* labels, int distanceType, int maskSize, int labelType);



CVAPI(void) cveGetRectSubPix(cv::_InputArray* image, cv::Size* patchSize, cv::Point2f* center, cv::_OutputArray* patch, int patchType);


CVAPI(int) cveConnectedComponents(cv::_InputArray* image, cv::_OutputArray* labels, int connectivity, int ltype, int ccltype);
CVAPI(int) cveConnectedComponentsWithStats(cv::_InputArray* image, cv::_OutputArray* labels, cv::_OutputArray* stats, cv::_OutputArray* centroids, int connectivity, int ltype, int ccltype);

CVAPI(void) cveGetGaussianKernel(
	int ksize, 
	double sigma, 
	int ktype, 
	cv::Mat* result);

CVAPI(void) cveGetDerivKernels(
	cv::_OutputArray* kx, 
	cv::_OutputArray* ky,
	int dx, 
	int dy, 
	int ksize,
	bool normalize, 
	int ktype);

CVAPI(void) cveGetGaborKernel(
	cv::Size* ksize,
	double sigma,
	double theta,
	double lambd,
	double gamma,
	double psi,
	int ktype,
	cv::Mat* result);

//FontFace, the truetype/opentype font rendering introduced in OpenCV 5
CVAPI(cv::FontFace*) cveFontFaceCreate(cv::String* fontPathOrName);
CVAPI(void) cveFontFaceRelease(cv::FontFace** fontFace);
CVAPI(bool) cveFontFaceSet(cv::FontFace* fontFace, cv::String* fontPathOrName);
CVAPI(bool) cveFontFaceSetBuiltinFont(cv::String* fontName, cv::String* fontPath);
CVAPI(void) cveFontFaceGetName(cv::FontFace* fontFace, cv::String* name);
CVAPI(bool) cveFontFaceSetInstance(cv::FontFace* fontFace, std::vector<int>* params);
CVAPI(bool) cveFontFaceGetInstance(cv::FontFace* fontFace, std::vector<int>* params);

CVAPI(void) cvePutTextFontFace(
	cv::_InputOutputArray* img,
	cv::String* text,
	cv::Point* org,
	cv::Scalar* color,
	cv::FontFace* fface,
	int size,
	int weight,
	int flags,
	cv::Range* wrap,
	cv::Point* result);

CVAPI(void) cveGetTextSizeFontFace(
	cv::Size* imgsize,
	cv::String* text,
	cv::Point* org,
	cv::FontFace* fface,
	int size,
	int weight,
	int flags,
	cv::Range* wrap,
	cv::Rect* result);

//Generalized Hough transform
CVAPI(cv::GeneralizedHough*) cveGeneralizedHoughBallardCreate(cv::Algorithm** algorithm, cv::Ptr<cv::GeneralizedHough>** sharedPtr);
CVAPI(cv::GeneralizedHough*) cveGeneralizedHoughGuilCreate(cv::Algorithm** algorithm, cv::Ptr<cv::GeneralizedHough>** sharedPtr);
CVAPI(void) cveGeneralizedHoughRelease(cv::Ptr<cv::GeneralizedHough>** sharedPtr);
CVAPI(void) cveGeneralizedHoughSetTemplate(cv::GeneralizedHough* detector, cv::_InputArray* templ, cv::Point* templCenter);
CVAPI(void) cveGeneralizedHoughSetTemplateEdges(cv::GeneralizedHough* detector, cv::_InputArray* edges, cv::_InputArray* dx, cv::_InputArray* dy, cv::Point* templCenter);
CVAPI(void) cveGeneralizedHoughDetect(cv::GeneralizedHough* detector, cv::_InputArray* image, cv::_OutputArray* positions, cv::_OutputArray* votes);
CVAPI(void) cveGeneralizedHoughDetectEdges(cv::GeneralizedHough* detector, cv::_InputArray* edges, cv::_InputArray* dx, cv::_InputArray* dy, cv::_OutputArray* positions, cv::_OutputArray* votes);

//Line segment detector
CVAPI(cv::LineSegmentDetector*) cveLineSegmentDetectorCreate(
	int refine, double scale, double sigmaScale, double quant, double angTh, double logEps, double densityTh, int nBins,
	cv::Algorithm** algorithm, cv::Ptr<cv::LineSegmentDetector>** sharedPtr);
CVAPI(void) cveLineSegmentDetectorRelease(cv::Ptr<cv::LineSegmentDetector>** sharedPtr);
CVAPI(void) cveLineSegmentDetectorDetect(cv::LineSegmentDetector* detector, cv::_InputArray* image, cv::_OutputArray* lines, cv::_OutputArray* width, cv::_OutputArray* prec, cv::_OutputArray* nfa);
CVAPI(void) cveLineSegmentDetectorDrawSegments(cv::LineSegmentDetector* detector, cv::_InputOutputArray* image, cv::_InputArray* lines);
CVAPI(int) cveLineSegmentDetectorCompareSegments(cv::LineSegmentDetector* detector, cv::Size* size, cv::_InputArray* lines1, cv::_InputArray* lines2, cv::_InputOutputArray* image);

#endif
