//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#pragma once
#ifndef EMGU_ML_C_H
#define EMGU_ML_C_H

#include "opencv2/core.hpp"
#include "cvapi_compat.h"
#include "emgu_error.h"
#ifdef HAVE_OPENCV_ML
#include "opencv2/ml/ml.hpp"
#else
static inline CV_NORETURN void throw_no_ml() { CV_Error(cv::Error::StsBadFunc, "The library is compiled without ml support. To use this module, please switch to the full Emgu CV runtime."); }

namespace cv {
	namespace ml
	{
		class StatModel {};
		class TrainData {};
		class NormalBayesClassifier {};
		class KNearest {};
		class EM {};
		class SVM {};
		class ParamGrid {};
		class ANN_MLP {};
		class DTrees {};
		class RTrees {};
		class Boost {};
		class LogisticRegression {};
		class SVMSGD {};
	}
}

#endif





//StatModel

CVAPI(bool) cveStatModelTrain(cv::ml::StatModel* model, cv::_InputArray* samples, int layout, cv::_InputArray* responses );
CVAPI(bool) cveStatModelTrainWithData(cv::ml::StatModel* model, cv::ml::TrainData* data, int flags);
CVAPI(float) cveStatModelPredict(cv::ml::StatModel* model, cv::_InputArray* samples, cv::_OutputArray* results, int flags); 

CVAPI(cv::ml::TrainData*) cveTrainDataCreate(
	cv::_InputArray* samples, int layout, cv::_InputArray* responses,
	cv::_InputArray* varIdx, cv::_InputArray* sampleIdx,
	cv::_InputArray* sampleWeights, cv::_InputArray* varType,
	cv::Ptr<cv::ml::TrainData>** sharedPtr);

CVAPI(void) cveTrainDataRelease(cv::Ptr<cv::ml::TrainData>** sharedPtr);

//CvNormalBayesClassifier
CVAPI(cv::ml::NormalBayesClassifier*) cveNormalBayesClassifierDefaultCreate(cv::ml::StatModel** statModel, cv::Algorithm** algorithm, cv::Ptr<cv::ml::NormalBayesClassifier>** sharedPtr);
CVAPI(void) cveNormalBayesClassifierRelease(cv::ml::NormalBayesClassifier** classifier, cv::Ptr<cv::ml::NormalBayesClassifier>** sharedPtr);

//KNearest
CVAPI(cv::ml::KNearest*) cveKNearestCreate(cv::ml::StatModel** statModel, cv::Algorithm** algorithm, cv::Ptr<cv::ml::KNearest>** sharedPtr);
CVAPI(void) cveKNearestRelease(cv::Ptr<cv::ml::KNearest>** sharedPtr);
CVAPI(float) cveKNearestFindNearest(
	cv::ml::KNearest* classifier,
	cv::_InputArray* samples,
	int k,
	cv::_OutputArray* results,
	cv::_OutputArray* neighborResponses,
	cv::_OutputArray* dist);

//EM
CVAPI(cv::ml::EM*) cveEMDefaultCreate(cv::ml::StatModel** statModel, cv::Algorithm** algorithm, cv::Ptr<cv::ml::EM>** sharedPtr);
CVAPI(void) cveEMTrainE(
   cv::ml::EM* model,
   cv::_InputArray* samples,
   cv::_InputArray* means0,
   cv::_InputArray* covs0,
   cv::_InputArray* weights0,
   cv::_OutputArray* logLikelihoods,
   cv::_OutputArray* labels,
   cv::_OutputArray* probs,
   cv::ml::StatModel** statModel, cv::Algorithm** algorithm);
CVAPI(void) cveEMTrainM(
   cv::ml::EM* model,
   cv::_InputArray* samples,
   cv::_InputArray* probs0,
   cv::_OutputArray* logLikelihoods,
   cv::_OutputArray* labels,
   cv::_OutputArray* probs,
   cv::ml::StatModel** statModel, cv::Algorithm** algorithm);
CVAPI(void) cveEMPredict(cv::ml::EM* model, cv::_InputArray* sample, cv::Point2d* result, cv::_OutputArray* probs);

