---
pr:
pr_url:
jira:
epic: M8
status: open
created: 2026-12-22
updated: 2026-12-22
tags: [ci, release]
wiki_refs: []
---

# Install a pinned ripgrep on the macOS runner

## Context

The macOS job of `main` times out after 20 minutes in `Install ripgrep`, so no test runs there. Homebrew has no Intel bottles any more and builds ripgrep from source. A release needs a green `main`.

## Progress

- [x] Download ripgrep 15.2.0 from its GitHub release and check its SHA-256.
- [ ] Run the macOS job on this branch, then restore the push trigger.
- [ ] Merge.

## Notes

- ripgrep 15.2.0: MIT or Unlicense, released on 2026-07-15.
