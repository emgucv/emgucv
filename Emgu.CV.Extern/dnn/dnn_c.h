//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#pragma once
#ifndef EMGU_DNN_C_H
#define EMGU_DNN_C_H

#include "opencv2/opencv_modules.hpp"
#include "opencv2/core/core.hpp"
#include "cvapi_compat.h"
#include "emgu_error.h"

#ifdef HAVE_OPENCV_DNN
#include "opencv2/dnn/dnn.hpp"
#include "../../opencv/modules/dnn/src/op_cuda.hpp"
#else
static inline CV_NORETURN void throw_no_dnn() { CV_Error(cv::Error::StsBadFunc, "The library is compiled without DNN support. To use this module, please switch to the full Emgu CV runtime."); }

namespace cv
{
	namespace dnn
	{
		class Net {};

		class Layer	{};

		class Model {};

		class DetectionModel {};
		
		class ClassificationModel {};

		class SegmentationModel {};
		
		class TextDetectionModel {};

		class TextDetectionModel_EAST {};

		class TextDetectionModel_DB {};

		class TextRecognitionModel {};

		class KeypointsModel {};

		class Tokenizer {};
	}
}
#endif


CVAPI(cv::dnn::Net*) cveReadNetFromTFLite(cv::String* model, int engine);
CVAPI(cv::dnn::Net*) cveReadNetFromTFLite2(const char* bufferModel, int lenModel, int engine);

CVAPI(cv::dnn::Net*) cveReadNetFromONNX(cv::String* onnxFile, int engine);
CVAPI(cv::dnn::Net*) cveReadNetFromONNX2(const char* bufferModel, int lenModel, int engine);
CVAPI(void) cveReadTensorFromONNX(cv::String* path, cv::Mat* tensor);

/*
CVAPI(cv::dnn::Net*) cveReadNetFromTorch(cv::String* model, bool isBinary, bool evaluate);
CVAPI(void) cveReadTorchBlob(cv::String* filename, bool isBinary, cv::Mat* tensor);
*/

CVAPI(cv::dnn::Net*) cveReadNet(cv::String* model, cv::String* config, cv::String* framework, int engine);

CVAPI(cv::dnn::Net*) cveDnnNetCreate();
CVAPI(void) cveDnnNetSetInput(cv::dnn::Net* net, cv::_InputArray* blob, cv::String* name, double scalefactor, cv::Scalar* mean);

CVAPI(void) cveDnnNetForward(cv::dnn::Net* net, cv::String* outputName, cv::Mat* output);
CVAPI(void) cveDnnNetForward2(cv::dnn::Net* net, cv::_OutputArray* outputBlobs, cv::String* outputName);
CVAPI(void) cveDnnNetForward3(cv::dnn::Net* net, cv::_OutputArray* outputBlobs,	std::vector<cv::String>* outBlobNames);
CVAPI(void) cveDnnNetEnableKVCache(cv::dnn::Net* net);
CVAPI(void) cveDnnNetDisableKVCache(cv::dnn::Net* net);
CVAPI(void) cveDnnNetResetKVCache(cv::dnn::Net* net);
CVAPI(void) cveDnnNetReserveKVCache(cv::dnn::Net* net, int maxSequenceLength);
CVAPI(void) cveDnnNetRelease(cv::dnn::Net** net);

CVAPI(void) cveDnnNetGetUnconnectedOutLayers(cv::dnn::Net* net, std::vector<int>* layerIds);
CVAPI(void) cveDnnNetGetUnconnectedOutLayersNames(cv::dnn::Net* net, std::vector<cv::String>* layerNames);
CVAPI(int64) cveDnnNetGetPerfProfile(cv::dnn::Net* net, std::vector<double>* timings);
CVAPI(void) cveDnnNetDump(cv::dnn::Net* net, cv::String* string);
CVAPI(void) cveDnnNetDumpToFile(cv::dnn::Net* net, cv::String* path);
CVAPI(std::vector<cv::String>*) cveDnnNetGetLayerNames(cv::dnn::Net* net);
CVAPI(void) cveDnnNetConnect(cv::dnn::Net* net, cv::String* outPin, cv::String* inPin);

CVAPI(int) cveDnnNetGetLayerId(cv::dnn::Net* net, cv::String* layer);
CVAPI(cv::dnn::Layer*) cveDnnNetGetLayerByName(cv::dnn::Net* net, cv::String* layerName, cv::Ptr<cv::dnn::Layer>** sharedPtr);
CVAPI(cv::dnn::Layer*) cveDnnNetGetLayerById(cv::dnn::Net* net, int layerId, cv::Ptr<cv::dnn::Layer>** sharedPtr);

