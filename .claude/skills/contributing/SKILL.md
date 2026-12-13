---
name: contributing
description: How to branch, commit, open PRs and cut releases for Battery Buzz. Use before committing, opening a pull request, tagging a release, or publishing to GitHub.
---

# Contributing workflow

Repository: `rzepeckim/battery-buzz` (GitHub). Default branch: `main`.

## Setup

```sh
dotnet tool install --global LogiPluginTool
mkdir -p docs/logi-sdk && cd docs/logi-sdk
curl -LO https://logitech.github.io/actions-sdk-docs/llms.txt
curl -LO https://logitech.github.io/actions-sdk-docs/llms-full.txt
```

`docs/logi-sdk/` is Logitech content and stays gitignored. Never commit it.

## Commits

- Small and focused: one logical change per commit, builds and tests green at each commit.
- Subject in imperative mood, under 72 characters, no trailing period.
  Optional scope prefix: `core:`, `plugin:`, `docs:`, `ci:`, `build:`, `test:`.
  Examples: `core: add ioreg plist parser`, `ci: pack and verify on tags`.
- Body only when the why is not obvious. Wrap at 72.
- English only. No generated-by or co-author trailers.

## Branches and pull requests

1. Branch from an up-to-date `main`: `git switch -c <type>/<short-name>`
   (`feat/`, `fix/`, `docs/`, `ci/`, `chore/`).
2. Push small commits. Run before every push:
   `dotnet test && dotnet build src/BatteryBuzzPlugin -c Release`
3. Open the PR: `gh pr create --fill --base main` (edit title to follow the commit style).
   Description: what changed, why, how it was verified, anything not verified
   (for example "not tested with real hardware").
4. Merge with squash when the history is noisy, rebase when commits are already clean:
   `gh pr merge --squash --delete-branch`.
5. Never force-push `main`. Never rewrite history that others have pulled.

## Changelog

Keep `CHANGELOG.md` in "Keep a Changelog" format. Add user-visible changes under
`## [Unreleased]` in the PR that introduces them.

## Releases

Versions follow semver. The plugin version lives in
`src/BatteryBuzzPlugin/package/metadata/LoupedeckPackage.yaml` (`version:`; major.minor).

1. Move `[Unreleased]` entries in `CHANGELOG.md` under `## [X.Y.Z] - YYYY-MM-DD`.
2. Update `version:` in `LoupedeckPackage.yaml`.
3. Commit: `chore: release vX.Y.Z`, merge via PR.
4. On updated `main`: `git tag -a vX.Y.Z -m "vX.Y.Z" && git push origin vX.Y.Z`.
5. The `build.yml` workflow runs tests, builds Release, packs and verifies the `.lplug4`,
   then attaches it to the GitHub Release created for the tag.
6. Check the release page, then upload the same `.lplug4` to Logi Marketplace
   (marketplace.logi.com/contribute) by hand.

## Local verification before a release

```sh
dotnet test
dotnet build src/BatteryBuzzPlugin -c Release
logiplugintool pack ./bin/Release/ ./BatteryBuzz.lplug4
logiplugintool verify ./BatteryBuzz.lplug4
```

## Marketplace constraints to remember

- License must be MIT or Apache 2.0.
- Documented API only. No HID++ and no way around the device.
- Plugin name must not contain "Logi" or "Logitech", and should avoid "MX".
- Privacy policy and EULA URLs must resolve (GitHub Pages from `docs/`).
