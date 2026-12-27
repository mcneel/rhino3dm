// rhino3dm adds a count to RhinoCommon's Decals (Luis 2026-11-04, D31): Python len(attrs.Decals),
// JS attrs.decals.count. RhinoCommon's Decals is enumerable only.
// Hand-maintained members of Decals and Decal; the generated bindings are bnd_decals_gen.h and
// bnd_decal_gen.h (tools/generate/bnd_gen.py).
#pragma once

#include "bnd_common.h"
#include "bnd_decals_gen.h"
#include "bnd_decal_gen.h"
#include "bnd_decalcreateparams_gen.h"

// the number of decals iteration yields: the visible ones, as RhinoCommon's enumerator skips the others
int BND_Decals_Count(const BND_Decals& decals);

// RhinoCommon Decals.Add (RH3DM-194): the decal's state copied onto the parent attributes; its CRC.
// Generated bindings cannot take it yet: the body calls out-parameter methods of the decal argument.
unsigned int BND_Decals_Add(const BND_Decals& decals, const BND_Decal& decal);

// RhinoCommon Decal.Create (RH3DM-194): a new decal from the parameters, held by a private attributes
// object as in .NET; null when the decal cannot be made. Generated bindings cannot take it yet: it
// constructs Decal through its (IntPtr attributes, uint crc) constructor.
BND_Decal* BND_Decal_Create(const BND_DecalCreateParams& createParams);   // owned
