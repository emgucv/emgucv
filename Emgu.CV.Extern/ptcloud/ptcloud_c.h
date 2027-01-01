//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#pragma once
#ifndef EMGU_PTCLOUD_C_H
#define EMGU_PTCLOUD_C_H

#include "opencv2/core.hpp"
#include "cvapi_compat.h"
#include "emgu_error.h"

#ifdef HAVE_OPENCV_PTCLOUD
#include "opencv2/ptcloud.hpp"
#include "opencv2/ptcloud/volume.hpp"
#include "opencv2/ptcloud/volume_settings.hpp"
#else
static inline CV_NORETURN void throw_no_ptcloud() { CV_Error(cv::Error::StsBadFunc, "The library is compiled without ptcloud support. To use this module, please switch to the full Emgu CV runtime."); }

namespace cv {
	class Odometry {};
	class RgbdNormals {};
	class Octree {};
	class OdometryFrame {};
	enum OdometryFramePyramidType
	{
		PYR_IMAGE = 0,
		PYR_DEPTH = 1,
		PYR_MASK = 2,
		PYR_CLOUD = 3,
		PYR_DIX = 4,
		PYR_DIY = 5,
		PYR_TEXMASK = 6,
		PYR_NORM = 7,
		PYR_NORMMASK = 8,
		N_PYRAMIDS
	};
	enum class VolumeType
	{
		TSDF = 0,
		HashTSDF = 1,
		ColorTSDF = 2,
		ColorHashTSDF = 3
	};
	class VolumeSettings {};
	class Volume {};
	class OdometrySettings {};
	class Feature2D;
	class DescriptorMatcher;
	namespace slam {
		class VisualOdometry {};
		struct OdometryParams {};
	}
}
#endif

CVAPI(cv::Odometry*) cveOdometryCreate(int odometryType);
CVAPI(void) cveOdometryRelease(cv::Odometry** ptr);
CVAPI(bool) cveOdometryCompute1(cv::Odometry* odometry, cv::_InputArray* srcFrame, cv::_InputArray* dstFrame, cv::_OutputArray* rt);
CVAPI(bool) cveOdometryCompute2(cv::Odometry* odometry, cv::_InputArray* srcDepthFrame, cv::_InputArray* srcRGBFrame, cv::_InputArray* dstDepthFrame, cv::_InputArray* dstRGBFrame, cv::_OutputArray* rt);

CVAPI(cv::OdometryFrame*) cveOdometryFrameCreate(
	cv::_InputArray* depth,
	cv::_InputArray* image,
	cv::_InputArray* mask,
	cv::_InputArray* normals);
CVAPI(void) cveOdometryFrameRelease(cv::OdometryFrame** ptr);
CVAPI(void) cveOdometryFrameGetImage(cv::OdometryFrame* frame, cv::_OutputArray* image);
CVAPI(void) cveOdometryFrameGetGrayImage(cv::OdometryFrame* frame, cv::_OutputArray* image);
CVAPI(void) cveOdometryFrameGetDepth(cv::OdometryFrame* frame, cv::_OutputArray* depth);
CVAPI(void) cveOdometryFrameGetProcessedDepth(cv::OdometryFrame* frame, cv::_OutputArray* depth);
CVAPI(void) cveOdometryFrameGetMask(cv::OdometryFrame* frame, cv::_OutputArray* mask);
CVAPI(void) cveOdometryFrameGetNormals(cv::OdometryFrame* frame, cv::_OutputArray* normals);
CVAPI(int) cveOdometryFrameGetPyramidLevels(cv::OdometryFrame* frame);
CVAPI(void) cveOdometryFrameGetPyramidAt(cv::OdometryFrame* frame, cv::_OutputArray* img, int pyrType, size_t level);

CVAPI(cv::RgbdNormals*) cveRgbdNormalsCreate(int rows, int cols, int depth, cv::_InputArray* K, int window_size, int method, cv::Algorithm** algorithm, cv::Ptr<cv::RgbdNormals>** sharedPtr);
CVAPI(void) cveRgbdNormalsRelease(cv::Ptr<cv::RgbdNormals>** sharedPtr);
CVAPI(void) cveRgbdNormalsApply(cv::RgbdNormals* rgbdNormals, cv::_InputArray* points, cv::_OutputArray* normals);

CVAPI(cv::Octree*) cveOctreeCreate(cv::_InputArray* pointCloud, int maxDepth, double resolution, cv::_InputArray* colors, cv::Ptr<cv::Octree>** sharedPtr, int* pointCount);
CVAPI(void) cveOctreeRelease(cv::Ptr<cv::Octree>** sharedPtr);

