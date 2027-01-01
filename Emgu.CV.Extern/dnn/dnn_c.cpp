//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#include "dnn_c.h"

#ifdef HAVE_ONNXRUNTIME
#include <onnxruntime_cxx_api.h>
#endif


cv::dnn::Net* cveReadNetFromTFLite(cv::String* model, int engine)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::Net net = cv::dnn::readNetFromTFLite(*model, engine);
		return new cv::dnn::Net(net);
	#else
		throw_no_dnn();
	#endif	
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
cv::dnn::Net* cveReadNetFromTFLite2(const char* bufferModel, int lenModel, int engine)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::Net net = cv::dnn::readNetFromTFLite(bufferModel, lenModel, engine);
		return new cv::dnn::Net(net);
	#else
		throw_no_dnn();
	#endif	
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

/*
cv::dnn::Net* cveReadNetFromTorch(cv::String* model, bool isBinary, bool evaluate)
{
#ifdef HAVE_OPENCV_DNN
	cv::dnn::Net net = cv::dnn::readNetFromTorch(*model, isBinary, evaluate);
	return new cv::dnn::Net(net);
#else
	throw_no_dnn();
#endif	
}
void cveReadTorchBlob(cv::String* filename, bool isBinary, cv::Mat* tensor)
{
#ifdef HAVE_OPENCV_DNN
	cv::Mat t = cv::dnn::readTorchBlob(*filename, isBinary);
	cv::swap(t, *tensor);
#else
	throw_no_dnn();
#endif
}
*/

cv::dnn::Net* cveReadNetFromONNX(cv::String* onnxFile, int engine)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::Net net = cv::dnn::readNetFromONNX(*onnxFile, engine);
		return new cv::dnn::Net(net);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
cv::dnn::Net* cveReadNetFromONNX2(const char* bufferModel, int lenModel, int engine)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::Net net = cv::dnn::readNetFromONNX(bufferModel, (size_t)lenModel, engine);
		return new cv::dnn::Net(net);
	#else
		throw_no_dnn();
	#endif	
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveReadTensorFromONNX(cv::String* path, cv::Mat* tensor)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::Mat t = cv::dnn::readTensorFromONNX(*path);
		cv::swap(t, *tensor);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}


cv::dnn::Net* cveReadNet(cv::String* model, cv::String* config, cv::String* framework, int engine)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::Net net = cv::dnn::readNet(*model, *config, *framework, engine);
		return new cv::dnn::Net(net);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

cv::dnn::Net* cveDnnNetCreate()
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
	   return new cv::dnn::Net();
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveDnnNetSetInput(cv::dnn::Net* net, cv::_InputArray* blob, cv::String* name, double scalefactor, cv::Scalar* mean)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		net->setInput(*blob, name ? *name : "", scalefactor, *mean);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnNetForward(cv::dnn::Net* net, cv::String* outputName, cv::Mat* output)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
	   cv::Mat m = net->forward(*outputName);
	   cv::swap(m, *output);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveDnnNetForward2(cv::dnn::Net* net, cv::_OutputArray* outputBlobs, cv::String* outputName)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		net->forward(*outputBlobs, *outputName);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveDnnNetForward3(cv::dnn::Net* net, cv::_OutputArray* outputBlobs, std::vector<cv::String>* outBlobNames)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		net->forward(*outputBlobs, *outBlobNames);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveDnnNetEnableKVCache(cv::dnn::Net* net)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		net->enableKVCache();
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnNetReserveKVCache(cv::dnn::Net* net, int maxSequenceLength)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		net->reserveKVCache(maxSequenceLength);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnNetDisableKVCache(cv::dnn::Net* net)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		net->disableKVCache();
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnNetResetKVCache(cv::dnn::Net* net)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		net->resetKVCache();
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnNetRelease(cv::dnn::Net** net)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
	   delete *net;
	   *net = 0;
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

