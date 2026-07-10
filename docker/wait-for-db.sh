#!/bin/bash
set -e

# Newer mssql images ship sqlcmd under mssql-tools18, older ones under mssql-tools.
if command -v sqlcmd > /dev/null 2>&1; then
  SQLCMD="sqlcmd"
elif [ -x "/opt/mssql-tools18/bin/sqlcmd" ]; then
  SQLCMD="/opt/mssql-tools18/bin/sqlcmd"
else
  SQLCMD="/opt/mssql-tools/bin/sqlcmd"
fi

echo "Waiting for SQL Server at db:1433..."
for i in $(seq 1 60); do
  if "$SQLCMD" -S db -U sa -P "$SA_PASSWORD" -C -Q "SELECT 1" -b > /dev/null 2>&1; then
    echo "SQL Server is up. Applying schema..."
    "$SQLCMD" -S db -U sa -P "$SA_PASSWORD" -C -i /schema.sql
    echo "Schema applied."
    exit 0
  fi
  echo "  not ready yet ($i/60)..."
  sleep 3
done

echo "SQL Server did not become ready in time." >&2
exit 1
