#!/usr/bin/env bash
set -e

export JAVA_HOME="${JAVA_HOME:-/usr/lib/jvm/java-8-openjdk-amd64}"
export PATH="$JAVA_HOME/bin:$PATH"

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$ROOT_DIR"

ant -f build.xml compile buildEjbJar

EJB_JAR="$ROOT_DIR/build-file/ear/arbiochem-ejb.jar"
LIBS="$ROOT_DIR/build-file/lib/*"

echo "Exécution de main.Main2"
"$JAVA_HOME/bin/java" -cp "$EJB_JAR:$LIBS" main.Main2