std::vector<cv::String>* cveDnnNetGetLayerNames(cv::dnn::Net* net)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		return new std::vector<cv::String>(net->getLayerNames());
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveDnnNetConnect(cv::dnn::Net* net, cv::String* outPin, cv::String* inPin)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		net->connect(*outPin, *inPin);
	#else
		throw_no_dnn();
	#endif	
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

int cveDnnNetGetLayerId(cv::dnn::Net* net, cv::String* layer)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		return net->getLayerId(*layer);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
cv::dnn::Layer* cveDnnNetGetLayerByName(cv::dnn::Net* net, cv::String* layerName, cv::Ptr<cv::dnn::Layer>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::Ptr<cv::dnn::Layer> layerPtr = net->getLayer(*layerName);
		*sharedPtr = new cv::Ptr<cv::dnn::Layer>(layerPtr);
		return (*sharedPtr)->get();
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
cv::dnn::Layer* cveDnnNetGetLayerById(cv::dnn::Net* net, int layerId, cv::Ptr<cv::dnn::Layer>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::Ptr<cv::dnn::Layer> layerPtr = net->getLayer(layerId);
		*sharedPtr = new cv::Ptr<cv::dnn::Layer>(layerPtr);
		return (*sharedPtr)->get();
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveDnnLayerRelease(cv::Ptr<cv::dnn::Layer>** layer)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		delete *layer;
		layer = 0;
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
std::vector<cv::Mat>* cveDnnLayerGetBlobs(cv::dnn::Layer* layer)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		return &(layer->blobs);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveDnnNetGetUnconnectedOutLayers(cv::dnn::Net* net, std::vector<int>* layerIds)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		std::vector<int> v = net->getUnconnectedOutLayers();
		*layerIds = v;
		//layerIds->clear();

		//layerIds->resize(v.size());
		//memccpy(&layerIds[0], &v[0], 0, sizeof(int) * v.size());
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveDnnNetGetUnconnectedOutLayersNames(cv::dnn::Net* net, std::vector<cv::String>* layerNames)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		std::vector<cv::String> v = net->getUnconnectedOutLayersNames();
		*layerNames = v;
		//layerNames->clear();
		//for (std::vector<cv::String>::iterator it = v.begin(); it != v.end(); ++it)
		//{
		//	layerNames->push_back(*it);
		//}
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

int64 cveDnnNetGetPerfProfile(cv::dnn::Net* net, std::vector<double>* timings)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		return net->getPerfProfile(*timings);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

CVAPI(void) cveDnnNetDump(cv::dnn::Net* net, cv::String* string)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		*string = net->dump();
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnNetDumpToFile(cv::dnn::Net* net, cv::String* path)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		net->dumpToFile(*path);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnBlobFromImage(
	cv::_InputArray* image,
	cv::_OutputArray* blob,
	double scalefactor,
	cv::Size* size,
	cv::Scalar* mean,
	bool swapRB,
	bool crop,
	int ddepth,
	int interpolation
	)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::blobFromImage(*image, *blob, scalefactor, *size, *mean, swapRB, crop, ddepth, interpolation);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnBlobFromImages(
	cv::_InputArray* images,
	cv::_OutputArray* blob,
	double scalefactor,
	cv::Size* size,
	cv::Scalar* mean,
	bool swapRB,
	bool crop,
	int ddepth,
	int interpolation)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::blobFromImages(*images, *blob, scalefactor, *size, *mean, swapRB, crop, ddepth, interpolation);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnImagesFromBlob(cv::Mat* blob, cv::_OutputArray* images)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::imagesFromBlob(*blob, *images);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnNMSBoxes(
	std::vector<cv::Rect>* bboxes,
	std::vector<float>* scores,
	float scoreThreshold,
	float nmsThreshold,
	std::vector<int>* indices,
	float eta,
	int topK)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::NMSBoxes(*bboxes, *scores, scoreThreshold, nmsThreshold, *indices, eta, topK);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnNMSBoxes2(
	std::vector<cv::RotatedRect>* bboxes,
	std::vector<float>* scores,
	float scoreThreshold,
	float nmsThreshold,
	std::vector<int>* indices,
	float eta,
	int topK)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::NMSBoxes(*bboxes, *scores, scoreThreshold, nmsThreshold, *indices, eta, topK);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnSoftNMSBoxes(
	std::vector<cv::Rect>* bboxes,
	std::vector<float>* scores,
	std::vector<float>* updatedScores,
	float scoreThreshold,
	float nmsThreshold,
	std::vector<int>* indices,
	int topK,
	float sigma,
	int method)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::softNMSBoxes(*bboxes, *scores, *updatedScores, scoreThreshold, nmsThreshold, *indices, topK, sigma, static_cast<cv::dnn::SoftNMSMethod>(method));
	#else
		throw_no_dnn();
	#endif	
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnGetAvailableBackends(std::vector<int>* backends, std::vector<int>* targets)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		backends->clear();
		targets->clear();
		std::vector< std::pair< cv::dnn::Backend, cv::dnn::Target > > result = cv::dnn::getAvailableBackends();
		for ( std::vector< std::pair< cv::dnn::Backend, cv::dnn::Target > >::iterator iter = result.begin(); iter != result.end(); iter++)
		{
			backends->push_back(iter->first);
			targets->push_back(iter->second);
		}
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnGetAvailableOnnxProviders(std::vector<cv::String>* providers)
{
	try
	{
		providers->clear();
	#ifdef HAVE_ONNXRUNTIME
		std::vector<std::string> result = Ort::GetAvailableProviders();
		for (std::vector<std::string>::iterator iter = result.begin(); iter != result.end(); iter++)
		{
			providers->push_back(cv::String(*iter));
		}
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnEnableModelDiagnostics(bool isDiagnosticsMode)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::enableModelDiagnostics(isDiagnosticsMode);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::dnn::TextDetectionModel_DB* cveDnnTextDetectionModelDbCreate1(cv::String* model, cv::String* config, cv::dnn::TextDetectionModel** textDetectionModel, cv::dnn::Model** baseModel)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::TextDetectionModel_DB* ptr = new cv::dnn::TextDetectionModel_DB(*model, *config);
		*textDetectionModel = dynamic_cast<cv::dnn::TextDetectionModel*>(ptr);
		*baseModel = dynamic_cast<cv::dnn::Model*>(ptr);
		return ptr;
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

cv::dnn::TextDetectionModel_DB* cveDnnTextDetectionModelDbCreate2(cv::dnn::Net* network, cv::dnn::TextDetectionModel** textDetectionModel, cv::dnn::Model** baseModel)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::TextDetectionModel_DB* ptr = new cv::dnn::TextDetectionModel_DB(*network);
		*textDetectionModel = dynamic_cast<cv::dnn::TextDetectionModel*>(ptr);
		*baseModel = dynamic_cast<cv::dnn::Model*>(ptr);
		return ptr;
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveDnnTextDetectionModelDbRelease(cv::dnn::TextDetectionModel_DB** textDetectionModel)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		delete* textDetectionModel;
		*textDetectionModel = 0;
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::dnn::TextDetectionModel_EAST* cveDnnTextDetectionModelEastCreate1(cv::String* model, cv::String* config, cv::dnn::TextDetectionModel** textDetectionModel, cv::dnn::Model** baseModel)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::TextDetectionModel_EAST* ptr = new cv::dnn::TextDetectionModel_EAST(*model, *config);
		*textDetectionModel = dynamic_cast<cv::dnn::TextDetectionModel*>(ptr);
		*baseModel = dynamic_cast<cv::dnn::Model*>(ptr);
		return ptr;
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

cv::dnn::TextDetectionModel_EAST* cveDnnTextDetectionModelEastCreate2(cv::dnn::Net* network, cv::dnn::TextDetectionModel** textDetectionModel, cv::dnn::Model** baseModel)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::TextDetectionModel_EAST* ptr = new cv::dnn::TextDetectionModel_EAST(*network);
		*textDetectionModel = dynamic_cast<cv::dnn::TextDetectionModel*>(ptr);
		*baseModel = dynamic_cast<cv::dnn::Model*>(ptr);
		return ptr;
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveDnnTextDetectionModelEastRelease(cv::dnn::TextDetectionModel_EAST** textDetectionModel)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		delete* textDetectionModel;
		*textDetectionModel = 0;
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnTextDetectionModelDetect(
	cv::dnn::TextDetectionModel* textDetectionModel,
	cv::_InputArray* frame,
	std::vector< std::vector< cv::Point > >* detections,
	std::vector<float>* confidences
)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		textDetectionModel->detect(*frame, *detections, *confidences);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnTextDetectionModelDetectTextRectangles(
	cv::dnn::TextDetectionModel* textDetectionModel,
	cv::_InputArray* frame,
	std::vector< cv::RotatedRect >* detections,
	std::vector< float >* confidences
)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		textDetectionModel->detectTextRectangles(*frame, *detections, *confidences);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::dnn::TextRecognitionModel* cveDnnTextRecognitionModelCreate1(cv::String* model, cv::String* config, cv::dnn::Model** baseModel)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::TextRecognitionModel* ptr = new cv::dnn::TextRecognitionModel(*model, *config);
		*baseModel = dynamic_cast<cv::dnn::Model*>(ptr);
		return ptr;
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

cv::dnn::TextRecognitionModel* cveDnnTextRecognitionModelCreate2(cv::dnn::Net* network, cv::dnn::Model** baseModel)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::TextRecognitionModel* ptr = new cv::dnn::TextRecognitionModel(*network);
		*baseModel = dynamic_cast<cv::dnn::Model*>(ptr);
		return ptr;
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveDnnTextRecognitionModelRelease(cv::dnn::TextRecognitionModel** textRecognitionModel)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		delete* textRecognitionModel;
		*textRecognitionModel = 0;
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnTextRecognitionModelSetDecodeOptsCTCPrefixBeamSearch(cv::dnn::TextRecognitionModel* textRecognitionModel, int beamSize, int vocPruneSize)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		textRecognitionModel->setDecodeOptsCTCPrefixBeamSearch(beamSize, vocPruneSize);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnTextRecognitionModelSetVocabulary(cv::dnn::TextRecognitionModel* textRecognitionModel, std::vector< std::string >* vocabulary)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		textRecognitionModel->setVocabulary(*vocabulary);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnTextRecognitionModelGetVocabulary(cv::dnn::TextRecognitionModel* textRecognitionModel, std::vector< std::string >* vocabulary)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		vocabulary->clear();
		std::vector< std::string > result = textRecognitionModel->getVocabulary();
		for (std::vector< std::string >::iterator iter = result.begin(); iter != result.end(); ++iter)
		{
			vocabulary->push_back(*iter);
		}
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnTextRecognitionModelRecognize1(cv::dnn::TextRecognitionModel* textRecognitionModel, cv::_InputArray* frame, cv::String* text)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		std::string s = textRecognitionModel->recognize(*frame);
		*text = s;
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnTextRecognitionModelRecognize2(
	cv::dnn::TextRecognitionModel* textRecognitionModel,
	cv::_InputArray* frame,
	cv::_InputArray* roiRects,
	std::vector< std::string >* results)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		textRecognitionModel->recognize(*frame, *roiRects, *results);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::dnn::Model* cveModelCreate(cv::String* model, cv::String* config)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		return new cv::dnn::Model(*model, *config);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
cv::dnn::Model* cveModelCreateFromNet(cv::dnn::Net* network)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		return new cv::dnn::Model(*network);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveModelRelease(cv::dnn::Model** model)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		delete* model;
		*model = 0;
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveModelPredict(cv::dnn::Model* model, cv::_InputArray* frame, cv::_OutputArray* outs)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		model->predict(*frame, *outs);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveModelSetInputMean(cv::dnn::Model* model, cv::Scalar* mean)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		model->setInputMean(*mean);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveModelSetInputScale(cv::dnn::Model* model, double value)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		model->setInputScale(value);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveModelSetInputSize(cv::dnn::Model* model, cv::Size* size)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		model->setInputSize(*size);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveModelSetInputCrop(cv::dnn::Model* model, bool crop)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		model->setInputCrop(crop);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveModelSetInputSwapRB(cv::dnn::Model* model, bool swapRB)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		model->setInputSwapRB(swapRB);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveModelSetPreferableBackend(cv::dnn::Model* model, int backendId)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		model->setPreferableBackend((cv::dnn::Backend) backendId);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveModelSetPreferableTarget(cv::dnn::Model* model, int targetId)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		model->setPreferableTarget((cv::dnn::Target) targetId);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::dnn::DetectionModel* cveDnnDetectionModelCreate1(cv::String* model, cv::String* config, cv::dnn::Model** baseModel)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::DetectionModel* ptr = new cv::dnn::DetectionModel(*model, *config);
		*baseModel = dynamic_cast<cv::dnn::Model*>(ptr);
		return ptr;
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
cv::dnn::DetectionModel* cveDnnDetectionModelCreate2(cv::dnn::Net* network, cv::dnn::Model** baseModel)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::DetectionModel* ptr = new cv::dnn::DetectionModel(*network);
		*baseModel = dynamic_cast<cv::dnn::Model*>(ptr);
		return ptr;
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveDnnDetectionModelRelease(cv::dnn::DetectionModel** detectionModel)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		delete* detectionModel;
		*detectionModel = 0;
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnDetectionModelDetect(
	cv::dnn::DetectionModel* detectionModel,
	cv::_InputArray* frame,
	std::vector< int >* classIds,
	std::vector< float >* confidences,
	std::vector< cv::Rect >* boxes,
	float confThreshold,
	float nmsThreshold)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		detectionModel->detect(*frame, *classIds, *confidences, *boxes, confThreshold, nmsThreshold);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::dnn::ClassificationModel* cveDnnClassificationModelCreate1(cv::String* model, cv::String* config, cv::dnn::Model** baseModel)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::ClassificationModel* ptr = new cv::dnn::ClassificationModel(*model, *config);
		*baseModel = dynamic_cast<cv::dnn::Model*>(ptr);
		return ptr;
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
cv::dnn::ClassificationModel* cveDnnClassificationModelCreate2(cv::dnn::Net* network, cv::dnn::Model** baseModel)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::ClassificationModel* ptr = new cv::dnn::ClassificationModel(*network);
		*baseModel = dynamic_cast<cv::dnn::Model*>(ptr);
		return ptr;
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveDnnClassificationModelRelease(cv::dnn::ClassificationModel** classificationModel)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		delete* classificationModel;
		*classificationModel = 0;
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveDnnClassificationModelClassify(
	cv::dnn::ClassificationModel* classificationModel,
	cv::_InputArray* frame,
	int* classId,
	float* conf)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		int outClassId;
		float outConf;
		classificationModel->classify(*frame, outClassId, outConf);
		*classId = outClassId;
		*conf = outConf;
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::dnn::KeypointsModel* cveDnnKeypointsModelCreate1(cv::String* model, cv::String* config, cv::dnn::Model** baseModel)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::KeypointsModel* ptr = new cv::dnn::KeypointsModel(*model, *config);
		*baseModel = dynamic_cast<cv::dnn::Model*>(ptr);
		return ptr;
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
cv::dnn::KeypointsModel* cveDnnKeypointsModelCreate2(cv::dnn::Net* network, cv::dnn::Model** baseModel)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::KeypointsModel* ptr = new cv::dnn::KeypointsModel(*network);
		*baseModel = dynamic_cast<cv::dnn::Model*>(ptr);
		return ptr;
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveDnnKeypointsModelRelease(cv::dnn::KeypointsModel** keypointsModel)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		delete* keypointsModel;
		*keypointsModel = 0;
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveDnnKeypointsModelEstimate(
	cv::dnn::KeypointsModel* keypointsModel,
	cv::_InputArray* frame,
	std::vector< cv::Point2f >* keypoints,
	float thresh)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		std::vector< cv::Point2f > kp = keypointsModel->estimate(*frame, thresh);
		keypoints->clear();
		for (std::vector< cv::Point2f >::iterator iter = kp.begin(); iter != kp.end(); ++iter)
			keypoints->push_back(*iter);
	#else
		throw_no_dnn();
	#endif	
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}


cv::dnn::SegmentationModel* cveDnnSegmentationModelCreate1(cv::String* model, cv::String* config, cv::dnn::Model** baseModel)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::SegmentationModel* ptr = new cv::dnn::SegmentationModel(*model, *config);
		*baseModel = dynamic_cast<cv::dnn::Model*>(ptr);
		return ptr;
	#else
		throw_no_dnn();
	#endif	
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
cv::dnn::SegmentationModel* cveDnnSegmentationModelCreate2(cv::dnn::Net* network, cv::dnn::Model** baseModel)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::SegmentationModel* ptr = new cv::dnn::SegmentationModel(*network);
		*baseModel = dynamic_cast<cv::dnn::Model*>(ptr);
		return ptr;
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveDnnSegmentationModelRelease(cv::dnn::SegmentationModel** segmentationModel)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		delete* segmentationModel;
		*segmentationModel = 0;
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveDnnSegmentationModelSegment(
	cv::dnn::SegmentationModel* segmentationModel,
	cv::_InputArray* frame,
	cv::_OutputArray* mask)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		segmentationModel->segment(*frame, *mask);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::dnn::Tokenizer* cveDnnTokenizerLoad(cv::String* modelConfig)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		return new cv::dnn::Tokenizer(cv::dnn::Tokenizer::load(*modelConfig));
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveDnnTokenizerRelease(cv::dnn::Tokenizer** tokenizer)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		delete* tokenizer;
		*tokenizer = 0;
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnTokenizerEncode(cv::dnn::Tokenizer* tokenizer, cv::String* text, std::vector<int>* ids)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		*ids = tokenizer->encode(*text);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnTokenizerDecode(cv::dnn::Tokenizer* tokenizer, std::vector<int>* tokens, cv::String* text)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		*text = tokenizer->decode(*tokens);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

/*
bool cveDnnHaveCUDA()
{
#ifdef HAVE_OPENCV_DNN
	return cv::dnn::haveCUDA();
#else
	throw_no_dnn();
#endif
}
*/

#ifdef HAVE_OPENCV_DNN
static void checkInputShapes(std::vector< std::vector<int> >* shapes, std::vector<int>* types)
{
	CV_Assert(!shapes->empty());
	CV_Assert(shapes->size() == types->size());
}

static std::vector<cv::MatShape> toMatShapes(std::vector< std::vector<int> >* shapes)
{
	std::vector<cv::MatShape> result;
	for (const std::vector<int>& s : *shapes)
		result.push_back(cv::MatShape(s));
	return result;
}

static void fromMatShapes(const std::vector<cv::MatShape>& shapes, std::vector< std::vector<int> >* result)
{
	result->clear();
	for (const cv::MatShape& s : shapes)
		result->push_back(std::vector<int>(s.begin(), s.end()));
}

static cv::dnn::Image2BlobParams toImage2BlobParams(
	cv::Scalar* scalefactor, cv::Size* size, cv::Scalar* mean, bool swapRB, int ddepth, int dataLayout, int paddingMode, cv::Scalar* borderValue, int interpolation)
{
	CV_Assert(*size == cv::Size() || (size->width > 0 && size->height > 0));
	return cv::dnn::Image2BlobParams(
		*scalefactor, *size, *mean, swapRB, ddepth,
		static_cast<cv::DataLayout>(dataLayout),
		static_cast<cv::dnn::ImagePaddingMode>(paddingMode),
		*borderValue, interpolation);
}
#endif

void cveDnnBlobFromImageWithParams(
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
	int interpolation)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::Image2BlobParams param = toImage2BlobParams(scalefactor, size, mean, swapRB, ddepth, dataLayout, paddingMode, borderValue, interpolation);
		// OpenCV leaves the blob uninitialized in this case
		CV_Assert(!(param.datalayout == cv::DATA_LAYOUT_NHWC && swapRB && image->channels() == 4));
		if (param.paddingmode == cv::dnn::DNN_PMODE_LETTERBOX && image->isUMat())
		{
			// OpenCV pads the image in place, which fails for a UMat
			cv::Mat mat = image->getMat();
			cv::dnn::blobFromImageWithParams(mat, *blob, param);
		}
		else
			cv::dnn::blobFromImageWithParams(*image, *blob, param);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnBlobFromImagesWithParams(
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
	int interpolation)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		cv::dnn::Image2BlobParams param = toImage2BlobParams(scalefactor, size, mean, swapRB, ddepth, dataLayout, paddingMode, borderValue, interpolation);
		// OpenCV leaves the blob uninitialized in this case
		CV_Assert(!(param.datalayout == cv::DATA_LAYOUT_NHWC && swapRB && !images->empty() && images->channels(0) == 4));
		if (param.paddingmode == cv::dnn::DNN_PMODE_LETTERBOX && images->isUMatVector())
		{
			// OpenCV pads the images in place, which fails for a UMat
			std::vector<cv::Mat> mats;
			images->getMatVector(mats);
			cv::dnn::blobFromImagesWithParams(mats, *blob, param);
		}
		else
			cv::dnn::blobFromImagesWithParams(*images, *blob, param);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnBlobRectsToImageRects(
	std::vector<cv::Rect>* blobRects,
	std::vector<cv::Rect>* imageRects,
	cv::Size* imageSize,
	cv::Size* size,
	int paddingMode)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		CV_Assert(imageSize->width > 0 && imageSize->height > 0);
		CV_Assert(*size == cv::Size() || (size->width > 0 && size->height > 0));
		cv::dnn::Image2BlobParams param;
		param.size = *size;
		param.paddingmode = static_cast<cv::dnn::ImagePaddingMode>(paddingMode);
		param.blobRectsToImageRects(*blobRects, *imageRects, *imageSize);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnNMSBoxesBatched(
	std::vector<cv::Rect>* bboxes,
	std::vector<float>* scores,
	std::vector<int>* classIds,
	float scoreThreshold,
	float nmsThreshold,
	std::vector<int>* indices,
	float eta,
	int topK)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		CV_Assert(bboxes->size() == scores->size() && bboxes->size() == classIds->size());
		// OpenCV moves the boxes of each class to a separate area. That only works if no coordinate is negative, and
		// it can overflow with integers.
		double minX = 0, minY = 0;
		for (const cv::Rect& r : *bboxes)
		{
			minX = std::min(minX, static_cast<double>(r.x));
			minY = std::min(minY, static_cast<double>(r.y));
		}
		std::vector<cv::Rect2d> boxes;
		boxes.reserve(bboxes->size());
		for (const cv::Rect& r : *bboxes)
			boxes.push_back(cv::Rect2d(r.x - minX, r.y - minY, r.width, r.height));
		cv::dnn::NMSBoxesBatched(boxes, *scores, *classIds, scoreThreshold, nmsThreshold, *indices, eta, topK);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnNetGetLayerShapes(
	cv::dnn::Net* net,
	std::vector< std::vector<int> >* netInputShapes,
	std::vector<int>* netInputTypes,
	int layerId,
	std::vector< std::vector<int> >* inLayerShapes,
	std::vector< std::vector<int> >* outLayerShapes)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		checkInputShapes(netInputShapes, netInputTypes);
		std::vector<cv::MatShape> in, out;
		net->getLayerShapes(toMatShapes(netInputShapes), *netInputTypes, layerId, in, out);
		fromMatShapes(in, inLayerShapes);
		fromMatShapes(out, outLayerShapes);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

int64 cveDnnNetGetFLOPS(
	cv::dnn::Net* net,
	std::vector< std::vector<int> >* netInputShapes,
	std::vector<int>* netInputTypes)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		checkInputShapes(netInputShapes, netInputTypes);
		return net->getFLOPS(toMatShapes(netInputShapes), *netInputTypes);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

int64 cveDnnNetGetLayerFLOPS(
	cv::dnn::Net* net,
	int layerId,
	std::vector< std::vector<int> >* netInputShapes,
	std::vector<int>* netInputTypes)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		checkInputShapes(netInputShapes, netInputTypes);
		return net->getFLOPS(layerId, toMatShapes(netInputShapes), *netInputTypes);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveDnnNetGetLayerTypes(cv::dnn::Net* net, std::vector<cv::String>* layerTypes)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		net->getLayerTypes(*layerTypes);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

int cveDnnNetGetLayersCount(cv::dnn::Net* net, cv::String* layerType)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		return net->getLayersCount(*layerType);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveDnnNetSetInputShape(cv::dnn::Net* net, cv::String* inputName, std::vector<int>* shape)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		net->setInputShape(*inputName, cv::MatShape(*shape));
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveDnnNetFinalizeNet(cv::dnn::Net* net)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		net->finalizeNet();
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

int cveDnnNetGetTracingMode(cv::dnn::Net* net)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		return static_cast<int>(net->getTracingMode());
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveDnnNetSetTracingMode(cv::dnn::Net* net, int mode)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		net->setTracingMode(static_cast<cv::dnn::TracingMode>(mode));
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

int cveDnnNetGetProfilingMode(cv::dnn::Net* net)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		return static_cast<int>(net->getProfilingMode());
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveDnnNetSetProfilingMode(cv::dnn::Net* net, int mode)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		net->setProfilingMode(static_cast<cv::dnn::ProfilingMode>(mode));
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

int cveDnnNetGetModelFormat(cv::dnn::Net* net)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		return static_cast<int>(net->getModelFormat());
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveDnnNetGetPerfProfile2(
	cv::dnn::Net* net,
	std::vector<cv::String>* names,
	std::vector<cv::String>* times,
	std::vector<cv::String>* counts)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		try
		{
			net->getPerfProfile(*names, *times, *counts);
		}
		catch (const std::length_error&)
		{
			// OpenCV fails this way if there was no forward pass yet
			names->clear();
			times->clear();
			counts->clear();
		}
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveModelSetInputScale2(cv::dnn::Model* model, cv::Scalar* scale)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		model->setInputScale(*scale);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveModelSetOutputNames(cv::dnn::Model* model, std::vector<cv::String>* outputNames)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		model->setOutputNames(*outputNames);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveModelEnableWinograd(cv::dnn::Model* model, bool useWinograd)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		model->enableWinograd(useWinograd);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

bool cveDnnClassificationModelGetEnableSoftmaxPostProcessing(cv::dnn::ClassificationModel* classificationModel)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		return classificationModel->getEnableSoftmaxPostProcessing();
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

void cveDnnClassificationModelSetEnableSoftmaxPostProcessing(cv::dnn::ClassificationModel* classificationModel, bool enable)
{
	try
	{
	#ifdef HAVE_OPENCV_DNN
		classificationModel->setEnableSoftmaxPostProcessing(enable);
	#else
		throw_no_dnn();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
