//----------------------------------------------------------------------------
//
//  Copyright (C) 2004-2026 by EMGU Corporation. All rights reserved.
//
//----------------------------------------------------------------------------

#include "zlibCompression.h"

static void checkZlibResult(int zResult)
{
   switch (zResult)
   {
   case Z_OK:
      return;
   case Z_BUF_ERROR:
      CV_Error(cv::Error::StsError, "Output buffer wasn't large enough");
   case Z_MEM_ERROR:
      CV_Error(cv::Error::StsNoMem, "Out of memory");
   case Z_DATA_ERROR:
      CV_Error(cv::Error::StsError, "The compressed data is corrupted or incomplete");
   case Z_STREAM_ERROR:
      CV_Error(cv::Error::StsBadArg, "Invalid compression level");
   default:
      CV_Error(cv::Error::StsError, cv::format("zlib returned error code %d", zResult));
   }
}

int zlib_compress_bound(int length) { return (int) compressBound(length); };
void zlib_compress2(Byte* dataCompressed, int* sizeDataCompressed, Byte* dataOriginal, int sizeDataOriginal, int compressionLevel)
{
   try
   {
      uLongf sizeCompressed = *sizeDataCompressed;
      checkZlibResult(compress2(dataCompressed, &sizeCompressed, dataOriginal, sizeDataOriginal, compressionLevel));
      *sizeDataCompressed = (int) sizeCompressed;
   }
   CVAPI_CATCH_CV_ERRORS_VOID
}

void zlib_uncompress(Byte* dataUncompressed, int* sizeDataUncompressed, Byte* compressedData, int sizeDataCompressed)
{
   try
   {
      uLongf sizeUncompressed = *sizeDataUncompressed;
      checkZlibResult(uncompress(dataUncompressed, &sizeUncompressed, compressedData, sizeDataCompressed));
      *sizeDataUncompressed = (int) sizeUncompressed;
   }
   CVAPI_CATCH_CV_ERRORS_VOID
}
