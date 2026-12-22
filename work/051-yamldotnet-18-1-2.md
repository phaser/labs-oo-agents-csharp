---
pr: 51
pr_url: https://github.com/phaser/labs-oo-agents-csharp/pull/51
jira:
epic: M8
status: open
created: 2026-12-22
updated: 2026-12-22
tags: [packaging, security]
wiki_refs: []
---

# Update YamlDotNet to 18.1.2

## Context

YamlDotNet 18.1.0 has the high-severity advisory GHSA-r5w3-c3gf-w53h (stack exhaustion in recursive node hashing). 18.1.2 is the first fixed version. Nooa brings the package to its consumers, and a consumer that treats warnings as errors fails with NU1903.

## Progress

- [x] Pin 18.1.2 in `Directory.Packages.props`.
- [x] Run the check set.
- [x] Keep the reading of config and secrets files as it was with 18.1.0 (Cato review, round 1).
- [ ] Merge.
- [ ] Publish a Nooa version with the fix.

## Notes

- 18.1.2 reads an unquoted scalar with an underscore as a number, and an empty block scalar as an empty string. `LayeredConfig` decides both itself. A comparison of the two versions over 20,000 scalars found no other change, except that a block scalar with content is now always text. That is right in YAML, so it stays.
- License: MIT. Released on 2026-12-20, so it was 2 days old. The owner accepted the exception to the 14-day rule for this fix.
- Consumers get the fix only with a new Nooa package. Until then they pin YamlDotNet 18.1.2 themselves, as Cato does.
