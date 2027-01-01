//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#include "dnn_objdetect_c.h"

cv::dnn_objdetect::InferBbox* cveInferBboxCreate(cv::Mat* deltaBbox, cv::Mat* classScores, cv::Mat* confScores)
{
	try
	{
#ifdef HAVE_OPENCV_DNN_OBJDETECT
		// OpenCV reads these sizes without any check
		const int grid = 23, anchors = 9, classes = 20;
		CV_Assert(deltaBbox->type() == CV_32FC1 && deltaBbox->dims == 3 && deltaBbox->size[0] == grid
			&& deltaBbox->size[1] == grid && deltaBbox->size[2] == anchors * 4);
		CV_Assert(classScores->type() == CV_32FC1 && classScores->dims == 2
			&& classScores->rows == grid * grid * anchors && classScores->cols == classes);
		CV_Assert(confScores->type() == CV_32FC1 && confScores->dims == 3 && confScores->size[0] == grid
			&& confScores->size[1] == grid && confScores->size[2] == anchors);
		return new cv::dnn_objdetect::InferBbox(*deltaBbox, *classScores, *confScores);
#else
		throw_no_dnn_objdetect();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveInferBboxFilter(cv::dnn_objdetect::InferBbox* inferBbox, double thresh, std::vector<cv::Rect>* boxes, std::vector<int>* classIds, std::vector<cv::String>* labels, std::vector<float>* scores)
{
	try
	{
#ifdef HAVE_OPENCV_DNN_OBJDETECT
		// OpenCV adds to the detections of the previous call
		inferBbox->detections.clear();
		inferBbox->filter(thresh);
		boxes->clear();
		classIds->clear();
		labels->clear();
		scores->clear();
		for (size_t i = 0; i < inferBbox->detections.size(); i++)
		{
			const cv::dnn_objdetect::object& d = inferBbox->detections[i];
			boxes->push_back(cv::Rect(cv::Point(d.xmin, d.ymin), cv::Point(d.xmax, d.ymax)));
			classIds->push_back((int)d.class_idx);
			labels->push_back(d.label_name);
			scores->push_back((float)d.class_prob);
		}
#else
		throw_no_dnn_objdetect();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveInferBboxRelease(cv::dnn_objdetect::InferBbox** inferBbox)
{
	try
	{
#ifdef HAVE_OPENCV_DNN_OBJDETECT
		delete* inferBbox;
		*inferBbox = 0;
#else
		throw_no_dnn_objdetect();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
