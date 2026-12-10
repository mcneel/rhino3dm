#include "bnd_decals.h"

// the portable decal C exports RhinoCommon's Decals.Add and Decal.Create call (src/librhino3dm_native/rdk_decals_portable.cpp)
extern "C" ON_Decal* Rdk_DecalCreateParams_New();
extern "C" void Rdk_DecalCreateParams_Set(ON_Decal* cp, ON_UUID texture_id, int mapping, int proj, bool map_to_inside, double trans,
                                          ON_3dPoint* origin, ON_3dVector* up, ON_3dVector* across, double height, double radius,
                                          double horz_sta, double horz_end, double vert_sta, double vert_end,
                                          double min_u, double min_v, double max_u, double max_v);
extern "C" void Rdk_DecalCreateParams_Delete(ON_Decal* cp);
extern "C" unsigned int Rdk_Decal_AddDecal(const ON_Decal* decal, ON_3dmObjectAttributes* attr);
extern "C" std::shared_ptr<ON_Decal>* Rdk_Decal_NewDecalSharedPtrFromObjectAttributes(ON_3dmObjectAttributes* attr, unsigned int decal_crc);
extern "C" ON_3dmObjectAttributes* ON_3dmObjectAttributes_New(const ON_3dmObjectAttributes* pOther);
extern "C" void ON_3dmObjectAttributes_Delete(ON_3dmObjectAttributes* pointer);

int BND_Decals_Count(const BND_Decals& decals)
{
  // the same walk as the generated enumerator (BND_DecalsIter): a snapshot, visible ones counted
  BND_DecalsIter it(decals.m_ptr);
  int n = 0;
  for (BND_Decal* d = it.Gen_next(); d != nullptr; d = it.Gen_next())
  {
    n++;
    delete d;
  }
  return n;
}

unsigned int BND_Decals_Add(const BND_Decals& decals, const BND_Decal& decal)
{
  if (decals.m_read_only)
    throw std::runtime_error("Can't modify read-only decal collection");   // DecalReadOnlyException

  // as rdk_decals.cs: the decal's properties into create params (an ON_Decal), added to the parent attributes
  const ON_Decal* d = decal.RH3DM_Const();
  ON_Decal* create_params = Rdk_DecalCreateParams_New();
  ON_3dPoint origin = d->Origin();
  ON_3dVector up = d->VectorUp();
  ON_3dVector across = d->VectorAcross();
  double horz_sta = 0, horz_end = 0, vert_sta = 0, vert_end = 0;
  d->GetHorzSweep(horz_sta, horz_end);
  d->GetVertSweep(vert_sta, vert_end);
  double min_u = 0, min_v = 0, max_u = 0, max_v = 0;
  d->GetUVBounds(min_u, min_v, max_u, max_v);
  Rdk_DecalCreateParams_Set(create_params, d->AssetInstanceId(), (int)d->Mapping(), (int)d->Projection(),
                            d->MapToInside(), d->Transparency(), &origin, &up, &across, d->Height(), d->Radius(),
                            horz_sta, horz_end, vert_sta, vert_end, min_u, min_v, max_u, max_v);
  const unsigned int decal_crc = Rdk_Decal_AddDecal(create_params, decals.m_ptr);
  Rdk_DecalCreateParams_Delete(create_params);
  return decal_crc;
}

BND_Decal* BND_Decal_Create(const BND_DecalCreateParams& cp)
{
  ON_Decal* create_params = Rdk_DecalCreateParams_New();
  if (nullptr == create_params)
    return nullptr;

  const BND_Point3d o = cp.Origin();
  const BND_Vector3d u = cp.VectorUp(), a = cp.VectorAcross();
  ON_3dPoint origin(o.m_x, o.m_y, o.m_z);
  ON_3dVector up(u.m_x, u.m_y, u.m_z);
  ON_3dVector across(a.m_x, a.m_y, a.m_z);
  // DecalCreateParams.TextureInstanceId is not bound (a Guid on a data class): nil, set on the decal instead
  Rdk_DecalCreateParams_Set(create_params, ON_nil_uuid, (int)cp.DecalMapping(), (int)cp.DecalProjection(),
                            cp.MapToInside(), cp.Transparency(), &origin, &up, &across, cp.Height(), cp.Radius(),
                            cp.StartLatitude(), cp.EndLatitude(), cp.StartLongitude(), cp.EndLongitude(),
                            cp.MinU(), cp.MinV(), cp.MaxU(), cp.MaxV());

  ON_3dmObjectAttributes* attr = ON_3dmObjectAttributes_New(nullptr);
  const unsigned int decal_crc = Rdk_Decal_AddDecal(create_params, attr);
  Rdk_DecalCreateParams_Delete(create_params);

  // .NET keeps attr for the decal's lifetime; the shared pointer made from it here is an
  // independent copy (Rdk_Decal_NewDecalSharedPtrFromObjectAttributes), so attr goes now
  std::shared_ptr<ON_Decal>* sp = (0 == decal_crc) ? nullptr : Rdk_Decal_NewDecalSharedPtrFromObjectAttributes(attr, decal_crc);
  ON_3dmObjectAttributes_Delete(attr);
  return sp ? new BND_Decal(sp) : nullptr;
}
