<!--
SPDX-FileCopyrightText: 2024-2026 Todosaurus contributors <https://github.com/ForNeVeR/Todosaurus>

SPDX-License-Identifier: MIT
-->

Changelog
=========

## [Unreleased]
### Fixed
- [#327: CLI stops with `NullReferenceException` if `CI` is set and `GITHUB_WORKSPACE` is not](https://github.com/ForNeVeR/Todosaurus/issues/327).

## [1.14.0] - 2026-11-26
### Changed
- **(Requirement update!)** IntelliJ plugin: the minimal supported IDE version is now 2026.3.
- IntelliJ plugin: GitLab accounts configured in the IDE's GitLab plugin are no longer offered for issue creation, since IntelliJ 2026.3 removed public access to them. Use a GitLab server configured in **Task Management** instead. Upvote [IJPL-263023](https://youtrack.jetbrains.com/issue/IJPL-263023/Restore-access-to-GitLab-accounts-from-IntelliJ-plugins) for this feature to be restored back.
- GitHub action: updated to .NET 11.
- CLI: update the dependencies.

## [1.13.0] - 2026-09-12
### Fixed
- [#330: GitHub Action fails when the consumer repository has its own `global.json` pinning a different .NET SDK version](https://github.com/ForNeVeR/Todosaurus/issues/330).

### Changed
- Update the dependencies.

## [1.12.0] - 2026-08-21
### Changed
- **(Requirement update!)** IntelliJ plugin: update the compatible IntelliJ version range to \[2026.2; 2026.3\].
- **(Requirement update!)** IntelliJ plugin: Starting from IntelliJ 2026.2, the **Task Management** plugin is not bundled with the IDE anymore. Todosaurus now declares it as a required dependency, so it will be installed automatically together with Todosaurus.
- CLI, IntelliJ plugin: update the dependencies.

### Added
- A **new component**: skill for the AI agents to work with the Todosaurus CLI.

### Fixed
- [#312: CLI tool should ignore submodules](https://github.com/ForNeVeR/Todosaurus/issues/312). Thanks to @nanookclaw!
- [#305](https://github.com/ForNeVeR/Todosaurus/issues/305): Read access is not allowed during `ToDoItem.setDescription`.
- [#261: Issue title regex should not be greedy](https://github.com/ForNeVeR/Todosaurus/issues/261). Thanks to @evanofficial!

## [1.11.0] - 2026-03-15
### Changed
- **(Requirement update!)** Update the compatible IntelliJ version range to \[current 2026.1 EAP; 2026.2\].
- Update the dependencies in CLI.
- Action: we no longer build the action by default, and rely on a prebuilt version instead. This should fix the issues happening because of an attempt to build the tool in the action environments of the users.

## [1.10.1] - 2026-03-08
### Fixed
- Fix the CLI publication pipeline.

## [1.10.0] - 2026-03-08
### Added
- **New component:** Todosaurus now provides a CLI in form of a .NET global tool.

   The CLI includes the following features:
   - verify that there are no not-connected TODOs,
   - verify that the connected TODOs are existent and open.
- **New component:** Todosaurus now also provides a GitHub action to run the CLI.

## [1.9.0] - 2026-02-10
### Changed
- **(Requirement update!)** Update the compatible IntelliJ version range to \[2025.3; 2026.1\].

## [1.8.0] - 2025-10-27
### Added
- [#210](https://github.com/ForNeVeR/Todosaurus/issues/210): add a preview of issue content. Thanks to @y0ung3r!

### Fixed
- [#238: Indicator of chosen tracker displays the repository owner's name instead of the credentials](https://github.com/ForNeVeR/Todosaurus/issues/238). Thanks to @y0ung3r!

## [1.7.1] - 2025-09-11
### Fixed
- [#235: Internal API use](https://github.com/ForNeVeR/Todosaurus/issues/235).

## [1.7.0] - 2025-09-11
### Added
- [#62](https://github.com/ForNeVeR/Todosaurus/issues/62): add labels for the issues created by Todosaurus. Thanks to @y0ung3r!
- [#16: Create Issue dialog: add word wrap](https://github.com/ForNeVeR/Todosaurus/issues/16). Thanks to @y0ung3r!

### Fixed
- [#175: Wizard: waste of resources that occurs when switching steps](https://github.com/ForNeVeR/Todosaurus/issues/175). Thanks to @y0ung3r!

## [1.6.0] - 2025-08-07
### Changed
- **(Requirement update!)** Update the compatible IntelliJ version range to \[2025.2; 2025.3\].

## [1.5.0] - 2025-04-30
### Changed
- **(Requirement update!)** Update the compatible IntelliJ version range to \[2025.1; 2025.2\].

### Added
- [#173](https://github.com/ForNeVeR/Todosaurus/issues/173): indicate the chosen tracker in the issue creation wizard. Thanks to @mirodilkamilov!

### Fixed
- [#172](https://github.com/ForNeVeR/Todosaurus/issues/172): 404 code from GitLab when performing issue search wasn't handled properly. Thanks to @mirodilkamilov!

## [1.4.0] - 2025-02-12
### Added
- [#161](https://github.com/ForNeVeR/Todosaurus/issues/161): add GitLab support. Thanks to @y0ung3r for help!

### Fixed
- [#171](https://github.com/ForNeVeR/Todosaurus/issues/171): `ClassNotFoundException: git4idea.repo.GitRepository` on reporting an issue.
- [#159](https://github.com/ForNeVeR/Todosaurus/issues/159): process exceptions during reports. Thanks to @y0ung3r for help!

## [1.3.0] - 2025-02-01
### Added
- Choose the GitHub account when reporting an issue. Thanks to @y0ung3r for the contribution!
- Settings page, with an ability to update the issue text and forget the chosen GitHub account (to correct the choice).  Thanks to @y0ung3r for the contribution!
- Internal refactoring to support more issue trackers in the future. Thanks to @y0ung3r for help!

## [1.2.1] - 2024-11-16
### Changed
- **(Requirement update!)** Update the compatible IntelliJ version range to \[2024.3; 2025.1\].

## [1.2.0] - 2024-09-28
### Added
- [#21](https://github.com/ForNeVeR/Todosaurus/issues/21): an action to open the issue page corresponding to the selected TODO in the tracker. Thanks to @y0ung3r.

### Fixed
- Publication to the default Marketplace channel was broken.

## [1.1.0] - 2024-09-24
### Changed
- **Requirement update:** from now on, the plugin only supports IntelliJ 2024.2 and later.
- [#17](https://github.com/ForNeVeR/Todosaurus/issues/17): do not add "TODO:" into the default issue title.

## [1.0.1] - 2024-02-27
### Changed
- Get rid of internal API usage in the plugin.

## [1.0.0] - 2024-02-26
This is the initial plugin release. At this point, it provides a context menu for the TODO items to create GitHub issues from them.

[Unreleased]: https://github.com/ForNeVeR/Todosaurus/compare/v1.14.0...HEAD
[1.14.0]: https://github.com/ForNeVeR/Todosaurus/compare/v1.13.0...v1.14.0
[1.13.0]: https://github.com/ForNeVeR/Todosaurus/compare/v1.12.0...v1.13.0
[1.12.0]: https://github.com/ForNeVeR/Todosaurus/compare/v1.11.0...v1.12.0
[1.11.0]: https://github.com/ForNeVeR/Todosaurus/compare/v1.10.1...v1.11.0
[1.10.1]: https://github.com/ForNeVeR/Todosaurus/compare/v1.10.0...v1.10.1
[1.10.0]: https://github.com/ForNeVeR/Todosaurus/compare/v1.9.0...v1.10.0
[1.9.0]: https://github.com/ForNeVeR/Todosaurus/compare/v1.8.0...v1.9.0
[1.8.0]: https://github.com/ForNeVeR/Todosaurus/compare/v1.7.1...v1.8.0
[1.7.1]: https://github.com/ForNeVeR/Todosaurus/compare/v1.7.0...v1.7.1
[1.7.0]: https://github.com/ForNeVeR/Todosaurus/compare/v1.6.0...v1.7.0
[1.6.0]: https://github.com/ForNeVeR/Todosaurus/compare/v1.5.0...v1.6.0
[1.5.0]: https://github.com/ForNeVeR/Todosaurus/compare/v1.4.0...v1.5.0
[1.4.0]: https://github.com/ForNeVeR/Todosaurus/compare/v1.3.0...v1.4.0
[1.3.0]: https://github.com/ForNeVeR/Todosaurus/compare/v1.2.1...v1.3.0
[1.2.1]: https://github.com/ForNeVeR/Todosaurus/compare/v1.2.0...v1.2.1
[1.2.0]: https://github.com/ForNeVeR/Todosaurus/compare/v1.1.0...v1.2.0
[1.1.0]: https://github.com/ForNeVeR/Todosaurus/compare/v1.0.1...v1.1.0
[1.0.1]: https://github.com/ForNeVeR/Todosaurus/compare/v1.0.0...v1.0.1
[1.0.0]: https://github.com/ForNeVeR/Todosaurus/commits/v1.0.0
