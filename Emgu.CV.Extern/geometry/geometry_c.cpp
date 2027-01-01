//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#include "geometry_c.h"

void cveMoments(cv::_InputArray* arr, bool binaryImage, cv::Moments* moments)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		cv::Moments m = cv::moments(*arr, binaryImage);
		memcpy(moments, &m, sizeof(cv::Moments));
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveHuMoments(cv::Moments* moments, cv::_OutputArray* hu)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		cv::HuMoments(*moments, *hu);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveHuMoments2(cv::Moments* moments, double* hu)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		double hu_m[7];
		cv::HuMoments(*moments, hu_m);
		memcpy(hu, hu_m, sizeof(double) * 7);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
double cveMatchShapes(cv::_InputArray* contour1, cv::_InputArray* contour2, int method, double parameter)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		return cv::matchShapes(*contour1, *contour2, method, parameter);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveGetAffineTransform(cv::_InputArray* src, cv::_InputArray* dst, cv::Mat* affine)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		cv::Mat result = cv::getAffineTransform(*src, *dst);
		cv::swap(result, *affine);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveGetPerspectiveTransform(cv::_InputArray* src, cv::_InputArray* dst, cv::Mat* perspective)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		cv::Mat result = cv::getPerspectiveTransform(*src, *dst);
		cv::swap(result, *perspective);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveInvertAffineTransform(cv::_InputArray* m, cv::_OutputArray* im)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		cv::invertAffineTransform(*m, *im);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveGetRotationMatrix2D(cv::Point2f* center, double angle, double scale, cv::_OutputArray* rotationMatrix2D)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		cv::Mat r = cv::getRotationMatrix2D(*center, angle, scale);
		if (rotationMatrix2D->empty() || r.type() == rotationMatrix2D->type())
			r.copyTo(*rotationMatrix2D);
		else
			r.convertTo(*rotationMatrix2D, rotationMatrix2D->type());
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

