#include "stdafx.h"

RH_C_FUNCTION ON_Surface* ON_Surface_DuplicateSurface(ON_Surface* pSurface)
{
  RHCHECK_LICENSE
  if( pSurface )
    return pSurface->DuplicateSurface();
  return nullptr;
}

RH_C_FUNCTION ON_Brep* ON_Surface_BrepForm(const ON_Surface* pConstSurface)
{
  RHCHECK_LICENSE
  if( pConstSurface )
    return pConstSurface->BrepForm();
  return nullptr;
}

RH_C_FUNCTION void ON_Surface_Domain( const ON_Surface* pConstSurface, int dir, ON_Interval* pDomain )
{
  if( pConstSurface && pDomain )
    *pDomain = pConstSurface->Domain(dir);
}

RH_C_FUNCTION bool ON_Surface_SetDomain(ON_Surface* pSurface, int direction, ON_INTERVAL_STRUCT domain)
{
  bool rc = false;
  if( pSurface )
  {
    const ON_Interval* _domain = (const ON_Interval*)&domain;
    rc = pSurface->SetDomain(direction, *_domain);
  }
  return rc;
}

// not currently available in stand alone OpenNURBS build
#if !defined(RHINO3DM_BUILD)

RH_C_FUNCTION bool ON_Surface_GetSurfaceSize( const ON_Surface* pConstSurface, double* width, double* height)
{
  bool rc = false;
  if( pConstSurface )
  {
    rc = pConstSurface->GetSurfaceSize(width, height)?true:false;
  }
  return rc;
}

#endif

RH_C_FUNCTION int ON_Surface_SpanCount(const ON_Surface* pConstSurface, int direction)
{
  int rc = 0;
  if( pConstSurface )
    rc = pConstSurface->SpanCount(direction);
  return rc;
}

RH_C_FUNCTION bool ON_Surface_GetSpanVector(const ON_Surface* pConstSurface, int direction, /*ARRAY*/double* span_vector)
{
  bool rc = false;
  if( pConstSurface )
  {
    rc = pConstSurface->GetSpanVector(direction, span_vector)?true:false;
  }
  return rc;
}

RH_C_FUNCTION int ON_Surface_Degree(const ON_Surface* pConstSurface, int direction)
{
  int rc = 0;
  if( pConstSurface )
    rc = pConstSurface->Degree(direction);
  return rc;
}

RH_C_FUNCTION int ON_Surface_IsIsoparametric(const ON_Surface* pConstSurface, const ON_Curve* pCurve, ON_INTERVAL_STRUCT curveDomain)
{
  RHCHECK_LICENSE
  int rc = 0;
  if( pConstSurface && pCurve )
  {
    const ON_Interval* pDomain = (const ON_Interval*)&curveDomain;
    if( !pDomain->IsValid() )
      pDomain = nullptr;
    rc = (int)(pConstSurface->IsIsoparametric(*pCurve, pDomain));
  }
  return rc;
}

RH_C_FUNCTION int ON_Surface_IsIsoparametric2(const ON_Surface* pConstSurface, ON_3DPOINT_STRUCT bbox_min, ON_3DPOINT_STRUCT bbox_max)
{
  RHCHECK_LICENSE
  int rc = 0;
  if( pConstSurface )
  {
    const ON_3dPoint* _min = (const ON_3dPoint*)&bbox_min;
    const ON_3dPoint* _max = (const ON_3dPoint*)&bbox_max;
    ON_BoundingBox bbox(*_min, *_max);
    rc = (int)(pConstSurface->IsIsoparametric(bbox));
  }
  return rc;
}

RH_C_FUNCTION bool ON_Surface_IsPlanar( const ON_Surface* pConstSurface, ON_PLANE_STRUCT* plane, double tolerance, bool computePlane)
{
  bool rc = false;
  if( pConstSurface )
  {
    ON_Plane* pPlane = nullptr;
    ON_Plane temp;
    if( plane && computePlane )
    {
      temp = FromPlaneStruct(*plane);
      pPlane = &temp;
    }
    rc = pConstSurface->IsPlanar( pPlane, tolerance )?true:false;
    if( rc && pPlane && plane )
      CopyToPlaneStruct(*plane, *pPlane);
  }
  return rc;
}

