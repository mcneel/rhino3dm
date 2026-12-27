# Publishing new versions

## Updating version numbers

`src/version.txt` is the single source of truth. Don't hand-edit the other files —
`script/bump_version.py` propagates it, giving each ecosystem the spelling it requires:

```bash
python3 script/bump_version.py 9.0.0-beta   # set version.txt, then propagate
python3 script/bump_version.py              # propagate the current version.txt
python3 script/bump_version.py --check      # verify only; non-zero exit if out of sync
```

| file | spelling | why |
|---|---|---|
| `src/version.txt` | `9.0.0-beta` | source of truth; also shown in the API reference (`tools/docs/make_docs.sh`) |
| `package.json` | `9.0.0-beta` | npm |
| `src/dotnet/Rhino3dm.csproj` | `9.0.0-beta` | NuGet package version |
| `src/dotnet/Properties/AssemblyInfo.cs` | `9.0.0.0` | `AssemblyVersion` must be four numeric parts and cannot carry a pre-release suffix |
| `src/rhino3dm/__init__.py` | `9.0.0b0` | PEP 440 (`-beta` is not a valid Python version); `pyproject.toml` reads the wheel's version from it |

The version in `src/version.txt` is semver: `MAJOR.MINOR.PATCH` with an optional
`-alpha` / `-beta` / `-rc` suffix, e.g. `9.0.0-beta` or `9.1.0-rc2`. The script fails
rather than guessing if a file's version line is missing or ambiguous.

## API regression baseline

Two checks compare the API with the last release and fail on a removed or narrowed member:

- .NET: package validation in `src/dotnet/Rhino3dm.csproj` (`PackageValidationBaselineVersion`) runs on
  every `dotnet pack`. Record an intended break in `src/dotnet/CompatibilitySuppressions.xml`
  (`dotnet pack -p:ApiCompatGenerateSuppressionFile=true`, then review the diff).
- Python / JS: `tools/docs/api_regress.py` compares the committed typings with the `baseline` tag in
  `api/removals.toml` (CI job `api_regress`, and `tools/dev/round.sh drift`). List an intended removal there.

After a stable release, set both baselines to it and empty the list in `api/removals.toml`. Pre-releases
keep the last stable release as the baseline.

## Updating the API documentation

The typings and the API reference are generated (M5, `docs/vnext/M5-docs.md`): what exists comes from
the built bindings, what it means from RhinoCommon's XML doc comments (read from `src/dotnet` into
`api/docs.json`) and `api/hand-docs.toml` for the members rhino3dm adds.

1. Build Python (`tools/dev/round.sh build`, or `round.sh all`): the build also writes the module's raw
   stub, `build/dev/python/_rhino3dm.raw.pyi`.
2. `tools/dev/round.sh typings`: regenerates `src/rhino3dm/__init__.pyi` and `src/js/rhino3dm.d.ts`, then
   checks them (`tsc --strict`, `mypy --strict`, stubtest).
3. `tools/docs/make_docs.sh`: builds the Python reference (Sphinx + sphinx-autoapi over the `.pyi`) and the
   JavaScript reference (typedoc over the `.d.ts`) into `build/dev/site`, in Docker. Each site also carries
   that language's migration guide (`docs/migrating-to-9/<language>.md` and `<language>-members.md`, copied in
   by `tools/docs/guide_pages.sh`), so regenerate the guide first (`python3 tools/docs/migration.py`).
4. `tools/docs/make_docs.sh all --publish`: copies them into `docs/python/api` and `docs/javascript/api`.
   The last 8.x reference (rhino3dm 8.35 for Python, 8.32 for JavaScript) is kept in `docs/8/python/api`
   and `docs/8/javascript/api`.
5. GitHub Pages serves the API reference folders (`docs/python/api` →
   `https://mcneel.github.io/rhino3dm/python/api/`, `docs/8/python/api` →
   `https://mcneel.github.io/rhino3dm/8/python/api/`). Nothing is deployed on push: at release time, run
   the `workflow_pages` workflow on the branch being released (e.g. `9.3`), so the site matches the
   published version.

## Branches

`9.x` is the trunk. Each release has its own branch (`9.3`, `9.4`, ...) cut from `9.x`; that version's
work and fixes land there and are released from it. Every push to a release branch makes the
`workflow_merge_down` workflow open a PR merging it into `9.x` (or leaves the open one to pick up the new
commits); merge it with a merge commit. A patch release for an older version gets its branch from that
version's tag when it is needed.

After a RhinoCommon re-pin that changes doc comments, refresh `api/docs.json` first:
`dotnet run -c Release --project tools/specgen -- docs src/dotnet api/docs.json`.

## JavaScript