double cvePointPolygonTest(cv::_InputArray* contour, cv::Point2f* pt, bool measureDist)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		return cv::pointPolygonTest(*contour, *pt, measureDist);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
double cveContourArea(cv::_InputArray* contour, bool oriented)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		return cv::contourArea(*contour, oriented);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
bool cveIsContourConvex(cv::_InputArray* contour)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		return cv::isContourConvex(*contour);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(false)
}
float cveIntersectConvexConvex(cv::_InputArray* p1, cv::_InputArray* p2, cv::_OutputArray* p12, bool handleNested)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		return cv::intersectConvexConvex(*p1, *p2, *p12, handleNested);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveBoundingRectangle(cv::_InputArray* points, cv::Rect* boundingRect)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		cv::Rect rect = cv::boundingRect(*points);
		boundingRect->x = rect.x;
		boundingRect->y = rect.y;
		boundingRect->width = rect.width;
		boundingRect->height = rect.height;
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
double cveArcLength(cv::_InputArray* curve, bool closed)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		return cv::arcLength(*curve, closed);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveMinAreaRect(cv::_InputArray* points, cv::RotatedRect* box)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		cv::RotatedRect rr = cv::minAreaRect(*points);
		box->center = rr.center;
		box->size = rr.size;
		box->angle = rr.angle;
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveBoxPoints(cv::RotatedRect* box, cv::_OutputArray* points)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		cv::boxPoints(*box, *points);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
double cveMinEnclosingTriangle(cv::_InputArray* points, cv::_OutputArray* triangle)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		return cv::minEnclosingTriangle(*points, *triangle);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveMinEnclosingCircle(cv::_InputArray* points, cv::Point2f* center, float* radius)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		cv::Point2f c; float r;
		cv::minEnclosingCircle(*points, c, r);
		center->x = c.x;
		center->y = c.y;
		*radius = r;
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveFitEllipse(cv::_InputArray* points, cv::RotatedRect* box)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		cv::RotatedRect rect = cv::fitEllipse(*points);
		box->center = rect.center;
		box->size = rect.size;
		box->angle = rect.angle;
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveFitEllipseAMS(cv::_InputArray* points, cv::RotatedRect* box)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		cv::RotatedRect rect = cv::fitEllipseAMS(*points);
		box->center = rect.center;
		box->size = rect.size;
		box->angle = rect.angle;
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveFitEllipseDirect(cv::_InputArray* points, cv::RotatedRect* box)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		cv::RotatedRect rect = cv::fitEllipseDirect(*points);
		box->center = rect.center;
		box->size = rect.size;
		box->angle = rect.angle;
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveGetClosestEllipsePoints(cv::RotatedRect* ellipseParams, cv::_InputArray* points, cv::_OutputArray* closestPts)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		cv::getClosestEllipsePoints(*ellipseParams, *points, *closestPts);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveFitLine(cv::_InputArray* points, cv::_OutputArray* line, int distType, double param, double reps, double aeps)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		cv::fitLine(*points, *line, distType, param, reps, aeps);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
int cveRotatedRectangleIntersection(cv::RotatedRect* rect1, cv::RotatedRect* rect2, cv::_OutputArray* intersectingRegion)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		return cv::rotatedRectangleIntersection(*rect1, *rect2, *intersectingRegion);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveApproxPolyDP(cv::_InputArray* curve, cv::_OutputArray* approxCurve, double epsilon, bool closed)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		cv::approxPolyDP(*curve, *approxCurve, epsilon, closed);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveApproxPolyN(cv::_InputArray* curve, cv::_OutputArray* approxCurve, int nsides, float epsilonPercentage, bool ensureConvex)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		cv::approxPolyN(*curve, *approxCurve, nsides, epsilonPercentage, ensureConvex);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveConvexHull(cv::_InputArray* points, cv::_OutputArray* hull, bool clockwise, bool returnPoints)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		cv::convexHull(*points, *hull, clockwise, returnPoints);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveConvexityDefects(cv::_InputArray* contour, cv::_InputArray* convexhull, cv::_OutputArray* convexityDefects)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		cv::convexityDefects(*contour, *convexhull, *convexityDefects);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//Subdiv2D
cv::Subdiv2D* cveSubdiv2DCreate(cv::Rect* rect)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		return new cv::Subdiv2D(*rect);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveSubdiv2DRelease(cv::Subdiv2D** subdiv)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		delete* subdiv;
		*subdiv = 0;
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveSubdiv2DInsertMulti(cv::Subdiv2D* subdiv, std::vector<cv::Point2f>* points)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		subdiv->insert(*points);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
int cveSubdiv2DInsertSingle(cv::Subdiv2D* subdiv, cv::Point2f* pt)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		return subdiv->insert(*pt);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveSubdiv2DGetTriangleList(cv::Subdiv2D* subdiv, std::vector<cv::Vec6f>* triangleList)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		subdiv->getTriangleList(*triangleList);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveSubdiv2DGetVoronoiFacetList(cv::Subdiv2D* subdiv, std::vector<int>* idx, std::vector< std::vector< cv::Point2f> >* facetList, std::vector< cv::Point2f >* facetCenters)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		subdiv->getVoronoiFacetList(*idx, *facetList, *facetCenters);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
int cveSubdiv2DFindNearest(cv::Subdiv2D* subdiv, cv::Point2f* pt, cv::Point2f* nearestPt)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		cv::Point2f np;
		int result = subdiv->findNearest(*pt, &np);
		*nearestPt = np;
		return result;
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
int cveSubdiv2DLocate(cv::Subdiv2D* subdiv, cv::Point2f* pt, int* edge, int* vertex)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		int e = 0, v = 0;
		int result = subdiv->locate(*pt, e, v);
		*edge = e;
		*vertex = v;
		return result;
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(-2) // cv::Subdiv2D::PTLOC_ERROR
}