RH_C_FUNCTION bool ON_Surface_IsSphere( const ON_Surface* pConstSurface, ON_Sphere* sphere, double tolerance, bool computeSphere)
{
  bool rc = false;
  if( pConstSurface )
  {
    ON_Sphere* fillin = nullptr;
    if( computeSphere )
      fillin = sphere;
    rc = pConstSurface->IsSphere( fillin, tolerance )?true:false;
  }
  return rc;
}

RH_C_FUNCTION bool ON_Surface_IsCylinder(const ON_Surface* pConstSurface, ON_Cylinder* cylinder, double tolerance, bool computeCylinder)
{
  bool rc = false;
  if (pConstSurface)
  {
    ON_Cylinder* fillin = nullptr;
    if (computeCylinder)
      fillin = cylinder;

    rc = pConstSurface->IsCylinder(fillin, tolerance) ? true : false;

    // 2-Sep-2016 Dale Fugier, http://mcneel.myjetbrains.com/youtrack/issue/RH-35469
    // If a developer wants to attempt to reverse engineer a surface that looks
    // like a cylinder, computing Height1 and Height2, they can do so in their
    // own code.
  }
  return rc;
}

RH_C_FUNCTION bool ON_Surface_IsCylinder2(const ON_Surface* pConstSurface, ON_Cylinder* cylinder, double tolerance)
{
  // https://mcneel.myjetbrains.com/youtrack/issue/RH-60245
  bool rc = false;
  if (pConstSurface && cylinder)
  {
    ON_Cylinder cyl;
    rc = pConstSurface->IsCylinder(&cyl, tolerance);
    if (rc)
    {
      ON_Plane plane = cyl.circle.plane;
      ON_3dPoint origin = plane.Origin();
      double height = 0.0;

      ON_Xform world_to_plane, plane_to_world;
      world_to_plane.ChangeBasis(ON_xy_plane, plane);
      plane_to_world.ChangeBasis(plane, ON_xy_plane);

      ON_BoundingBox bbox;
      
      const ON_BrepFace* pConstFace = ON_BrepFace::Cast(pConstSurface);
      if (pConstFace)
      {
        const ON_Brep* pConstBrep = pConstFace->Brep();
        if (pConstBrep)
        {
          ON_Brep* brep = pConstBrep->DuplicateFace(pConstFace->m_face_index, true);
          if (brep)
          {
            // A better boundingbox
            rc = brep->GetTightBoundingBox(bbox, false, &world_to_plane);
            delete brep;
          }
        }
      }
      else
      {
        rc = pConstSurface->GetTightBoundingBox(bbox, false, &world_to_plane);
      }
      if (rc)
      {
        // Create a plane through the base of the bounding box
        ON_Plane bbox_plane(bbox.Corner(0, 0, 0), bbox.Corner(1, 0, 0), bbox.Corner(0, 1, 0));
        // Transform the plane to the world xy-plane
        bbox_plane.Transform(plane_to_world);
        // Project the cylinder plane's origin onto the bounding box plane
        origin = bbox_plane.ClosestPointTo(origin);
        // Update the cylinder plane
        plane.SetOrigin(origin);
        // Cylinder height is bounding box height
        ON_3dPoint pt0 = bbox.Corner(0, 0, 0);
        ON_3dPoint pt1 = bbox.Corner(0, 0, 1);
        height = (pt1 - pt0).Length();
        // Create from scratch
        cylinder->Create(ON_Circle(plane, cyl.circle.radius), height);
        rc = cylinder->IsValid();
      }
    }
  }
  return rc;
}

RH_C_FUNCTION bool ON_Surface_IsCone( const ON_Surface* pConstSurface, ON_Cone* cone, double tolerance, bool computeCone)
{
  bool rc = false;
  if( pConstSurface )
  {
    ON_Cone* fillin = nullptr;
    if( computeCone )
      fillin = cone;
    rc = pConstSurface->IsCone( fillin, tolerance )?true:false;
  }
  return rc;
}
RH_C_FUNCTION bool ON_Surface_IsTorus( const ON_Surface* pConstSurface, ON_Torus* torus, double tolerance, bool computeTorus)
{
  bool rc = false;
  if( pConstSurface )
  {
    ON_Torus* fillin = nullptr;
    if( computeTorus )
      fillin = torus;
    rc = pConstSurface->IsTorus( fillin, tolerance )?true:false;
  }
  return rc;
}