CVAPI(void) cveDnnLayerRelease(cv::Ptr<cv::dnn::Layer>** layer);
CVAPI(std::vector<cv::Mat>*) cveDnnLayerGetBlobs(cv::dnn::Layer* layer);


CVAPI(void) cveDnnBlobFromImage(
	cv::_InputArray* image, 
	cv::_OutputArray* blob,
	double scalefactor, 
	cv::Size* size,
	cv::Scalar* mean, 
	bool swapRB,
	bool crop,
	int ddepth,
	int interpolation);

CVAPI(void) cveDnnBlobFromImages(
	cv::_InputArray* images,
	cv::_OutputArray* blob,
	double scalefactor,
	cv::Size* size, 
	cv::Scalar* mean, 
	bool swapRB,
	bool crop,
	int ddepth,
	int interpolation);

CVAPI(void) cveDnnImagesFromBlob(cv::Mat* blob, cv::_OutputArray* images);


CVAPI(void) cveDnnNMSBoxes(
	std::vector<cv::Rect>* bboxes, 
	std::vector<float>* scores,
	float scoreThreshold, 
	float nmsThreshold,
	std::vector<int>* indices,
	float eta,
	int topK);

CVAPI(void) cveDnnNMSBoxes2(
	std::vector<cv::RotatedRect>* bboxes,
	std::vector<float>* scores,
	float scoreThreshold,
	float nmsThreshold,
	std::vector<int>* indices,
	float eta,
	int topK);

CVAPI(void) cveDnnSoftNMSBoxes(
	std::vector<cv::Rect>* bboxes,
	std::vector<float>* scores,
	std::vector<float>* updatedScores,
	float scoreThreshold,
	float nmsThreshold,
	std::vector<int>* indices,
	int topK,
	float sigma,
	int method);

CVAPI(void) cveDnnGetAvailableBackends(std::vector<int>* backends, std::vector<int>* targets);
CVAPI(void) cveDnnGetAvailableOnnxProviders(std::vector<cv::String>* providers);
CVAPI(void) cveDnnEnableModelDiagnostics(bool isDiagnosticsMode);

CVAPI(cv::dnn::TextDetectionModel_DB*) cveDnnTextDetectionModelDbCreate1(cv::String* model, cv::String* config, cv::dnn::TextDetectionModel** textDetectionModel, cv::dnn::Model** baseModel);
CVAPI(cv::dnn::TextDetectionModel_DB*) cveDnnTextDetectionModelDbCreate2(cv::dnn::Net* network, cv::dnn::TextDetectionModel** textDetectionModel, cv::dnn::Model** baseModel);
CVAPI(void) cveDnnTextDetectionModelDbRelease(cv::dnn::TextDetectionModel_DB** textDetectionModel);

CVAPI(cv::dnn::TextDetectionModel_EAST*) cveDnnTextDetectionModelEastCreate1(cv::String* model, cv::String* config, cv::dnn::TextDetectionModel** textDetectionModel, cv::dnn::Model** baseModel);
CVAPI(cv::dnn::TextDetectionModel_EAST*) cveDnnTextDetectionModelEastCreate2(cv::dnn::Net* network, cv::dnn::TextDetectionModel** textDetectionModel, cv::dnn::Model** baseModel);
CVAPI(void) cveDnnTextDetectionModelEastRelease(cv::dnn::TextDetectionModel_EAST** textDetectionModel);

CVAPI(void) cveDnnTextDetectionModelDetect(
	cv::dnn::TextDetectionModel* textDetectionModel,
	cv::_InputArray* frame,
	std::vector< std::vector< cv::Point > >* detections,
	std::vector<float>* confidences
);
CVAPI(void) cveDnnTextDetectionModelDetectTextRectangles(
	cv::dnn::TextDetectionModel* textDetectionModel,
	cv::_InputArray* frame,
	std::vector< cv::RotatedRect >* detections,
	std::vector< float >* confidences
);


