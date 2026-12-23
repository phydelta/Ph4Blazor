#!/bin/sh
# Validates the release tag (GITHUB_REF_NAME = vX.Y.Z[-pre]):
#  - it is an annotated tag (its message is the release notes),
#  - it matches <Version> in Directory.Build.props,
#  - the commit is on origin/main (or on a release/* branch).
set -eu

ETIQUETA="${GITHUB_REF_NAME:?GITHUB_REF_NAME is missing}"
VERSION="${ETIQUETA#v}"

echo "$VERSION" | grep -Eq '^[0-9]+\.[0-9]+\.[0-9]+(-[0-9A-Za-z.-]+)?$' \
  || { echo "The tag '$ETIQUETA' does not have the vX.Y.Z[-pre] format."; exit 1; }

[ "$(git cat-file -t "refs/tags/$ETIQUETA")" = "tag" ] \
  || { echo "'$ETIQUETA' is not an annotated tag (git tag -a)."; exit 1; }

[ -f Directory.Build.props ] || { echo "Directory.Build.props does not exist."; exit 1; }
VERSION_PROPS="$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' Directory.Build.props | head -n 1)"
[ "$VERSION_PROPS" = "$VERSION" ] \
  || { echo "The tag ($VERSION) does not match <Version> in Directory.Build.props ($VERSION_PROPS)."; exit 1; }

COMMIT="$(git rev-list -n 1 "$ETIQUETA")"
git fetch --quiet origin '+refs/heads/main:refs/remotes/origin/main' '+refs/heads/release/*:refs/remotes/origin/release/*' || true
if git branch -r --contains "$COMMIT" | grep -Eq 'origin/(main|release/)'; then
  echo "Tag $ETIQUETA is valid (commit $COMMIT)."
else
  echo "The commit $COMMIT of $ETIQUETA is not on main or release/*."; exit 1
fi