RH_C_FUNCTION bool ON_Surface_IsExtrusion(const ON_Surface* pConstSurface, ON_Extrusion* extrusion, double tolerance, bool computeExtrusion)
{
  bool rc = false;
  if (pConstSurface)
  {
    ON_Extrusion* fillin = nullptr;
    if (computeExtrusion)
      fillin = extrusion;
    rc = pConstSurface->IsExtrusion(fillin, tolerance) ? true : false;
  }
  return rc;
}

RH_C_FUNCTION bool ON_Surface_GetBool(const ON_Surface* pConstSurface, int direction, int which)
{
  const int idxIsClosed = 0;
  const int idxIsPeriodic = 1;
  const int idxIsSingular = 2;
  const int idxIsSolid = 3;
  bool rc = false;
  if( pConstSurface )
  {
    if( idxIsClosed == which )
      rc = pConstSurface->IsClosed(direction)?true:false;
    else if( idxIsPeriodic == which )
      rc = pConstSurface->IsPeriodic(direction)?true:false;
    else if( idxIsSingular == which )
      rc = pConstSurface->IsSingular(direction)?true:false;
    else if( idxIsSolid == which )
    {
      rc = pConstSurface->IsSolid();
    }
  }
  return rc;
}

RH_C_FUNCTION bool ON_Surface_IsAtSingularity(const ON_Surface* pConstSurface, double s, double t, bool exact)
{
  bool rc = false;
  if( pConstSurface )
  {
    rc = pConstSurface->IsAtSingularity(s,t,exact);
  }
  return rc;
}

RH_C_FUNCTION int ON_Surface_IsAtSeam(const ON_Surface* pConstSurface, double s, double t)
{
  int rc = 0;
  if( pConstSurface )
    rc = pConstSurface->IsAtSeam(s,t);
  return rc;
}

RH_C_FUNCTION bool ON_Surface_GetNextDiscontinuity(const ON_Surface* pConstSurface, int direction, int continuityType, double t0, double t1, double* t)
{
  bool rc = false;
  if( pConstSurface )
  {
    rc = pConstSurface->GetNextDiscontinuity(direction, ON::Continuity(continuityType), t0, t1, t);
  }
  return rc;
}

RH_C_FUNCTION bool ON_Surface_GetNextDiscontinuity2(const ON_Surface* pConstSurface, int direction, int continuityType, double t0, double t1,
  double cosAngleTolerance, double curvatureTolerance, double* t)
{
  bool rc = false;
  if (pConstSurface)
  {
    rc = pConstSurface->GetNextDiscontinuity(direction, ON::Continuity(continuityType), t0, t1, t,
      nullptr, nullptr, cosAngleTolerance, curvatureTolerance);
  }
  return rc;
}

RH_C_FUNCTION bool ON_Surface_IsContinuous(const ON_Surface* pConstSurface, int continuityType, double s, double t)
{
  bool rc = false;
  if( pConstSurface )
  {
    rc = pConstSurface->IsContinuous(ON::Continuity(continuityType), s, t);
  }
  return rc;
}

RH_C_FUNCTION void ON_Surface_NormalAt(const ON_Surface* pConstSurface, double u, double v, ON_3dVector* vector)
{
  RHCHECK_LICENSE
  if( pConstSurface && vector )
  {
    *vector = pConstSurface->NormalAt(u,v);
    const ON_BrepFace* pFace = ON_BrepFace::Cast(pConstSurface);
    if( pFace && pFace->m_bRev )
      vector->Reverse();
  }
}

RH_C_FUNCTION bool ON_Surface_FrameAt(const ON_Surface* pConstSurface, double u, double v, ON_PLANE_STRUCT* frame)
{
  RHCHECK_LICENSE
  bool rc = false;
  if( pConstSurface && frame )
  {
    ON_Plane temp;
    rc = pConstSurface->FrameAt(u,v,temp)?true:false;
    const ON_BrepFace* pFace = ON_BrepFace::Cast(pConstSurface);
    if( pFace && pFace->m_bRev )
      temp.Flip();
    CopyToPlaneStruct(*frame, temp);
  }
  return rc;
}