CVAPI(void) cveEMRelease(cv::ml::EM** model, cv::Ptr<cv::ml::EM>** sharedPtr);


//SVM
CVAPI(cv::ml::SVM*) cveSVMDefaultCreate(cv::ml::StatModel** model, cv::Algorithm** algorithm, cv::Ptr<cv::ml::SVM>** sharedPtr);

CVAPI(bool) cveSVMTrainAuto(
   cv::ml::SVM* model, cv::ml::TrainData* trainData, int kFold,
   cv::ml::ParamGrid* CGrid,
   cv::ml::ParamGrid* gammaGrid,
   cv::ml::ParamGrid* pGrid,
   cv::ml::ParamGrid* nuGrid,
   cv::ml::ParamGrid* coefGrid,
   cv::ml::ParamGrid* degreeGrid,
   bool balanced);

CVAPI(void) cveSVMGetDefaultGrid(int gridType, cv::ml::ParamGrid* grid);
CVAPI(void) cveSVMRelease(cv::ml::SVM** model, cv::Ptr<cv::ml::SVM>** sharedPtr);
CVAPI(void) cveSVMGetSupportVectors(cv::ml::SVM* model, cv::Mat* supportVectors);

//ANN_MLP
CVAPI(cv::ml::ANN_MLP*) cveANN_MLPCreate(cv::ml::StatModel** model, cv::Algorithm** algorithm, cv::Ptr<cv::ml::ANN_MLP>** sharedPtr);
CVAPI(void) cveANN_MLPSetLayerSizes(cv::ml::ANN_MLP* model, cv::_InputArray* layerSizes); 
CVAPI(void) cveANN_MLPSetActivationFunction(cv::ml::ANN_MLP* model, int type, double param1, double param2);
CVAPI(void) cveANN_MLPSetTrainMethod(cv::ml::ANN_MLP* model, int method, double param1, double param2);
CVAPI(void) cveANN_MLPRelease(cv::ml::ANN_MLP** model, cv::Ptr<cv::ml::ANN_MLP>** sharedPtr);

//Decision Tree
CVAPI(cv::ml::DTrees*) cveDTreesCreate(cv::ml::StatModel** statModel, cv::Algorithm** algorithm, cv::Ptr<cv::ml::DTrees>** sharedPtr);
CVAPI(void) cveDTreesRelease(cv::ml::DTrees** model, cv::Ptr<cv::ml::DTrees>** sharedPtr);

//Random Tree
CVAPI(cv::ml::RTrees*) cveRTreesCreate(cv::ml::StatModel** statModel, cv::Algorithm** algorithm, cv::Ptr<cv::ml::RTrees>** sharedPtr);
CVAPI(void) cveRTreesGetVotes(cv::ml::RTrees* model, cv::_InputArray* samples, cv::_OutputArray* results, int flags);
CVAPI(void) cveRTreesRelease(cv::ml::RTrees** model, cv::Ptr<cv::ml::RTrees>** sharedPtr);

//CvBoost
CVAPI(cv::ml::Boost*) cveBoostCreate(cv::ml::StatModel** statModel, cv::Algorithm** algorithm, cv::Ptr<cv::ml::Boost>** sharedPtr);
CVAPI(void) cveBoostRelease(cv::ml::Boost** model, cv::Ptr<cv::ml::Boost>** sharedPtr);

//LogisticRegression
CVAPI(cv::ml::LogisticRegression*) cveLogisticRegressionCreate(cv::ml::StatModel** statModel, cv::Algorithm** algorithm, cv::Ptr<cv::ml::LogisticRegression>** sharedPtr);
CVAPI(void) cveLogisticRegressionRelease(cv::ml::LogisticRegression** model, cv::Ptr<cv::ml::LogisticRegression>** sharedPtr);

//SVMSGD
CVAPI(cv::ml::SVMSGD*) cveSVMSGDDefaultCreate(cv::ml::StatModel** model, cv::Algorithm** algorithm, cv::Ptr<cv::ml::SVMSGD>** sharedPtr);
CVAPI(void) cveSVMSGDRelease(cv::ml::SVMSGD** model, cv::Ptr<cv::ml::SVMSGD>** sharedPtr);
CVAPI(void) cveSVMSGDSetOptimalParameters(cv::ml::SVMSGD* model, int svmsgdType, int marginType);

