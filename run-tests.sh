#!/bin/sh
dotnet test tests/Brightpane.Tests -c Release --no-build --filter "Category!=Measure" --logger "console;verbosity=normal"