RH_C_FUNCTION ON_Surface* ON_Surface_Trim(const ON_Surface* pConstSurface, ON_INTERVAL_STRUCT u_domain, ON_INTERVAL_STRUCT v_domain)
{
  RHCHECK_LICENSE
  ON_Surface* rc = nullptr;
  if( pConstSurface )
  {
    rc = pConstSurface->DuplicateSurface();
    if( rc )
    {
      bool success = rc->Trim(0, ON_Interval(u_domain.val[0], u_domain.val[1])) &&
                     rc->Trim(1, ON_Interval(v_domain.val[0], v_domain.val[1]));
      if( !success )
      {
        delete rc;
        rc = nullptr;
      }
    }
  }
  return rc;
}

RH_C_FUNCTION ON_Curve* ON_Surface_IsoCurve(const ON_Surface* pConstSurface, int direction, double constantParameter)
{
  RHCHECK_LICENSE
  if( pConstSurface )
    return pConstSurface->IsoCurve(direction, constantParameter);
  return nullptr;
}

RH_C_FUNCTION ON_Curve* ON_Surface_IsoCurve2(const ON_Surface* pConstSurface, int iso, double t)
{
  RHCHECK_LICENSE
    if (pConstSurface)
    {
      return pConstSurface->CurveIso((ON_Surface::ISO)iso, t);
    }
  return nullptr;
}

// not currently available in stand alone OpenNURBS build
#if !defined(RHINO3DM_BUILD)

RH_C_FUNCTION ON_Curve* ON_Surface_Pushup(const ON_Surface* pConstSurface, const ON_Curve* pCurve2d, double tolerance, ON_INTERVAL_STRUCT curve2dSubdomain)
{
  RHCHECK_LICENSE
  ON_Curve* rc = nullptr;
  if( pConstSurface && pCurve2d )
  {
    const ON_Interval* pSubDomain = (const ON_Interval*)&curve2dSubdomain;
    if( !pSubDomain->IsValid() )
      pSubDomain = nullptr;
    rc = pConstSurface->Pushup(*pCurve2d, tolerance, pSubDomain);
  }
  return rc;
}

RH_C_FUNCTION ON_Curve* ON_Surface_Pullback(const ON_Surface* pConstSurface, const ON_Curve* pCurve3d, double tolerance, ON_INTERVAL_STRUCT curve3dSubdomain)
{
  RHCHECK_LICENSE
  ON_Curve* rc = nullptr;
  if( pConstSurface && pCurve3d )
  {
    const ON_Interval* pSubDomain = (const ON_Interval*)&curve3dSubdomain;
    if( !pSubDomain->IsValid() )
      pSubDomain = nullptr;
    rc = pConstSurface->Pullback(*pCurve3d, tolerance, pSubDomain);
  }
  return rc;
}

#endif

RH_C_FUNCTION int ON_Surface_HasNurbsForm(const ON_Surface* pConstSurface)
{
  int rc = 0;
  if( pConstSurface )
    rc = pConstSurface->HasNurbForm();
  return rc;
}

RH_C_FUNCTION bool ON_Surface_EvPoint( const ON_Surface* pConstSurface, double s, double t, ON_3dPoint* point )
{
  bool rc = false;
  if( pConstSurface && point )
  {
    rc = pConstSurface->EvPoint(s,t,*point)?true:false;
  }
  return rc;
}


RH_C_FUNCTION ON_SurfaceCurvature* ON_SurfaceCurvature_New(const ON_SurfaceCurvature* pSurfaceCurvature)
{
  ON_SurfaceCurvature* rc = new ON_SurfaceCurvature();
  if (pSurfaceCurvature)
  {
    *rc = *pSurfaceCurvature;
  }
  else
  {
    rc->k1 = 0.0;
    rc->k2 = 0.0;
  }
  return rc;
}

RH_C_FUNCTION void ON_SurfaceCurvature_Delete(ON_SurfaceCurvature* pSurfaceCurvature)
{
  if (pSurfaceCurvature)
    delete pSurfaceCurvature;
}

RH_C_FUNCTION ON_SurfaceCurvature* ON_SurfaceCurvature_CreateFromPrincipalCurvatures(double kappa1, double kappa2)
{
  ON_SurfaceCurvature* rc = new ON_SurfaceCurvature();
  rc->k1 = kappa1;
  rc->k2 = kappa2;
  return rc;
}