### Node.js

`rhino3dm.js` is published to npm automatically by the `workflow_release` workflow.

1. Ensure `docs/javascript/RHINO3DM.JS.md` is updated and committed to reflect the latest changes (version numbers, etc).
2. Go to the `workflow_release` workflow in the rhino3dm repository Actions: https://github.com/mcneel/rhino3dm/actions/workflows/workflow_release.yml.
3. Click **Run workflow** and check the **Publish rhino3dm.js to npm** box. For a pre-release (e.g. `8.x-beta`), also set the **npm dist-tag** field to `next` (see note 2); leave it as `latest` for a normal release. Run the workflow.
4. The `publish_npm` job waits for the JS build and its tests to pass, then downloads the assembled `rhino3dm.js` artifact and runs `npm publish` for you. No manual download, extract, or `npm login` is required.

Leaving the box unchecked builds the `rhino3dm.js` artifact without publishing — use that to test a release before pushing it to npm.

See https://docs.npmjs.com/creating-and-publishing-unscoped-public-packages for more info.

#### Requirements

Publishing uses [npm Trusted Publishing (OIDC)](https://docs.npmjs.com/trusted-publishers), so no npm token or stored secret is needed. This must be configured once on npm:

1. Sign in as a member of the `mcneel` npm team with publish rights to the [rhino3dm package](https://www.npmjs.com/package/rhino3dm).
2. On the package's **Settings → Trusted Publisher** page, add a GitHub Actions publisher:
   - Organization/user: `mcneel`
   - Repository: `rhino3dm`
   - Workflow filename: `workflow_release.yml`

Once registered, every run with the checkbox enabled publishes without further credentials.

#### Notes:
1. After creating a user on npm.org, ask Will to add you to the mcneel team!
2. If publishing a pre-release, e.g. `0.4.0-beta`, set the **npm dist-tag** input to `next` so it does not become the default `latest` install ([source](https://medium.com/@mbostock/prereleases-and-npm-e778fc5e2420)).
3. After a stable release, if no newer pre-release is published, remove the stale `next` tag so it does not point at an old beta: `npm dist-tag rm rhino3dm next` (add `--otp=<code>` with 2FA; trusted publishing can't change tags, so run it locally as a package maintainer). Check with `npm dist-tag ls rhino3dm`.

#### Manual fallback (npm publish)

If trusted publishing is unavailable, you can still publish by hand:

1. Ensure `docs/javascript/RHINO3DM.JS.md` is updated and committed to reflect the latest changes (version numbers, etc).
2. Run a `workflow_release` workflow (the npm checkbox can be left unchecked). This builds the `rhino3dm.js` artifact.
3. Download and extract the `rhino3dm.js` artifact.
4. `cd` into the directory you've just extracted.
5. From inside this directory, run `npm publish` (for a pre-release, `npm publish --tag next` — see note 2). You might need to run `npm login` prior to publishing.

## dotnet

The `Rhino3dm` .NET package is published to NuGet.org automatically by the `workflow_release` workflow.

1. Go to the `workflow_release` workflow in the rhino3dm repository Actions: https://github.com/mcneel/rhino3dm/actions/workflows/workflow_release.yml.
2. Click **Run workflow**, check the **Publish Rhino3dm .NET package to NuGet.org** box, and run it.
3. The `publish_nuget` job waits for the `pack_dotnet` build and the `test_dotnet` tests to pass, then downloads the `rhino3dm.net nupkg` artifact and pushes the `Rhino3dm.*.nupkg` to NuGet.org. No manual download, unzip, or `dotnet nuget push` is required.
4. The newly created package will take a few minutes to validate on NuGet.org. You can check the status at the Rhino3dm page: https://www.nuget.org/packages/Rhino3dm/

Leaving the box unchecked builds the nupkg artifact without publishing — use that to test a release before pushing it to NuGet.

#### Requirements

Publishing uses [NuGet Trusted Publishing (OIDC)](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing), so no long-lived API key is stored. The workflow exchanges a GitHub OIDC token for a short-lived (1-hour) key at run time via the `NuGet/login` action. Configure this once:

1. Sign in to nuget.org as an owner of the [Rhino3dm package](https://www.nuget.org/packages/Rhino3dm/), then open your username menu → **Trusted Publishing** and add a policy:
   - Repository Owner: `mcneel`
   - Repository: `rhino3dm`
   - Workflow File: `workflow_release.yml`
   - Environment: leave blank
2. Add a GitHub Actions repository **variable** (Settings → Secrets and variables → Actions → **Variables** tab) named **`NUGET_USER`** set to your nuget.org **profile name** (not your email). It's a plain variable rather than a secret because the profile name is public. The `NuGet/login` action uses it to request the temporary key.

Once the policy is registered and the secret is set, every run with the checkbox enabled publishes without further credentials.

See https://docs.microsoft.com/en-us/nuget/nuget-org/publish-a-package#publish-with-dotnet-nuget-push for more info.

#### Manual fallback (dotnet nuget push)

If trusted publishing is unavailable, you can still publish by hand with a long-lived API key:

1. Run a `workflow_release` workflow (the nuget checkbox can be left unchecked). This builds the nupkg for linux, macos, and windows.
2. Download the `rhino3dm.net nupkg` artifact. This will result in a `rhino3dm.net nupkg.zip` downloaded to your computer.
3. Unzip the `rhino3dm.net nupkg.zip` file. This will result in a new folder named `rhino3dm.net nupkg` that will contain a `Rhino3dm.*.*.*.nupkg` numbered according to the current version.
4. Open a terminal and direct it to the `rhino3dm.net nupkg` folder created from unzipping the file in step 3.
5. Push the package to NuGet with `dotnet nuget push...`, replacing the wildcards with the version number, and entering your API Key from NuGet.org (see note 1).

```bash
dotnet nuget push Rhino3dm.*.*.*.nupkg -k <APIKEY> -s https://api.nuget.org/v3/index.json
```

6. If all went well you should see something similar in the terminal:

```
Pushing Rhino3dm.7.7.0.nupkg to 'https://www.nuget.org/api/v2/package'...
  PUT https://www.nuget.org/api/v2/package/
  Created https://www.nuget.org/api/v2/package/ 3801ms
Your package was pushed.
```

7. The newly created package will take a few minutes to validate on NuGet.org. You can check the status at the Rhino3dm page: https://www.nuget.org/packages/Rhino3dm/

#### Notes:

1. To create an API Key for NuGet (only needed for the manual fallback), see https://docs.microsoft.com/en-us/nuget/nuget-org/publish-a-package#create-api-keys 

## Python

Python packages are published to the corresponding `pypi.org` project automatically by the `workflow_release` workflow: https://pypi.org/project/rhino3dm.

1. Go to the `workflow_release` workflow in the rhino3dm repository Actions: https://github.com/mcneel/rhino3dm/actions/workflows/workflow_release.yml.
2. Click **Run workflow**, check the **Upload Python packages (wheels + sdist) to PyPI** box, and run it.
3. The `publish_pypi` job waits for all Python build jobs (sdist, manylinux, and per-OS bdist) to succeed, then collects every `.whl` and the `.tar.gz` sdist into a single `dist/` folder and uploads them to PyPI. No manual download, unzip, or `twine` step is required.

Leaving the box unchecked builds all packages as artifacts without publishing — use that to test a release before pushing it to PyPI.

#### Requirements

Publishing uses [PyPI Trusted Publishing (OIDC)](https://docs.pypi.org/trusted-publishers/), so no API token or stored secret is needed. This must be configured once on PyPI:

1. Sign in as a maintainer or owner of the [rhino3dm package](https://pypi.org/project/rhino3dm).
2. Under the project's **Publishing** settings, add a GitHub Actions trusted publisher:
   - Owner: `mcneel`
   - Repository: `rhino3dm`
   - Workflow name: `workflow_release.yml`
   - Environment name: leave blank (or set to `pypi` if you also add a matching `environment: pypi` to the `publish_pypi` job for an extra approval gate).

Once the trusted publisher is registered, every run with the checkbox enabled publishes without further credentials.

#### Manual fallback (twine)

If trusted publishing is unavailable (or you need to push a build that was made with the checkbox unchecked), you can still upload the artifacts by hand:

1. Run the `workflow_release` workflow (the checkbox can be left unchecked). This builds all of the Python packages as artifacts.
2. Download all of the `.whl` and `*.tar.gz` (source distribution) artifacts to a folder called `dist`.
3. Extract all of the `.zip` files and delete them. For the tar.gz.zip, you can run `tar -xvzf rhino3dm-8.17.0.tar.gz.zip` to get a tar.gz file. You should be left with many `.whl` files and one `.tar.gz` file.
4. From the `dist` parent folder, upload all Python packages with `twine`:

```bash
python3 -m twine upload dist/*
```
5. When prompted for the username, enter `__token__`.
6. When prompted for the password, use an API token obtained from pypi.

Requirements for the manual path:

1. Have an account on pypi.org.
2. Be a maintainer or owner for the [rhino3dm package](https://pypi.org/project/rhino3dm).
3. Ensure `twine` is installed:

```bash
python3 -m pip install --upgrade twine
```

4. Acquire an API token at https://pypi.org/manage/account/token/
