#!/bin/sh
# Configures the GitHub repository settings that docs/workflow.md relies on. Idempotent: it can be re-run.
#   - Merge style: squash only, branch deleted after merge, squash commit = PR title and description.
#   - main protected: changes only through pull requests (no approvals required), required check "build-and-test"
#     (job of .github/workflows/ci.yml), linear history, no force-push or deletion, also for administrators.
#   - Environment "nuget.org" (used by .github/workflows/release.yml for Trusted Publishing) limited to v* tags.
#   - Private vulnerability reporting enabled (SECURITY.md).
#   - If NUGET_USER is set, the repository variable NUGET_USER (nuget.org profile that owns the Trusted Publishing
#     policy).
# Requires the GitHub CLI authenticated with admin rights on the repository.
# Usage: [REPO=owner/name] [NUGET_USER=profile] sh scripts/proteger-main.sh [--remove]
#   --remove deletes the protection of main (emergencies only) and changes nothing else.
set -eu
REPO="${REPO:-phydelta/Ph4Blazor}"
BRANCH="${BRANCH:-main}"
CHECK="${CHECK:-build-and-test}"

if [ "${1:-}" = "--remove" ]; then
  gh api -X DELETE "repos/$REPO/branches/$BRANCH/protection" >/dev/null
  echo "Protection of $BRANCH removed."
  exit 0
fi

gh api -X PATCH "repos/$REPO" --silent --input - <<JSON
{"allow_squash_merge": true, "allow_merge_commit": false, "allow_rebase_merge": false,
 "delete_branch_on_merge": true, "squash_merge_commit_title": "PR_TITLE", "squash_merge_commit_message": "PR_BODY"}
JSON
echo "Repository: squash only, branch deleted after merge."

gh api -X PUT "repos/$REPO/branches/$BRANCH/protection" --silent --input - <<JSON
{"required_status_checks": {"strict": false, "contexts": ["$CHECK"]},
 "enforce_admins": true,
 "required_pull_request_reviews": {"required_approving_review_count": 0, "dismiss_stale_reviews": true},
 "restrictions": null,
 "required_linear_history": true,
 "allow_force_pushes": false,
 "allow_deletions": false}
JSON
echo "Protection of $BRANCH: pull requests only, required check \"$CHECK\"."

gh api -X PUT "repos/$REPO/environments/nuget.org" --silent --input - <<JSON
{"deployment_branch_policy": {"protected_branches": false, "custom_branch_policies": true}}
JSON
if ! gh api "repos/$REPO/environments/nuget.org/deployment-branch-policies" --jq '.branch_policies[].name' | grep -qx 'v\*'; then
  gh api -X POST "repos/$REPO/environments/nuget.org/deployment-branch-policies" --silent -f name='v*' -f type=tag
fi
echo "Environment nuget.org: only v* tags."

gh api -X PUT "repos/$REPO/private-vulnerability-reporting" --silent
echo "Private vulnerability reporting enabled."

if [ -n "${NUGET_USER:-}" ]; then
  gh variable set NUGET_USER --repo "$REPO" --body "$NUGET_USER"
  echo "Variable NUGET_USER set."
fi