RH_C_FUNCTION ON_SurfaceCurvature* ON_SurfaceCurvature_CreateFromGaussianAndMeanCurvatures(double gaussianCurvature, double meanCurvature)
{
  const ON_SurfaceCurvature sc = ON_SurfaceCurvature::CreateFromGaussianAndMeanCurvatures(gaussianCurvature, meanCurvature);
  ON_SurfaceCurvature* rc = new ON_SurfaceCurvature();
  *rc = sc;
  return rc;
}

RH_C_FUNCTION int ON_SurfaceCurvature_Compare(const ON_SurfaceCurvature* pSurfaceCurvature1, const ON_SurfaceCurvature* pSurfaceCurvature2)
{
  int rc = 0;
  if (pSurfaceCurvature1 && pSurfaceCurvature2)
    rc = ON_SurfaceCurvature::Compare(*pSurfaceCurvature1, *pSurfaceCurvature2);
  return rc;
}

RH_C_FUNCTION int ON_SurfaceCurvature_DataCRC(const ON_SurfaceCurvature* pSurfaceCurvature, unsigned int currentRemainder)
{
  int rc = 0;
  if (pSurfaceCurvature)
    rc = (int)pSurfaceCurvature->DataCRC(currentRemainder);
  return rc;
}

RH_C_FUNCTION bool ON_SurfaceCurvature_IsSet(const ON_SurfaceCurvature* pSurfaceCurvature)
{
  bool rc = false;
  if (pSurfaceCurvature)
    rc = pSurfaceCurvature->IsSet();
  return rc;
}

RH_C_FUNCTION bool ON_SurfaceCurvature_IsZero(const ON_SurfaceCurvature* pSurfaceCurvature)
{
  bool rc = true;
  if (pSurfaceCurvature)
    rc = pSurfaceCurvature->IsZero();
  return rc;
}

RH_C_FUNCTION bool ON_SurfaceCurvature_IsUnset(const ON_SurfaceCurvature* pSurfaceCurvature)
{
  bool rc = true;
  if (pSurfaceCurvature)
    rc = pSurfaceCurvature->IsUnset();
  return rc;
}

RH_C_FUNCTION bool ON_SurfaceCurvature_IsNan(const ON_SurfaceCurvature* pSurfaceCurvature)
{
  bool rc = true;
  if (pSurfaceCurvature)
    rc = pSurfaceCurvature->IsNan();
  return rc;
}

RH_C_FUNCTION double ON_SurfaceCurvature_Kappa(const ON_SurfaceCurvature* pSurfaceCurvature, int dir)
{
  double rc = ON_UNSET_VALUE;
  if (pSurfaceCurvature)
    rc = (0 == dir) ? pSurfaceCurvature->k1 : pSurfaceCurvature->k2;
  return rc;
}

RH_C_FUNCTION double ON_SurfaceCurvature_GaussianCurvature(const ON_SurfaceCurvature* pSurfaceCurvature)
{
  double rc = ON_UNSET_VALUE;
  if (pSurfaceCurvature)
    rc = pSurfaceCurvature->GaussianCurvature();
  return rc;
}

RH_C_FUNCTION double ON_SurfaceCurvature_MeanCurvature(const ON_SurfaceCurvature* pSurfaceCurvature)
{
  double rc = ON_UNSET_VALUE;
  if (pSurfaceCurvature)
    rc = pSurfaceCurvature->MeanCurvature();
  return rc;
}

RH_C_FUNCTION double ON_SurfaceCurvature_MinimumRadius(const ON_SurfaceCurvature* pSurfaceCurvature)
{
  double rc = ON_UNSET_VALUE;
  if (pSurfaceCurvature)
    rc = pSurfaceCurvature->MinimumRadius();
  return rc;
}

RH_C_FUNCTION double ON_SurfaceCurvature_MaximumRadius(const ON_SurfaceCurvature* pSurfaceCurvature)
{
  double rc = ON_UNSET_VALUE;
  if (pSurfaceCurvature)
    rc = pSurfaceCurvature->MaximumRadius();
  return rc;
}

RH_C_FUNCTION double ON_SurfaceCurvature_KappaValue(const ON_SurfaceCurvature* pSurfaceCurvature, int style)
{
  double rc = ON_UNSET_VALUE;
  if (pSurfaceCurvature)
  {
    ON::curvature_style kappa_style = ON::CurvatureStyle(style);
    rc = pSurfaceCurvature->KappaValue(kappa_style);
  }
  return rc;
}

