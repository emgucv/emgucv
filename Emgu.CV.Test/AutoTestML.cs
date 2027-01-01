//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.       
//----------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
//using System.Drawing.Imaging.Effects;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Emgu.CV.CvEnum;
using Emgu.CV.ML;
using Emgu.CV.Structure;
using Emgu.CV;
using Emgu.CV.Util;
#if VS_TEST
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TestAttribute = Microsoft.VisualStudio.TestTools.UnitTesting.TestMethodAttribute;
using TestFixture = Microsoft.VisualStudio.TestTools.UnitTesting.TestClassAttribute;
#elif NETFX_CORE
using Microsoft.VisualStudio.TestPlatform.UnitTestFramework;
using TestAttribute = Microsoft.VisualStudio.TestPlatform.UnitTestFramework.TestMethodAttribute;
using TestFixture = Microsoft.VisualStudio.TestPlatform.UnitTestFramework.TestClassAttribute;
#else
using NUnit.Framework;
#endif

using MlEnum = Emgu.CV.ML.MlEnum;
using Range = Emgu.CV.Structure.Range;
//using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Emgu.CV.Test
{
    [TestFixture]
    public class AutoTestML
    {

        [Test]
        public void TestKNearest()
        {
            int K = 10;
            int trainSampleCount = 100;

            #region Generate the training data and classes
            Mat trainData = new Mat(trainSampleCount, 2, DepthType.Cv32F, 1);
            Mat trainClasses = new Mat(trainSampleCount, 1, DepthType.Cv32F, 1);

            Mat img = new Mat(500, 500, DepthType.Cv8U, 3);

            Mat sample = new Mat(1, 2, DepthType.Cv32F, 1);

            Mat trainData1 = new Mat(trainData, new Range(0, trainSampleCount>>1), Range.All);
            CvInvoke.Randn(trainData1, new MCvScalar(200), new MCvScalar(50));

            Mat trainData2 = new Mat(trainData, new Range(trainSampleCount >> 1, trainSampleCount), Range.All);
            CvInvoke.Randn(trainData2, new MCvScalar(300), new MCvScalar(50)); 

            Mat trainClasses1 = new Mat(trainClasses, new Range(0, trainSampleCount >> 1), Range.All);
            trainClasses1.SetTo(new MCvScalar(1.0));

            Mat trainClasses2 = new Mat(trainClasses, new Range(trainSampleCount >> 1, trainSampleCount), Range.All);
            trainClasses2.SetTo(new MCvScalar(2.0));
            #endregion

            Mat results = new Mat(sample.Rows, 1, DepthType.Cv32F, 1);
            Mat neighborResponses = new Mat(sample.Rows, K, DepthType.Cv32F, 1);
            

            using (KNearest knn = new KNearest())
            {
                knn.DefaultK = K;
                knn.IsClassifier = true;
                knn.Train(trainData, MlEnum.DataLayoutType.RowSample, trainClasses);
                //ParamDef[] defs =  knn.GetParams();

                byte[] imageData = img.GetData(false) as byte[];
                Size size = new Size(img.Width, img.Height);
                for (int i = 0; i < size.Height; i++)
                {
                    for (int j = 0; j < size.Width; j++)
                    {
                        sample.SetTo(new float[] {(float) j, (float) i});

                        // estimates the response and get the neighbors' labels
                        float response = knn.Predict(sample);
                        knn.FindNearest(sample, K, results, neighborResponses, null);

                        int accuracy = 0;
                        float[,] neighborResponsesData = neighborResponses.GetData(true) as float[,];
                        // compute the number of neighbors representing the majority
                        for (int k = 0; k < K; k++)
                        {
                            if (neighborResponsesData[0, k] == response)
                                accuracy++;
                        }
                        // highlight the pixel depending on the accuracy (or confidence)
                        if (response == 1)
                        {
                            if (accuracy > 5)
                            {
                                imageData[(i * size.Width + j) * 3 + 0] = 90;
                                imageData[(i * size.Width + j) * 3 + 1] = 0;
                                imageData[(i * size.Width + j) * 3 + 2] = 0;
                            }
                            else
                            {
                                imageData[(i * size.Width + j) * 3 + 0] = 90;
                                imageData[(i * size.Width + j) * 3 + 1] = 40;
                                imageData[(i * size.Width + j) * 3 + 2] = 0;
                            }
                        }
                        else
                        {
                            if (accuracy > 5)
                            {
                                imageData[(i * size.Width + j) * 3 + 0] = 0;
                                imageData[(i * size.Width + j) * 3 + 1] = 90;
                                imageData[(i * size.Width + j) * 3 + 2] = 0;
                            }
                            else
                            {
                                imageData[(i * size.Width + j) * 3 + 0] = 4;
                                imageData[(i * size.Width + j) * 3 + 1] = 90;
                                imageData[(i * size.Width + j) * 3 + 2] = 0;
                            }
                        }
                        

                    }
                }
                img.SetTo(imageData);

                String knnModelStr;
                //save stat model to string
                using (FileStorage fs = new FileStorage(".yml", FileStorage.Mode.Write | FileStorage.Mode.Memory))
                {
                    knn.Write(fs, "knn");
                    knnModelStr = fs.ReleaseAndGetString();
                }

                KNearest knn2 = new KNearest();
                knn2.LoadFromString(knnModelStr, "knn");

                String knnModelStr2 = knn.SaveToString();
                KNearest knn3 = new KNearest();
                knn3.LoadFromString(knnModelStr2);

#if !NETFX_CORE
                String fileName = "knnModel.xml";
                knn.Save(fileName);
                String text = File.ReadAllText(fileName);

#endif
            }
            float[,] trainData1Array = trainData1.GetData(true) as float[,];
            float[,] trainData2Array = trainData2.GetData(true) as float[,];
            // display the original training samples
            for (int i = 0; i < (trainSampleCount >> 1); i++)
            {
                PointF p1 = new PointF(trainData1Array[i, 0], trainData1Array[i, 1]);
                CvInvoke.Circle(img, Point.Round(p1), 2, new MCvScalar(255, 100, 100), -1);
                //img.Draw();
                PointF p2 = new PointF(trainData2Array[i, 0], trainData2Array[i, 1]);
                CvInvoke.Circle(img, Point.Round(p2), 2, new MCvScalar(100, 255, 100), -1);
                //img.Draw(new CircleF(p2, 2.0f), new Bgr(100, 255, 100), -1);
            }

            //Emgu.CV.WinForms.ImageViewer.Show(img);
        }

        /*
        [Test]
        public void TestEMLegacy()
        {
           int N = 4; //number of clusters
           int N1 = (int) Math.Sqrt((double) 4);

           Bgr[] colors = new Bgr[] { 
              new Bgr(0, 0, 255), 
              new Bgr(0, 255, 0),
              new Bgr(0, 255, 255),
              new Bgr(255, 255, 0)};

           int nSamples = 100;

           Matrix<float> samples = new Matrix<float>(nSamples, 2);
           Matrix<Int32> labels = new Matrix<int>(nSamples, 1);
           Image<Bgr, Byte> img = new Image<Bgr,byte>(500, 500);
           Matrix<float> sample = new Matrix<float>(1, 2);

           CvInvoke.cvReshape(samples.Ptr, samples.Ptr, 2, 0);
           for (int i = 0; i < N; i++)
           {
              Matrix<float> rows = samples.GetRows(i * nSamples / N, (i + 1) * nSamples / N, 1);
              double scale = ((i % N1) + 1.0) / (N1 + 1);
              MCvScalar mean = new MCvScalar(scale * img.Width, scale * img.Height);
              MCvScalar sigma = new MCvScalar(30, 30);
              rows.SetRandNormal(mean, sigma);
           }
           CvInvoke.cvReshape(samples.Ptr, samples.Ptr, 1, 0);

           using (EMLegacy emModel1 = new EMLegacy())
           using (EMLegacy emModel2 = new EMLegacy())
           {
              EMParams parameters1 = new EMParams();
              parameters1.Nclusters = N;
              parameters1.CovMatType = Emgu.CV.ML.MlEnum.EmCovarianMatrixType.COV_MAT_DIAGONAL;
              parameters1.StartStep = Emgu.CV.ML.MlEnum.EM_INIT_STEP_TYPE.START_AUTO_STEP;
              parameters1.TermCrit = new MCvTermCriteria(10, 0.01);
              emModel1.Train(samples, parameters1, labels);

              EMParams parameters2 = new EMParams();
              parameters2.Nclusters = N;
              parameters2.CovMatType = Emgu.CV.ML.MlEnum.EmCovarianMatrixType.COV_MAT_GENERIC;
              parameters2.StartStep = Emgu.CV.ML.MlEnum.EM_INIT_STEP_TYPE.START_E_STEP;
              parameters2.TermCrit = new MCvTermCriteria(100, 1.0e-6);
              parameters2.Means = emModel1.Means;
              parameters2.Covs = emModel1.GetCovariances();
              parameters2.Weights = emModel1.Weights;

              emModel2.Train(samples, parameters2, labels);

              //TODO: Find out when saving of EM model will be enable
              //emModel2.Save("emModel.xml");

              #region Classify every image pixel
              for (int i = 0; i < img.Height; i++)
                 for (int j = 0; j < img.Width; j++)
                 {
                    sample.Data[0, 0] = i;
                    sample.Data[0, 1] = j;
                    int response = (int) emModel2.Predict(sample, null);

                    Bgr color = colors[response];

                    img[j, i] = new Bgr(color.Blue * 0.5, color.Green * 0.5, color.Red * 0.5);
                 }
              #endregion 

              #region draw the clustered samples
              for (int i = 0; i < nSamples; i++)
              {
                 img.Draw(new CircleF(new PointF(samples.Data[i, 0], samples.Data[i, 1]), 1), colors[labels.Data[i, 0]], 0);
              }
              #endregion 
           }
        }*/


        [Test]
        public void TestEM2()
        {
            Random r = new Random(DateTime.Now.Millisecond);
            int numberOfPoints = 2000;
            int dimensions = 20;
            int numberOfClusters = 10;

            //using (
            //   EM.Params p = new EM.Params(numberOfClusters, MlEnum.EmCovarianMatrixType.Diagonal,
            //      new MCvTermCriteria(100, 1.0e-6)))
            using (EM em = new EM())
            {
                em.ClustersNumber = numberOfClusters;
                em.CovarianceMatrixType = EM.CovarianMatrixType.Diagonal;
                em.TermCriteria = new MCvTermCriteria(100, 1.0e-6);
                //ParamDef[] parameters = em.GetParams();
                Mat labels = new Mat(numberOfPoints, 1, DepthType.Cv32S, 1);
                labels.SetTo(new MCvScalar());
                Mat featuresM = new Mat(numberOfPoints, dimensions, DepthType.Cv32S, 1);
                float[] featuresMData = new float[numberOfPoints * dimensions];
                for (int i = 0; i < numberOfPoints; i++)
                    for (int j = 0; j < dimensions; j++)
                        featuresMData[i*dimensions + j] = 100 * (float)r.NextDouble() - 50;
                featuresM.SetTo(featuresMData);

                em.Train(featuresM, MlEnum.DataLayoutType.RowSample, labels);
            }
        }

        #region contribution from Albert G

        [Test]
        public void TestSVM()
        {
            int trainSampleCount = 150;
            int sigma = 60;

            MCvScalar[] colors = new MCvScalar[]
            {
                new MCvScalar(255, 100, 100),
                new MCvScalar(100, 255, 100),
                new MCvScalar(100, 100, 255)
            };

            #region Generate the training data and classes
            Mat trainData = new Mat(trainSampleCount, 2, DepthType.Cv32F, 1);
            Mat trainClasses = new Mat(trainSampleCount, 1, DepthType.Cv32F, 1);

            Mat img = new Mat(500, 500, DepthType.Cv8U, 3);

            Mat sample = new Mat(1, 2, DepthType.Cv32F, 1);

            Mat trainData1 = new Mat(trainData, new Range(0, trainSampleCount / 3), Range.All);
            Mat trainData1Col0 = new Mat(trainData1, Range.All, new Range(0, 1));
            CvInvoke.Randn(trainData1Col0, new MCvScalar(100), new MCvScalar(sigma));
            Mat trainData1Col1 = new Mat(trainData1, Range.All, new Range(1, 2));
            CvInvoke.Randn(trainData1Col1, new MCvScalar(300), new MCvScalar(sigma));
            
            Mat trainData2 = new Mat(trainData, new Range(trainSampleCount / 3, 2 * trainSampleCount / 3), Range.All);
            CvInvoke.Randn(trainData2, new MCvScalar(400), new MCvScalar(sigma));

            Mat trainData3 = new Mat(trainData, new Range(2 * trainSampleCount / 3, trainSampleCount), Range.All);
            Mat trainData3Col0 = new Mat(trainData3, Range.All, new Range(0, 1));
            CvInvoke.Randn(trainData3Col0, new MCvScalar(300), new MCvScalar(sigma));
            Mat trainData3Col1 = new Mat(trainData3, Range.All, new Range(1, 2));
            CvInvoke.Randn(trainData3Col1, new MCvScalar(100), new MCvScalar(sigma));

            Mat trainClasses1 = new Mat(trainClasses, new Range(0, trainSampleCount / 3), Range.All);
            trainClasses1.SetTo(new MCvScalar(1));
            Mat trainClasses2 = new Mat( trainClasses, new Range(trainSampleCount / 3, 2 * trainSampleCount / 3), Range.All);
            trainClasses2.SetTo(new MCvScalar(2));
            Mat trainClasses3 = new Mat(trainClasses, new Range(2 * trainSampleCount / 3, trainSampleCount), Range.All);
            trainClasses3.SetTo(new MCvScalar(3));
            #endregion

            //using (SVM.Params p = new SVM.Params(MlEnum.SvmType.CSvc, MlEnum.SvmKernelType.Linear, 0, 1, 0, 1, 0, 0, null, new MCvTermCriteria(100, 1.0e-6)))
            using (SVM model = new SVM())
            using (Mat trainClassesInt = new Mat())
            {
                trainClasses.ConvertTo(trainClassesInt, DepthType.Cv32S);
                using (TrainData td = new TrainData(trainData, MlEnum.DataLayoutType.RowSample, trainClassesInt))
                {
                    model.Type = SVM.SvmType.CSvc;
                    model.SetKernel(SVM.SvmKernelType.Inter);
                    model.Degree = 0;
                    model.Gamma = 1;
                    model.Coef0 = 0;
                    model.C = 1;
                    model.Nu = 0;
                    model.P = 0;
                    model.TermCriteria = new MCvTermCriteria(100, 1.0e-6);
                    //bool trained = model.TrainAuto(td, 5);
                    model.Train(td);
#if !NETFX_CORE
                    String fileName = "svmModel.xml";
                    //String fileName = Path.Combine(Path.GetTempPath(), "svmModel.xml");
                    model.Save(fileName);

                    SVM model2 = new SVM();
                    FileStorage fs = new FileStorage(fileName, FileStorage.Mode.Read);
                    model2.Read(fs.GetFirstTopLevelNode());

                    if (File.Exists(fileName))
                        File.Delete(fileName);
#endif

                    byte[] imageData = img.GetData(false) as byte[];
                    //float epsilon = 0.00000001f;
                    for (int i = 0; i < img.Height; i++)
                    {
                        for (int j = 0; j < img.Width; j++)
                        {
                            sample.SetTo(new float[] {j, i});
                            int response = (int)Math.Round(model.Predict(sample));
                            MCvScalar color = colors[response - 1];
                            /*
                            if (response == 1)
                            {
                                color = colors[0];
                            } else if (response == 2)
                            {
                                color = colors[1];
                            }
                            else
                            {
                                color = colors[2];
                            }*/

                            imageData[i * j * 3 + j * 3 + 0] = (Byte)color.V0;
                            imageData[i * j * 3 + j * 3 + 1] = (Byte)color.V1;
                            imageData[i * j * 3 + j * 3 + 2] = (Byte)color.V2;

                        }
                    }
                    img.SetTo(imageData);

                    Mat supportVectors = model.GetSupportVectors();

                    //TODO: find out how to draw the support vectors
                    //Image<Gray, float> pts = supportVectors.ToImage<Gray, float>();

                    PointF[] vectors = new PointF[supportVectors.Rows];
                    GCHandle handler = GCHandle.Alloc(vectors, GCHandleType.Pinned);
                    using (
                        Mat vMat = new Mat(supportVectors.Rows, supportVectors.Cols, DepthType.Cv32F, 1,
                            handler.AddrOfPinnedObject(), supportVectors.Cols * 4))
                    {
                        supportVectors.CopyTo(vMat);
                    }
                    handler.Free();

                    Mat supportVec = model.GetSupportVectors();
                    /*
                    for (int i = 0; i < c; i++)
                    {
                       float[] v = model.GetSupportVector(i);
                       PointF p1 = new PointF(v[0], v[1]);
                       img.Draw(new CircleF(p1, 4), new Bgr(128, 128, 128), 2);
                    }*/
                }
            }

            // display the original training samples
            float[,] trainData1Array = trainData1.GetData(true) as float[,];
            float[,] trainData2Array = trainData2.GetData(true) as float[,];
            float[,] trainData3Array = trainData3.GetData(true) as float[,];
            for (int i = 0; i < (trainSampleCount / 3); i++)
            {
                PointF p1 = new PointF(trainData1Array[i, 0], trainData1Array[i, 1]);
                CvInvoke.Circle(img, Point.Round(p1), 2, colors[0], -1);
                
                PointF p2 = new PointF(trainData2Array[i, 0], trainData2Array[i, 1]);
                CvInvoke.Circle(img, Point.Round(p2), 2, colors[1], -1);
                
                PointF p3 = new PointF(trainData3Array[i, 0], trainData3Array[i, 1]);
                CvInvoke.Circle(img, Point.Round(p3), 2, colors[2], -1);
                
            }

            //Emgu.CV.WinForms.ImageViewer.Show(img);
        }

        #endregion
        [Test]
        public void TestNormalBayesClassifierFloatLabelsThrow()
        {
            using (Mat samples = new Mat(10, 2, DepthType.Cv32F, 1))
            using (Mat labels = new Mat(10, 1, DepthType.Cv32F, 1))
            using (NormalBayesClassifier classifier = new NormalBayesClassifier())
            {
                CvInvoke.Randu(samples, new MCvScalar(0), new MCvScalar(100));
                labels.SetTo(new MCvScalar(1));
                bool thrown = false;
                using (TrainData td = new TrainData(samples, MlEnum.DataLayoutType.RowSample, labels))
                {
                    try
                    {
                        classifier.Train(td);
                    }
                    catch (CvException)
                    {
                        thrown = true;
                    }
                }
                EmguAssert.IsTrue(thrown);
            }
        }

        [Test]
        public void TestNormalBayesClassifier()
        {
            MCvScalar[] colors = new MCvScalar[]
            {
                new MCvScalar(0, 0, 255),
                new MCvScalar(0, 255, 0),
                new MCvScalar(255, 0, 0)
            };
            int trainSampleCount = 150;
            int sigma = 50;
            #region Generate the training data and classes

            Mat trainData = new Mat(trainSampleCount, 2, DepthType.Cv32F, 1);
            //The labels must be integers. Floating-point ones would make this a regression problem.
            Mat trainClasses = new Mat(trainSampleCount, 1, DepthType.Cv32S, 1);

            Mat img = new Mat(500, 500, DepthType.Cv8U, 3);

            Mat sample = new Mat(1, 2, DepthType.Cv32F, 1);

            Mat trainData1 = new Mat(trainData, new Range(0, trainSampleCount / 3), Range.All);
            Mat trainData1Col0 = new Mat(trainData1, Range.All, new Range(0, 1));
            CvInvoke.Randn(trainData1Col0, new MCvScalar(100), new MCvScalar(sigma));
            Mat trainData1Col1 = new Mat(trainData1, Range.All, new Range(1, 2));
            CvInvoke.Randn(trainData1Col1, new MCvScalar(300), new MCvScalar(sigma));

            Mat trainData2 = new Mat(trainData, new Range(trainSampleCount / 3, 2 * trainSampleCount / 3), Range.All);
            CvInvoke.Randn(trainData2, new MCvScalar(400), new MCvScalar(sigma));

            Mat trainData3 = new Mat(trainData, new Range(2 * trainSampleCount / 3, trainSampleCount), Range.All);
            Mat trainData3Col0 = new Mat(trainData3, Range.All, new Range(0, 1));
            CvInvoke.Randn(trainData3Col0, new MCvScalar(300), new MCvScalar(sigma));
            Mat trainData3Col1 = new Mat(trainData3, Range.All, new Range(1, 2));
            CvInvoke.Randn(trainData3Col1, new MCvScalar(100), new MCvScalar(sigma));

            Mat trainClasses1 = new Mat(trainClasses, new Range(0, trainSampleCount / 3), Range.All);
            trainClasses1.SetTo(new MCvScalar(1));
            Mat trainClasses2 = new Mat(trainClasses, new Range(trainSampleCount / 3, 2 * trainSampleCount / 3), Range.All);
            trainClasses2.SetTo(new MCvScalar(2));
            Mat trainClasses3 = new Mat(trainClasses, new Range(2 * trainSampleCount / 3, trainSampleCount), Range.All);
            trainClasses3.SetTo(new MCvScalar(3));

            #endregion

            using (TrainData td = new TrainData(trainData, MlEnum.DataLayoutType.RowSample, trainClasses))
            using (NormalBayesClassifier classifier = new NormalBayesClassifier())
            {
                //ParamDef[] defs = classifier.GetParams();
                //classifier.Train(trainData, MlEnum.DataLayoutType.RowSample, trainClasses);
                //classifier.Clear();
                classifier.Train(td);
#if !NETFX_CORE
                String fileName = Path.Combine(Path.GetTempPath(), "normalBayes.xml");
                classifier.Save(fileName);
                if (File.Exists(fileName))
                    File.Delete(fileName);
#endif

                //The centers of the three clusters must get the right labels.
                sample.SetTo(new float[] { 100, 300 });
                EmguAssert.IsTrue((int)classifier.Predict(sample, null) == 1);
                sample.SetTo(new float[] { 400, 400 });
                EmguAssert.IsTrue((int)classifier.Predict(sample, null) == 2);
                sample.SetTo(new float[] { 300, 100 });
                EmguAssert.IsTrue((int)classifier.Predict(sample, null) == 3);

                #region Classify every image pixel
                byte[] imageData = img.GetData(false) as byte[];
                Size size = new Size(img.Height, img.Width);
                for (int i = 0; i < size.Height; i++)
                    for (int j = 0; j < size.Width; j++)
                    {
                        sample.SetTo(new float[] { j, i });
                        //sample.Data[0, 0] = i;
                        //sample.Data[0, 1] = j;
                        int response = (int)classifier.Predict(sample, null);
                        EmguAssert.IsTrue(response >= 1 && response <= 3);

                        MCvScalar color = colors[response - 1];
                        imageData[(i * size.Width + j) * 3 + 0] = (Byte)color.V0;
                        imageData[(i * size.Width + j) * 3 + 1] = (Byte)color.V1;
                        imageData[(i * size.Width + j) * 3 + 2] = (Byte)color.V2;
                        //img[j, i] = new Bgr(color.Blue * 0.5, color.Green * 0.5, color.Red * 0.5);
                    }
                img.SetTo(imageData);
                #endregion
            }

            // display the original training samples
            float[,] trainData1Array = trainData1.GetData(true) as float[,];
            float[,] trainData2Array = trainData2.GetData(true) as float[,];
            float[,] trainData3Array = trainData3.GetData(true) as float[,];
            for (int i = 0; i < (trainSampleCount / 3); i++)
            {
                PointF p1 = new PointF(trainData1Array[i, 0], trainData1Array[i, 1]);
                CvInvoke.Circle(img, Point.Round(p1), 2, colors[0], -1);

                PointF p2 = new PointF(trainData2Array[i, 0], trainData2Array[i, 1]);
                CvInvoke.Circle(img, Point.Round(p2), 2, colors[1], -1);

                PointF p3 = new PointF(trainData3Array[i, 0], trainData3Array[i, 1]);
                CvInvoke.Circle(img, Point.Round(p3), 2, colors[2], -1);

            }
            /*
            for (int i = 0; i < (trainSampleCount / 3); i++)
            {
                PointF p1 = new PointF(trainData1[i, 0], trainData1[i, 1]);
                img.Draw(new CircleF(p1, 2.0f), colors[0], -1);
                PointF p2 = new PointF(trainData2[i, 0], trainData2[i, 1]);
                img.Draw(new CircleF(p2, 2.0f), colors[1], -1);
                PointF p3 = new PointF(trainData3[i, 0], trainData3[i, 1]);
                img.Draw(new CircleF(p3, 2.0f), colors[2], -1);
            }*/

            //Emgu.CV.WinForms.ImageViewer.Show(img);
        }

        /*
        [Test]
        public void TestBoost()
        {
           using (Boost tree = new Boost())
           {
              MCvBoostParams param = MCvBoostParams.GetDefaultParameter();
           }
        }

        [Test]
        public void TestGBTrees()
        {
           Bgr[] colors = new Bgr[] { 
              new Bgr(0, 0, 255), 
              new Bgr(0, 255, 0),
              new Bgr(255, 0, 0)};
           int trainSampleCount = 150;

           #region Generate the training data and classes
           Matrix<float> trainData = new Matrix<float>(trainSampleCount, 2);
           Matrix<int> trainClasses = new Matrix<int>(trainSampleCount, 1);

           Image<Bgr, Byte> img = new Image<Bgr, byte>(500, 500);

           Matrix<float> sample = new Matrix<float>(1, 2);

           Matrix<float> trainData1 = trainData.GetRows(0, trainSampleCount / 3, 1);
           trainData1.GetCols(0, 1).SetRandNormal(new MCvScalar(100), new MCvScalar(50));
           trainData1.GetCols(1, 2).SetRandNormal(new MCvScalar(300), new MCvScalar(50));

           Matrix<float> trainData2 = trainData.GetRows(trainSampleCount / 3, 2 * trainSampleCount / 3, 1);
           trainData2.SetRandNormal(new MCvScalar(400), new MCvScalar(50));

           Matrix<float> trainData3 = trainData.GetRows(2 * trainSampleCount / 3, trainSampleCount, 1);
           trainData3.GetCols(0, 1).SetRandNormal(new MCvScalar(300), new MCvScalar(50));
           trainData3.GetCols(1, 2).SetRandNormal(new MCvScalar(100), new MCvScalar(50));

           Matrix<int> trainClasses1 = trainClasses.GetRows(0, trainSampleCount / 3, 1);
           trainClasses1.SetValue(1);
           Matrix<int> trainClasses2 = trainClasses.GetRows(trainSampleCount / 3, 2 * trainSampleCount / 3, 1);
           trainClasses2.SetValue(2);
           Matrix<int> trainClasses3 = trainClasses.GetRows(2 * trainSampleCount / 3, trainSampleCount, 1);
           trainClasses3.SetValue(3);
           #endregion

           using (GBTrees classifier = new GBTrees())
           {
              classifier.Train(trainData, MlEnum.DataLayoutType.RowSample, trainClasses.Convert<float>(), null, null, MCvGBTreesParams.GetDefaultParameter(), false);

  #if !NETFX_CORE
              String fileName = Path.Combine(Path.GetTempPath(), "GBTrees.xml");
              classifier.Save(fileName);
              if (File.Exists(fileName))
                 File.Delete(fileName);
  #endif

              #region Classify every image pixel
              for (int i = 0; i < img.Height; i++)
                 for (int j = 0; j < img.Width; j++)
                 {
                    sample.Data[0, 0] = i;
                    sample.Data[0, 1] = j;
                    int response = (int) Math.Round(classifier.Predict(sample, null, null, MCvSlice.WholeSeq, false));

                    Bgr color = colors[response - 1];

                    img[j, i] = new Bgr(color.Blue * 0.5, color.Green * 0.5, color.Red * 0.5);
                 }
              #endregion
           }

           // display the original training samples
           for (int i = 0; i < (trainSampleCount / 3); i++)
           {
              PointF p1 = new PointF(trainData1[i, 0], trainData1[i, 1]);
              img.Draw(new CircleF(p1, 2.0f), colors[0], -1);
              PointF p2 = new PointF(trainData2[i, 0], trainData2[i, 1]);
              img.Draw(new CircleF(p2, 2.0f), colors[1], -1);
              PointF p3 = new PointF(trainData3[i, 0], trainData3[i, 1]);
              img.Draw(new CircleF(p3, 2.0f), colors[2], -1);
           }

           //Emgu.CV.WinForms.ImageViewer.Show(img);
        }*/

        
        private static void ReadLetterRecognitionData(out Mat data, out Mat response)
        {
            string[] rows = EmguAssert.ReadAllLines("letter-recognition.data");

            int varCount = rows[0].Split(',').Length - 1;
            data = new Mat(rows.Length, varCount, DepthType.Cv32F, 1);
            response = new Mat(rows.Length, 1, DepthType.Cv32F, 1);
            int count = 0;
            float[] dataValues = new float[rows.Length * varCount];
            float[] responseValues = new float[rows.Length];
            foreach (string row in rows)
            {
                string[] values = row.Split(',');
                Char c = Convert.ToChar(values[0]);
                responseValues[count] = Convert.ToInt32(c);
                for (int i = 1; i < values.Length; i++)
                    dataValues[count * varCount + i - 1] = Convert.ToSingle(values[i]);
                count++;
            }
            data.SetTo(dataValues);
            response.SetTo(responseValues);
        }
        
        /*
                private static void ReadMushroomData(out Matrix<float> data, out Matrix<float> response)
                {
                   string[] rows = EmguAssert.ReadAllLines("agaricus-lepiota.data");
        
                   int varCount = rows[0].Split(',').Length - 1;
                   data = new Matrix<float>(rows.Length, varCount);
                   response = new Matrix<float>(rows.Length, 1);
                   int count = 0;
                   foreach (string row in rows)
                   {
                      string[] values = row.Split(',');
                      Char c = Convert.ToChar(values[0]);
                      response[count, 0] = Convert.ToInt32(c);
                      for (int i = 1; i < values.Length; i++)
                         data[count, i - 1] = Convert.ToByte(Convert.ToChar(values[i]));
                      count++;
                   }
                }
        
                [Test]
                public void TestDTreesMushroom()
                {
                   Matrix<float> data, response;
                   ReadMushroomData(out data, out response);
        
                   //Use the first 80% of data as training sample
                   int trainingSampleCount = (int) (data.Rows * 0.8);
        
                   Matrix<Byte> varType = new Matrix<byte>(data.Cols + 1, 1);
                   varType.SetValue((byte) MlEnum.VarType.Categorical); //the data is categorical
        
                   Matrix<byte> sampleIdx = new Matrix<byte>(data.Rows, 1);
                   using (Matrix<byte> sampleRows = sampleIdx.GetRows(0, trainingSampleCount, 1))
                      sampleRows.SetValue(255);
        
                   float[] priors = new float[] {1, 0.5f};
                   GCHandle priorsHandle = GCHandle.Alloc(priors, GCHandleType.Pinned);
        
                   MCvDTreeParams param = new MCvDTreeParams();
                   param.maxDepth = 8;
                   param.minSampleCount = 10;
                   param.regressionAccuracy = 0;
                   param.useSurrogates = true;
                   param.maxCategories = 15;
                   param.cvFolds = 10;
                   param.use1seRule = true;
                   param.truncatePrunedTree = true;
                   param.priors = priorsHandle.AddrOfPinnedObject();
        
                   using (DTree dtree = new DTree())
                   {
                      bool success = dtree.Train(
                         data,
                         Emgu.CV.ML.MlEnum.DataLayoutType.RowSample,
                         response,
                         null,
                         sampleIdx,
                         varType,
                         null,
                         param);
        
                      if (!success)
                         return;
                      double trainDataCorrectRatio = 0;
                      double testDataCorrectRatio = 0;
                      for (int i = 0; i < data.Rows; i++)
                      {
                         using (Matrix<float> sample = data.GetRow(i))
                         {
                            double r = dtree.Predict(sample, null, false).value;
                            r = Math.Abs(r - response[i, 0]);
                            if (r < 1.0e-5)
                            {
                               if (i < trainingSampleCount)
                                  trainDataCorrectRatio++;
                               else
                                  testDataCorrectRatio++;
                            }
                         }
                      }
        
                      trainDataCorrectRatio /= trainingSampleCount;
                      testDataCorrectRatio /= (data.Rows - trainingSampleCount);
        
                      EmguAssert.WriteLine(String.Format("Prediction accuracy for training data :{0}%", trainDataCorrectRatio * 100));
                      EmguAssert.WriteLine(String.Format("Prediction accuracy for test data :{0}%", testDataCorrectRatio * 100));
                   }
        
                   priorsHandle.Free();
                }*/

        [Test]
        public void TestRTreesLetterRecognition()
        {
            Mat data, response;
            ReadLetterRecognitionData(out data, out response);
            float[] responseValues = response.GetData(false) as float[];

            int trainingSampleCount = (int)(data.Rows * 0.8);

            Mat varType = new Mat(data.Cols + 1, 1, DepthType.Cv8U, 1);
            Byte[] varTypeValues = new byte[data.Cols + 1];
            for (int i = 0; i < varTypeValues.Length - 1; i++)
            {
                varTypeValues[i] = (byte) MlEnum.VarType.Numerical; //the data is numerical
            }
            varTypeValues[data.Cols] = (byte)MlEnum.VarType.Categorical; //the response is categorical
            varType.SetTo(varTypeValues);

            Mat sampleIdx = new Mat(data.Rows, 1, DepthType.Cv8U, 1);
            //using (Matrix<byte> sampleRows = sampleIdx.GetRows(0, trainingSampleCount, 1))
            using (Mat sampleRows = new Mat(sampleIdx, new Range(0, trainingSampleCount), Range.All))
                sampleRows.SetTo(new MCvScalar(255, 255, 255, 255));

            using (RTrees forest = new RTrees())
            using (
                TrainData td = new TrainData(data, MlEnum.DataLayoutType.RowSample, response, null, sampleIdx, null,
                    varType))
            {
                forest.MaxDepth = 10;
                forest.MinSampleCount = 10;
                forest.RegressionAccuracy = 0.0f;
                forest.UseSurrogates = false;
                forest.MaxCategories = 15;
                forest.CalculateVarImportance = true;
                forest.ActiveVarCount = 4;
                forest.TermCriteria = new MCvTermCriteria(100, 0.01f);
                bool success = forest.Train(td);

                if (!success)
                    return;

                double trainDataCorrectRatio = 0;
                double testDataCorrectRatio = 0;
                for (int i = 0; i < data.Rows; i++)
                {
                    //using (Matrix<float> sample = data.GetRow(i))
                    using (Mat sample = new Mat(data, new Range(i, i + 1), Range.All))
                    {
                        double r = forest.Predict(sample, null);
                        r = Math.Abs(r - responseValues[i]);
                        if (r < 1.0e-5)
                        {
                            if (i < trainingSampleCount)
                                trainDataCorrectRatio++;
                            else
                                testDataCorrectRatio++;
                        }
                    }
                }

                trainDataCorrectRatio /= trainingSampleCount;
                testDataCorrectRatio /= (data.Rows - trainingSampleCount);

                StringBuilder builder = new StringBuilder();
                /*
                builder.Append("Variable Importance: ");
                using (Matrix<float> varImportance = forest.VarImportance)
                {
                   for (int i = 0; i < varImportance.Cols; i++)
                   {
                      builder.AppendFormat("{0} ", varImportance[0, i]);
                   }
                }*/

                EmguAssert.WriteLine(String.Format("Prediction accuracy for training data :{0}%",
                    trainDataCorrectRatio * 100));
                EmguAssert.WriteLine(String.Format("Prediction accuracy for test data :{0}%", testDataCorrectRatio * 100));
                EmguAssert.WriteLine(builder.ToString());
            }
        }

        /*
        [Test]
        public void TestERTreesLetterRecognition()
        {
           Matrix<float> data, response;
           ReadLetterRecognitionData(out data, out response);

           int trainingSampleCount = (int) (data.Rows * 0.8);

           Matrix<Byte> varType = new Matrix<byte>(data.Cols + 1, 1);
           varType.SetValue((byte) MlEnum.VarType.Numerical); //the data is numerical
           varType[data.Cols, 0] = (byte) MlEnum.VarType.Categorical; //the response is catagorical

           MCvRTParams param = new MCvRTParams();
           param.maxDepth = 10;
           param.minSampleCount = 10;
           param.regressionAccuracy = 0.0f;
           param.useSurrogates = false;
           param.maxCategories = 15;
           param.priors = IntPtr.Zero;
           param.calcVarImportance = true;
           param.nactiveVars = 4;
           param.termCrit = new MCvTermCriteria(100, 0.01f);
           param.termCrit.Type = Emgu.CV.CvEnum.TermCritType.Iter;

           using (ERTrees forest = new ERTrees())
           {
              bool success = forest.Train(
                 data.GetRows(0, trainingSampleCount, 1),
                 Emgu.CV.ML.MlEnum.DataLayoutType.RowSample,
                 response.GetRows(0, trainingSampleCount, 1),
                 null,
                 null, 
                 varType,
                 null,
                 param);

              if (!success)
                 return;

  #if !NETFX_CORE
              String fileName = Path.Combine(Path.GetTempPath(), "ERTree.xml");
              forest.Save(fileName);
              if (File.Exists(fileName))
                 File.Delete(fileName);
  #endif

              double trainDataCorrectRatio = 0;
              double testDataCorrectRatio = 0;
              for (int i = 0; i < data.Rows; i++)
              {
                 using (Matrix<float> sample = data.GetRow(i))
                 {
                    double r = forest.Predict(sample, null);
                    r = Math.Abs(r - response[i, 0]);
                    if (r < 1.0e-5)
                    {
                       if (i < trainingSampleCount)
                          trainDataCorrectRatio++;
                       else
                          testDataCorrectRatio++;
                    }
                 }
              }

              trainDataCorrectRatio /= trainingSampleCount;
              testDataCorrectRatio /= (data.Rows - trainingSampleCount);

              EmguAssert.WriteLine(String.Format("Prediction accuracy for training data :{0}%", trainDataCorrectRatio * 100));
              EmguAssert.WriteLine(String.Format("Prediction accuracy for test data :{0}%", testDataCorrectRatio * 100));

           }
        }*/

#if !ANDROID
        [Test]
        public void TestANN_MLP()
        {
            int trainSampleCount = 100;

            #region Generate the traning data and classes

            Mat trainData = new Mat(trainSampleCount, 2, DepthType.Cv32F, 1);
            Mat trainClasses = new Mat(trainSampleCount, 1, DepthType.Cv32F, 1);

            Mat img = new Mat(500, 500, DepthType.Cv8U, 3);

            Mat sample = new Mat(1, 2, DepthType.Cv32F, 1);

            Mat trainData1 = new Mat(trainData, new Range(0, trainSampleCount >> 1), Range.All);
            CvInvoke.Randn(trainData1, new MCvScalar(200), new MCvScalar(50));

            Mat trainData2 = new Mat(trainData, new Range(trainSampleCount >> 1, trainSampleCount), Range.All);
            CvInvoke.Randn(trainData2, new MCvScalar(300), new MCvScalar(50));

            Mat trainClasses1 = new Mat(trainClasses, new Range(0, trainSampleCount >> 1), Range.All);
            trainClasses1.SetTo(new MCvScalar(1.0));

            Mat trainClasses2 = new Mat(trainClasses, new Range(trainSampleCount >> 1, trainSampleCount), Range.All);
            trainClasses2.SetTo(new MCvScalar(2.0));

            /*
            Matrix<float> trainData = new Matrix<float>(trainSampleCount, 2);
            Matrix<float> trainClasses = new Matrix<float>(trainSampleCount, 1);

            Image<Bgr, Byte> img = new Image<Bgr, byte>(500, 500);

            Matrix<float> sample = new Matrix<float>(1, 2);
            Matrix<float> prediction = new Matrix<float>(1, 1);

            Matrix<float> trainData1 = trainData.GetRows(0, trainSampleCount >> 1, 1);
            trainData1.SetRandNormal(new MCvScalar(200), new MCvScalar(50));
            Matrix<float> trainData2 = trainData.GetRows(trainSampleCount >> 1, trainSampleCount, 1);
            trainData2.SetRandNormal(new MCvScalar(300), new MCvScalar(50));

            Matrix<float> trainClasses1 = trainClasses.GetRows(0, trainSampleCount >> 1, 1);
            trainClasses1.SetValue(1);
            Matrix<float> trainClasses2 = trainClasses.GetRows(trainSampleCount >> 1, trainSampleCount, 1);
            trainClasses2.SetValue(2);
            */
            #endregion

            //using (Matrix<int> layerSize = new Matrix<int>(new int[] { 2, 5, 1 }))
            //using(Mat layerSize = )
            using (Mat layerSizeMat = new Mat(3, 1, DepthType.Cv32S, 1))
            using (TrainData td = new TrainData(trainData, MlEnum.DataLayoutType.RowSample, trainClasses))
            using (ANN_MLP network = new ANN_MLP())
                using(Mat prediction = new Mat())
            {
                layerSizeMat.SetTo(new int[] { 2, 5, 1 });
                network.SetLayerSizes(layerSizeMat);
                network.SetActivationFunction(ANN_MLP.AnnMlpActivationFunction.SigmoidSym, 0, 0);
                network.TermCriteria = new MCvTermCriteria(10, 1.0e-8);
                network.SetTrainMethod(ANN_MLP.AnnMlpTrainMethod.Backprop, 0.1, 0.1);
                network.Train(td, (int)Emgu.CV.ML.MlEnum.AnnMlpTrainingFlag.Default);

#if !NETFX_CORE
                String fileName = Path.Combine(Path.GetTempPath(), "ann_mlp_model.xml");
                network.Save(fileName);
                if (File.Exists(fileName))
                    File.Delete(fileName);
#endif
                byte[] imageData = img.GetData(false) as byte[];
                for (int i = 0; i < img.Height; i++)
                {
                    for (int j = 0; j < img.Width; j++)
                    {
                        sample.SetTo(new float[] { j, i});
                        //sample.Data[0, 0] = j;
                        //sample.Data[0, 1] = i;
                        network.Predict(sample, prediction);

                        // estimates the response and get the neighbors' labels
                        float[] responses = prediction.GetData(false) as float[];
                        float response = responses[0];

                        // highlight the pixel depending on the accuracy (or confidence)
                        imageData[(i*img.Width + j)*3] = response < 1.5 ? (byte) 90 : (byte)0;
                        imageData[(i * img.Width + j) * 3+1] = response < 1.5 ? (byte)0 : (byte)90;
                        imageData[(i * img.Width + j) * 3+2] = response < 1.5 ? (byte)0 : (byte)0;
                    }
                }
                img.SetTo(imageData);
            }

            // display the original training samples
            float[,] trainData1Array = trainData1.GetData(true) as float[,];
            float[,] trainData2Array = trainData2.GetData(true) as float[,];
            for (int i = 0; i < (trainSampleCount >> 1); i++)
            {
                Point p1 = Point.Round(new PointF(trainData1Array[i, 0], trainData1Array[i, 1]));
                CvInvoke.Circle(img, p1, 2, new MCvScalar(255, 100,100), -1);
                //img.Draw(new CircleF(p1, 2), new Bgr(255, 100, 100), -1);
                Point p2 = Point.Round(new PointF(trainData2Array[i, 0], trainData2Array[i, 1]));
                CvInvoke.Circle(img, p2, 2, new MCvScalar(100, 255, 100), -1);
                //img.Draw(new CircleF(p2, 2), new Bgr(100, 255, 100), -1);
            }

            //Emgu.CV.WinForms.ImageViewer.Show(img);
        }
#endif


        [Test]
        public void TestKMeans()
        {
            int clustersCount = 5;
            int sampleCount = 300;
            int imageSize = 500;

            MCvScalar[] colors = new MCvScalar[]
            {
                new MCvScalar(0, 0, 255),
                new MCvScalar(0, 255, 0),
                new MCvScalar(255, 100, 100),
                new MCvScalar(255, 0, 255),
                new MCvScalar(0, 255, 255)
            };

            Mat image = new Mat(imageSize, imageSize, DepthType.Cv8U, 3);

            #region generate random samples

            Mat points = new Mat(sampleCount, 1, DepthType.Cv32F, 2);

            Mat clusters = new Mat(sampleCount, 1, DepthType.Cv32S, 1);
            Random r = new Random();
            for (int i = 0; i < clustersCount; i++)
            {
                //Matrix<float> row = points.GetRows(i * (sampleCount / clustersCount),
                //    (i + 1) * (sampleCount / clustersCount), 1);
                Mat row = new Mat(points, new Range(i * (sampleCount / clustersCount), (i + 1) * (sampleCount / clustersCount)), Range.All);
                CvInvoke.Randn(row, new MCvScalar(r.Next() % imageSize, r.Next() % imageSize),
                    new MCvScalar((r.Next() % imageSize) / 6, (r.Next() % imageSize) / 6));
                //row.SetRandNormal(new MCvScalar(r.Next() % imageSize, r.Next() % imageSize),
                //    new MCvScalar((r.Next() % imageSize) / 6, (r.Next() % imageSize) / 6));
            }
            using (ScalarArray ia = new ScalarArray(new MCvScalar()))
            {
                CvInvoke.AbsDiff(points, ia, points);
            }
            CvInvoke.RandShuffle(points, 1.0, 0);

            #endregion

            CvInvoke.Kmeans(
                points,
                2,
                clusters,
                new MCvTermCriteria(10, 1.0),
                5,
                CvEnum.KMeansInitType.PPCenters);

            float[,,] pointsData = points.GetData(true) as float[,,];
            int[,] clustersData = clusters.GetData(true) as int[,];
            for (int i = 0; i < sampleCount; i++)
            {
                PointF p = new PointF(pointsData[i, 0, 0], pointsData[i, 0, 1]);
                CvInvoke.Circle(image, Point.Round(p), 1, colors[clustersData[i, 0]], 1);
                //image.Draw(new CircleF(p, 1.0f), );
            }

            //Emgu.CV.WinForms.ImageViewer.Show(image);
        }

        [Test]
        public void TestKMeans2()
        {
            //int clustersCount = 2;
            int sampleCount = 300;
            int maxVal = 500;

            Random r = new Random();
            float[] values = new float[sampleCount];
            for (int i = 0; i < sampleCount; i++)
            {
                values[i] = (float)(r.NextDouble() * maxVal);
            }
            using (VectorOfInt labels = new VectorOfInt())
            using (VectorOfFloat vd = new VectorOfFloat(values))
            {
                CvInvoke.Kmeans(vd, 2, labels, new MCvTermCriteria(1000, 0.00001), 2, KMeansInitType.RandomCenters);
            }
        }

        private static void CreateSpheres(int sampleCount, Mat samples, Mat responses, bool floatResponses = false)
        {
            using (Mat r = new Mat())
            {
                MlInvoke.CreateConcentricSpheresTestSet(sampleCount, 2, 2, samples, r);
                using (Mat column = r.Reshape(1, sampleCount))
                    column.ConvertTo(responses, floatResponses ? DepthType.Cv32F : DepthType.Cv32S);
            }
        }

        private static Mat CreateFloatMat(int rows, int cols, params float[] values)
        {
            Mat m = new Mat(rows, cols, DepthType.Cv32F, 1);
            m.SetTo(values);
            return m;
        }

        [Test]
        public void TestTrainData()
        {
            using (Mat samples = CreateFloatMat(4, 2, 1, 2, 3, 4, 5, 6, 7, 8))
            using (Mat responses = new Mat(4, 1, DepthType.Cv32S, 1))
            using (VectorOfByte varType = new VectorOfByte(new byte[] { (byte)MlEnum.VarType.Categorical, (byte)MlEnum.VarType.Numerical, (byte)MlEnum.VarType.Categorical }))
            {
                responses.SetTo(new int[] { 7, 5, 7, 5 });
                using (TrainData data = new TrainData(samples, MlEnum.DataLayoutType.RowSample, responses, null, null, null, varType))
                {
                    EmguAssert.AreEqual(MlEnum.DataLayoutType.RowSample, data.Layout);
                    EmguAssert.AreEqual(4, data.SampleCount);
                    EmguAssert.AreEqual(4, data.TrainSampleCount);
                    EmguAssert.AreEqual(0, data.TestSampleCount);
                    EmguAssert.AreEqual(2, data.VarCount);
                    EmguAssert.AreEqual(2, data.AllVarCount);
                    EmguAssert.AreEqual(MlEnum.VarType.Categorical, data.ResponseType);

                    Assert.That(data.GetSample(1), Is.EqualTo(new float[] { 3, 4 }));
                    Assert.That(data.GetSample(1, new int[] { 1 }), Is.EqualTo(new float[] { 4 }));
                    Assert.That(data.GetValues(1), Is.EqualTo(new float[] { 2, 4, 6, 8 }));
                    Assert.That(data.GetValues(1, new int[] { 3, 0 }), Is.EqualTo(new float[] { 8, 2 }));
                    Assert.That(data.GetNormCatValues(0), Is.EqualTo(new int[] { 0, 1, 2, 3 }));
                    Assert.That(data.GetNormCatValues(0, new int[] { 2 }), Is.EqualTo(new int[] { 2 }));
                    EmguAssert.AreEqual(4, data.GetCatCount(0));
                    EmguAssert.AreEqual(0, data.GetCatCount(1));
                    using (Mat labels = data.GetClassLabels())
                        Assert.That(labels.GetData(), Is.EqualTo(new int[] { 5, 7 }));
                    using (Mat indices = data.GetNormCatResponses())
                        Assert.That(indices.GetData(), Is.EqualTo(new int[,] { { 1 }, { 0 }, { 1 }, { 0 } }));
                    using (Mat map = data.GetCatMap())
                        Assert.That(map.GetData(), Is.EqualTo(new int[] { 1, 3, 5, 7 }));

                    Assert.Throws<CvException>(() => data.GetSample(4));
                    Assert.Throws<CvException>(() => data.GetSample(-1));
                    Assert.Throws<CvException>(() => data.GetSample(0, new int[] { 2 }));
                    Assert.Throws<CvException>(() => data.GetValues(2));
                    Assert.Throws<CvException>(() => data.GetValues(0, new int[] { 4 }));
                    Assert.Throws<CvException>(() => data.SetTrainTestSplit(4));

                    using (Mat test = data.GetTestSamples())
                        EmguAssert.IsTrue(test.IsEmpty);
                    data.SetTrainTestSplit(3, false);
                    EmguAssert.AreEqual(3, data.TrainSampleCount);
                    EmguAssert.AreEqual(1, data.TestSampleCount);
                    using (Mat test = data.GetTestSamples())
                        Assert.That(test.GetData(), Is.EqualTo(new float[,] { { 7, 8 } }));
                    using (Mat testResponses = data.GetTestResponses())
                        Assert.That(testResponses.GetData(), Is.EqualTo(new int[,] { { 5 } }));
                    using (Mat train = data.GetTrainSamples(MlEnum.DataLayoutType.ColSample))
                        Assert.That(train.GetData(), Is.EqualTo(new float[,] { { 1, 3, 5 }, { 2, 4, 6 } }));
                    data.SetTrainTestSplitRatio(0.5);
                    data.ShuffleTrainTest();
                    EmguAssert.AreEqual(2, data.TrainSampleCount);
                }

                // Responses that are not categorical don't have class indices
                using (Mat values = CreateFloatMat(4, 1, 1, 2, 3, 4))
                using (TrainData data = new TrainData(samples, MlEnum.DataLayoutType.RowSample, values))
                {
                    data.SetTrainTestSplit(2);
                    EmguAssert.AreEqual(MlEnum.VarType.Numerical, data.ResponseType);
                    using (Mat train = data.GetTrainNormCatResponses())
                    using (Mat test = data.GetTestNormCatResponses())
                    using (Mat labels = data.GetClassLabels())
                        EmguAssert.IsTrue(train.IsEmpty && test.IsEmpty && labels.IsEmpty);
                }

                using (Mat result = new Mat())
                using (VectorOfInt idx = new VectorOfInt(new int[] { 2, 0 }))
                using (VectorOfInt badIdx = new VectorOfInt(new int[] { 4 }))
                {
                    TrainData.GetSubMatrix(samples, idx, MlEnum.DataLayoutType.RowSample, result);
                    Assert.That(result.GetData(), Is.EqualTo(new float[,] { { 5, 6 }, { 1, 2 } }));
                    Assert.Throws<CvException>(() => TrainData.GetSubMatrix(samples, badIdx, MlEnum.DataLayoutType.RowSample, result));
                }
            }
        }

        /// <summary>
        /// The training data must not use the memory of its input after that is released, and integer samples must keep their values
        /// </summary>
        [Test]
        public void TestTrainDataInput()
        {
            float[] values = new float[] { 1, 2, 3, 4 };
            GCHandle handle = GCHandle.Alloc(values, GCHandleType.Pinned);
            TrainData data;
            using (Mat samples = new Mat(2, 2, DepthType.Cv32F, 1, handle.AddrOfPinnedObject(), 2 * sizeof(float)))
            using (Mat responses = CreateFloatMat(2, 1, 1, 2))
                data = new TrainData(samples, MlEnum.DataLayoutType.RowSample, responses);
            values[0] = 99;
            handle.Free();
            using (data)
                Assert.That(data.GetSample(0), Is.EqualTo(new float[] { 1, 2 }));

            using (Mat samples = new Mat(2, 2, DepthType.Cv32S, 1))
            using (Mat responses = CreateFloatMat(2, 1, 1, 2))
            {
                samples.SetTo(new int[] { 10, 20, 30, 40 });
                using (TrainData intData = new TrainData(samples, MlEnum.DataLayoutType.RowSample, responses))
                    Assert.That(intData.GetSample(1), Is.EqualTo(new float[] { 30, 40 }));
            }
        }

        [Test]
        public void TestTrainDataLoadFromCSV()
        {
            String fileName = Path.GetTempFileName();
            try
            {
                File.WriteAllText(fileName, "size,color,class\n1,red,1\n# comment\n2,blue,0\n?,red,1\n");
                using (TrainData data = TrainData.LoadFromCSV(fileName, 1))
                {
                    EmguAssert.AreEqual(3, data.SampleCount);
                    EmguAssert.AreEqual(2, data.VarCount);
                    EmguAssert.AreEqual(MlEnum.VarType.Categorical, data.ResponseType);
                    Assert.That(data.GetNames(), Is.EqualTo(new String[] { "?", "red", "blue" }));
                    Assert.That(data.GetSample(1), Is.EqualTo(new float[] { 2, 2 }));
                    Assert.That(data.GetSample(2), Is.EqualTo(new float[] { TrainData.MissingValue, 1 }));
                    using (Mat missing = data.GetMissing())
                        EmguAssert.AreEqual(1, CvInvoke.CountNonZero(missing));
                    using (Mat varType = data.GetVarType())
                        Assert.That(varType.GetData(), Is.EqualTo(new byte[] { 0, 1, 1 }));
                }
                using (TrainData data = TrainData.LoadFromCSV(fileName, 1, 0))
                using (Mat responses = data.GetResponses())
                    EmguAssert.AreEqual(1f, ((float[,])responses.GetData())[0, 0]);
                using (TrainData data = TrainData.LoadFromCSV(fileName, 1, -2))
                    EmguAssert.AreEqual(3, data.VarCount);

                Assert.Throws<CvException>(() => TrainData.LoadFromCSV(fileName, 1, 3));
                Assert.Throws<CvException>(() => TrainData.LoadFromCSV(fileName, 1, 1, 9));
                Assert.Throws<CvException>(() => TrainData.LoadFromCSV(fileName, 1, 0, 3));
                Assert.Throws<CvException>(() => TrainData.LoadFromCSV(fileName, 9));
                File.WriteAllText(fileName, "");
                Assert.Throws<CvException>(() => TrainData.LoadFromCSV(fileName));
            }
            finally
            {
                File.Delete(fileName);
            }
            Assert.Throws<CvException>(() => TrainData.LoadFromCSV(fileName));
        }

        [Test]
        public void TestStatModelAccessors()
        {
            using (Mat samples = new Mat())
            using (Mat responses = new Mat())
            using (Mat results = new Mat())
            using (Mat wrongSamples = new Mat(2, 1, DepthType.Cv32F, 1))
            {
                CreateSpheres(100, samples, responses);
                wrongSamples.SetTo(new MCvScalar(1));
                using (TrainData data = new TrainData(samples, MlEnum.DataLayoutType.RowSample, responses))
                using (NormalBayesClassifier bayes = new NormalBayesClassifier())
                using (KNearest knn = new KNearest())
                using (SVM svm = new SVM())
                using (DTrees dtrees = new DTrees() { CVFolds = 0, MaxDepth = 8 })
                using (RTrees rtrees = new RTrees())
                using (Boost boost = new Boost() { BoostType = Boost.Type.Gentle })
                {
                    foreach (IStatModel model in new IStatModel[] { bayes, knn, svm, dtrees, rtrees, boost })
                    {
                        String name = model.GetType().Name;
                        EmguAssert.IsTrue(!model.IsTrained(), name);
                        EmguAssert.AreEqual(0, model.GetVarCount(), name);
                        Assert.Throws<CvException>(() => model.CalcError(data, false), name);

                        EmguAssert.IsTrue(model.Train(data), name);
                        EmguAssert.IsTrue(model.IsTrained(), name);
                        EmguAssert.IsTrue(model.IsClassifier(), name);
                        EmguAssert.AreEqual(2, model.GetVarCount(), name);
                        float error = model.CalcError(data, false, results);
                        EmguAssert.IsTrue(error >= 0 && error < 30, String.Format("{0}: {1}", name, error));
                        EmguAssert.AreEqual(100, results.Rows, name);

                        // OpenCV doesn't check this for DTrees
                        Assert.Throws<CvException>(() => model.Predict(wrongSamples, results), name);
                    }
                    data.SetTrainTestSplit(60);
                    knn.CalcError(data, true, results);
                    EmguAssert.AreEqual(40, results.Rows);
                }
            }
        }

        [Test]
        public void TestTreeModel()
        {
            using (Mat samples = CreateFloatMat(8, 1, 1, 2, 3, 4, 11, 12, 13, 14))
            using (Mat responses = new Mat(8, 1, DepthType.Cv32S, 1))
            using (DTrees tree = new DTrees() { CVFolds = 0, MinSampleCount = 2, MaxDepth = 3 })
            {
                responses.SetTo(new int[] { 5, 5, 5, 5, 9, 9, 9, 9 });
                EmguAssert.AreEqual(0, tree.GetNodes().Length);
                EmguAssert.IsTrue(tree.Train(samples, MlEnum.DataLayoutType.RowSample, responses));

                int[] roots = tree.GetRoots();
                DTrees.Node[] nodes = tree.GetNodes();
                DTrees.Split[] splits = tree.GetSplits();
                EmguAssert.AreEqual(1, roots.Length);
                EmguAssert.AreEqual(3, nodes.Length);
                EmguAssert.AreEqual(1, splits.Length);
                DTrees.Node root = nodes[roots[0]];
                EmguAssert.AreEqual(-1, root.Parent);
                DTrees.Split split = splits[root.Split];
                EmguAssert.AreEqual(0, split.VarIdx);
                EmguAssert.IsTrue(split.C > 4 && split.C < 11);
                EmguAssert.AreEqual(-1, split.Next);
                DTrees.Node left = nodes[split.Inversed ? root.Right : root.Left];
                DTrees.Node right = nodes[split.Inversed ? root.Left : root.Right];
                EmguAssert.AreEqual(5.0, left.Value);
                EmguAssert.AreEqual(0, left.ClassIdx);
                EmguAssert.AreEqual(9.0, right.Value);
                EmguAssert.AreEqual(1, right.ClassIdx);
                EmguAssert.AreEqual(roots[0], right.Parent);
                EmguAssert.AreEqual(-1, right.Left);
                EmguAssert.AreEqual(0, tree.GetSubsets().Length);

                // The same with a categorical variable
                using (VectorOfByte varType = new VectorOfByte(new byte[] { 1, 1 }))
                using (TrainData data = new TrainData(samples, MlEnum.DataLayoutType.RowSample, responses, null, null, null, varType))
                {
                    EmguAssert.IsTrue(tree.Train(data));
                    EmguAssert.IsTrue(tree.GetSubsets().Length > 0);
                    EmguAssert.AreEqual(0f, tree.CalcError(data, false));
                }

                using (Mat priors = tree.GetPriors())
                    EmguAssert.IsTrue(priors.IsEmpty);
                using (Mat priors = CreateFloatMat(1, 2, 1, 10))
                    tree.SetPriors(priors);
                using (Mat priors = tree.GetPriors())
                    Assert.That(priors.GetData(), Is.EqualTo(new float[,] { { 1, 10 } }));
                EmguAssert.IsTrue(tree.Train(samples, MlEnum.DataLayoutType.RowSample, responses));
                using (Mat priors = CreateFloatMat(1, 3, 1, 1, 1))
                    tree.SetPriors(priors);
                Assert.Throws<CvException>(() => tree.Train(samples, MlEnum.DataLayoutType.RowSample, responses));
                tree.SetPriors(null);
                EmguAssert.IsTrue(tree.Train(samples, MlEnum.DataLayoutType.RowSample, responses));
            }

            using (Mat samples = new Mat())
            using (Mat responses = new Mat())
            using (RTrees forest = new RTrees() { CalculateVarImportance = true })
            using (Boost boost = new Boost() { WeakCount = 7, WeightTrimRate = 0, BoostType = Boost.Type.Gentle })
            {
                CreateSpheres(100, samples, responses);
                EmguAssert.IsTrue(forest.Train(samples, MlEnum.DataLayoutType.RowSample, responses));
                EmguAssert.IsTrue(forest.GetRoots().Length > 0);
                EmguAssert.IsTrue(forest.OOBError >= 0 && forest.OOBError < 0.5);
                using (Mat importance = forest.GetVarImportance())
                    Assert.That(CvInvoke.Sum(importance).V0, Is.EqualTo(1.0).Within(1e-4));

                EmguAssert.AreEqual(Boost.Type.Gentle, boost.BoostType);
                EmguAssert.AreEqual(0.0, boost.WeightTrimRate);
                EmguAssert.IsTrue(boost.Train(samples, MlEnum.DataLayoutType.RowSample, responses));
                EmguAssert.AreEqual(7, boost.WeakCount);
                EmguAssert.AreEqual(7, boost.GetRoots().Length);
            }
        }

        [Test]
        public void TestNormalBayesClassifierPredictProb()
        {
            using (Mat samples = CreateFloatMat(6, 1, 1, 2, 3, 11, 12, 13))
            using (Mat responses = new Mat(6, 1, DepthType.Cv32S, 1))
            using (NormalBayesClassifier classifier = new NormalBayesClassifier())
            using (Mat results = new Mat())
            using (Mat probabilities = new Mat())
            {
                responses.SetTo(new int[] { 4, 4, 4, 6, 6, 6 });
                Assert.Throws<CvException>(() => classifier.PredictProb(samples, results, probabilities));
                classifier.Train(samples, MlEnum.DataLayoutType.RowSample, responses);
                classifier.PredictProb(samples, results, probabilities);
                Assert.That(results.GetData(), Is.EqualTo(responses.GetData()));
                float[,] p = (float[,])probabilities.GetData();
                EmguAssert.AreEqual(2, p.GetLength(1));
                for (int i = 0; i < 6; i++)
                    EmguAssert.AreEqual(i >= 3, p[i, 1] > p[i, 0]);
            }
        }

        [Test]
        public void TestEMAccessors()
        {
            using (Mat mean1 = CreateFloatMat(1, 2, 0, 0))
            using (Mat mean2 = CreateFloatMat(1, 2, 100, 50))
            using (Mat cov = Mat.Eye(2, 2, DepthType.Cv32F, 1))
            using (Mat samples1 = new Mat())
            using (Mat samples2 = new Mat())
            using (Mat samples = new Mat())
            using (Mat labels = new Mat())
            using (Mat probs = new Mat())
            using (VectorOfMat covs = new VectorOfMat())
            using (EM em = new EM() { ClustersNumber = 2 })
            {
                MlInvoke.RandMVNormal(mean1, cov, 200, samples1);
                MlInvoke.RandMVNormal(mean2, cov, 100, samples2);
                CvInvoke.VConcat(samples1, samples2, samples);
                Assert.Throws<CvException>(() => em.Predict2(mean1));
                EmguAssert.IsTrue(em.TrainEM(samples, null, labels, probs));

                double[,] means, weights;
                using (Mat m = em.GetMeans())
                    means = (double[,])m.GetData();
                using (Mat w = em.GetWeights())
                    weights = (double[,])w.GetData();
                int first = means[0, 0] < 50 ? 0 : 1;
                Assert.That(means[first, 0], Is.EqualTo(0.0).Within(0.5));
                Assert.That(means[1 - first, 0], Is.EqualTo(100.0).Within(0.5));
                Assert.That(means[1 - first, 1], Is.EqualTo(50.0).Within(0.5));
                Assert.That(weights[0, first], Is.EqualTo(2.0 / 3).Within(0.01));
                em.GetCovs(covs);
                EmguAssert.AreEqual(2, covs.Size);
                using (Mat c = covs[first])
                    Assert.That(((double[,])c.GetData())[0, 0], Is.EqualTo(1.0).Within(0.5));

                MCvPoint2D64f near = em.Predict2(mean1, probs);
                MCvPoint2D64f far = em.Predict2(mean2);
                EmguAssert.AreEqual((double)first, near.Y);
                EmguAssert.AreEqual(1.0 - first, far.Y);
                EmguAssert.IsTrue(near.X < 0 && near.X > -10);
                Assert.That(CvInvoke.Sum(probs).V0, Is.EqualTo(1.0).Within(1e-6));

                // TrainM must use the given probabilities
                using (Mat probs0 = new Mat(300, 2, DepthType.Cv64F, 1))
                using (Mat left = new Mat(probs0, new Rectangle(0, 0, 1, 300)))
                using (Mat top = new Mat(probs0, new Rectangle(0, 0, 1, 200)))
                using (Mat bottom = new Mat(probs0, new Rectangle(1, 200, 1, 100)))
                using (EM em2 = new EM() { ClustersNumber = 2 })
                using (Mat logLikelihoods = new Mat())
                {
                    probs0.SetTo(new MCvScalar(0));
                    top.SetTo(new MCvScalar(1));
                    bottom.SetTo(new MCvScalar(1));
                    em2.TrainM(samples, probs0, logLikelihoods, labels, probs);
                    using (Mat m = em2.GetMeans())
                    {
                        Assert.That(((double[,])m.GetData())[0, 0], Is.EqualTo(0.0).Within(0.5));
                        Assert.That(((double[,])m.GetData())[1, 0], Is.EqualTo(100.0).Within(0.5));
                    }
                }
            }
        }

        [Test]
        public void TestSVMAccessors()
        {
            using (Mat samples = CreateFloatMat(4, 2, 0, 0, 0, 1, 4, 0, 4, 1))
            using (Mat responses = new Mat(4, 1, DepthType.Cv32S, 1))
            using (SVM svm = new SVM() { Type = SVM.SvmType.CSvc, C = 100 })
            using (Mat alpha = new Mat())
            using (Mat idx = new Mat())
            {
                responses.SetTo(new int[] { 1, 1, 2, 2 });
                svm.SetKernel(SVM.SvmKernelType.Linear);
                Assert.Throws<CvException>(() => svm.GetDecisionFunction(0, alpha, idx));
                EmguAssert.IsTrue(svm.Train(samples, MlEnum.DataLayoutType.RowSample, responses));

                double rho = svm.GetDecisionFunction(0, alpha, idx);
                using (Mat vectors = svm.GetSupportVectors())
                using (Mat all = svm.GetUncompressedSupportVectors())
                {
                    EmguAssert.AreEqual(1, vectors.Rows);
                    EmguAssert.IsTrue(all.Rows >= 2);
                    EmguAssert.AreEqual(2, all.Cols);

                    // The border is in the middle
                    float[,] v = (float[,])vectors.GetData();
                    Assert.That(((double[,])alpha.GetData())[0, 0] * v[0, 0] * 2 - rho, Is.EqualTo(0.0).Within(0.01));
                }
                Assert.Throws<CvException>(() => svm.GetDecisionFunction(1, alpha, idx));

                using (Mat weights = svm.GetClassWeights())
                    EmguAssert.IsTrue(weights.IsEmpty);
                using (Mat weights = CreateFloatMat(1, 2, 1, 3))
                    svm.SetClassWeights(weights);
                using (Mat weights = svm.GetClassWeights())
                    Assert.That(weights.GetData(), Is.EqualTo(new float[,] { { 1, 3 } }));
                EmguAssert.IsTrue(svm.Train(samples, MlEnum.DataLayoutType.RowSample, responses));
                using (Mat weights = CreateFloatMat(1, 3, 1, 3, 1))
                    svm.SetClassWeights(weights);
                Assert.Throws<CvException>(() => svm.Train(samples, MlEnum.DataLayoutType.RowSample, responses));
                svm.SetClassWeights(null);
                EmguAssert.IsTrue(svm.Train(samples, MlEnum.DataLayoutType.RowSample, responses));
            }
        }

        [Test]
        public void TestLinearModelAccessors()
        {
            using (Mat samples = CreateFloatMat(6, 1, -3, -2, -1, 1, 2, 3))
            using (Mat labels = CreateFloatMat(6, 1, 0, 0, 0, 1, 1, 1))
            using (Mat signs = CreateFloatMat(6, 1, -1, -1, -1, 1, 1, 1))
            using (LogisticRegression regression = new LogisticRegression() { LearningRate = 0.1, Iterations = 200 })
            using (SVMSGD sgd = new SVMSGD())
            using (ANN_MLP network = new ANN_MLP())
            using (VectorOfInt layers = new VectorOfInt(new int[] { 1, 3, 1 }))
            {
                EmguAssert.IsTrue(regression.Train(samples, MlEnum.DataLayoutType.RowSample, labels));
                using (Mat thetas = regression.GetLearntThetas())
                {
                    EmguAssert.AreEqual(new Size(2, 1), thetas.Size);
                    EmguAssert.IsTrue(((float[,])thetas.GetData())[0, 1] > 0);
                }

                EmguAssert.IsTrue(sgd.Train(samples, MlEnum.DataLayoutType.RowSample, signs));
                using (Mat weights = sgd.GetWeights())
                {
                    float w = ((float[,])weights.GetData())[0, 0];
                    EmguAssert.IsTrue(w > 0);
                    EmguAssert.IsTrue(-3 * w + sgd.Shift < 0 && 3 * w + sgd.Shift > 0);
                }

                network.SetLayerSizes(layers);
                network.SetActivationFunction(ANN_MLP.AnnMlpActivationFunction.SigmoidSym);
                network.SetTrainMethod(ANN_MLP.AnnMlpTrainMethod.Anneal);
                network.SetAnnealEnergyRNG(1);
                EmguAssert.AreEqual(ANN_MLP.AnnMlpTrainMethod.Anneal, network.TrainMethod);
                network.SetTrainMethod(ANN_MLP.AnnMlpTrainMethod.Rprop);
                Assert.Throws<CvException>(() => network.GetWeights(1));
                EmguAssert.IsTrue(network.Train(samples, MlEnum.DataLayoutType.RowSample, signs));
                using (Mat sizes = network.GetLayerSizes())
                    EmguAssert.AreEqual(3, sizes.Rows * sizes.Cols);
                using (Mat weights = network.GetWeights(1))
                    EmguAssert.AreEqual(new Size(3, 2), weights.Size);
                Assert.Throws<CvException>(() => network.GetWeights(5));
            }
        }
    }
}
