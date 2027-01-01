//----------------------------------------------------------------------------
//  Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
//----------------------------------------------------------------------------

using System;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using NUnit.Framework.Internal;

[assembly: Emgu.CV.Test.SkipMissingModules]

namespace Emgu.CV.Test
{
    /// <summary>
    /// Reports a test as skipped, instead of failed, when it needs an OpenCV module that the native library was built
    /// without. Only active when the environment variable EMGU_CV_TEST_SKIP_MISSING_MODULES is 1. Set it when testing
    /// a mini or core build. Leave it unset for a full build, where a missing module is a real failure.
    /// </summary>
    [AttributeUsage(AttributeTargets.Assembly)]
    public sealed class SkipMissingModulesAttribute : Attribute, ITestAction
    {
        private static readonly bool Enabled =
            Environment.GetEnvironmentVariable("EMGU_CV_TEST_SKIP_MISSING_MODULES") == "1";

        public ActionTargets Targets => ActionTargets.Test;

        public void BeforeTest(ITest test)
        {
        }

        public void AfterTest(ITest test)
        {
            if (!Enabled)
                return;

            //All the native fallbacks use this wording, for example throw_no_photo() in photo_c.h
            TestResult result = TestExecutionContext.CurrentContext.CurrentResult;
            if (result.ResultState.Status == TestStatus.Failed
                && result.Message != null
                && result.Message.Contains("is compiled without"))
            {
                result.SetResult(ResultState.Ignored, result.Message);
            }
        }
    }
}