RH_C_FUNCTION double ON_SurfaceCurvature_MaximumPrincipalCurvature(const ON_SurfaceCurvature* pSurfaceCurvature)
{
  double rc = ON_UNSET_VALUE;
  if (pSurfaceCurvature)
    rc = pSurfaceCurvature->MaximumPrincipalCurvature();
  return rc;
}

RH_C_FUNCTION double ON_SurfaceCurvature_MinimumPrincipalCurvature(const ON_SurfaceCurvature* pSurfaceCurvature)
{
  double rc = ON_UNSET_VALUE;
  if (pSurfaceCurvature)
    rc = pSurfaceCurvature->MinimumPrincipalCurvature();
  return rc;
}

RH_C_FUNCTION ON_SurfaceCurvature* ON_Surface_EvCurvature(
  const ON_Surface* pConstSurface,
  double s, double t, 
  ON_3dPoint* point, 
  ON_3dVector* normal, 
  ON_3dVector* kappa_dir1, 
  ON_3dVector* kappa_dir2
)
{
  ON_SurfaceCurvature* rc = nullptr;
  if (pConstSurface && point && normal && kappa_dir1 && kappa_dir2)
  {
    if (pConstSurface->EvNormal(s, t, *point, *normal))
    {
      ON_3dPoint origin;
      ON_3dVector du, dv, duu, duv, dvv;
      if (pConstSurface->Ev2Der(s, t, origin, du, dv, duu, duv, dvv))
      {
        double gauss, mean, kappa1, kappa2;
        if (ON_EvPrincipalCurvatures(du, dv, duu, duv, dvv, *normal, &gauss, &mean, &kappa1, &kappa2, *kappa_dir1, *kappa_dir2))
        {
          rc = new ON_SurfaceCurvature();
          rc->k1 = kappa1;
          rc->k2 = kappa2;
        }
      }
    }
  }
  return rc;
}


// not currently available in stand alone OpenNURBS build
#if !defined(RHINO3DM_BUILD)

RH_C_FUNCTION bool ON_Surface_GetClosestPoint(const ON_Surface* pConstSurface, ON_3DPOINT_STRUCT test_point, double* s, double* t)
{
  bool rc = false;
  if (pConstSurface && s && t)
  {
    const ON_3dPoint* _test_point = (const ON_3dPoint*)&test_point;

    // 15-May-2026 Dale Fugier, https://mcneel.myjetbrains.com/youtrack/issue/RH-29005
    // ON_RevSurface::GetClosestPoint() does not work (accurately or correctly)
    // if theaxis of revolution and the curve are not co-planar.
    // Work around this until a proper fix is implemented.
    const ON_RevSurface* pConstRevSurface = ON_RevSurface::Cast(pConstSurface);
    if (pConstRevSurface && !pConstRevSurface->AxisAndCurveCoplanar(ON_DEFAULT_ANGLE_TOLERANCE * 0.01))
    {
      ON_NurbsSurface ns;
      if (pConstRevSurface->GetNurbForm(ns))
      {
        double u = ON_UNSET_VALUE, v = ON_UNSET_VALUE;
        rc = ns.GetClosestPoint(*_test_point, &u, &v);
        if (rc)
        {
          pConstRevSurface->GetSurfaceParameterFromNurbFormParameter(u, v, s, t);
          return rc;
        }
      }
    }

    rc = pConstSurface->GetClosestPoint(*_test_point, s, t);
  }
  return rc;
}

RH_C_FUNCTION bool ON_Surface_GetLocalClosestPoint(const ON_Surface* pConstSurface, ON_3DPOINT_STRUCT test_point, double su, double sv, double* s, double* t)
{
  bool rc = false;
  if (pConstSurface && s && t)
  {
    const ON_3dPoint* _test_point = (const ON_3dPoint*)&test_point;
    rc = pConstSurface->GetLocalClosestPoint(*_test_point, su, sv, s, t);
  }
  return rc;
}

#endif

RH_C_FUNCTION ON_NurbsSurface* ON_Surface_GetNurbForm(ON_Surface* pSurface, double tolerance, int* accuracy)
{
  RHCHECK_LICENSE
  ON_NurbsSurface* pNurbForm = nullptr;
  if (pSurface && accuracy)
  {
    pNurbForm = ON_NurbsSurface::New();
    *accuracy = pSurface->GetNurbForm(*pNurbForm, tolerance);

    if (!*accuracy)
    {
      delete pNurbForm;
      pNurbForm = nullptr;
    }
  }

  return pNurbForm;
}