cv::SACSegmentation* cveSACSegmentationCreate(int modelType, double threshold, int maxIterations, cv::Ptr<cv::SACSegmentation>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		cv::Ptr<cv::SACSegmentation> ptr = cv::SACSegmentation::create(
			static_cast<cv::SacModelType>(modelType), cv::SAC_METHOD_RANSAC, threshold, maxIterations);
		*sharedPtr = new cv::Ptr<cv::SACSegmentation>(ptr);
		return ptr.get();
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveSACSegmentationRelease(cv::Ptr<cv::SACSegmentation>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		delete *sharedPtr;
		*sharedPtr = nullptr;
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

int cveSACSegmentationSegment(cv::SACSegmentation* sac, cv::_InputArray* inputPts, cv::_OutputArray* labels, cv::_OutputArray* modelsCoefficients)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		CV_Assert(!inputPts->empty());
		// For a sphere, OpenCV adds its radius limits to the constraint and leaves them there. This breaks the later calls
		// with other limits or another model.
		struct RestoreConstraint
		{
			cv::SACSegmentation* sac;
			cv::SACSegmentation::ModelConstraintFunction constraint;
			~RestoreConstraint() { sac->setCustomModelConstraints(constraint); }
		} restore = { sac, sac->getCustomModelConstraints() };
		return sac->segment(
			*inputPts,
			*labels,
			modelsCoefficients ? *modelsCoefficients : static_cast<cv::OutputArray>(cv::noArray()));
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

int cveSACSegmentationGetModelType(cv::SACSegmentation* sac)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		return static_cast<int>(sac->getSacModelType());
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveSACSegmentationSetModelType(cv::SACSegmentation* sac, int modelType)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		sac->setSacModelType(static_cast<cv::SacModelType>(modelType));
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveSACSegmentationGetRadiusLimits(cv::SACSegmentation* sac, double* radiusMin, double* radiusMax)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		sac->getRadiusLimits(*radiusMin, *radiusMax);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveSACSegmentationSetRadiusLimits(cv::SACSegmentation* sac, double radiusMin, double radiusMax)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		sac->setRadiusLimits(radiusMin, radiusMax);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

bool cveSACSegmentationGetParallel(cv::SACSegmentation* sac)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		return sac->isParallel();
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

void cveSACSegmentationSetParallel(cv::SACSegmentation* sac, bool isParallel)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		sac->setParallel(isParallel);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::RegionGrowing3D* cveRegionGrowing3DCreate(cv::Ptr<cv::RegionGrowing3D>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		cv::Ptr<cv::RegionGrowing3D> ptr = cv::RegionGrowing3D::create();
		*sharedPtr = new cv::Ptr<cv::RegionGrowing3D>(ptr);
		return ptr.get();
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveRegionGrowing3DRelease(cv::Ptr<cv::RegionGrowing3D>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		delete *sharedPtr;
		*sharedPtr = nullptr;
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

int cveRegionGrowing3DSegment(cv::RegionGrowing3D* regionGrowing, std::vector< std::vector<int> >* regionsIdx, cv::_OutputArray* labels, cv::_InputArray* inputPts, cv::_InputArray* normals, cv::_InputArray* nnIdx)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		const size_t values = inputPts->total() * inputPts->channels();
		CV_Assert(values > 0 && values % 3 == 0);
		const int count = static_cast<int>(values / 3);

		// OpenCV uses the indexes of the neighbors and seeds without any check
		std::vector<cv::Mat> neighbors;
		nnIdx->getMatVector(neighbors);
		CV_Assert(static_cast<int>(neighbors.size()) == count);
		for (int i = 0; i < count; i++)
		{
			const cv::Mat& row = neighbors[i];
			CV_Assert(row.type() == CV_32SC1 && (row.empty() || row.rows == 1));
			for (int j = 1; j < row.cols; j++)
			{
				const int idx = row.ptr<int>()[j];
				if (idx < 0)
					break;
				CV_Assert(idx < count);
			}
		}
		cv::Mat seeds, curvatures;
		regionGrowing->getSeeds(seeds);
		regionGrowing->getCurvatures(curvatures);
		for (int i = 0; i < static_cast<int>(seeds.total()); i++)
		{
			const int idx = seeds.ptr<int>()[i];
			CV_Assert(idx >= 0 && idx < count);
		}
		if (seeds.empty() && curvatures.empty())
		{
			// The same seeds that OpenCV uses, but it never releases them
			seeds.create(1, count, CV_32S);
			for (int i = 0; i < count; i++)
				seeds.ptr<int>()[i] = i;
		}

		// OpenCV keeps the seeds that it has chosen and uses them for the next point cloud, so each call gets a new object
		cv::Ptr<cv::RegionGrowing3D> rg = cv::RegionGrowing3D::create();
		rg->setMinSize(regionGrowing->getMinSize());
		rg->setMaxSize(regionGrowing->getMaxSize());
		rg->setSmoothModeFlag(regionGrowing->getSmoothModeFlag());
		rg->setSmoothnessThreshold(regionGrowing->getSmoothnessThreshold());
		rg->setCurvatureThreshold(regionGrowing->getCurvatureThreshold());
		rg->setMaxNumberOfNeighbors(regionGrowing->getMaxNumberOfNeighbors());
		rg->setNumberOfRegions(regionGrowing->getNumberOfRegions());
		rg->setNeedSort(regionGrowing->getNeedSort());
		if (!seeds.empty())
			rg->setSeeds(seeds);
		if (!curvatures.empty())
			rg->setCurvatures(curvatures);
		return rg->segment(*regionsIdx, *labels, *inputPts, *normals, neighbors);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveRegionGrowing3DSetSeeds(cv::RegionGrowing3D* regionGrowing, cv::_InputArray* seeds)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		// A copy, because OpenCV only keeps a reference
		cv::Mat m = seeds->getMat().clone();
		CV_Assert(!m.empty() && m.type() == CV_32SC1);
		regionGrowing->setSeeds(m);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveRegionGrowing3DSetCurvatures(cv::RegionGrowing3D* regionGrowing, cv::_InputArray* curvatures)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		cv::Mat m;
		curvatures->getMat().convertTo(m, CV_32F);
		CV_Assert(!m.empty() && m.channels() == 1);
		regionGrowing->setCurvatures(m);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

int cveVoxelGridSampling(cv::_OutputArray* sampledPointFlags, cv::_InputArray* inputPts, float length, float width, float height)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		CV_Assert(!inputPts->empty() && inputPts->depth() == CV_32F);
		cv::Mat points = inputPts->getMat();
		CV_Assert(points.total() * points.channels() % 3 == 0 && cv::checkRange(points));
		if (points.channels() == 1 && points.rows == 3 && points.cols != 3)
			points = points.t();
		cv::Mat extended = (points.isContinuous() ? points : points.clone()).reshape(3, static_cast<int>(points.total() * points.channels() / 3)).clone();
		const int count = extended.rows;

		// OpenCV puts points on the far side of the grid in the same cell as points on the near side. An extra point
		// outside the grid prevents this.
		cv::Point3f corner = extended.at<cv::Point3f>(0);
		for (int i = 1; i < count; i++)
		{
			const cv::Point3f& p = extended.at<cv::Point3f>(i);
			corner = cv::Point3f(std::max(corner.x, p.x), std::max(corner.y, p.y), std::max(corner.z, p.z));
		}
		extended.push_back(corner + cv::Point3f(length, width, height));

		cv::Mat flags;
		const int sampled = cv::voxelGridSampling(flags, extended, length, width, height);
		(flags.rows == 1 ? flags.colRange(0, count) : flags.rowRange(0, count)).copyTo(*sampledPointFlags);
		return sampled - 1;
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveRandomSampling(cv::_OutputArray* sampledPts, cv::_InputArray* inputPts, int sampledPtsSize, cv::RNG* rng)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		cv::randomSampling(*sampledPts, *inputPts, sampledPtsSize, rng);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveRandomSampling2(cv::_OutputArray* sampledPts, cv::_InputArray* inputPts, float sampledScale, cv::RNG* rng)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		cv::randomSampling(*sampledPts, *inputPts, sampledScale, rng);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

int cveFarthestPointSampling(cv::_OutputArray* sampledPointFlags, cv::_InputArray* inputPts, int sampledPtsSize, float distLowerLimit, cv::RNG* rng)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		return cv::farthestPointSampling(*sampledPointFlags, *inputPts, sampledPtsSize, distLowerLimit, rng);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

int cveFarthestPointSampling2(cv::_OutputArray* sampledPointFlags, cv::_InputArray* inputPts, float sampledScale, float distLowerLimit, cv::RNG* rng)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		return cv::farthestPointSampling(*sampledPointFlags, *inputPts, sampledScale, distLowerLimit, rng);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveNormalEstimate(cv::_OutputArray* normals, cv::_OutputArray* curvatures, cv::_InputArray* inputPts, cv::_InputArray* nnIdx, int maxNeighborNum)
{
	try
	{
#ifdef HAVE_OPENCV_GEOMETRY
		cv::normalEstimate(
			*normals,
			*curvatures,
			*inputPts,
			nnIdx ? *nnIdx : static_cast<cv::InputArrayOfArrays>(cv::noArray()),
			maxNeighborNum);
#else
		throw_no_geometry();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
