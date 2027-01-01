//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#pragma once
#ifndef EMGU_GEOMETRY_C_H
#define EMGU_GEOMETRY_C_H

#include "opencv2/core.hpp"
#include "cvapi_compat.h"
#include "emgu_error.h"

#ifdef HAVE_OPENCV_GEOMETRY
#include "opencv2/geometry.hpp"
#include "opencv2/geometry/segment.hpp"
#else
static inline CV_NORETURN void throw_no_geometry() { CV_Error(cv::Error::StsBadFunc, "The library is compiled without geometry support. To use this module, please switch to the full Emgu CV runtime."); }
namespace cv { class Subdiv2D; class SACSegmentation; class RegionGrowing3D; }
#endif

CVAPI(void) cveMoments(cv::_InputArray* arr, bool binaryImage, cv::Moments* moments);
CVAPI(void) cveHuMoments(cv::Moments* moments, cv::_OutputArray* hu);
CVAPI(void) cveHuMoments2(cv::Moments* moments, double* hu);
CVAPI(double) cveMatchShapes(cv::_InputArray* contour1, cv::_InputArray* contour2, int method, double parameter);

CVAPI(void) cveGetAffineTransform(cv::_InputArray* src, cv::_InputArray* dst, cv::Mat* affine);
CVAPI(void) cveGetPerspectiveTransform(cv::_InputArray* src, cv::_InputArray* dst, cv::Mat* perspective);
CVAPI(void) cveInvertAffineTransform(cv::_InputArray* m, cv::_OutputArray* im);
CVAPI(void) cveGetRotationMatrix2D(cv::Point2f* center, double angle, double scale, cv::_OutputArray* rotationMatrix2D);

CVAPI(double) cvePointPolygonTest(cv::_InputArray* contour, cv::Point2f* pt, bool measureDist);
CVAPI(double) cveContourArea(cv::_InputArray* contour, bool oriented);
CVAPI(bool) cveIsContourConvex(cv::_InputArray* contour);
CVAPI(float) cveIntersectConvexConvex(cv::_InputArray* p1, cv::_InputArray* p2, cv::_OutputArray* p12, bool handleNested);
CVAPI(void) cveBoundingRectangle(cv::_InputArray* points, cv::Rect* boundingRect);
CVAPI(double) cveArcLength(cv::_InputArray* curve, bool closed);
CVAPI(void) cveMinAreaRect(cv::_InputArray* points, cv::RotatedRect* box);
CVAPI(void) cveBoxPoints(cv::RotatedRect* box, cv::_OutputArray* points);
CVAPI(double) cveMinEnclosingTriangle(cv::_InputArray* points, cv::_OutputArray* triangle);
CVAPI(void) cveMinEnclosingCircle(cv::_InputArray* points, cv::Point2f* center, float* radius);
CVAPI(void) cveFitEllipse(cv::_InputArray* points, cv::RotatedRect* box);
CVAPI(void) cveFitEllipseAMS(cv::_InputArray* points, cv::RotatedRect* box);
CVAPI(void) cveFitEllipseDirect(cv::_InputArray* points, cv::RotatedRect* box);
CVAPI(void) cveGetClosestEllipsePoints(cv::RotatedRect* ellipseParams, cv::_InputArray* points, cv::_OutputArray* closestPts);
CVAPI(void) cveFitLine(cv::_InputArray* points, cv::_OutputArray* line, int distType, double param, double reps, double aeps);
CVAPI(int) cveRotatedRectangleIntersection(cv::RotatedRect* rect1, cv::RotatedRect* rect2, cv::_OutputArray* intersectingRegion);
CVAPI(void) cveApproxPolyDP(cv::_InputArray* curve, cv::_OutputArray* approxCurve, double epsilon, bool closed);
CVAPI(void) cveApproxPolyN(cv::_InputArray* curve, cv::_OutputArray* approxCurve, int nsides, float epsilonPercentage, bool ensureConvex);
CVAPI(void) cveConvexHull(cv::_InputArray* points, cv::_OutputArray* hull, bool clockwise, bool returnPoints);
CVAPI(void) cveConvexityDefects(cv::_InputArray* contour, cv::_InputArray* convexhull, cv::_OutputArray* convexityDefects);