RH_C_FUNCTION bool ON_Surface_TranslateParameter(const ON_Surface* constSurfacePtr, double fromS, double fromT, double* toS, double* toT, bool surfaceParameterFromNurbForm)
{
  RHCHECK_LICENSE
  bool rc = false;
	if (constSurfacePtr && toS && toT)
	{
    if (surfaceParameterFromNurbForm)
    {
      rc = constSurfacePtr->GetSurfaceParameterFromNurbFormParameter(fromS, fromT, toS, toT);
    }
    else
    {
      rc = constSurfacePtr->GetNurbFormParameterFromSurfaceParameter(fromS, fromT, toS, toT);
    }
	}
  return rc;
}

// not currently available in stand alone OpenNURBS build
#if !defined(RHINO3DM_BUILD)

RH_C_FUNCTION ON_Surface* ON_Surface_Offset( const ON_Surface* pConstSurface, double offset, double tolerance)
{
  RHCHECK_LICENSE
  if( pConstSurface )
    return pConstSurface->Offset(offset, tolerance);
  return nullptr;
}

#endif

RH_C_FUNCTION ON_Surface* ON_Surface_Reverse( const ON_Surface* pConstSurface, int direction )
{
  ON_Surface* rc = nullptr;
  if( pConstSurface )
  {
    rc = pConstSurface->DuplicateSurface();
    if( rc )
    {
      if( !rc->Reverse(direction) )
      {
        delete rc;
        rc = nullptr;
      }
    }
  }
  return rc;
}

RH_C_FUNCTION bool ON_Surface_Reverse2( ON_Surface* pSurface, int direction )
{
  if( pSurface )
    return pSurface->Reverse(direction)?true:false;
  return false;
}

RH_C_FUNCTION ON_Surface* ON_Surface_Transpose( const ON_Surface* pConstSurface )
{
  ON_Surface* rc = nullptr;
  if( pConstSurface )
  {
    rc = pConstSurface->DuplicateSurface();
    if( rc )
    {
      if( !rc->Transpose() )
      {
        delete rc;
        rc = nullptr;
      }
    }
  }
  return rc;
}

RH_C_FUNCTION bool ON_Surface_Transpose2( ON_Surface* pSurface )
{
  if( pSurface )
    return pSurface->Transpose()? true: false;
  return false;
}

RH_C_FUNCTION void ON_Surface_Split(const ON_Surface* pConstSurface, int direction, double c, ON_SimpleArray<ON_Surface*>* pSurfaceArray)
{
  if( pConstSurface && pSurfaceArray )
  {
    ON_Surface* pSurf1 = nullptr;
    ON_Surface* pSurf2 = nullptr;
    if( !pConstSurface->Split(direction, c, pSurf1, pSurf2) )
    {
      if( pSurf1 )
        delete pSurf1;
      if( pSurf2 )
        delete pSurf2;
      pSurf1 = nullptr;
      pSurf2 = nullptr;
    }
    if( pSurf1 )
      pSurfaceArray->Append(pSurf1);
    if( pSurf2 )
      pSurfaceArray->Append(pSurf2);
  }
}

RH_C_FUNCTION bool ON_Surface_Evaluate(const ON_Surface* pConstSurface, double u, double v, int numDer, int stride, /*ARRAY*/double* der_array)
{
  RHCHECK_LICENSE
  bool rc = false;
  if( pConstSurface && der_array )
  {
    rc = pConstSurface->Evaluate(u,v,numDer, stride, der_array) ? true:false;
  }
  return rc;
}

RH_C_FUNCTION bool ON_Surface_Extend(ON_Surface* pSurface, int dir, ON_INTERVAL_STRUCT interval)
{
  bool rc = false;
  if (pSurface)
  {
    const ON_Interval* _interval = (const ON_Interval*)&interval;
    rc = pSurface->Extend(dir, *_interval);
  }
  return rc;
}

// move to on_sumsurface.cpp once we have one
RH_C_FUNCTION ON_SumSurface* ON_SumSurface_Create(const ON_Curve* pConstCurveA, const ON_Curve* pConstCurveB)
{
  RHCHECK_LICENSE
  ON_SumSurface* rc = nullptr;
  if( pConstCurveA && pConstCurveB )
  {
    rc = ON_SumSurface::New();
    if( rc )
    {
      if( !rc->Create( *pConstCurveA, *pConstCurveB ) )
      {
        delete rc;
        rc = nullptr;
      }
    }
  }
  return rc;
}

