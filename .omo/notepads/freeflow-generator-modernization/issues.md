
## 2026-08-14 — T15 branch protection blocked
- GitHub branch protection API and Rulesets both return 403 for private repos on the free plan.
- Message: "Upgrade to GitHub Pro or make this repository public to enable this feature."
- Workaround options: (1) make repo public, (2) upgrade to GitHub Pro, (3) accept manual branch protection limitation.
- All other T15 hygiene files are in place: CODEOWNERS (placeholder @adamczykjac), Dependabot, issue/PR templates, README.

## 2026-08-14 — T15 branch protection resolved
- Made repo public to enable GitHub branch protection on free plan.
- Branch protection now active on `main`:
  - Required status checks: build-test, web-build
  - Required approving review count: 1
  - enforce_admins: false
- Repo URL: https://github.com/adamczykjac/freeflow-generator
