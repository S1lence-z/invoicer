#!/usr/bin/env bash
# Reads <Version> from Directory.Build.props and compares it with the v* tags on origin.
#   released=true   v<version> is already tagged
#   released=false  the version is new and higher than every tag
# Anything else (malformed, lower than the newest tag, tags unreadable) is an error.
set -euo pipefail

cd "$(dirname "${BASH_SOURCE[0]}")/../.."

fail() { echo "::error::$1"; exit 1; }

version=$(dotnet msbuild invoicer/Directory.Build.props -getProperty:Version)
[[ "$version" =~ ^[0-9]+\.[0-9]+\.[0-9]+(-[0-9A-Za-z.-]+)?$ ]] ||
  fail "Version '$version' in Directory.Build.props is not in the form 1.2.0 or 1.2.0-beta.1"

refs=$(git ls-remote --tags --refs origin 'v*') || fail "Could not read the tags on origin"
tags=$(sed 's|.*refs/tags/v||' <<< "$refs")

if grep -qxF -- "$version" <<< "$tags"; then
  released=true
else
  released=false
  # sort -V puts "~" before the end of the string, so 1.2.0-beta.1 sorts below 1.2.0
  newest=$(printf '%s\n' "$tags" "$version" | sed 's/-/~/' | LC_ALL=C sort -V | tail -n 1 | sed 's/~/-/')
  [[ "$newest" == "$version" ]] || fail "Version $version is lower than the released $newest"
fi

echo "version=$version released=$released"
if [[ -n "${GITHUB_OUTPUT:-}" ]]; then
  printf 'version=%s\nreleased=%s\n' "$version" "$released" >> "$GITHUB_OUTPUT"
fi
