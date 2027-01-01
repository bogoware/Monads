#!/usr/bin/env bash
# Uses the package, built in Release, as a project with the .NET 10 SDK and C# 14 does. Needs a .NET 10 SDK.
set -euo pipefail
cd "$(dirname "$0")"

package=$(ls -t ../../src/Monads/bin/Release/Bogoware.Monads.*.nupkg | head -1)
version=$(basename "$package" .nupkg)
version=${version#Bogoware.Monads.}
rm -rf obj bin
echo "Bogoware.Monads $version, .NET SDK $(dotnet --version)"

dotnet build -p:MonadsVersion="$version"
dotnet bin/Debug/net10.0/Net10Sdk.dll

# The forms of C# 15 that C# 14 misunderstands: the build has to fail, with one BMON004 for each
if output=$(dotnet build --no-restore -p:MonadsVersion="$version" -p:DefineConstants=CSHARP15_FORMS -p:TreatWarningsAsErrors=false 2>&1); then
  echo "The forms of C# 15 were compiled without an error"; exit 1
fi
found=$(grep -o 'Program.cs([0-9]*,[0-9]*): error BMON004' <<< "$output" | sort -u | wc -l | tr -d ' ')
[ "$found" = 3 ] || { echo "$output"; echo "BMON004 was reported $found times instead of 3"; exit 1; }
echo "BMON004 reports the three forms of C# 15"
