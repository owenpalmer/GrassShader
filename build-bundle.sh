#!/usr/bin/env bash
# Compile unity/Assets/GrassShader/*.shader into bundle/grassshader with Unity 2021.3.16f1 (the game's version).
# The plugin embeds bundle/grassshader, so after this: `sod reload GrassShader` (or sod restart).
#
# Unity 2021.3 takes its licence from Unity Hub (tools/unityhub, signed in, running) only in a windowed editor, so
# the first run opens one on this project as a build server (unity/Assets/Editor/BuildBundle.cs: BuildServer) and
# leaves it open, minimise it; later runs just ask it to build (a few seconds).
#   build-bundle.sh          build (starting the editor if needed)
#   build-bundle.sh --stop   close the build server editor
set -euo pipefail
HERE=$(cd "$(dirname "$0")" && pwd)
PROJECT=$HERE/unity
UNITY=/mnt/shared/SoDOff/tools/unity/2021.3.16f1/Editor/Unity
HUB=/mnt/shared/SoDOff/tools/unityhub/usr/lib/unityhub/unityhub
server() { pgrep -f -- "-projectPath $PROJECT( |$)" | head -1; }

if [ "${1:-}" = --stop ]; then
  pid=$(server || true)
  if [ -z "$pid" ]; then echo "build-bundle: no editor running"; exit 0; fi
  kill "$pid"
  for _ in $(seq 20); do kill -0 "$pid" 2>/dev/null || break; sleep 0.5; done
  # an open editor window tends to ignore the request; the build server has nothing to save
  if kill -0 "$pid" 2>/dev/null; then kill -KILL "$pid"; sleep 1; fi
  if kill -0 "$pid" 2>/dev/null; then echo "build-bundle: the editor ($pid) is still running" >&2; exit 1; fi
  echo "build-bundle: editor closed"
  exit 0
fi

mkdir -p "$PROJECT/build" "$PROJECT/Logs" "$HERE/bundle"
if [ -z "$(server)" ]; then
  if ! pgrep -x unityhub >/dev/null; then
    echo "build-bundle: starting Unity Hub (the editor's licence comes from it)"
    (cd "$(dirname "$HUB")" && setsid ./unityhub >/dev/null 2>&1 &)
    sleep 5
  fi
  echo "build-bundle: opening the build server editor (first time: a few minutes)"
  setsid "$UNITY" -useHub -hubIPC -cloudEnvironment production -projectPath "$PROJECT" -buildTarget Win \
    -logFile "$PROJECT/Logs/editor.log" >/dev/null 2>&1 < /dev/null &
fi

id=$(date +%s%N)
rm -f "$PROJECT/build/result"
echo "$id" > "$PROJECT/build/request"
start=$(date +%s)
until [ -f "$PROJECT/build/result" ] && [ "$(head -1 "$PROJECT/build/result")" = "$id" ]; do
  if [ -z "$(server)" ]; then
    echo "build-bundle: the editor quit; see $PROJECT/Logs/editor.log" >&2
    grep -E "error|Error|Licens" "$PROJECT/Logs/editor.log" | tail -15 >&2
    exit 1
  fi
  if [ $(( $(date +%s) - start )) -gt 900 ]; then echo "build-bundle: no answer after 15 min" >&2; exit 1; fi
  sleep 0.5
done
report=$(tail -n +2 "$PROJECT/build/result")
echo "$report"
case "$report" in OK*) ;; *) exit 1 ;; esac
cp "$PROJECT/build/grassshader" "$HERE/bundle/grassshader"
echo "build-bundle: bundle/grassshader ($(stat -c %s "$HERE/bundle/grassshader") bytes) in $(( $(date +%s) - start ))s"
