//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#include "ptcloud_c.h"

void cveLoadPointCloud(cv::String* filename, cv::_OutputArray* vertices, cv::_OutputArray* normals, cv::_OutputArray* rgb)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		cv::loadPointCloud(
			*filename,
			*vertices,
			normals ? *normals : static_cast<cv::OutputArray>(cv::noArray()),
			rgb ? *rgb : static_cast<cv::OutputArray>(cv::noArray())
		);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveSavePointCloud(cv::String* filename, cv::_InputArray* vertices, cv::_InputArray* normals, cv::_InputArray* rgb)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		cv::savePointCloud(
			*filename,
			*vertices,
			normals ? *normals : static_cast<cv::InputArray>(cv::noArray()),
			rgb ? *rgb : static_cast<cv::InputArray>(cv::noArray())
		);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveLoadMesh(
	cv::String* filename,
	cv::_OutputArray* vertices,
	cv::_OutputArray* indices,
	cv::_OutputArray* normals,
	cv::_OutputArray* colors,
	cv::_OutputArray* texCoords)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		cv::loadMesh(
			*filename,
			*vertices,
			*indices,
			normals ? *normals : static_cast<cv::OutputArray>(cv::noArray()),
			colors ? *colors : static_cast<cv::OutputArray>(cv::noArray()),
			texCoords ? *texCoords : static_cast<cv::OutputArray>(cv::noArray()));
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveSaveMesh(
	cv::String* filename,
	cv::_InputArray* vertices,
	cv::_InputArray* indices,
	cv::_InputArray* normals,
	cv::_InputArray* colors,
	cv::_InputArray* texCoords)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		cv::saveMesh(
			*filename,
			*vertices,
			*indices,
			normals ? *normals : static_cast<cv::InputArray>(cv::noArray()),
			colors ? *colors : static_cast<cv::InputArray>(cv::noArray()),
			texCoords ? *texCoords : static_cast<cv::InputArray>(cv::noArray())
		);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::Odometry* cveOdometryCreate(int odometryType)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return new cv::Odometry(static_cast<cv::OdometryType>(odometryType));
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveOdometryRelease(cv::Odometry** ptr)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		delete *ptr;
		*ptr = nullptr;
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

bool cveOdometryCompute1(cv::Odometry* odometry, cv::_InputArray* srcFrame, cv::_InputArray* dstFrame, cv::_OutputArray* rt)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return odometry->compute(*srcFrame, *dstFrame, *rt);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

bool cveOdometryCompute2(cv::Odometry* odometry, cv::_InputArray* srcDepthFrame, cv::_InputArray* srcRGBFrame, cv::_InputArray* dstDepthFrame, cv::_InputArray* dstRGBFrame, cv::_OutputArray* rt)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return odometry->compute(*srcDepthFrame, *srcRGBFrame, *dstDepthFrame, *dstRGBFrame, *rt);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

