# Copies the signed MSIX installer (produced by AppxPackage under
# AppPackages/<AppxPackageName>_Test/<AppxPackageName>.msix) to the repo's package/ staging
# folder. This needs to be a cmake -P script rather than a plain `copy`
# COMMAND because the AppPackages subfolder name embeds the manifest Version,
# and cmd.exe's `copy` only expands wildcards in the filename component of a
# path, not in a directory component -- file(GLOB ...) has no such limit.
#
# Expects -DSRC_DIR=<MauiDemoApp project dir> -DDEST_DIR=<repo>/package
#         -DPLATFORM=<x64, arm64 or x86> -DVERSION=<EmguCVPackageVersion, e.g. "5.1.0.6716">
#
# Only this platform's package for this version is copied: AppPackages also keeps the
# packages of earlier builds and other architectures, and BundleMsixPackages.cmake's
# _bundle_staging copies.

SET(_name "Emgu.CV.Maui.Demo.windows.${PLATFORM}.${VERSION}")
FILE(GLOB MSIX_FILE "${SRC_DIR}/AppPackages/${_name}*/${_name}.msix")
LIST(LENGTH MSIX_FILE _count)
IF(NOT _count EQUAL 1)
  MESSAGE(FATAL_ERROR "Expected one ${_name}.msix under ${SRC_DIR}/AppPackages, found ${_count}: ${MSIX_FILE} -- did the MSIX publish step run?")
ENDIF()

FILE(MAKE_DIRECTORY "${DEST_DIR}")
FILE(COPY ${MSIX_FILE} DESTINATION "${DEST_DIR}")
MESSAGE(STATUS "Copied ${MSIX_FILE} to ${DEST_DIR}")
