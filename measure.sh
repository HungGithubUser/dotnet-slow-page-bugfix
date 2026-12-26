#!/bin/sh
dotnet test tests/Brightpane.Tests -c Release --no-build --filter "Category=Measure" --logger "console;verbosity=quiet"
cat /tmp/measure.txt