cv::OdometryFrame* cveOdometryFrameCreate(
	cv::_InputArray* depth,
	cv::_InputArray* image,
	cv::_InputArray* mask,
	cv::_InputArray* normals)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return new cv::OdometryFrame(
			depth ? *depth : static_cast<cv::InputArray>(cv::noArray()),
			image ? *image : static_cast<cv::InputArray>(cv::noArray()),
			mask ? *mask : static_cast<cv::InputArray>(cv::noArray()),
			normals ? *normals : static_cast<cv::InputArray>(cv::noArray()));
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveOdometryFrameRelease(cv::OdometryFrame** ptr)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		delete *ptr;
		*ptr = nullptr;
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveOdometryFrameGetImage(cv::OdometryFrame* frame, cv::_OutputArray* image)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		frame->getImage(*image);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveOdometryFrameGetGrayImage(cv::OdometryFrame* frame, cv::_OutputArray* image)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		frame->getGrayImage(*image);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveOdometryFrameGetDepth(cv::OdometryFrame* frame, cv::_OutputArray* depth)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		frame->getDepth(*depth);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveOdometryFrameGetProcessedDepth(cv::OdometryFrame* frame, cv::_OutputArray* depth)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		frame->getProcessedDepth(*depth);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveOdometryFrameGetMask(cv::OdometryFrame* frame, cv::_OutputArray* mask)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		frame->getMask(*mask);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveOdometryFrameGetNormals(cv::OdometryFrame* frame, cv::_OutputArray* normals)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		frame->getNormals(*normals);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
int cveOdometryFrameGetPyramidLevels(cv::OdometryFrame* frame)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return frame->getPyramidLevels();
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveOdometryFrameGetPyramidAt(cv::OdometryFrame* frame, cv::_OutputArray* img, int pyrType, size_t level)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		frame->getPyramidAt(*img, static_cast<cv::OdometryFramePyramidType>(pyrType), level);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::RgbdNormals* cveRgbdNormalsCreate(int rows, int cols, int depth, cv::_InputArray* K, int window_size, int method, cv::Algorithm** algorithm, cv::Ptr<cv::RgbdNormals>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		cv::Ptr<cv::RgbdNormals> ptr = cv::RgbdNormals::create(rows, cols, depth, *K, window_size, 50.f, static_cast<cv::RgbdNormals::RgbdNormalsMethod>(method));
		*sharedPtr = new cv::Ptr<cv::RgbdNormals>(ptr);
		*algorithm = nullptr;
		return ptr.get();
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveRgbdNormalsRelease(cv::Ptr<cv::RgbdNormals>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		delete *sharedPtr;
		*sharedPtr = nullptr;
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveRgbdNormalsApply(cv::RgbdNormals* rgbdNormals, cv::_InputArray* points, cv::_OutputArray* normals)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		rgbdNormals->apply(*points, *normals);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

#ifdef HAVE_OPENCV_PTCLOUD
// Get a continuous row of points from any layout that OpenCV accepts
static void toPoints(const cv::_InputArray& src, cv::Mat& dst)
{
	cv::Mat m = src.getMat();
	CV_Assert(m.total() * m.channels() % 3 == 0);
	if (m.channels() == 1 && m.rows == 3 && m.cols != 3)
		m = m.t();
	dst = (m.isContinuous() ? m : m.clone()).reshape(3, 1);
}

// Find another point in the octree. The distance is at least about a tenth of the size of the cube. Returns 0 if the
// point is not in the octree.
static float findOtherPoint(const cv::Octree* octree, const cv::Point3f& point, cv::Point3f& other)
{
	if (!octree->isPointInBound(point))
		return 0;
	for (float step = static_cast<float>(1 << 30); step > 0.05f; step /= 2)
		for (int sign = -1; sign <= 1; sign += 2)
			if (octree->isPointInBound(point + cv::Point3f(sign * step * 1.1f, 0, 0)))
			{
				other = point + cv::Point3f(sign * step, 0, 0);
				return step;
			}
	return 0;
}

// OpenCV accepts points on the faces of the cube, but puts some of them in the wrong cell, where no search finds them
static bool isInside(const cv::Octree* octree, const cv::Point3f& point)
{
	cv::Point3f other;
	const float step = findOtherPoint(octree, point, other);
	if (step == 0)
		return false;
	const float d = 3e-7f * std::max({ 10 * step, std::abs(point.x), std::abs(point.y), std::abs(point.z) });
	return octree->isPointInBound(point + cv::Point3f(d, d, d)) && octree->isPointInBound(point - cv::Point3f(d, d, d));
}
#endif

cv::Octree* cveOctreeCreate(cv::_InputArray* pointCloud, int maxDepth, double resolution, cv::_InputArray* colors, cv::Ptr<cv::Octree>** sharedPtr, int* pointCount)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		CV_Assert(pointCloud->type() == CV_32FC1 || pointCloud->type() == CV_32FC3);
		cv::Mat points, colorValues;
		toPoints(*pointCloud, points);
		const int count = points.cols;
		CV_Assert(count > 0 && cv::checkRange(points));
		const bool hasColor = colors && !colors->empty();
		if (hasColor)
		{
			CV_Assert(colors->type() == CV_32FC1 || colors->type() == CV_32FC3);
			toPoints(*colors, colorValues);
			CV_Assert(colorValues.cols == count);
		}

		const cv::Point3f* p = points.ptr<cv::Point3f>();
		cv::Point3f minPt = p[0], maxPt = p[0];
		for (int i = 1; i < count; i++)
		{
			minPt = cv::Point3f(std::min(minPt.x, p[i].x), std::min(minPt.y, p[i].y), std::min(minPt.z, p[i].z));
			maxPt = cv::Point3f(std::max(maxPt.x, p[i].x), std::max(maxPt.y, p[i].y), std::max(maxPt.z, p[i].z));
		}
		const double extent = std::max({
			static_cast<double>(maxPt.x) - minPt.x,
			static_cast<double>(maxPt.y) - minPt.y,
			static_cast<double>(maxPt.z) - minPt.z });

		// OpenCV chooses a cube that is too small for most point clouds. So choose the size here, a power of 2 with some
		// room, and let OpenCV create that cube from two corners. A size below 1 doesn't work in OpenCV.
		double size = 1;
		while (size < 2.1 * extent || size < 4 * resolution)
			size *= 2;
		const bool useDepth = maxDepth > 0;
		if (useDepth)
		{
			CV_CheckLE(maxDepth, 30, "The tree is too deep");
			resolution = size / (1 << maxDepth);
		}
		else
			CV_Assert(resolution > 0 && size / resolution <= (1 << 30));
		CV_CheckLE(size, static_cast<double>(1 << 30), "The point cloud is too large");

		// OpenCV rounds the origin down to a multiple of the resolution. With 2 cells per side, there is no room for that.
		// Points on the faces of the cube can end up in the wrong cell, so leave some room there.
		const float margin = static_cast<float>(size / 64);
		cv::Point3f corner = minPt - cv::Point3f(margin, margin, margin);
		if (resolution > size / 4)
			corner.x = static_cast<float>(std::floor(corner.x / resolution) * resolution);
		const std::vector<cv::Point3f> corners = { corner, corner + cv::Point3f(static_cast<float>(size * 0.6), 0, 0) };
		CV_Check(minPt.x, corners[1].x - corners[0].x > size / 2, "The coordinates are too large for the size of the point cloud");
		const cv::Point3f firstColor = hasColor ? colorValues.ptr<cv::Point3f>()[0] : cv::Point3f();

		// Replace the two corners with the first point. OpenCV crashes when the last point is deleted, and mixes up the
		// colors when a point is deleted from a cell with other points. So delete one corner, insert the point, and then
		// delete the other corner, which must be in another cell.
		cv::Ptr<cv::Octree> ptr;
		for (int i = 0; i < 2; i++)
		{
			ptr = hasColor
				? cv::Octree::createWithResolution(resolution, corners, corners)
				: cv::Octree::createWithResolution(resolution, corners);
			CV_Assert(ptr->deletePoint(corners[i]));
			CV_Assert(ptr->insertPoint(p[0], firstColor));
			std::vector<cv::Point3f> cells;
			ptr->getPointCloudByOctree(cells);
			if (cells.size() == 2)
			{
				CV_Assert(ptr->deletePoint(corners[1 - i]));
				break;
			}
			CV_Assert(i == 0);
		}
		for (int i = 1; i < count; i++)
			CV_Assert(ptr->insertPoint(p[i], hasColor ? colorValues.ptr<cv::Point3f>()[i] : cv::Point3f()));

		*pointCount = count;
		*sharedPtr = new cv::Ptr<cv::Octree>(ptr);
		return ptr.get();
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveOctreeRelease(cv::Ptr<cv::Octree>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		delete *sharedPtr;
		*sharedPtr = nullptr;
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDepthTo3d(cv::_InputArray* depth, cv::_InputArray* K, cv::_OutputArray* points3d, cv::_InputArray* mask)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		cv::depthTo3d(*depth, *K, *points3d, mask ? *mask : static_cast<cv::InputArray>(cv::noArray()));
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDepthTo3dSparse(cv::_InputArray* depth, cv::_InputArray* inK, cv::_InputArray* inPoints, cv::_OutputArray* points3d)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		cv::depthTo3dSparse(*depth, *inK, *inPoints, *points3d);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveRescaleDepth(cv::_InputArray* in, int type, cv::_OutputArray* out, double depthFactor)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		cv::rescaleDepth(*in, type, *out, depthFactor);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveRegisterDepth(
	cv::_InputArray* unregisteredCameraMatrix,
	cv::_InputArray* registeredCameraMatrix,
	cv::_InputArray* registeredDistCoeffs,
	cv::_InputArray* Rt,
	cv::_InputArray* unregisteredDepth,
	cv::Size* outputImagePlaneSize,
	cv::_OutputArray* registeredDepth,
	bool depthDilation)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		cv::registerDepth(
			*unregisteredCameraMatrix,
			*registeredCameraMatrix,
			*registeredDistCoeffs,
			*Rt,
			*unregisteredDepth,
			cv::Size(outputImagePlaneSize->width, outputImagePlaneSize->height),
			*registeredDepth,
			depthDilation);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveWarpFrame(
	cv::_InputArray* depth,
	cv::_InputArray* image,
	cv::_InputArray* mask,
	cv::_InputArray* Rt,
	cv::_InputArray* cameraMatrix,
	cv::_OutputArray* warpedDepth,
	cv::_OutputArray* warpedImage,
	cv::_OutputArray* warpedMask)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		cv::warpFrame(
			*depth,
			image ? *image : static_cast<cv::InputArray>(cv::noArray()),
			mask ? *mask : static_cast<cv::InputArray>(cv::noArray()),
			*Rt,
			*cameraMatrix,
			warpedDepth ? *warpedDepth : static_cast<cv::OutputArray>(cv::noArray()),
			warpedImage ? *warpedImage : static_cast<cv::OutputArray>(cv::noArray()),
			warpedMask ? *warpedMask : static_cast<cv::OutputArray>(cv::noArray()));
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//----------------------------------------------------------------------------
// VolumeSettings
//----------------------------------------------------------------------------
cv::VolumeSettings* cveVolumeSettingsCreate(int volumeType)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return new cv::VolumeSettings(static_cast<cv::VolumeType>(volumeType));
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveVolumeSettingsRelease(cv::VolumeSettings** settings)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		delete *settings;
		*settings = nullptr;
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveVolumeSettingsSetIntegrateWidth(cv::VolumeSettings* settings, int val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		settings->setIntegrateWidth(val);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
int cveVolumeSettingsGetIntegrateWidth(cv::VolumeSettings* settings)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return settings->getIntegrateWidth();
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveVolumeSettingsSetIntegrateHeight(cv::VolumeSettings* settings, int val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		settings->setIntegrateHeight(val);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
int cveVolumeSettingsGetIntegrateHeight(cv::VolumeSettings* settings)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return settings->getIntegrateHeight();
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveVolumeSettingsSetRaycastWidth(cv::VolumeSettings* settings, int val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		settings->setRaycastWidth(val);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
int cveVolumeSettingsGetRaycastWidth(cv::VolumeSettings* settings)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return settings->getRaycastWidth();
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveVolumeSettingsSetRaycastHeight(cv::VolumeSettings* settings, int val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		settings->setRaycastHeight(val);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
int cveVolumeSettingsGetRaycastHeight(cv::VolumeSettings* settings)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return settings->getRaycastHeight();
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveVolumeSettingsSetDepthFactor(cv::VolumeSettings* settings, float val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		settings->setDepthFactor(val);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
float cveVolumeSettingsGetDepthFactor(cv::VolumeSettings* settings)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return settings->getDepthFactor();
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveVolumeSettingsSetVoxelSize(cv::VolumeSettings* settings, float val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		settings->setVoxelSize(val);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
float cveVolumeSettingsGetVoxelSize(cv::VolumeSettings* settings)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return settings->getVoxelSize();
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveVolumeSettingsSetTsdfTruncateDistance(cv::VolumeSettings* settings, float val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		settings->setTsdfTruncateDistance(val);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
float cveVolumeSettingsGetTsdfTruncateDistance(cv::VolumeSettings* settings)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return settings->getTsdfTruncateDistance();
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveVolumeSettingsSetMaxDepth(cv::VolumeSettings* settings, float val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		settings->setMaxDepth(val);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
float cveVolumeSettingsGetMaxDepth(cv::VolumeSettings* settings)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return settings->getMaxDepth();
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveVolumeSettingsSetMaxWeight(cv::VolumeSettings* settings, int val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		settings->setMaxWeight(val);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
int cveVolumeSettingsGetMaxWeight(cv::VolumeSettings* settings)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return settings->getMaxWeight();
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveVolumeSettingsSetRaycastStepFactor(cv::VolumeSettings* settings, float val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		settings->setRaycastStepFactor(val);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
float cveVolumeSettingsGetRaycastStepFactor(cv::VolumeSettings* settings)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return settings->getRaycastStepFactor();
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveVolumeSettingsSetVolumePose(cv::VolumeSettings* settings, cv::_InputArray* val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		settings->setVolumePose(*val);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveVolumeSettingsGetVolumePose(cv::VolumeSettings* settings, cv::_OutputArray* val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		settings->getVolumePose(*val);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveVolumeSettingsSetVolumeResolution(cv::VolumeSettings* settings, cv::_InputArray* val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		settings->setVolumeResolution(*val);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveVolumeSettingsGetVolumeResolution(cv::VolumeSettings* settings, cv::_OutputArray* val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		settings->getVolumeResolution(*val);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveVolumeSettingsGetVolumeStrides(cv::VolumeSettings* settings, cv::_OutputArray* val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		settings->getVolumeStrides(*val);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveVolumeSettingsSetCameraIntegrateIntrinsics(cv::VolumeSettings* settings, cv::_InputArray* val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		settings->setCameraIntegrateIntrinsics(*val);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveVolumeSettingsGetCameraIntegrateIntrinsics(cv::VolumeSettings* settings, cv::_OutputArray* val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		settings->getCameraIntegrateIntrinsics(*val);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveVolumeSettingsSetCameraRaycastIntrinsics(cv::VolumeSettings* settings, cv::_InputArray* val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		settings->setCameraRaycastIntrinsics(*val);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveVolumeSettingsGetCameraRaycastIntrinsics(cv::VolumeSettings* settings, cv::_OutputArray* val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		settings->getCameraRaycastIntrinsics(*val);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//----------------------------------------------------------------------------
// Volume
//----------------------------------------------------------------------------
cv::Volume* cveVolumeCreate(int volumeType, cv::VolumeSettings* settings)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return new cv::Volume(static_cast<cv::VolumeType>(volumeType), *settings);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveVolumeRelease(cv::Volume** volume)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		delete *volume;
		*volume = nullptr;
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveVolumeIntegrate(cv::Volume* volume, cv::_InputArray* depth, cv::_InputArray* pose)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		volume->integrate(*depth, *pose);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveVolumeIntegrateColor(cv::Volume* volume, cv::_InputArray* depth, cv::_InputArray* image, cv::_InputArray* pose)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		volume->integrate(*depth, *image, *pose);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveVolumeIntegrateFrame(cv::Volume* volume, cv::OdometryFrame* frame, cv::_InputArray* pose)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		volume->integrate(*frame, *pose);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveVolumeRaycast(
	cv::Volume* volume,
	cv::_InputArray* cameraPose,
	cv::_OutputArray* points,
	cv::_OutputArray* normals)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		volume->raycast(*cameraPose, *points, *normals);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveVolumeRaycastColor(
	cv::Volume* volume,
	cv::_InputArray* cameraPose,
	cv::_OutputArray* points,
	cv::_OutputArray* normals,
	cv::_OutputArray* colors)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		volume->raycast(*cameraPose, *points, *normals, *colors);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveVolumeRaycastEx(
	cv::Volume* volume,
	cv::_InputArray* cameraPose,
	int height,
	int width,
	cv::_InputArray* k,
	cv::_OutputArray* points,
	cv::_OutputArray* normals)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		volume->raycast(*cameraPose, height, width, *k, *points, *normals);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveVolumeRaycastExColor(
	cv::Volume* volume,
	cv::_InputArray* cameraPose,
	int height,
	int width,
	cv::_InputArray* k,
	cv::_OutputArray* points,
	cv::_OutputArray* normals,
	cv::_OutputArray* colors)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		volume->raycast(*cameraPose, height, width, *k, *points, *normals, *colors);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveVolumeFetchNormals(cv::Volume* volume, cv::_InputArray* points, cv::_OutputArray* normals)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		volume->fetchNormals(*points, *normals);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveVolumeFetchPointsNormals(cv::Volume* volume, cv::_OutputArray* points, cv::_OutputArray* normals)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		volume->fetchPointsNormals(*points, *normals);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveVolumeFetchPointsNormalsColors(
	cv::Volume* volume,
	cv::_OutputArray* points,
	cv::_OutputArray* normals,
	cv::_OutputArray* colors)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		volume->fetchPointsNormalsColors(*points, *normals, *colors);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveVolumeReset(cv::Volume* volume)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		volume->reset();
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

int cveVolumeGetVisibleBlocks(cv::Volume* volume)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return volume->getVisibleBlocks();
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
size_t cveVolumeGetTotalVolumeUnits(cv::Volume* volume)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return volume->getTotalVolumeUnits();
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveVolumeGetBoundingBox(cv::Volume* volume, cv::_OutputArray* bb, int precision)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		volume->getBoundingBox(*bb, precision);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveVolumeSetEnableGrowth(cv::Volume* volume, bool v)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		volume->setEnableGrowth(v);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
bool cveVolumeGetEnableGrowth(cv::Volume* volume)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return volume->getEnableGrowth();
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(false)
}
void cveRemoveStatisticalOutliers(
	cv::_InputArray* inputCloud,
	cv::_OutputArray* outputCloud,
	int meanK,
	double stddevMulThresh,
	cv::_OutputArray* keptIndices)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		cv::removeStatisticalOutliers(
			*inputCloud,
			*outputCloud,
			meanK,
			stddevMulThresh,
			keptIndices ? *keptIndices : static_cast<cv::OutputArray>(cv::noArray()));
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveRemoveRadiusOutliers(
	cv::_InputArray* inputCloud,
	cv::_OutputArray* outputCloud,
	double radius,
	int minNeighbors,
	cv::_OutputArray* keptIndices)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		cv::removeRadiusOutliers(
			*inputCloud,
			*outputCloud,
			radius,
			minNeighbors,
			keptIndices ? *keptIndices : static_cast<cv::OutputArray>(cv::noArray()));
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveOrientNormals(cv::_InputArray* inputCloud, cv::_InputOutputArray* normals, cv::Point3f* viewpoint)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		cv::orientNormals(*inputCloud, *normals, *viewpoint);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveOrientNormalsConsistent(cv::_InputArray* inputCloud, cv::_InputOutputArray* normals, int k)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		cv::orientNormalsConsistent(*inputCloud, *normals, k);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
float cveEstimateMedianSpacing(cv::_InputArray* inputCloud)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return cv::estimateMedianSpacing(*inputCloud);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0.0f)
}
void cveCreateMeshBPA(
	cv::_InputArray* inputCloud,
	cv::_InputArray* normals,
	cv::_OutputArray* vertices,
	cv::_OutputArray* triangles,
	cv::_InputArray* radii)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		cv::createMeshBPA(
			*inputCloud,
			*normals,
			*vertices,
			*triangles,
			radii ? *radii : static_cast<cv::InputArray>(cv::noArray()));
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveBoundingBox3D(cv::_InputArray* inputCloud, cv::_OutputArray* minBound, cv::_OutputArray* maxBound)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		cv::boundingBox3D(*inputCloud, *minBound, *maxBound);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveOrientedBoundingBox3D(
	cv::_InputArray* inputCloud,
	cv::_OutputArray* center,
	cv::_OutputArray* axes,
	cv::_OutputArray* halfExtents)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		cv::orientedBoundingBox3D(*inputCloud, *center, *axes, *halfExtents);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
double cveApproxEnclosingSphere3D(cv::_InputArray* inputCloud, cv::_OutputArray* center)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return cv::approxEnclosingSphere3D(*inputCloud, *center);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0.0)
}
void cveGetGaussianSplatPlyPropNames(std::vector<cv::String>* names)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		*names = cv::getGaussianSplatPlyPropNames();
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveDecodeGaussianSplats(cv::_InputArray* attributes, cv::_OutputArray* splats)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		cv::decodeGaussianSplats(*attributes, *splats);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveDecodeGaussianSplatsPacked(cv::_InputArray* buf, cv::_OutputArray* splats)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		cv::decodeGaussianSplatsPacked(*buf, *splats);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveLoadGaussianSplats(cv::String* filename, cv::_OutputArray* splats, std::vector<cv::String>* plyProperties)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		cv::loadGaussianSplats(
			*filename,
			*splats,
			plyProperties ? *plyProperties : std::vector<cv::String>());
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
#ifdef HAVE_OPENCV_PTCLOUD
static cv::TriangleRasterizeSettings cveMakeTriangleRasterizeSettings(int shadingType, int cullingMode, int glCompatibleMode)
{
	cv::TriangleRasterizeSettings settings;
	settings.setShadingType(static_cast<cv::TriangleShadingType>(shadingType));
	settings.setCullingMode(static_cast<cv::TriangleCullingMode>(cullingMode));
	settings.setGlCompatibleMode(static_cast<cv::TriangleGlCompatibleMode>(glCompatibleMode));
	return settings;
}
#endif
void cveTriangleRasterize(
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
	int glCompatibleMode)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		cv::triangleRasterize(
			*vertices,
			*indices,
			colors ? *colors : static_cast<cv::InputArray>(cv::noArray()),
			*colorBuf,
			*depthBuf,
			*world2cam,
			fovY,
			zNear,
			zFar,
			cveMakeTriangleRasterizeSettings(shadingType, cullingMode, glCompatibleMode));
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveTriangleRasterizeDepth(
	cv::_InputArray* vertices,
	cv::_InputArray* indices,
	cv::_InputOutputArray* depthBuf,
	cv::_InputArray* world2cam,
	double fovY,
	double zNear,
	double zFar,
	int shadingType,
	int cullingMode,
	int glCompatibleMode)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		cv::triangleRasterizeDepth(
			*vertices,
			*indices,
			*depthBuf,
			*world2cam,
			fovY,
			zNear,
			zFar,
			cveMakeTriangleRasterizeSettings(shadingType, cullingMode, glCompatibleMode));
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveTriangleRasterizeColor(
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
	int glCompatibleMode)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		cv::triangleRasterizeColor(
			*vertices,
			*indices,
			colors ? *colors : static_cast<cv::InputArray>(cv::noArray()),
			*colorBuf,
			*world2cam,
			fovY,
			zNear,
			zFar,
			cveMakeTriangleRasterizeSettings(shadingType, cullingMode, glCompatibleMode));
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::Odometry* cveOdometryCreate2(int odometryType, cv::OdometrySettings* settings, int algoType)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		if (odometryType != static_cast<int>(cv::OdometryType::DEPTH))
		{
			std::vector<int> iterCounts;
			std::vector<float> minGradients;
			settings->getIterCounts(iterCounts);
			settings->getMinGradientMagnitudes(minGradients);
			CV_CheckEQ(iterCounts.size(), minGradients.size(), "IterCounts and MinGradientMagnitudes need one value for each pyramid level");
		}
		return new cv::Odometry(
			static_cast<cv::OdometryType>(odometryType),
			*settings,
			static_cast<cv::OdometryAlgoType>(algoType));
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveOdometryPrepareFrame(cv::Odometry* odometry, cv::OdometryFrame* frame)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		odometry->prepareFrame(*frame);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveOdometryPrepareFrames(cv::Odometry* odometry, cv::OdometryFrame* srcFrame, cv::OdometryFrame* dstFrame)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		odometry->prepareFrames(*srcFrame, *dstFrame);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

bool cveOdometryComputeFrames(cv::Odometry* odometry, cv::OdometryFrame* srcFrame, cv::OdometryFrame* dstFrame, cv::_OutputArray* rt)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return odometry->compute(*srcFrame, *dstFrame, *rt);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

cv::OdometrySettings* cveOdometrySettingsCreate()
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return new cv::OdometrySettings();
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveOdometrySettingsRelease(cv::OdometrySettings** settings)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		delete *settings;
		*settings = nullptr;
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveOdometrySettingsSetCameraMatrix(cv::OdometrySettings* settings, cv::_InputArray* val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		cv::Mat m;
		val->getMat().convertTo(m, CV_32F);
		settings->setCameraMatrix(m);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveOdometrySettingsGetCameraMatrix(cv::OdometrySettings* settings, cv::_OutputArray* val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		settings->getCameraMatrix(*val);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveOdometrySettingsSetIterCounts(cv::OdometrySettings* settings, std::vector<int>* val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		settings->setIterCounts(*val);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveOdometrySettingsGetIterCounts(cv::OdometrySettings* settings, std::vector<int>* val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		settings->getIterCounts(*val);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveOdometrySettingsSetMinGradientMagnitudes(cv::OdometrySettings* settings, std::vector<float>* val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		settings->setMinGradientMagnitudes(*val);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveOdometrySettingsGetMinGradientMagnitudes(cv::OdometrySettings* settings, std::vector<float>* val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		settings->getMinGradientMagnitudes(*val);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

int cveOdometrySettingsGetNormalMethod(cv::OdometrySettings* settings)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return static_cast<int>(settings->getNormalMethod());
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveOdometrySettingsSetNormalMethod(cv::OdometrySettings* settings, int val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		settings->setNormalMethod(static_cast<cv::RgbdNormals::RgbdNormalsMethod>(val));
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

bool cveOctreeInsertPoint(cv::Octree* octree, cv::Point3f* point, cv::Point3f* color)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return isInside(octree, *point) && octree->insertPoint(*point, *color);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

bool cveOctreeIsPointInBound(cv::Octree* octree, cv::Point3f* point)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return isInside(octree, *point);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

void cveOctreeGetPointCloud(cv::Octree* octree, cv::_OutputArray* points, cv::_OutputArray* colors)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		octree->getPointCloudByOctree(*points, colors ? *colors : static_cast<cv::OutputArray>(cv::noArray()));
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

int cveOctreeRadiusNNSearch(cv::Octree* octree, cv::Point3f* query, float radius, cv::_OutputArray* points, cv::_OutputArray* colors, cv::_OutputArray* squareDists)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		CV_Assert(radius >= 0);
		return octree->radiusNNSearch(
			*query,
			radius,
			*points,
			colors ? *colors : static_cast<cv::OutputArray>(cv::noArray()),
			squareDists ? *squareDists : static_cast<cv::OutputArray>(cv::noArray()));
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveOctreeKNNSearch(cv::Octree* octree, cv::Point3f* query, int k, cv::_OutputArray* points, cv::_OutputArray* squareDists)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		CV_Assert(k > 0);
		octree->KNNSearch(
			*query,
			k,
			*points,
			squareDists ? *squareDists : static_cast<cv::OutputArray>(cv::noArray()));
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveFindPlanes(cv::_InputArray* points3d, cv::_InputArray* normals, cv::_OutputArray* mask, cv::_OutputArray* planeCoefficients, int blockSize, int minSize, double threshold, double sensorErrorA, double sensorErrorB, double sensorErrorC)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		// OpenCV divides by the block size, doesn't compare the sizes, and keeps the old coefficients if there is no plane
		CV_Assert(blockSize > 0);
		CV_Assert(!points3d->empty() && points3d->dims() == 2);
		CV_Assert(!normals || normals->empty() || normals->size() == points3d->size());
		planeCoefficients->release();
		cv::findPlanes(
			*points3d,
			normals ? *normals : static_cast<cv::InputArray>(cv::noArray()),
			*mask,
			*planeCoefficients,
			blockSize,
			minSize,
			threshold,
			sensorErrorA,
			sensorErrorB,
			sensorErrorC);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveRgbdNormalsGetK(cv::RgbdNormals* rgbdNormals, cv::_OutputArray* val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		rgbdNormals->getK(*val);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveRgbdNormalsSetK(cv::RgbdNormals* rgbdNormals, cv::_InputArray* val)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		rgbdNormals->setK(*val);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::slam::OdometryParams* cveOdometryParamsCreate()
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return new cv::slam::OdometryParams();
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveOdometryParamsRelease(cv::slam::OdometryParams** params)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		delete *params;
		*params = nullptr;
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::slam::VisualOdometry* cveVisualOdometryCreate(cv::Feature2D* detector, cv::DescriptorMatcher* matcher, cv::_InputArray* cameraMatrix, cv::_InputArray* distCoeffs, cv::slam::OdometryParams* params, cv::Ptr<cv::slam::VisualOdometry>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		// The caller keeps the detector and the matcher alive
		cv::Ptr<cv::Feature2D> detectorPtr(detector, [](cv::Feature2D*) {});
		cv::Ptr<cv::DescriptorMatcher> matcherPtr(matcher, [](cv::DescriptorMatcher*) {});
		cv::Ptr<cv::slam::VisualOdometry> ptr = cv::slam::VisualOdometry::create(
			detectorPtr,
			matcherPtr,
			*cameraMatrix,
			distCoeffs ? *distCoeffs : static_cast<cv::InputArray>(cv::noArray()),
			params ? *params : cv::slam::OdometryParams());
		*sharedPtr = new cv::Ptr<cv::slam::VisualOdometry>(ptr);
		return ptr.get();
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveVisualOdometryRelease(cv::Ptr<cv::slam::VisualOdometry>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		delete *sharedPtr;
		*sharedPtr = nullptr;
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

bool cveVisualOdometryProcessFrame(cv::slam::VisualOdometry* odometry, cv::_InputArray* image)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return odometry->processFrame(*image);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

void cveVisualOdometryReset(cv::slam::VisualOdometry* odometry)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		odometry->reset();
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

int cveVisualOdometryGetState(cv::slam::VisualOdometry* odometry)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return static_cast<int>(odometry->getState());
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

int cveVisualOdometryGetNumKeyframes(cv::slam::VisualOdometry* odometry)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return odometry->getNumKeyframes();
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

int cveVisualOdometryGetNumMapPoints(cv::slam::VisualOdometry* odometry)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return odometry->getNumMapPoints();
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveVisualOdometryGetLastPose(cv::slam::VisualOdometry* odometry, cv::_OutputArray* pose)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		cv::Mat(odometry->getLastPose()).copyTo(*pose);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveVisualOdometryGetTrajectory(cv::slam::VisualOdometry* odometry, std::vector<cv::Mat>* poses)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		const std::vector<cv::Matx44d>& trajectory = odometry->getTrajectory();
		poses->clear();
		for (size_t i = 0; i < trajectory.size(); i++)
			poses->push_back(cv::Mat(trajectory[i], true));
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveVisualOdometryGetMapPoints(cv::slam::VisualOdometry* odometry, std::vector<cv::Point3f>* points)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		points->clear();
		for (const cv::slam::MapPoint* p : odometry->getMap().mapPoints())
			if (p && !p->bad)
				points->push_back(cv::Point3f(p->pos));
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveVisualOdometryGetParams(cv::slam::VisualOdometry* odometry, cv::slam::OdometryParams* params)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		*params = odometry->getParams();
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveVisualOdometrySetParams(cv::slam::VisualOdometry* odometry, cv::slam::OdometryParams* params)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		odometry->setParams(*params);
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

int cveOctreeDeletePoint(cv::Octree* octree, cv::Point3f* point, int pointCount, cv::Point3f* placeholder)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		cv::Point3f other;
		const float step = findOtherPoint(octree, *point, other);
		if (step == 0)
			return 0;

		// Count the equal points first, because OpenCV doesn't tell how many it deletes. Its search can miss points at
		// the corners of a cell if the radius is close to the rounding error.
		const float radius = 1e-5f * std::max({ step, std::abs(point->x), std::abs(point->y), std::abs(point->z) });
		std::vector<cv::Point3f> nearby;
		octree->radiusNNSearch(*point, radius, nearby);
		int count = 0;
		for (const cv::Point3f& p : nearby)
			if (std::abs(p.x - point->x) < 1e-9f && std::abs(p.y - point->y) < 1e-9f && std::abs(p.z - point->z) < 1e-9f)
				count++;
		if (count == 0)
			return 0;
		if (count >= pointCount)
		{
			// OpenCV crashes when the last point is deleted, so leave another one in the tree
			CV_Assert(octree->insertPoint(other));
			*placeholder = other;
		}
		return octree->deletePoint(*point) ? count : 0;
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

int cveRgbdNormalsGetDepth(cv::RgbdNormals* rgbdNormals)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return rgbdNormals->getDepth();
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

int cveRgbdNormalsGetMethod(cv::RgbdNormals* rgbdNormals)
{
	try
	{
#ifdef HAVE_OPENCV_PTCLOUD
		return static_cast<int>(rgbdNormals->getMethod());
#else
		throw_no_ptcloud();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
