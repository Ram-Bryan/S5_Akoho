#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
DOTNET_SCRIPT="$ROOT_DIR/dotnet/dotnet.sh"

if [[ ! -f "$DOTNET_SCRIPT" ]]; then
    printf 'Deployment script not found: %s\n' "$DOTNET_SCRIPT" >&2
    exit 1
fi

export CINEMA_ORACLE_CONNECTION_STRING="${CINEMA_ORACLE_CONNECTION_STRING:-User Id=akoho;Password=Akoho123;Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=EE.oracle.docker)))}"

exec "$DOTNET_SCRIPT" "${1:-deploy}"
