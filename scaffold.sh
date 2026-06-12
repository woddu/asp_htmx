#!/bin/bash
# Usage: ./scaffold-area.sh ModelName
# Example: ./scaffold-area.sh Product

MODEL=$1

if [ -z "$MODEL" ]; then
  echo "Usage: $0 ModelName"
  exit 1
fi

AREA=$MODEL
CONTROLLER="${MODEL}sController"

echo "Scaffolding $CONTROLLER in Area $AREA..."

# Ensure area folder structure exists
mkdir -p Areas/$AREA/Controllers
mkdir -p Areas/$AREA/Views/$MODEL

dotnet aspnet-codegenerator controller \
    -name $CONTROLLER \
    -m $MODEL \
    -dc ApplicationDbContext \
    --relativeFolderPath Areas/$AREA/Controllers \
    --useDefaultLayout \
    --referenceScriptLibraries
