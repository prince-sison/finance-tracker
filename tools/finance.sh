#!/usr/bin/env bash
# Starts, stops, or resets the Finance Tracker database and API.
set -euo pipefail

TOOLS_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
ROOT_DIR="$(dirname "$TOOLS_DIR")"
COMPOSE_FILE="$TOOLS_DIR/Database/docker-compose.yml"
ENV_FILE="$TOOLS_DIR/Database/.env"
API_PROJECT="$ROOT_DIR/src/Finance.Api/Finance.Api.csproj"
RUN_DIR="$TOOLS_DIR/.run"
PID_FILE="$RUN_DIR/api.pid"
LOG_FILE="$RUN_DIR/api.log"
API_URL="http://localhost:5116"

show_help() {
  cat <<EOF
Finance Tracker dev tools

Usage:
  ./finance.sh <command> [target]

Commands:
  start    Start the database and/or API
  stop     Stop the API and/or database (database data is kept)
  reset    Stop the API and remove the database container and its data (does not restart)
  help     Show this help

Targets (default: all):
  all      Database and API
  db       PostgreSQL container only
  api      Finance.Api only ($API_URL)

Examples:
  ./finance.sh start
  ./finance.sh stop api
  ./finance.sh reset db
EOF
}

compose() {
  docker compose --env-file "$ENV_FILE" -f "$COMPOSE_FILE" "$@"
}

wait_database() {
  echo "Waiting for database to become healthy..."
  for _ in $(seq 1 30); do
    status="$(docker inspect --format '{{.State.Health.Status}}' finance-db 2>/dev/null || true)"
    if [[ "$status" == "healthy" ]]; then
      echo "Database is ready."
      return
    fi
    sleep 2
  done
  echo "Database did not become healthy in time." >&2
  exit 1
}

start_database() {
  if [[ ! -f "$ENV_FILE" ]]; then
    echo "Missing $ENV_FILE. Create it from .env.example." >&2
    exit 1
  fi
  compose up -d
  wait_database
}

stop_database() {
  compose down
}

reset_database() {
  compose down -v
}

api_pid() {
  [[ -f "$PID_FILE" ]] || return 1
  local pid
  pid="$(cat "$PID_FILE")"
  if kill -0 "$pid" 2>/dev/null; then
    echo "$pid"
    return 0
  fi
  rm -f "$PID_FILE"
  return 1
}

# `dotnet run` spawns the app as a child process, so the whole tree must be stopped.
kill_tree() {
  local pid="$1" child
  for child in $(pgrep -P "$pid" || true); do
    kill_tree "$child"
  done
  kill "$pid" 2>/dev/null || true
}

start_api() {
  if api_pid >/dev/null; then
    echo "API is already running."
    return
  fi
  mkdir -p "$RUN_DIR"
  nohup dotnet run --project "$API_PROJECT" --launch-profile http >"$LOG_FILE" 2>&1 &
  echo $! >"$PID_FILE"
  echo "API starting on $API_URL (PID $!). Logs: $LOG_FILE"
}

stop_api() {
  local pid
  if ! pid="$(api_pid)"; then
    echo "API is not running."
    return
  fi
  kill_tree "$pid"
  rm -f "$PID_FILE"
  echo "API stopped."
}

action="${1:-help}"
target="${2:-all}"

case "$target" in
  all | db | api) ;;
  *) echo "Unknown target '$target'." >&2; show_help; exit 1 ;;
esac

include_db=false
include_api=false
[[ "$target" == "all" || "$target" == "db" ]] && include_db=true
[[ "$target" == "all" || "$target" == "api" ]] && include_api=true

case "$action" in
  help | -h | --help) show_help ;;
  start)
    if ${include_db}; then start_database; fi
    if ${include_api}; then start_api; fi
    ;;
  stop)
    if ${include_api}; then stop_api; fi
    if ${include_db}; then stop_database; fi
    ;;
  reset)
    if ${include_api}; then stop_api; fi
    if ${include_db}; then reset_database; fi
    ;;
  *) echo "Unknown command '$action'." >&2; show_help; exit 1 ;;
esac
