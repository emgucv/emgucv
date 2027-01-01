//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#pragma once
#ifndef EMGU_HIGHGUI_C_H
#define EMGU_HIGHGUI_C_H
#include "opencv2/core/cvdef.h"
#include "opencv2/core.hpp"
#include "cvapi_compat.h"
#include "emgu_c.h"

#ifdef HAVE_OPENCV_HIGHGUI
//#include "opencv2/highgui/highgui_c.h"
#include "opencv2/highgui/highgui.hpp"
#else
static inline CV_NORETURN void throw_no_highgui() { CV_Error(cv::Error::StsBadFunc, "The library is compiled without highgui support. To use this module, please switch to the full Emgu CV runtime."); }
#endif


CVAPI(void) cveImshow(cv::String* winname, cv::_InputArray* mat);
CVAPI(void) cveNamedWindow(cv::String* winname, int flags);
CVAPI(void) cveSetWindowProperty(cv::String* winname, int propId, double propValue);
CVAPI(void) cveSetWindowTitle(cv::String* winname, cv::String* title);
CVAPI(double) cveGetWindowProperty(cv::String* winname, int propId);
CVAPI(void) cveDestroyWindow(cv::String* winname);
CVAPI(void) cveDestroyAllWindows();
CVAPI(int) cveWaitKey(int delay);
CVAPI(int) cvePollKey();

CVAPI(void) cveSelectROI(
	cv::String* windowName,
	cv::_InputArray* img,
	bool showCrosshair,
	bool fromCenter,
	cv::Rect* roi);

CVAPI(void) cveSelectROIs(
	cv::String* windowName,
	cv::_InputArray* img,
	std::vector< cv::Rect >* boundingBoxes,
	bool showCrosshair,
	bool fromCenter);

// The callbacks must not throw: an exception can not pass through the native window code.
typedef void (*CvMouseEventCallback)(int event, int x, int y, int flags, void* userData);
typedef void (*CvTrackbarChangeCallback)(int pos, void* userData);

CVAPI(void) cveMoveWindow(cv::String* winname, int x, int y);
CVAPI(void) cveResizeWindow(cv::String* winname, int width, int height);
CVAPI(void) cveGetWindowImageRect(cv::String* winname, cv::Rect* rect);
CVAPI(int) cveWaitKeyEx(int delay);
CVAPI(void) cveCurrentUIFramework(cv::String* framework);
CVAPI(void) cveSetMouseCallback(cv::String* winname, CvMouseEventCallback onMouse, void* userData);
CVAPI(int) cveGetMouseWheelDelta(int flags);
CVAPI(bool) cveCreateTrackbar(cv::String* trackbarName, cv::String* winname, int count, CvTrackbarChangeCallback onChange, void* userData);
CVAPI(int) cveGetTrackbarPos(cv::String* trackbarName, cv::String* winname);
CVAPI(void) cveSetTrackbarPos(cv::String* trackbarName, cv::String* winname, int pos);
CVAPI(void) cveSetTrackbarMax(cv::String* trackbarName, cv::String* winname, int maxVal);
CVAPI(void) cveSetTrackbarMin(cv::String* trackbarName, cv::String* winname, int minVal);
#endif