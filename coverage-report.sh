#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "$0")"

dotnet test tests/DMS.DocumentGeneration.Tests \
  --no-build \
  /p:CollectCoverage=true \
  /p:CoverletOutputFormat=cobertura \
  /p:Threshold=60 \
  /p:ThresholdType=line

echo "Coverage report generated at tests/DMS.DocumentGeneration.Tests/coverage.cobertura.xml"
