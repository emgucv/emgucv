//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#include "ml_c.h"
#include <climits>
#include <cstring>
#include <fstream>

#ifdef HAVE_OPENCV_ML
namespace
{
	// The training data keeps its input. Copy it if the matrix doesn't own its data, for example if it is from a .NET array.
	cv::Mat keep(const cv::_InputArray* input)
	{
		cv::Mat m;
		if (input)
			m = input->getMat();
		return m.empty() || (m.u && input->isMat()) ? m : m.clone();
	}

	// OpenCV accepts integer samples, but then reads them as floating point numbers
	cv::Mat getFloatSamples(const cv::_InputArray* input)
	{
		cv::Mat m = keep(input);
		if (m.type() == CV_32SC1)
		{
			cv::Mat f;
			m.convertTo(f, CV_32F);
			return f;
		}
		return m;
	}

	// The number of all samples. getNSamples is the number of used samples.
	int getRowCount(const cv::ml::TrainData* data)
	{
		const cv::Mat samples = data->getSamples();
		return data->getLayout() == cv::ml::ROW_SAMPLE ? samples.rows : samples.cols;
	}

	// The indices, or all of them if there are none
	cv::Mat getIndices(const cv::_InputArray* idx, int count)
	{
		cv::Mat m;
		if (idx)
			m = idx->getMat();
		if (m.empty())
		{
			m.create(1, count, CV_32S);
			for (int i = 0; i < count; i++)
				m.at<int>(i) = i;
			return m;
		}
		CV_Assert(m.checkVector(1, CV_32S) > 0);
		m = m.reshape(1, 1);
		for (int i = 0; i < m.cols; i++)
			CV_Assert(m.at<int>(i) >= 0 && m.at<int>(i) < count);
		return m;
	}

	// OpenCV checks the number of variables for the other models
	void checkTreeVariables(const cv::ml::StatModel* model, int count, int flags)
	{
		if (dynamic_cast<const cv::ml::DTrees*>(model) && model->isTrained() && !(flags & cv::ml::StatModel::COMPRESSED_INPUT))
			CV_CheckEQ(count, model->getVarCount(), "The samples must have the same number of variables as the training samples");
	}

	cv::ml::DTrees* getTrees(cv::ml::StatModel* model)
	{
		cv::ml::DTrees* trees = dynamic_cast<cv::ml::DTrees*>(model);
		CV_Assert(trees);
		return trees;
	}

	// The number of columns in the first line with data. OpenCV doesn't check the indices of the responses.
	int countCsvColumns(const std::string& fileName, int headerLineCount, char delimiter)
	{
		std::ifstream file(fileName);
		CV_Assert(file.is_open() && "The file can not be opened");
		const char delimiters[] = { ' ', delimiter, '\0' };
		std::string line;
		for (int i = 0; std::getline(file, line); i++)
		{
			if (i < headerLineCount)
				continue;
			CV_Assert(line.size() < 999999 && "A line is too long");
			const size_t start = line.find_first_not_of(" \t\r\n\v\f");
			if (start != std::string::npos && line[start] == '#')
				continue;
			line.erase(line.find_last_not_of(" \t\r\n\v\f") + 1);
			int count = 0;
			for (size_t p = line.find_first_not_of(delimiters); p != std::string::npos; p = line.find_first_not_of(delimiters, p))
			{
				count++;
				p = line.find_first_of(delimiters, p);
				if (p == std::string::npos)
					break;
			}
			CV_Assert(count > 0 && "The file has no data");
			return count;
		}
		CV_Error(cv::Error::StsBadArg, "The file has no data");
	}
}
#endif