CVAPI(cv::dnn::TextRecognitionModel*) cveDnnTextRecognitionModelCreate1(cv::String* model, cv::String* config, cv::dnn::Model** baseModel);
CVAPI(cv::dnn::TextRecognitionModel*) cveDnnTextRecognitionModelCreate2(cv::dnn::Net* network, cv::dnn::Model** baseModel);
CVAPI(void) cveDnnTextRecognitionModelRelease(cv::dnn::TextRecognitionModel** textRecognitionModel);
CVAPI(void) cveDnnTextRecognitionModelSetDecodeOptsCTCPrefixBeamSearch(cv::dnn::TextRecognitionModel* textRecognitionModel, int beamSize, int vocPruneSize);
CVAPI(void) cveDnnTextRecognitionModelSetVocabulary(cv::dnn::TextRecognitionModel* textRecognitionModel, std::vector< std::string >* vocabulary);
CVAPI(void) cveDnnTextRecognitionModelGetVocabulary(cv::dnn::TextRecognitionModel* textRecognitionModel, std::vector< std::string >* vocabulary);
CVAPI(void) cveDnnTextRecognitionModelRecognize1(cv::dnn::TextRecognitionModel* textRecognitionModel, cv::_InputArray* frame, cv::String* text);
CVAPI(void) cveDnnTextRecognitionModelRecognize2(
	cv::dnn::TextRecognitionModel* textRecognitionModel,
	cv::_InputArray* frame, 
	cv::_InputArray* roiRects, 
	std::vector< std::string >* results);


CVAPI(cv::dnn::Model*) cveModelCreate(cv::String* model, cv::String* config);
CVAPI(cv::dnn::Model*) cveModelCreateFromNet(cv::dnn::Net* network);
CVAPI(void) cveModelRelease(cv::dnn::Model** model);
CVAPI(void) cveModelPredict(cv::dnn::Model* model, cv::_InputArray* frame, cv::_OutputArray* outs);

CVAPI(void) cveModelSetInputMean(cv::dnn::Model* model, cv::Scalar* mean);
CVAPI(void) cveModelSetInputScale(cv::dnn::Model* model, double value);
CVAPI(void) cveModelSetInputSize(cv::dnn::Model* model, cv::Size* size);
CVAPI(void) cveModelSetInputCrop(cv::dnn::Model* model, bool crop);
CVAPI(void) cveModelSetInputSwapRB(cv::dnn::Model* model, bool swapRB);
CVAPI(void) cveModelSetPreferableBackend(cv::dnn::Model* model, int backendId);
CVAPI(void) cveModelSetPreferableTarget(cv::dnn::Model* model, int targetId);

CVAPI(cv::dnn::DetectionModel*) cveDnnDetectionModelCreate1(cv::String* model, cv::String* config, cv::dnn::Model** baseModel);
CVAPI(cv::dnn::DetectionModel*) cveDnnDetectionModelCreate2(cv::dnn::Net* network, cv::dnn::Model** baseModel);
CVAPI(void) cveDnnDetectionModelRelease(cv::dnn::DetectionModel** detectionModel);
CVAPI(void) cveDnnDetectionModelDetect(
	cv::dnn::DetectionModel* detectionModel,
	cv::_InputArray* frame, 
	std::vector< int >* classIds,
	std::vector< float >* confidences,
	std::vector< cv::Rect >* boxes,
	float confThreshold, 
	float nmsThreshold);

CVAPI(cv::dnn::ClassificationModel*) cveDnnClassificationModelCreate1(cv::String* model, cv::String* config, cv::dnn::Model** baseModel);
CVAPI(cv::dnn::ClassificationModel*) cveDnnClassificationModelCreate2(cv::dnn::Net* network, cv::dnn::Model** baseModel);
CVAPI(void) cveDnnClassificationModelRelease(cv::dnn::ClassificationModel** classificationModel);
CVAPI(void) cveDnnClassificationModelClassify(
	cv::dnn::ClassificationModel* classificationModel,
	cv::_InputArray* frame,
	int* classId, 
	float* conf);


CVAPI(cv::dnn::KeypointsModel*) cveDnnKeypointsModelCreate1(cv::String* model, cv::String* config, cv::dnn::Model** baseModel);
CVAPI(cv::dnn::KeypointsModel*) cveDnnKeypointsModelCreate2(cv::dnn::Net* network, cv::dnn::Model** baseModel);
CVAPI(void) cveDnnKeypointsModelRelease(cv::dnn::KeypointsModel** keypointsModel);
CVAPI(void) cveDnnKeypointsModelEstimate(
	cv::dnn::KeypointsModel* keypointsModel,
	cv::_InputArray* frame,
	std::vector< cv::Point2f >* keypoints,
	float thresh);


CVAPI(cv::dnn::SegmentationModel*) cveDnnSegmentationModelCreate1(cv::String* model, cv::String* config, cv::dnn::Model** baseModel);
CVAPI(cv::dnn::SegmentationModel*) cveDnnSegmentationModelCreate2(cv::dnn::Net* network, cv::dnn::Model** baseModel);
CVAPI(void) cveDnnSegmentationModelRelease(cv::dnn::SegmentationModel** segmentationModel);
CVAPI(void) cveDnnSegmentationModelSegment(
	cv::dnn::SegmentationModel* segmentationModel,
	cv::_InputArray* frame,
	cv::_OutputArray* mask);

