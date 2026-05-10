#!/usr/bin/env bash
# ─────────────────────────────────────────────────────────
#  OrcaFlow — Migration Helper Script
#  Usage: ./run_migrations.sh [add|update|revert]
# ─────────────────────────────────────────────────────────

set -e
ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
INFRA="$ROOT_DIR/src/OrcaFlow.Infrastructure"
WEB="$ROOT_DIR/src/OrcaFlow.Web"

check_dotnet_ef() {
  if ! command -v dotnet-ef &>/dev/null && ! dotnet ef &>/dev/null 2>&1; then
    echo "⚠️  dotnet-ef not found. Installing..."
    dotnet tool install --global dotnet-ef
  fi
}

case "$1" in
  add)
    NAME=${2:-"Migration_$(date +%Y%m%d_%H%M%S)"}
    check_dotnet_ef
    echo "📦 Adding migration: $NAME"
    dotnet ef migrations add "$NAME" \
      --project "$INFRA" \
      --startup-project "$WEB" \
      --output-dir Data/Migrations
    echo "✅ Migration added: $NAME"
    ;;
  update)
    check_dotnet_ef
    echo "🔄 Applying migrations..."
    dotnet ef database update \
      --project "$INFRA" \
      --startup-project "$WEB"
    echo "✅ Database updated!"
    ;;
  revert)
    TARGET=${2:-"0"}
    check_dotnet_ef
    echo "⏪ Reverting to: $TARGET"
    dotnet ef database update "$TARGET" \
      --project "$INFRA" \
      --startup-project "$WEB"
    echo "✅ Reverted to: $TARGET"
    ;;
  *)
    echo "Usage: $0 {add [name] | update | revert [target]}"
    echo ""
    echo "  add [name]     - Creates a new migration"
    echo "  update         - Applies all pending migrations"
    echo "  revert [name]  - Reverts to a specific migration (or 0 for all)"
    exit 1
    ;;
esac