bool cveStatModelTrain(cv::ml::StatModel* model, cv::_InputArray* samples, int layout, cv::_InputArray* responses)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		return model->train(getFloatSamples(samples), layout, *responses);
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(false)
}
bool cveStatModelTrainWithData(cv::ml::StatModel* model, cv::ml::TrainData* data, int flags)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		cv::Ptr<cv::ml::TrainData> p(data, [](cv::ml::TrainData*) {});
		return model->train(p, flags);
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(false)
}
float cveStatModelPredict(cv::ml::StatModel* model, cv::_InputArray* samples, cv::_OutputArray* results, int flags)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		checkTreeVariables(model, samples->cols(), flags);
		return model->predict(*samples, results ? *results : static_cast<cv::OutputArray>(cv::noArray()), flags);
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

cv::ml::TrainData* cveTrainDataCreate(
	cv::_InputArray* samples, int layout, cv::_InputArray* responses,
	cv::_InputArray* varIdx, cv::_InputArray* sampleIdx,
	cv::_InputArray* sampleWeights, cv::_InputArray* varType,
	cv::Ptr<cv::ml::TrainData>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		cv::Ptr<cv::ml::TrainData> ptr = cv::ml::TrainData::create(
			getFloatSamples(samples), layout, keep(responses), keep(varIdx), keep(sampleIdx), keep(sampleWeights), keep(varType));
		*sharedPtr = new cv::Ptr<cv::ml::TrainData>(ptr);
		return ptr.get();
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveTrainDataRelease(cv::Ptr<cv::ml::TrainData>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		delete *sharedPtr;
		*sharedPtr = 0;
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//CvNormalBayesClassifier
cv::ml::NormalBayesClassifier* cveNormalBayesClassifierDefaultCreate(cv::ml::StatModel** statModel, cv::Algorithm** algorithm, cv::Ptr<cv::ml::NormalBayesClassifier>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		cv::Ptr<cv::ml::NormalBayesClassifier> ptr = cv::ml::NormalBayesClassifier::create();
		*sharedPtr = new cv::Ptr<cv::ml::NormalBayesClassifier>(ptr);
		cv::ml::NormalBayesClassifier* p = ptr.get();
		*statModel = dynamic_cast<cv::ml::StatModel*>(p);
		*algorithm = dynamic_cast<cv::Algorithm*> (p);
		return p;
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveNormalBayesClassifierRelease(cv::ml::NormalBayesClassifier** classifier, cv::Ptr<cv::ml::NormalBayesClassifier>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		delete *sharedPtr;
		*classifier = 0;
		*sharedPtr = 0;
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//KNearest
cv::ml::KNearest* cveKNearestCreate(cv::ml::StatModel** statModel, cv::Algorithm** algorithm, cv::Ptr<cv::ml::KNearest>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		//cv::ml::KNearest::Params p(defaultK, isClassifier);
		cv::Ptr<cv::ml::KNearest> ptr = cv::ml::KNearest::create();
		*sharedPtr = new cv::Ptr<cv::ml::KNearest>(ptr);
		cv::ml::KNearest* r = ptr.get();
		*statModel = dynamic_cast<cv::ml::StatModel*>(r);
		*algorithm = dynamic_cast<cv::Algorithm*>(r);
		return r;
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveKNearestRelease(cv::Ptr<cv::ml::KNearest>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		delete *sharedPtr;
		*sharedPtr = 0;
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
float cveKNearestFindNearest(
	cv::ml::KNearest* classifier,
	cv::_InputArray* samples,
	int k,
	cv::_OutputArray* results,
	cv::_OutputArray* neighborResponses,
	cv::_OutputArray* dist)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		return classifier->findNearest(
			*samples,
			k,
			*results,
			neighborResponses ? *neighborResponses : static_cast<cv::OutputArray>(cv::noArray()),
			dist ? *dist : static_cast<cv::OutputArray>(cv::noArray()));
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

//EM

cv::ml::EM* cveEMDefaultCreate(cv::ml::StatModel** statModel, cv::Algorithm** algorithm, cv::Ptr<cv::ml::EM>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		cv::Ptr<cv::ml::EM> ptr = cv::ml::EM::create();
		*sharedPtr = new cv::Ptr<cv::ml::EM>(ptr);
		cv::ml::EM* em = ptr.get();
		*statModel = dynamic_cast<cv::ml::StatModel*>(em);
		*algorithm = dynamic_cast<cv::Algorithm*>(em);
		return em;
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveEMTrainE(
	cv::ml::EM* model,
	cv::_InputArray* samples,
	cv::_InputArray* means0,
	cv::_InputArray* covs0,
	cv::_InputArray* weights0,
	cv::_OutputArray* logLikelihoods,
	cv::_OutputArray* labels,
	cv::_OutputArray* probs,
	cv::ml::StatModel** statModel, cv::Algorithm** algorithm)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		model->trainE(
			*samples,
			*means0,
			covs0 ? *covs0 : static_cast<cv::InputArray>(cv::noArray()),
			weights0 ? *weights0 : static_cast<cv::InputArray>(cv::noArray()),
			logLikelihoods ? *logLikelihoods : static_cast<cv::OutputArray>(cv::noArray()),
			labels ? *labels : static_cast<cv::OutputArray>(cv::noArray()),
			probs ? *probs : static_cast<cv::OutputArray>(cv::noArray()));
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveEMTrainM(
	cv::ml::EM* model,
	cv::_InputArray* samples,
	cv::_InputArray* probs0,
	cv::_OutputArray* logLikelihoods,
	cv::_OutputArray* labels,
	cv::_OutputArray* probs,
	cv::ml::StatModel** statModel, cv::Algorithm** algorithm)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		model->trainM(
			*samples,
			*probs0,
			logLikelihoods ? *logLikelihoods : static_cast<cv::OutputArray>(cv::noArray()),
			labels ? *labels : static_cast<cv::OutputArray>(cv::noArray()),
			probs ? *probs : static_cast<cv::OutputArray>(cv::noArray()));
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveEMPredict(cv::ml::EM* model, cv::_InputArray* sample, cv::Point2d* result, cv::_OutputArray* probs)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		cv::Vec2d vec = model->predict(*sample, probs ? *probs : static_cast<cv::OutputArray>(cv::noArray()));
		result->x = vec(0);
		result->y = vec(1);
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveEMRelease(cv::ml::EM** model, cv::Ptr<cv::ml::EM>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		delete *sharedPtr;
		*model = 0;
		*sharedPtr = 0;
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
//SVM
cv::ml::SVM* cveSVMDefaultCreate(cv::ml::StatModel** model, cv::Algorithm** algorithm, cv::Ptr<cv::ml::SVM>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		cv::Ptr<cv::ml::SVM> ptr = cv::ml::SVM::create();
		*sharedPtr = new cv::Ptr<cv::ml::SVM>(ptr);
		cv::ml::SVM* svm = ptr.get();
		*model = dynamic_cast<cv::ml::StatModel*>(svm);
		*algorithm = dynamic_cast<cv::Algorithm*>(svm);
		return svm;
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

bool cveSVMTrainAuto(
	cv::ml::SVM* model, cv::ml::TrainData* trainData, int kFold,
	cv::ml::ParamGrid* CGrid,
	cv::ml::ParamGrid* gammaGrid,
	cv::ml::ParamGrid* pGrid,
	cv::ml::ParamGrid* nuGrid,
	cv::ml::ParamGrid* coefGrid,
	cv::ml::ParamGrid* degreeGrid,
	bool balanced)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		cv::Ptr<cv::ml::TrainData> td(trainData, [](cv::ml::TrainData*){});
		return model->trainAuto(
			td, kFold,
			*CGrid, *gammaGrid, *pGrid, *nuGrid, *coefGrid, *degreeGrid,
			balanced);
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

void cveSVMGetDefaultGrid(int gridType, cv::ml::ParamGrid* grid)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		cv::ml::ParamGrid defaultGrid = cv::ml::SVM::getDefaultGrid(gridType);
		memcpy(grid, &defaultGrid, sizeof(cv::ml::ParamGrid));
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveSVMRelease(cv::ml::SVM** model, cv::Ptr<cv::ml::SVM>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		delete *sharedPtr;
		*model = 0;
		*sharedPtr = 0;
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

CVAPI(void) cveSVMGetSupportVectors(cv::ml::SVM* model, cv::Mat* supportVectors)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		model->getSupportVectors().copyTo(*supportVectors);
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//ANN_MLP
//cv::ml::ANN_MLP::Params* CvANN_MLPParamsCreate(
//   cv::Mat* layerSizes, int activateFunc, double fparam1, double fparam2,
//   CvTermCriteria* termCrit, int trainMethod, double param1, double param2)
//{
//   return new cv::ml::ANN_MLP::Params(*layerSizes, activateFunc, fparam1, fparam2, *termCrit, trainMethod, param1, param2);
//}
//void CvANN_MLPParamsRelease(cv::ml::ANN_MLP::Params** p)
//{
//   delete *p;
//   *p = 0;
//}
cv::ml::ANN_MLP* cveANN_MLPCreate(cv::ml::StatModel** model, cv::Algorithm** algorithm, cv::Ptr<cv::ml::ANN_MLP>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		cv::Ptr<cv::ml::ANN_MLP> ptr = cv::ml::ANN_MLP::create();
		*sharedPtr = new cv::Ptr<cv::ml::ANN_MLP>(ptr);
		cv::ml::ANN_MLP* r = ptr.get();
		*model = dynamic_cast<cv::ml::StatModel*>(r);
		*algorithm = dynamic_cast<cv::Algorithm*>(r);
		return r;
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveANN_MLPSetLayerSizes(cv::ml::ANN_MLP* model, cv::_InputArray* layerSizes)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		model->setLayerSizes(*layerSizes);
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveANN_MLPSetTrainMethod(cv::ml::ANN_MLP* model, int method, double param1, double param2)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		model->setTrainMethod(method, param1, param2);
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveANN_MLPSetActivationFunction(cv::ml::ANN_MLP* model, int type, double param1, double param2)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		model->setActivationFunction(type, param1, param2);
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
void cveANN_MLPRelease(cv::ml::ANN_MLP** model, cv::Ptr<cv::ml::ANN_MLP>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		delete *sharedPtr;
		*model = 0;
		*sharedPtr = 0;
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//Decision Tree
cv::ml::DTrees* cveDTreesCreate(cv::ml::StatModel** statModel, cv::Algorithm** algorithm, cv::Ptr<cv::ml::DTrees>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		cv::Ptr<cv::ml::DTrees> ptr = cv::ml::DTrees::create();
		*sharedPtr = new cv::Ptr<cv::ml::DTrees>(ptr);
		cv::ml::DTrees* dtree = ptr.get();
		*statModel = dynamic_cast<cv::ml::StatModel*>(dtree);
		*algorithm = dynamic_cast<cv::Algorithm*>(dtree);
		return dtree;
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveDTreesRelease(cv::ml::DTrees** model, cv::Ptr<cv::ml::DTrees>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		delete *sharedPtr;
		*model = 0;
		*sharedPtr = 0;
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//Random Tree

cv::ml::RTrees* cveRTreesCreate(cv::ml::StatModel** statModel, cv::Algorithm** algorithm, cv::Ptr<cv::ml::RTrees>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		cv::Ptr<cv::ml::RTrees> ptr = cv::ml::RTrees::create();
		*sharedPtr = new cv::Ptr<cv::ml::RTrees>(ptr);
		cv::ml::RTrees* rtrees = ptr.get();
		*statModel = dynamic_cast<cv::ml::StatModel*>(rtrees);
		*algorithm = dynamic_cast<cv::Algorithm*>(rtrees);
		return rtrees;
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveRTreesGetVotes(cv::ml::RTrees* model, cv::_InputArray* samples, cv::_OutputArray* results, int flags)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		model->getVotes(*samples, *results, flags);
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveRTreesRelease(cv::ml::RTrees** model, cv::Ptr<cv::ml::RTrees>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		delete *sharedPtr;
		*model = 0;
		*sharedPtr = 0;
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::ml::Boost* cveBoostCreate(cv::ml::StatModel** statModel, cv::Algorithm** algorithm, cv::Ptr<cv::ml::Boost>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		cv::Ptr<cv::ml::Boost> ptr = cv::ml::Boost::create();
		*sharedPtr = new cv::Ptr<cv::ml::Boost>(ptr);
		cv::ml::Boost* boost = ptr.get();
		*statModel = dynamic_cast<cv::ml::StatModel*>(boost);
		*algorithm = dynamic_cast<cv::Algorithm*>(boost);
		return boost;
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}
void cveBoostRelease(cv::ml::Boost** model, cv::Ptr<cv::ml::Boost>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		delete *sharedPtr;
		*model = 0;
		*sharedPtr = 0;
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
//LogisticRegression
cv::ml::LogisticRegression* cveLogisticRegressionCreate(cv::ml::StatModel** statModel, cv::Algorithm** algorithm, cv::Ptr<cv::ml::LogisticRegression>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		cv::Ptr<cv::ml::LogisticRegression> ptr = cv::ml::LogisticRegression::create();
		*sharedPtr = new cv::Ptr<cv::ml::LogisticRegression>(ptr);
		cv::ml::LogisticRegression* model = ptr.get();
		*statModel = dynamic_cast<cv::ml::StatModel*>(model);
		*algorithm = dynamic_cast<cv::Algorithm*>(model);
		return model;
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveLogisticRegressionRelease(cv::ml::LogisticRegression** model, cv::Ptr<cv::ml::LogisticRegression>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		delete *sharedPtr;
		*model = 0;
		*sharedPtr = 0;
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

//SVMSGD
cv::ml::SVMSGD* cveSVMSGDDefaultCreate(cv::ml::StatModel** statModel, cv::Algorithm** algorithm, cv::Ptr<cv::ml::SVMSGD>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		cv::Ptr<cv::ml::SVMSGD> ptr = cv::ml::SVMSGD::create();
		*sharedPtr = new cv::Ptr<cv::ml::SVMSGD>(ptr);
		cv::ml::SVMSGD* model = ptr.get();
		*statModel = dynamic_cast<cv::ml::StatModel*>(model);
		*algorithm = dynamic_cast<cv::Algorithm*>(model);
		return model;
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveSVMSGDRelease(cv::ml::SVMSGD** model, cv::Ptr<cv::ml::SVMSGD>** sharedPtr)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		delete *sharedPtr;
		*model = 0;
		*sharedPtr = 0;
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveSVMSGDSetOptimalParameters(cv::ml::SVMSGD* model, int svmsgdType, int marginType)
{
	try
	{
	#ifdef HAVE_OPENCV_ML
		model->setOptimalParameters(svmsgdType, marginType);
	#else
		throw_no_ml();
	#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataGetSamples(cv::ml::TrainData* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getSamples().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataGetMissing(cv::ml::TrainData* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getMissing().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataGetTrainResponses(cv::ml::TrainData* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getTrainResponses().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataGetTrainNormCatResponses(cv::ml::TrainData* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		if (model->getResponseType() == cv::ml::VAR_CATEGORICAL)
			model->getTrainNormCatResponses().copyTo(*result);
		else
			result->release();
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataGetTestResponses(cv::ml::TrainData* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getTestResponses().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataGetTestNormCatResponses(cv::ml::TrainData* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		if (model->getResponseType() == cv::ml::VAR_CATEGORICAL)
			model->getTestNormCatResponses().copyTo(*result);
		else
			result->release();
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataGetResponses(cv::ml::TrainData* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getResponses().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataGetNormCatResponses(cv::ml::TrainData* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getNormCatResponses().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataGetSampleWeights(cv::ml::TrainData* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getSampleWeights().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataGetTrainSampleWeights(cv::ml::TrainData* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getTrainSampleWeights().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataGetTestSampleWeights(cv::ml::TrainData* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getTestSampleWeights().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataGetVarIdx(cv::ml::TrainData* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getVarIdx().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataGetVarType(cv::ml::TrainData* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getVarType().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataGetVarSymbolFlags(cv::ml::TrainData* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getVarSymbolFlags().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataGetTrainSampleIdx(cv::ml::TrainData* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getTrainSampleIdx().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataGetTestSampleIdx(cv::ml::TrainData* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getTestSampleIdx().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataGetTestSamples(cv::ml::TrainData* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getTestSamples().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataGetDefaultSubstValues(cv::ml::TrainData* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getDefaultSubstValues().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataGetClassLabels(cv::ml::TrainData* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getClassLabels().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataGetCatOfs(cv::ml::TrainData* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getCatOfs().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataGetCatMap(cv::ml::TrainData* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getCatMap().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataGetTrainSamples(cv::ml::TrainData* data, int layout, bool compressSamples, bool compressVars, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		CV_Assert(layout == cv::ml::ROW_SAMPLE || layout == cv::ml::COL_SAMPLE);
		data->getTrainSamples(layout, compressSamples, compressVars).copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataGetSample(cv::ml::TrainData* data, cv::_InputArray* varIdx, int sampleIdx, std::vector<float>* values)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		// OpenCV compares with the number of used samples, but the index is for all samples
		CV_Assert(sampleIdx >= 0 && sampleIdx < getRowCount(data));
		const cv::Mat idx = getIndices(varIdx, data->getNAllVars());
		values->resize(idx.total());
		const cv::Mat samples = data->getSamples();
		for (int i = 0; i < static_cast<int>(idx.total()); i++)
		{
			const int v = idx.at<int>(i);
			(*values)[i] = data->getLayout() == cv::ml::ROW_SAMPLE ? samples.at<float>(sampleIdx, v) : samples.at<float>(v, sampleIdx);
		}
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataGetValues(cv::ml::TrainData* data, int varIdx, cv::_InputArray* sampleIdx, std::vector<float>* values)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		const cv::Mat idx = getIndices(sampleIdx, getRowCount(data));
		values->resize(idx.total());
		data->getValues(varIdx, idx, values->data());
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataGetNormCatValues(cv::ml::TrainData* data, int varIdx, cv::_InputArray* sampleIdx, std::vector<int>* values)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		const cv::Mat idx = getIndices(sampleIdx, getRowCount(data));
		values->resize(idx.total());
		data->getNormCatValues(varIdx, idx, values->data());
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

int cveTrainDataGetCatCount(cv::ml::TrainData* data, int varIdx)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		return data->getCatCount(varIdx);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveTrainDataGetNames(cv::ml::TrainData* data, std::vector<cv::String>* names)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		data->getNames(*names);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataSetTrainTestSplit(cv::ml::TrainData* data, int count, bool shuffle)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		data->setTrainTestSplit(count, shuffle);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataSetTrainTestSplitRatio(cv::ml::TrainData* data, double ratio, bool shuffle)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		data->setTrainTestSplitRatio(ratio, shuffle);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataShuffleTrainTest(cv::ml::TrainData* data)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		data->shuffleTrainTest();
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTrainDataGetSubMatrix(cv::_InputArray* matrix, cv::_InputArray* idx, int layout, cv::_OutputArray* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		CV_Assert(layout == cv::ml::ROW_SAMPLE || layout == cv::ml::COL_SAMPLE);
		CV_Assert(matrix->channels() == 1 && matrix->dims() <= 2);
		cv::Mat index = idx->getMat();
		CV_Assert(index.empty() || index.checkVector(1, CV_32S) > 0);
		cv::ml::TrainData::getSubMatrix(matrix->getMat(), index, layout).copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

cv::ml::TrainData* cveTrainDataLoadFromCSV(cv::String* fileName, int headerLineCount, int responseStartIdx, int responseEndIdx, cv::String* varTypeSpec, int delimiter, int missing, cv::Ptr<cv::ml::TrainData>** sharedPtr)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		CV_Assert(headerLineCount >= 0);
		CV_Assert(delimiter > 0 && delimiter < 128 && missing > 0 && missing < 128);
		const int columns = countCsvColumns(*fileName, headerLineCount, static_cast<char>(delimiter));
		if (responseStartIdx < -1)
			responseEndIdx = 0; // No responses. OpenCV needs an end that is not negative.
		else
		{
			const int start = responseStartIdx == -1 ? columns - 1 : responseStartIdx;
			const int end = responseEndIdx < 0 ? start + 1 : responseEndIdx;
			CV_Assert(start < end && end <= columns && "The file doesn't have the columns of the responses");
			CV_Assert(end - start < columns && "The file only has responses");
		}
		cv::Ptr<cv::ml::TrainData> ptr = cv::ml::TrainData::loadFromCSV(*fileName, headerLineCount, responseStartIdx, responseEndIdx, *varTypeSpec, static_cast<char>(delimiter), static_cast<char>(missing));
		CV_Assert(ptr && "The file has no data");
		*sharedPtr = new cv::Ptr<cv::ml::TrainData>(ptr);
		return ptr.get();
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

int cveStatModelGetVarCount(cv::ml::StatModel* model)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		// An untrained SVM returns a random value
		if (dynamic_cast<cv::ml::SVM*>(model) && !model->isTrained())
			return 0;
		return model->getVarCount();
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

bool cveStatModelIsTrained(cv::ml::StatModel* model)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		return model->isTrained();
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

bool cveStatModelIsClassifier(cv::ml::StatModel* model)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		return model->isClassifier();
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

float cveStatModelCalcError(cv::ml::StatModel* model, cv::ml::TrainData* data, bool test, cv::_OutputArray* responses)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		CV_Assert(model->isTrained() && "The model is not trained");
		CV_Assert(data->getLayout() == cv::ml::ROW_SAMPLE && "OpenCV can only predict samples that are rows");
		CV_Assert(static_cast<int>(data->getResponses().total()) == getRowCount(data) && "There must be one response for each sample");
		checkTreeVariables(model, data->getNAllVars(), 0);
		cv::Ptr<cv::ml::TrainData> p(data, [](cv::ml::TrainData*) {});
		return model->calcError(p, test, responses ? *responses : static_cast<cv::OutputArray>(cv::noArray()));
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveTreeModelGetPriors(cv::ml::StatModel* model, cv::Mat* priors)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		getTrees(model)->getPriors().copyTo(*priors);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTreeModelSetPriors(cv::ml::StatModel* model, cv::_InputArray* priors)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		getTrees(model)->setPriors(priors ? priors->getMat().clone() : cv::Mat());
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTreeModelGetRoots(cv::ml::StatModel* model, std::vector<int>* roots)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		*roots = getTrees(model)->getRoots();
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTreeModelGetSubsets(cv::ml::StatModel* model, std::vector<int>* subsets)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		*subsets = getTrees(model)->getSubsets();
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTreeModelGetNodes(cv::ml::StatModel* model, std::vector<double>* values, std::vector<int>* fields)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		values->clear();
		fields->clear();
		for (const cv::ml::DTrees::Node& n : getTrees(model)->getNodes())
		{
			values->push_back(n.value);
			fields->insert(fields->end(), { n.classIdx, n.parent, n.left, n.right, n.defaultDir, n.split });
		}
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveTreeModelGetSplits(cv::ml::StatModel* model, std::vector<float>* values, std::vector<int>* fields)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		values->clear();
		fields->clear();
		for (const cv::ml::DTrees::Split& s : getTrees(model)->getSplits())
		{
			values->insert(values->end(), { s.quality, s.c });
			fields->insert(fields->end(), { s.varIdx, s.inversed ? 1 : 0, s.next, s.subsetOfs });
		}
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

float cveNormalBayesClassifierPredictProb(cv::ml::NormalBayesClassifier* classifier, cv::_InputArray* samples, cv::_OutputArray* results, cv::_OutputArray* probabilities, int flags)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		CV_Assert(classifier->isTrained() && "The model is not trained");
		return classifier->predictProb(*samples, *results, *probabilities, flags);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveEMGetWeights(cv::ml::EM* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getWeights().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveEMGetMeans(cv::ml::EM* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getMeans().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveEMGetCovs(cv::ml::EM* model, std::vector<cv::Mat>* covs)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getCovs(*covs);
		for (cv::Mat& c : *covs)
			c = c.clone();
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

bool cveEMTrainEM(cv::ml::EM* model, cv::_InputArray* samples, cv::_OutputArray* logLikelihoods, cv::_OutputArray* labels, cv::_OutputArray* probs)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		return model->trainEM(*samples, logLikelihoods ? *logLikelihoods : static_cast<cv::OutputArray>(cv::noArray()), labels ? *labels : static_cast<cv::OutputArray>(cv::noArray()), probs ? *probs : static_cast<cv::OutputArray>(cv::noArray()));
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(false)
}

void cveEMPredict2(cv::ml::EM* model, cv::_InputArray* sample, cv::Point2d* result, cv::_OutputArray* probs)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		const cv::Vec2d r = model->predict2(*sample, probs ? *probs : static_cast<cv::OutputArray>(cv::noArray()));
		result->x = r[0];
		result->y = r[1];
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveSVMGetUncompressedSupportVectors(cv::ml::SVM* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getUncompressedSupportVectors().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveSVMGetClassWeights(cv::ml::SVM* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getClassWeights().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveSVMSetClassWeights(cv::ml::SVM* model, cv::_InputArray* weights)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->setClassWeights(weights ? weights->getMat().clone() : cv::Mat());
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

double cveSVMGetDecisionFunction(cv::ml::SVM* model, int index, cv::_OutputArray* alpha, cv::_OutputArray* supportVectorIdx)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		return model->getDecisionFunction(index, *alpha, *supportVectorIdx);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS(0)
}

void cveANN_MLPGetLayerSizes(cv::ml::ANN_MLP* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getLayerSizes().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveANN_MLPGetWeights(cv::ml::ANN_MLP* model, int layerIdx, cv::Mat* weights)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		CV_Assert(model->isTrained() && "The model is not trained");
		model->getWeights(layerIdx).copyTo(*weights);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveANN_MLPSetAnnealEnergyRNG(cv::ml::ANN_MLP* model, uint64 seed)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->setAnnealEnergyRNG(cv::RNG(seed));
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveRTreesGetVarImportance(cv::ml::RTrees* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getVarImportance().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveLogisticRegressionGetLearntThetas(cv::ml::LogisticRegression* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->get_learnt_thetas().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveSVMSGDGetWeights(cv::ml::SVMSGD* model, cv::Mat* result)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		model->getWeights().copyTo(*result);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveRandMVNormal(cv::_InputArray* mean, cv::_InputArray* cov, int sampleCount, cv::_OutputArray* samples)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		CV_Assert(sampleCount > 0 && !mean->empty());
		CV_Assert(mean->type() == CV_32FC1 && cov->type() == CV_32FC1);
		cv::ml::randMVNormal(*mean, *cov, sampleCount, *samples);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}

void cveCreateConcentricSpheresTestSet(int sampleCount, int featureCount, int classCount, cv::_OutputArray* samples, cv::_OutputArray* responses)
{
	try
	{
#ifdef HAVE_OPENCV_ML
		// OpenCV multiplies these as 32-bit integers
		CV_Assert(static_cast<double>(sampleCount) * (std::min(sampleCount, classCount) + 1.0) <= INT_MAX);
		cv::ml::createConcentricSpheresTestSet(sampleCount, featureCount, classCount, *samples, *responses);
#else
		throw_no_ml();
#endif
	}
	CVAPI_CATCH_CV_ERRORS_VOID
}