CVAPI(cv::dnn::Tokenizer*) cveDnnTokenizerLoad(cv::String* modelConfig);
CVAPI(void) cveDnnTokenizerRelease(cv::dnn::Tokenizer** tokenizer);
CVAPI(void) cveDnnTokenizerEncode(cv::dnn::Tokenizer* tokenizer, cv::String* text, std::vector<int>* ids);
CVAPI(void) cveDnnTokenizerDecode(cv::dnn::Tokenizer* tokenizer, std::vector<int>* tokens, cv::String* text);

CVAPI(void) cveDnnBlobFromImageWithParams(
	cv::_InputArray* image,
	cv::_OutputArray* blob,
	cv::Scalar* scalefactor,
	cv::Size* size,
	cv::Scalar* mean,
	bool swapRB,
	int ddepth,
	int dataLayout,
	int paddingMode,
	cv::Scalar* borderValue,
	int interpolation);
CVAPI(void) cveDnnBlobFromImagesWithParams(
	cv::_InputArray* images,
	cv::_OutputArray* blob,
	cv::Scalar* scalefactor,
	cv::Size* size,
	cv::Scalar* mean,
	bool swapRB,
	int ddepth,
	int dataLayout,
	int paddingMode,
	cv::Scalar* borderValue,
	int interpolation);
CVAPI(void) cveDnnBlobRectsToImageRects(
	std::vector<cv::Rect>* blobRects,
	std::vector<cv::Rect>* imageRects,
	cv::Size* imageSize,
	cv::Size* size,
	int paddingMode);
CVAPI(void) cveDnnNMSBoxesBatched(
	std::vector<cv::Rect>* bboxes,
	std::vector<float>* scores,
	std::vector<int>* classIds,
	float scoreThreshold,
	float nmsThreshold,
	std::vector<int>* indices,
	float eta,
	int topK);
CVAPI(void) cveDnnNetGetLayerShapes(
	cv::dnn::Net* net,
	std::vector< std::vector<int> >* netInputShapes,
	std::vector<int>* netInputTypes,
	int layerId,
	std::vector< std::vector<int> >* inLayerShapes,
	std::vector< std::vector<int> >* outLayerShapes);
CVAPI(int64) cveDnnNetGetFLOPS(
	cv::dnn::Net* net,
	std::vector< std::vector<int> >* netInputShapes,
	std::vector<int>* netInputTypes);
CVAPI(int64) cveDnnNetGetLayerFLOPS(
	cv::dnn::Net* net,
	int layerId,
	std::vector< std::vector<int> >* netInputShapes,
	std::vector<int>* netInputTypes);
CVAPI(void) cveDnnNetGetLayerTypes(cv::dnn::Net* net, std::vector<cv::String>* layerTypes);
CVAPI(int) cveDnnNetGetLayersCount(cv::dnn::Net* net, cv::String* layerType);
CVAPI(void) cveDnnNetSetInputShape(cv::dnn::Net* net, cv::String* inputName, std::vector<int>* shape);
CVAPI(void) cveDnnNetFinalizeNet(cv::dnn::Net* net);
CVAPI(int) cveDnnNetGetTracingMode(cv::dnn::Net* net);
CVAPI(void) cveDnnNetSetTracingMode(cv::dnn::Net* net, int mode);
CVAPI(int) cveDnnNetGetProfilingMode(cv::dnn::Net* net);
CVAPI(void) cveDnnNetSetProfilingMode(cv::dnn::Net* net, int mode);
CVAPI(int) cveDnnNetGetModelFormat(cv::dnn::Net* net);
CVAPI(void) cveDnnNetGetPerfProfile2(
	cv::dnn::Net* net,
	std::vector<cv::String>* names,
	std::vector<cv::String>* times,
	std::vector<cv::String>* counts);
CVAPI(void) cveModelSetInputScale2(cv::dnn::Model* model, cv::Scalar* scale);
CVAPI(void) cveModelSetOutputNames(cv::dnn::Model* model, std::vector<cv::String>* outputNames);
CVAPI(void) cveModelEnableWinograd(cv::dnn::Model* model, bool useWinograd);
CVAPI(bool) cveDnnClassificationModelGetEnableSoftmaxPostProcessing(cv::dnn::ClassificationModel* classificationModel);
CVAPI(void) cveDnnClassificationModelSetEnableSoftmaxPostProcessing(cv::dnn::ClassificationModel* classificationModel, bool enable);

//CVAPI(bool) cveDnnHaveCUDA();
#endif