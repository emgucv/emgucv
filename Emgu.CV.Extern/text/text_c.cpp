//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#include "text_c.h"
#ifdef HAVE_OPENCV_TEXT
#include "opencv2/imgproc.hpp"
#endif
#include <cmath>

#ifdef HAVE_OPENCV_TEXT
namespace
{
	typedef cv::text::OCRHMMDecoder::ClassifierCallback HmmClassifier;
	typedef cv::text::OCRBeamSearchDecoder::ClassifierCallback BeamSearchClassifier;

	void checkVocabulary(const std::string& vocabulary)
	{
		CV_Assert(!vocabulary.empty());
		// OpenCV handles each byte as a character
		for (const char c : vocabulary)
			CV_Assert(static_cast<unsigned char>(c) < 128 && "The vocabulary can only have ASCII characters");
	}

	// OpenCV sorts by these values, which can crash with NaN
	void checkProbabilities(const double* values, size_t count)
	{
		for (size_t i = 0; i < count; i++)
			CV_Assert(std::isfinite(values[i]) && values[i] >= 0 && "A probability can not be negative or NaN");
	}

	cv::Mat checkTable(const cv::_InputArray& table, size_t size)
	{
		CV_Assert(table.type() == CV_64FC1 && "The table must have 64-bit floating point values");
		CV_Assert(table.rows() == static_cast<int>(size) && table.cols() == static_cast<int>(size)
			&& "The table must have one row and one column for each character of the vocabulary");
		cv::Mat result = table.getMat().clone();
		checkProbabilities(result.ptr<double>(), result.total());
		return result;
	}

	void checkKnnModel(const cv::String& fileName)
	{
		cv::FileStorage storage(fileName, cv::FileStorage::READ);
		CV_Assert(storage.isOpened() && "The model can not be opened");
		cv::Mat features, labels;
		storage["hus"] >> features;
		storage["labels"] >> labels;
		CV_Assert(features.type() == CV_32FC1 && features.cols == 200 && !labels.empty() && labels.channels() == 1);
		// OpenCV uses the labels as indices and only ignores negative ones. Its own model has a sample with -1.
		double minLabel, maxLabel;
		cv::minMaxLoc(labels, &minLabel, &maxLabel);
		CV_Assert(minLabel >= -1 && maxLabel < 62 && "The model can have at most 62 classes");
	}

	// Classifiers that are written in managed code. The evaluate functions return false if there was an exception.
	class ManagedHmmClassifier : public HmmClassifier
	{
	public:
		ManagedHmmClassifier(OcrHmmEvaluateCallback evaluate, OcrReleaseCallback release, void* userData)
			: _evaluate(evaluate), _release(release), _userData(userData)
		{
		}

		~ManagedHmmClassifier() CV_OVERRIDE { _release(_userData); }

		void eval(cv::InputArray image, std::vector<int>& classes, std::vector<double>& confidences) CV_OVERRIDE
		{
			classes.clear();
			confidences.clear();
			cv::Mat m = image.getMat();
			if (!_evaluate(&m, &classes, &confidences, _userData))
				CV_Error(cv::Error::StsError, "The classifier failed");
		}

	private:
		OcrHmmEvaluateCallback _evaluate;
		OcrReleaseCallback _release;
		void* _userData;
	};

	class ManagedBeamSearchClassifier : public BeamSearchClassifier
	{
	public:
		ManagedBeamSearchClassifier(OcrBeamSearchEvaluateCallback evaluate, OcrReleaseCallback release, void* userData)
			: _evaluate(evaluate), _release(release), _userData(userData)
		{
		}

		~ManagedBeamSearchClassifier() CV_OVERRIDE { _release(_userData); }

		void eval(cv::InputArray image, std::vector<std::vector<double>>& windows, std::vector<int>& segmentation) CV_OVERRIDE
		{
			windows.clear();
			segmentation.clear();
			cv::Mat m = image.getMat();
			std::vector<double> probabilities;
			int count = 0;
			if (!_evaluate(&m, &probabilities, &count, _userData))
				CV_Error(cv::Error::StsError, "The classifier failed");
			if (count <= 0)
				return;
			CV_Assert(probabilities.size() % count == 0);
			const size_t size = probabilities.size() / count;
			for (int i = 0; i < count; i++)
			{
				windows.emplace_back(probabilities.begin() + i * size, probabilities.begin() + (i + 1) * size);
				segmentation.push_back(i);
			}
		}