CVAPI(void) cveLoadPointCloud(
	cv::String* filename,
	cv::_OutputArray* vertices,
	cv::_OutputArray* normals,
	cv::_OutputArray* rgb);
CVAPI(void) cveSavePointCloud(
	cv::String* filename,
	cv::_InputArray* vertices,
	cv::_InputArray* normals,
	cv::_InputArray* rgb);
CVAPI(void) cveLoadMesh(
	cv::String* filename,
	cv::_OutputArray* vertices,
	cv::_OutputArray* indices,
	cv::_OutputArray* normals,
	cv::_OutputArray* colors,
	cv::_OutputArray* texCoords);
CVAPI(void) cveSaveMesh(
	cv::String* filename,
	cv::_InputArray* vertices,
	cv::_InputArray* indices,
	cv::_InputArray* normals,
	cv::_InputArray* colors,
	cv::_InputArray* texCoords);

CVAPI(void) cveDepthTo3d(cv::_InputArray* depth, cv::_InputArray* K, cv::_OutputArray* points3d, cv::_InputArray* mask);
CVAPI(void) cveDepthTo3dSparse(cv::_InputArray* depth, cv::_InputArray* inK, cv::_InputArray* inPoints, cv::_OutputArray* points3d);
CVAPI(void) cveRescaleDepth(cv::_InputArray* in, int type, cv::_OutputArray* out, double depthFactor);
CVAPI(void) cveRegisterDepth(
	cv::_InputArray* unregisteredCameraMatrix,
	cv::_InputArray* registeredCameraMatrix,
	cv::_InputArray* registeredDistCoeffs,
	cv::_InputArray* Rt,
	cv::_InputArray* unregisteredDepth,
	cv::Size* outputImagePlaneSize,
	cv::_OutputArray* registeredDepth,
	bool depthDilation);
CVAPI(void) cveWarpFrame(
	cv::_InputArray* depth,
	cv::_InputArray* image,
	cv::_InputArray* mask,
	cv::_InputArray* Rt,
	cv::_InputArray* cameraMatrix,
	cv::_OutputArray* warpedDepth,
	cv::_OutputArray* warpedImage,
	cv::_OutputArray* warpedMask);

//----------------------------------------------------------------------------
// VolumeSettings
//----------------------------------------------------------------------------
CVAPI(cv::VolumeSettings*) cveVolumeSettingsCreate(int volumeType);
CVAPI(void) cveVolumeSettingsRelease(cv::VolumeSettings** settings);

CVAPI(void) cveVolumeSettingsSetIntegrateWidth(cv::VolumeSettings* settings, int val);
CVAPI(int) cveVolumeSettingsGetIntegrateWidth(cv::VolumeSettings* settings);
CVAPI(void) cveVolumeSettingsSetIntegrateHeight(cv::VolumeSettings* settings, int val);
CVAPI(int) cveVolumeSettingsGetIntegrateHeight(cv::VolumeSettings* settings);

CVAPI(void) cveVolumeSettingsSetRaycastWidth(cv::VolumeSettings* settings, int val);
CVAPI(int) cveVolumeSettingsGetRaycastWidth(cv::VolumeSettings* settings);
CVAPI(void) cveVolumeSettingsSetRaycastHeight(cv::VolumeSettings* settings, int val);
CVAPI(int) cveVolumeSettingsGetRaycastHeight(cv::VolumeSettings* settings);

CVAPI(void) cveVolumeSettingsSetDepthFactor(cv::VolumeSettings* settings, float val);
CVAPI(float) cveVolumeSettingsGetDepthFactor(cv::VolumeSettings* settings);

CVAPI(void) cveVolumeSettingsSetVoxelSize(cv::VolumeSettings* settings, float val);
CVAPI(float) cveVolumeSettingsGetVoxelSize(cv::VolumeSettings* settings);

CVAPI(void) cveVolumeSettingsSetTsdfTruncateDistance(cv::VolumeSettings* settings, float val);
CVAPI(float) cveVolumeSettingsGetTsdfTruncateDistance(cv::VolumeSettings* settings);

CVAPI(void) cveVolumeSettingsSetMaxDepth(cv::VolumeSettings* settings, float val);
CVAPI(float) cveVolumeSettingsGetMaxDepth(cv::VolumeSettings* settings);