//Accessors
CVAPI(void) cveTrainDataGetSamples(cv::ml::TrainData* model, cv::Mat* result);
CVAPI(void) cveTrainDataGetMissing(cv::ml::TrainData* model, cv::Mat* result);
CVAPI(void) cveTrainDataGetTrainResponses(cv::ml::TrainData* model, cv::Mat* result);
CVAPI(void) cveTrainDataGetTrainNormCatResponses(cv::ml::TrainData* model, cv::Mat* result);
CVAPI(void) cveTrainDataGetTestResponses(cv::ml::TrainData* model, cv::Mat* result);
CVAPI(void) cveTrainDataGetTestNormCatResponses(cv::ml::TrainData* model, cv::Mat* result);
CVAPI(void) cveTrainDataGetResponses(cv::ml::TrainData* model, cv::Mat* result);
CVAPI(void) cveTrainDataGetNormCatResponses(cv::ml::TrainData* model, cv::Mat* result);
CVAPI(void) cveTrainDataGetSampleWeights(cv::ml::TrainData* model, cv::Mat* result);
CVAPI(void) cveTrainDataGetTrainSampleWeights(cv::ml::TrainData* model, cv::Mat* result);
CVAPI(void) cveTrainDataGetTestSampleWeights(cv::ml::TrainData* model, cv::Mat* result);
CVAPI(void) cveTrainDataGetVarIdx(cv::ml::TrainData* model, cv::Mat* result);
CVAPI(void) cveTrainDataGetVarType(cv::ml::TrainData* model, cv::Mat* result);
CVAPI(void) cveTrainDataGetVarSymbolFlags(cv::ml::TrainData* model, cv::Mat* result);
CVAPI(void) cveTrainDataGetTrainSampleIdx(cv::ml::TrainData* model, cv::Mat* result);
CVAPI(void) cveTrainDataGetTestSampleIdx(cv::ml::TrainData* model, cv::Mat* result);
CVAPI(void) cveTrainDataGetTestSamples(cv::ml::TrainData* model, cv::Mat* result);
CVAPI(void) cveTrainDataGetDefaultSubstValues(cv::ml::TrainData* model, cv::Mat* result);
CVAPI(void) cveTrainDataGetClassLabels(cv::ml::TrainData* model, cv::Mat* result);
CVAPI(void) cveTrainDataGetCatOfs(cv::ml::TrainData* model, cv::Mat* result);
CVAPI(void) cveTrainDataGetCatMap(cv::ml::TrainData* model, cv::Mat* result);
CVAPI(void) cveTrainDataGetTrainSamples(cv::ml::TrainData* data, int layout, bool compressSamples, bool compressVars, cv::Mat* result);
CVAPI(void) cveTrainDataGetSample(cv::ml::TrainData* data, cv::_InputArray* varIdx, int sampleIdx, std::vector<float>* values);
CVAPI(void) cveTrainDataGetValues(cv::ml::TrainData* data, int varIdx, cv::_InputArray* sampleIdx, std::vector<float>* values);
CVAPI(void) cveTrainDataGetNormCatValues(cv::ml::TrainData* data, int varIdx, cv::_InputArray* sampleIdx, std::vector<int>* values);
CVAPI(int) cveTrainDataGetCatCount(cv::ml::TrainData* data, int varIdx);
CVAPI(void) cveTrainDataGetNames(cv::ml::TrainData* data, std::vector<cv::String>* names);
CVAPI(void) cveTrainDataSetTrainTestSplit(cv::ml::TrainData* data, int count, bool shuffle);
CVAPI(void) cveTrainDataSetTrainTestSplitRatio(cv::ml::TrainData* data, double ratio, bool shuffle);
CVAPI(void) cveTrainDataShuffleTrainTest(cv::ml::TrainData* data);
CVAPI(void) cveTrainDataGetSubMatrix(cv::_InputArray* matrix, cv::_InputArray* idx, int layout, cv::_OutputArray* result);
CVAPI(cv::ml::TrainData*) cveTrainDataLoadFromCSV(cv::String* fileName, int headerLineCount, int responseStartIdx, int responseEndIdx, cv::String* varTypeSpec, int delimiter, int missing, cv::Ptr<cv::ml::TrainData>** sharedPtr);
CVAPI(int) cveStatModelGetVarCount(cv::ml::StatModel* model);
CVAPI(bool) cveStatModelIsTrained(cv::ml::StatModel* model);
CVAPI(bool) cveStatModelIsClassifier(cv::ml::StatModel* model);
CVAPI(float) cveStatModelCalcError(cv::ml::StatModel* model, cv::ml::TrainData* data, bool test, cv::_OutputArray* responses);
CVAPI(void) cveTreeModelGetPriors(cv::ml::StatModel* model, cv::Mat* priors);
CVAPI(void) cveTreeModelSetPriors(cv::ml::StatModel* model, cv::_InputArray* priors);
CVAPI(void) cveTreeModelGetRoots(cv::ml::StatModel* model, std::vector<int>* roots);
CVAPI(void) cveTreeModelGetSubsets(cv::ml::StatModel* model, std::vector<int>* subsets);
CVAPI(void) cveTreeModelGetNodes(cv::ml::StatModel* model, std::vector<double>* values, std::vector<int>* fields);
CVAPI(void) cveTreeModelGetSplits(cv::ml::StatModel* model, std::vector<float>* values, std::vector<int>* fields);
CVAPI(float) cveNormalBayesClassifierPredictProb(cv::ml::NormalBayesClassifier* classifier, cv::_InputArray* samples, cv::_OutputArray* results, cv::_OutputArray* probabilities, int flags);
CVAPI(void) cveEMGetWeights(cv::ml::EM* model, cv::Mat* result);
CVAPI(void) cveEMGetMeans(cv::ml::EM* model, cv::Mat* result);
CVAPI(void) cveEMGetCovs(cv::ml::EM* model, std::vector<cv::Mat>* covs);
CVAPI(bool) cveEMTrainEM(cv::ml::EM* model, cv::_InputArray* samples, cv::_OutputArray* logLikelihoods, cv::_OutputArray* labels, cv::_OutputArray* probs);
CVAPI(void) cveEMPredict2(cv::ml::EM* model, cv::_InputArray* sample, cv::Point2d* result, cv::_OutputArray* probs);
CVAPI(void) cveSVMGetUncompressedSupportVectors(cv::ml::SVM* model, cv::Mat* result);
CVAPI(void) cveSVMGetClassWeights(cv::ml::SVM* model, cv::Mat* result);
CVAPI(void) cveSVMSetClassWeights(cv::ml::SVM* model, cv::_InputArray* weights);
CVAPI(double) cveSVMGetDecisionFunction(cv::ml::SVM* model, int index, cv::_OutputArray* alpha, cv::_OutputArray* supportVectorIdx);
CVAPI(void) cveANN_MLPGetLayerSizes(cv::ml::ANN_MLP* model, cv::Mat* result);
CVAPI(void) cveANN_MLPGetWeights(cv::ml::ANN_MLP* model, int layerIdx, cv::Mat* weights);
CVAPI(void) cveANN_MLPSetAnnealEnergyRNG(cv::ml::ANN_MLP* model, uint64 seed);
CVAPI(void) cveRTreesGetVarImportance(cv::ml::RTrees* model, cv::Mat* result);
CVAPI(void) cveLogisticRegressionGetLearntThetas(cv::ml::LogisticRegression* model, cv::Mat* result);
CVAPI(void) cveSVMSGDGetWeights(cv::ml::SVMSGD* model, cv::Mat* result);
CVAPI(void) cveRandMVNormal(cv::_InputArray* mean, cv::_InputArray* cov, int sampleCount, cv::_OutputArray* samples);
CVAPI(void) cveCreateConcentricSpheresTestSet(int sampleCount, int featureCount, int classCount, cv::_OutputArray* samples, cv::_OutputArray* responses);
#endif