	private:
		OcrBeamSearchEvaluateCallback _evaluate;
		OcrReleaseCallback _release;
		void* _userData;
	};

	// The decoders use the results of a classifier as indices and don't check them
	class CheckedHmmClassifier : public HmmClassifier
	{
	public:
		CheckedHmmClassifier(const cv::Ptr<HmmClassifier>& classifier, int classCount)
			: _classifier(classifier), _classCount(classCount)
		{
		}

		void eval(cv::InputArray image, std::vector<int>& classes, std::vector<double>& confidences) CV_OVERRIDE
		{
			_classifier->eval(image, classes, confidences);
			CV_Assert(classes.size() == confidences.size());
			// The KNN classifier returns -1 if the model has a sample without a character
			if (!classes.empty() && classes[0] == -1)
			{
				classes.erase(classes.begin());
				confidences.erase(confidences.begin());
			}
			CV_Assert(!classes.empty() && "The classifier found no character");
			for (const int c : classes)
				CV_Assert(c >= 0 && c < _classCount && "The classifier found a class that is not in the vocabulary");
			// The KNN classifier divides by 0 if the character is the same as one of the model
			if (!std::isfinite(confidences[0]))
				confidences[0] = 1;
		}

	private:
		cv::Ptr<HmmClassifier> _classifier;
		int _classCount;
	};

	class CheckedBeamSearchClassifier : public BeamSearchClassifier
	{
	public:
		CheckedBeamSearchClassifier(const cv::Ptr<BeamSearchClassifier>& classifier, size_t classCount)
			: _classifier(classifier), _classCount(classCount)
		{
		}

		void eval(cv::InputArray image, std::vector<std::vector<double>>& windows, std::vector<int>& segmentation) CV_OVERRIDE
		{
			_classifier->eval(image, windows, segmentation);
			CV_Assert(windows.size() == segmentation.size());
			for (const std::vector<double>& window : windows)
			{
				CV_Assert(window.size() == _classCount && "The classifier must return one probability for each character of the vocabulary");
				checkProbabilities(window.data(), window.size());
			}
		}

	private:
		cv::Ptr<BeamSearchClassifier> _classifier;
		size_t _classCount;
	};

	// OpenCV splits a line into words, but it drops the last column of a word before a space. If a word has only one
	// column, it is empty then, and OpenCV crashes. Remove these words.
	void removeNarrowWords(cv::Mat& mask)
	{
		for (;;)
		{
			std::vector<std::vector<cv::Point>> contours;
			cv::findContours(mask, contours, cv::RETR_EXTERNAL, cv::CHAIN_APPROX_SIMPLE);
			if (contours.size() < 6)
				return; // OpenCV doesn't split it
			cv::Mat used;
			cv::reduce(mask, used, 0, cv::REDUCE_MAX);
			std::vector<int> starts, ends; // The last column before each space, and the last column of the space
			int last = -1;
			double total = 0;
			for (int x = 0; x < used.cols; x++)
			{
				if (!used.at<uchar>(0, x))
					continue;
				if (last >= 0 && x - last > 1)
				{
					starts.push_back(last);
					ends.push_back(x - 1);
					total += x - last - 1;
				}
				last = x;
			}
			CV_Assert(!starts.empty() && "At least one character of a longer text must have a space next to it");
			bool changed = false;
			int wordStart = 0;
			for (size_t i = 0; i < starts.size(); i++)
			{
				const double mean = total / starts.size();
				if (!(ends[i] - starts[i] > mean + mean * 1.1))
					continue;
				if (starts[i] > wordStart && cv::countNonZero(used.colRange(wordStart, starts[i])) == 0)
				{
					mask.col(starts[i]).setTo(0);
					changed = true;
				}
				wordStart = ends[i];
			}
			if (!changed)
				return;
		}
	}

