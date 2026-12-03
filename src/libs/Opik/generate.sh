#!/usr/bin/env bash
set -euo pipefail

install_autosdk_cli() {
  dotnet tool update --global autosdk.cli --prerelease >/dev/null 2>&1 || \
    dotnet tool install --global autosdk.cli --prerelease
}

fetch_spec() {
  curl "$@" \
    --fail --silent --show-error --location \
    --retry 5 --retry-delay 10 --retry-all-errors \
    --connect-timeout 30 --max-time 300
}

# OpenAPI spec: https://raw.githubusercontent.com/comet-ml/opik/main/sdks/code_generation/fern/openapi/openapi.yaml
install_autosdk_cli
rm -rf Generated
fetch_spec --fail --silent --show-error -L -o openapi.yaml https://raw.githubusercontent.com/comet-ml/opik/main/sdks/code_generation/fern/openapi/openapi.yaml

# Opik's upload endpoints (dataset items from CSV/JSON, guardrail model training files) read `file` as
# an uploaded stream, which the backend's Swagger annotations render as a bare `type: object`. A
# multipart object part is JSON by the OpenAPI rules, so without this the SDK would JSON-encode the
# file instead of uploading it. Matching on the part rather than listing paths covers new upload
# endpoints too; the operation is selected first so that no path is created where none exists.
yq -i 'with(.paths[][] | select(tag == "!!map" and .requestBody.content."multipart/form-data".schema.properties.file.type == "object") | .requestBody.content."multipart/form-data".schema.properties.file; .type = "string" | .format = "binary")' openapi.yaml
# yq exits 0 when its expression fails to parse, so verify the effect rather than the exit code.
if [ "$(yq '[.paths[][] | select(tag == "!!map" and .requestBody.content."multipart/form-data".schema.properties.file.type == "object")] | length' openapi.yaml)" != "0" ]; then
  echo "error: a multipart file part is still declared as type: object" >&2
  exit 1
fi

# Auth: --security-scheme injects bearer auth (spec has no securitySchemes declaration).
autosdk generate openapi.yaml \
  --namespace Opik \
  --clientClassName OpikClient \
  --targetFramework net10.0 \
  --output Generated \
  --exclude-deprecated-operations \
  --security-scheme Http:Header:Bearer \
  --auth-env-var OPIK_API_KEY
