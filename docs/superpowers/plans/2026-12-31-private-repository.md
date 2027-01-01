# Private repository implementation plan

**Goal:** Publish the editable prototype in a private, independent GitHub repository without including unrelated projects or secrets.

**Architecture:** Initialize Git at the prototype root, explicitly review the staged file list and asset provenance, and use relative paths. Preserve the existing incomplete-game status in documentation rather than describing the project as finished.

**Tech stack:** Git, Git LFS where warranted, GitHub, Stride 4.4.5, .NET SDK.

## Constraints and review focus

- Never stage the parent directory or alter its Git index.
- Keep the remote private; do not publish before auditing tracked contents, credentials, and asset licenses.
- Exclude generated caches, build output, local SDKs, secrets, and machine-specific settings without excluding source assets needed by Stride.
- Check GitHub authentication and LFS quota; do not assume quota or credentials are available.
- A fresh clone must be verified independently; document build or runtime failures honestly.
- Gameplay is currently incomplete and does not compile; repository publication is not evidence of completion.

## Tasks

1. Inspect the prototype tree, project asset references, starter licenses, binary sizes, Git identity, authentication and quota. Identify source files and provenance; do not claim unknown assets are licensed.
2. Create a project-specific .gitignore and any appropriate .gitattributes. Add README, AGENTS, setup/build/launch guidance, third-party notices and asset provenance. Include relative paths and honest known limitations.
3. Initialize Git only inside the prototype root. Review every staged path and scan for secrets, external references, oversized files and generated content. Commit only approved project contents as a clearly labeled work-in-progress milestone.
4. Create the private remote under the verified authenticated account; verify its visibility and owner before pushing. Verify LFS availability and quota if LFS is required.
5. Clone into a separate temporary location, verify tracked assets and project opening, then build and run with documented dependencies. Record actual outcomes, including existing gameplay defects, and ensure the remote remains private.
