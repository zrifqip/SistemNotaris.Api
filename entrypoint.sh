#!/bin/bash

if [ ! -d "Migrations" ]; then
    dotnet ef migrations add InitialMigration --project ./SistemNotaris.Api.csproj
fi

dotnet ef database update
dotnet SistemNotaris.Api.dll
