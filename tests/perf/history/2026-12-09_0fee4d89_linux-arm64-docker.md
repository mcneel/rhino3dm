# Perf run 2026-12-09: 9.2.0 vs 8.35.0

| | |
|---|---|
| Date | 2026-12-09 15:25 +0100 |
| Commit | `0fee4d8914752223dbdf7da78bc8758ff1cb12b0` (9.3) |
| Environment | `linux-arm64-docker`: Apple M1 Max, Docker 10 CPUs |
| Builds | the published 9.2.0 packages vs the published 8.35.0 packages |
| Data | model scale `small` (tests/perf/gen_model.py, written by 8.35.0) + tests/models |
| Method | one warm-up, median of 5 repeats (2 when the warm-up took over 1 s); 3 round(s), reference and current alternating; each task keeps its lowest median |
| Factor | 8.35.0 time / 9.2.0 time; "same" is within 5%; † = under 10 ms on a side (noisy) |
| Notes | Published 9.2.0 packages (PyPI abi3 manylinux aarch64 wheel, NuGet linux-arm64 native, npm wasm32 main) vs published 8.35.0, for the release announcement |

## Python

8.35.0 is `8.35.0`, 9.2.0 is `9.2.0`; CPython 3.12.3. 36 tasks: 36 faster, 0 slower, 0 the same; geometric mean 5.31x faster.

