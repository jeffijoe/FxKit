#!/usr/bin/env bash

# Runs the "FxKit: Full Cleanup" profile on every C# file, the same one Rider runs.
#
# Usage:
#   ./scripts/cleanup-code.sh           Cleans up the files in place.
#   ./scripts/cleanup-code.sh --check   Fails if the cleanup changes anything, like in CI.

set -e  # Exit on error
set -u  # Error on unset variable
set -o pipefail # Exit with first error code in piped commands

CHECK=false
if [ "${1:-}" = "--check" ]; then
  CHECK=true
fi

# Cleanup function used for a trap
function cleanup()
{
  cd ..
}

# Enter the `src` folder as that's where the dotnet tool is installed
cd src

# `cd` back to where we started on exit
trap cleanup EXIT

# Directory to use for caching
CACHE_DIR=${CACHE_DIR:-"/tmp/resharper-cache-fxkit"}
echo "ReSharper cache directory is $CACHE_DIR"

# Run ReSharper Code cleanup
START=$(date +%s)
dotnet tool run jb cleanupcode \
  --profile="FxKit: Full Cleanup" \
  --include='**.cs' \
  --caches-home="$CACHE_DIR" \
  FxKit.sln
END=$(date +%s)
echo "Cleanup took $((END - START)) seconds"

if [ "$CHECK" = false ]; then
  exit 0
fi

# `git diff` compares the files with what's staged, which in CI is the commit being tested.
# That means you can stage your changes and run the check locally too.
if git diff --quiet; then
  echo "Dale m8, everything is clean!"
else
  echo "These files need a cleanup. Run ./scripts/cleanup-code.sh and commit the result:"
  git diff
  exit 1
fi