CVAPI(void) cveVolumeSettingsSetMaxWeight(cv::VolumeSettings* settings, int val);
CVAPI(int) cveVolumeSettingsGetMaxWeight(cv::VolumeSettings* settings);

CVAPI(void) cveVolumeSettingsSetRaycastStepFactor(cv::VolumeSettings* settings, float val);
CVAPI(float) cveVolumeSettingsGetRaycastStepFactor(cv::VolumeSettings* settings);

CVAPI(void) cveVolumeSettingsSetVolumePose(cv::VolumeSettings* settings, cv::_InputArray* val);
CVAPI(void) cveVolumeSettingsGetVolumePose(cv::VolumeSettings* settings, cv::_OutputArray* val);

CVAPI(void) cveVolumeSettingsSetVolumeResolution(cv::VolumeSettings* settings, cv::_InputArray* val);
CVAPI(void) cveVolumeSettingsGetVolumeResolution(cv::VolumeSettings* settings, cv::_OutputArray* val);

CVAPI(void) cveVolumeSettingsGetVolumeStrides(cv::VolumeSettings* settings, cv::_OutputArray* val);

CVAPI(void) cveVolumeSettingsSetCameraIntegrateIntrinsics(cv::VolumeSettings* settings, cv::_InputArray* val);
CVAPI(void) cveVolumeSettingsGetCameraIntegrateIntrinsics(cv::VolumeSettings* settings, cv::_OutputArray* val);

CVAPI(void) cveVolumeSettingsSetCameraRaycastIntrinsics(cv::VolumeSettings* settings, cv::_InputArray* val);
CVAPI(void) cveVolumeSettingsGetCameraRaycastIntrinsics(cv::VolumeSettings* settings, cv::_OutputArray* val);

//----------------------------------------------------------------------------
// Volume
//----------------------------------------------------------------------------
CVAPI(cv::Volume*) cveVolumeCreate(int volumeType, cv::VolumeSettings* settings);
CVAPI(void) cveVolumeRelease(cv::Volume** volume);

CVAPI(void) cveVolumeIntegrate(cv::Volume* volume, cv::_InputArray* depth, cv::_InputArray* pose);
CVAPI(void) cveVolumeIntegrateColor(cv::Volume* volume, cv::_InputArray* depth, cv::_InputArray* image, cv::_InputArray* pose);
CVAPI(void) cveVolumeIntegrateFrame(cv::Volume* volume, cv::OdometryFrame* frame, cv::_InputArray* pose);

CVAPI(void) cveVolumeRaycast(
	cv::Volume* volume,
	cv::_InputArray* cameraPose,
	cv::_OutputArray* points,
	cv::_OutputArray* normals);
CVAPI(void) cveVolumeRaycastColor(
	cv::Volume* volume,
	cv::_InputArray* cameraPose,
	cv::_OutputArray* points,
	cv::_OutputArray* normals,
	cv::_OutputArray* colors);
CVAPI(void) cveVolumeRaycastEx(
	cv::Volume* volume,
	cv::_InputArray* cameraPose,
	int height,
	int width,
	cv::_InputArray* k,
	cv::_OutputArray* points,
	cv::_OutputArray* normals);
CVAPI(void) cveVolumeRaycastExColor(
	cv::Volume* volume,
	cv::_InputArray* cameraPose,
	int height,
	int width,
	cv::_InputArray* k,
	cv::_OutputArray* points,
	cv::_OutputArray* normals,
	cv::_OutputArray* colors);

CVAPI(void) cveVolumeFetchNormals(cv::Volume* volume, cv::_InputArray* points, cv::_OutputArray* normals);
CVAPI(void) cveVolumeFetchPointsNormals(cv::Volume* volume, cv::_OutputArray* points, cv::_OutputArray* normals);
CVAPI(void) cveVolumeFetchPointsNormalsColors(
	cv::Volume* volume,
	cv::_OutputArray* points,
	cv::_OutputArray* normals,
	cv::_OutputArray* colors);

CVAPI(void) cveVolumeReset(cv::Volume* volume);

CVAPI(int) cveVolumeGetVisibleBlocks(cv::Volume* volume);
CVAPI(size_t) cveVolumeGetTotalVolumeUnits(cv::Volume* volume);

CVAPI(void) cveVolumeGetBoundingBox(cv::Volume* volume, cv::_OutputArray* bb, int precision);

CVAPI(void) cveVolumeSetEnableGrowth(cv::Volume* volume, bool v);
CVAPI(bool) cveVolumeGetEnableGrowth(cv::Volume* volume);

