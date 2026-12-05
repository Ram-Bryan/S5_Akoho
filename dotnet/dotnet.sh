#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
SOLUTION="$ROOT_DIR/Akoho.Cinema.sln"
WEB_PROJECT="$ROOT_DIR/war/Akoho.Cinema.War.csproj"
PUBLISH_DIR="$ROOT_DIR/publish"
CONFIGURATION="${CONFIGURATION:-Release}"

build() {
    dotnet restore "$SOLUTION"
    dotnet build "$SOLUTION" --no-restore --configuration "$CONFIGURATION"
}

publish() {
    dotnet restore "$SOLUTION"
    dotnet publish "$WEB_PROJECT" --configuration "$CONFIGURATION" --output "$PUBLISH_DIR"
}

case "${1:-deploy}" in
    build|compile)
        build
        ;;
    publish)
        publish
        ;;
    deploy|run)
        publish
        export ASPNETCORE_URLS="${ASPNETCORE_URLS:-http://0.0.0.0:5180}"
        cd "$PUBLISH_DIR"
        exec dotnet "$PUBLISH_DIR/Akoho.Cinema.War.dll"
        ;;
    *)
        printf 'Usage: %s [build|compile|publish|deploy|run]\n' "${BASH_SOURCE[0]}" >&2
        exit 2
        ;;
esac
