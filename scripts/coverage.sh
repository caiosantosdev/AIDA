#!/usr/bin/env bash
# Mede a cobertura de testes do backend (.NET) e/ou do frontend (Vitest).
# Uso: scripts/coverage.sh [backend|frontend|all]   (padrão: all)
# Saída: coverage-report/backend e coverage-report/frontend (HTML + Summary.md).
set -euo pipefail

cd "$(dirname "$0")/.."
target="${1:-all}"
out="coverage-report"

backend() {
  echo "==> Backend: dotnet test com coverlet"
  dotnet tool restore
  rm -rf "$out/backend"
  dotnet test backend/CardGenerator.slnx \
    --settings backend/cov.runsettings \
    --results-directory "$out/backend/raw"
  dotnet reportgenerator \
    "-reports:$out/backend/raw/**/coverage.cobertura.xml" \
    "-targetdir:$out/backend" \
    "-reporttypes:Html;Cobertura"
  node scripts/backend-layers.mjs "$out/backend/Cobertura.xml" | tee "$out/backend/Summary.md"
  echo "Relatório: $out/backend/index.html | tabela por camada: $out/backend/Summary.md"
}

frontend() {
  echo "==> Frontend: vitest com v8"
  [ -d frontend/node_modules ] || (cd frontend && npm ci)
  (cd frontend && npm run test:coverage)
  rm -rf "$out/frontend"
  mkdir -p "$out"
  cp -R frontend/coverage "$out/frontend"
  node scripts/frontend-layers.mjs frontend/coverage/coverage-summary.json | tee "$out/frontend/Summary.md"
  echo "Relatório: $out/frontend/index.html | tabela por camada: $out/frontend/Summary.md"
}

case "$target" in
  backend)  backend ;;
  frontend) frontend ;;
  all)      backend; frontend ;;
  *) echo "Uso: $0 [backend|frontend|all]" >&2; exit 2 ;;
esac