//Subdiv2D
CVAPI(cv::Subdiv2D*) cveSubdiv2DCreate(cv::Rect* rect);
CVAPI(void) cveSubdiv2DRelease(cv::Subdiv2D** subdiv);
CVAPI(void) cveSubdiv2DInsertMulti(cv::Subdiv2D* subdiv, std::vector<cv::Point2f>* points);
CVAPI(int) cveSubdiv2DInsertSingle(cv::Subdiv2D* subdiv, cv::Point2f* pt);
CVAPI(void) cveSubdiv2DGetTriangleList(cv::Subdiv2D* subdiv, std::vector<cv::Vec6f>* triangleList);
CVAPI(void) cveSubdiv2DGetVoronoiFacetList(cv::Subdiv2D* subdiv, std::vector<int>* idx, std::vector< std::vector< cv::Point2f> >* facetList, std::vector< cv::Point2f >* facetCenters);
CVAPI(int) cveSubdiv2DFindNearest(cv::Subdiv2D* subdiv, cv::Point2f* pt, cv::Point2f* nearestPt);
CVAPI(int) cveSubdiv2DLocate(cv::Subdiv2D* subdiv, cv::Point2f* pt, int* edge, int* vertex);

//Point cloud segmentation and sampling
CVAPI(cv::SACSegmentation*) cveSACSegmentationCreate(int modelType, double threshold, int maxIterations, cv::Ptr<cv::SACSegmentation>** sharedPtr);
CVAPI(void) cveSACSegmentationRelease(cv::Ptr<cv::SACSegmentation>** sharedPtr);
CVAPI(int) cveSACSegmentationSegment(cv::SACSegmentation* sac, cv::_InputArray* inputPts, cv::_OutputArray* labels, cv::_OutputArray* modelsCoefficients);
CVAPI(int) cveSACSegmentationGetModelType(cv::SACSegmentation* sac);
CVAPI(void) cveSACSegmentationSetModelType(cv::SACSegmentation* sac, int modelType);
CVAPI(void) cveSACSegmentationGetRadiusLimits(cv::SACSegmentation* sac, double* radiusMin, double* radiusMax);
CVAPI(void) cveSACSegmentationSetRadiusLimits(cv::SACSegmentation* sac, double radiusMin, double radiusMax);
CVAPI(bool) cveSACSegmentationGetParallel(cv::SACSegmentation* sac);
CVAPI(void) cveSACSegmentationSetParallel(cv::SACSegmentation* sac, bool isParallel);
CVAPI(cv::RegionGrowing3D*) cveRegionGrowing3DCreate(cv::Ptr<cv::RegionGrowing3D>** sharedPtr);
CVAPI(void) cveRegionGrowing3DRelease(cv::Ptr<cv::RegionGrowing3D>** sharedPtr);
CVAPI(int) cveRegionGrowing3DSegment(cv::RegionGrowing3D* regionGrowing, std::vector< std::vector<int> >* regionsIdx, cv::_OutputArray* labels, cv::_InputArray* inputPts, cv::_InputArray* normals, cv::_InputArray* nnIdx);
CVAPI(void) cveRegionGrowing3DSetSeeds(cv::RegionGrowing3D* regionGrowing, cv::_InputArray* seeds);
CVAPI(void) cveRegionGrowing3DSetCurvatures(cv::RegionGrowing3D* regionGrowing, cv::_InputArray* curvatures);
CVAPI(int) cveVoxelGridSampling(cv::_OutputArray* sampledPointFlags, cv::_InputArray* inputPts, float length, float width, float height);
CVAPI(void) cveRandomSampling(cv::_OutputArray* sampledPts, cv::_InputArray* inputPts, int sampledPtsSize, cv::RNG* rng);
CVAPI(void) cveRandomSampling2(cv::_OutputArray* sampledPts, cv::_InputArray* inputPts, float sampledScale, cv::RNG* rng);
CVAPI(int) cveFarthestPointSampling(cv::_OutputArray* sampledPointFlags, cv::_InputArray* inputPts, int sampledPtsSize, float distLowerLimit, cv::RNG* rng);
CVAPI(int) cveFarthestPointSampling2(cv::_OutputArray* sampledPointFlags, cv::_InputArray* inputPts, float sampledScale, float distLowerLimit, cv::RNG* rng);
CVAPI(void) cveNormalEstimate(cv::_OutputArray* normals, cv::_OutputArray* curvatures, cv::_InputArray* inputPts, cv::_InputArray* nnIdx, int maxNeighborNum);

#endif
