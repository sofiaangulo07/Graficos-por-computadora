#!/bin/bash

cd "$(dirname "$0")"

cd ApiDesierto

dotnet run &
PID=$!

trap 'kill "$PID" 2>/dev/null' EXIT

echo "Iniciando servidor..."

for i in {1..60}
do
    if curl -fs http://localhost:5000/api/health > /dev/null
    then
        break
    fi

    sleep 1
done

if ! curl -fs http://localhost:5000/api/health > /dev/null
then
    echo "No se pudo iniciar la API"
    exit 1
fi

cd ../Desierto

export API_URL="http://localhost:5000"

dotnet run