RH_C_FUNCTION ON_SumSurface* ON_SumSurface_Create2(const ON_Curve* pConstCurve, ON_3DVECTOR_STRUCT extrusion_vector)
{
  ON_SumSurface* rc = nullptr;
  if (pConstCurve)
  {
    const ON_3dVector* dir = (const ON_3dVector*)(&extrusion_vector);
    if (!dir->IsZero())
    {
      rc = ON_SumSurface::New();
      if (rc)
      {
        if (!rc->Create(*pConstCurve, *dir))
        {
          delete rc;
          rc = nullptr;
        }
      }
    }
  }
  return rc;
}

RH_C_FUNCTION const ON_Curve* ON_SumSurface_Curve(const ON_SumSurface* pConstSurface, int direction)
{
  if (nullptr != pConstSurface && (0 == direction || 1 == direction))
    return pConstSurface->m_curve[direction];
  return nullptr;
}

RH_C_FUNCTION void ON_SumSurface_BasePoint(const ON_SumSurface* pConstSurface, ON_3dVector* basepoint)
{
  if (nullptr != pConstSurface && nullptr != basepoint)
    *basepoint = pConstSurface->m_basepoint;
}


// not currently available in stand alone OpenNURBS build
#if !defined(RHINO3DM_BUILD)

RH_C_FUNCTION int ON_Surface_ClosestSide( const ON_Surface* pConstSurface, double u, double v )
{
  ON_Surface::ISO edge_index = ON_Surface::not_iso;
  if( pConstSurface )
  {
    // Find the edge that is closest to the test point
    ON_3dPoint pt;
    if( pConstSurface->EvPoint(u,v,pt) )
    {
      double dist = ON_UNSET_VALUE;
      ON_Brep brep;
      ON_Surface* pSrf = pConstSurface->DuplicateSurface();
      if( pSrf && brep.Create(pSrf) )
      {
        for( int i=0; i<brep.m_T.Count(); i++ )
        {
          const ON_BrepEdge* edge = brep.m_T[i].Edge();
          if( edge )
          {
            double t = 0.0;
            if( edge->GetClosestPoint(pt, &t) )
            {
              double d = pt.DistanceTo( edge->PointAt(t) );
              if( dist == ON_UNSET_VALUE || d < dist )
              {
                dist = d;
                edge_index = brep.m_T[i].m_iso;
              }
            }
          }
        }
      }
    }
  }
  return (int)edge_index;
}

#endif

////////////////////////////////////////////////////////////////////////////////////
// Meshing and mass property calculations are not available in stand alone opennurbs

#if !defined(RHINO3DM_BUILD)

RH_C_FUNCTION ON_Mesh* ON_Surface_CreateMesh(const ON_Surface* pConstSurface, const ON_MeshParameters* pConstMeshingParameters)
{
  RHCHECK_LICENSE
  if (nullptr == pConstSurface)
    return nullptr;

  ON_Mesh* rc = nullptr;
  if (pConstMeshingParameters)
    rc = pConstSurface->CreateMesh(*pConstMeshingParameters);
  else
    rc = pConstSurface->CreateMesh(ON_MeshParameters::DefaultMesh);
  return rc;
}

RH_C_FUNCTION ON_MassProperties* ON_Surface_MassProperties(bool bArea, const ON_Surface* pConstSurface, bool bVolume, bool bFirstMoments, bool bSecondMoments, bool bProductMoments, double relativeTolerance, double absoluteTolerance)
{
  RHCHECK_LICENSE
  ON_MassProperties* rc = nullptr;
  if (pConstSurface)
  {
    rc = new ON_MassProperties();
    bool success = bArea ?
      pConstSurface->AreaMassProperties(*rc, bVolume, bFirstMoments, bSecondMoments, bProductMoments, relativeTolerance, absoluteTolerance) :
      pConstSurface->VolumeMassProperties(*rc, bVolume, bFirstMoments, bSecondMoments, bProductMoments, ON_UNSET_POINT, relativeTolerance, absoluteTolerance);
    if (!success)
    {
      delete rc;
      rc = nullptr;
    }
  }
  return rc;
}

#endif
