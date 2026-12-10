#include "stdafx.h"

RH_C_FUNCTION bool ON_DetailView_GetBool(const ON_DetailView* pConstDetail, int which)
{
  const int idxIsParallelProjection = 0;
  const int idxIsPerspectiveProjection = 1;
  const int idxIsProjectionLocked = 2;

  bool rc = false;
  if( pConstDetail )
  {
    if( idxIsParallelProjection == which )
      rc = pConstDetail->m_view.m_vp.Projection()==ON::parallel_view;
    else if( idxIsPerspectiveProjection == which )
      rc = pConstDetail->m_view.m_vp.Projection()==ON::perspective_view;
    else if( idxIsProjectionLocked == which )
      rc = pConstDetail->m_view.m_bLockedProjection;
  }
  return rc;
}

RH_C_FUNCTION void ON_DetailView_SetBool(ON_DetailView* pDetail, int which, bool val)
{
  const int idxIsParallelProjection = 0;
  const int idxIsPerspectiveProjection = 1;
  const int idxIsProjectionLocked = 2;
  if( pDetail )
  {
    if( idxIsParallelProjection == which )
    {
      if( val )
        pDetail->m_view.m_vp.SetProjection(ON::parallel_view);
      else
        pDetail->m_view.m_vp.SetProjection(ON::perspective_view);
    }
    else if( idxIsPerspectiveProjection == which )
    {
      if( val )
        pDetail->m_view.m_vp.SetProjection(ON::perspective_view);
      else
        pDetail->m_view.m_vp.SetProjection(ON::parallel_view);
    }
    else if( idxIsProjectionLocked == which )
      pDetail->m_view.m_bLockedProjection = val;
  }
}

// The detail's camera: the viewport of the view the detail stores (RH-100897).
// Non-const when pDetail is, so edits through it change the detail.
RH_C_FUNCTION const ON_Viewport* ON_DetailView_ViewportPointer(const ON_DetailView* pDetail)
{
  const ON_Viewport* rc = nullptr;
  if( pDetail )
    rc = &(pDetail->m_view.m_vp);
  return rc;
}

// A copy of the detail's boundary, or nullptr when it has none (RH-100897).
RH_C_FUNCTION ON_NurbsCurve* ON_DetailView_GetBoundary(const ON_DetailView* pConstDetail)
{
  ON_NurbsCurve* rc = nullptr;
  if( pConstDetail && pConstDetail->m_boundary.CVCount() > 0 )
    rc = ON_NurbsCurve::New(pConstDetail->m_boundary);
  return rc;
}

RH_C_FUNCTION void ON_DetailView_SetBoundary(ON_DetailView* pDetail, const ON_NurbsCurve* pConstBoundary)
{
  if( pDetail && pConstBoundary )
    pDetail->m_boundary = *pConstBoundary;
}

RH_C_FUNCTION double ON_DetailView_GetPageToModelRatio(const ON_DetailView* pConstDetail)
{
  double rc = 0;
  if( pConstDetail )
  {
    rc = pConstDetail->m_page_per_model_ratio;
  }
  return rc;
}

RH_C_FUNCTION bool ON_DetailView_SetScale(ON_DetailView* pDetail, double model_length, ON::LengthUnitSystem model_unit_system, double metersPerModelUnit, double paper_length, ON::LengthUnitSystem paper_unit_system, double metersPerPageUnit)
{
  bool rc = false;
  ON_UnitSystem model_units = model_unit_system == ON::LengthUnitSystem::CustomUnits ? ON_UnitSystem::CreateCustomUnitSystem(L"", metersPerModelUnit) : ON_UnitSystem(model_unit_system);
  ON_UnitSystem paper_units = paper_unit_system == ON::LengthUnitSystem::CustomUnits ? ON_UnitSystem::CreateCustomUnitSystem(L"", metersPerPageUnit) : ON_UnitSystem(paper_unit_system);;

  if( pDetail &&
      pDetail->m_view.m_vp.Projection()==ON::parallel_view &&
      model_units.IsSet() &&
      paper_units.IsSet() )
  {
    double model_length_mm = ::fabs( model_length * ON::UnitScale(model_units, ON::LengthUnitSystem::Millimeters ) );
    double paper_length_mm = ::fabs( paper_length * ON::UnitScale(paper_units, ON::LengthUnitSystem::Millimeters ) );
    if( model_length_mm <= ON_ZERO_TOLERANCE || paper_length_mm <= ON_ZERO_TOLERANCE )
      return false;

    pDetail->m_page_per_model_ratio = paper_length_mm / model_length_mm;
    
    // This is necessary so that dimension history updates get the right
    // world to page xform when detail scale change triggers history replay
    rc = pDetail->UpdateFrustum(model_units, paper_units);
  }
  return rc;
}
