//----------------------------------------------------------------------------
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Emgu.CV;
using Emgu.CV.Aruco;
using Emgu.CV.CvEnum;
using Emgu.CV.Features;
using Emgu.CV.Flann;
using Emgu.CV.Shape;
using Emgu.CV.Stitching;
using Emgu.CV.Text;
using Emgu.CV.Structure;
using Emgu.CV.Bioinspired;
using Emgu.CV.Dpm;
using Emgu.CV.ImgHash;
using Emgu.CV.Face;
using Emgu.CV.StructuredLight;
using Emgu.CV.Dnn;
using Emgu.CV.Cuda;
using Emgu.CV.Mcc;
using Emgu.CV.Models;
using Emgu.CV.Tiff;
using Emgu.CV.Util;
using Emgu.CV.VideoStab;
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

namespace Emgu.CV.Test
{
    [TestFixture]
    public class AutoTestRetina
    {
        [Test]
        public void TestRetina()
        {

            Mat image = EmguAssert.LoadMat("pedestrian.png", ImreadModes.ColorBgr);
            using (Retina retina = new Retina(
                       image.Size,
                       true,
                       Retina.ColorSamplingMethod.ColorBayer,
                       false,
                       1.0,
                       10.0))
            {
                Retina.RetinaParameters p = retina.Parameters;
                Retina.IplMagnoParameters iplP = p.IplMagno;
                float oldval = iplP.ParasolCellsK;
                iplP.ParasolCellsK += 0.01f;
                iplP.NormaliseOutput = false;
                p.IplMagno = iplP;
                retina.Parameters = p;
                float newval = retina.Parameters.IplMagno.ParasolCellsK;

                EmguAssert.AreEqual(newval, oldval + 0.01f);

                retina.Run(image);
                Mat out1 = new Mat();
                Mat out2 = new Mat();
                retina.GetMagno(out1);
                retina.GetParvo(out2);
            }
        }

#if !NETFX_CORE
        [Test]
        public void TestRetinaFastToneMapping([Values(1, 3)] int channels)
        {
            //The left half is very dark, the right half is bright.
            using (Mat image = new Mat(120, 160, DepthType.Cv8U, channels))
            using (Mat dark = new Mat(image, new Rectangle(0, 0, 80, 120)))
            using (Mat bright = new Mat(image, new Rectangle(80, 0, 80, 120)))
            using (Mat result = new Mat())
            using (Bioinspired.RetinaFastToneMapping tm = new Bioinspired.RetinaFastToneMapping(image.Size))
            {
                dark.SetTo(new MCvScalar(10, 10, 10));
                bright.SetTo(new MCvScalar(220, 220, 220));

                tm.Setup(3.0f, 1.0f, 1.0f);
                tm.ApplyFastToneMapping(image, result);

                EmguAssert.IsTrue(result.Size == image.Size);
                EmguAssert.IsTrue(result.NumberOfChannels == channels);

                using (Mat resultDark = new Mat(result, new Rectangle(0, 0, 80, 120)))
                using (Mat resultBright = new Mat(result, new Rectangle(80, 0, 80, 120)))
                {
                    //Tone mapping must brighten the dark half and keep it darker than the bright one.
                    double darkMean = CvInvoke.Mean(resultDark).V0;
                    double brightMean = CvInvoke.Mean(resultBright).V0;
                    EmguAssert.IsTrue(darkMean > 20);
                    EmguAssert.IsTrue(brightMean > darkMean);

                    //Using the same object again must give the same result.
                    using (Mat again = new Mat())
                    {
                        tm.ApplyFastToneMapping(image, again);
                        EmguAssert.IsTrue(CvInvoke.Norm(result, again, NormType.C) == 0);
                    }

                    //A smaller mean luminance factor makes the effect stronger.
                    using (Mat stronger = new Mat())
                    {
                        tm.Setup(3.0f, 1.0f, 0.2f);
                        tm.ApplyFastToneMapping(image, stronger);
                        using (Mat roi = new Mat(stronger, new Rectangle(0, 0, 80, 120)))
                            EmguAssert.IsTrue(CvInvoke.Mean(roi).V0 > darkMean + 20);
                    }
                }
            }
        }
#endif
    }
}
