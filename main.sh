#!/usr/bin/env bash
set -e

export JAVA_HOME="${JAVA_HOME:-/usr/lib/jvm/java-8-openjdk-amd64}"
export PATH="$JAVA_HOME/bin:$PATH"

if [ ! -x "$JAVA_HOME/bin/java" ] || [ ! -x "$JAVA_HOME/bin/javac" ]; then
    echo "ERROR: JDK 8 introuvable dans $JAVA_HOME" >&2
    exit 1
fi

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$ROOT_DIR"

# Compile uniquement l'EJB et les tests du package main
ant -f build.xml compile buildEjbJar

EJB_JAR="$ROOT_DIR/build-file/ear/arbiochem-ejb.jar"
LIBS="$ROOT_DIR/build-file/lib/*"

if [ ! -f "$EJB_JAR" ]; then
    echo "ERROR: JAR EJB introuvable: $EJB_JAR" >&2
    exit 1
fi

echo "Exécution de main.Main"
"$JAVA_HOME/bin/java" -cp "$EJB_JAR:$LIBS" main.Main
