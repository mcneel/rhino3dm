# Perf run history

One page per recorded run of tests/perf (`python tests/perf/record.py`, or `round.sh perf record`).
Columns per library: the geometric mean over its tasks of reference time / current time (above 1:
the current build is faster). Runs differ in environment, builds and model scale, so compare
rows of the same environment.

| Date | Commit | Env | Versions | Scale | Python | .NET | JavaScript (wasm32) | JavaScript (wasm64 / memory64) | Notes |
|---|---|---|---|---|--:|--:|--:|--:|---|
| [2026-12-09 15:25](2026-12-09_0fee4d89_linux-arm64-docker.md) | `0fee4d89` | linux-arm64-docker | 9.2.0 vs 8.35.0 | small | 5.31 | 1.66 | 1.00 |  | Published 9.2.0 packages (PyPI abi3 manylinux aarch64 wheel, NuGet linux-arm64 native, npm wasm32 main) vs published 8.35.0, for the release announcement |
| [2026-11-24 15:55](2026-11-24_cc0818a8_linux-arm64-docker_beta2-vs-release.md) | `cc0818a8` | linux-arm64-docker | 9.2.0-beta.2 + build overhaul (Release) vs 9.2.0-beta.2 | small | 3.01 | 1.64 |  |  | Build overhaul: the published 9.2.0-beta.2 Linux builds against Release builds of the same sources |
| [2026-11-16 17:22](2026-11-16_b80c3900_linux-arm64-docker.md) | `b80c3900` | linux-arm64-docker | 9.2.0-beta.1 vs 8.35.0 | small | 5.55 | 1.68 | 1.24 |  | opennurbs bumped to public 9.2 (39742772, PR #141; carries RH-100236 / U49, which the 11-13 run already had as a working-tree patch) |
| [2026-11-13 12:35](2026-11-13_351d7e0c_linux-arm64-docker.md) | `351d7e0c` | linux-arm64-docker | 9.2.0-beta.0 vs 8.35.0 | small | 5.61 | 1.73 | 1.27 |  | wasm -O3 for zlib/Draco/unicode, G154 table iterators, G155 view cache, G156 overload dispatch and strings (this commit); the only uncommitted change in src/ is the opennurbs submodule's working tree |
| [2026-11-11 17:23](2026-11-11_dd8908dd_linux-arm64-docker.md) | `dd8908dd` | linux-arm64-docker | 9.2.0-beta.0 vs 8.35.0 | small | 5.07 | 1.63 | 0.86 |  | RH-100236 (opennurbs mesh-modifier user data on every object, temporarily patched into the opennurbs submodule): model writes no longer attach five default mesh-modifier records per object |
| [2026-11-11 12:30](2026-11-11_d42a6507_linux-arm64-docker_check.md) | `d42a6507` | linux-arm64-docker | 9.2.0-beta.0 vs 8.35.0 | small | 4.64 | 1.64 | 0.80 |  | Gate check of the unchanged tree right after the baseline: PASSED (56 gated tasks, ratio to baseline 0.74-1.41) |
| [2026-11-11 12:02](2026-11-11_d42a6507_linux-arm64-docker_baseline.md) | `d42a6507` | linux-arm64-docker | 9.2.0-beta.0 vs 8.35.0 | small | 5.10 | 1.55 | 0.81 |  | Baseline run: tests/perf/baseline/linux-arm64-docker.json holds its ratios |
| [2026-11-10 23:55](2026-11-10_c594c917_m1max-host-node.md) | `c594c917` | m1max-host-node | 9.2.0-beta.0 vs 8.35.0 | full |  |  | 0.81 |  | JS after the overload-dispatch fix (RH3DM-217), one round |
| [2026-11-10 22:15](2026-11-10_fbde8a4b_m1max-mixed.md) | `fbde8a4b` | m1max-mixed | 9.2.0-beta.0 vs 8.35.0 | full | 4.66 | 1.58 | 0.78 | 0.80 | First comparison, made with an earlier version of these benches; JS before the overload-dispatch fix (RH3DM-217) |