	// The OpenCV decoders keep data of the last image, which is wrong for the next one. So create one for each image.
	class HmmDecoder : public cv::text::BaseOCR
	{
	public:
		HmmDecoder(const cv::Ptr<HmmClassifier>& classifier, const std::string& vocabulary, const cv::_InputArray& transition, const cv::_InputArray& emission)
			: _vocabulary(vocabulary)
		{
			checkVocabulary(vocabulary);
			CV_Assert(classifier);
			// OpenCV always uses a table with this size
			CV_CheckLE(vocabulary.size(), static_cast<size_t>(62), "OpenCV supports at most 62 characters");
			_transition = checkTable(transition, vocabulary.size());
			_emission = emission.empty()
				? cv::Mat(cv::Mat::eye(static_cast<int>(vocabulary.size()), static_cast<int>(vocabulary.size()), CV_64FC1))
				: checkTable(emission, vocabulary.size());
			_classifier = cv::makePtr<CheckedHmmClassifier>(classifier, static_cast<int>(vocabulary.size()));
		}

		void run(cv::Mat& image, std::string& text, std::vector<cv::Rect>* rects, std::vector<std::string>* texts, std::vector<float>* confidences, int level) CV_OVERRIDE
		{
			CV_Assert(image.type() == CV_8UC1 && "Without a mask, the image must be a binary image with one channel");
			if (prepare(image, text, rects, texts, confidences))
				create()->run(image, text, rects, texts, confidences, level);
		}

		void run(cv::Mat& image, cv::Mat& mask, std::string& text, std::vector<cv::Rect>* rects, std::vector<std::string>* texts, std::vector<float>* confidences, int level) CV_OVERRIDE
		{
			CV_Assert(mask.type() == CV_8UC1 && mask.size() == image.size());
			if (prepare(mask, text, rects, texts, confidences))
				create()->run(image, mask, text, rects, texts, confidences, level);
		}

	private:
		// Returns false if there is nothing to recognize. OpenCV crashes then.
		static bool prepare(cv::Mat& mask, std::string& text, std::vector<cv::Rect>* rects, std::vector<std::string>* texts, std::vector<float>* confidences)
		{
			text.clear();
			if (rects)
				rects->clear();
			if (texts)
				texts->clear();
			if (confidences)
				confidences->clear();
			if (cv::countNonZero(mask) == 0)
				return false;
			removeNarrowWords(mask);
			return true;
		}

		cv::Ptr<cv::text::OCRHMMDecoder> create() const
		{
			return cv::text::OCRHMMDecoder::create(_classifier, _vocabulary, _transition, _emission.clone());
		}

		cv::Ptr<HmmClassifier> _classifier;
		std::string _vocabulary;
		cv::Mat _transition;
		cv::Mat _emission;
	};

	class BeamSearchDecoder : public cv::text::BaseOCR
	{
	public:
		BeamSearchDecoder(const cv::Ptr<BeamSearchClassifier>& classifier, const std::string& vocabulary, const cv::_InputArray& transition, int beamSize)
			: _vocabulary(vocabulary), _beamSize(beamSize)
		{
			checkVocabulary(vocabulary);
			CV_Assert(classifier);
			CV_CheckGT(beamSize, 0, "The beam size must be positive");
			_transition = checkTable(transition, vocabulary.size());
			_classifier = cv::makePtr<CheckedBeamSearchClassifier>(classifier, vocabulary.size());
		}

		void run(cv::Mat& image, std::string& text, std::vector<cv::Rect>* rects, std::vector<std::string>* texts, std::vector<float>* confidences, int level) CV_OVERRIDE
		{
			cv::text::OCRBeamSearchDecoder::create(_classifier, _vocabulary, _transition, cv::noArray(), cv::text::OCR_DECODER_VITERBI, _beamSize)
				->run(image, text, rects, texts, confidences, level);
		}

		void run(cv::Mat& image, cv::Mat&, std::string& text, std::vector<cv::Rect>* rects, std::vector<std::string>* texts, std::vector<float>* confidences, int level) CV_OVERRIDE
		{
			run(image, text, rects, texts, confidences, level); // OpenCV ignores the mask, too
		}

	private:
		cv::Ptr<BeamSearchClassifier> _classifier;
		std::string _vocabulary;
		cv::Mat _transition;
		int _beamSize;
	};
}
#endif


