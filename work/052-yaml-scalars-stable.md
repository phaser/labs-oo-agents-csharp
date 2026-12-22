---
pr: 52
pr_url: https://github.com/phaser/labs-oo-agents-csharp/pull/52
jira:
epic: M8
status: open
created: 2026-12-22
updated: 2026-12-22
tags: [config, security]
wiki_refs: []
---

# Keep the reading of config and secrets files unchanged with YamlDotNet 18.1.2

## Context

The Cato review of [#51](051-yamldotnet-18-1-2.md) found that YamlDotNet 18.1.2 changes model names and credentials. #51 was merged before the fixes.

## Progress

- [x] `LayeredConfig` decides these scalars itself.
- [x] `WriteSecretEnv` quotes values with underscores.
- [x] An invalid trusted alias reserves its name.
- [ ] Merge.

## Notes

- 18.1.2 reads an unquoted scalar with an underscore as a number, and an empty literal block as an empty string. `LayeredConfig` decides both itself. A comparison of the two versions over 20,000 scalars found no other change, except that a block scalar with content is now always text. That is right in YAML, so it stays.
