# Blitz release and showcase distribution

## Context

The tested players and the updated animation previews came from different revisions. Five videos exceeded the team's 50 MB Git file limit.

## Decision

On December 20, 2026 the team published [v1.0.0-blitz](https://github.com/gabrielromerod/divine-eclipse/releases/tag/v1.0.0-blitz) at `e9b781b4` with the Android APK, macOS and WebGL ZIPs, and `SHA256SUMS`. The showcase merged into `main` at `1caa5810`. The [five large videos](../../.gitattributes) use Git LFS.

## Consequences

Use the tagged players for the [verified demo](../handoff-presentation.md). Use [the showcase on main](../../presentation/README.md) for the film, slides and motion previews. Release downloads require repository access while the repository is private. Publishing the release did not deploy a website or a multiplayer service.

## Source

The owner approved the branch push, Git LFS migration and release publication on December 20. All four downloaded attachments matched the local SHA-256 values. A fresh clone restored all five videos with matching hashes.