CVAPI(void) cveRemoveStatisticalOutliers(
	cv::_InputArray* inputCloud,
	cv::_OutputArray* outputCloud,
	int meanK,
	double stddevMulThresh,
	cv::_OutputArray* keptIndices);
CVAPI(void) cveRemoveRadiusOutliers(
	cv::_InputArray* inputCloud,
	cv::_OutputArray* outputCloud,
	double radius,
	int minNeighbors,
	cv::_OutputArray* keptIndices);
CVAPI(void) cveOrientNormals(cv::_InputArray* inputCloud, cv::_InputOutputArray* normals, cv::Point3f* viewpoint);
CVAPI(void) cveOrientNormalsConsistent(cv::_InputArray* inputCloud, cv::_InputOutputArray* normals, int k);
CVAPI(float) cveEstimateMedianSpacing(cv::_InputArray* inputCloud);
CVAPI(void) cveCreateMeshBPA(
	cv::_InputArray* inputCloud,
	cv::_InputArray* normals,
	cv::_OutputArray* vertices,
	cv::_OutputArray* triangles,
	cv::_InputArray* radii);
CVAPI(void) cveBoundingBox3D(cv::_InputArray* inputCloud, cv::_OutputArray* minBound, cv::_OutputArray* maxBound);
CVAPI(void) cveOrientedBoundingBox3D(
	cv::_InputArray* inputCloud,
	cv::_OutputArray* center,
	cv::_OutputArray* axes,
	cv::_OutputArray* halfExtents);
CVAPI(double) cveApproxEnclosingSphere3D(cv::_InputArray* inputCloud, cv::_OutputArray* center);

CVAPI(void) cveGetGaussianSplatPlyPropNames(std::vector<cv::String>* names);
CVAPI(void) cveDecodeGaussianSplats(cv::_InputArray* attributes, cv::_OutputArray* splats);
CVAPI(void) cveDecodeGaussianSplatsPacked(cv::_InputArray* buf, cv::_OutputArray* splats);
CVAPI(void) cveLoadGaussianSplats(cv::String* filename, cv::_OutputArray* splats, std::vector<cv::String>* plyProperties);

CVAPI(void) cveTriangleRasterize(
	cv::_InputArray* vertices,
	cv::_InputArray* indices,
	cv::_InputArray* colors,
	cv::_InputOutputArray* colorBuf,
	cv::_InputOutputArray* depthBuf,
	cv::_InputArray* world2cam,
	double fovY,
	double zNear,
	double zFar,
	int shadingType,
	int cullingMode,
	int glCompatibleMode);
CVAPI(void) cveTriangleRasterizeDepth(
	cv::_InputArray* vertices,
	cv::_InputArray* indices,
	cv::_InputOutputArray* depthBuf,
	cv::_InputArray* world2cam,
	double fovY,
	double zNear,
	double zFar,
	int shadingType,
	int cullingMode,
	int glCompatibleMode);
CVAPI(void) cveTriangleRasterizeColor(
	cv::_InputArray* vertices,
	cv::_InputArray* indices,
	cv::_InputArray* colors,
	cv::_InputOutputArray* colorBuf,
	cv::_InputArray* world2cam,
	double fovY,
	double zNear,
	double zFar,
	int shadingType,
	int cullingMode,
	int glCompatibleMode);

