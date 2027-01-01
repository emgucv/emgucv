//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#pragma once
#ifndef EMGU_TEXT_C_H
#define EMGU_TEXT_C_H

#include "opencv2/opencv_modules.hpp"
#include "opencv2/core.hpp"
#include "cvapi_compat.h"
#include "emgu_error.h"

#ifdef HAVE_OPENCV_TEXT
#include "opencv2/text.hpp"
#else

static inline CV_NORETURN void throw_no_text() { CV_Error(cv::Error::StsBadFunc, "The library is compiled without Text support. To use this module, please switch to the full Emgu CV runtime."); }

namespace cv
{
	namespace text
	{
		class ERFilter
		{	
		};

		class ERStat
		{	
		};

		class TextDetectorCNN
		{
		};

		class BaseOCR
		{
		};

		class OCRHMMDecoder
		{
		public:
			class ClassifierCallback
			{
			};
		};

		class OCRBeamSearchDecoder
		{
		public:
			class ClassifierCallback
			{
			};
		};
	}
}
#endif

#include "vectors_c.h"

//ERFilter
CVAPI(cv::text::ERFilter*) cveERFilterNM1Create(
	cv::String* classifier,
	int thresholdDelta,
	float minArea,
	float maxArea,
	float minProbability,
	bool nonMaxSuppression,
	float minProbabilityDiff,
	cv::Ptr<cv::text::ERFilter>** sharedPtr);
CVAPI(cv::text::ERFilter*) cveERFilterNM2Create(cv::String* classifier, float minProbability, cv::Ptr<cv::text::ERFilter>** sharedPtr);
CVAPI(void) cveERFilterRelease(cv::Ptr<cv::text::ERFilter>** sharedPtr);
CVAPI(void) cveERFilterRun(cv::text::ERFilter* filter, cv::_InputArray* image, std::vector<cv::text::ERStat>* regions);

CVAPI(void) cveERGrouping(
	cv::_InputArray* image, cv::_InputArray* channels,
	std::vector<cv::text::ERStat>** regions, int count,
	std::vector< std::vector<cv::Vec2i> >* groups, std::vector<cv::Rect>* group_rects,
	int method, cv::String* fileName, float minProbability);

CVAPI(void) cveMSERsToERStats(
	cv::_InputArray* image,
	std::vector< std::vector< cv::Point > >* contours,
	std::vector< std::vector< cv::text::ERStat> >* regions);

CVAPI(void) cveComputeNMChannels(cv::_InputArray* src, cv::_OutputArray* channels, int mode);

CVAPI(cv::text::TextDetectorCNN*) cveTextDetectorCNNCreate(cv::String* modelArchFilename, cv::String* modelWeightsFilename, cv::Ptr<cv::text::TextDetectorCNN>** sharedPtr);
CVAPI(cv::text::TextDetectorCNN*) cveTextDetectorCNNCreate2(cv::String* modelArchFilename, cv::String* modelWeightsFilename, std::vector<cv::Size>* detectionSizes, cv::Ptr<cv::text::TextDetectorCNN>** sharedPtr);
CVAPI(void) cveTextDetectorCNNDetect(cv::text::TextDetectorCNN* detector, cv::_InputArray* inputImage, std::vector<cv::Rect>* bbox, std::vector<float>* confidence);
CVAPI(void) cveTextDetectorCNNRelease(cv::Ptr<cv::text::TextDetectorCNN>** sharedPtr);

//OCR decoders
typedef bool (CV_CDECL* OcrHmmEvaluateCallback)(cv::Mat* image, std::vector<int>* classes, std::vector<double>* confidences, void* userData);
typedef bool (CV_CDECL* OcrBeamSearchEvaluateCallback)(cv::Mat* image, std::vector<double>* probabilities, int* windowCount, void* userData);
typedef void (CV_CDECL* OcrReleaseCallback)(void* userData);
CVAPI(cv::text::OCRHMMDecoder::ClassifierCallback*) cveOCRHMMClassifierLoad(cv::String* fileName, int type, cv::Ptr<cv::text::OCRHMMDecoder::ClassifierCallback>** sharedPtr);
CVAPI(cv::text::OCRHMMDecoder::ClassifierCallback*) cveOCRHMMClassifierCreate(OcrHmmEvaluateCallback evaluate, OcrReleaseCallback release, void* userData, cv::Ptr<cv::text::OCRHMMDecoder::ClassifierCallback>** sharedPtr);
CVAPI(void) cveOCRHMMClassifierEvaluate(cv::text::OCRHMMDecoder::ClassifierCallback* classifier, cv::_InputArray* image, std::vector<int>* classes, std::vector<double>* confidences);
CVAPI(void) cveOCRHMMClassifierRelease(cv::Ptr<cv::text::OCRHMMDecoder::ClassifierCallback>** sharedPtr);
CVAPI(cv::text::OCRBeamSearchDecoder::ClassifierCallback*) cveOCRBeamSearchClassifierLoad(cv::String* fileName, cv::Ptr<cv::text::OCRBeamSearchDecoder::ClassifierCallback>** sharedPtr);
CVAPI(cv::text::OCRBeamSearchDecoder::ClassifierCallback*) cveOCRBeamSearchClassifierCreate(OcrBeamSearchEvaluateCallback evaluate, OcrReleaseCallback release, void* userData, cv::Ptr<cv::text::OCRBeamSearchDecoder::ClassifierCallback>** sharedPtr);
CVAPI(void) cveOCRBeamSearchClassifierEvaluate(cv::text::OCRBeamSearchDecoder::ClassifierCallback* classifier, cv::_InputArray* image, std::vector<double>* probabilities, int* windowCount);
CVAPI(void) cveOCRBeamSearchClassifierRelease(cv::Ptr<cv::text::OCRBeamSearchDecoder::ClassifierCallback>** sharedPtr);
CVAPI(void) cveCreateOCRHMMTransitionsTable(cv::String* vocabulary, std::vector<cv::String>* lexicon, cv::_OutputArray* transitionProbabilities);
CVAPI(cv::text::BaseOCR*) cveOCRHMMDecoderCreate(cv::Ptr<cv::text::OCRHMMDecoder::ClassifierCallback>* classifier, cv::String* vocabulary, cv::_InputArray* transitionProbabilities, cv::_InputArray* emissionProbabilities, cv::Ptr<cv::text::BaseOCR>** sharedPtr);
CVAPI(cv::text::BaseOCR*) cveOCRBeamSearchDecoderCreate(cv::Ptr<cv::text::OCRBeamSearchDecoder::ClassifierCallback>* classifier, cv::String* vocabulary, cv::_InputArray* transitionProbabilities, int beamSize, cv::Ptr<cv::text::BaseOCR>** sharedPtr);
CVAPI(void) cveBaseOCRRun(cv::text::BaseOCR* ocr, cv::_InputArray* image, cv::_InputArray* mask, cv::String* text, std::vector<cv::Rect>* rects, std::vector<cv::String>* texts, std::vector<float>* confidences);
CVAPI(void) cveBaseOCRRelease(cv::Ptr<cv::text::BaseOCR>** sharedPtr);
#endif
