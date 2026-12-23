#!/bin/sh
# Configures the GitHub repository settings that docs/workflow.md relies on. Idempotent: it can be re-run.
#   - Merge style: squash only, branch deleted after merge, squash commit = PR title and description.
#   - main protected: changes only through pull requests (no approvals required), up to date with main, conversations
#     resolved, required checks (jobs of .github/workflows/ci.yml and codeql.yml), linear history, no force-push or
#     deletion, also for administrators.
#   - Release tags (v*) protected: once pushed, they cannot be moved or deleted.
#   - Environment "nuget.org" (used by .github/workflows/release.yml for Trusted Publishing) limited to v* tags and
#     with a required reviewer (REVIEWER): nothing is published without an explicit approval.
#   - Private vulnerability reporting (SECURITY.md), secret scanning with push protection, Dependabot alerts and
#     security updates.
#   - Labels used by .github/dependabot.yml.
#   - If NUGET_USER is set, the repository variable NUGET_USER (nuget.org profile that owns the Trusted Publishing
#     policy).
# Requires the GitHub CLI authenticated with admin rights on the repository.
# Usage: [REPO=owner/name] [NUGET_USER=profile] sh scripts/proteger-main.sh [--remove]
#   --remove deletes the protection of main (emergencies only) and changes nothing else.
set -eu
REPO="${REPO:-phydelta/Ph4Blazor}"
BRANCH="${BRANCH:-main}"
REVIEWER="${REVIEWER:-phydelta}"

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
{"required_status_checks": {"strict": true, "contexts": [
   "build-and-test", "Analyze (C#)", "Analyze (JavaScript)", "Analyze (GitHub Actions)"]},
 "enforce_admins": true,
 "required_pull_request_reviews": {"required_approving_review_count": 0, "dismiss_stale_reviews": true},
 "restrictions": null,
 "required_linear_history": true,
 "required_conversation_resolution": true,
 "allow_force_pushes": false,
 "allow_deletions": false}
JSON
echo "Protection of $BRANCH: pull requests only, CI and CodeQL checks required."

if ! gh api "repos/$REPO/rulesets" --jq '.[].name' | grep -qx 'Protect release tags'; then
  gh api -X POST "repos/$REPO/rulesets" --silent --input - <<JSON
{"name": "Protect release tags", "target": "tag", "enforcement": "active",
 "conditions": {"ref_name": {"include": ["refs/tags/v*"], "exclude": []}},
 "rules": [{"type": "deletion"}, {"type": "non_fast_forward"}, {"type": "update"}]}
JSON
fi
echo "Release tags (v*): they cannot be moved or deleted."

REVIEWER_ID="$(gh api "users/$REVIEWER" --jq .id)"
gh api -X PUT "repos/$REPO/environments/nuget.org" --silent --input - <<JSON
{"reviewers": [{"type": "User", "id": $REVIEWER_ID}], "prevent_self_review": false,
 "deployment_branch_policy": {"protected_branches": false, "custom_branch_policies": true}}
JSON
if ! gh api "repos/$REPO/environments/nuget.org/deployment-branch-policies" --jq '.branch_policies[].name' | grep -qx 'v\*'; then
  gh api -X POST "repos/$REPO/environments/nuget.org/deployment-branch-policies" --silent -f name='v*' -f type=tag
fi
echo "Environment nuget.org: only v* tags, approval by $REVIEWER."

gh api -X PUT "repos/$REPO/private-vulnerability-reporting" --silent
gh api -X PATCH "repos/$REPO" --silent --input - <<JSON
{"security_and_analysis": {"secret_scanning": {"status": "enabled"},
                           "secret_scanning_push_protection": {"status": "enabled"}}}
JSON
gh api -X PUT "repos/$REPO/vulnerability-alerts" --silent
gh api -X PUT "repos/$REPO/automated-security-fixes" --silent
echo "Private vulnerability reporting, secret scanning, Dependabot alerts and security updates enabled."

gh label create dependencies --repo "$REPO" --color 0366d6 --description "Dependency updates" --force
gh label create ci --repo "$REPO" --color ededed --description "CI and GitHub Actions" --force

if [ -n "${NUGET_USER:-}" ]; then
  gh variable set NUGET_USER --repo "$REPO" --body "$NUGET_USER"
  echo "Variable NUGET_USER set."
fi
