# Commit Message Format

We have very strict rules about how our Git commit messages must be formatted.
This format results in a **more readable commit history** and makes it analyzable for changelog generation.

Each commit message consists of a **header**, **body**, and **footer**.

```
<header>
<BLANK LINE>
<body>
<BLANK LINE>
<footer>
```

The `header` is mandatory and must follow the format [Commit Message Header](#commit-header).

The `body` is mandatory for all commits except those of type "docs".
When the body is present, it must be at least 20 characters long and must follow the format [Commit Message Body](#commit-body).

The `footer` is optional. The format [Commit Message Footer](#commit-footer) explains what the footer is used for and the structure it should have.

## <a name="commit-header"></a>Commit Message Header

```
<type>(<scope>): <short summary>
    │       │             │
    │       │             └─⫸ Summary in present tense. Not capitalized. No period at the end.
    │       │
    │       └─⫸ Commit Scope: api|web|application|domain|infrastructure|apphost|servicedefaults|catalog|changeslog|base
    │
    └─⫸ Commit Type: build|ci|docs|feat|fix|perf|refactor|test
```

The `<type>` and `<summary>` fields are mandatory, the `(<scope>)` field is optional.

### Type

Must be one of the following:

| Type         | Description                                                                                         |
| ------------ | --------------------------------------------------------------------------------------------------- |
| **build**    | Changes that affect the build system or external dependencies (example scopes: gulp, broccoli, npm) |
| **ci**       | Changes to our CI configuration files and scripts (example: Github Actions, SauceLabs)              |
| **docs**     | Documentation only changes                                                                          |
| **feat**     | A new feature                                                                                       |
| **fix**      | A bug fix                                                                                           |
| **perf**     | A code change that improves performance                                                             |
| **refactor** | A code change that neither fixes a bug nor adds a feature                                           |
| **test**     | Adding missing tests or correcting existing tests                                                   |

### <a name="scope"></a> Scope

The scope should be the name of the project or module affected.

Here is a list of supported scopes:

- `api` / `web` (Mapping to Web project)
- `application` (Mapping to Module Application layers)
- `domain` (Mapping to Module Domain layers)
- `infrastructure` (Mapping to Module Infrastructure layers)
- `apphost` (Mapping to .NET Aspire AppHost)
- `servicedefaults` (Mapping to ServiceDefaults project)
- `catalog` (Module specific)
- `changeslog` (Module specific)
- `base` (Module specific)

### Summary

Use the summary field to provide a brief description of the change:

- use the present tense: "change" not "changed" or "changes"
- do not capitalize the first letter
- no period (.) at the end

## <a name="commit-body"></a>Commit Message Body

Just as in the summary, use the present tense: "fix" not "fixed" or "fixes".

Explain the motivation for the change in the body of the commit message. This commit message should explain _why_ you are making the change.
You can include a comparison of the previous behavior with the new behavior to illustrate the impact of the change.

## <a name="commit-footer"></a>Commit Message Footer

The footer can contain information about breaking changes and deprecations and is also the place to reference GitHub issues and other PRs that are closed or related to this commit.
For example:

```
BREAKING CHANGE: <summary of breaking change>
<BLANK LINE>
<description of breaking change + migration instructions>
<BLANK LINE>
<BLANK LINE>
Fixes #<issue number>
```

or

```
DEPRECATED: <what is deprecated>
<BLANK LINE>
<description of deprecation + recommended update path>
<BLANK LINE>
<BLANK LINE>
Closes #<pr number>
```

The Breaking Change section should start with the phrase `BREAKING CHANGE: ` followed by a brief summary of the breaking change, a blank line, and a detailed description of the breaking change that also includes migration instructions.

Similarly, the Deprecation section should start with `DEPRECATED: ` followed by a brief description of what is deprecated, a blank line, and a detailed description of the deprecation that also mentions the recommended update path.

## Commit Revert

If the commit reverts a previous commit, it should begin with `revert: `, followed by the header of the reverted commit.

The body of the commit message should contain:

- information about the SHA of the commit being reverted in the following format: `This reverts commit <SHA>`,
- a clear description of the reason for reverting the commit message.

[angularjs-commit-message-format]: https://docs.google.com/document/d/1QrDFcIiPjSLDn3EL15IJygNPiHORgU1_OOAqWjiDU5Y/edit#
