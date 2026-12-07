#!/usr/bin/env bash
# Runs the Core tests without Unity. Needs the .NET 8 SDK.
# Extra arguments go to dotnet test, e.g. ./run-tests.sh --filter GameConfigTests
set -euo pipefail
cd "$(dirname "$0")"
dotnet test DotNet/Herdsman.Core.Tests.csproj --nologo "$@"