//ERFilter
cv::text::ERFilter* cveERFilterNM1Create(
	cv::String* classifier,
	int thresholdDelta,
	float minArea,
	float maxArea,
	float minProbability,
	bool nonMaxSuppression,
	float minProbabilityDiff,
	cv::Ptr<cv::text::ERFilter>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_TEXT
		cv::Ptr<cv::text::ERFilter> filter = cv::text::createERFilterNM1(cv::text::loadClassifierNM1(*classifier), thresholdDelta, minArea, maxArea, minProbability, nonMaxSuppression, minProbabilityDiff);
		*sharedPtr = new cv::Ptr<cv::text::ERFilter>(filter);
		return filter.get();
#else
		throw_no_text();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
cv::text::ERFilter* cveERFilterNM2Create(cv::String* classifier, float minProbability, cv::Ptr<cv::text::ERFilter>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_TEXT
		cv::Ptr<cv::text::ERFilter> filter = cv::text::createERFilterNM2(cv::text::loadClassifierNM2(*classifier), minProbability);
		*sharedPtr = new cv::Ptr<cv::text::ERFilter>(filter);
		return filter.get();
#else
		throw_no_text();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveERFilterRelease(cv::Ptr<cv::text::ERFilter>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_TEXT
		delete *sharedPtr;
		*sharedPtr = 0;
#else
		throw_no_text();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveERFilterRun(cv::text::ERFilter* filter, cv::_InputArray* image, std::vector<cv::text::ERStat>* regions)
{
	try
	{
	#ifdef HAVE_OPENCV_TEXT
		filter->run(*image, *regions);
	#else
		throw_no_text();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveERGrouping(
	cv::_InputArray* image, cv::_InputArray* channels,
	std::vector<cv::text::ERStat>** regions, int count,
	std::vector< std::vector<cv::Vec2i> >* groups, std::vector<cv::Rect>* group_rects,
	int method, cv::String* fileName, float minProbability)
{
	try
	{
	#ifdef HAVE_OPENCV_TEXT
		std::vector< std::vector< cv::text::ERStat > > statVecs;
		for (int i = 0; i < count; i++)
		{
			statVecs.push_back(*regions[i]);
		}

		cv::text::erGrouping(*image, *channels, statVecs, *groups, *group_rects, method, *fileName, minProbability);
	#else
		throw_no_text();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveMSERsToERStats(
	cv::_InputArray* image,
	std::vector< std::vector< cv::Point > >* contours,
	std::vector< std::vector< cv::text::ERStat> >* regions)
{
	try
	{
	#ifdef HAVE_OPENCV_TEXT
		cv::text::MSERsToERStats(*image, *contours, *regions);
	#else
		throw_no_text();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveComputeNMChannels(cv::_InputArray* src, cv::_OutputArray* channels, int mode)
{
	try
	{
	#ifdef HAVE_OPENCV_TEXT
		cv::text::computeNMChannels(*src, *channels, mode);
	#else
		throw_no_text();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::text::TextDetectorCNN* cveTextDetectorCNNCreate(cv::String* modelArchFilename, cv::String* modelWeightsFilename, cv::Ptr<cv::text::TextDetectorCNN>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_TEXT
		cv::Ptr<cv::text::TextDetectorCNN> detector = cv::text::TextDetectorCNN::create(*modelArchFilename, *modelWeightsFilename);
		*sharedPtr = new cv::Ptr<cv::text::TextDetectorCNN>(detector);
		return detector.get();
#else
		throw_no_text();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
cv::text::TextDetectorCNN* cveTextDetectorCNNCreate2(cv::String* modelArchFilename, cv::String* modelWeightsFilename, std::vector<cv::Size>* detectionSizes, cv::Ptr<cv::text::TextDetectorCNN>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_TEXT
		cv::Ptr<cv::text::TextDetectorCNN> detector = cv::text::TextDetectorCNN::create(*modelArchFilename, *modelWeightsFilename, *detectionSizes);
		*sharedPtr = new cv::Ptr<cv::text::TextDetectorCNN>(detector);
		return detector.get();
#else
		throw_no_text();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveTextDetectorCNNDetect(cv::text::TextDetectorCNN* detector, cv::_InputArray* inputImage, std::vector<cv::Rect>* bbox, std::vector<float>* confidence)
{
	try
	{
	#ifdef HAVE_OPENCV_TEXT
		detector->detect(*inputImage, *bbox, *confidence);
	#else
		throw_no_text();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveTextDetectorCNNRelease(cv::Ptr<cv::text::TextDetectorCNN>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_TEXT
		delete* sharedPtr;
		*sharedPtr = 0;
#else
		throw_no_text();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::text::OCRHMMDecoder::ClassifierCallback* cveOCRHMMClassifierLoad(cv::String* fileName, int type, cv::Ptr<cv::text::OCRHMMDecoder::ClassifierCallback>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_TEXT
		if (type == cv::text::OCR_KNN_CLASSIFIER)
			checkKnnModel(*fileName);
		cv::Ptr<cv::text::OCRHMMDecoder::ClassifierCallback> ptr = cv::text::loadOCRHMMClassifier(*fileName, type);
		*sharedPtr = new cv::Ptr<cv::text::OCRHMMDecoder::ClassifierCallback>(ptr);
		return ptr.get();
#else
		throw_no_text();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(nullptr)
}

cv::text::OCRHMMDecoder::ClassifierCallback* cveOCRHMMClassifierCreate(OcrHmmEvaluateCallback evaluate, OcrReleaseCallback release, void* userData, cv::Ptr<cv::text::OCRHMMDecoder::ClassifierCallback>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_TEXT
		cv::Ptr<cv::text::OCRHMMDecoder::ClassifierCallback> ptr = cv::makePtr<ManagedHmmClassifier>(evaluate, release, userData);
		*sharedPtr = new cv::Ptr<cv::text::OCRHMMDecoder::ClassifierCallback>(ptr);
		return ptr.get();
#else
		throw_no_text();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(nullptr)
}

void cveOCRHMMClassifierEvaluate(cv::text::OCRHMMDecoder::ClassifierCallback* classifier, cv::_InputArray* image, std::vector<int>* classes, std::vector<double>* confidences)
{
	try
	{
#ifdef HAVE_OPENCV_TEXT
		CV_Assert(!image->empty());
		// OpenCV can change the image
		classifier->eval(image->getMat().clone(), *classes, *confidences);
		CV_Assert(classes->size() == confidences->size());
#else
		throw_no_text();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveOCRHMMClassifierRelease(cv::Ptr<cv::text::OCRHMMDecoder::ClassifierCallback>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_TEXT
		delete *sharedPtr;
		*sharedPtr = nullptr;
#else
		throw_no_text();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::text::OCRBeamSearchDecoder::ClassifierCallback* cveOCRBeamSearchClassifierLoad(cv::String* fileName, cv::Ptr<cv::text::OCRBeamSearchDecoder::ClassifierCallback>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_TEXT
		// Both decoders use the same file, but only this function checks that nothing is missing
		cv::text::loadOCRHMMClassifierCNN(*fileName);
		cv::Ptr<cv::text::OCRBeamSearchDecoder::ClassifierCallback> ptr = cv::text::loadOCRBeamSearchClassifierCNN(*fileName);
		*sharedPtr = new cv::Ptr<cv::text::OCRBeamSearchDecoder::ClassifierCallback>(ptr);
		return ptr.get();
#else
		throw_no_text();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(nullptr)
}

cv::text::OCRBeamSearchDecoder::ClassifierCallback* cveOCRBeamSearchClassifierCreate(OcrBeamSearchEvaluateCallback evaluate, OcrReleaseCallback release, void* userData, cv::Ptr<cv::text::OCRBeamSearchDecoder::ClassifierCallback>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_TEXT
		cv::Ptr<cv::text::OCRBeamSearchDecoder::ClassifierCallback> ptr = cv::makePtr<ManagedBeamSearchClassifier>(evaluate, release, userData);
		*sharedPtr = new cv::Ptr<cv::text::OCRBeamSearchDecoder::ClassifierCallback>(ptr);
		return ptr.get();
#else
		throw_no_text();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(nullptr)
}

void cveOCRBeamSearchClassifierEvaluate(cv::text::OCRBeamSearchDecoder::ClassifierCallback* classifier, cv::_InputArray* image, std::vector<double>* probabilities, int* windowCount)
{
	try
	{
#ifdef HAVE_OPENCV_TEXT
		CV_Assert(!image->empty());
		std::vector<std::vector<double>> windows;
		std::vector<int> segmentation;
		classifier->eval(image->getMat().clone(), windows, segmentation);
		probabilities->clear();
		for (const std::vector<double>& window : windows)
		{
			CV_Assert(window.size() == windows[0].size());
			probabilities->insert(probabilities->end(), window.begin(), window.end());
		}
		*windowCount = static_cast<int>(windows.size());
#else
		throw_no_text();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveOCRBeamSearchClassifierRelease(cv::Ptr<cv::text::OCRBeamSearchDecoder::ClassifierCallback>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_TEXT
		delete *sharedPtr;
		*sharedPtr = nullptr;
#else
		throw_no_text();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveCreateOCRHMMTransitionsTable(cv::String* vocabulary, std::vector<cv::String>* lexicon, cv::_OutputArray* transitionProbabilities)
{
	try
	{
#ifdef HAVE_OPENCV_TEXT
		checkVocabulary(*vocabulary);
		for (const cv::String& word : *lexicon)
			CV_Assert(!word.empty() && "A word in the lexicon is empty");
		cv::Mat table;
		std::string v = *vocabulary;
		cv::text::createOCRHMMTransitionsTable(v, *lexicon, table);
		// OpenCV divides by 0 for the characters that no word has
		for (int i = 0; i < table.rows; i++)
			for (int j = 0; j < table.cols; j++)
				if (!std::isfinite(table.at<double>(i, j)))
					table.at<double>(i, j) = 0;
		table.copyTo(*transitionProbabilities);
#else
		throw_no_text();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::text::BaseOCR* cveOCRHMMDecoderCreate(cv::Ptr<cv::text::OCRHMMDecoder::ClassifierCallback>* classifier, cv::String* vocabulary, cv::_InputArray* transitionProbabilities, cv::_InputArray* emissionProbabilities, cv::Ptr<cv::text::BaseOCR>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_TEXT
		cv::Ptr<cv::text::BaseOCR> ptr = cv::makePtr<HmmDecoder>(*classifier, *vocabulary, *transitionProbabilities, emissionProbabilities ? *emissionProbabilities : static_cast<const cv::_InputArray&>(cv::noArray()));
		*sharedPtr = new cv::Ptr<cv::text::BaseOCR>(ptr);
		return ptr.get();
#else
		throw_no_text();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(nullptr)
}

cv::text::BaseOCR* cveOCRBeamSearchDecoderCreate(cv::Ptr<cv::text::OCRBeamSearchDecoder::ClassifierCallback>* classifier, cv::String* vocabulary, cv::_InputArray* transitionProbabilities, int beamSize, cv::Ptr<cv::text::BaseOCR>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_TEXT
		cv::Ptr<cv::text::BaseOCR> ptr = cv::makePtr<BeamSearchDecoder>(*classifier, *vocabulary, *transitionProbabilities, beamSize);
		*sharedPtr = new cv::Ptr<cv::text::BaseOCR>(ptr);
		return ptr.get();
#else
		throw_no_text();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(nullptr)
}

void cveBaseOCRRun(cv::text::BaseOCR* ocr, cv::_InputArray* image, cv::_InputArray* mask, cv::String* text, std::vector<cv::Rect>* rects, std::vector<cv::String>* texts, std::vector<float>* confidences)
{
	try
	{
#ifdef HAVE_OPENCV_TEXT
		CV_Assert(!image->empty());
		// OpenCV can change the image
		cv::Mat imageMat = image->getMat().clone();
		std::string result;
		if (mask && !mask->empty())
		{
			cv::Mat maskMat = mask->getMat().clone();
			ocr->run(imageMat, maskMat, result, rects, texts, confidences, cv::text::OCR_LEVEL_WORD);
		}
		else
			ocr->run(imageMat, result, rects, texts, confidences, cv::text::OCR_LEVEL_WORD);
		*text = result;
#else
		throw_no_text();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveBaseOCRRelease(cv::Ptr<cv::text::BaseOCR>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_TEXT
		delete *sharedPtr;
		*sharedPtr = nullptr;
#else
		throw_no_text();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