CVAPI(cv::Odometry*) cveOdometryCreate2(int odometryType, cv::OdometrySettings* settings, int algoType);
CVAPI(void) cveOdometryPrepareFrame(cv::Odometry* odometry, cv::OdometryFrame* frame);
CVAPI(void) cveOdometryPrepareFrames(cv::Odometry* odometry, cv::OdometryFrame* srcFrame, cv::OdometryFrame* dstFrame);
CVAPI(bool) cveOdometryComputeFrames(cv::Odometry* odometry, cv::OdometryFrame* srcFrame, cv::OdometryFrame* dstFrame, cv::_OutputArray* rt);
CVAPI(cv::OdometrySettings*) cveOdometrySettingsCreate();
CVAPI(void) cveOdometrySettingsRelease(cv::OdometrySettings** settings);
CVAPI(void) cveOdometrySettingsSetCameraMatrix(cv::OdometrySettings* settings, cv::_InputArray* val);
CVAPI(void) cveOdometrySettingsGetCameraMatrix(cv::OdometrySettings* settings, cv::_OutputArray* val);
CVAPI(void) cveOdometrySettingsSetIterCounts(cv::OdometrySettings* settings, std::vector<int>* val);
CVAPI(void) cveOdometrySettingsGetIterCounts(cv::OdometrySettings* settings, std::vector<int>* val);
CVAPI(void) cveOdometrySettingsSetMinGradientMagnitudes(cv::OdometrySettings* settings, std::vector<float>* val);
CVAPI(void) cveOdometrySettingsGetMinGradientMagnitudes(cv::OdometrySettings* settings, std::vector<float>* val);
CVAPI(int) cveOdometrySettingsGetNormalMethod(cv::OdometrySettings* settings);
CVAPI(void) cveOdometrySettingsSetNormalMethod(cv::OdometrySettings* settings, int val);
CVAPI(bool) cveOctreeInsertPoint(cv::Octree* octree, cv::Point3f* point, cv::Point3f* color);
CVAPI(bool) cveOctreeIsPointInBound(cv::Octree* octree, cv::Point3f* point);
CVAPI(void) cveOctreeGetPointCloud(cv::Octree* octree, cv::_OutputArray* points, cv::_OutputArray* colors);
CVAPI(int) cveOctreeRadiusNNSearch(cv::Octree* octree, cv::Point3f* query, float radius, cv::_OutputArray* points, cv::_OutputArray* colors, cv::_OutputArray* squareDists);
CVAPI(void) cveOctreeKNNSearch(cv::Octree* octree, cv::Point3f* query, int k, cv::_OutputArray* points, cv::_OutputArray* squareDists);
CVAPI(void) cveFindPlanes(cv::_InputArray* points3d, cv::_InputArray* normals, cv::_OutputArray* mask, cv::_OutputArray* planeCoefficients, int blockSize, int minSize, double threshold, double sensorErrorA, double sensorErrorB, double sensorErrorC);
CVAPI(void) cveRgbdNormalsGetK(cv::RgbdNormals* rgbdNormals, cv::_OutputArray* val);
CVAPI(void) cveRgbdNormalsSetK(cv::RgbdNormals* rgbdNormals, cv::_InputArray* val);
CVAPI(cv::slam::OdometryParams*) cveOdometryParamsCreate();
CVAPI(void) cveOdometryParamsRelease(cv::slam::OdometryParams** params);
CVAPI(cv::slam::VisualOdometry*) cveVisualOdometryCreate(cv::Feature2D* detector, cv::DescriptorMatcher* matcher, cv::_InputArray* cameraMatrix, cv::_InputArray* distCoeffs, cv::slam::OdometryParams* params, cv::Ptr<cv::slam::VisualOdometry>** sharedPtr);
CVAPI(void) cveVisualOdometryRelease(cv::Ptr<cv::slam::VisualOdometry>** sharedPtr);
CVAPI(bool) cveVisualOdometryProcessFrame(cv::slam::VisualOdometry* odometry, cv::_InputArray* image);
CVAPI(void) cveVisualOdometryReset(cv::slam::VisualOdometry* odometry);
CVAPI(int) cveVisualOdometryGetState(cv::slam::VisualOdometry* odometry);
CVAPI(int) cveVisualOdometryGetNumKeyframes(cv::slam::VisualOdometry* odometry);
CVAPI(int) cveVisualOdometryGetNumMapPoints(cv::slam::VisualOdometry* odometry);
CVAPI(void) cveVisualOdometryGetLastPose(cv::slam::VisualOdometry* odometry, cv::_OutputArray* pose);
CVAPI(void) cveVisualOdometryGetTrajectory(cv::slam::VisualOdometry* odometry, std::vector<cv::Mat>* poses);
CVAPI(void) cveVisualOdometryGetMapPoints(cv::slam::VisualOdometry* odometry, std::vector<cv::Point3f>* points);
CVAPI(void) cveVisualOdometryGetParams(cv::slam::VisualOdometry* odometry, cv::slam::OdometryParams* params);
CVAPI(void) cveVisualOdometrySetParams(cv::slam::VisualOdometry* odometry, cv::slam::OdometryParams* params);
CVAPI(int) cveOctreeDeletePoint(cv::Octree* octree, cv::Point3f* point, int pointCount, cv::Point3f* placeholder);
CVAPI(int) cveRgbdNormalsGetDepth(cv::RgbdNormals* rgbdNormals);
CVAPI(int) cveRgbdNormalsGetMethod(cv::RgbdNormals* rgbdNormals);

#endif