| Task | Parameters | 8.35.0 (ms) | 9.2.0 (ms) | Factor |
|---|---|--:|--:|---|
| `io.read_model_file` | File3dm.Read of the model | 537 | 170 | 3.15x faster |
| `io.read_test_models` | read every tests/models/*.3dm | 350 | 125 | 2.81x faster |
| `io.from_byte_array_model` | File3dm.FromByteArray of the model bytes | 519 | 174 | 2.98x faster |
| `io.write_model_file_v8` | write the loaded model, archive version 8 | 16,649 | 7,329 | 2.27x faster |
| `table.iterate_objects_geometry_attrs` | every object of the model: Geometry, Attributes.LayerIndex, ObjectType | 40.8 | 3.2 | 12.93x faster † |
| `table.iterate_objects_bbox` | every object of the model: Geometry.GetBoundingBox | 29.9 | 3.2 | 9.44x faster † |
| `table.iterate_layers` | every layer of the model: Name, Index, visibility | 0.43 | 0.08 | 5.31x faster † |
| `create.populate_model` | new File3dm: 1,000 layers, 3,000 points, 3,000 curves (20 cps, degree 3), 300 spheres, 300 meshes 30x30 | 291 | 73.7 | 3.95x faster |
| `create.write_populated_v8` | write that populated model, archive version 8 | 6,528 | 793 | 8.23x faster |
| `create.write_50_regular_grid_meshes_v8` | 50 meshes 30x30 on an integer grid (zlib worst case), version 8 | 2,301 | 1,027 | 2.24x faster |
| `create.write_populated_default_version` | write the populated model, default archive version | 6,366 | 794 | 8.02x faster |
| `values.point3d_construct_100k` | 100,000 Point3d(i, i, i) | 197 | 31.0 | 6.35x faster |
| `values.point3d_distance_100k` | 100,000 Point3d.DistanceTo | 81.6 | 10.5 | 7.78x faster |
| `values.point3d_add_100k` | 100,000 Point3d + Point3d | 228 | 29.1 | 7.84x faster |
| `values.point3d_get_xyz_100k` | 100,000 reads of X + Y + Z | 165 | 18.4 | 8.99x faster |
| `values.transform_multiply_100k` | 100,000 Transform.Multiply (translation x translation) | 295 | 40.5 | 7.29x faster |
| `values.point3d_transform_100k` | 100,000 Point3d.Transform(translation) | 232 | 8.7 | 26.81x faster † |
| `curve.point_at_100k` | one curve (200 cps, degree 3), 100,000 PointAt at sorted parameters | 240 | 37.7 | 6.38x faster |
| `curve.tangent_at_100k` | the same curve, 100,000 TangentAt at sorted parameters | 299 | 42.7 | 7.00x faster |
| `curve.point_at_100k_shuffled_1k_curves` | 1,000 curves (200 cps), 100,000 PointAt in shuffled order (seed 7) | 274 | 48.4 | 5.66x faster |
| `curve.create_control_point_5k` | 5,000 Curve.CreateControlPointCurve (20 cps, degree 3) | 263 | 37.8 | 6.95x faster |
| `curve.nurbs_points_read_200x500` | 500 times: read all 200 control points of a NURBS curve | 444 | 52.0 | 8.55x faster |
| `mesh.build_grid_200` | build a 200x200 quad mesh (40,401 vertices) vertex by vertex | 306 | 56.3 | 5.43x faster |
| `mesh.compute_normals_200` | ComputeNormals on a copy of the 200x200 mesh | 6.9 | 3.2 | 2.14x faster † |
| `mesh.vertices_index_loop_40k` | Vertices[i].X for all 40,401 vertices | 106 | 9.5 | 11.20x faster † |
| `mesh.vertices_to_point3d_array_40k` | Vertices.ToPoint3dArray, 40,401 vertices | 58.6 | 6.2 | 9.45x faster † |
| `mesh.faces_index_loop_40k` | Faces[i] first index for all 40,000 faces | 51.2 | 9.0 | 5.71x faster † |
| `brep.create_from_sphere_1k` | 1,000 Brep.CreateFromSphere | 19.8 | 5.3 | 3.73x faster † |
| `brep.walk_faces_edges` | every brep of the model: faces (UnderlyingSurface degree), edges (PointAtStart), vertex count | 7.9 | 4.9 | 1.61x faster † |
| `subd.walk_components` | every SubD in tests/models/subd.3dm: faces, edges, vertices | 2.6 | 0.31 | 8.32x faster † |
| `subd.subdivide_1` | Subdivide(1) on a copy of the first SubD | 0.40 | 0.20 | 2.01x faster † |
| `draco.compress_grid_200` | Draco compress the 200x200 mesh, to base64 | 232 | 14.1 | 16.44x faster |
| `draco.decompress_grid_200` | Draco decompress that base64 string | 74.5 | 9.9 | 7.52x faster † |
| `json.encode_1k_curves` | Encode 1,000 curves (20 cps) | 10.7 | 6.3 | 1.70x faster † |
| `json.decode_1k_curves` | CommonObject.Decode of those 1,000 | 24.6 | 11.8 | 2.09x faster |
| `attrs.user_strings_10k` | ObjectAttributes: set then get 10,000 user strings | 3,515 | 1,966 | 1.79x faster |
| `mesh.vertices_numpy_view_sum_40k` | numpy.asarray(Vertices).sum(), 40,401 vertices (9.x only) | - | 54.7 | - |

## .NET

8.35.0 is `8.35.0.0`, 9.2.0 is `9.2.0.0`; .NET 10.0.15. 30 tasks: 27 faster, 0 slower, 3 the same; geometric mean 1.66x faster.

| Task | Parameters | 8.35.0 (ms) | 9.2.0 (ms) | Factor |
|---|---|--:|--:|---|
| `io.read_model_file` | File3dm.Read of the model | 528 | 185 | 2.86x faster |
| `io.read_test_models` | read every tests/models/*.3dm | 367 | 180 | 2.04x faster |
| `io.from_byte_array_model` | File3dm.FromByteArray of the model bytes | 514 | 174 | 2.96x faster |
| `io.write_model_file_v8` | write the loaded model, archive version 8 | 15,821 | 6,926 | 2.28x faster |
| `table.iterate_objects_geometry_attrs` | every object of the model: Geometry, Attributes.LayerIndex, ObjectType | 4.9 | 3.3 | 1.50x faster † |
| `table.iterate_objects_bbox` | every object of the model: Geometry.GetBoundingBox | 4.3 | 2.5 | 1.76x faster † |
| `table.iterate_layers` | every layer of the model: Name, Index, visibility | 0.17 | 0.12 | 1.44x faster † |
| `create.populate_model` | new File3dm: 1,000 layers, 3,000 points, 3,000 curves (20 cps, degree 3), 300 spheres, 300 meshes 30x30 | 51.4 | 34.0 | 1.51x faster |
| `create.write_populated_v8` | write that populated model, archive version 8 | 1,647 | 775 | 2.13x faster |
| `create.write_50_regular_grid_meshes_v8` | 50 meshes 30x30 on an integer grid (zlib worst case), version 8 | 2,316 | 970 | 2.39x faster |
| `create.write_populated_default_version` | write the populated model, default archive version | 1,651 | 781 | 2.11x faster |
| `values.transform_multiply_100k` | 100,000 Transform.Multiply (translation x translation) | 0.13 | 0.13 | same (1.00x) † |
| `values.point3d_transform_100k` | 100,000 Point3d.Transform(translation) | 0.37 | 0.37 | same (0.99x) † |
| `curve.point_at_100k` | one curve (200 cps, degree 3), 100,000 PointAt at sorted parameters | 15.0 | 8.6 | 1.75x faster † |
| `curve.tangent_at_100k` | the same curve, 100,000 TangentAt at sorted parameters | 29.4 | 13.7 | 2.14x faster |
| `curve.point_at_100k_shuffled_1k_curves` | 1,000 curves (200 cps), 100,000 PointAt in shuffled order (seed 7) | 27.3 | 17.4 | 1.57x faster |
| `curve.create_control_point_5k` | 5,000 Curve.CreateControlPointCurve (20 cps, degree 3) | 9.3 | 6.9 | 1.34x faster † |
| `curve.nurbs_points_read_200x500` | 500 times: read all 200 control points of a NURBS curve | 3.8 | 3.5 | 1.11x faster † |
| `mesh.build_grid_200` | build a 200x200 quad mesh (40,401 vertices) vertex by vertex | 8.1 | 6.0 | 1.36x faster † |
| `mesh.compute_normals_200` | ComputeNormals on a copy of the 200x200 mesh | 8.2 | 4.4 | 1.84x faster † |
| `mesh.vertices_index_loop_40k` | Vertices[i].X for all 40,401 vertices | 0.93 | 0.59 | 1.56x faster † |
| `mesh.vertices_to_point3d_array_40k` | Vertices.ToPoint3dArray, 40,401 vertices | 0.86 | 0.66 | 1.30x faster † |
| `mesh.faces_index_loop_40k` | Faces[i] first index for all 40,000 faces | 0.62 | 0.49 | 1.27x faster † |
| `brep.create_from_sphere_1k` | 1,000 Brep.CreateFromSphere | 9.9 | 5.3 | 1.86x faster † |
| `brep.walk_faces_edges` | every brep of the model: faces (UnderlyingSurface degree), edges (PointAtStart), vertex count | 0.68 | 0.38 | 1.78x faster † |
| `subd.walk_components` | every SubD in tests/models/subd.3dm: faces, edges, vertices | 0.11 | 0.12 | same (0.95x) † |
| `subd.subdivide_1` | Subdivide(1) on a copy of the first SubD | 0.70 | 0.34 | 2.05x faster † |
| `json.encode_1k_curves` | Encode 1,000 curves (20 cps) | 6.6 | 4.0 | 1.66x faster † |
| `json.decode_1k_curves` | CommonObject.Decode of those 1,000 | 17.1 | 13.9 | 1.23x faster |
| `attrs.user_strings_10k` | ObjectAttributes: set then get 10,000 user strings | 3,837 | 1,555 | 2.47x faster |

## JavaScript (wasm32)

8.35.0 is `8.35.26251.13000`, 9.2.0 is `9.2.26342.13000`; node v24.23.0. 32 tasks: 9 faster, 22 slower, 1 the same; geometric mean same (1.00x).

| Task | Parameters | 8.35.0 (ms) | 9.2.0 (ms) | Factor |
|---|---|--:|--:|---|
| `module.init` | load and instantiate the wasm module | 62.9 | 84.9 | **1.35x slower** |
| `io.from_byte_array_model` | File3dm.FromByteArray of the model bytes | 567 | 222 | 2.55x faster |
| `io.read_test_models` | read every tests/models/*.3dm | 376 | 156 | 2.41x faster |
| `io.write_model_file_v8` | write the loaded model, archive version 8 | 14,563 | 9,207 | 1.58x faster |
| `table.iterate_objects_geometry_attrs` | every object of the model: Geometry, Attributes.LayerIndex, ObjectType | 10.2 | 14.9 | **1.46x slower** |
| `table.iterate_objects_bbox` | every object of the model: Geometry.GetBoundingBox | 10.0 | 14.5 | **1.45x slower** † |
| `table.iterate_layers` | every layer of the model: Name, Index, visibility | 0.37 | 0.45 | **1.22x slower** † |
| `create.populate_model` | new File3dm: 1,000 layers, 3,000 points, 3,000 curves (20 cps, degree 3), 300 spheres, 300 meshes 30x30 | 90.4 | 97.7 | **1.08x slower** |
| `create.write_populated_v8` | write that populated model, archive version 8 | 5,781 | 919 | 6.29x faster |
| `create.write_50_regular_grid_meshes_v8` | 50 meshes 30x30 on an integer grid (zlib worst case), version 8 | 2,288 | 1,392 | 1.64x faster |
| `create.write_populated_default_version` | write the populated model, default archive version | 5,743 | 930 | 6.18x faster |
| `values.transform_multiply_100k` | 100,000 Transform.Multiply (translation x translation) | 62.1 | 106 | **1.70x slower** |
| `values.point3d_transform_100k` | 100,000 Point3d.Transform(translation) | 26.2 | 47.6 | **1.81x slower** |
| `curve.point_at_100k` | one curve (200 cps, degree 3), 100,000 PointAt at sorted parameters | 18.6 | 40.5 | **2.18x slower** |
| `curve.tangent_at_100k` | the same curve, 100,000 TangentAt at sorted parameters | 22.2 | 44.7 | **2.02x slower** |
| `curve.point_at_100k_shuffled_1k_curves` | 1,000 curves (200 cps), 100,000 PointAt in shuffled order (seed 7) | 34.8 | 58.8 | **1.69x slower** |
| `curve.create_control_point_5k` | 5,000 Curve.CreateControlPointCurve (20 cps, degree 3) | 63.4 | 75.9 | **1.20x slower** |
| `mesh.build_grid_200` | build a 200x200 quad mesh (40,401 vertices) vertex by vertex | 11.6 | 18.7 | **1.61x slower** |
| `mesh.compute_normals_200` | ComputeNormals on a copy of the 200x200 mesh | 3.7 | 2.7 | 1.39x faster † |
| `mesh.vertices_index_loop_40k` | Vertices[i].X for all 40,401 vertices | 8.4 | 11.8 | **1.42x slower** † |
| `mesh.faces_index_loop_40k` | Faces[i] first index for all 40,000 faces | 35.9 | 10.9 | 3.30x faster |
| `mesh.toThreejsJSON_40k` | toThreejsJSON of the 200x200 mesh | 103 | 117 | **1.14x slower** |
| `mesh.toThreejsBuffers_40k` | toThreejsBuffers of the 200x200 mesh | 1.3 | 2.0 | **1.56x slower** † |
| `brep.create_from_sphere_1k` | 1,000 Brep.CreateFromSphere | 10.8 | 11.8 | **1.09x slower** |
| `brep.walk_faces_edges` | every brep of the model: faces (UnderlyingSurface degree), edges (PointAtStart), vertex count | 1.5 | 2.7 | **1.79x slower** † |
| `subd.walk_components` | every SubD in tests/models/subd.3dm: faces, edges, vertices | 1.1 | 1.5 | **1.32x slower** † |
| `subd.subdivide_1` | Subdivide(1) on a copy of the first SubD | 0.47 | 0.53 | **1.12x slower** † |
| `draco.compress_grid_200` | Draco compress the 200x200 mesh, to base64 | 41.0 | 54.9 | **1.34x slower** |
| `draco.decompress_grid_200` | Draco decompress that base64 string | 28.8 | 33.6 | **1.16x slower** |
| `json.encode_1k_curves` | Encode 1,000 curves (20 cps) | 13.6 | 12.8 | 1.06x faster |
| `json.decode_1k_curves` | CommonObject.Decode of those 1,000 | 20.9 | 27.7 | **1.32x slower** |
| `attrs.user_strings_10k` | ObjectAttributes: set then get 10,000 user strings | 1,638 | 1,701 | same (0.96x) |
| `mesh.vertices_toFloatArray_40k` | Vertices.toFloatArray, 40,401 vertices (9.x only) | - | 30.2 | - |
