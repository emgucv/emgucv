#!/usr/bin/env python3
# Copyright (C) 2004-2027 by EMGU Corporation. All rights reserved.
"""Moves the end year of the EMGU Corporation copyright lines to a new year (run it once a year).

    python miscellaneous/upgrade_header_year.py            # to the current year
    python miscellaneous/upgrade_header_year.py 2028       # to a given year
    python miscellaneous/upgrade_header_year.py --dry-run  # only say what would change

"2004-<year> by EMGU Corporation", "2004-<year> EMGU Corporation" and the older "2004-<year> by EMGU." become
"2004-<new year> ...", whatever the old year was, so a file an earlier upgrade missed is caught up. Only the files git
tracks in this repository are read: the submodules (opencv, opencv_contrib, tesseract, vtk and the others) and the
build folders are never touched. Files are rewritten as bytes, so their line endings stay as they are, and binary
files are skipped.

The copyright of the NuGet packages, the assemblies and the native version resource is not a header: it is written
at configure time from CURRENT_YEAR, so it needs no upgrade.

Nothing is committed. It replaces HeaderUpgradeScript.txt: that one ran sed over every file under the repository
root (the submodules and build folders too), removed the carriage returns of CRLF files when run from Git Bash, and
had both years written in it.
"""
import argparse
import datetime
import os
import re
import subprocess
import sys

FIRST_YEAR = "2004"
# Group 2 is the year that changes; " by" and " Corporation" are optional (a few old headers say "by EMGU.").
PATTERN = re.compile(rb"(" + FIRST_YEAR.encode() + rb"-)(\d{4})((?: by)? EMGU\b)")
ANY_RANGE = re.compile(FIRST_YEAR.encode() + rb"-\d{4}")


def upgrade(data, year):
    """The data with every older end year replaced, and how many were replaced."""
    count = 0

    def replace(match):
        nonlocal count
        if int(match.group(2)) >= int(year):
            return match.group(0)
        count += 1
        return match.group(1) + year.encode() + match.group(3)

    return PATTERN.sub(replace, data), count


def main():
    parser = argparse.ArgumentParser(description="Moves the end year of the EMGU Corporation copyright lines.")
    parser.add_argument("year", nargs="?", default=str(datetime.date.today().year), help="the new end year (default: this year)")
    parser.add_argument("--dry-run", action="store_true", help="change nothing, only report")
    args = parser.parse_args()
    if not re.fullmatch(r"\d{4}", args.year) or int(args.year) <= int(FIRST_YEAR):
        parser.error("the year must be four digits, after " + FIRST_YEAR)

    root = subprocess.run(["git", "rev-parse", "--show-toplevel"], capture_output=True, text=True, check=True).stdout.strip()
    # Tracked files only: a submodule is one entry here (a folder, skipped below), not its files.
    names = subprocess.run(["git", "-C", root, "ls-files", "-z"], capture_output=True, check=True).stdout.decode("utf-8").split("\0")

    changed, lines, left = [], 0, []
    for name in filter(None, names):
        path = os.path.join(root, name)
        if not os.path.isfile(path) or os.path.islink(path):
            continue
        with open(path, "rb") as f:
            data = f.read()
        if b"\0" in data[:8000]:  # binary
            continue
        new, count = upgrade(data, args.year)
        if count:
            changed.append(name)
            lines += count
            if not args.dry_run:
                with open(path, "wb") as f:
                    f.write(new)
        # Year ranges that are not the new year and were not replaced (another wording, or a later year): to look at by hand.
        for number, line in enumerate(new.split(b"\n"), 1):
            for match in ANY_RANGE.finditer(line):
                if match.group(0) != (FIRST_YEAR + "-" + args.year).encode():
                    left.append("%s:%d: %s" % (name, number, line.strip().decode("utf-8", "replace")[:120]))

    verb = "would change" if args.dry_run else "changed"
    print("%s %d files (%d lines) to %s-%s" % (verb, len(changed), lines, FIRST_YEAR, args.year))
    if args.dry_run:
        for name in changed[:20]:
            print("  " + name)
        if len(changed) > 20:
            print("  ... and %d more" % (len(changed) - 20))
    if left:
        print("%d year ranges left as they are:" % len(left))
        for item in left:
            print("  " + item)
    return 0


if __name__ == "__main__":
    sys.exit(main())
