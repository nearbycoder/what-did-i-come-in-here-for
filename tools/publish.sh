#!/bin/bash
# tools/publish.sh: assemble the site and push it to the gh-pages branch (one commit, no history: the web build is 40 MB)
R=$(cd "$(dirname "$0")/.." && pwd); cd "$R" || exit 1; python3 tools/site.py || exit 1; W=$(mktemp -d); cp -R dist/site/. "$W/"
N=$(git config user.name); E=$(git config user.email); O=$(git remote get-url origin); cd "$W" || exit 1
git init -q -b gh-pages; git config user.name "$N"; git config user.email "$E"; git add -A; git commit -qm "Publish the site"; git push -f "$O" gh-pages
