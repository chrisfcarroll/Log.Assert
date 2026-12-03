#! /bin/sh
dotnet pack Log.Assert/Log.Assert.csproj
dotnet pack Log.Assert/Serilog.Assert.csproj
open 'https://www.nuget.org/packages/manage/upload'
