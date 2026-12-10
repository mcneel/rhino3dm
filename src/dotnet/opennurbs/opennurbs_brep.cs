#if RHINO_SDK
using Rhino.Commands;
#endif
using Rhino.Runtime;
using Rhino.Runtime.InteropWrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Threading;

namespace Rhino.Geometry
{
  /// <summary>Styles used for creating Brep pipes.</summary>
  /// <since>5.0</since>
  public enum PipeCapMode
  {
    /// <summary>No cap.</summary>
    None = 0,
    /// <summary>Caps with planar surface.</summary>
    Flat = 1,
    /// <summary>Caps with hemispherical surface.</summary>
    Round = 2
  }

  /// <summary>
  /// How a deleted edge is re-trimmed by <see cref="Brep.ReplaceEdge"/>. Equivalent
  /// to the options of the ReplaceEdge command.
  /// </summary>
  /// <since>9.0</since>
  public enum BrepReplaceEdgeMethod
  {
    /// <summary>Replace the edge with a straight line across the gap.</summary>
    Line = 0,
    /// <summary>Extend the two adjacent edges until they meet.</summary>
    ExtendSideEdges = 1,
    /// <summary>Replace the edge with a supplied curve.</summary>
    Curve = 2
  }

  /// <summary>
  /// Specifies enumerated constants for all supported loft types.
  /// </summary>
  /// <since>5.0</since>
  public enum LoftType
  {
    /// <summary>
    /// Uses chord-length parameterization in the loft direction.
    /// </summary>
    Normal = 0,
    /// <summary>
    /// The surface is allowed to move away from the original curves to make a smoother surface.
    /// The surface control points are created at the same locations as the control points
    /// of the loft input curves.
    /// </summary>
    Loose = 1,
    /// <summary>
    /// The surface sticks closely to the original curves. Uses square root of chord-length
    /// parameterization in the loft direction.
    /// </summary>
    Tight = 2,
    /// <summary>
    /// The sections between the curves are straight. This is also known as a ruled surface.
    /// </summary>
    Straight = 3,
    /// <summary>
    /// Obsolete, do not use.
    /// </summary>
    [Obsolete]
    Developable = 4,
    /// <summary>
    /// Constructs a uniform loft. The object knot vectors will be uniform.
    /// </summary>
    Uniform = 5
  }

  /// <summary>
  /// Corner types used for creating a tapered extrusion
  /// </summary>
  /// <since>5.1</since>
  public enum ExtrudeCornerType
  {
    /// <summary>No Corner</summary>
    None = 0,
    /// <summary></summary>
    Sharp = 1,
    /// <summary></summary>
    Round = 2,
    /// <summary></summary>
    Smooth = 3,
    /// <summary></summary>
    Chamfer = 4
  }

  /// <summary>
  /// Blend types used for creating filleted Brep edges
  /// </summary>
  /// <since>6.0</since>
  public enum BlendType
  {
    /// <summary>
    /// Creates a ruled surface between brep edges with varying chamfer distances.
    /// </summary>
    Chamfer = 0,
    /// <summary>
    /// Creates a tangent surface between brep edges with varying radius values.
    /// </summary>
    Fillet = 1,
    /// <summary>
    /// Creates a curvature-continuous blend surface between brep edges with varying radius values.
    /// </summary>
    Blend = 2
  }

  /// <summary>
  /// Rail types used for creating filleted Brep edges
  /// </summary>
  /// <since>6.0</since>
  public enum RailType
  {
    /// <summary>
    /// The distance from the edge curves determines the intersection.
    /// </summary>
    DistanceFromEdge = 0,
    /// <summary>
    /// The radius of a rolling ball determines the intersection.
    /// </summary>
    RollingBall = 1,
    /// <summary>
    /// The distance between the edge rails determines the intersection.
    /// </summary>
    DistanceBetweenRails = 2
  }


  /// <summary>
  /// Fillet distances along a BrepEdge
  /// </summary>
  /// <since>8.6</since>
  public class BrepEdgeFilletDistance
  {
    /// <summary>
    /// Construct a fillet distance
    /// </summary>
    /// <param name="edgeParameter">The parameter along the edge where to apply the fillet distance</param>
    /// <param name="filletDistance">The distance to apply</param>
    /// <since>8.7</since>
    public BrepEdgeFilletDistance(double edgeParameter, double filletDistance)
    {
      EdgeParameter = edgeParameter;
      FilletDistance = filletDistance;
    }

    /// <summary>
    /// The parameter along the BrepEdge where to apply a fillet distance (radius)
    /// </summary>
    /// <since>8.7</since>
    public double EdgeParameter { get; }

    /// <summary>
    /// Distance to fillet
    /// </summary>
    /// <since>8.7</since>
    public double FilletDistance { get; }
  }

  /// <summary>
  /// Rebuild types for creating swept surfaces
  /// </summary>
  /// <since>6.16</since>
  public enum SweepRebuild
  {
    /// <summary>
    /// Do not simplify cross section curves.
    /// </summary>
    None = 0,
    /// <summary>
    /// Rebuild cross section curves through points.
    /// </summary>
    Rebuild = 1,
    /// <summary>
    /// Refit cross section curves to tolerance.
    /// </summary>
    Refit = 2
  }

  /// <summary>
  /// Frame types for creating swept surfaces
  /// </summary>
  /// <since>7.0</since>
  public enum SweepFrame
  {
    /// <summary>
    /// The cross-section curve rotates to maintain its angle to the rail throughout the sweep.
    /// </summary>
    Freeform = 0,
    /// <summary>
    /// Specify an axis for calculating the 3-D rotation of the cross-section.
    /// </summary>
    Roadlike = 1,
    /// <summary>
    /// The cross-section rotates to follow the normal of the surface that the rail lies on.
    /// This requires a rail that knows its surface, so pass a BrepEdge or a BrepTrim as the
    /// rail. Any other curve falls back to Freeform.
    /// </summary>
    AlignWithSurface = 2
  }

  /// <summary>
  /// Blend types for creating swept surfaces
  /// </summary>
  /// <since>7.0</since>
  public enum SweepBlend
  {
    /// <summary>
    /// The sweep stays constant at the ends and changes more rapidly in the middle.
    /// </summary>
    Local = 0,
    /// <summary>
    /// The sweep is linearly blended from one end to the other, creating sweeps that taper from one cross-section curve to the other.
    /// </summary>
    Global = 1
  }

  /// <summary>
  /// Miter types for creating swept surfaces
  /// </summary>
  /// <since>7.0</since>
  public enum SweepMiter
  {
    /// <summary>
    /// No mitering
    /// </summary>
    None = 0,
    /// <summary>
    /// If the sweep creates a polysurface with kinks, the component surfaces will be trimmed.
    /// </summary>
    Trimmed = 1,
    /// <summary>
    /// If the sweep creates a polysurface with kinks, the component surfaces will be untrimmed.
    /// </summary>
    Untrimmed = 2,
  }

#if RHINO_SDK

  /// <summary>
  /// The way the surface iso-lines align with the target
  /// </summary>
  /// <since>8.21</since>
  public enum PreserveIsoCurveMethod
  {
    /// <summary>
    /// If the trim is on an iso direction use <see cref="MatchTarget"/>, else use <see cref="Perpendicular"/>
    /// </summary>
    Automatic = 0,

    /// <summary>
    /// The surface tangent will be parallel to the surface derivative in U- or V-direction
    /// </summary>
    MatchTarget = 1,

    /// <summary>
    /// The surface tangent will be perpendicular to the target edge
    /// </summary>
    Perpendicular = 2,

    /// <summary>
    /// The surface tangent will not change
    /// </summary>
    Preserve = 3,
  }


  /// <summary>
  /// Settings for matching a surface edge to other edge(s)
  /// </summary>
  public class MatchSrfSettings
  {

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="match"></param>
    /// <param name="otherEnd"></param>
    /// <since>8.21</since>
    public MatchSrfSettings(Continuity match, Continuity otherEnd)
    {
      if (match == Continuity.None || match == Continuity.Cinfinity_continuous || match == Continuity.Gsmooth_continuous)
        throw new ArgumentException("invalid value", nameof(match));
      if (otherEnd == Continuity.Cinfinity_continuous || otherEnd == Continuity.Gsmooth_continuous)
        throw new ArgumentException("invalid value", nameof(otherEnd));

      Continuity = match;
      OtherEnd = otherEnd;
      Average = false;
      MatchClosestPoints = false;
      RefineMatch = false;
      RefinePositionalTolerance = 0;
      RefineAngleToleranceRadians = 0;
      RefineCurvatureTolerance = 0;
      PreserveIso = PreserveIsoCurveMethod.Automatic;
    }

    /// <summary>
    /// Enable refinement of the surface being edited
    /// </summary>
    /// <param name="enabled">Switch refinement on or off</param>
    /// <param name="positionalTolerance">absolute distance</param>
    /// <param name="angleToleranceRadians">angle between surface normals</param>
    /// <param name="curvatureTolerance">percentage difference in radius of curvature</param>
    /// <since>8.21</since>
    public void EnableRefinement(bool enabled, double positionalTolerance = 0.001,
      double angleToleranceRadians = RhinoMath.DefaultAngleTolerance, double curvatureTolerance = 0.05)
    {
      RefineMatch = enabled;
      RefinePositionalTolerance = Math.Max(RhinoMath.SqrtEpsilon, positionalTolerance);
      RefineAngleToleranceRadians = Math.Max(0, angleToleranceRadians);
      RefineCurvatureTolerance = Math.Max(0, curvatureTolerance);
    }

    /// <summary>
    /// Match the shape of the edge being edited to the target edge
    /// <see cref="Continuity.C0_continuous"/>: edge position only
    /// <see cref="Continuity.G1_continuous"/>: edge position and tangency
    /// <see cref="Continuity.G2_continuous"/>: edge position, tangency and curvature
    /// </summary>
    /// <since>8.21</since>
    public Continuity Continuity { get; private set; }

    /// <summary>
    /// Maintain the shape of the edge opposite the one being edited
    /// <see cref="Continuity.None"/>: opposite edge is free to change
    /// <see cref="Continuity.C0_continuous"/>: opposite edge position only
    /// <see cref="Continuity.G1_continuous"/>: opposite edge position and tangency
    /// <see cref="Continuity.G2_continuous"/>: opposite edge position, tangency and curvature
    /// </summary>
    /// <since>8.21</since>
    public Continuity OtherEnd { get; private set; }

    /// <summary>
    /// If true, change both surfaces
    /// </summary>
    /// <since>8.21</since>
    public bool Average { get; set; }

    /// <summary>
    /// Match the edge to the closest points on the target edge
    /// </summary>
    /// <since>8.21</since>
    public bool MatchClosestPoints { get; set; }

    /// <summary>
    /// Add control point rows to the surface if necessary
    /// </summary>
    /// <since>8.21</since>
    public bool RefineMatch { get; private set; }

    /// <summary>
    /// Absolute distance tolerance for refinement
    /// </summary>
    /// <since>8.21</since>
    public double RefinePositionalTolerance { get; private set; }

    /// <summary>
    /// Angle between surface normals during refinement
    /// </summary>
    /// <since>8.21</since>
    public double RefineAngleToleranceRadians { get; private set; }
    /// <summary>
    /// Percentage radius of curvature difference during refinement
    /// </summary>
    /// <since>8.21</since>
    public double RefineCurvatureTolerance { get; private set; }

    /// <summary>
    /// The way the surface iso-lines align with the target
    /// </summary>
    /// <since>8.21</since>
    public PreserveIsoCurveMethod PreserveIso { get; set; }

    /// <summary>
    /// Reverse the direction of the edge to match. 
    /// </summary>
    /// <since>8.21</since>
    public bool ReverseMatchDirection { get; set; }

    /// <summary>
    /// Reverse the direction of the target for the averaged edge.
    /// </summary>
    /// <since>8.21</since>
    public bool ReverseAverageTargetDirection { get; set; }
  }

#endif

  /// <summary>
  /// Boundary Representation. A surface or polysurface along with trim curve information.
  /// </summary>
  [Serializable]
  public class Brep : GeometryBase
  {

    #region statics
    /// <summary>
    /// Attempts to convert a generic Geometry object into a Brep.
    /// </summary>
    /// <param name="geometry">Geometry to convert, not all types of GeometryBase can be represented by BReps.</param>
    /// <returns>Brep if a brep form could be created or null if this is not possible. If geometry was of type Brep to 
    /// begin with, the same object is returned, i.e. it is not duplicated.</returns>
    /// <since>5.0</since>
    public static Brep TryConvertBrep(GeometryBase geometry)
    {
      if (null == geometry)
        return null;

      var brep = geometry as Brep;
      // special case for Breps in an attempt to not be creating copies willy-nilly
      if (brep != null && brep.IsDocumentControlled)
      {
        return brep;
      }

      IntPtr ptr = geometry.ConstPointer();
      IntPtr ptr_newbrep = UnsafeNativeMethods.ON_Geometry_BrepForm(ptr);
      GC.KeepAlive(geometry);
      return IntPtr.Zero == ptr_newbrep ? null : new Brep(ptr_newbrep, null);
    }

#if RHINO_SDK

    /// <summary>
    /// Verifies a Brep is in the form of a solid box.
    /// </summary>
    /// <returns>true if the Brep is a solid box, false otherwise.</returns>
    /// <since>7.10</since>
    [ConstOperation]
    public bool IsBox()
    {
      return IsBox(RhinoMath.ZeroTolerance);
    }

    /// <summary>
    /// Verifies a Brep is in the form of a solid box.
    /// </summary>
    /// <param name="tolerance">The tolerance used to determine if faces are planar and to compare face normals.</param>
    /// <returns>true if the Brep is a solid box, false otherwise.</returns>
    /// <since>7.10</since>
    [ConstOperation]
    public bool IsBox(double tolerance)
    {
      IntPtr ptr_const_this = ConstPointer();
      bool rc = UnsafeNativeMethods.RHC_RhinoIsBrepBox(ptr_const_this, tolerance);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>Determines if the Brep is a portion of an extrusion within RhinoMath.ZeroTolerance.</summary>
    /// <returns>true if the Brep is an extrusion.</returns>
    /// <since>9.0</since>
    [ConstOperation]
    public bool IsExtrusion()
    {
      return IsExtrusion(RhinoMath.ZeroTolerance);
    }
    /// <summary>Determines if the Brep is a portion of an extrusion within a given tolerance.</summary>
    /// <param name="tolerance">tolerance to use when checking.</param>
    /// <returns>true if the Brep is an extrusion.</returns>
    /// <since>9.0</since>
    [ConstOperation]
    public bool IsExtrusion(double tolerance)
    {
      IntPtr pThis = ConstPointer();
      bool rc = UnsafeNativeMethods.ON_Brep_IsExtrusion(pThis, IntPtr.Zero, tolerance, false);
      GC.KeepAlive(this);
      return rc;
    }
    /// <summary>Tests a Brep to see if it is an extrusion within RhinoMath.ZeroTolerance and returns the extrusion.</summary>
    /// <param name="extrusion">On success, the extrusion parameters are filled in.</param>
    /// <returns>true if the Brep is an extrusion.</returns>
    /// <since>9.0</since>
    [ConstOperation]
    public bool TryGetExtrusion(out Extrusion extrusion)
    {
      return TryGetExtrusion(out extrusion, RhinoMath.ZeroTolerance);
    }
    /// <summary>Tests a Brep to see if it is an extrusion and returns the extrusion.</summary>
    /// <param name="extrusion">On success, the extrusion parameters are filled in.</param>
    /// <param name="tolerance">tolerance to use when checking.</param>
    /// <returns>true if the Brep is a portion of an extrusion.</returns>
    /// <since>9.0</since>
    [ConstOperation]
    public bool TryGetExtrusion(out Extrusion extrusion, double tolerance)
    {
      extrusion = new Extrusion();
      IntPtr pThis = ConstPointer();
      bool rc = UnsafeNativeMethods.ON_Brep_IsExtrusion(pThis, extrusion.NonConstPointer(), tolerance, true);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// Change the seam of a closed trimmed surface.
    /// </summary>
    /// <param name="face">A Brep face with a closed underlying surface.</param>
    /// <param name="direction">The parameter direction (0 = U, 1 = V). The face's underlying surface must be closed in this direction.</param>
    /// <param name="parameter">The parameter at which to place the seam.</param>
    /// <param name="tolerance">Tolerance used to cut up surface.</param>
    /// <returns>A new Brep that has the same geometry as the face with a relocated seam if successful, or null on failure.</returns>
    /// <since>6.4</since>
    public static Brep ChangeSeam(BrepFace face, int direction, double parameter, double tolerance)
    {
      IntPtr ptr_const_face = face.ConstPointer();
      IntPtr ptr = UnsafeNativeMethods.RHC_RhinoChangeSeam(ptr_const_face, direction, parameter, tolerance);
      GC.KeepAlive(face);
      return IntPtr.Zero == ptr ? null : new Brep(ptr, null);
    }

    /// <summary>
    /// Copy all trims from a Brep face onto a surface.
    /// </summary>
    /// <param name="trimSource">Brep face which defines the trimming curves.</param>
    /// <param name="surfaceSource">The surface to trim.</param>
    /// <param name="tolerance">Tolerance to use for rebuilding 3D trim curves.</param>
    /// <returns>A brep with the shape of surfaceSource and the trims of trimSource or null on failure.</returns>
    /// <since>5.0</since>
    public static Brep CopyTrimCurves(BrepFace trimSource, Surface surfaceSource, double tolerance)
    {
      IntPtr ptr_const_face = trimSource.ConstPointer();
      IntPtr ptr_const_surface = surfaceSource.ConstPointer();

      IntPtr ptr = UnsafeNativeMethods.ON_Brep_CopyTrims(ptr_const_face, ptr_const_surface, tolerance);
      Runtime.CommonObject.GcProtect(trimSource, surfaceSource);
      return IntPtr.Zero == ptr ? null : new Brep(ptr, null);
    }

    /// <summary>
    /// Creates a brep representation of the sphere with two similar trimmed NURBS surfaces, and no singularities.
    /// </summary>
    /// <param name="center">The center of the sphere.</param>
    /// <param name="radius">The radius of the sphere.</param>
    /// <param name="tolerance">
    /// Used in computing 2d trimming curves. If &gt;= 0.0, then the max of 
    /// ON_0.0001 * radius and RhinoMath.ZeroTolerance will be used.
    /// </param>
    /// <returns>A new brep, or null on error.</returns>
    /// <since>6.0</since>
    public static Brep CreateBaseballSphere(Point3d center, double radius, double tolerance)
    {
      IntPtr ptr = UnsafeNativeMethods.RHC_RhinoBrepBaseballSphere(center, radius, tolerance);
      return IntPtr.Zero == ptr ? null : new Brep(ptr, null);
    }

    /// <summary>
    /// Creates a single developable surface between two curves.
    /// </summary>
    /// <param name="crv0">The first rail curve.</param>
    /// <param name="crv1">The second rail curve.</param>
    /// <param name="reverse0">Reverse the first rail curve.</param>
    /// <param name="reverse1">Reverse the second rail curve</param>
    /// <param name="density">The number of rulings across the surface.</param>
    /// <returns>The output Breps if successful, otherwise an empty array.</returns>
    /// <since>6.10</since>
    public static Brep[] CreateDevelopableLoft(Curve crv0, Curve crv1, bool reverse0, bool reverse1, int density)
    {
      if (null == crv0) throw new ArgumentNullException(nameof(crv0));
      if (null == crv1) throw new ArgumentNullException(nameof(crv1));

      var rc = new Brep[0];

      var rail0 = crv0.ToNurbsCurve();
      var rail1 = crv1.ToNurbsCurve();
      if (null == rail0 || null == rail1)
        return rc;

      if (reverse0) rail0.Reverse();
      if (reverse1) rail1.Reverse();

      if (density < 2)
      {
        // A made-up guess at how to get a reasonable density
        var guess = rail0.Points.Count > rail1.Points.Count
          ? rail0.Points.Count / rail0.Order + 3
          : rail1.Points.Count / rail1.Order + 3;
        density = guess;
      }

      var params0 = rail0.DivideByCount(density, true);
      var params1 = rail1.DivideByCount(density, true);
      if (params0.Length != params1.Length)
        return rc;

      var rulings = new List<Point2d>();
      for (var i = 0; i < params0.Length; i++)
        rulings.Add(new Point2d(params0[i], params1[i]));

      IEnumerable<Point2d> temp = rulings;
      if (!DevelopableSrf.UntwistRulings(rail0, rail1, ref temp))
        return rc;

      rulings = temp.ToList();

      var shapes = new List<Curve>();
      for (var i = 0; i < rulings.Count; i++)
      {
        var pt0 = rail0.PointAt(rulings[i].X);
        var pt1 = rail1.PointAt(rulings[i].Y);
        shapes.Add(new LineCurve(pt0, pt1));
      }

      return Brep.CreateFromSweep(rail0, rail1, shapes, rail0.IsClosed && rail1.IsClosed, 0.01);
    }

    /// <summary>
    /// Creates a single developable surface between two curves.
    /// </summary>
    /// <param name="rail0">The first rail curve.</param>
    /// <param name="rail1">The second rail curve.</param>
    /// <param name="fixedRulings">
    /// Rulings define lines across the surface that define the straight sections on the developable surface,
    /// where rulings[i].X = parameter on first rail curve, and rulings[i].Y = parameter on second rail curve.
    /// Note, rulings will be automatically adjusted to minimum twist.
    /// </param>
    /// <returns>The output Breps if successful, otherwise an empty array.</returns>
    /// <since>6.10</since>
    public static Brep[] CreateDevelopableLoft(NurbsCurve rail0, NurbsCurve rail1, IEnumerable<Point2d> fixedRulings)
    {
      if (null == rail0) throw new ArgumentNullException(nameof(rail0));
      if (null == rail1) throw new ArgumentNullException(nameof(rail1));
      if (null == fixedRulings) throw new ArgumentNullException(nameof(fixedRulings));

      var rc = new Brep[0];

      var rulings = fixedRulings.ToList();
      if (rulings.Count < 3)
        return rc;

      IEnumerable<Point2d> temp = rulings;
      if (!DevelopableSrf.UntwistRulings(rail0, rail1, ref temp))
        return rc;

      rulings = temp.ToList();

      var shapes = new List<Curve>();
      for (var i = 0; i < rulings.Count; i++)
      {
        var pt0 = rail0.PointAt(rulings[i].X);
        var pt1 = rail1.PointAt(rulings[i].Y);
        shapes.Add(new LineCurve(pt0, pt1));
      }

      return Brep.CreateFromSweep(rail0, rail1, shapes, rail0.IsClosed && rail1.IsClosed, 0.01);
    }

    /// <summary>
    /// Takes a surface and a set of all 3D curves that define a single trimmed surface,
    /// and splits the surface with the curves, keeping the piece that uses all of the curves.
    /// </summary>
    /// <param name="surface">The surface.</param>
    /// <param name="curves">The curves.</param>
    /// <param name="useEdgeCurves">
    /// The 2D trimming curves are made by pulling back the 3D curves using the fitting tolerance.  
    /// If useEdgeCurves is true, the input 3D curves will be used as the edge curves in the result. 
    /// Otherwise, the edges will come from pushing up the 2D pullbacks.
    /// </param>
    /// <param name="tolerance">
    /// The fitting tolerance. 
    /// When in doubt, use the document's model absolute tolerance.
    /// </param>
    /// <returns>
    /// The resulting Breps is successful, otherwise an empty array.
    /// Note, you may want to join the results into a single Brep.
    /// </returns>
    /// <remarks>
    /// This function is useful when importing non-3dm files with questionable geometry.
    /// It is also a good way to quickly create a trimmed surface that has multiple inner boundaries without having to call split or trim and then select all of the pieces to throw away.
    /// If the surface is closed, an attempt will be made to move seams so that they avoid the curves. 
    /// If that cannot be done, the result may have more than one face.
    /// If the surface is closed in both directions, it is possible that the split will result in two faces that use all of the input curves.
    /// In this case all curves must be oriented counter-clockwise, with respect to the surface normal, around the desired result.
    /// The surface may be extended if it is not large enough to contain the curves.
    /// Noisy singularities will be repaired when possible.
    /// </remarks>
    /// <exception cref="ArgumentNullException"></exception>
    /// <since>8.0</since>
    public static Brep[] CutUpSurface(Surface surface, IEnumerable<Curve> curves, bool useEdgeCurves, double tolerance)
    {
      if (null == surface)
        throw new ArgumentNullException(nameof(surface));

      using (var brepArray = new SimpleArrayBrepPointer())
      using (var curveArray = new SimpleArrayCurvePointer(curves))
      {
        IntPtr ptr_surface = surface.ConstPointer();
        IntPtr ptr_curves = curveArray.ConstPointer();
        IntPtr ptr_breps = brepArray.NonConstPointer();
        bool rc = UnsafeNativeMethods.TLC_CutUpSurfaceMulti(ptr_surface, ptr_curves, useEdgeCurves, tolerance, ptr_breps);
        GC.KeepAlive(surface);
        return rc ? brepArray.ToNonConstArray() : new Brep[0];
      }
    }

    /// <summary>
    /// Extends Faces to meet and trims the faces to each other. If input faces intersect without extending, the selection point indicates the side to keep
    /// </summary>
    /// <param name="Face0">[in] first face to connect</param>
    /// <param name="f0_sel_pt">selection point on first face near the edge to extend.</param>
    /// <param name="Face1">[in] second surface</param>
    /// <param name="f1_sel_pt">selection point on second face near the edge to extend.</param>
    /// <param name="tol">[in] tolerance used for intersecting faces and simplifing extension curve</param>
    /// <param name="angleTol">[in] angle tolerance in radians used for simplifying extendsion curve</param>
    /// <param name="outBrep0">[out] first face extended and trimmed to connect with the second face</param>
    /// <param name="outBrep1">[out] second face extended and trimmed to connect with the first face</param>
    /// <returns>true if valid connection found</returns>
    /// <since>8.9</since>
    public static bool ExtendBrepFacesToConnect(BrepFace Face0, Point3d f0_sel_pt, BrepFace Face1, Point3d f1_sel_pt, double tol, double angleTol, out Brep outBrep0, out Brep outBrep1)
    {
      IntPtr pFace0 = Face0.ConstPointer();
      IntPtr pFace1 = Face1.ConstPointer();
      IntPtr pOutBrep0 = IntPtr.Zero;
      IntPtr pOutBrep1 = IntPtr.Zero;

      bool rc = UnsafeNativeMethods.RHC_RhinoExtendBrepFacesToConnect1(pFace0, f0_sel_pt, pFace1, f1_sel_pt, tol, angleTol, ref pOutBrep0, ref pOutBrep1);
      outBrep0 = IntPtr.Zero == pOutBrep0 ? null : new Brep(pOutBrep0, null);
      outBrep1 = IntPtr.Zero == pOutBrep1 ? null : new Brep(pOutBrep1, null);
      GC.KeepAlive(Face0);
      GC.KeepAlive(Face1);
      return rc;
    }

    /// <summary>
    /// Extends Faces to meet and trims the faces to each other. If input faces intersect without extending, the selection point indicates the side to keep
    /// </summary>
    /// <param name="Face0">[in] first face to connect</param>
    /// <param name="edgeIndex0">[in] edge to extend.</param>
    /// <param name="Face1">[in] second surface</param>
    /// <param name="edgeIndex1">[in] edge to extend.</param>
    /// <param name="tol">[in] tolerance used for intersecting faces and simplifing extension curve</param>
    /// <param name="angleTol">[in] angle tolerance in radians used for simplifying extendsion curve</param>
    /// <param name="outBrep0">[out] first face extended and trimmed to connect with the second face</param>
    /// <param name="outBrep1">[out] second face extended and trimmed to connect with the first face</param>
    /// <returns>true if valid connection found</returns>
    /// <since>8.9</since>
    public static bool ExtendBrepFacesToConnect(BrepFace Face0, int edgeIndex0, BrepFace Face1, int edgeIndex1, double tol, double angleTol, out Brep outBrep0, out Brep outBrep1)
    {
      IntPtr pFace0 = Face0.ConstPointer();
      IntPtr pFace1 = Face1.ConstPointer();
      IntPtr pOutBrep0 = IntPtr.Zero;
      IntPtr pOutBrep1 = IntPtr.Zero;

      bool rc = UnsafeNativeMethods.RHC_RhinoExtendBrepFacesToConnect2(pFace0, edgeIndex0, pFace1, edgeIndex1, tol, angleTol, ref pOutBrep0, ref pOutBrep1);
      outBrep0 = IntPtr.Zero == pOutBrep0 ? null : new Brep(pOutBrep0, null);
      outBrep1 = IntPtr.Zero == pOutBrep1 ? null : new Brep(pOutBrep1, null);
      GC.KeepAlive(Face0);
      GC.KeepAlive(Face1);
      return rc;
    }

#endif

    /// <summary>
    /// Create a brep representation of a mesh
    /// </summary>
    /// <param name="mesh"></param>
    /// <param name="trimmedTriangles">
    /// if true, triangles in the mesh will be represented by trimmed planes in
    /// the brep. If false, triangles in the mesh will be represented by
    /// untrimmed singular bilinear NURBS surfaces in the brep.
    /// </param>
    /// <returns></returns>
    /// <since>5.1</since>
    public static Brep CreateFromMesh(Mesh mesh, bool trimmedTriangles)
    {
      IntPtr ptr_const_mesh = mesh.ConstPointer();
      IntPtr ptr_newbrep = UnsafeNativeMethods.ONC_BrepFromMesh(ptr_const_mesh, trimmedTriangles);
      GC.KeepAlive(mesh);
      return CreateGeometryHelper(ptr_newbrep, null) as Brep;
    }

    /// <summary>
    /// Constructs new brep that matches a bounding box.
    /// </summary>
    /// <param name="box">A box to use for creation.</param>
    /// <returns>A new brep; or null on failure.</returns>
    /// <example>
    /// <code source='examples\vbnet\ex_curvebrepbox.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_curvebrepbox.cs' lang='cs'/>
    /// <code source='examples\py\ex_curvebrepbox.py' lang='py'/>
    /// </example>
    /// <since>5.0</since>
    public static Brep CreateFromBox(BoundingBox box)
    {
      IntPtr ptr = UnsafeNativeMethods.ON_Brep_FromBox(box.Min, box.Max);
      return IntPtr.Zero == ptr ? null : new Brep(ptr, null);
    }

    /// <summary>
    /// Constructs new brep that matches an aligned box.
    /// </summary>
    /// <param name="box">Box to match.</param>
    /// <returns>A Brep with 6 faces that is similar to the Box.</returns>
    /// <since>5.0</since>
    public static Brep CreateFromBox(Box box)
    {
      return CreateFromBox(box.GetCorners());
    }
    /// <summary>
    /// Constructs new brep from 8 corner points.
    /// </summary>
    /// <param name="corners">
    /// 8 points defining the box corners arranged as the vN labels indicate.
    /// <code language="none">
    /// v7_______e6____v6
    /// |\             |\
    /// | e7           | e5
    /// |  \ ______e4_____\
    /// e11 v4         |   v5
    /// |   |        e10   |
    /// |   |          |   |
    /// v3--|---e2----v2   e9
    ///  \  e8          \  |
    ///  e3 |            e1|
    ///    \|             \|
    ///     v0_____e0______v1
    /// </code>
    /// </param>
    /// <returns>A new brep, or null on error.</returns>
    /// <since>5.0</since>
    public static Brep CreateFromBox(IEnumerable<Point3d> corners)
    {
      var box_corners = new Point3d[8];
      if (corners == null) { return null; }

      int i = 0;
      foreach (Point3d p in corners)
      {
        box_corners[i] = p;
        i++;
        if (8 == i) { break; }
      }

      if (i < 8) { return null; }

      IntPtr ptr = UnsafeNativeMethods.ON_Brep_FromBox2(box_corners);
      return IntPtr.Zero == ptr ? null : new Brep(ptr, null);
    }

    /// <summary>
    /// Constructs a Brep definition of a cylinder.
    /// </summary>
    /// <param name="cylinder">cylinder.IsFinite() must be true.</param>
    /// <param name="capBottom">if true end at cylinder.m_height[0] should be capped.</param>
    /// <param name="capTop">if true end at cylinder.m_height[1] should be capped.</param>
    /// <returns>
    /// A Brep representation of the cylinder with a single face for the cylinder,
    /// an edge along the cylinder seam, and vertices at the bottom and top ends of this
    /// seam edge. The optional bottom/top caps are single faces with one circular edge
    /// starting and ending at the bottom/top vertex.
    /// </returns>
    /// <since>5.0</since>
    public static Brep CreateFromCylinder(Cylinder cylinder, bool capBottom, bool capTop)
    {
      IntPtr ptr = UnsafeNativeMethods.ON_Brep_FromCylinder(ref cylinder, capBottom, capTop);
      return IntPtr.Zero == ptr ? null : new Brep(ptr, null);
    }

    /// <summary>
    /// Constructs a Brep definition of a torus.
    /// </summary>
    /// <param name="torus">The torus.</param>
    /// <returns>A Brep representation of the torus if successful, null otherwise.</returns>
    /// <since>8.1</since>
    public static Brep CreateFromTorus(Torus torus)
    {
      IntPtr ptr = UnsafeNativeMethods.ON_Brep_FromTorus(ref torus);
      return IntPtr.Zero == ptr ? null : new Brep(ptr, null);
    }

    /// <summary>
    /// Constructs a Brep definition of a sphere.
    /// </summary>
    /// <param name="sphere">The input sphere provides the orienting plane and radius.</param>
    /// <returns>A Brep if successful, null on error.</returns>
    /// <since>5.0</since>
    public static Brep CreateFromSphere(Sphere sphere)
    {
      IntPtr ptr = UnsafeNativeMethods.ON_Brep_FromSphere(ref sphere);
      return IntPtr.Zero == ptr ? null : new Brep(ptr, null);
    }

    /// <summary>
    /// Constructs a Brep definition of a quad sphere.
    /// </summary>
    /// <param name="sphere">The input sphere provides the orienting plane and radius.</param>
    /// <returns>A Brep if successful, null on error.</returns>
    /// <since>6.0</since>
    public static Brep CreateQuadSphere(Sphere sphere)
    {
      IntPtr ptr = UnsafeNativeMethods.ON_Brep_CreateQuadSphere(ref sphere);
      return IntPtr.Zero == ptr ? null : new Brep(ptr, null);
    }

    /// <summary>
    /// Constructs a Brep representation of the cone with a single
    /// face for the cone, an edge along the cone seam, 
    /// and vertices at the base and apex ends of this seam edge.
    /// The optional cap is a single face with one circular edge 
    /// starting and ending at the base vertex.
    /// </summary>
    /// <param name="cone">A cone value.</param>
    /// <param name="capBottom">if true the base of the cone should be capped.</param>
    /// <returns>A Brep if successful, null on error.</returns>
    /// <since>5.0</since>
    public static Brep CreateFromCone(Cone cone, bool capBottom)
    {
      IntPtr ptr = UnsafeNativeMethods.ONC_ON_BrepCone(ref cone, capBottom);
      return IntPtr.Zero == ptr ? null : new Brep(ptr, null);
    }

    /// <summary>
    /// Constructs a brep form of a surface of revolution.
    /// </summary>
    /// <param name="surface">The surface of revolution.</param>
    /// <param name="capStart">
    /// if true, the start of the revolute is not on the axis of revolution,
    /// and the surface of revolution is closed, then a circular cap will be
    /// added to close of the hole at the start of the revolute.
    /// </param>
    /// <param name="capEnd">
    /// if true, the end of the revolute is not on the axis of revolution,
    /// and the surface of revolution is closed, then a circular cap will be
    /// added to close of the hole at the end of the revolute.
    /// </param>
    /// <returns>A Brep if successful, null on error.</returns>
    /// <example>
    /// <code source='examples\vbnet\ex_addtruncatedcone.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_addtruncatedcone.cs' lang='cs'/>
    /// <code source='examples\py\ex_addtruncatedcone.py' lang='py'/>
    /// </example>
    /// <since>5.0</since>
    public static Brep CreateFromRevSurface(RevSurface surface, bool capStart, bool capEnd)
    {
      IntPtr ptr_const_surface = surface.ConstPointer();
      IntPtr ptr = UnsafeNativeMethods.ONC_ON_BrepRevSurface(ptr_const_surface, capStart, capEnd);
      GC.KeepAlive(surface);
      return IntPtr.Zero == ptr ? null : new Brep(ptr, null);
    }

    /// <summary>
    /// Constructs a Brep from a surface. The resulting Brep has an outer boundary made
    /// from four trims. The trims are ordered so that they run along the south, east,
    /// north, and then west side of the surface's parameter space.
    /// </summary>
    /// <param name="surface">A surface to convert.</param>
    /// <returns>Resulting brep or null on failure.</returns>
    /// <since>5.0</since>
    public static Brep CreateFromSurface(Surface surface)
    {
      if (null == surface)
        return null;
      IntPtr ptr_const_surface = surface.ConstPointer();
      IntPtr ptr_newbrep = UnsafeNativeMethods.ON_Brep_FromSurface(ptr_const_surface);
      GC.KeepAlive(surface);
      return IntPtr.Zero == ptr_newbrep ? null : new Brep(ptr_newbrep, null);
    }

    /// <summary>
    /// Create a Brep trimmed plane.
    /// </summary>
    /// <param name="plane">Plane that will be trimmed.</param>
    /// <param name="curve">A simple (no self intersections) closed curve that defines the outer boundary of the trimmed plane.</param>
    /// <returns>Resulting brep or null on failure.</returns>
    /// <since>6.0</since>
    public static Brep CreateTrimmedPlane(Plane plane, Curve curve)
    {
      return CreateTrimmedPlane(plane, new[] { curve });
    }

    /// <summary>
    /// Create a Brep trimmed plane.
    /// </summary>
    /// <param name="plane">Plane that will be trimmed.</param>
    /// <param name="curves">A list of curves that form a simple (no self intersections) closed curve that defines the outer boundary of the trimmed plane.</param>
    /// <returns>Resulting brep or null on failure.</returns>
    /// <since>6.0</since>
    public static Brep CreateTrimmedPlane(Plane plane, IEnumerable<Curve> curves)
    {
      using (var crvs = new SimpleArrayCurvePointer(curves))
      {
        IntPtr ptr_const_curves = crvs.ConstPointer();
        IntPtr ptr_newbrep = UnsafeNativeMethods.ON_Brep_TrimmedPlane(ref plane, ptr_const_curves);
        GC.KeepAlive(curves);
        return IntPtr.Zero == ptr_newbrep ? null : new Brep(ptr_newbrep, null);
      }
    }

#if RHINO_SDK

    /// <summary>
    /// Constructs a set of planar breps as outlines by the loops.
    /// </summary>
    /// <param name="inputLoops">Curve loops that delineate the planar boundaries.</param>
    /// <returns>An array of Planar Breps.</returns>
    /// <since>5.0</since>
    /// <deprecated>6.0</deprecated>
    [Obsolete("Use version that takes tolerance as input")]
    public static Brep[] CreatePlanarBreps(IEnumerable<Curve> inputLoops)
    {
      double tolerance, angle_tol;
      RhinoDoc.ActiveDocTolerances(out tolerance, out angle_tol);
      return CreatePlanarBreps(inputLoops, tolerance);
    }

    /// <summary>
    /// Constructs a set of planar breps as outlines by the loops.
    /// </summary>
    /// <param name="inputLoops">Curve loops that delineate the planar boundaries.</param>
    /// <param name="tolerance"></param>
    /// <returns>An array of Planar Breps.</returns>
    /// <since>6.0</since>
    public static Brep[] CreatePlanarBreps(IEnumerable<Curve> inputLoops, double tolerance)
    {
      if (null == inputLoops)
        return null;
      var crvs = new Rhino.Collections.CurveList(inputLoops);
      return CreatePlanarBreps(crvs, tolerance);
    }

    /// <summary>
    /// Constructs a set of planar breps as outlines by the loops.
    /// </summary>
    /// <param name="inputLoop">A curve that should form the boundaries of the surfaces or polysurfaces.</param>
    /// <returns>An array of Planar Breps.</returns>
    /// <since>5.0</since>
    /// <deprecated>6.0</deprecated>
    [Obsolete("Use version that takes tolerance as input")]
    public static Brep[] CreatePlanarBreps(Curve inputLoop)
    {
      double tolerance, angle_tol;
      RhinoDoc.ActiveDocTolerances(out tolerance, out angle_tol);
      return CreatePlanarBreps(inputLoop, tolerance);
    }

    /// <summary>
    /// Constructs a set of planar breps as outlines by the loops.
    /// </summary>
    /// <param name="inputLoop">A curve that should form the boundaries of the surfaces or polysurfaces.</param>
    /// <param name="tolerance"></param>
    /// <returns>An array of Planar Breps.</returns>
    /// <since>6.0</since>
    public static Brep[] CreatePlanarBreps(Curve inputLoop, double tolerance)
    {
      if (null == inputLoop)
        return null;
      var crvs = new Rhino.Collections.CurveList { inputLoop };
      return CreatePlanarBreps(crvs, tolerance);
    }

    /// <summary>
    /// Constructs a set of planar Breps as outlines by the loops, reporting which input
    /// curves bounded each Brep.
    /// </summary>
    /// <param name="inputLoops">Curve loops that delineate the planar boundaries.</param>
    /// <param name="tolerance">Tolerance to use when sorting and building the loops.</param>
    /// <param name="indexMap">
    /// One entry per returned Brep, in the same order. Entry i lists, ascending, the
    /// positions in <paramref name="inputLoops"/> of the curves sorted onto Brep i.
    /// Null when this method returns null.
    /// </param>
    /// <returns>An array of planar Breps, or null on failure.</returns>
    /// <remarks>
    /// A curve that closes an outer loop and a curve that closes a hole in the same face are
    /// both listed for that face, and a hole rejected while the Brep is built still leaves
    /// its curves listed.
    ///
    /// The entries are not a partition of <paramref name="inputLoops"/>. A self-intersecting
    /// input is split into regions, and a curve bounding several of them is listed for each.
    /// A curve the merge dropped, one sorted onto no face, and one whose face failed to
    /// produce a valid Brep are listed nowhere.
    ///
    /// A null element in <paramref name="inputLoops"/> throws <see cref="ArgumentException"/>,
    /// because the reported indices are positions in that sequence. The other
    /// CreatePlanarBreps overloads drop nulls silently and renumber what follows.
    /// </remarks>
    public static Brep[] CreatePlanarBrepsWithIndexMap(IEnumerable<Curve> inputLoops, double tolerance, out int[][] indexMap)
    {
      if (null == inputLoops)
        throw new ArgumentNullException(nameof(inputLoops));

      var loops = new List<Curve>(inputLoops);
      if (loops.Contains(null))
        throw new ArgumentException("Curve list may not contain nulls.", nameof(inputLoops));

      using (var crvs = new SimpleArrayCurvePointer(loops))
      using (var breps = new SimpleArrayBrepPointer())
      using (var output_key = new SimpleArrayInt())
      {
        IntPtr ptr_const_inputloops = crvs.ConstPointer();
        IntPtr ptr_breps = breps.NonConstPointer();
        IntPtr ptr_output_key = output_key.NonConstPointer();
        int brep_count = UnsafeNativeMethods.RHC_RhinoMakePlanarBreps2(ptr_const_inputloops, ptr_breps, tolerance, ptr_output_key);
        GC.KeepAlive(loops);
        if (brep_count < 1)
        {
          indexMap = null;
          return null;
        }

        Brep[] rc = breps.ToNonConstArray();

        // Convert flat array, delimited with -1, to jagged array. A Brep no curve was
        // credited to gives an empty entry, so the two arrays stay aligned.
        var map = new List<int[]>(rc.Length);
        var current = new List<int>();
        foreach (int k in output_key.ToArray())
        {
          if (k >= 0)
            current.Add(k);
          else
          {
            map.Add(current.ToArray());
            current.Clear();
          }
        }
        // The wrapper terminates every entry, so this only runs if it ever stops doing so.
        // Without it the last entry would be dropped and then padded back as an empty one,
        // which reads as a Brep no curve was credited to.
        if (current.Count > 0)
          map.Add(current.ToArray());
        while (map.Count < rc.Length)
          map.Add(new int[0]);

        indexMap = map.ToArray();
        return rc;
      }
    }

    /// <summary>
    /// Constructs a Brep using the trimming information of a brep face and a surface. 
    /// Surface must be roughly the same shape and in the same location as the trimming brep face.
    /// </summary>
    /// <param name="trimSource">BrepFace which contains trimmingSource brep.</param>
    /// <param name="surfaceSource">Surface that trims of BrepFace will be applied to.</param>
    /// <returns>A brep with the shape of surfaceSource and the trims of trimSource or null on failure.</returns>
    /// <since>5.0</since>
    /// <deprecated>6.0</deprecated>
    [Obsolete("Use version that takes tolerance as input")]
    public static Brep CreateTrimmedSurface(BrepFace trimSource, Surface surfaceSource)
    {
      double tolerance, angle_tol;
      RhinoDoc.ActiveDocTolerances(out tolerance, out angle_tol);
      return CreateTrimmedSurface(trimSource, surfaceSource, tolerance);
    }

    /// <summary>
    /// Constructs a Brep using the trimming information of a brep face and a surface. 
    /// Surface must be roughly the same shape and in the same location as the trimming brep face.
    /// </summary>
    /// <param name="trimSource">BrepFace which contains trimmingSource brep.</param>
    /// <param name="surfaceSource">Surface that trims of BrepFace will be applied to.</param>
    /// <param name="tolerance"></param>
    /// <returns>A brep with the shape of surfaceSource and the trims of trimSource or null on failure.</returns>
    /// <since>6.0</since>
    public static Brep CreateTrimmedSurface(BrepFace trimSource, Surface surfaceSource, double tolerance)
    {
      IntPtr ptr_const_brepface = trimSource.ConstPointer();
      IntPtr ptr_const_surface = surfaceSource.ConstPointer();

      IntPtr ptr = UnsafeNativeMethods.RHC_RhinoRetrimSurface(ptr_const_brepface, ptr_const_surface, tolerance);
      Runtime.CommonObject.GcProtect(trimSource, surfaceSource);
      return IntPtr.Zero == ptr ? null : new Brep(ptr, null);
    }

    /// <summary>
    /// Makes a Brep with one face from three corner points.
    /// </summary>
    /// <param name="corner1">A first corner.</param>
    /// <param name="corner2">A second corner.</param>
    /// <param name="corner3">A third corner.</param>
    /// <param name="tolerance">
    /// Minimum edge length allowed before collapsing the side into a singularity.
    /// </param>
    /// <returns>A boundary representation, or null on error.</returns>
    /// <since>5.0</since>
    public static Brep CreateFromCornerPoints(Point3d corner1, Point3d corner2, Point3d corner3, double tolerance)
    {
      Point3d[] points = { corner1, corner2, corner3 };
      IntPtr ptr_newbrep = UnsafeNativeMethods.RHC_RhinoCreate1FaceBrepFromPoints(3, points, tolerance);
      return IntPtr.Zero == ptr_newbrep ? null : new Brep(ptr_newbrep, null);
    }

    /// <summary>
    /// Makes a Brep with one face from four corner points.
    /// </summary>
    /// <param name="corner1">A first corner.</param>
    /// <param name="corner2">A second corner.</param>
    /// <param name="corner3">A third corner.</param>
    /// <param name="corner4">A fourth corner.</param>
    /// <param name="tolerance">
    /// Minimum edge length allowed before collapsing the side into a singularity.
    /// </param>
    /// <returns>A boundary representation, or null on error.</returns>
    /// <since>5.0</since>
    public static Brep CreateFromCornerPoints(Point3d corner1, Point3d corner2, Point3d corner3, Point3d corner4, double tolerance)
    {
      Point3d[] points = { corner1, corner2, corner3, corner4 };
      IntPtr ptr_newbrep = UnsafeNativeMethods.RHC_RhinoCreate1FaceBrepFromPoints(4, points, tolerance);
      return IntPtr.Zero == ptr_newbrep ? null : new Brep(ptr_newbrep, null);
    }

    /// <summary>
    /// Constructs a coons patch from 2, 3, or 4 curves.
    /// </summary>
    /// <param name="curves">A list, an array or any enumerable set of curves.</param>
    /// <returns>resulting brep or null on failure.</returns>
    /// <example>
    /// <code source='examples\vbnet\ex_edgesrf.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_edgesrf.cs' lang='cs'/>
    /// <code source='examples\py\ex_edgesrf.py' lang='py'/>
    /// </example>
    /// <since>5.0</since>
    public static Brep CreateEdgeSurface(IEnumerable<Curve> curves)
    {
      var ptr_curves = new IntPtr[4];
      for (int i = 0; i < 4; i++)
        ptr_curves[i] = IntPtr.Zero;
      int index = 0;
      foreach (Curve crv in curves)
      {
        if (null == crv)
          continue;
        ptr_curves[index] = crv.ConstPointer();

        index++;
        if (index > 3)
          break;
      }
      int count = index;
      if (count < 2 || count > 4)
        return null;
      IntPtr ptr_brep = UnsafeNativeMethods.RHC_RhinoCreateEdgeSrf(ptr_curves[0], ptr_curves[1], ptr_curves[2], ptr_curves[3]);
      GC.KeepAlive(curves);
      return IntPtr.Zero == ptr_brep ? null : new Brep(ptr_brep, null);
    }

    /// <summary>
    /// Constructs a set of planar Breps as outlines by the loops.
    /// </summary>
    /// <param name="inputLoops">Curve loops that delineate the planar boundaries.</param>
    /// <returns>An array of Planar Breps or null on error.</returns>
    /// <since>5.0</since>
    /// <deprecated>6.0</deprecated>
    [Obsolete("Use version that takes tolerance as input")]
    public static Brep[] CreatePlanarBreps(Rhino.Collections.CurveList inputLoops)
    {
      double tolerance, angle_tolerance;
      RhinoDoc.ActiveDocTolerances(out tolerance, out angle_tolerance);
      return CreatePlanarBreps(inputLoops, tolerance);
    }

    /// <summary>
    /// Constructs a set of planar Breps as outlines by the loops.
    /// </summary>
    /// <param name="inputLoops">Curve loops that delineate the planar boundaries.</param>
    /// <param name="tolerance"></param>
    /// <returns>An array of Planar Breps.</returns>
    /// <since>6.0</since>
    public static Brep[] CreatePlanarBreps(Rhino.Collections.CurveList inputLoops, double tolerance)
    {
      if (null == inputLoops)
        return null;
      using (var crvs = new SimpleArrayCurvePointer(inputLoops.m_items))
      using (var breps = new SimpleArrayBrepPointer())
      {
        IntPtr ptr_const_inputloops = crvs.ConstPointer();
        IntPtr ptr_breps = breps.NonConstPointer();
        int brep_count = UnsafeNativeMethods.RHC_RhinoMakePlanarBreps(ptr_const_inputloops, ptr_breps, tolerance);
        GC.KeepAlive(inputLoops);
        return brep_count < 1 ? null : breps.ToNonConstArray();
      }
    }
#endif


#if RHINO_SDK
    /// <summary>
    /// Offsets a face including trim information to create a new brep.
    /// </summary>
    /// <param name="face">the face to offset.</param>
    /// <param name="offsetDistance">An offset distance.</param>
    /// <param name="offsetTolerance">
    ///  Use 0.0 to make a loose offset. Otherwise, the document's absolute tolerance is usually sufficient.
    /// </param>
    /// <param name="bothSides">When true, offset to both sides of the input face.</param>
    /// <param name="createSolid">When true, make a solid object.</param>
    /// <returns>
    /// A new brep if successful. The brep can be disjoint if bothSides is true and createSolid is false,
    /// or if createSolid is true and connecting the offsets with side surfaces fails.
    /// null if unsuccessful.
    /// </returns>
    /// <since>5.0</since>
    public static Brep CreateFromOffsetFace(BrepFace face, double offsetDistance, double offsetTolerance, bool bothSides, bool createSolid)
    {
      IntPtr ptr_const_face = face.ConstPointer();
      IntPtr ptr_newbrep = UnsafeNativeMethods.RHC_RhinoOffsetSurface(ptr_const_face, offsetDistance, offsetTolerance, bothSides, createSolid);
      GC.KeepAlive(face);
      return IntPtr.Zero == ptr_newbrep ? null : new Brep(ptr_newbrep, null);
    }

    /// <summary>
    /// Constructs closed polysurfaces from surfaces and polysurfaces that bound a region in space.
    /// </summary>
    /// <param name="breps">
    /// The intersecting surfaces and polysurfaces to automatically trim and join into closed polysurfaces.
    /// </param>
    /// <param name="tolerance">
    /// The trim and join tolerance. If set to RhinoMath.UnsetValue, Rhino's global absolute tolerance is used.
    /// </param>
    /// <returns>The resulting polysurfaces on success or null on failure.</returns>
    /// <since>5.0</since>
    public static Brep[] CreateSolid(IEnumerable<Brep> breps, double tolerance)
    {
      using (var inbreps = new SimpleArrayBrepPointer())
      {
        foreach (Brep b in breps)
          inbreps.Add(b, true);
        using (var outbreps = new SimpleArrayBrepPointer())
        {
          IntPtr const_ptr_inbreps = inbreps.ConstPointer();
          IntPtr ptr_outbreps = outbreps.NonConstPointer();
          UnsafeNativeMethods.RHC_RhinoCreateSolid(const_ptr_inbreps, ptr_outbreps, tolerance);
          GC.KeepAlive(breps);
          return outbreps.ToNonConstArray();
        }
      }
    }

    /// <summary>
    /// Merges two surfaces into one surface at untrimmed edges.
    /// </summary>
    /// <param name="surface0">The first surface to merge.</param>
    /// <param name="surface1">The second surface to merge.</param>
    /// <param name="tolerance">Surface edges must be within this tolerance for the two surfaces to merge.</param>
    /// <param name="angleToleranceRadians">Edge must be within this angle tolerance in order for contiguous edges to be combined into a single edge.</param>
    /// <returns>The merged surfaces as a Brep if successful, null if not successful.</returns>
    /// <since>6.0</since>
    public static Brep MergeSurfaces(Surface surface0, Surface surface1, double tolerance, double angleToleranceRadians)
    {
      if (null == surface0 || null == surface1)
        return null;

      using (var brep0 = Brep.CreateFromSurface(surface0))
      using (var brep1 = Brep.CreateFromSurface(surface1))
      {
      if (null == brep0 || null == brep1)
        return null;

      return MergeSurfaces(brep0, brep1, tolerance, angleToleranceRadians, Point2d.Unset, Point2d.Unset, 1.0, true);
    }
    }

    /// <summary>
    /// Merges two surfaces into one surface at untrimmed edges. Both surfaces must be untrimmed and share an edge.
    /// </summary>
    /// <param name="brep0">The first single-face Brep to merge.</param>
    /// <param name="brep1">The second single-face Brep to merge.</param>
    /// <param name="tolerance">Surface edges must be within this tolerance for the two surfaces to merge.</param>
    /// <param name="angleToleranceRadians">Edge must be within this angle tolerance in order for contiguous edges to be combined into a single edge.</param>
    /// <returns>The merged Brep if successful, null if not successful.</returns>
    /// <since>6.0</since>
    public static Brep MergeSurfaces(Brep brep0, Brep brep1, double tolerance, double angleToleranceRadians)
    {
      if (null == brep0 || null == brep1)
        return null;

      return MergeSurfaces(brep0, brep1, tolerance, angleToleranceRadians, Point2d.Unset, Point2d.Unset, 1.0, true);
    }

    /// <summary>
    /// Merges two surfaces into one surface at untrimmed edges. Both surfaces must be untrimmed and share an edge.
    /// </summary>
    /// <param name="brep0">The first single-face Brep to merge.</param>
    /// <param name="brep1">The second single-face Brep to merge.</param>
    /// <param name="tolerance">Surface edges must be within this tolerance for the two surfaces to merge.</param>
    /// <param name="angleToleranceRadians">Edge must be within this angle tolerance in order for contiguous edges to be combined into a single edge.</param>
    /// <param name="point0">2D pick point on the first single-face Brep. The value can be unset.</param>
    /// <param name="point1">2D pick point on the second single-face Brep. The value can be unset.</param>
    /// <param name="roundness">Defines the roundness of the merge. Acceptable values are between 0.0 (sharp) and 1.0 (smooth).</param>
    /// <param name="smooth">The surface will be smooth. This makes the surface behave better for control point editing, but may alter the shape of both surfaces.</param>
    /// <returns>The merged Brep if successful, null if not successful.</returns>
    /// <since>6.0</since>
    public static Brep MergeSurfaces(Brep brep0, Brep brep1, double tolerance, double angleToleranceRadians, Point2d point0, Point2d point1, double roundness, bool smooth)
    {
      if (null == brep0 || null == brep1)
        return null;

      IntPtr const_ptr_brep0 = brep0.ConstPointer();
      IntPtr const_ptr_brep1 = brep1.ConstPointer();
      IntPtr ptr_brep = UnsafeNativeMethods.RHC_RhinoMergeSrf(const_ptr_brep0, const_ptr_brep1, tolerance, angleToleranceRadians, point0, point1, roundness, smooth);
      Runtime.CommonObject.GcProtect(brep0, brep1);
      return IntPtr.Zero == ptr_brep ? null : new Brep(ptr_brep, null);
    }

    /// <summary>
    /// Constructs a brep patch.
    /// <para>This is the simple version of fit that uses a specified starting surface.</para>
    /// </summary>
    /// <param name="geometry">
    /// Combination of Curves, BrepTrims, Points, PointClouds or Meshes.
    /// Curves and trims are sampled to get points. Trims are sampled for
    /// points and normals.
    /// </param>
    /// <param name="startingSurface">A starting surface (can be null).</param>
    /// <param name="tolerance">
    /// Tolerance used by input analysis functions for loop finding, trimming, etc.
    /// </param>
    /// <returns>
    /// Brep fit through input on success, or null on error.
    /// </returns>
    /// <since>5.0</since>
    public static Brep CreatePatch(IEnumerable<GeometryBase> geometry, Surface startingSurface, double tolerance)
    {
      using (var geometry_array = new SimpleArrayGeometryPointer(geometry))
      {
        IntPtr ptr_geometry = geometry_array.NonConstPointer();
        IntPtr const_ptr_surface = startingSurface == null ? IntPtr.Zero : startingSurface.ConstPointer();
        IntPtr ptr_brep = UnsafeNativeMethods.CRhinoFitPatch_Fit1(ptr_geometry, const_ptr_surface, tolerance);
        GC.KeepAlive(geometry);
        GC.KeepAlive(startingSurface);
        return IntPtr.Zero == ptr_brep ? null : new Brep(ptr_brep, null);
      }
    }

    /// <summary>
    /// Constructs a brep patch.
    /// <para>This is the simple version of fit that uses a plane with u x v spans.
    /// It makes a plane by fitting to the points from the input geometry to use as the starting surface.
    /// The surface has the specified u and v span count.</para>
    /// </summary>
    /// <param name="geometry">
    /// A combination of <see cref="Curve">curves</see>, brep trims,
    /// <see cref="Point">points</see>, <see cref="PointCloud">point clouds</see> or <see cref="Mesh">meshes</see>.
    /// Curves and trims are sampled to get points. Trims are sampled for
    /// points and normals.
    /// </param>
    /// <param name="uSpans">The number of spans in the U direction.</param>
    /// <param name="vSpans">The number of spans in the V direction.</param>
    /// <param name="tolerance">
    /// Tolerance used by input analysis functions for loop finding, trimming, etc.
    /// </param>
    /// <returns>
    /// A brep fit through input on success, or null on error.
    /// </returns>
    /// <since>5.0</since>
    public static Brep CreatePatch(IEnumerable<GeometryBase> geometry, int uSpans, int vSpans, double tolerance)
    {
      using (var geometry_array = new SimpleArrayGeometryPointer(geometry))
      {
        IntPtr ptr_geometry = geometry_array.NonConstPointer();
        IntPtr ptr_brep = UnsafeNativeMethods.CRhinoFitPatch_Fit2(ptr_geometry, uSpans, vSpans, tolerance);
        GC.KeepAlive(geometry);
        return IntPtr.Zero == ptr_brep ? null : new Brep(ptr_brep, null);
      }
    }

    /// <summary>
    /// Constructs a brep patch using all controls
    /// </summary>
    /// <param name="geometry">
    /// A combination of <see cref="Curve">curves</see>, brep trims,
    /// <see cref="Point">points</see>, <see cref="PointCloud">point clouds</see> or <see cref="Mesh">meshes</see>.
    /// Curves and trims are sampled to get points. Trims are sampled for
    /// points and normals.
    /// </param>
    /// <param name="startingSurface">A starting surface (can be null).</param>
    /// <param name="uSpans">
    /// Number of surface spans used when a plane is fit through points to start in the U direction.
    /// </param>
    /// <param name="vSpans">
    /// Number of surface spans used when a plane is fit through points to start in the U direction.
    /// </param>
    /// <param name="trim">
    /// If true, try to find an outer loop from among the input curves and trim the result to that loop
    /// </param>
    /// <param name="tangency">
    /// If true, try to find brep trims in the outer loop of curves and try to
    /// fit to the normal direction of the trim's surface at those locations.
    /// </param>
    /// <param name="pointSpacing">
    /// Basic distance between points sampled from input curves.
    /// </param>
    /// <param name="flexibility">
    /// Determines the behavior of the surface in areas where its not otherwise
    /// controlled by the input.  Lower numbers make the surface behave more
    /// like a stiff material; higher, less like a stiff material.  That is,
    /// each span is made to more closely match the spans adjacent to it if there
    /// is no input geometry mapping to that area of the surface when the
    /// flexibility value is low.  The scale is logarithmic. Numbers around 0.001
    /// or 0.1 make the patch pretty stiff and numbers around 10 or 100 make the
    /// surface flexible.
    /// </param>
    /// <param name="surfacePull">
    /// Tends to keep the result surface where it was before the fit in areas where
    /// there is on influence from the input geometry
    /// </param>
    /// <param name="fixEdges">
    /// Array of four elements. Flags to keep the edges of a starting (untrimmed)
    /// surface in place while fitting the interior of the surface.  Order of
    /// flags is left, bottom, right, top
    ///</param>
    /// <param name="tolerance">
    /// Tolerance used by input analysis functions for loop finding, trimming, etc.
    /// </param>
    /// <returns>
    /// A brep fit through input on success, or null on error.
    /// </returns>
    /// <since>5.0</since>
    public static Brep CreatePatch(IEnumerable<GeometryBase> geometry, Surface startingSurface, int uSpans, int vSpans, bool trim,
      bool tangency, double pointSpacing, double flexibility, double surfacePull, bool[] fixEdges, double tolerance)
    {
      using (var geometry_array = new SimpleArrayGeometryPointer(geometry))
      {
        IntPtr ptr_geometry = geometry_array.NonConstPointer();
        IntPtr const_ptr_surface = startingSurface == null ? IntPtr.Zero : startingSurface.ConstPointer();
        var fix_edges = new int[4];
        for (int i = 0; i < 4; i++)
          fix_edges[i] = fixEdges[i] ? 1 : 0;
        IntPtr ptr_brep = UnsafeNativeMethods.CRhinoFitPatch_Fit3(ptr_geometry, const_ptr_surface, uSpans, vSpans, trim, tangency, pointSpacing, flexibility, surfacePull, fix_edges, tolerance);
        GC.KeepAlive(geometry);
        GC.KeepAlive(startingSurface);
        return IntPtr.Zero == ptr_brep ? null : new Brep(ptr_brep, null);
      }
    }

    /// <summary>
    /// Creates a single walled pipe.
    /// </summary>
    /// <param name="rail">The rail, or path, curve.</param>
    /// <param name="radius">The radius of the pipe.</param>
    /// <param name="localBlending">
    /// The shape blending.
    /// If True, Local (pipe radius stays constant at the ends and changes more rapidly in the middle) is applied.
    /// If False, Global (radius is linearly blended from one end to the other, creating pipes that taper from one radius to the other) is applied.
    /// </param>
    /// <param name="cap">The end cap mode.</param>
    /// <param name="fitRail">
    /// If the curve is a polycurve of lines and arcs, the curve is fit and a single surface is created;
    /// otherwise the result is a Brep with joined surfaces created from the polycurve segments.
    /// </param>
    /// <param name="absoluteTolerance">
    /// The sweeping and fitting tolerance. When in doubt, use the document's absolute tolerance.
    /// </param>
    /// <param name="angleToleranceRadians">
    /// The angle tolerance. When in doubt, use the document's angle tolerance in radians.
    /// </param>
    /// <returns>Array of Breps success.</returns>
    /// <since>5.0</since>
    public static Brep[] CreatePipe(Curve rail, double radius, bool localBlending, PipeCapMode cap, bool fitRail, double absoluteTolerance, double angleToleranceRadians)
    {
      return CreatePipe(rail, new[] { 0.0 }, new[] { radius }, localBlending, cap, fitRail, absoluteTolerance, angleToleranceRadians);
    }

    /// <summary>
    /// Creates a single walled pipe.
    /// </summary>
    /// <param name="rail">The rail, or path, curve.</param>
    /// <param name="railRadiiParameters">
    /// One or more normalized curve parameters where changes in radius occur.
    /// Important: curve parameters must be normalized - ranging between 0.0 and 1.0.
    /// Use Interval.NormalizedParameterAt to calculate these.
    /// </param>
    /// <param name="radii">One or more radii - one at each normalized curve parameter in railRadiiParameters.</param>
    /// <param name="localBlending">
    /// The shape blending.
    /// If True, Local (pipe radius stays constant at the ends and changes more rapidly in the middle) is applied.
    /// If False, Global (radius is linearly blended from one end to the other, creating pipes that taper from one radius to the other) is applied.
    /// </param>
    /// <param name="cap">The end cap mode.</param>
    /// <param name="fitRail">
    /// If the curve is a polycurve of lines and arcs, the curve is fit and a single surface is created;
    /// otherwise the result is a Brep with joined surfaces created from the polycurve segments.
    /// </param>
    /// <param name="absoluteTolerance">
    /// The sweeping and fitting tolerance. When in doubt, use the document's absolute tolerance.
    /// </param>
    /// <param name="angleToleranceRadians">
    /// The angle tolerance. When in doubt, use the document's angle tolerance in radians.
    /// </param>
    /// <returns>Array of Breps success.</returns>
    /// <since>5.0</since>
    public static Brep[] CreatePipe(Curve rail, IEnumerable<double> railRadiiParameters, IEnumerable<double> radii, bool localBlending, PipeCapMode cap, bool fitRail, double absoluteTolerance, double angleToleranceRadians)
    {
      var list_radii_params = new List<double>(railRadiiParameters);
      var list_radii = new List<double>(radii);
      if (list_radii_params.Count < 1 || list_radii_params.Count != list_radii.Count)
        throw new ArgumentException("railRadiiParameters and radii must have at least one element and must have equal lengths");
      IntPtr const_ptr_rail = rail.ConstPointer();
      double[] array_radii_params = list_radii_params.ToArray();
      double[] array_radii = list_radii.ToArray();
      using (var breps = new SimpleArrayBrepPointer())
      {
        IntPtr ptr_breps = breps.NonConstPointer();
        UnsafeNativeMethods.RHC_RhinoPipeBreps(const_ptr_rail, array_radii_params.Length, array_radii_params, array_radii, localBlending, (int)cap, fitRail, absoluteTolerance, angleToleranceRadians, ptr_breps);
        GC.KeepAlive(rail);
        return breps.ToNonConstArray();
      }
    }

    /// <summary>
    /// Creates a double-walled pipe.
    /// </summary>
    /// <param name="rail">The rail, or path, curve.</param>
    /// <param name="radius0">The first radius of the pipe.</param>
    /// <param name="radius1">The second radius of the pipe.</param>
    /// <param name="localBlending">
    /// The shape blending.
    /// If True, Local (pipe radius stays constant at the ends and changes more rapidly in the middle) is applied.
    /// If False, Global (radius is linearly blended from one end to the other, creating pipes that taper from one radius to the other) is applied.
    /// </param>
    /// <param name="cap">The end cap mode.</param>
    /// <param name="fitRail">
    /// If the curve is a polycurve of lines and arcs, the curve is fit and a single surface is created;
    /// otherwise the result is a Brep with joined surfaces created from the polycurve segments.
    /// </param>
    /// <param name="absoluteTolerance">
    /// The sweeping and fitting tolerance. When in doubt, use the document's absolute tolerance.
    /// </param>
    /// <param name="angleToleranceRadians">
    /// The angle tolerance. When in doubt, use the document's angle tolerance in radians.
    /// </param>
    /// <returns>Array of Breps success.</returns>
    /// <since>7.0</since>
    public static Brep[] CreateThickPipe(Curve rail, double radius0, double radius1, bool localBlending, PipeCapMode cap, bool fitRail, double absoluteTolerance, double angleToleranceRadians)
    {
      return CreateThickPipe(rail, new[] { 0.0 }, new[] { radius0 }, new[] { radius1 }, localBlending, cap, fitRail, absoluteTolerance, angleToleranceRadians);
    }

    /// <summary>
    /// Creates a double-walled pipe.
    /// </summary>
    /// <param name="rail">The rail, or path, curve.</param>
    /// <param name="railRadiiParameters">
    /// One or more normalized curve parameters where changes in radius occur.
    /// Important: curve parameters must be normalized - ranging between 0.0 and 1.0.
    /// Use Interval.NormalizedParameterAt to calculate these.
    /// </param>
    /// <param name="radii0">
    /// One or more radii for the first wall - one at each normalized curve parameter in railRadiiParameters.
    /// </param>
    /// <param name="radii1">
    /// One or more radii for the second wall - one at each normalized curve parameter in railRadiiParameters.
    /// </param>
    /// <param name="localBlending">
    /// The shape blending.
    /// If True, Local (pipe radius stays constant at the ends and changes more rapidly in the middle) is applied.
    /// If False, Global (radius is linearly blended from one end to the other, creating pipes that taper from one radius to the other) is applied.
    /// </param>
    /// <param name="cap">The end cap mode.</param>
    /// <param name="fitRail">
    /// If the curve is a polycurve of lines and arcs, the curve is fit and a single surface is created;
    /// otherwise the result is a Brep with joined surfaces created from the polycurve segments.
    /// </param>
    /// <param name="absoluteTolerance">
    /// The sweeping and fitting tolerance. When in doubt, use the document's absolute tolerance.
    /// </param>
    /// <param name="angleToleranceRadians">
    /// The angle tolerance. When in doubt, use the document's angle tolerance in radians.
    /// </param>
    /// <returns>Array of Breps success.</returns>
    /// <since>7.0</since>
    public static Brep[] CreateThickPipe(Curve rail, IEnumerable<double> railRadiiParameters, IEnumerable<double> radii0, IEnumerable<double> radii1, bool localBlending, PipeCapMode cap, bool fitRail, double absoluteTolerance, double angleToleranceRadians)
    {
      var list_radii_params = new List<double>(railRadiiParameters);
      var list_radii0 = new List<double>(radii0);
      var list_radii1 = new List<double>(radii1);
      if (list_radii_params.Count < 1 || list_radii_params.Count != list_radii0.Count)
        throw new ArgumentException("railRadiiParameters and radii0 must have at least one element and must have equal lengths");
      if (list_radii_params.Count < 1 || list_radii_params.Count != list_radii1.Count)
        throw new ArgumentException("railRadiiParameters and radii1 must have at least one element and must have equal lengths");
      IntPtr const_ptr_rail = rail.ConstPointer();
      double[] array_radii_params = list_radii_params.ToArray();
      double[] array_radii0 = list_radii0.ToArray();
      double[] array_radii1 = list_radii1.ToArray();
      using (var breps = new SimpleArrayBrepPointer())
      {
        IntPtr ptr_breps = breps.NonConstPointer();
        UnsafeNativeMethods.RHC_RhinoPipeBreps2(const_ptr_rail, array_radii_params.Length, array_radii_params, array_radii0, array_radii1, localBlending, (int)cap, fitRail, absoluteTolerance, angleToleranceRadians, ptr_breps);
        GC.KeepAlive(rail);
        return breps.ToNonConstArray();
      }
    }

    /// <summary>
    /// Sweep1 function that fits a surface through a profile curve that define the surface cross-sections
    /// and one curve that defines a surface edge. 
    /// </summary>
    /// <param name="rail">Rail to sweep shapes along.</param>
    /// <param name="shape">Shape curve.</param>
    /// <param name="closed">Only matters if shape is closed.</param>
    /// <param name="tolerance">Tolerance for fitting surface and rails.</param>
    /// <returns>Array of Brep sweep results.</returns>
    /// <remarks>Rhino's Sweep1 command uses this when the "refit rail" option is enabled (true).</remarks>
    /// <since>5.0</since>
    public static Brep[] CreateFromSweep(Curve rail, Curve shape, bool closed, double tolerance)
    {
      return CreateFromSweep(rail, new[] { shape }, closed, tolerance);
    }

    /// <summary>
    /// Sweep1 function that fits a surface through profile curves that define the surface cross-sections
    /// and one curve that defines a surface edge.
    /// </summary>
    /// <param name="rail">Rail to sweep shapes along.</param>
    /// <param name="shapes">Shape curves.</param>
    /// <param name="closed">Only matters if shapes are closed.</param>
    /// <param name="tolerance">Tolerance for fitting surface and rails.</param>
    /// <returns>Array of Brep sweep results.</returns>
    /// <remarks>Rhino's Sweep1 command uses this when the "refit rail" option is enabled (true).</remarks>
    /// <since>5.0</since>
    public static Brep[] CreateFromSweep(Curve rail, IEnumerable<Curve> shapes, bool closed, double tolerance)
    {
      IntPtr const_ptr_rail = rail.ConstPointer();
      using (var shapearray = new SimpleArrayCurvePointer(shapes))
      using (var rc = new SimpleArrayBrepPointer())
      {
        IntPtr const_ptr_shapes = shapearray.ConstPointer();
        IntPtr ptr_breps = rc.NonConstPointer();
        UnsafeNativeMethods.RHC_Rhino1RailSweep(const_ptr_rail, const_ptr_shapes, closed, tolerance, ptr_breps);
        GC.KeepAlive(rail);
        GC.KeepAlive(shapes);
        return rc.ToNonConstArray();
      }
    }

    /// <summary>
    /// Sweep1 function that fits a surface through a series of profile curves that define the surface cross-sections
    /// and one curve that defines a surface edge.
    /// </summary>
    /// <param name="rail">Rail to sweep shapes along.</param>
    /// <param name="shapes">Shape curves.</param>
    /// <param name="startPoint">Optional starting point of sweep. Use Point3d.Unset if you do not want to include a start point.</param>
    /// <param name="endPoint">Optional ending point of sweep. Use Point3d.Unset if you do not want to include an end point.</param>
    /// <param name="frameType">The frame type.</param>
    /// <param name="roadlikeNormal">The roadlike normal directoion. Use Vector3d.Unset if the frame type is not set to roadlike.</param>
    /// <param name="closed">Only matters if shapes are closed.</param>
    /// <param name="blendType">The shape blending type.</param>
    /// <param name="miterType">The mitering type.</param>
    /// <param name="tolerance"></param>
    /// <param name="rebuildType">The rebuild style.</param>
    /// <param name="rebuildPointCount">If rebuild == SweepRebuild.Rebuild, the number of points. Otherwise specify 0.</param>
    /// <param name="refitTolerance">If rebuild == SweepRebuild.Refit, the refit tolerance. Otherwise, specify 0.0</param>
    /// <returns>Array of Brep sweep results.</returns>
    /// <remarks>Rhino's Sweep1 command uses this when the "refit rail" option is enabled (true).</remarks>
    /// <since>7.0</since>    
    public static Brep[] CreateFromSweep(
      Curve rail,
      IEnumerable<Curve> shapes,
      Point3d startPoint,
      Point3d endPoint,
      SweepFrame frameType,
      Vector3d roadlikeNormal,
      bool closed,
      SweepBlend blendType,
      SweepMiter miterType,
      double tolerance,
      SweepRebuild rebuildType,
      int rebuildPointCount,
      double refitTolerance
      )
    {
      IntPtr const_ptr_rail = rail.ConstPointer();
      using (var shapearray = new SimpleArrayCurvePointer(shapes))
      using (var rc = new SimpleArrayBrepPointer())
      {
        IntPtr const_ptr_shapes = shapearray.ConstPointer();
        IntPtr ptr_breps = rc.NonConstPointer();
        UnsafeNativeMethods.RHC_Rhino1RailSweep2(
          const_ptr_rail,
          const_ptr_shapes,
          startPoint,
          endPoint,
          (int)frameType,
          roadlikeNormal,
          closed,
          (int)blendType,
          (int)miterType,
          tolerance,
          (int)rebuildType,
          rebuildPointCount,
          refitTolerance,
          ptr_breps
          );

        GC.KeepAlive(rail);
        GC.KeepAlive(shapes);
        return rc.ToNonConstArray();
      }
    }

    /// <summary>
    /// Sweep1 function that fits a surface through a series of profile curves that define the surface cross-sections
    /// and one curve that defines a surface edge.
    /// Unlike other CreateFromSweep and CreateFromSweepSegmented overrides, this method:
    /// - Matches shape curve directions and (for closed shapes) seam points before sweeping, which prevents twisting.
    /// - Detects when the inputs qualify for a "simple sweep" and creates a simpler surface in this case.
    /// - Lets the caller pick between the refit - rail and segmented sweep paths.
    /// - Splits the resulting Breps at fully multiple knots.
    /// </summary>
    /// <param name="rail">
    /// Rail to sweep shapes along. For SweepFrame.AlignWithSurface, pass a BrepEdge or a
    /// BrepTrim so the sweep can find the surface to align to. An interior edge belongs to two
    /// faces and a BrepEdge does not say which one, so pass the BrepTrim of the face you want;
    /// a BrepEdge uses its first trim.
    /// </param>
    /// <param name="shapes">Shape curves.</param>
    /// <param name="startPoint">Optional starting point of sweep. Use Point3d.Unset if you do not want to include a start point.</param>
    /// <param name="endPoint">Optional ending point of sweep. Use Point3d.Unset if you do not want to include an end point.</param>
    /// <param name="frameType">The frame type.</param>
    /// <param name="roadlikeNormal">The roadlike normal directoion. Use Vector3d.Unset if the frame type is not set to roadlike.</param>
    /// <param name="closed">Only matters if shapes are closed.</param>
    /// <param name="blendType">The shape blending type.</param>
    /// <param name="miterType">The mitering type.</param>
    /// <param name="tolerance"></param>
    /// <param name="rebuildType">The rebuild style.</param>
    /// <param name="rebuildPointCount">If rebuild == SweepRebuild.Rebuild, the number of points. Otherwise specify 0.</param>
    /// <param name="refitTolerance">If rebuild == SweepRebuild.Refit, the refit tolerance. Otherwise, specify 0.0.</param>
    /// <param name="refitRail">false = segmented sweep, true = refit-rail sweep.</param>
    /// <returns>Array of Brep sweep results.</returns>
    /// <remarks>This version mimics what Rhino's Sweep1 command does.</remarks>
    /// <since>9.0</since>    
    public static Brep[] CreateFromSweep(
      Curve rail,
      IEnumerable<Curve> shapes,
      Point3d startPoint,
      Point3d endPoint,
      SweepFrame frameType,
      Vector3d roadlikeNormal,
      bool closed,
      SweepBlend blendType,
      SweepMiter miterType,
      double tolerance,
      SweepRebuild rebuildType,
      int rebuildPointCount,
      double refitTolerance,
      bool refitRail
    )
    {
      // 08-Sep-2026 Dale Fugier, https://mcneel.myjetbrains.com/youtrack/issue/RH-74707
      // AlignWithSurface needs the surface that the rail lies on, which a plain Curve cannot
      // supply. When the rail is a brep edge or trim, pass the brep and a trim index along so
      // the sweep can build the CRhinoPolyEdge that the frame style requires. Only this frame
      // style takes the extra path, so every other sweep behaves exactly as it did before.
      Brep rail_brep = null;
      int[] rail_trim_indices = null;
      if (SweepFrame.AlignWithSurface == frameType)
      {
        BrepTrim rail_trim = rail as BrepTrim;
        if (null != rail_trim)
        {
          rail_brep = rail_trim.Brep;
          rail_trim_indices = new int[] { rail_trim.TrimIndex };
        }
        else
        {
          BrepEdge rail_edge = rail as BrepEdge;
          if (null != rail_edge)
          {
            int[] edge_trims = rail_edge.TrimIndices();
            if (null != edge_trims && edge_trims.Length > 0)
            {
              rail_brep = rail_edge.Brep;
              rail_trim_indices = new int[] { edge_trims[0] };
            }
          }
        }
      }

      IntPtr const_ptr_rail = rail.ConstPointer();
      IntPtr const_ptr_rail_brep = (null == rail_brep) ? IntPtr.Zero : rail_brep.ConstPointer();
      using (var shapearray = new SimpleArrayCurvePointer(shapes))
      using (var rc = new SimpleArrayBrepPointer())
      {
        IntPtr const_ptr_shapes = shapearray.ConstPointer();
        IntPtr ptr_breps = rc.NonConstPointer();
        UnsafeNativeMethods.RHC_RhinoSweepOneRail(
          const_ptr_rail,
          const_ptr_rail_brep,
          (null == rail_trim_indices) ? 0 : rail_trim_indices.Length,
          rail_trim_indices,
          const_ptr_shapes,
          startPoint,
          endPoint,
          (int)frameType,
          roadlikeNormal,
          closed,
          (int)blendType,
          (int)miterType,
          tolerance,
          (int)rebuildType,
          rebuildPointCount,
          refitTolerance,
          refitRail,
          ptr_breps
          );

        GC.KeepAlive(rail);
        GC.KeepAlive(rail_brep);
        GC.KeepAlive(shapes);
        return rc.ToNonConstArray();
      }
    }

    /// <summary>
    /// Sweep1 function that fits a surface through a profile curve that define the surface cross-sections
    /// and one curve that defines a surface edge. The Segmented version breaks the rail at curvature kinks
    /// and sweeps each piece separately, then put the results together into a Brep.
    /// </summary>
    /// <param name="rail">Rail to sweep shapes along</param>
    /// <param name="shape">Shape curve</param>
    /// <param name="closed">Only matters if shape is closed</param>
    /// <param name="tolerance">Tolerance for fitting surface and rails</param>
    /// <returns>Array of Brep sweep results</returns>
    /// <remarks>Rhino's Sweep1 command uses this when the "refit rail" option is disabled (false).</remarks>
    /// <since>6.14</since>
    public static Brep[] CreateFromSweepSegmented(Curve rail, Curve shape, bool closed, double tolerance)
    {
      return CreateFromSweepSegmented(rail, new[] { shape }, closed, tolerance);
    }

    /// <summary>
    /// Sweep1 function that fits a surface through a series of profile curves that define the surface cross-sections
    /// and one curve that defines a surface edge. The Segmented version breaks the rail at curvature kinks
    /// and sweeps each piece separately, then put the results together into a Brep.
    /// </summary>
    /// <param name="rail">Rail to sweep shapes along.</param>
    /// <param name="shapes">Shape curves.</param>
    /// <param name="closed">Only matters if shapes are closed.</param>
    /// <param name="tolerance">Tolerance for fitting surface and rails.</param>
    /// <returns>Array of Brep sweep results.</returns>
    /// <remarks>Rhino's Sweep1 command uses this when the "refit rail" option is disabled (false).</remarks>
    /// <since>6.14</since>
    public static Brep[] CreateFromSweepSegmented(Curve rail, IEnumerable<Curve> shapes, bool closed, double tolerance)
    {
      IntPtr const_ptr_rail = rail.ConstPointer();
      using (var shapearray = new SimpleArrayCurvePointer(shapes))
      using (var rc = new SimpleArrayBrepPointer())
      {
        IntPtr const_ptr_shapes = shapearray.ConstPointer();
        IntPtr ptr_breps = rc.NonConstPointer();
        UnsafeNativeMethods.RHC_Rhino1RailSweepSegmented(const_ptr_rail, const_ptr_shapes, closed, tolerance, ptr_breps);
        GC.KeepAlive(rail);
        GC.KeepAlive(shapes);
        return rc.ToNonConstArray();
      }
    }

    /// <summary>
    /// Sweep1 function that fits a surface through a series of profile curves that define the surface cross-sections
    /// and one curve that defines a surface edge. The Segmented version breaks the rail at curvature kinks
    /// and sweeps each piece separately, then put the results together into a Brep.
    /// </summary>
    /// <param name="rail">Rail to sweep shapes along.</param>
    /// <param name="shapes">Shape curves.</param>
    /// <param name="startPoint">Optional starting point of sweep. Use Point3d.Unset if you do not want to include a start point.</param>
    /// <param name="endPoint">Optional ending point of sweep. Use Point3d.Unset if you do not want to include an end point.</param>
    /// <param name="frameType">The frame type.</param>
    /// <param name="roadlikeNormal">The roadlike normal directoion. Use Vector3d.Unset if the frame type is not set to roadlike.</param>
    /// <param name="closed">Only matters if shapes are closed.</param>
    /// <param name="blendType">The shape blending type.</param>
    /// <param name="miterType">The mitering type.</param>
    /// <param name="tolerance"></param>
    /// <param name="rebuildType">The rebuild style.</param>
    /// <param name="rebuildPointCount">If rebuild == SweepRebuild.Rebuild, the number of points. Otherwise specify 0.</param>
    /// <param name="refitTolerance">If rebuild == SweepRebuild.Refit, the refit tolerance. Otherwise, specify 0.0</param>
    /// <returns>Array of Brep sweep results.</returns>
    /// <remarks>Rhino's Sweep1 command uses this when the "refit rail" option is disabled (false).</remarks>
    /// <since>7.0</since>    
    public static Brep[] CreateFromSweepSegmented(
      Curve rail,
      IEnumerable<Curve> shapes,
      Point3d startPoint,
      Point3d endPoint,
      SweepFrame frameType,
      Vector3d roadlikeNormal,
      bool closed,
      SweepBlend blendType,
      SweepMiter miterType,
      double tolerance,
      SweepRebuild rebuildType,
      int rebuildPointCount,
      double refitTolerance
      )
    {
      IntPtr const_ptr_rail = rail.ConstPointer();
      using (var shapearray = new SimpleArrayCurvePointer(shapes))
      using (var rc = new SimpleArrayBrepPointer())
      {
        IntPtr const_ptr_shapes = shapearray.ConstPointer();
        IntPtr ptr_breps = rc.NonConstPointer();
        UnsafeNativeMethods.RHC_Rhino1RailSweepSegmented2(
          const_ptr_rail,
          const_ptr_shapes,
          startPoint,
          endPoint,
          (int)frameType,
          roadlikeNormal,
          closed,
          (int)blendType,
          (int)miterType,
          tolerance,
          (int)rebuildType,
          rebuildPointCount,
          refitTolerance,
          ptr_breps
          );

        GC.KeepAlive(rail);
        GC.KeepAlive(shapes);
        return rc.ToNonConstArray();
      }
    }

    /// <summary>
    /// General 2 rail sweep. If you are not producing the sweep results that you are after, then
    /// use the SweepTwoRail class with options to generate the swept geometry.
    /// </summary>
    /// <param name="rail1">Rail to sweep shapes along</param>
    /// <param name="rail2">Rail to sweep shapes along</param>
    /// <param name="shape">Shape curve</param>
    /// <param name="closed">Only matters if shape is closed</param>
    /// <param name="tolerance">Tolerance for fitting surface and rails</param>
    /// <returns>Array of Brep sweep results</returns>
    /// <since>5.0</since>
    public static Brep[] CreateFromSweep(Curve rail1, Curve rail2, Curve shape, bool closed, double tolerance)
    {
      return CreateFromSweep(rail1, rail2, new[] { shape }, closed, tolerance);
    }

    /// <summary>
    /// General 2 rail sweep. If you are not producing the sweep results that you are after, then
    /// use the SweepTwoRail class with options to generate the swept geometry.
    /// </summary>
    /// <param name="rail1">Rail to sweep shapes along</param>
    /// <param name="rail2">Rail to sweep shapes along</param>
    /// <param name="shapes">Shape curves</param>
    /// <param name="closed">Only matters if shapes are closed</param>
    /// <param name="tolerance">Tolerance for fitting surface and rails</param>
    /// <returns>Array of Brep sweep results</returns>
    /// <since>5.0</since>
    public static Brep[] CreateFromSweep(Curve rail1, Curve rail2, IEnumerable<Curve> shapes, bool closed, double tolerance)
    {
      IntPtr const_ptr_rail1 = rail1.ConstPointer();
      IntPtr const_ptr_rail2 = rail2.ConstPointer();
      using (var shapearray = new SimpleArrayCurvePointer(shapes))
      using (var rc = new SimpleArrayBrepPointer())
      {
        IntPtr const_ptr_shapes = shapearray.ConstPointer();
        IntPtr ptr_breps = rc.NonConstPointer();
        UnsafeNativeMethods.RHC_Rhino2RailSweep(const_ptr_rail1, const_ptr_rail2, const_ptr_shapes, closed, tolerance, ptr_breps);
        Runtime.CommonObject.GcProtect(rail1, rail2);
        GC.KeepAlive(shapes);
        return rc.ToNonConstArray();
      }
    }

    /// <summary>
    /// Sweep2 function that fits a surface through profile curves that define the surface cross-sections
    /// and two curves that defines the surface edges.
    /// </summary>
    /// <param name="rail1">Rail to sweep shapes along</param>
    /// <param name="rail2">Rail to sweep shapes along</param>
    /// <param name="shapes">Shape curves</param>
    /// <param name="start">Optional starting point of sweep. Use Point3d.Unset if you do not want to include a start point.</param>
    /// <param name="end">Optional ending point of sweep. Use Point3d.Unset if you do not want to include an end point.</param>
    /// <param name="closed">Only matters if shapes are closed.</param>
    /// <param name="tolerance">Tolerance for fitting surface and rails.</param>
    /// <param name="rebuild">The rebuild style.</param>
    /// <param name="rebuildPointCount">If rebuild == SweepRebuild.Rebuild, the number of points. Otherwise specify 0.</param>
    /// <param name="refitTolerance">If rebuild == SweepRebuild.Refit, the refit tolerance. Otherwise, specify 0.0</param>
    /// <param name="preserveHeight">Removes the association between the height scaling from the width scaling</param>
    /// <returns>Array of Brep sweep results</returns>
    /// <since>6.16</since>
    public static Brep[] CreateFromSweep(
      Curve rail1,
      Curve rail2,
      IEnumerable<Curve> shapes,
      Point3d start,
      Point3d end,
      bool closed,
      double tolerance,
      SweepRebuild rebuild,
      int rebuildPointCount,
      double refitTolerance,
      bool preserveHeight
      )
    {
      IntPtr const_ptr_rail1 = rail1.ConstPointer();
      IntPtr const_ptr_rail2 = rail2.ConstPointer();
      using (var shapearray = new SimpleArrayCurvePointer(shapes))
      using (var rc = new SimpleArrayBrepPointer())
      {
        IntPtr const_ptr_shapes = shapearray.ConstPointer();
        IntPtr ptr_breps = rc.NonConstPointer();
        UnsafeNativeMethods.RHC_Rhino2RailSweep2(const_ptr_rail1, const_ptr_rail2, IntPtr.Zero, -1, IntPtr.Zero, -1, const_ptr_shapes, 0, null, start, end, closed, tolerance, (int)rebuild, rebuildPointCount, refitTolerance, preserveHeight, 0, 0, false, false, ptr_breps, true);
        Runtime.CommonObject.GcProtect(rail1, rail2);
        GC.KeepAlive(shapes);
        return rc.ToNonConstArray();
      }
    }

    /// <summary>
    /// Sweep2 function that fits a surface through profile curves that define the surface cross-sections
    /// and two curves that defines the surface edges.
    /// </summary>
    /// <param name="rail1">Rail to sweep shapes along</param>
    /// <param name="rail2">Rail to sweep shapes along</param>
    /// <param name="shapes">Shape curves</param>
    /// <param name="start">Optional starting point of sweep. Use Point3d.Unset if you do not want to include a start point.</param>
    /// <param name="end">Optional ending point of sweep. Use Point3d.Unset if you do not want to include an end point.</param>
    /// <param name="closed">Only matters if shapes are closed.</param>
    /// <param name="tolerance">Tolerance for fitting surface and rails.</param>
    /// <param name="rebuild">The rebuild style.</param>
    /// <param name="rebuildPointCount">If rebuild == SweepRebuild.Rebuild, the number of points. Otherwise specify 0.</param>
    /// <param name="refitTolerance">If rebuild == SweepRebuild.Refit, the refit tolerance. Otherwise, specify 0.0</param>
    /// <param name="preserveHeight">Removes the association between the height scaling from the width scaling</param>
    /// <param name="autoAdjust">
    /// Set to true to have shape curves adjusted, sorted, and matched automatically.
    /// This will produce results comparable to Rhino's Sweep2 command.
    /// Set to false to not have shape curves adjusted, sorted, and matched automatically.
    /// </param>
    /// <returns>Array of Brep sweep results</returns>
    /// <since>7.19</since>
    public static Brep[] CreateFromSweep(
      Curve rail1,
      Curve rail2,
      IEnumerable<Curve> shapes,
      Point3d start,
      Point3d end,
      bool closed,
      double tolerance,
      SweepRebuild rebuild,
      int rebuildPointCount,
      double refitTolerance,
      bool preserveHeight,
      bool autoAdjust
      )
    {
      IntPtr const_ptr_rail1 = rail1.ConstPointer();
      IntPtr const_ptr_rail2 = rail2.ConstPointer();
      using (var shapearray = new SimpleArrayCurvePointer(shapes))
      using (var rc = new SimpleArrayBrepPointer())
      {
        IntPtr const_ptr_shapes = shapearray.ConstPointer();
        IntPtr ptr_breps = rc.NonConstPointer();
        UnsafeNativeMethods.RHC_Rhino2RailSweep2(const_ptr_rail1, const_ptr_rail2, IntPtr.Zero, -1, IntPtr.Zero, -1, const_ptr_shapes, 0, null, start, end, closed, tolerance, (int)rebuild, rebuildPointCount, refitTolerance, preserveHeight, 0, 0, false, false, ptr_breps, autoAdjust);
        Runtime.CommonObject.GcProtect(rail1, rail2);
        GC.KeepAlive(shapes);
        return rc.ToNonConstArray();
      }
    }

    /// <summary>
    /// Sweep2 function that fits a surface through profile curves that define the surface cross-sections
    /// and two curves that defines the surface edges. This version mimics what Rhino's Sweep2 command does,
    /// including its slashes and edge continuity. Shape curves are adjusted, sorted, and matched automatically.
    /// </summary>
    /// <param name="rail1">
    /// First rail to sweep shapes along. For edge continuity above Position, pass a BrepEdge or a BrepTrim
    /// so the sweep can find the surface to match. An interior edge belongs to two faces and a BrepEdge does
    /// not say which one, so pass the BrepTrim of the face you want; a BrepEdge uses its first trim.
    /// </param>
    /// <param name="rail2">Second rail to sweep shapes along. See rail1 for edge continuity.</param>
    /// <param name="shapes">Shape curves.</param>
    /// <param name="slashes">
    /// The Sweep2 command's slash locations: X is a normalized parameter on rail1 and Y a normalized parameter
    /// on rail2, each from 0.0 to 1.0 over that rail's domain. A slash fixes how the surface's isocurves run
    /// between the rails without adding a shape. On open rails a slash must fall between the first and last
    /// shapes, or after a single shape. Slashes may not cross shapes or each other. Pass null or an empty
    /// collection for no slashes.
    /// </param>
    /// <param name="start">Optional starting point of sweep. Use Point3d.Unset if you do not want to include a start point.</param>
    /// <param name="end">Optional ending point of sweep. Use Point3d.Unset if you do not want to include an end point.</param>
    /// <param name="closed">Only matters if shapes are closed.</param>
    /// <param name="tolerance">Tolerance for fitting surface and rails.</param>
    /// <param name="rebuild">The rebuild style.</param>
    /// <param name="rebuildPointCount">If rebuild == SweepRebuild.Rebuild, the number of points. Otherwise specify 0.</param>
    /// <param name="refitTolerance">If rebuild == SweepRebuild.Refit, the refit tolerance. Otherwise, specify 0.0.</param>
    /// <param name="preserveHeight">Removes the association between the height scaling from the width scaling.</param>
    /// <param name="rail1Continuity">
    /// Continuity to the surface at rail1: Position, Tangency or Curvature. Tangency and Curvature require rail1
    /// to be a BrepEdge or BrepTrim, and rebuild to be other than SweepRebuild.None when any shape is rational.
    /// </param>
    /// <param name="rail2Continuity">Continuity to the surface at rail2. See rail1Continuity.</param>
    /// <param name="preserveFirstShape">Leave the first shape unadjusted by edge continuity.</param>
    /// <param name="preserveLastShape">Leave the last shape unadjusted by edge continuity.</param>
    /// <returns>
    /// Array of Brep sweep results. The array is empty if the inputs are invalid, a slash cannot be placed,
    /// or edge continuity was asked for on a rail with no surface.
    /// </returns>
    /// <since>9.3</since>
    public static Brep[] CreateFromSweep(
      Curve rail1,
      Curve rail2,
      IEnumerable<Curve> shapes,
      IEnumerable<Point2d> slashes,
      Point3d start,
      Point3d end,
      bool closed,
      double tolerance,
      SweepRebuild rebuild,
      int rebuildPointCount,
      double refitTolerance,
      bool preserveHeight,
      BlendContinuity rail1Continuity,
      BlendContinuity rail2Continuity,
      bool preserveFirstShape,
      bool preserveLastShape
      )
    {
      // 08-Dec-2026 Dale Fugier, https://mcneel.myjetbrains.com/youtrack/issue/RH-101169
      // Edge continuity needs the surface at the rail, which a plain Curve cannot supply.
      // Only a rail that asks for more than Position takes the brep path.
      Brep rail1_brep = null;
      int rail1_trim_index = -1;
      if (BlendContinuity.Position != rail1Continuity)
        GetSweep2RailTrim(rail1, out rail1_brep, out rail1_trim_index);

      Brep rail2_brep = null;
      int rail2_trim_index = -1;
      if (BlendContinuity.Position != rail2Continuity)
        GetSweep2RailTrim(rail2, out rail2_brep, out rail2_trim_index);

      Point2d[] slash_array = null;
      if (null != slashes)
        slash_array = new List<Point2d>(slashes).ToArray();

      IntPtr const_ptr_rail1 = rail1.ConstPointer();
      IntPtr const_ptr_rail2 = rail2.ConstPointer();
      IntPtr const_ptr_rail1_brep = (null == rail1_brep) ? IntPtr.Zero : rail1_brep.ConstPointer();
      IntPtr const_ptr_rail2_brep = (null == rail2_brep) ? IntPtr.Zero : rail2_brep.ConstPointer();
      using (SimpleArrayCurvePointer shapearray = new SimpleArrayCurvePointer(shapes))
      using (SimpleArrayBrepPointer rc = new SimpleArrayBrepPointer())
      {
        IntPtr const_ptr_shapes = shapearray.ConstPointer();
        IntPtr ptr_breps = rc.NonConstPointer();
        UnsafeNativeMethods.RHC_Rhino2RailSweep2(
          const_ptr_rail1,
          const_ptr_rail2,
          const_ptr_rail1_brep,
          rail1_trim_index,
          const_ptr_rail2_brep,
          rail2_trim_index,
          const_ptr_shapes,
          (null == slash_array) ? 0 : slash_array.Length,
          slash_array,
          start,
          end,
          closed,
          tolerance,
          (int)rebuild,
          rebuildPointCount,
          refitTolerance,
          preserveHeight,
          (int)rail1Continuity,
          (int)rail2Continuity,
          preserveFirstShape,
          preserveLastShape,
          ptr_breps,
          true
          );
        Runtime.CommonObject.GcProtect(rail1, rail2);
        GC.KeepAlive(rail1_brep);
        GC.KeepAlive(rail2_brep);
        GC.KeepAlive(shapes);
        return rc.ToNonConstArray();
      }
    }

    /// <summary>
    /// Gets the brep and trim index of a BrepTrim or BrepEdge rail, for Sweep2 edge continuity.
    /// A BrepEdge uses its first trim.
    /// </summary>
    private static void GetSweep2RailTrim(Curve rail, out Brep railBrep, out int railTrimIndex)
    {
      railBrep = null;
      railTrimIndex = -1;

      BrepTrim rail_trim = rail as BrepTrim;
      if (null != rail_trim)
      {
        railBrep = rail_trim.Brep;
        railTrimIndex = rail_trim.TrimIndex;
        return;
      }

      BrepEdge rail_edge = rail as BrepEdge;
      if (null != rail_edge)
      {
        int[] edge_trims = rail_edge.TrimIndices();
        if (null != edge_trims && edge_trims.Length > 0)
        {
          railBrep = rail_edge.Brep;
          railTrimIndex = edge_trims[0];
        }
      }
    }


    /// <summary>
    /// Makes a 2 rail sweep. Like CreateFromSweep but the result is split where parameterization along a rail changes abruptly.
    /// </summary>
    /// <param name="rail1">Rail to sweep shapes along</param>
    /// <param name="rail2">Rail to sweep shapes along</param>
    /// <param name="shapes">Shape curves</param>    /// <param name="rail_params">Shape parameters</param>
    /// <param name="closed">Only matters if shapes are closed</param>
    /// <param name="tolerance">Tolerance for fitting surface and rails</param>
    /// <returns>Array of Brep sweep results</returns>
    /// <since>6.0</since>
    public static Brep[] CreateFromSweepInParts(Curve rail1, Curve rail2, IEnumerable<Curve> shapes, IEnumerable<Point2d> rail_params, bool closed, double tolerance)
    {
      IntPtr const_ptr_rail1 = rail1.ConstPointer();
      IntPtr const_ptr_rail2 = rail2.ConstPointer();
      using (var shapearray = new SimpleArrayCurvePointer(shapes))
      using (var rc = new SimpleArrayBrepPointer())
      {
        IntPtr const_ptr_shapes = shapearray.ConstPointer();
        IntPtr ptr_breps = rc.NonConstPointer();
        UnsafeNativeMethods.RHC_Rhino2RailSweepInParts(const_ptr_rail1, const_ptr_rail2, const_ptr_shapes, closed, tolerance, ptr_breps);
        Runtime.CommonObject.GcProtect(rail1, rail2);
        GC.KeepAlive(shapes);
        return rc.ToNonConstArray();
      }
    }

    /// <summary>
    /// Extrude a curve to a taper making a brep (potentially more than 1)
    /// </summary>
    /// <param name="curveToExtrude">the curve to extrude</param>
    /// <param name="distance">the distance to extrude</param>
    /// <param name="direction">the direction of the extrusion</param>
    /// <param name="basePoint">the base point of the extrusion</param>
    /// <param name="draftAngleRadians">angle of the extrusion</param>
    /// <param name="cornerType"></param>
    /// <param name="tolerance">tolerance to use for the extrusion</param>
    /// <param name="angleToleranceRadians">angle tolerance to use for the extrusion</param>
    /// <returns>array of breps on success</returns>
    /// <since>6.0</since>
    public static Brep[] CreateFromTaperedExtrude(Curve curveToExtrude, double distance, Vector3d direction, Point3d basePoint, double draftAngleRadians, ExtrudeCornerType cornerType, double tolerance, double angleToleranceRadians)
    {
      IntPtr const_ptr_curve = curveToExtrude.ConstPointer();
      using (var rc = new SimpleArrayBrepPointer())
      {
        IntPtr ptr_breps = rc.NonConstPointer();
        UnsafeNativeMethods.RHC_RhinoCreateTaperedExtrude(const_ptr_curve, distance, direction, basePoint, draftAngleRadians, (int)cornerType, tolerance, angleToleranceRadians, ptr_breps);
        GC.KeepAlive(curveToExtrude);
        return rc.ToNonConstArray();
      }
    }

    /// <summary>
    /// Extrude a curve to a taper making a brep (potentially more than 1)
    /// </summary>
    /// <param name="curveToExtrude">the curve to extrude</param>
    /// <param name="distance">the distance to extrude</param>
    /// <param name="direction">the direction of the extrusion</param>
    /// <param name="basePoint">the base point of the extrusion</param>
    /// <param name="draftAngleRadians">angle of the extrusion</param>
    /// <param name="cornerType"></param>
    /// <returns>array of breps on success</returns>
    /// <remarks>tolerances used are based on the active doc tolerance</remarks>
    /// <since>5.1</since>
    /// <deprecated>6.0</deprecated>
    [Obsolete("Use version that takes tolerance as input")]
    public static Brep[] CreateFromTaperedExtrude(Curve curveToExtrude, double distance, Vector3d direction, Point3d basePoint, double draftAngleRadians, ExtrudeCornerType cornerType)
    {
      // Kept around in order to not break the SDK. Older RhinoCreateTaperedExtrude
      // function used ActiveDoc to get tolerances.
      double tolerance, angle_tol;
      RhinoDoc.ActiveDocTolerances(out tolerance, out angle_tol);
      return CreateFromTaperedExtrude(curveToExtrude, distance, direction, basePoint, draftAngleRadians, cornerType, tolerance, angle_tol);
    }


    /// <summary>
    /// Creates one or more Breps by extruding a curve a distance along an axis with draft angle.
    /// </summary>
    /// <param name="curve">The curve to extrude.</param>
    /// <param name="direction">The extrusion direction.</param>
    /// <param name="distance">The extrusion distance.</param>
    /// <param name="draftAngle">The extrusion draft angle in radians.</param>
    /// <param name="plane">
    /// The end of the extrusion will be parallel to this plane, and "distance" from the plane's origin.
    /// The plane's origin is generally be a point on the curve. For planar curves, a natural choice for the
    /// plane's normal direction will be the normal direction of the curve's plane. In any case, 
    /// plane.Normal = direction may make sense.
    /// </param>
    /// <param name="tolerance">The intersecting and trimming tolerance.</param>
    /// <returns>An array of Breps if successful.</returns>
    /// <since>6.14</since>
    public static Brep[] CreateFromTaperedExtrudeWithRef(Curve curve, Vector3d direction, double distance, double draftAngle, Plane plane, double tolerance)
    {
      if (curve == null) throw new ArgumentNullException(nameof(curve));
      IntPtr const_ptr_curve = curve.ConstPointer();
      using (var rc = new SimpleArrayBrepPointer())
      {
        IntPtr ptr_breps = rc.NonConstPointer();
        UnsafeNativeMethods.RHC_RhinoTaperedExtrudeCurveWithRef(const_ptr_curve, direction, distance, draftAngle, plane.Origin, plane.Normal, tolerance, ptr_breps);
        GC.KeepAlive(curve);
        return rc.ToNonConstArray();
      }
    }


    /// <summary>
    /// Makes a surface blend between two surface edges.
    /// </summary>
    /// <param name="face0">First face to blend from.</param>
    /// <param name="edge0">First edge to blend from.</param>
    /// <param name="domain0">The domain of edge0 to use.</param>
    /// <param name="rev0">If false, edge0 will be used in its natural direction. If true, edge0 will be used in the reversed direction.</param>
    /// <param name="continuity0">Continuity for the blend at the start.</param>
    /// <param name="face1">Second face to blend from.</param>
    /// <param name="edge1">Second edge to blend from.</param>
    /// <param name="domain1">The domain of edge1 to use.</param>
    /// <param name="rev1">If false, edge1 will be used in its natural direction. If true, edge1 will be used in the reversed direction.</param>
    /// <param name="continuity1">Continuity for the blend at the end.</param>
    /// <returns>Array of Breps if successful.</returns>
    /// <remarks>
    /// Same as the overload that takes <see cref="BlendSurfaceOptions"/>, with the default options except
    /// for continuity, and the absolute tolerance of the active document.
    /// </remarks>
    /// <since>6.0</since>
    public static Brep[] CreateBlendSurface(BrepFace face0, BrepEdge edge0, Interval domain0, bool rev0, BlendContinuity continuity0,
                                            BrepFace face1, BrepEdge edge1, Interval domain1, bool rev1, BlendContinuity continuity1)
    {
      if (face0 == null) throw new ArgumentNullException(nameof(face0));
      if (edge0 == null) throw new ArgumentNullException(nameof(edge0));
      if (face1 == null) throw new ArgumentNullException(nameof(face1));
      if (edge1 == null) throw new ArgumentNullException(nameof(edge1));

      var ptr_const_face0 = face0.ConstPointer();
      var ptr_const_edge0 = edge0.ConstPointer();
      var ptr_const_face1 = face1.ConstPointer();
      var ptr_const_edge1 = edge1.ConstPointer();

      using (var breps = new SimpleArrayBrepPointer())
      {
        var ptr_breps = breps.NonConstPointer();
        UnsafeNativeMethods.RHC_RhinoSdkBlend_SurfaceBlend(
          ptr_const_face0, ptr_const_edge0, domain0, rev0, (int)continuity0,
          ptr_const_face1, ptr_const_edge1, domain1, rev1, (int)continuity1,
          ptr_breps);

        Runtime.CommonObject.GcProtect(face0, edge0, face1, edge1);
        return breps.ToNonConstArray();
      }
    }

    /// <summary>
    /// Makes the surface blend the BlendSrf command makes between two surface edges.
    /// </summary>
    /// <param name="face0">First face to blend from.</param>
    /// <param name="edge0">Edge of face0 to blend from.</param>
    /// <param name="domain0">The part of edge0 to use, in edge0's parameters.</param>
    /// <param name="rev0">If false, edge0 will be used in its natural direction. If true, edge0 will be used in the reversed direction.</param>
    /// <param name="face1">Second face to blend from.</param>
    /// <param name="edge1">Edge of face1 to blend from.</param>
    /// <param name="domain1">The part of edge1 to use, in edge1's parameters.</param>
    /// <param name="rev1">If false, edge1 will be used in its natural direction. If true, edge1 will be used in the reversed direction.</param>
    /// <param name="options">Continuity and the other BlendSrf settings.</param>
    /// <param name="tolerance">Fitting tolerance. BlendSrf uses the document's absolute tolerance.</param>
    /// <returns>Array of Breps if successful, an empty array if not.</returns>
    /// <remarks>
    /// When the whole of two closed edges is used, the blend is closed, and the seams and directions
    /// are matched the way BlendSrf matches them automatically. rev0 and rev1 are not used in that case.
    /// </remarks>
    public static Brep[] CreateBlendSurface(BrepFace face0, BrepEdge edge0, Interval domain0, bool rev0,
                                            BrepFace face1, BrepEdge edge1, Interval domain1, bool rev1,
                                            BlendSurfaceOptions options, double tolerance)
    {
      if (face0 == null) throw new ArgumentNullException(nameof(face0));
      if (edge0 == null) throw new ArgumentNullException(nameof(edge0));
      if (face1 == null) throw new ArgumentNullException(nameof(face1));
      if (edge1 == null) throw new ArgumentNullException(nameof(edge1));
      if (options == null) throw new ArgumentNullException(nameof(options));

      var ptr_const_face0 = face0.ConstPointer();
      var ptr_const_edge0 = edge0.ConstPointer();
      var ptr_const_face1 = face1.ConstPointer();
      var ptr_const_edge1 = edge1.ConstPointer();

      using (var breps = new SimpleArrayBrepPointer())
      {
        var ptr_breps = breps.NonConstPointer();
        UnsafeNativeMethods.RHC_RhinoSdkBlend_SurfaceBlend2(
          ptr_const_face0, ptr_const_edge0, domain0, rev0,
          ptr_const_face1, ptr_const_edge1, domain1, rev1,
          (int)options.Continuity0, (int)options.Continuity1, options.Bulge0, options.Bulge1,
          options.SameHeight, options.InteriorShapes, options.Refine,
          options.PlanarSections, options.PlanarSectionDirection,
          tolerance, ptr_breps);

        Runtime.CommonObject.GcProtect(face0, edge0, face1, edge1);
        return breps.ToNonConstArray();
      }
    }

    /// <summary>
    /// Makes a curve blend between points on two surface edges. The blend will be tangent to the surfaces and perpendicular to the edges.
    /// </summary>
    /// <param name="face0">First face to blend from.</param>
    /// <param name="edge0">First edge to blend from.</param>
    /// <param name="t0">Location on first edge for first end of blend curve.</param>
    /// <param name="rev0">If false, edge0 will be used in its natural direction. If true, edge0 will be used in the reversed direction.</param>
    /// <param name="continuity0">Continuity for the blend at the start.</param>
    /// <param name="face1">Second face to blend from.</param>
    /// <param name="edge1">Second edge to blend from.</param>
    /// <param name="t1">Location on second edge for second end of blend curve.</param>
    /// <param name="rev1">If false, edge1 will be used in its natural direction. If true, edge1 will be used in the reversed direction.</param>
    /// <param name="continuity1">>Continuity for the blend at the end.</param>
    /// <returns>The blend curve on success. null on failure</returns>
    /// <since>6.0</since>
    public static Curve CreateBlendShape(BrepFace face0, BrepEdge edge0, double t0, bool rev0, BlendContinuity continuity0,
                                         BrepFace face1, BrepEdge edge1, double t1, bool rev1, BlendContinuity continuity1)
    {
      if (face0 == null) throw new ArgumentNullException(nameof(face0));
      if (edge0 == null) throw new ArgumentNullException(nameof(edge0));
      if (face1 == null) throw new ArgumentNullException(nameof(face1));
      if (edge1 == null) throw new ArgumentNullException(nameof(edge1));

      var ptr_const_face0 = face0.ConstPointer();
      var ptr_const_edge0 = edge0.ConstPointer();
      var ptr_const_face1 = face1.ConstPointer();
      var ptr_const_edge1 = edge1.ConstPointer();

      IntPtr ptr_curve = UnsafeNativeMethods.RHC_RhinoSdkBlend_SurfaceBlendShape(
        ptr_const_face0, ptr_const_edge0, t0, rev0, (int)continuity0,
        ptr_const_face1, ptr_const_edge1, t1, rev1, (int)continuity1
        );
      Runtime.CommonObject.GcProtect(face0, edge0, face1, edge1);

      return CreateGeometryHelper(ptr_curve, null) as Curve;
    }

    /// <summary>
    /// Creates a constant-radius round surface between two surfaces.
    /// </summary>
    /// <param name="face0">First face to fillet from.</param>
    /// <param name="uv0">A parameter face0 at the side you want to keep after filleting.</param>
    /// <param name="face1">Second face to fillet from.</param>
    /// <param name="uv1">A parameter face1 at the side you want to keep after filleting.</param>
    /// <param name="radius">The fillet radius.</param>
    /// <param name="extend">If true, then when one input surface is longer than the other, the fillet surface is extended to the input surface edges.</param>
    /// <param name="tolerance">The tolerance. When in doubt, use the document's model absolute tolerance.</param>
    /// <returns>Array of Breps if successful.</returns>
    /// <since>6.0</since>
    /// <deprecated>9.0</deprecated>
    [Obsolete("Use the CreateFilletSurface that takes settings and returns results")]
    public static Brep[] CreateFilletSurface(BrepFace face0, Point2d uv0, BrepFace face1, Point2d uv1, double radius, bool extend, double tolerance)
    {
      if (face0 == null) throw new ArgumentNullException(nameof(face0));
      if (face1 == null) throw new ArgumentNullException(nameof(face1));

      var ptr_const_face0 = face0.ConstPointer();
      var ptr_const_face1 = face1.ConstPointer();

      using (var fillets = new SimpleArrayBrepPointer())
      {
        var ptr_fillets = fillets.NonConstPointer();
        var rc = UnsafeNativeMethods.RHC_RhinoFilletSurface(ptr_const_face0, uv0, ptr_const_face1, uv1, radius, extend, tolerance, ptr_fillets);
        Runtime.CommonObject.GcProtect(face0, face1);
        return rc ? fillets.ToNonConstArray() : new Brep[0];
      }
    }
    /// <summary>
    ///  Creates a constant-radius round surface between two surfaces.
    /// </summary>
    /// <param name="face0">First face to fillet from.</param>
    /// <param name="uv0">A parameter face0 at the side you want to keep after filleting.</param>
    /// <param name="face1">Second face to fillet from.</param>
    /// <param name="uv1">A parameter face1 at the side you want to keep after filleting.</param>
    /// <param name="radius">The fillet radius.</param>
    /// <param name="trim">If true, the input faces will be trimmed, if false, the input faces will be split.</param>
    /// <param name="extend">If true, then when one input surface is longer than the other, the fillet surface is extended to the input surface edges.</param>
    /// <param name="tolerance">The tolerance. When in doubt, use the document's model absolute tolerance.</param>
    /// <param name="outBreps0">The trim or split results of the Brep owned by face0.</param>
    /// <param name="outBreps1">The trim or split results of the Brep owned by face1.</param>
    /// <returns>Array of Breps if successful.</returns>
    /// <since>6.0</since>
    /// <deprecated>9.0</deprecated>
    [Obsolete("Use the CreateFilletSurface that takes settings and returns results")]
    public static Brep[] CreateFilletSurface(BrepFace face0, Point2d uv0, BrepFace face1, Point2d uv1, double radius, bool trim, bool extend, double tolerance, out Brep[] outBreps0, out Brep[] outBreps1)
    {
      if (face0 == null) throw new ArgumentNullException(nameof(face0));
      if (face1 == null) throw new ArgumentNullException(nameof(face1));

      outBreps0 = null;
      outBreps1 = null;

      var ptr_const_face0 = face0.ConstPointer();
      var ptr_const_face1 = face1.ConstPointer();

      using (var fillets = new SimpleArrayBrepPointer())
      using (var out_breps0 = new SimpleArrayBrepPointer())
      using (var out_breps1 = new SimpleArrayBrepPointer())
      {
        var ptr_fillets = fillets.NonConstPointer();
        var ptr_out_breps0 = out_breps0.NonConstPointer();
        var ptr_out_breps1 = out_breps1.NonConstPointer();

        var rc = UnsafeNativeMethods.RHC_RhinoFilletSurface2(ptr_const_face0, uv0, ptr_const_face1, uv1, radius, trim, extend, tolerance, ptr_fillets, ptr_out_breps0, ptr_out_breps1);
        Runtime.CommonObject.GcProtect(face0, face1);
        if (rc)
        {
          outBreps0 = out_breps0.ToNonConstArray();
          outBreps1 = out_breps1.ToNonConstArray();
          return fillets.ToNonConstArray();
        }

        return Array.Empty<Brep>();
      }
    }

    /// <summary>
    /// Creates a ruled surface as a bevel between two input surface edges.
    /// </summary>
    /// <param name="face0">First face to chamfer from.</param>
    /// <param name="uv0">A parameter face0 at the side you want to keep after chamfering.</param>
    /// <param name="radius0">The distance from the intersection of face0 to the edge of the chamfer.</param>
    /// <param name="face1">Second face to chamfer from.</param>
    /// <param name="uv1">A parameter face1 at the side you want to keep after chamfering.</param>
    /// <param name="radius1">The distance from the intersection of face1 to the edge of the chamfer.</param>
    /// <param name="extend">If true, then when one input surface is longer than the other, the chamfer surface is extended to the input surface edges.</param>
    /// <param name="tolerance">The tolerance. When in doubt, use the document's model absolute tolerance.</param>
    /// <returns>Array of Breps if successful.</returns>
    /// <since>6.0</since>
    /// <deprecated>9.0</deprecated>
    [Obsolete("Use the CreateFilletSurface that takes settings and returns results")]
    public static Brep[] CreateChamferSurface(BrepFace face0, Point2d uv0, double radius0, BrepFace face1, Point2d uv1, double radius1, bool extend, double tolerance)
    {
      if (face0 == null) throw new ArgumentNullException(nameof(face0));
      if (face1 == null) throw new ArgumentNullException(nameof(face1));

      var ptr_const_face0 = face0.ConstPointer();
      var ptr_const_face1 = face1.ConstPointer();

      using (var fillets = new SimpleArrayBrepPointer())
      {
        var ptr_fillets = fillets.NonConstPointer();
        var rc = UnsafeNativeMethods.RHC_RhinoChamferSurface(ptr_const_face0, uv0, radius0, ptr_const_face1, uv1, radius1, extend, tolerance, ptr_fillets);
        GC.KeepAlive(face0);
        GC.KeepAlive(face1);
        return rc ? fillets.ToNonConstArray() : new Brep[0];
      }
    }

    /// <summary>
    /// Creates a ruled surface as a bevel between two input surface edges.
    /// </summary>
    /// <param name="face0">First face to chamfer from.</param>
    /// <param name="uv0">A parameter face0 at the side you want to keep after chamfering.</param>
    /// <param name="radius0">The distance from the intersection of face0 to the edge of the chamfer.</param>
    /// <param name="face1">Second face to chamfer from.</param>
    /// <param name="uv1">A parameter face1 at the side you want to keep after chamfering.</param>
    /// <param name="radius1">The distance from the intersection of face1 to the edge of the chamfer.</param>
    /// <param name="trim">If true, the input faces will be trimmed, if false, the input faces will be split.</param>
    /// <param name="extend">If true, then when one input surface is longer than the other, the chamfer surface is extended to the input surface edges.</param>
    /// <param name="tolerance">The tolerance. When in doubt, use the document's model absolute tolerance.</param>
    /// <param name="outBreps0">The trim or split results of the Brep owned by face0.</param>
    /// <param name="outBreps1">The trim or split results of the Brep owned by face1.</param>
    /// <returns>Array of Breps if successful.</returns>
    /// <since>6.0</since>

    /// <deprecated>9.0</deprecated>
    [Obsolete("Use the CreateFilletSurface that takes settings and returns results")]
    public static Brep[] CreateChamferSurface(BrepFace face0, Point2d uv0, double radius0, BrepFace face1, Point2d uv1, double radius1, bool trim, bool extend, double tolerance, out Brep[] outBreps0, out Brep[] outBreps1)
    {
      if (face0 == null) throw new ArgumentNullException(nameof(face0));
      if (face1 == null) throw new ArgumentNullException(nameof(face1));

      outBreps0 = null;
      outBreps1 = null;

      var ptr_const_face0 = face0.ConstPointer();
      var ptr_const_face1 = face1.ConstPointer();

      using (var fillets = new SimpleArrayBrepPointer())
      using (var out_breps0 = new SimpleArrayBrepPointer())
      using (var out_breps1 = new SimpleArrayBrepPointer())
      {
        var ptr_fillets = fillets.NonConstPointer();
        var ptr_out_breps0 = out_breps0.NonConstPointer();
        var ptr_out_breps1 = out_breps1.NonConstPointer();

        var rc = UnsafeNativeMethods.RHC_RhinoChamferSurface2(ptr_const_face0, uv0, radius0, ptr_const_face1, uv1, radius1, trim, extend, tolerance, ptr_fillets, ptr_out_breps0, ptr_out_breps1);
        Runtime.CommonObject.GcProtect(face0, face1);
        if (rc)
        {
          outBreps0 = out_breps0.ToNonConstArray();
          outBreps1 = out_breps1.ToNonConstArray();
          return fillets.ToNonConstArray();
        }

        return new Brep[0];
      }
    }

    /// <summary>
    /// Settings to use when creating fillets or chamfers
    /// </summary>
    public class FilletSurfaceSettings
    {
      /// <summary>
      /// Use the static creation methods
      /// </summary>
      private FilletSurfaceSettings()
      {

      }

      /// <summary>
      /// Create settings for rational arc fillet surfaces
      /// </summary>
      /// <param name="radius">The fillet radius.</param>
      /// <param name="trim">If true, the input faces will be trimmed, if false, the input faces will be split.</param>
      /// <param name="extend">If true, then when one input surface is longer than the other, the fillet surface is extended to the input surface edges.</param>
      /// <param name="tolerance">The tolerance. When in doubt, use the document's model absolute tolerance.</param>
      /// <returns></returns>
      /// <since>9.0</since>
      public static FilletSurfaceSettings CreateRationalArcSettings(double radius, double tolerance, bool trim, bool extend)
      {
        return new FilletSurfaceSettings
        {
          Radius = radius,
          Tolerance = tolerance,
          Trim = trim,
          Extend = extend,
          SecondRadius = radius,
          G2Blend = false,
          Chamfer = false,
          NonRational = false,
          Degree = 3,
          TanSlider = 0.0,
          InnerSlider = 0.0
        };
      }

      /// <summary>
      /// Create settings for non-rational approximated arc fillet surfaces
      /// </summary>
      /// <param name="radius">The fillet radius.</param>
      /// <param name="trim">If true, the input faces will be trimmed, if false, the input faces will be split.</param>
      /// <param name="extend">If true, then when one input surface is longer than the other, the fillet surface is extended to the input surface edges.</param>
      /// <param name="tolerance">The tolerance. When in doubt, use the document's model absolute tolerance.</param>
      /// <param name="degree">Degree of the arc approxiation (3, 4, or 5)</param>
      /// <param name="tanSlider">A number between -0.95 and 0.95 indicating how far to push the tangent control points toward or away from the theoretical middle control point(s)</param>
      /// <param name="innerSlider">A number between -0.95 and 0.95 indicating how far to push the inner control point toward or away from the theoretical middle control point</param>      
      /// <since>9.0</since>
      public static FilletSurfaceSettings CreateNonRationalSettings(double radius, double tolerance, int degree, double tanSlider, double innerSlider, bool trim, bool extend)
      {
        return new FilletSurfaceSettings
        {
          Radius = radius,
          Tolerance = tolerance,
          Trim = trim,
          Extend = extend,
          SecondRadius = radius,
          G2Blend = false,
          Chamfer = false,
          NonRational = true,
          Degree = degree,
          TanSlider = tanSlider,
          InnerSlider = innerSlider
        };
      }

      /// <summary>
      /// Create settings for G2-blended fillet surfaces
      /// </summary>
      /// <param name="radius">The fillet radius.</param>
      /// <param name="trim">If true, the input faces will be trimmed, if false, the input faces will be split.</param>
      /// <param name="extend">If true, then when one input surface is longer than the other, the fillet surface is extended to the input surface edges.</param>
      /// <param name="tolerance">The tolerance. When in doubt, use the document's model absolute tolerance.</param>
      /// <returns></returns>
      /// <since>9.0</since>
      public static FilletSurfaceSettings CreateG2BlendSettings(double radius, double tolerance, bool trim, bool extend)
      {
        return new FilletSurfaceSettings
        {
          Radius = radius,
          Tolerance = tolerance,
          Trim = trim,
          Extend = extend,
          SecondRadius = radius,
          G2Blend = true,
          Chamfer = false,
          NonRational = false,
          Degree = 3,
          TanSlider = 0.0,
          InnerSlider = 0.0
        };
      }

      /// <summary>
      /// Create settings for chamfered surfaces
      /// </summary>
      /// <param name="radius0">The distance from the intersection of face0 to the edge of the chamfer.</param>
      /// <param name="radius1">The distance from the intersection of face1 to the edge of the chamfer.</param>
      /// <param name="trim">If true, the input faces will be trimmed, if false, the input faces will be split.</param>
      /// <param name="extend">If true, then when one input surface is longer than the other, the fillet surface is extended to the input surface edges.</param>
      /// <param name="tolerance">The tolerance. When in doubt, use the document's model absolute tolerance.</param>

      /// <since>9.0</since>
      public static FilletSurfaceSettings CreateChamferSettings(double radius0, double radius1, double tolerance, bool trim, bool extend)
      {
        return new FilletSurfaceSettings
        {
          Radius = radius0,
          Tolerance = tolerance,
          Trim = trim,
          Extend = extend,
          SecondRadius = radius1,
          G2Blend = false,
          Chamfer = true,
          NonRational = false,
          Degree = 5,
          TanSlider = 0.0,
          InnerSlider = 0.0
        };
      }

      /// <summary>
      /// The radius of the fillets
      /// </summary>
      /// <since>9.0</since>
      public double Radius { get; internal set; }

      /// <summary>
      /// The second radius of the fillets (only for chamfered surfaces)
      /// </summary>
      /// <since>9.0</since>
      public double SecondRadius { get; internal set; }

      /// <summary>
      /// The tolerance. When in doubt, use the document's model absolute tolerance.
      /// </summary>
      /// <since>9.0</since>
      public double Tolerance { get; internal set; }

      /// <summary>
      /// Angle tolerance to decide when faces are tangent-continuous
      /// </summary>
      /// <since>9.0</since>
      public double AngleTolerance { get; internal set; } = RhinoDoc.DefaultModelAngleToleranceRadians;

      /// <summary>
      /// If true, the input faces will be trimmed, if false, the input faces will be split.
      /// </summary>
      /// <since>9.0</since>
      public bool Trim { get; internal set; }

      /// <summary>
      /// If true, a ruled chamfered surface is created. 
      /// </summary>
      /// <since>9.0</since>
      public bool Chamfer { get; internal set; }

      /// <summary>
      /// If true, a G2-continuous blend will be created
      /// </summary>
      /// <since>9.0</since>
      public bool G2Blend { get; internal set; }

      /// <summary>
      /// Create a non-rational approximation to the arc. This requires <see cref="Degree"/> to be set to 3, 4, or 5
      /// and <see cref="TanSlider"/> and <see cref="InnerSlider"/> to a value between -0.95 and 0.95.
      /// </summary>
      /// <since>9.0</since>
      public bool NonRational { get; internal set; }

      /// <summary>
      /// If true, then when one input surface is longer than the other, the fillet surface is extended to the input surface edges
      /// </summary>
      /// <since>9.0</since>
      public bool Extend { get; internal set; }

      /// <summary>
      /// Degree of the arc approxiation (3, 4, or 5) - only for non-rational fillets
      /// </summary>
      /// <since>9.0</since>
      public int Degree { get; internal set; }

      /// <summary>
      /// A number between -0.95 and 0.95 indicating how far to push the tangent control points toward or away from the theoretical middle control point(s) - only for non-rational fillets
      /// </summary>
      /// <since>9.0</since>
      public double TanSlider { get; internal set; }

      /// <summary>
      /// A number between -0.95 and 0.95 indicating how far to push the inner control point toward or away from the theoretical middle control point - only for non-rational fillets
      /// </summary>
      /// <since>9.0</since>
      public double InnerSlider { get; internal set; }

      /// <summary>
      /// If true, the fillets or chamfers will be extended to neighboring faces as long as neighboring faces are tangent to the input faces.
      /// </summary>
      /// <since>9.0</since>
      public bool ContinueAcrossTangentFaces { get; set; }
    }

    /// <summary>
    /// Results from a fillet surface operation
    /// </summary>
    public class FilletSurfaceResults
    {
      /// <summary>
      /// The first face used as input for the fillet surface generation
      /// </summary>
      /// <since>9.0</since>
      public BrepFace Face0 { get; internal set; }

      /// <summary>
      /// The second face used as input for the fillet surface generation
      /// </summary>
      /// <since>9.0</since>
      public BrepFace Face1 { get; internal set; }

      /// <summary>
      /// If the first input face was trimmed, the trimmed results are returned here
      /// </summary>
      /// <since>9.0</since>
      public IList<Brep> OutBreps0 { get; internal set; }

      /// <summary>
      /// If the second input face was trimmed, the trimmed results are returned here
      /// </summary>
      /// <since>9.0</since>
      public IList<Brep> OutBreps1 { get; internal set; }

      /// <summary>
      /// The fillet surfaces created between the first and second face
      /// </summary>
      /// <since>9.0</since>
      public IList<Brep> Fillets { get; internal set; }
    }

    private static bool PrepareBreps(ref BrepFace face0, ref Point2d uv0, ref BrepFace face1, ref Point2d uv1)
    {
      Brep b0 = face0?.Brep;
      Brep b1 = face1?.Brep;
      if (null == b0 || null == b1) return false;

      bool both = !GeometryReferenceEquals(b0, b1);

      Point3d P0 = face0.PointAt(uv0.X, uv0.Y), P1 = face1.PointAt(uv1.X, uv1.Y);
      int fc0 = b0.Faces.Count, fc1 = b1.Faces.Count;
      int ec0 = b0.Edges.Count, ec1 = b1.Edges.Count;

      // by setting this to false, only split at curvature discontinuities from zero to non-zero and opposite sign
      // See RH-92185, RH-86032 (this needs to be split and will be split without aggressive mode)
      // See RH-92139 (this should not be split and will not be split without aggressive mode)
      // See RH-83961 (same as 92139: no splits).
      const bool aggressiveMode = false;
      b0.Faces.SplitKinkyFaces();
      b0.Faces.SplitFacesAtTangents(aggressiveMode);

      if (both)
      {
        b1.Faces.SplitKinkyFaces();
        b1.Faces.SplitFacesAtTangents(aggressiveMode);
      }

      if (fc0 != b0.Faces.Count || ec0 != b0.Edges.Count || fc1 != b1.Faces.Count || ec1 != b1.Edges.Count)
      {
        b0.Compact();
        if (both) b1.Compact();

        if (!b0.ClosestPoint(P0, out _, out var ci0, out double s0, out double t0, 0, out _))
          return false;

        if (!b1.ClosestPoint(P1, out _, out var ci1, out double s1, out double t1, 0, out _))
          return false;

        if (ci0.ComponentIndexType != ComponentIndexType.BrepFace ||
            ci1.ComponentIndexType != ComponentIndexType.BrepFace)
        {
          return false;
        }

        face0 = b0.Faces[ci0.Index];
        face1 = b1.Faces[ci1.Index];
        uv0.X = s0; uv0.Y = t0;
        uv1.X = s1; uv1.Y = t1;
      }
      return true;
    }

    /// <summary>
    /// Create a fillet (rational arcs or non-rational arc approxiation or chamfered surface
    /// </summary>
    /// <param name="face">Face to fillet from.</param>
    /// <param name="uv">A parameter on the face at the side you want to keep after filleting.</param>
    /// <param name="curve">Curve to fillet to.</param>
    /// <param name="t">A parameter on the curve close to the point on the face.</param>
    /// <param name="settings">The settings to use for filleting</param>
    /// <param name="results">If true is returned, this contains the fillet results.</param>
    /// <returns>true if successful</returns>
    /// <exception cref="ArgumentNullException"></exception>
    /// <since>9.0</since>
    public static bool CreateFilletSurfaceCurve(BrepFace face, Point2d uv, Curve curve, double t, 
      FilletSurfaceSettings settings, out FilletSurfaceResults results)
    {
      if (face == null) throw new ArgumentNullException(nameof(face));
      if (curve == null) throw new ArgumentNullException(nameof(curve));
      if (settings == null) throw new ArgumentNullException(nameof(settings));

      results = null;

      IntPtr pFace = face.ConstPointer();
      IntPtr pCurve = curve.ConstPointer();

      bool rc = false;

      using (var fillets = new SimpleArrayBrepPointer())
      using (var out_breps = new SimpleArrayBrepPointer())
      {
        IntPtr pFillets = fillets.NonConstPointer();
        IntPtr pOutBreps = out_breps.NonConstPointer();

        if (settings.NonRational)
        {
          rc = UnsafeNativeMethods.RHC_RhinoFilletSurfaceCurveNonRational(pFace, uv, pCurve, t,
            settings.Degree, settings.TanSlider, settings.InnerSlider, settings.Radius, settings.Tolerance,
            pOutBreps, 3, settings.Trim, settings.Extend, pFillets);
        }
        else if (settings.G2Blend)
        {
          rc = UnsafeNativeMethods.RHC_RhinoFilletSurfaceCurveG2Blend(pFace, uv, pCurve, t, settings.Radius, settings.Tolerance,
            pOutBreps, 3, settings.Trim, settings.Extend, pFillets);
        }
        else
        {
          rc = UnsafeNativeMethods.RHC_RhinoFilletSurfaceCurve2(pFace, uv, pCurve, t, settings.Radius, settings.Tolerance,
            pOutBreps, 3, settings.Trim, settings.Extend, pFillets);
        }

        if (rc)
        {
          results = new FilletSurfaceResults
          {
            Face0 = face,
            Face1 = null,
            Fillets = fillets.ToNonConstArray(),
            OutBreps0 = out_breps.ToNonConstArray(),
            OutBreps1 = null
          };
        }
      }

      GC.KeepAlive(face);
      GC.KeepAlive(curve);

      return rc;
    }

    /// <summary>
    /// Create a fillet (rational arcs or non-rational arc approxiation or chamfered surface
    /// </summary>
    /// <param name="face0">First face to fillet from.</param>
    /// <param name="uv0">A parameter face0 at the side you want to keep after filleting.</param>
    /// <param name="face1">Second face to fillet from.</param>
    /// <param name="uv1">A parameter face1 at the side you want to keep after filleting.</param>
    /// <param name="settings">The settings to use for filleting/chamfering</param>
    /// <param name="results">If true is returned, this contains the fillet results.</param>
    /// <returns>true if successful</returns>
    /// <exception cref="ArgumentNullException"></exception>
    /// <since>9.0</since>
    public static bool CreateFilletSurface(BrepFace face0, Point2d uv0, BrepFace face1, Point2d uv1, FilletSurfaceSettings settings, out FilletSurfaceResults results)
    {
      if (face0 == null) throw new ArgumentNullException(nameof(face0));
      if (face1 == null) throw new ArgumentNullException(nameof(face1));
      if (settings == null) throw new ArgumentNullException(nameof(settings));

      results = null;

      if (ApplicationSettings.GeneralSettings.SplitCreasedSurfaces)
      {
        // it is important to make a copy, then modify the copy, reassign faces. If not, subsequent
        // calls will have modified the brep here, but stale references to faces and UV's remain
        // upstream of this call if we modify the BReps of the faces, and these stale references will
        // be used in subsequent call. Any evaluation of the faces at UVs is no longer the same.
        bool both = !GeometryReferenceEquals(face0.Brep, face1.Brep);
        Brep copy0 = face0.Brep.DuplicateBrep();
        Brep copy1 = both ? face1.Brep.DuplicateBrep() : copy0;
        face0 = copy0.Faces[face0.FaceIndex];
        face1 = copy1.Faces[face1.FaceIndex];

        if (!PrepareBreps(ref face0, ref uv0, ref face1, ref uv1))
          return false;
      }

      var ptr_const_face0 = face0.ConstPointer();
      var ptr_const_face1 = face1.ConstPointer();

      bool rc = false;
      using (var fillets = new SimpleArrayBrepPointer())
      using (var out_breps0 = new SimpleArrayBrepPointer())
      using (var out_breps1 = new SimpleArrayBrepPointer())
      {
        var ptr_fillets = fillets.NonConstPointer();
        var ptr_out_breps0 = out_breps0.NonConstPointer();
        var ptr_out_breps1 = out_breps1.NonConstPointer();

        bool trim = settings.Trim;
        bool extend = settings.Extend;
        if (settings.ContinueAcrossTangentFaces)
        {
          trim = false;
          extend = false;
        }
        int method = -1;
        if (settings.NonRational)
        {
          method = 1;
          rc = UnsafeNativeMethods.RHC_RhinoFilletSurfaceNonRational(ptr_const_face0, uv0, ptr_const_face1, uv1,
            settings.Degree, settings.TanSlider, settings.InnerSlider, settings.Radius, trim, extend, settings.Tolerance,
            ptr_fillets, ptr_out_breps0, ptr_out_breps1);
        }
        else if (settings.G2Blend)
        {
          method = 2;
          rc = UnsafeNativeMethods.RHC_RhinoFilletSurfaceG2Blend(ptr_const_face0, uv0, ptr_const_face1, uv1,
            settings.Radius, trim, extend, settings.Tolerance, ptr_fillets, ptr_out_breps0, ptr_out_breps1);
        }
        else if (settings.Chamfer)
        {
          method = 3;
          rc = UnsafeNativeMethods.RHC_RhinoChamferSurface2(ptr_const_face0, uv0, settings.Radius, ptr_const_face1, uv1, settings.SecondRadius,
             trim, extend, settings.Tolerance, ptr_fillets, ptr_out_breps0, ptr_out_breps1);
        }
        else
        {
          method = 0;
          rc = UnsafeNativeMethods.RHC_RhinoFilletSurface2(ptr_const_face0, uv0, ptr_const_face1, uv1,
            settings.Radius, trim, extend, settings.Tolerance, ptr_fillets, ptr_out_breps0, ptr_out_breps1);
        }

        if (rc && settings.ContinueAcrossTangentFaces)
        {
          rc = UnsafeNativeMethods.RHC_ContinueFilletAcrossTangentFaces(
            ptr_const_face0, settings.Radius, ptr_const_face1, settings.SecondRadius, settings.Trim, settings.Extend, settings.Tolerance, settings.AngleTolerance,
            method, settings.Degree, settings.TanSlider, settings.InnerSlider, ptr_fillets, ptr_out_breps0, ptr_out_breps1);
        }

        Runtime.CommonObject.GcProtect(face0, face1);
        if (rc)
        {
          results = new FilletSurfaceResults
          {
            Face0 = face0,
            Face1 = face1,
            Fillets = fillets.ToNonConstArray(),
            OutBreps0 = out_breps0.ToNonConstArray(),
            OutBreps1 = out_breps1.ToNonConstArray()
          };
        }
      }
      return rc;
    }


    /// <summary>
    /// Fillets, chamfers, or blends the edges of a brep.
    /// </summary>
    /// <param name="brep">The brep to fillet, chamfer, or blend edges.</param>
    /// <param name="edgeIndices">An array of one or more edge indices where the fillet, chamfer, or blend will occur.</param>
    /// <param name="startRadii">An array of starting fillet, chamfer, or blend radaii, one for each edge index.</param>
    /// <param name="endRadii">An array of ending fillet, chamfer, or blend radaii, one for each edge index.</param>
    /// <param name="blendType">The blend type.</param>
    /// <param name="railType">The rail type.</param>
    /// <param name="tolerance">The tolerance to be used to perform calculations.</param>
    /// <returns>Array of Breps if successful.</returns>
    /// <since>6.0</since>
    /// <deprecated>9.0</deprecated>
    [Obsolete("Prefer the version that takes setbackFillets and angleTolerance options.")]
    public static Brep[] CreateFilletEdges(Brep brep, IEnumerable<int> edgeIndices, IEnumerable<double> startRadii, IEnumerable<double> endRadii, BlendType blendType, RailType railType, double tolerance)
    {
      // use ON_DEFAULT_ANGLE_TOLERANCE for the angle tolerance
      return CreateFilletEdges(brep, edgeIndices, startRadii, endRadii, blendType, railType, blendType != BlendType.Chamfer, tolerance, Math.PI/180);
    }

    /// <summary>
    /// Fillets, chamfers, or blends the edges of a brep.
    /// </summary>
    /// <param name="brep">The brep to fillet, chamfer, or blend edges.</param>
    /// <param name="edgeIndices">An array of one or more edge indices where the fillet, chamfer, or blend will occur.</param>
    /// <param name="startRadii">An array of starting fillet, chamfer, or blend radaii, one for each edge index.</param>
    /// <param name="endRadii">An array of ending fillet, chamfer, or blend radaii, one for each edge index.</param>
    /// <param name="blendType">The blend type.</param>
    /// <param name="railType">The rail type.</param>
    /// <param name="setbackFillets">Use setback fillets (not used with blendType=<see cref="BlendType.Chamfer"/>)</param>
    /// <param name="tolerance">The tolerance to be used to perform calculations.</param>
    /// <param name="angleTolerance">Angle tolerance to be used to perform calculations [radians]. If unsure, use Math.PI/180.0 (one degree)</param>
    /// <returns>Array of Breps if successful.</returns>
    /// <since>8.6</since>
    public static Brep[] CreateFilletEdges(Brep brep, IEnumerable<int> edgeIndices, IEnumerable<double> startRadii, IEnumerable<double> endRadii, BlendType blendType, RailType railType, bool setbackFillets, double tolerance, double angleTolerance)
    {
      if (brep == null) throw new ArgumentNullException(nameof(brep));

      var ptr_const_brep = brep.ConstPointer();

      using (var edges = new SimpleArrayInt(edgeIndices))
      using (var radii0 = new SimpleArrayDouble(startRadii))
      using (var radii1 = new SimpleArrayDouble(endRadii))
      using (var out_breps = new SimpleArrayBrepPointer())
      {
        var ptr_const_edges = edges.ConstPointer();
        var ptr_const_radii0 = radii0.ConstPointer();
        var ptr_const_radii1 = radii1.ConstPointer();

        var ptr_out_breps = out_breps.NonConstPointer();

        var rc = UnsafeNativeMethods.RHC_RhinoFilletEdges2(ptr_const_brep, ptr_const_edges, ptr_const_radii0, ptr_const_radii1, (int)blendType, (int)railType, setbackFillets, tolerance, angleTolerance, ptr_out_breps);
        if (rc)
          return out_breps.ToNonConstArray();

        GC.KeepAlive(brep);
        return new Brep[0];
      }
    }

    /// <summary>
    /// Fillets, chamfers, or blends the edges of a brep.
    /// </summary>
    /// <param name="brep">The brep to fillet, chamfer, or blend edges.</param>
    /// <param name="edgeIndices">An array of one or more edge indices where the fillet, chamfer, or blend will occur.</param>
    /// <param name="edgeDistances">A dictionary with key the edge index on the input brep, and value a list of <see cref="BrepEdgeFilletDistance"/> items to apply.</param>
    /// <param name="blendType">The blend type.</param>
    /// <param name="railType">The rail type.</param>
    /// <param name="setbackFillets">Use setback fillets (not used with blendType=<see cref="BlendType.Chamfer"/>)</param>
    /// <param name="tolerance">The tolerance to be used to perform calculations.</param>
    /// <param name="angleTolerance">Angle tolerance to be used to perform calculations [radians].</param>
    /// <returns>Array of Breps if successful.</returns>
    /// <since>8.6</since>
    public static Brep[] CreateFilletEdgesVariableRadius(Brep brep, IEnumerable<int> edgeIndices, IDictionary<int, IList<BrepEdgeFilletDistance>> edgeDistances, BlendType blendType, RailType railType, bool setbackFillets, double tolerance, double angleTolerance)
    {
      if (brep == null) throw new ArgumentNullException(nameof(brep));
      if (edgeIndices == null) throw new ArgumentNullException(nameof(edgeIndices));
      if (edgeDistances == null) throw new ArgumentNullException(nameof(edgeDistances));

      // Some sanity checks:
      // 1. all keys should be in the edgeIndices list
      if (!edgeDistances.Keys.All(edgeIndices.Contains))
      {
        return new Brep[0];
      }
      // 2. And all indices should be in the keys list
      if (!edgeIndices.All(edgeDistances.Keys.Contains))
      {
        return new Brep[0];
      }

      IntPtr pConstBrep = brep.ConstPointer();
      using (var edges = new SimpleArrayInt(edgeIndices))
      using (var outBreps = new SimpleArrayBrepPointer())
      {
        IntPtr pConstEdges = edges.ConstPointer();

        // convert the dictionary to three lists with entries for each BrepEdgeFilletDistance in the dictionary
        var edgeIds = new List<int>();
        var edgeParam = new List<double>();
        var edgeDist = new List<double>();
        foreach (KeyValuePair<int, IList<BrepEdgeFilletDistance>> kv in edgeDistances)
        {
          IList<BrepEdgeFilletDistance> distancesForEdge = kv.Value;

          // order by ascending EdgeParameter
          foreach (BrepEdgeFilletDistance handle in distancesForEdge.OrderBy(x => x.EdgeParameter))
          {
            edgeIds.Add(kv.Key);
            edgeParam.Add(handle.EdgeParameter);
            edgeDist.Add(handle.FilletDistance);
          }

        }

        // convert to SimpleArray
        using (var arrEdgeIds = new SimpleArrayInt(edgeIds))
        using (var arrEdgeParam = new SimpleArrayDouble(edgeParam))
        using (var arrEdgeDist = new SimpleArrayDouble(edgeDist))
        {

          // get pointers
          IntPtr pConstArrEdgeIds = arrEdgeIds.ConstPointer();
          IntPtr pConstArrEdgeParam = arrEdgeParam.ConstPointer();
          IntPtr pConstArrEdgeDist = arrEdgeDist.ConstPointer();
          IntPtr pOutBreps = outBreps.NonConstPointer();

          // call native method
          bool rc = UnsafeNativeMethods.RHC_RhinoFilletEdgesVariableRadius(pConstBrep, pConstEdges, pConstArrEdgeIds, pConstArrEdgeParam, pConstArrEdgeDist, (int)blendType, (int)railType, setbackFillets, tolerance, angleTolerance, pOutBreps);
          if (rc)
            return outBreps.ToNonConstArray();
        }

        GC.KeepAlive(brep);
        return new Brep[0];
      }
    }

    #region Variational Patch

    /// <summary>
    /// Variational curve constraint (position)
    /// </summary>
    public sealed class CurveConstraint
    {
      /// <summary>
      /// Constructor, use curve as positional constraint
      /// </summary>
      /// <param name="curve"></param>
      /// <since>9.0</since>
      public CurveConstraint(Curve curve)
      {
        Curve = curve;
        Continuity = Continuity.C0_continuous;
      }

      /// <summary>
      /// Subclass constructor for any continuity
      /// </summary>
      /// <param name="curve">The curve to use</param>
      /// <param name="continuity"></param>
      /// <since>9.0</since>
      public CurveConstraint(Curve curve, Continuity continuity)
        : this(curve)
      {
        Continuity = continuity;
      }


      /// <summary>
      /// The constraint curve
      /// </summary>
      /// <since>9.0</since>
      public Curve Curve { get; }

      /// <summary>
      /// The constraint continuity
      /// </summary>
      public Continuity Continuity;

    }

    /// <summary>
    /// Constrain the result to go through a point
    /// </summary>
    public sealed class PointConstraint
    {
      /// <summary>
      /// Constructor for a given location
      /// </summary>
      /// <param name="point"></param>
      /// <since>9.0</since>
      public PointConstraint(Point3d point)
      {
        Point = point;
      }

      /// <summary>
      /// Location of the constraint
      /// </summary>
      /// <since>9.0</since>
      public Point3d Point { get; }
    }

    /// <summary>
    /// Settings for the variational patch creation
    /// </summary>
    public sealed class VariationalPatchSettings
    {
      /// <summary>
      /// Constructor with defaults
      /// </summary>
      /// <since>9.0</since>
      public VariationalPatchSettings()
      {
        Tolerance = 0.001;
        InternalTolerance = 0.01;
        AngleToleranceRadians = RhinoMath.ToRadians(1.0);
        CurvatureRelativeTolerance = 0.05; // 5% difference between non-zero curvatures
        CurvatureZeroTolerance = 0.001; // flat radius = 1000
        DegreeU = DegreeV = 5;
        SpanCountU = SpanCountV = 1;
        Domain = RhinoVariationalDomain.Molded;
        Stretching = 0;
        Bending = 0.0;
        RocBending = 1.0;
        MaxRefinements = 5;
        UVRotation = 0.0;
        InitialSurface = null;
        PreserveEdges = false;
      }

      /// <summary>
      /// Constructor that sets defaults and takes the tolerance,
      /// internal tolerance and angle tolerance from the document
      /// </summary>
      /// <param name="doc"></param>
      /// <since>9.0</since>
      public VariationalPatchSettings(RhinoDoc doc)
        : this()
      {
        Tolerance = doc.ModelAbsoluteTolerance;
        InternalTolerance = 10 * doc.ModelAbsoluteTolerance;
        AngleToleranceRadians = doc.ModelAngleToleranceRadians;
        // todo (Future): document curvature tolerances
      }

      /// <summary>
      /// Tolerance for positional (G0) constraints on edges
      /// </summary>
      /// <since>9.0</since>
      public double Tolerance { get; set; }

      /// <summary>
      /// Tolerance for positional (G0int) constraints on internal curves
      /// </summary>
      /// <since>9.0</since>
      public double InternalTolerance { get; set; }

      /// <summary>
      /// Tolerance for normal (G1) constraints
      /// </summary>
      /// <since>9.0</since>
      public double AngleToleranceRadians { get; set; }

      /// <summary>
      /// Relative curvature (G2) tolerance between curvature values that
      /// are both not smaller than <see cref="CurvatureZeroTolerance"/>.
      /// </summary>
      /// <since>9.0</since>
      public double CurvatureRelativeTolerance { get; set; }

      /// <summary>
      /// Curvature value considered to be zero.
      /// </summary>
      /// <since>9.0</since>
      public double CurvatureZeroTolerance { get; set; }
      
      /// <summary>
      /// Surface degree in U-direction
      /// </summary>
      /// <since>9.0</since>
      public int DegreeU { get; set; }

      /// <summary>
      /// Surface degree in V-direction
      /// </summary>
      /// <since>9.0</since>
      public int DegreeV { get; set; }

      /// <summary>
      /// Number of spans in U-direction
      /// </summary>
      /// <since>9.0</since>
      public int SpanCountU { get; set; }
      
      /// <summary>
      /// Number of spans in V-direction
      /// </summary>
      /// <since>9.0</since>
      public int SpanCountV { get; set; }

      /// <summary>
      /// The domain creation option
      /// </summary>
      /// <since>9.0</since>
      public RhinoVariationalDomain Domain { get; set; }

      /// <summary>
      /// Stretching to apply (default 0, better not change)
      /// </summary>
      /// <since>9.0</since>
      public double Stretching { get; set; }

      /// <summary>
      /// Bending to apply (default 0.3)
      /// </summary>
      /// <since>9.0</since>
      public double Bending { get; set; }

      /// <summary>
      /// Rate-of-change in bending to apply (default 0.7)
      /// </summary>
      /// <since>9.0</since>
      public double RocBending { get; set; }

      /// <summary>
      /// The rotation angle of the UV domain
      /// </summary>
      /// <since>9.0</since>
      public double UVRotation { get; set; }

      /// <summary>
      /// The maximum number of refinements to apply (default 5).
      /// </summary>
      /// <since>9.0</since>
      public int MaxRefinements { get; set; }

      /// <summary>
      /// The initial surface to use (default: null). The initial surface may not be rational.
      /// </summary>
      /// <since>9.0</since>
      public Surface InitialSurface { get; set; }

      /// <summary>
      /// When an initial surface has been set, use <see cref="PreserveEdges"/> to fix the surface boundary.
      /// </summary>
      /// <since>9.0</since>
      public bool PreserveEdges { get; set; }
    }

    /// <summary>
    /// This result contains additional information about the patch generation: warnings and errors and the continuity achieved.
    /// </summary>
    public sealed class VariationalPatchResult
    {
      /// <summary>
      /// Warnings generated during patch generation
      /// </summary>
      /// <since>9.0</since>
      public string Warning { get; internal set; }

      /// <summary>
      /// Errors generated during patch generation. If no result is obtained, this error can give more information about what went wrong.
      /// </summary>
      /// <since>9.0</since>
      public string Error { get; internal set; }

      /// <summary>
      /// This value will be not-null if any internal constraints were used.
      /// It will be true if those constraints were met within the internal positional tolerance.
      /// </summary>
      /// <since>9.0</since>
      public bool? G0Int { get; internal set; }

      /// <summary>
      /// This value will be not-null if any positional (G0) constraints were used.
      /// It will be true if those constraints were met within the positional tolerance.
      /// </summary>
      /// <since>9.0</since>
      public bool? G0 { get; internal set; }

      /// <summary>
      /// This value will be not-null if any tangential (G1) constraints were used.
      /// It will be true if those constraints were met within the angle tolerance.
      /// </summary>
      /// <since>9.0</since>
      public bool? G1 { get; internal set; }

      /// <summary>
      /// This value will be not-null if any curvature (G2) constraints were used.
      /// It will be true if those constraints were met within the curvature relative and zero tolerances.
      /// </summary>
      /// <since>9.0</since>
      public bool? G2 { get; internal set; }
    }

    /// <summary>
    /// Create constraints from edge curves. The edge curves may consist of wire curves and <see cref="BrepEdge"/> brep edges.
    /// </summary>
    /// <param name="edges"></param>
    /// <param name="edgeContinuities"></param>
    /// <param name="tolerance"></param>
    /// <param name="angleToleranceRadians"></param>
    /// <param name="curveConstraints">The resulting curve constraints. Note that the number of constraints
    /// can be less than the number of input edges, as edges that completely overlap are removed
    /// and edges that are tangent-continuous are merged.</param>
    /// <param name="error"></param>
    /// <returns></returns>
    internal static bool CreateVariationalCurveConstraints(IEnumerable<Curve> edges, IEnumerable<Continuity> edgeContinuities,
      double tolerance, double angleToleranceRadians,
      out IList<CurveConstraint> curveConstraints, out string error)
    {
      return CreateVariationalCurveConstraints(edges, edgeContinuities, Array.Empty<Curve>(),
        tolerance, angleToleranceRadians, out curveConstraints, out _, out error);
    }

    /// <summary>
    /// Create constraints from edge curves. The edge curves may consist of wire curves and <see cref="BrepEdge"/> brep edges.
    /// </summary>
    /// <param name="edges"></param>
    /// <param name="edgeContinuities"></param>
    /// <param name="internalCurves"></param>
    /// <param name="tolerance"></param>
    /// <param name="angleToleranceRadians"></param>
    /// <param name="curveConstraints">The resulting curve constraints. Note that the number of constraints
    /// can be less than the number of input edges, as edges that completely overlap are removed
    /// and edges that are tangent-continuous are merged.</param>
    /// <param name="internalCurveConstraints"></param>
    /// <param name="error"></param>
    /// <returns></returns>
    internal static bool CreateVariationalCurveConstraints(IEnumerable<Curve> edges, IEnumerable<Continuity> edgeContinuities,
      IEnumerable<Curve> internalCurves, double tolerance, double angleToleranceRadians,
      out IList<CurveConstraint> curveConstraints, out IList<CurveConstraint> internalCurveConstraints, out string error)
    {
      IList<int> edgeContinuityValues = edgeContinuities.Select(c =>
      {
        switch (c)
        {
          case Continuity.C0_continuous:
          case Continuity.C0_locus_continuous:
            return 0;
          case Continuity.C1_continuous:
          case Continuity.C1_locus_continuous:
          case Continuity.G1_continuous:
          case Continuity.G1_locus_continuous:
            return 1;
          case Continuity.C2_continuous:
          case Continuity.G2_continuous:
          case Continuity.C2_locus_continuous:
          case Continuity.G2_locus_continuous:
            return 2;
          default:
            return -1;
        }
      }).ToList();

      curveConstraints = new List<CurveConstraint>();
      internalCurveConstraints = new List<CurveConstraint>();

      using (SimpleArrayCurvePointer pEdges = new SimpleArrayCurvePointer(edges))
      using (SimpleArrayInt pEdgeContinuities = new SimpleArrayInt(edgeContinuityValues))
      using (SimpleArrayCurvePointer pInternalCurves = new SimpleArrayCurvePointer(internalCurves))
      using (SimpleArrayCurvePointer pMergedEdgeCurves = new SimpleArrayCurvePointer())
      using (SimpleArrayInt pMergedEdgeContinuities = new SimpleArrayInt())
      using (SimpleArrayCurvePointer pInternalSubCurves = new SimpleArrayCurvePointer())
      using (StringWrapper errorWrapper = new StringWrapper())
      {
        bool rc = UnsafeNativeMethods.RHC_RhinoCreateVariationalInput(
          pEdges.ConstPointer(),
          pEdgeContinuities.ConstPointer(),
          pInternalCurves.ConstPointer(),
          tolerance, angleToleranceRadians,
          pMergedEdgeCurves.NonConstPointer(),
          pMergedEdgeContinuities.NonConstPointer(),
          pInternalSubCurves.NonConstPointer(),
          errorWrapper.NonConstPointer
          );
        
        if (rc)
        {
          Curve[] mergedEdges = pMergedEdgeCurves.ToNonConstArray();
          int[] mergedContinuityValues = pMergedEdgeContinuities.ToArray();
          Continuity[] mergedEdgeContinuities = mergedContinuityValues.Select(c =>
          {
            switch (c)
            {
              case 0:
                return Continuity.C0_continuous;
              case 1:
                return Continuity.G1_continuous;
              case 2:
                return Continuity.G2_continuous;
              default:
                return Continuity.None;
            }
          }).ToArray();

          rc = mergedEdges.Length == mergedEdgeContinuities.Length;
          if (rc)
          {
            for (int i = 0; i < mergedEdges.Length; i++)
            {
              curveConstraints.Add(new CurveConstraint(mergedEdges[i], mergedEdgeContinuities[i]));
            }

            Curve[] internalSubCurves = pInternalSubCurves.ToNonConstArray();
            foreach (Curve internalCurve in internalSubCurves)
            {
              internalCurveConstraints.Add(new CurveConstraint(internalCurve));
            }
          }
        }

        GC.KeepAlive(internalCurves);
        GC.KeepAlive(edges);
        GC.KeepAlive(edgeContinuityValues);
        error = errorWrapper.ToString();
        return rc;
      }
      
    }

    internal static bool SupportsMatchedParameterization(IEnumerable<CurveConstraint> edges, double tolerance)
    {
      bool rc = false;
      var edgeCurves = edges.Select(e => e.Curve).ToList();
      using (SimpleArrayCurvePointer pEdges = new SimpleArrayCurvePointer(edgeCurves))
      {
        rc = UnsafeNativeMethods.RHC_RhinoSupportsMatchedParameterization(pEdges.ConstPointer(), tolerance);
      }
      GC.KeepAlive(edges);
      return rc;
    }

    internal static bool CheckVariationalCurveConstraints(IEnumerable<CurveConstraint> edges, double tolerance, double angleToleranceRadians,
      double curvatureRelativeTolerance, double curvatureZeroTolerance, bool untrimmed, out IList<TextDot> g0Warnings, out IList<TextDot> g1Warnings, out IList<TextDot> g2Warnings)
    {
      g0Warnings = new List<TextDot>();
      g1Warnings = new List<TextDot>();
      g2Warnings = new List<TextDot>();

      bool rc = true;
      var edgeCurves = edges.Select(e => e.Curve).ToList();
      var edgeContinuities = edges.Select(e => GetContinuity(e.Continuity)).ToList();
      using (SimpleArrayCurvePointer pEdges = new SimpleArrayCurvePointer(edgeCurves))
      using (SimpleArrayInt pContinuities = new SimpleArrayInt(edgeContinuities))
      using (SimpleArrayGeometryPointer pg0 = new SimpleArrayGeometryPointer())
      using (SimpleArrayGeometryPointer pg1 = new SimpleArrayGeometryPointer())
      using (SimpleArrayGeometryPointer pg2 = new SimpleArrayGeometryPointer())
      {
        rc = UnsafeNativeMethods.RHC_RhinoCheckVariationalInput(pEdges.ConstPointer(), pContinuities.ConstPointer(),
          tolerance, angleToleranceRadians, curvatureRelativeTolerance, curvatureZeroTolerance, untrimmed,
          pg0.NonConstPointer(), pg1.NonConstPointer(), pg2.NonConstPointer());

        if (rc)
        {
          foreach (var item in pg0.ToNonConstArray())
          {
            if (item is TextDot td)
              g0Warnings.Add(td);
            else
            {
              rc = false;
              break;
            }
          }
          foreach (var item in pg1.ToNonConstArray())
          {
            if (item is TextDot td)
              g1Warnings.Add(td);
            else
            {
              rc = false;
              break;
            }
          }
          foreach (var item in pg2.ToNonConstArray())
          {
            if (item is TextDot td)
              g2Warnings.Add(td);
            else
            {
              rc = false;
              break;
            }
          }
        }
      }

      GC.KeepAlive(edgeCurves);
      GC.KeepAlive(edgeContinuities);

      return rc;
    }
    /// <summary>
    /// Create a patch using variational approach from edge constraints
    /// </summary>
    /// <param name="edges">Edges with continuity constraints</param>
    /// <param name="settings">The settings to use while creating the surface</param>
    /// <param name="results">The results of the patching algorithm.</param>
    /// <returns>Trimmed surface if successful, null otherwise</returns>
    internal static Brep CreateVariationalPatch(IEnumerable<CurveConstraint> edges, VariationalPatchSettings settings, out VariationalPatchResult results)
    {
      return CreateVariationalPatch(null, edges, Array.Empty<CurveConstraint>(), Array.Empty<PointConstraint>(), settings, out results);
    }
    
    /// <summary>
    /// Create a patch using variational approach from edge constraints
    /// </summary>
    /// <param name="doc">The Rhino document. Use null if not available.</param>
    /// <param name="edges">Edges with continuity constraints</param>
    /// <param name="settings">The settings to use while creating the surface</param>
    /// <param name="results">The results of the patching algorithm.</param>
    /// <returns>Trimmed surface if successful, null otherwise</returns>
    internal static Brep CreateVariationalPatch(RhinoDoc doc, IEnumerable<CurveConstraint> edges, VariationalPatchSettings settings, out VariationalPatchResult results)
    {
      return CreateVariationalPatch(doc, edges, Array.Empty<CurveConstraint>(), Array.Empty<PointConstraint>(), settings, out results);
    }

    /// <summary>
    /// Create a patch using variational approach from edge constraints, internal constraints and point constraints
    /// </summary>
    /// <param name="edges">Edges with continuity constraints</param>
    /// <param name="internalCurves">Internal curves (may be empty)</param>
    /// <param name="points">Internal points (may be empty)</param>
    /// <param name="settings">The settings to use while creating the surface</param>
    /// <param name="results">The results of the patching algorithm.</param>
    /// <returns>Trimmed surface if successful, null otherwise</returns>
    internal static Brep CreateVariationalPatch(IEnumerable<CurveConstraint> edges,
      IEnumerable<CurveConstraint> internalCurves, IEnumerable<PointConstraint> points,
      VariationalPatchSettings settings, out VariationalPatchResult results)
    {
      CancellationToken token = CancellationToken.None;

      return CreateVariationalPatch(null, edges, internalCurves, points, settings,
        true, token, null, out results);
    }

    /// <summary>
    /// Create a patch using variational approach from edge constraints, internal constraints and point constraints
    /// </summary>
    /// <param name="doc">The Rhino document. Use null if not available.</param>
    /// <param name="edges">Edges with continuity constraints</param>
    /// <param name="internalCurves">Internal curves (may be empty)</param>
    /// <param name="points">Internal points (may be empty)</param>
    /// <param name="settings">The settings to use while creating the surface</param>
    /// <param name="results">The results of the patching algorithm.</param>
    /// <returns>Trimmed surface if successful, null otherwise</returns>
    internal static Brep CreateVariationalPatch(RhinoDoc doc, IEnumerable<CurveConstraint> edges,
      IEnumerable<CurveConstraint> internalCurves, IEnumerable<PointConstraint> points,
      VariationalPatchSettings settings, out VariationalPatchResult results)
    {
      CancellationToken token = CancellationToken.None;

      return CreateVariationalPatch(doc, edges, internalCurves, points, settings,
        true, token, null, out results);
    }

    /// <summary>
    /// Create a patch using variational approach
    /// </summary>
    /// <param name="edges">Edges with continuity constraints</param>
    /// <param name="internalCurves">Internal curves</param>
    /// <param name="points">Internal points</param>
    /// <param name="settings">The settings to use while creating the surface</param>
    /// <param name="multiThreading">Use multi-threading during the calculation</param>
    /// <param name="cancelToken">The cancellation token.</param>
    /// <param name="progress">The provider for progress updates.</param>
    /// <param name="results">The results of the patching algorithm.</param>
    /// <returns>Trimmed surface if successful, null otherwise</returns>
    /// <since>9.0</since>
    public static Brep CreateVariationalPatch(IEnumerable<CurveConstraint> edges, IEnumerable<CurveConstraint> internalCurves,
      IEnumerable<PointConstraint> points, VariationalPatchSettings settings,
      bool multiThreading, CancellationToken cancelToken, IProgress<double> progress, out VariationalPatchResult results)
    {
      return CreateVariationalPatch(null, edges, internalCurves, points, settings, multiThreading, cancelToken, progress, out results);
    }

    private static int GetContinuity(Continuity c)
      {
        switch (c)
        {
          case Continuity.C0_continuous:
          case Continuity.C0_locus_continuous:
            return 0;
          case Continuity.C1_continuous:
          case Continuity.C1_locus_continuous:
          case Continuity.G1_continuous:
          case Continuity.G1_locus_continuous:
            return 1;
          case Continuity.C2_continuous:
          case Continuity.C2_locus_continuous:
          case Continuity.G2_continuous:
          case Continuity.G2_locus_continuous:
            return 2;
          default:
            return -1;
        }
      }

    /// <summary>
    /// Create a patch using variational approach
    /// </summary>
    /// <param name="doc">The Rhino document. Use null if not available.</param>
    /// <param name="edges">Edges with continuity constraints</param>
    /// <param name="internalCurves">Internal curves</param>
    /// <param name="points">Internal points</param>
    /// <param name="settings">The settings to use while creating the surface</param>
    /// <param name="multiThreading">Use multi-threading during the calculation</param>
    /// <param name="cancelToken">The cancellation token.</param>
    /// <param name="progress">The provider for progress updates.</param>
    /// <param name="results">The results of the patching algorithm.</param>
    /// <returns>Trimmed surface if successful, null otherwise</returns>
    /// <since>9.0</since>
    public static Brep CreateVariationalPatch(RhinoDoc doc, IEnumerable<CurveConstraint> edges, IEnumerable<CurveConstraint> internalCurves,
      IEnumerable<PointConstraint> points, VariationalPatchSettings settings,
      bool multiThreading, CancellationToken cancelToken, IProgress<double> progress, out VariationalPatchResult results)
    {
      using (SimpleArrayCurvePointer pEdges = new SimpleArrayCurvePointer(edges.Select(e => e.Curve)))
      using (SimpleArrayCurvePointer pCurves = new SimpleArrayCurvePointer(internalCurves.Select(e => e.Curve)))
      using (SimpleArrayPoint3d pPoints = new SimpleArrayPoint3d(points.Select(p => p.Point)))
      using (SimpleArrayInt pContinuities = new SimpleArrayInt(edges.Select(e => GetContinuity(e.Continuity))))
      {
        using (StringWrapper warningWrapper = new StringWrapper())
        using (StringWrapper errorWrapper = new StringWrapper())
        {
          Interop.MarshalProgressAndCancelToken(cancelToken, progress, out IntPtr pTerminator,
            out int progressSerialNumber, out var reporter, out var terminator);

          bool g0internal = false, g0 = false, g1 = false, g2 = false;

          int eDomain = (int)settings.Domain;
          IntPtr pResult;
          try
          {
            pResult = UnsafeNativeMethods.RHC_RhinoCreateVariationalPatch(
              pEdges.NonConstPointer(),
              pCurves.NonConstPointer(),
              pPoints.NonConstPointer(),
              pContinuities.NonConstPointer(),
              settings.DegreeU, settings.DegreeV,
              settings.SpanCountU, settings.SpanCountV,
              settings.Stretching, settings.Bending, settings.RocBending,
              settings.UVRotation,
              settings.MaxRefinements,
              eDomain,
              multiThreading,
              settings.InitialSurface?.ConstPointer() ?? IntPtr.Zero,
              settings.PreserveEdges,
              pTerminator,
              doc?.RuntimeSerialNumber ?? 0,
              progressSerialNumber,
              settings.Tolerance,
              settings.AngleToleranceRadians,
              settings.CurvatureRelativeTolerance,
              settings.CurvatureZeroTolerance,
              settings.InternalTolerance,
              ref g0internal, ref g0, ref g1, ref g2,
              warningWrapper.NonConstPointer, errorWrapper.NonConstPointer);
            GC.KeepAlive(settings.InitialSurface);
          }
          finally
          {
            if (terminator != null) terminator.Dispose();
            if (reporter != null) reporter.Disable();
          }

          results = new()
          {
            Error = errorWrapper.ToString(),
            Warning = warningWrapper.ToString(),
            G0Int = ( internalCurves.Any() || points.Any() ) ? g0internal : new bool?(),
            G0 = edges.Any(e => GetContinuity(e.Continuity) >= 0) ? g0 : new bool?(),
            G1 = edges.Any(e => GetContinuity(e.Continuity) >= 1) ? g1 : new bool?(),
            G2 = edges.Any(e => GetContinuity(e.Continuity) >= 2) ? g2 : new bool?()
          };

          Brep brep = null;
          if (pResult != IntPtr.Zero)
          {
            brep = new Brep(pResult, null);
          }

          return brep;
        }
      }
    }

    #endregion

    /// <summary>
    /// Offsets a Brep.
    /// </summary>
    /// <param name="brep">The Brep to offset.</param>
    /// <param name="distance">
    /// The distance to offset. This is a signed distance value with respect to
    /// face normals and flipped faces.
    /// </param>
    /// <param name="solid">
    /// If true, then the function makes a closed solid from the input and offset
    /// surfaces by lofting a ruled surface between all of the matching edges.
    /// </param>
    /// <param name="extend">
    /// If true, then the function maintains the sharp corners when the original
    /// surfaces have sharps corner. If False, then the function creates fillets
    /// at sharp corners in the original surfaces.
    /// </param>
    /// <param name="tolerance">The offset tolerance.</param>
    /// <param name="outBlends">The results of the calculation.</param>
    /// <param name="outWalls">The results of the calculation.</param>
    /// <returns>
    /// Array of Breps if successful. If the function succeeds in offsetting, a
    /// single Brep will be returned. Otherwise, the array will contain the 
    /// offset surfaces, outBlends will contain the set of blends used to fill
    /// in gaps (if extend is false), and outWalls will contain the set of wall
    /// surfaces that was supposed to join the offset to the original (if solid
    /// is true).
    /// </returns>
    /// <since>6.0</since>
    public static Brep[] CreateOffsetBrep(Brep brep, double distance, bool solid, bool extend, double tolerance, out Brep[] outBlends, out Brep[] outWalls)
    {
      outBlends = null;
      outWalls = null;

      return CreateOffsetBrep(
        brep,
        distance,
        solid,
        extend,
        true,
        tolerance,
        out outBlends,
        out outWalls
        );
    }

    /// <summary>
    /// Offsets a Brep.
    /// </summary>
    /// <param name="brep">The Brep to offset.</param>
    /// <param name="distance">
    /// The distance to offset. This is a signed distance value with respect to
    /// face normals and flipped faces.
    /// </param>
    /// <param name="solid">
    /// If true, then the function makes a closed solid from the input and offset
    /// surfaces by lofting a ruled surface between all of the matching edges.
    /// </param>
    /// <param name="extend">
    /// If true, then the function maintains the sharp corners when the original
    /// surfaces have sharps corner. If False, then the function creates fillets
    /// at sharp corners in the original surfaces.
    /// </param>
    /// <param name="shrink">
    /// If true, then the function shrinks the underlying surfaces to their face's outer boundary loop.
    /// </param>
    /// <param name="tolerance">The offset tolerance.</param>
    /// <param name="outBlends">The results of the calculation.</param>
    /// <param name="outWalls">The results of the calculation.</param>
    /// <returns>
    /// Array of Breps if successful. If the function succeeds in offsetting, a
    /// single Brep will be returned. Otherwise, the array will contain the 
    /// offset surfaces, outBlends will contain the set of blends used to fill
    /// in gaps (if extend is false), and outWalls will contain the set of wall
    /// surfaces that was supposed to join the offset to the original (if solid
    /// is true).
    /// </returns>
    /// <since>7.5</since>
    public static Brep[] CreateOffsetBrep(Brep brep, double distance, bool solid, bool extend, bool shrink, double tolerance, out Brep[] outBlends, out Brep[] outWalls)
    {
      if (brep == null) throw new ArgumentNullException(nameof(brep));

      outBlends = null;
      outWalls = null;

      var ptr_const_brep = brep.ConstPointer();

      using (var out_breps = new SimpleArrayBrepPointer())
      using (var out_blends = new SimpleArrayBrepPointer())
      using (var out_walls = new SimpleArrayBrepPointer())
      {
        var ptr_out_breps = out_breps.NonConstPointer();
        var ptr_out_blends = out_blends.NonConstPointer();
        var ptr_out_walls = out_walls.NonConstPointer();

        var rc = UnsafeNativeMethods.RHC_RhinoOffsetBrep(ptr_const_brep, distance, solid, extend, shrink, tolerance, ptr_out_breps, ptr_out_blends, ptr_out_walls);
        if (rc)
        {
          outBlends = out_blends.ToNonConstArray();
          outWalls = out_walls.ToNonConstArray();
          return out_breps.ToNonConstArray();
        }

        GC.KeepAlive(brep);
        return new Brep[0];
      }
    }


#endif

#if RHINO_SDK

    /// <summary>
    /// Recursively removes any Brep face with a naked edge. This function is only useful for non-manifold Breps.
    /// </summary>
    /// <returns>true if successful, false if everything is removed or if the result has any Brep edges with more than two Brep trims.
    /// </returns>
    /// <since>7.0</since>
    public bool RemoveFins()
    {
      IntPtr ptr_this = NonConstPointer();
      bool rc = UnsafeNativeMethods.RHC_RhinoRemoveBrepFins(ptr_this);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// Joins two naked edges, or edges that are coincident or close together, from two Breps.
    /// </summary>
    /// <param name="brep0">The first Brep.</param>
    /// <param name="edgeIndex0">The edge index on the first Brep.</param>
    /// <param name="brep1">The second Brep.</param>
    /// <param name="edgeIndex1">The edge index on the second Brep.</param>
    /// <param name="joinTolerance">The join tolerance.</param>
    /// <returns>The resulting Brep if successful, null on failure.</returns>
    /// <since>6.0</since>
    public static Brep CreateFromJoinedEdges(Brep brep0, int edgeIndex0, Brep brep1, int edgeIndex1, double joinTolerance)
    {
      if (brep0 == null) { throw new ArgumentNullException(nameof(brep0)); }
      if (brep1 == null) { throw new ArgumentNullException(nameof(brep1)); }
      IntPtr ptr_const_brep0 = brep0.ConstPointer();
      IntPtr ptr_const_brep1 = brep1.ConstPointer();
      IntPtr ptr_newbrep = UnsafeNativeMethods.RHC_RhinoJoinEdges2(ptr_const_brep0, edgeIndex0, ptr_const_brep1, edgeIndex1, joinTolerance);
      Runtime.CommonObject.GcProtect(brep0, brep1);
      return ptr_newbrep != IntPtr.Zero ? new Brep(ptr_newbrep, null) : null;
    }

    /// <summary>
    /// Constructs one or more Breps by lofting through a set of curves.
    /// </summary>
    /// <param name="curves">
    /// The curves to loft through. This function will not perform any curve sorting. You must pass in
    /// curves in the order you want them lofted. This function will not adjust the directions of open
    /// curves. Use Curve.DoDirectionsMatch and Curve.Reverse to adjust the directions of open curves.
    /// This function will not adjust the seams of closed curves. Use Curve.ChangeClosedCurveSeam to
    /// adjust the seam of closed curves.
    /// </param>
    /// <param name="start">
    /// Optional starting point of loft. Use Point3d.Unset if you do not want to include a start point.
    /// </param>
    /// <param name="end">
    /// Optional ending point of loft. Use Point3d.Unset if you do not want to include an end point.
    /// </param>
    /// <param name="loftType">type of loft to perform.</param>
    /// <param name="closed">true if the last curve in this loft should be connected back to the first one.</param>
    /// <returns>
    /// Constructs a closed surface, continuing the surface past the last curve around to the
    /// first curve. Available when you have selected three shape curves.
    /// </returns>
    /// <example>
    /// <code source='examples\vbnet\ex_loft.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_loft.cs' lang='cs'/>
    /// <code source='examples\py\ex_loft.py' lang='py'/>
    /// </example>
    /// <since>5.0</since>
    public static Brep[] CreateFromLoft(IEnumerable<Curve> curves, Point3d start, Point3d end, LoftType loftType, bool closed)
    {
      return LoftHelper(curves, start, end, false, false, null, null, loftType, 0, 0, 0.0, 0.0, closed);
    }
    /// <summary>
    /// Constructs one or more Breps by lofting through a set of curves.
    /// </summary>
    /// <param name="curves">
    /// The curves to loft through. This function will not perform any curve sorting. You must pass in
    /// curves in the order you want them lofted. This function will not adjust the directions of open
    /// curves. Use Curve.DoDirectionsMatch and Curve.Reverse to adjust the directions of open curves.
    /// This function will not adjust the seams of closed curves. Use Curve.ChangeClosedCurveSeam to
    /// adjust the seam of closed curves.
    /// </param>
    /// <param name="start">
    /// Optional starting point of loft. Use Point3d.Unset if you do not want to include a start point.
    /// </param>
    /// <param name="end">
    /// Optional ending point of loft. Use Point3d.Unset if you do not want to include an end point.
    /// </param>
    /// <param name="loftType">type of loft to perform.</param>
    /// <param name="closed">true if the last curve in this loft should be connected back to the first one.</param>
    /// <param name="angleTol">angle tolerance, in radians, used to perform the loft.</param>
    /// <returns>
    /// Constructs a closed surface, continuing the surface past the last curve around to the
    /// first curve. Available when you have selected three shape curves.
    /// </returns>
    /// <example>
    /// <code source='examples\vbnet\ex_loft.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_loft.cs' lang='cs'/>
    /// <code source='examples\py\ex_loft.py' lang='py'/>
    /// </example>
    /// <since>8.21</since>
    public static Brep[] CreateFromLoft(IEnumerable<Curve> curves, Point3d start, Point3d end, LoftType loftType, bool closed, double angleTol)
    {
      return LoftHelper(curves, start, end, false, false, null, null, loftType, 0, 0, 0.0, angleTol, closed);
    }
    /// <summary>
    /// Constructs one or more Breps by lofting through a set of curves. Input for the loft is simplified by
    /// rebuilding to a specified number of control points.
    /// </summary>
    /// <param name="curves">
    /// The curves to loft through. This function will not perform any curve sorting. You must pass in
    /// curves in the order you want them lofted. This function will not adjust the directions of open
    /// curves. Use Curve.DoDirectionsMatch and Curve.Reverse to adjust the directions of open curves.
    /// This function will not adjust the seams of closed curves. Use Curve.ChangeClosedCurveSeam to
    /// adjust the seam of closed curves.
    /// </param>
    /// <param name="start">
    /// Optional starting point of loft. Use Point3d.Unset if you do not want to include a start point.
    /// </param>
    /// <param name="end">
    /// Optional ending point of lost. Use Point3d.Unset if you do not want to include an end point.
    /// </param>
    /// <param name="loftType">type of loft to perform.</param>
    /// <param name="closed">true if the last curve in this loft should be connected back to the first one.</param>
    /// <param name="rebuildPointCount">A number of points to use while rebuilding the curves. 0 leaves turns this parameter off.</param>
    /// <returns>
    /// Constructs a closed surface, continuing the surface past the last curve around to the
    /// first curve. Available when you have selected three shape curves.
    /// </returns>
    /// <since>5.0</since>
    public static Brep[] CreateFromLoftRebuild(IEnumerable<Curve> curves, Point3d start, Point3d end, LoftType loftType, bool closed, int rebuildPointCount)
    {
      return LoftHelper(curves, start, end, false, false, null, null, loftType, 1, rebuildPointCount, 0.0, 0.0, closed);
    }
    /// <summary>
    /// Constructs one or more Breps by lofting through a set of curves. Input for the loft is simplified by
    /// rebuilding to a specified number of control points.
    /// </summary>
    /// <param name="curves">
    /// The curves to loft through. This function will not perform any curve sorting. You must pass in
    /// curves in the order you want them lofted. This function will not adjust the directions of open
    /// curves. Use Curve.DoDirectionsMatch and Curve.Reverse to adjust the directions of open curves.
    /// This function will not adjust the seams of closed curves. Use Curve.ChangeClosedCurveSeam to
    /// adjust the seam of closed curves.
    /// </param>
    /// <param name="start">
    /// Optional starting point of loft. Use Point3d.Unset if you do not want to include a start point.
    /// </param>
    /// <param name="end">
    /// Optional ending point of lost. Use Point3d.Unset if you do not want to include an end point.
    /// </param>
    /// <param name="loftType">type of loft to perform.</param>
    /// <param name="closed">true if the last curve in this loft should be connected back to the first one.</param>
    /// <param name="angleTol">angle tolerance, in radians, used to perform the loft.</param>
    /// <param name="rebuildPointCount">A number of points to use while rebuilding the curves. 0 leaves turns this parameter off.</param>
    /// <returns>
    /// Constructs a closed surface, continuing the surface past the last curve around to the
    /// first curve. Available when you have selected three shape curves.
    /// </returns>
    /// <since>8.21</since>
    public static Brep[] CreateFromLoftRebuild(IEnumerable<Curve> curves, Point3d start, Point3d end, LoftType loftType, bool closed, double angleTol, int rebuildPointCount)
    {
      return LoftHelper(curves, start, end, false, false, null, null, loftType, 1, rebuildPointCount, 0.0, angleTol, closed);
    }
    /// <summary>
    /// Constructs one or more Breps by lofting through a set of curves. Input for the loft is simplified by
    /// refitting to a specified tolerance.
    /// </summary>
    /// <param name="curves">
    /// The curves to loft through. This function will not perform any curve sorting. You must pass in
    /// curves in the order you want them lofted. This function will not adjust the directions of open
    /// curves. Use Curve.DoDirectionsMatch and Curve.Reverse to adjust the directions of open curves.
    /// This function will not adjust the seams of closed curves. Use Curve.ChangeClosedCurveSeam to
    /// adjust the seam of closed curves.
    /// </param>
    /// <param name="start">
    /// Optional starting point of loft. Use Point3d.Unset if you do not want to include a start point.
    /// </param>
    /// <param name="end">
    /// Optional ending point of lost. Use Point3d.Unset if you do not want to include an end point.
    /// </param>
    /// <param name="loftType">type of loft to perform.</param>
    /// <param name="closed">true if the last curve in this loft should be connected back to the first one.</param>
    /// <param name="refitTolerance">A distance to use in refitting, or 0 if you want to turn this parameter off.</param>
    /// <returns>
    /// Constructs a closed surface, continuing the surface past the last curve around to the
    /// first curve. Available when you have selected three shape curves.
    /// </returns>
    /// <since>5.0</since>
    public static Brep[] CreateFromLoftRefit(IEnumerable<Curve> curves, Point3d start, Point3d end, LoftType loftType, bool closed, double refitTolerance)
    {
      return LoftHelper(curves, start, end, false, false, null, null, loftType, 2, 0, refitTolerance, 0.0, closed);
    }
    /// <summary>
    /// Constructs one or more Breps by lofting through a set of curves. Input for the loft is simplified by
    /// refitting to a specified tolerance.
    /// </summary>
    /// <param name="curves">
    /// The curves to loft through. This function will not perform any curve sorting. You must pass in
    /// curves in the order you want them lofted. This function will not adjust the directions of open
    /// curves. Use Curve.DoDirectionsMatch and Curve.Reverse to adjust the directions of open curves.
    /// This function will not adjust the seams of closed curves. Use Curve.ChangeClosedCurveSeam to
    /// adjust the seam of closed curves.
    /// </param>
    /// <param name="start">
    /// Optional starting point of loft. Use Point3d.Unset if you do not want to include a start point.
    /// </param>
    /// <param name="end">
    /// Optional ending point of lost. Use Point3d.Unset if you do not want to include an end point.
    /// </param>
    /// <param name="loftType">type of loft to perform.</param>
    /// <param name="closed">true if the last curve in this loft should be connected back to the first one.</param>
    /// <param name="angleTol">angle tolerance, in radians, used to perform the loft.</param>
    /// <param name="refitTolerance">A distance to use in refitting, or 0 if you want to turn this parameter off.</param>
    /// <returns>
    /// Constructs a closed surface, continuing the surface past the last curve around to the
    /// first curve. Available when you have selected three shape curves.
    /// </returns>
    /// <since>8.21</since>
    public static Brep[] CreateFromLoftRefit(IEnumerable<Curve> curves, Point3d start, Point3d end, LoftType loftType, bool closed, double angleTol, double refitTolerance)
    {
      return LoftHelper(curves, start, end, false, false, null, null, loftType, 2, 0, refitTolerance, angleTol, closed);
    }
    /// <summary>
    /// Constructs one or more Breps by lofting through a set of curves, optionally matching start and
    /// end tangents of surfaces when first and/or last loft curves are surface edges
    /// </summary>
    /// <param name="curves">
    /// The curves to loft through. This function will not perform any curve sorting. You must pass in
    /// curves in the order you want them lofted. This function will not adjust the directions of open
    /// curves. Use Curve.DoDirectionsMatch and Curve.Reverse to adjust the directions of open curves.
    /// This function will not adjust the seams of closed curves. Use Curve.ChangeClosedCurveSeam to
    /// adjust the seam of closed curves.
    /// </param>
    /// <param name="start">
    /// Optional starting point of loft. Use Point3d.Unset if you do not want to include a start point.
    /// "start" and "StartTangent" cannot both be true.
    /// </param>
    /// <param name="end">
    /// Optional ending point of loft. Use Point3d.Unset if you do not want to include an end point.
    /// "end and "EndTangent" cannot both be true.
    /// </param>
    /// <param name="StartTangent">
    /// If StartTangent is true and the first loft curve is a surface edge, the loft will match the tangent 
    /// of the surface behind that edge.
    /// </param>
    /// <param name="EndTangent">
    /// If EndTangent is true and the first loft curve is a surface edge, the loft will match the tangent 
    /// of the surface behind that edge.
    /// </param>
    /// <param name="StartTrim">
    /// BrepTrim from the surface edge where start tangent is to be matched
    /// </param>
    /// <param name="EndTrim">
    /// BrepTrim from the surface edge where end tangent is to be matched
    /// </param>
    /// <param name="loftType">type of loft to perform.</param>
    /// <param name="closed">true if the last curve in this loft should be connected back to the first one.</param>
    /// <returns>
    /// Constructs a closed surface, continuing the surface past the last curve around to the
    /// first curve. Available when you have selected three shape curves.
    /// </returns>
    /// <since>7.0</since>
    public static Brep[] CreateFromLoft(IEnumerable<Curve> curves, Point3d start, Point3d end,
      bool StartTangent, bool EndTangent, BrepTrim StartTrim, BrepTrim EndTrim,
      LoftType loftType, bool closed)
    {
      return LoftHelper(curves, start, end, StartTangent, EndTangent, StartTrim, EndTrim, loftType, 0, 0, 0.0, 0.0, closed);
    }

    static Brep[] LoftHelper(IEnumerable<Curve> curves, Point3d start, Point3d end, bool StartTangent, bool EndTangent,
      BrepTrim start_trim, BrepTrim end_trim, LoftType loftType, int simplifyMethod, int rebuildCount, double refitTol, double angleTol, bool closed)
    {
      using (var curve_array = new SimpleArrayCurvePointer(curves))
      using (var brep_array = new SimpleArrayBrepPointer())
      {
        IntPtr const_ptr_curves = curve_array.ConstPointer();
        IntPtr ptr_breps = brep_array.NonConstPointer();
        IntPtr pStartTrim = null == start_trim ? IntPtr.Zero : start_trim.ConstPointer();
        IntPtr pEndTrim = null == end_trim ? IntPtr.Zero : end_trim.ConstPointer();
        UnsafeNativeMethods.RHC_RhinoSdkLoft(const_ptr_curves, start, end, StartTangent, EndTangent, pStartTrim, pEndTrim,
          (int)loftType, simplifyMethod, rebuildCount, refitTol, angleTol, closed, ptr_breps);
        GC.KeepAlive(curves);
        GC.KeepAlive(start_trim);
        GC.KeepAlive(end_trim);
        return brep_array.ToNonConstArray();
      }
    }
    /// <summary>
    /// CreatePlanarUnion
    /// </summary>
    /// <param name="breps">The planar regions on which to perform the union operation.</param>
    /// <param name="plane">The plane in which all the input breps lie</param>
    /// <param name="tolerance">Tolerance to use for union operation.</param>
    /// <returns>An array of Brep results or null on failure.</returns>
    /// <since>7.0</since>
    public static Brep[] CreatePlanarUnion(IEnumerable<Brep> breps, Plane plane, double tolerance)
    {
      using (var input = new SimpleArrayBrepPointer())
      using (var output = new SimpleArrayBrepPointer())
      {
        foreach (var brep in breps)
          input.Add(brep, true);

        IntPtr const_ptr_input = input.ConstPointer();
        IntPtr ptr_output = output.NonConstPointer();

        bool rc = UnsafeNativeMethods.RHC_RhPlanarUnion(const_ptr_input, ref plane, tolerance, ptr_output);
        GC.KeepAlive(breps);
        if (rc) return output.ToNonConstArray();
      }
      return null;
    }

    /// <summary>
    /// CreatePlanarUnion
    /// </summary>
    /// <param name="b0">The first brep to union.</param>
    /// <param name="b1">The first brep to union.</param>
    /// <param name="plane">The plane in which all the input breps lie</param>
    /// <param name="tolerance">Tolerance to use for union operation.</param>
    /// <returns>An array of Brep results or null on failure.</returns>
    /// <since>7.0</since>
    public static Brep[] CreatePlanarUnion(Brep b0, Brep b1, Plane plane, double tolerance)
    {
      using (var output = new SimpleArrayBrepPointer())
      {
        IntPtr ptr_output = output.NonConstPointer();

        bool rc = UnsafeNativeMethods.RHC_RhPlanarUnion2(b0.ConstPointer(), b1.ConstPointer(), ref plane, tolerance, ptr_output);
        GC.KeepAlive(b0);
        GC.KeepAlive(b1);
        if (rc) return output.ToNonConstArray();
      }
      return null;
    }

    /// <summary>
    /// CreatePlanarDifference
    /// </summary>
    /// <param name="b0">The first brep to intersect.</param>
    /// <param name="b1">The first brep to intersect.</param>
    /// <param name="plane">The plane in which all the input breps lie</param>
    /// <param name="tolerance">Tolerance to use for Difference operation.</param>
    /// <returns>An array of Brep results or null on failure.</returns>
    /// <since>7.0</since>
    public static Brep[] CreatePlanarDifference(Brep b0, Brep b1, Plane plane, double tolerance)
    {
      using (var output = new SimpleArrayBrepPointer())
      {
        IntPtr ptr_output = output.NonConstPointer();

        bool rc = UnsafeNativeMethods.RHC_RhPlanarDifference(b0.ConstPointer(), b1.ConstPointer(), ref plane, tolerance, ptr_output);
        GC.KeepAlive(b0);
        GC.KeepAlive(b1);
        if (rc) return output.ToNonConstArray();
      }
      return null;
    }
    /// <summary>
    /// CreatePlanarIntersection
    /// </summary>
    /// <param name="b0">The first brep to intersect.</param>
    /// <param name="b1">The second brep to intersect.</param>
    /// <param name="plane">The plane in which all the input breps lie</param>
    /// <param name="tolerance">Tolerance to use for intersection operation.</param>
    /// <returns>An array of Brep results or null on failure.</returns>
    /// <since>7.0</since>
    public static Brep[] CreatePlanarIntersection(Brep b0, Brep b1, Plane plane, double tolerance)
    {
      using (var output = new SimpleArrayBrepPointer())
      {
        IntPtr ptr_output = output.NonConstPointer();

        bool rc = UnsafeNativeMethods.RHC_RhPlanarRegionIntersection(b0.ConstPointer(), b1.ConstPointer(), ref plane, tolerance, ptr_output);
        GC.KeepAlive(b0);
        GC.KeepAlive(b1);
        if (rc) return output.ToNonConstArray();
      }
      return null;
    }

    /// <summary>
    /// Compute the Boolean Union of a set of Breps.
    /// </summary>
    /// <param name="breps">Breps to union.</param>
    /// <param name="tolerance">Tolerance to use for union operation.</param>
    /// <returns>An array of Brep results or null on failure.</returns>
    /// <remarks>
    /// Breps that have never been added to a document may need preparing first, or
    /// this method can fail, or return an unexpected result. See
    /// Brep.PrepareForBooleans.
    /// </remarks>
    /// <since>5.0</since>
    public static Brep[] CreateBooleanUnion(IEnumerable<Brep> breps, double tolerance)
    {
      return CreateBooleanUnion(breps, tolerance, true);
    }

    /// <summary>
    /// Compute the Boolean Union of a set of Breps.
    /// </summary>
    /// <param name="breps">Breps to union.</param>
    /// <param name="tolerance">Tolerance to use for union operation.</param>
    /// <param name="manifoldOnly">If true, non-manifold input breps are ignored.</param>
    /// <returns>An array of Brep results or null on failure.</returns>
    /// <remarks>
    /// Breps that have never been added to a document may need preparing first, or
    /// this method can fail, or return an unexpected result. See
    /// Brep.PrepareForBooleans.
    /// </remarks>
    /// <since>6.0</since>
    public static Brep[] CreateBooleanUnion(IEnumerable<Brep> breps, double tolerance, bool manifoldOnly)
    {
      // 30-Mar-2016 Dale Fugier http://mcneel.myjetbrains.com/youtrack/issue/RH-31606
      // Add manifoldOnly parameter
      using (var input = new SimpleArrayBrepPointer())
      using (var output = new SimpleArrayBrepPointer())
      {
        foreach (var brep in breps)
          input.Add(brep, true);

        IntPtr const_ptr_input = input.ConstPointer();
        IntPtr ptr_output = output.NonConstPointer();

        int join_count = UnsafeNativeMethods.RHC_RhinoBooleanUnion(const_ptr_input, ptr_output, tolerance, manifoldOnly);
        GC.KeepAlive(breps);
        return join_count > 0 ? output.ToNonConstArray() : null;
      }
    }

    /// <summary>
    /// Compute the Boolean Union of a set of Breps.
    /// </summary>
    /// <param name="breps">Breps to union.</param>
    /// <param name="tolerance">Tolerance to use for union operation.</param>
    /// <param name="manifoldOnly">If true, non-manifold input breps are ignored.</param>
    /// <param name="nakedEdgePoints">
    /// If Boolean failed because the intersection hit a naked edge, a point will be added where the intersection hits the edge.
    /// </param>
    /// <param name="badIntersectionPoints">
    /// If Boolean failed because an intersection ends on the interior of both surfaces, a point is added.This happens when the surface intersector fails.
    /// </param>
    /// <param name="nonManifoldEdgePoints">
    /// If Boolean failed because the intersection hit a non-manifold edge, a point will be added where the intersection hits the edge.
    /// </param>
    /// <returns>An array of Brep results or null on failure.</returns>
    /// <remarks>
    /// Breps that have never been added to a document may need preparing first, or
    /// this method can fail, or return an unexpected result. See
    /// Brep.PrepareForBooleans.
    /// </remarks>
    /// <since>8.0</since>
    public static Brep[] CreateBooleanUnion(IEnumerable<Brep> breps, double tolerance, bool manifoldOnly, out Point3d[] nakedEdgePoints, out Point3d[] badIntersectionPoints, out Point3d[] nonManifoldEdgePoints)
    {
      nakedEdgePoints = Array.Empty<Point3d>();
      badIntersectionPoints = Array.Empty<Point3d>();
      nonManifoldEdgePoints = Array.Empty<Point3d>();

      using (var input = new SimpleArrayBrepPointer())
      using (var output = new SimpleArrayBrepPointer())
      using (var outNakedEdgePoints = new SimpleArrayPoint3d())
      using (var outBadIntersectionPoints = new SimpleArrayPoint3d())
      using (var outNonmanifoldEdgePoints = new SimpleArrayPoint3d())
      {
        foreach (var brep in breps)
          input.Add(brep, true);

        IntPtr const_ptr_input = input.ConstPointer();
        IntPtr ptr_output = output.NonConstPointer();
        IntPtr ptr_nakedEdgePoints = outNakedEdgePoints.NonConstPointer();
        IntPtr ptr_badIntersectionPoints = outBadIntersectionPoints.NonConstPointer();
        IntPtr ptr_nonManifoldEdgePoints = outNonmanifoldEdgePoints.NonConstPointer();

        int join_count = UnsafeNativeMethods.RHC_RhinoBooleanUnion2(const_ptr_input, ptr_output, tolerance, manifoldOnly, ptr_nakedEdgePoints, ptr_badIntersectionPoints, ptr_nonManifoldEdgePoints);

        // Always return
        nakedEdgePoints = outNakedEdgePoints.ToArray();
        badIntersectionPoints = outBadIntersectionPoints.ToArray();
        nonManifoldEdgePoints = outNonmanifoldEdgePoints.ToArray();

        GC.KeepAlive(breps);
        return join_count > 0 ? output.ToNonConstArray() : null;
      }
    }

    /// <summary>
    /// Compute the Boolean Union of a set of Breps, reporting which inputs produced each result.
    /// </summary>
    /// <param name="breps">Breps to union. May not contain nulls.</param>
    /// <param name="tolerance">Tolerance to use for union operation.</param>
    /// <param name="manifoldOnly">If true, non-manifold input breps are ignored.</param>
    /// <param name="indexMap">
    /// indexMap[i] holds the positions in <paramref name="breps"/> of the inputs that produced
    /// result i. Null when this method returns null.
    /// </param>
    /// <returns>
    /// An array of Brep results or null on failure. May be empty when the union produced no
    /// geometry.
    /// </returns>
    /// <remarks>
    /// A union result can come from several inputs, so this reports a list per result where
    /// <see cref="CreateBooleanDifferenceWithIndexMap"/> reports one index.
    ///
    /// The indices name the group of inputs a result was built from, which is not always the
    /// same as the inputs its geometry reached: a result made of disconnected pieces is
    /// separated into one result per piece, and each piece names the whole group.
    ///
    /// An input absorbed by another contributes no geometry and appears in no entry of
    /// <paramref name="indexMap"/>. An input the operation could not use is absent in the same
    /// way: one that is non-manifold when <paramref name="manifoldOnly"/> is true, or one the
    /// Boolean kernel cannot accept. An input whose shells are disjoint produces one result per
    /// shell, and each of those names it.
    ///
    /// A null element in <paramref name="breps"/> throws <see cref="ArgumentException"/>,
    /// because the reported indices are positions in that sequence. The other
    /// CreateBooleanUnion overloads drop nulls silently and renumber what follows.
    /// Breps that have never been added to a document may need preparing first, or
    /// this method can fail, or return an unexpected result. See
    /// Brep.PrepareForBooleans.
    /// </remarks>
    public static Brep[] CreateBooleanUnionWithIndexMap(IEnumerable<Brep> breps, double tolerance, bool manifoldOnly, out int[][] indexMap)
    {
      var results = BrepBoolean.Union(breps, tolerance, manifoldOnly, true, false);

      if (!results.Succeeded)
      {
        indexMap = null;
        return null;
      }

      var out_breps = new List<Brep>(results.Results.Length);
      var out_map = new List<int[]>(results.Results.Length);

      foreach (var result in results.Results)
      {
        // A null Brep is documented for a difference result, not a union one. Skipping it keeps
        // the returned array free of nulls and aligned with indexMap.
        if (result.Brep == null)
          continue;

        out_breps.Add(result.Brep);
        out_map.Add(result.FirstSetIndices);
      }

      indexMap = out_map.ToArray();
      return out_breps.ToArray();
    }

    static Brep[] BooleanIntDiffHelper(IEnumerable<Brep> firstSet, IEnumerable<Brep> secondSet, double tolerance, bool intersection, bool manifoldOnly)
    {
      // 30-Mar-2016 Dale Fugier http://mcneel.myjetbrains.com/youtrack/issue/RH-31606
      // Add manifoldOnly parameter

      if (null == firstSet || null == secondSet)
        return new Brep[0];

      using (var input_set1 = new SimpleArrayBrepPointer())
      using (var input_set2 = new SimpleArrayBrepPointer())
      using (var output = new SimpleArrayBrepPointer())
      {
        foreach (var brep in firstSet)
          input_set1.Add(brep, true);

        foreach (var brep in secondSet)
          input_set2.Add(brep, true);

        IntPtr const_ptr_inputset1 = input_set1.ConstPointer();
        IntPtr const_ptr_inputset2 = input_set2.ConstPointer();
        IntPtr ptr_output = output.NonConstPointer();

        if (UnsafeNativeMethods.RHC_RhinoBooleanIntDiff(const_ptr_inputset1, const_ptr_inputset2, ptr_output, tolerance, intersection, manifoldOnly))
          return output.ToNonConstArray();
        GC.KeepAlive(firstSet);
        GC.KeepAlive(secondSet);
        return null;
      }
    }

    /// <summary>
    /// Compute the Solid Intersection of two sets of Breps.
    /// </summary>
    /// <param name="firstSet">First set of Breps.</param>
    /// <param name="secondSet">Second set of Breps.</param>
    /// <param name="tolerance">Tolerance to use for intersection operation.</param>
    /// <returns>An array of Brep results or null on failure.</returns>
    /// <remarks>
    /// The solid orientation of the breps make a difference when calling this function.
    /// Breps that have never been added to a document may need preparing first, or
    /// this method can fail, or return an unexpected result. See
    /// Brep.PrepareForBooleans.
    /// </remarks>
    /// <since>5.0</since>
    public static Brep[] CreateBooleanIntersection(IEnumerable<Brep> firstSet, IEnumerable<Brep> secondSet, double tolerance)
    {
      return BooleanIntDiffHelper(firstSet, secondSet, tolerance, true, true);
    }

    /// <summary>
    /// Compute the Solid Intersection of two sets of Breps.
    /// </summary>
    /// <param name="firstSet">First set of Breps.</param>
    /// <param name="secondSet">Second set of Breps.</param>
    /// <param name="tolerance">Tolerance to use for intersection operation.</param>
    /// <param name="manifoldOnly">If true, non-manifold input breps are ignored.</param>
    /// <returns>An array of Brep results or null on failure.</returns>
    /// <remarks>
    /// The solid orientation of the breps make a difference when calling this function.
    /// Breps that have never been added to a document may need preparing first, or
    /// this method can fail, or return an unexpected result. See
    /// Brep.PrepareForBooleans.
    /// </remarks>
    /// <since>6.0</since>
    public static Brep[] CreateBooleanIntersection(IEnumerable<Brep> firstSet, IEnumerable<Brep> secondSet, double tolerance, bool manifoldOnly)
    {
      return BooleanIntDiffHelper(firstSet, secondSet, tolerance, true, manifoldOnly);
    }

    /// <summary>
    /// Compute the Solid Intersection of two Breps.
    /// </summary>
    /// <param name="firstBrep">First Brep for boolean intersection.</param>
    /// <param name="secondBrep">Second Brep for boolean intersection.</param>
    /// <param name="tolerance">Tolerance to use for intersection operation.</param>
    /// <returns>An array of Brep results or null on failure.</returns>
    /// <remarks>
    /// The solid orientation of the breps make a difference when calling this function.
    /// Breps that have never been added to a document may need preparing first, or
    /// this method can fail, or return an unexpected result. See
    /// Brep.PrepareForBooleans.
    /// </remarks>
    /// <since>5.0</since>
    public static Brep[] CreateBooleanIntersection(Brep firstBrep, Brep secondBrep, double tolerance)
    {
      if (firstBrep == null) { throw new ArgumentNullException(nameof(firstBrep)); }
      if (secondBrep == null) { throw new ArgumentNullException(nameof(secondBrep)); }

      return BooleanIntDiffHelper(new[] { firstBrep }, new[] { secondBrep }, tolerance, true, true);
    }

    /// <summary>
    /// Compute the Solid Intersection of two Breps.
    /// </summary>
    /// <param name="firstBrep">First Brep for boolean intersection.</param>
    /// <param name="secondBrep">Second Brep for boolean intersection.</param>
    /// <param name="tolerance">Tolerance to use for intersection operation.</param>
    /// <param name="manifoldOnly">If true, non-manifold input breps are ignored.</param>
    /// <returns>An array of Brep results or null on failure.</returns>
    /// <remarks>
    /// The solid orientation of the breps make a difference when calling this function.
    /// Breps that have never been added to a document may need preparing first, or
    /// this method can fail, or return an unexpected result. See
    /// Brep.PrepareForBooleans.
    /// </remarks>
    /// <since>6.0</since>
    public static Brep[] CreateBooleanIntersection(Brep firstBrep, Brep secondBrep, double tolerance, bool manifoldOnly)
    {
      if (firstBrep == null) { throw new ArgumentNullException(nameof(firstBrep)); }
      if (secondBrep == null) { throw new ArgumentNullException(nameof(secondBrep)); }

      return BooleanIntDiffHelper(new[] { firstBrep }, new[] { secondBrep }, tolerance, true, manifoldOnly);
    }

    /// <summary>
    /// Compute the Solid Difference of two sets of Breps.
    /// </summary>
    /// <param name="firstSet">First set of Breps (the set to subtract from).</param>
    /// <param name="secondSet">Second set of Breps (the set to subtract).</param>
    /// <param name="tolerance">Tolerance to use for difference operation.</param>
    /// <returns>An array of Brep results or null on failure.</returns>
    /// <remarks>
    /// The solid orientation of the breps make a difference when calling this function.
    /// Breps that have never been added to a document may need preparing first, or
    /// this method can fail, or return an unexpected result. See
    /// Brep.PrepareForBooleans.
    /// </remarks>
    /// <example>
    /// <code source='examples\vbnet\ex_booleandifference.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_booleandifference.cs' lang='cs'/>
    /// <code source='examples\py\ex_booleandifference.py' lang='py'/>
    /// </example>
    /// <since>5.0</since>
    public static Brep[] CreateBooleanDifference(IEnumerable<Brep> firstSet, IEnumerable<Brep> secondSet, double tolerance)
    {
      return BooleanIntDiffHelper(firstSet, secondSet, tolerance, false, true);
    }

    /// <summary>
    /// Compute the Solid Difference of two sets of Breps.
    /// </summary>
    /// <param name="firstSet">First set of Breps (the set to subtract from).</param>
    /// <param name="secondSet">Second set of Breps (the set to subtract).</param>
    /// <param name="tolerance">Tolerance to use for difference operation.</param>
    /// <param name="manifoldOnly">If true, non-manifold input breps are ignored.</param>
    /// <returns>An array of Brep results or null on failure.</returns>
    /// <remarks>
    /// The solid orientation of the breps make a difference when calling this function.
    /// Breps that have never been added to a document may need preparing first, or
    /// this method can fail, or return an unexpected result. See
    /// Brep.PrepareForBooleans.
    /// </remarks>
    /// <example>
    /// <code source='examples\vbnet\ex_booleandifference.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_booleandifference.cs' lang='cs'/>
    /// <code source='examples\py\ex_booleandifference.py' lang='py'/>
    /// </example>
    /// <since>6.0</since>
    public static Brep[] CreateBooleanDifference(IEnumerable<Brep> firstSet, IEnumerable<Brep> secondSet, double tolerance, bool manifoldOnly)
    {
      return BooleanIntDiffHelper(firstSet, secondSet, tolerance, false, manifoldOnly);
    }

    /// <summary>
    /// Compute the Solid Difference of two Breps.
    /// </summary>
    /// <param name="firstBrep">First Brep for boolean difference.</param>
    /// <param name="secondBrep">Second Brep for boolean difference.</param>
    /// <param name="tolerance">Tolerance to use for difference operation.</param>
    /// <returns>An array of Brep results or null on failure.</returns>
    /// <remarks>
    /// The solid orientation of the breps make a difference when calling this function.
    /// Breps that have never been added to a document may need preparing first, or
    /// this method can fail, or return an unexpected result. See
    /// Brep.PrepareForBooleans.
    /// </remarks>
    /// <since>5.0</since>
    public static Brep[] CreateBooleanDifference(Brep firstBrep, Brep secondBrep, double tolerance)
    {
      if (firstBrep == null) { throw new ArgumentNullException(nameof(firstBrep)); }
      if (secondBrep == null) { throw new ArgumentNullException(nameof(secondBrep)); }

      return BooleanIntDiffHelper(new[] { firstBrep }, new[] { secondBrep }, tolerance, false, true);
    }

    /// <summary>
    /// Compute the Solid Difference of two Breps.
    /// </summary>
    /// <param name="firstBrep">First Brep for boolean difference.</param>
    /// <param name="secondBrep">Second Brep for boolean difference.</param>
    /// <param name="tolerance">Tolerance to use for difference operation.</param>
    /// <param name="manifoldOnly">If true, non-manifold input breps are ignored.</param>
    /// <returns>An array of Brep results or null on failure.</returns>
    /// <remarks>
    /// The solid orientation of the breps make a difference when calling this function.
    /// Breps that have never been added to a document may need preparing first, or
    /// this method can fail, or return an unexpected result. See
    /// Brep.PrepareForBooleans.
    /// </remarks>
    /// <since>6.0</since>
    public static Brep[] CreateBooleanDifference(Brep firstBrep, Brep secondBrep, double tolerance, bool manifoldOnly)
    {
      if (firstBrep == null) { throw new ArgumentNullException(nameof(firstBrep)); }
      if (secondBrep == null) { throw new ArgumentNullException(nameof(secondBrep)); }

      return BooleanIntDiffHelper(new[] { firstBrep }, new[] { secondBrep }, tolerance, false, manifoldOnly);
    }

    /// <summary>
    /// Compute the solid difference between two sets of Breps.
    /// </summary>
    /// <param name="firstSet">The set to be differenced from.</param>
    /// <param name="secondSet">The set to difference with.</param>
    /// <param name="tolerance">Tolerance to use for the boolean operation.</param>
    /// <param name="manifoldOnly">If true, non-manifold input breps are ignored.</param>
    /// <param name="indexMap">results[i] is the result if subtracting something from firstSet[indexMap[i]].</param>
    /// <returns>An array of Brep results or null on failure. May be empty if all of the firstSet is differenced away.</returns>
    /// <remarks>
    /// Breps that have never been added to a document may need preparing first, or
    /// this method can fail, or return an unexpected result. See
    /// Brep.PrepareForBooleans.
    /// </remarks>
    /// <since>8.13</since>
    public static Brep[] CreateBooleanDifferenceWithIndexMap(IEnumerable<Brep> firstSet, IEnumerable<Brep> secondSet, double tolerance, bool manifoldOnly, out int[] indexMap)
    {
      if (firstSet == null) { throw new ArgumentNullException(nameof(firstSet)); }
      if (secondSet == null) { throw new ArgumentNullException(nameof(secondSet)); }

      using (var input_set1 = new SimpleArrayBrepPointer())
      using (var input_set2 = new SimpleArrayBrepPointer())
      using (var output = new SimpleArrayBrepPointer())
      using (var index_map = new SimpleArrayInt())
      {
        foreach (var brep in firstSet)
        {
          input_set1.Add(brep, true);
        }

        foreach (var brep in secondSet)
        {
          input_set2.Add(brep, true);
        }

        IntPtr const_ptr_inputset1 = input_set1.ConstPointer();
        IntPtr const_ptr_inputset2 = input_set2.ConstPointer();
        IntPtr ptr_output = output.NonConstPointer();
        IntPtr ptr_index_map = index_map.NonConstPointer();

        if(UnsafeNativeMethods.RHC_RhinoBooleanDifference(const_ptr_inputset1, const_ptr_inputset2, ptr_output, ptr_index_map, tolerance, manifoldOnly))
        {
          indexMap = index_map.ToArray();
          return output.ToNonConstArray();
        }

        GC.KeepAlive(firstSet);
        GC.KeepAlive(secondSet);

        indexMap = null;
        return null;
      }
    }

    /// <summary>
    /// Splits shared areas of Breps and creates separate Breps from the shared and unshared parts.
    /// </summary>
    /// <param name="firstBrep">The Brep to split.</param>
    /// <param name="secondBrep">The cutting Brep.</param>
    /// <param name="tolerance">Tolerance to use for splitting operation. When in doubt, use the document's model absolute tolerance.</param>
    /// <returns>An array of Brep if successful, an empty array on failure.</returns>
    /// <remarks>
    /// Breps that have never been added to a document may need preparing first, or
    /// this method can fail, or return an unexpected result. See
    /// Brep.PrepareForBooleans.
    /// </remarks>
    /// <since>6.16</since>
    public static Brep[] CreateBooleanSplit(Brep firstBrep, Brep secondBrep, double tolerance)
    {
      if (firstBrep == null) { throw new ArgumentNullException(nameof(firstBrep)); }
      if (secondBrep == null) { throw new ArgumentNullException(nameof(secondBrep)); }
      return CreateBooleanSplit(new[] { firstBrep }, new[] { secondBrep }, tolerance);
    }

    /// <summary>
    /// Splits shared areas of Breps and creates separate Breps from the shared and unshared parts.
    /// </summary>
    /// <param name="firstSet">The Breps to split.</param>
    /// <param name="secondSet">The cutting Breps.</param>
    /// <param name="tolerance">Tolerance to use for splitting operation. When in doubt, use the document's model absolute tolerance.</param>
    /// <returns>An array of Brep if successful, an empty array on failure.</returns>
    /// <remarks>
    /// Breps that have never been added to a document may need preparing first, or
    /// this method can fail, or return an unexpected result. See
    /// Brep.PrepareForBooleans.
    /// </remarks>
    /// <since>6.16</since>
    public static Brep[] CreateBooleanSplit(IEnumerable<Brep> firstSet, IEnumerable<Brep> secondSet, double tolerance)
    {
      if (null == firstSet || null == secondSet)
        return new Brep[0];

      using (var input_set1 = new SimpleArrayBrepPointer())
      using (var input_set2 = new SimpleArrayBrepPointer())
      using (var output = new SimpleArrayBrepPointer())
      {
        foreach (var brep in firstSet)
          input_set1.Add(brep, true);

        foreach (var brep in secondSet)
          input_set2.Add(brep, true);

        IntPtr const_ptr_inputset1 = input_set1.ConstPointer();
        IntPtr const_ptr_inputset2 = input_set2.ConstPointer();
        IntPtr ptr_output = output.NonConstPointer();

        if (UnsafeNativeMethods.RHC_RhinoBooleanSplit(const_ptr_inputset1, const_ptr_inputset2, tolerance, ptr_output))
          return output.ToNonConstArray();

        GC.KeepAlive(firstSet);
        GC.KeepAlive(secondSet);

        return new Brep[0];
      }
    }

    /// <summary>
    /// Cuts this solid brep with extrusions of closed planar curves
    /// </summary>
    /// <param name="closedCurves">Closed cutting curves. All are extruded along the same direction.</param>
    /// <param name="direction">Extrusion direction of the cutters.</param>
    /// <param name="depth">Extrusion depth. RhinoMath.UnsetValue or a value &lt;= 0 cuts all the way through.</param>
    /// <param name="bothSides">Extrude the cutters to both sides of the curves. Ignored when cutting through.</param>
    /// <param name="tolerance">Intersection and boolean tolerance, typically the document absolute tolerance.</param>
    /// <param name="splitKinkyFaces">Split output pieces along creases.</param>
    /// <param name="keptPieces">Pieces that remain after the cut (boolean difference side).</param>
    /// <param name="cutAwayPieces">The cut-away pieces (boolean intersection side).</param>
    /// <returns>true if successful.</returns>
    /// <since>9.0</since>
    public bool WireCut(IEnumerable<Curve> closedCurves, Vector3d direction, double depth, bool bothSides, double tolerance, bool splitKinkyFaces, out Brep[] keptPieces, out Brep[] cutAwayPieces)
    {
      if (closedCurves == null) { throw new ArgumentNullException(nameof(closedCurves)); }

      using (var curves = new SimpleArrayCurvePointer(closedCurves))
      using (var kept = new SimpleArrayBrepPointer())
      using (var cut_away = new SimpleArrayBrepPointer())
      {
        IntPtr const_ptr_this = ConstPointer();
        IntPtr const_ptr_curves = curves.ConstPointer();
        IntPtr ptr_kept = kept.NonConstPointer();
        IntPtr ptr_cut_away = cut_away.NonConstPointer();

        bool rc = UnsafeNativeMethods.RHC_RhinoWireCutBrep(const_ptr_this, const_ptr_curves, direction, depth, bothSides, tolerance, splitKinkyFaces, ptr_kept, ptr_cut_away);

        GC.KeepAlive(closedCurves);
        GC.KeepAlive(this);

        if (rc)
        {
          keptPieces = kept.ToNonConstArray();
          cutAwayPieces = cut_away.ToNonConstArray();
          return true;
        }

        keptPieces = null;
        cutAwayPieces = null;
        return false;
      }
    }

    /// <summary>
    /// Cuts this solid brep with a single open cutting curve. The curve is extruded
    /// along direction into a sheet, then along trimDirection to close the sheet
    /// into a solid cutter.
    /// </summary>
    /// <param name="openCurve">Open cutting curve.</param>
    /// <param name="direction">First extrusion direction (the wire sweep).</param>
    /// <param name="trimDirection">Second extrusion direction that closes the cutter.</param>
    /// <param name="depth">Depth along direction. RhinoMath.UnsetValue or a value &lt;= 0 cuts through and skips trim capping.</param>
    /// <param name="trimDepth">Depth along trimDirection. Ignored when cutting through.</param>
    /// <param name="bothSides">Extrude both ways along direction.</param>
    /// <param name="trimBothSides">Extrude both ways along trimDirection.</param>
    /// <param name="tolerance">Intersection and boolean tolerance, typically the document absolute tolerance.</param>
    /// <param name="splitKinkyFaces">Split output pieces along creases.</param>
    /// <param name="keptPieces">Pieces that remain after the cut (boolean difference side).</param>
    /// <param name="cutAwayPieces">The cut-away pieces (boolean intersection side).</param>
    /// <returns>true if successful.</returns>
    /// <since>9.0</since>
    public bool WireCut(Curve openCurve, Vector3d direction, Vector3d trimDirection, double depth, double trimDepth, bool bothSides, bool trimBothSides, double tolerance, bool splitKinkyFaces, out Brep[] keptPieces, out Brep[] cutAwayPieces)
    {
      if (openCurve == null) { throw new ArgumentNullException(nameof(openCurve)); }

      using (var kept = new SimpleArrayBrepPointer())
      using (var cut_away = new SimpleArrayBrepPointer())
      {
        IntPtr const_ptr_this = ConstPointer();
        IntPtr const_ptr_curve = openCurve.ConstPointer();
        IntPtr ptr_kept = kept.NonConstPointer();
        IntPtr ptr_cut_away = cut_away.NonConstPointer();

        bool rc = UnsafeNativeMethods.RHC_RhinoWireCutBrepOpenCurve(const_ptr_this, const_ptr_curve, direction, trimDirection, depth, trimDepth, bothSides, trimBothSides, tolerance, splitKinkyFaces, ptr_kept, ptr_cut_away);

        GC.KeepAlive(openCurve);
        GC.KeepAlive(this);

        if (rc)
        {
          keptPieces = kept.ToNonConstArray();
          cutAwayPieces = cut_away.ToNonConstArray();
          return true;
        }

        keptPieces = null;
        cutAwayPieces = null;
        return false;
      }
    }

    /// <summary>
    /// Creates a hollowed out shell from a solid Brep. Function only operates on simple, solid, manifold Breps.
    /// </summary>
    /// <param name="brep">The solid Brep to shell.</param>
    /// <param name="facesToRemove">The indices of the Brep faces to remove. These surfaces are removed and the remainder is offset inward, using the outer parts of the removed surfaces to join the inner and outer parts.</param>
    /// <param name="distance">The distance, or thickness, for the shell. This is a signed distance value with respect to face normals and flipped faces.</param>
    /// <param name="tolerance">The offset tolerance. When in doubt, use the document's absolute tolerance.</param>
    /// <returns>An array of Brep results or null on failure.</returns>
    /// <since>5.4</since>
    public static Brep[] CreateShell(Brep brep, IEnumerable<int> facesToRemove, double distance, double tolerance)
    {
      if (null == brep) { throw new ArgumentNullException(nameof(brep)); }
      if (null == facesToRemove) { throw new ArgumentNullException(nameof(facesToRemove)); }

      using (var output = new SimpleArrayBrepPointer())
      {
        IntPtr const_ptr_brep = brep.ConstPointer();
        var list_faces_to_remove = new List<int>(facesToRemove);
        int[] array_faces_to_remove = list_faces_to_remove.ToArray();
        IntPtr ptr_output = output.NonConstPointer();

        if (UnsafeNativeMethods.RHC_RhinoShellBrep(const_ptr_brep, array_faces_to_remove.Length, array_faces_to_remove, distance, tolerance, ptr_output) > 0)
          return output.ToNonConstArray();
        GC.KeepAlive(brep);
      }
      return null;
    }

    /// <summary>
    /// Joins the breps in the input array at any overlapping edges to form
    /// as few as possible resulting breps. There may be more than one brep in the result array.
    /// </summary>
    /// <param name="brepsToJoin">A list, an array or any enumerable set of breps to join.</param>
    /// <param name="tolerance">3d distance tolerance for detecting overlapping edges.</param>
    /// <returns>New joined breps on success, null on failure.</returns>
    /// <since>5.0</since>
    public static Brep[] JoinBreps(IEnumerable<Brep> brepsToJoin, double tolerance)
    {
      return JoinBreps(brepsToJoin, tolerance, RhinoMath.DefaultAngleTolerance);
    }

    /// <summary>
    /// Joins the breps in the input array at any overlapping edges to form
    /// as few as possible resulting breps. There may be more than one brep in the result array.
    /// </summary>
    /// <param name="brepsToJoin">A list, an array or any enumerable set of breps to join.</param>
    /// <param name="tolerance">
    /// 3d distance tolerance for detecting overlapping edges. 
    /// When in doubt, use the document's model absolute tolerance.
    /// </param>
    /// <param name="angleTolerance">
    /// Angle tolerance, in radians, used for merging edges.
    /// When in doubt, use the document's model angle tolerance.
    /// </param>
    /// <returns>New joined breps on success, null on failure.</returns>
    /// <since>8.3</since>
    public static Brep[] JoinBreps(IEnumerable<Brep> brepsToJoin, double tolerance, double angleTolerance)
    {
      if (null == brepsToJoin)
        return null;

      using (var input = new SimpleArrayBrepPointer())
      using (var output = new SimpleArrayBrepPointer())
      {
        foreach (Brep brep in brepsToJoin)
          input.Add(brep, true);

        IntPtr ptr_input = input.ConstPointer();
        IntPtr ptr_output = output.NonConstPointer();

        Brep[] rc = null;
        if (UnsafeNativeMethods.RHC_RhinoJoinBreps3(ptr_input, tolerance, angleTolerance, ptr_output) > 0)
        {
          rc = output.ToNonConstArray();
          for (int i = 0; i < rc.Length; i++)
          {
            // 23-Jun-2016 Dale Fugier, http://mcneel.myjetbrains.com/youtrack/issue/RH-34697
            if (BrepSolidOrientation.Inward == rc[i].SolidOrientation)
              rc[i].Flip();
          }
        }
        GC.KeepAlive(brepsToJoin);
        return rc;
      }
    }

    /// <summary>
    /// Joins the breps in the input array at any overlapping edges to form
    /// as few as possible resulting breps. There may be more than one brep in the result array.
    /// </summary>
    /// <param name="brepsToJoin">A list, an array or any enumerable set of breps to join.</param>
    /// <param name="tolerance">
    /// 3d distance tolerance for detecting overlapping edges. 
    /// When in doubt, use the document's model absolute tolerance.
    /// </param>
    /// <param name="angleTolerance">
    /// Angle tolerance, in radians, used for merging edges.
    /// When in doubt, use the document's model angle tolerance.
    /// </param>
    /// <param name="indexMap">
    /// List of integer arrays, one for each joined result, containing all input Brep indices that went into making each result.
    /// Note, this can be null.
    /// </param>
    /// <returns>New joined breps on success, null on failure.</returns>
    /// <since>8.5</since>
    public static Brep[] JoinBreps(IEnumerable<Brep> brepsToJoin, double tolerance, double angleTolerance, out List<int[]> indexMap)
    {
      // Start with null
      indexMap = null;

      if (null == brepsToJoin)
        return null;

      using (var input = new SimpleArrayBrepPointer())
      using (var output_breps = new SimpleArrayBrepPointer())
      using (var output_key = new SimpleArrayInt())
      {
        foreach (Brep brep in brepsToJoin)
          input.Add(brep, true);

        IntPtr ptr_input = input.ConstPointer();
        IntPtr ptr_output_breps = output_breps.NonConstPointer();
        IntPtr ptr_output_key = output_key.NonConstPointer();

        Brep[] rc = null;
        if (UnsafeNativeMethods.RHC_RhinoJoinBreps4(ptr_input, tolerance, angleTolerance, ptr_output_breps, ptr_output_key) > 0)
        {
          rc = output_breps.ToNonConstArray();

          for (int i = 0; i < rc.Length; i++)
          {
            // 23-Jun-2016 Dale Fugier, http://mcneel.myjetbrains.com/youtrack/issue/RH-34697
            if (BrepSolidOrientation.Inward == rc[i].SolidOrientation)
              rc[i].Flip();
          }

          // Convert flat array, delimited with -1, to jagged array
          int[] keys = output_key.ToArray();
          if (keys.Length > 0)
          {
            indexMap = new List<int[]>();
            List<int> map = null;
            foreach (int k in keys)
            {
              if (k >= 0)
              {
                if (null == map)
                  map = new List<int>();
                map.Add(k);
              }
              else
              {
                if (null != map)
                  indexMap.Add(map.ToArray());
                map = null;
              }
            }
            if (null != map)
              indexMap.Add(map.ToArray());
          }
        }
        GC.KeepAlive(brepsToJoin);
        return rc;
      }
    }

    /// <summary>
    /// Separates, or splits, a disjoint Brep into separate Breps.
    /// </summary>
    /// <param name="brep">The disjoint Brep to separate.</param>
    /// <returns>An array of Brep pieces if successful, otherwise an empty array if the Brep is not disjoint or on error.</returns>
    /// <since>8.15</since>
    public static Brep[] SplitDisjointPieces(Brep brep)
    {
      var rc = Array.Empty<Brep>();
      if (null == brep)
        return rc;

      using (var output_breps = new SimpleArrayBrepPointer())
      {
        IntPtr ptr_brep = brep.ConstPointer();
        IntPtr ptr_output_breps = output_breps.NonConstPointer();
        var result = UnsafeNativeMethods.RHC_RhinoSeparateBreps(ptr_brep, ptr_output_breps);
        if (result)
        {
          rc = output_breps.ToNonConstArray();
          for (int i = 0; i < rc.Length; i++)
          {
            if (BrepSolidOrientation.Inward == rc[i].SolidOrientation)
              rc[i].Flip();
          }
        }
        GC.KeepAlive(brep);
        return rc;
      }
    }

    /// <summary>
    /// Separates, or splits, a disjoint Brep into separate Breps.
    /// </summary>
    /// <param name="brep">The disjoint Brep to separate.</param>
    /// <param name="indexMap">
    /// List of integer arrays, one for each result, containing all input Brep face indices that went into making each result.
    /// Note, this can be null.
    /// </param>
    /// <returns>An array of Brep pieces if successful, otherwise an empty array if the Brep is not disjoint or on error.</returns>
    /// <since>8.15</since>
    public static Brep[] SplitDisjointPieces(Brep brep, out List<int[]> indexMap)
    {
      indexMap = null;

      var rc = Array.Empty<Brep>();
      if (null == brep)
        return rc;

      using (var output_breps = new SimpleArrayBrepPointer())
      using (var output_key = new SimpleArrayInt())
      {
        IntPtr ptr_brep = brep.ConstPointer();
        IntPtr ptr_output_breps = output_breps.NonConstPointer();
        IntPtr ptr_output_key = output_key.NonConstPointer();

        var result = UnsafeNativeMethods.RHC_RhinoSeparateBreps2(ptr_brep, ptr_output_breps, ptr_output_key);
        if (result)
        {
          rc = output_breps.ToNonConstArray();

          for (int i = 0; i < rc.Length; i++)
          {
            if (BrepSolidOrientation.Inward == rc[i].SolidOrientation)
              rc[i].Flip();
          }

          // Convert flat array, delimited with -1, to jagged array
          int[] keys = output_key.ToArray();
          if (keys.Length > 0)
          {
            indexMap = new List<int[]>();
            List<int> map = null;
            foreach (int k in keys)
            {
              if (k >= 0)
              {
                if (null == map)
                  map = new List<int>();
                map.Add(k);
              }
              else
              {
                if (null != map)
                  indexMap.Add(map.ToArray());
                map = null;
              }
            }
            if (null != map)
              indexMap.Add(map.ToArray());
          }

        }
        GC.KeepAlive(brep);
        return rc;
      }
    }

    /// <summary>
    /// Combines two or more breps into one. A merge is like a boolean union that keeps the inside pieces. This
    /// function creates non-manifold Breps which in general are unusual in Rhino. You may want to consider using
    /// JoinBreps or CreateBooleanUnion functions instead.
    /// </summary>
    /// <param name="brepsToMerge">must contain more than one Brep.</param>
    /// <param name="tolerance">the tolerance to use when merging.</param>
    /// <returns>Single merged Brep on success. Null on error.</returns>
    /// <since>5.0</since>
    public static Brep MergeBreps(IEnumerable<Brep> brepsToMerge, double tolerance)
    {
      if (null == brepsToMerge)
        return null;

      using (var input = new SimpleArrayBrepPointer())
      {
        foreach (Brep brep in brepsToMerge)
          input.Add(brep, true);

        IntPtr ptr_input = input.NonConstPointer();
        IntPtr ptr_newbrep = UnsafeNativeMethods.RHC_RhinoMergeBreps(ptr_input, tolerance);
        GC.KeepAlive(brepsToMerge);
        return ptr_newbrep != IntPtr.Zero ? new Brep(ptr_newbrep, null) : null;
      }
    }

    /// <summary>
    /// Constructs the contour curves for a brep at a specified interval.
    /// </summary>
    /// <param name="brepToContour">A brep or polysurface.</param>
    /// <param name="contourStart">A point to start.</param>
    /// <param name="contourEnd">A point to use as the end.</param>
    /// <param name="interval">The interaxial offset in world units.</param>
    /// <returns>An array with intersected curves. This array can be empty.</returns>
    /// <example>
    /// <code source='examples\vbnet\ex_makerhinocontours.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_makerhinocontours.cs' lang='cs'/>
    /// <code source='examples\py\ex_makerhinocontours.py' lang='py'/>
    /// </example>
    /// <since>5.0</since>
    public static Curve[] CreateContourCurves(Brep brepToContour, Point3d contourStart, Point3d contourEnd, double interval)
    {
      IntPtr ptr_const_brep = brepToContour.ConstPointer();
      using (var outputcurves = new SimpleArrayCurvePointer())
      {
        double tolerance = RhinoDoc.ActiveDoc?.ModelAbsoluteTolerance ?? RhinoDoc.DefaultModelAbsoluteTolerance;
        IntPtr ptr_curves = outputcurves.NonConstPointer();
        int count = UnsafeNativeMethods.RHC_MakeRhinoContours2(ptr_const_brep, contourStart, contourEnd, interval, ptr_curves, tolerance);
        GC.KeepAlive(brepToContour);
        return 0 == count ? new Curve[0] : outputcurves.ToNonConstArray();
      }
    }

    /// <summary>
    /// Constructs the contour curves for a brep, using a slicing plane.
    /// </summary>
    /// <param name="brepToContour">A brep or polysurface.</param>
    /// <param name="sectionPlane">A plane.</param>
    /// <returns>An array with intersected curves. This array can be empty.</returns>
    /// <since>5.0</since>
    public static Curve[] CreateContourCurves(Brep brepToContour, Plane sectionPlane)
    {
      IntPtr ptr_const_brep = brepToContour.ConstPointer();
      using (var outputcurves = new SimpleArrayCurvePointer())
      {
        double tolerance = RhinoDoc.ActiveDoc?.ModelAbsoluteTolerance ?? RhinoDoc.DefaultModelAbsoluteTolerance;
        IntPtr ptr_curves = outputcurves.NonConstPointer();
        int count = UnsafeNativeMethods.RHC_MakeRhinoContours3(ptr_const_brep, ref sectionPlane, ptr_curves, tolerance);
        GC.KeepAlive(brepToContour);
        return 0 == count ? new Curve[0] : outputcurves.ToNonConstArray();
      }
    }

    /// <summary>
    /// Create an array of analysis meshes for the brep using the specified settings.
    /// Meshes aren't set on the brep.
    /// </summary>
    /// <param name="brep">The brep to mesh.</param>
    /// <param name="state"> CurvatureAnalysisSettingsState </param>
    /// <returns>The analysis meshes. The array is empty if no mesh could be created.</returns>
    /// <remarks>
    /// The mesh density comes from the active document, and falls back to
    /// MeshingParameters.DefaultAnalysisMesh when there is no active document,
    /// as when running headless or in Compute.
    /// <para>
    /// Each mesh covers the untrimmed surface under a face, so on a trimmed face
    /// the mesh extends past the trims and any statistic taken from it includes
    /// area that is not part of the brep.
    /// </para>
    /// </remarks>
    /// <since>6.0</since>
    public static Mesh[] CreateCurvatureAnalysisMesh(Brep brep, Rhino.ApplicationSettings.CurvatureAnalysisSettingsState state)
    {
      IntPtr ptr_brep = brep.NonConstPointer();
      using (var outmeshes = new SimpleArrayMeshPointer())
      {
        IntPtr ptr_meshes = outmeshes.NonConstPointer();
        int count = UnsafeNativeMethods.RHC_BrepCalcCurvatureAnalysisMesh(
          ptr_brep,
          state.GaussRange,
          state.MeanRange,
          state.MinRadiusRange,
          state.MaxRadiusRange,
          (int)state.Style,
          ptr_meshes);
        GC.KeepAlive(brep);
        return 0 == count ? new Mesh[0] : outmeshes.ToNonConstArray();
      }
    }

    /// <summary>
    /// Creates an array of analysis meshes for the brep, one per face.
    /// The meshes are not set on the brep.
    /// </summary>
    /// <param name="brep">The brep to mesh.</param>
    /// <param name="state">Supplies the curvature style and the false color ranges.</param>
    /// <param name="meshingParameters">The mesh density. RhinoDoc.GetAnalysisMeshingParameters returns what a document uses, and MeshingParameters.DefaultAnalysisMesh is the default.</param>
    /// <returns>The analysis meshes. The array is empty if no mesh could be created.</returns>
    /// <remarks>
    /// Each mesh covers the untrimmed surface under a face, so on a trimmed face
    /// the mesh extends past the trims and any statistic taken from it includes
    /// area that is not part of the brep. For statistics, mesh the brep with
    /// MeshingParameters.ComputeCurvature set and pass the result to
    /// <see cref="MeshCurvatureStats"/>; the curvature values do not depend on the
    /// style, so one mesh serves every style.
    /// </remarks>
    /// <since>9.0</since>
    public static Mesh[] CreateCurvatureAnalysisMesh(Brep brep, Rhino.ApplicationSettings.CurvatureAnalysisSettingsState state, MeshingParameters meshingParameters)
    {
      if (null == brep)
        throw new ArgumentNullException(nameof(brep));
      if (null == state)
        throw new ArgumentNullException(nameof(state));
      if (null == meshingParameters)
        throw new ArgumentNullException(nameof(meshingParameters));

      IntPtr ptr_const_brep = brep.ConstPointer();
      IntPtr ptr_const_mp = meshingParameters.ConstPointer();
      using (var outmeshes = new SimpleArrayMeshPointer())
      {
        IntPtr ptr_meshes = outmeshes.NonConstPointer();
        int count = UnsafeNativeMethods.RHC_BrepCalcCurvatureAnalysisMesh2(
          ptr_const_brep,
          state.GaussRange,
          state.MeanRange,
          state.MinRadiusRange,
          state.MaxRadiusRange,
          (int)state.Style,
          ptr_const_mp,
          ptr_meshes);
        GC.KeepAlive(brep);
        GC.KeepAlive(meshingParameters);
        return 0 == count ? new Mesh[0] : outmeshes.ToNonConstArray();
      }
    }


    /// <summary>
    /// Match an edge to the target curve using the settings provided
    /// </summary>
    /// <param name="edge">The edge to match. This need to be an untrimmed surface edge.</param>
    /// <param name="targetCurve">The curve to match to. This needs to be a <see cref="BrepEdge"/> if tangent or curvature matching is requested.</param>
    /// <param name="settings">The settings used for matching</param>
    /// <param name="matched">If successful, this contains the matched brep</param>
    /// <param name="target">If successful and <see cref="MatchSrfSettings.Average"/> is true, this contains the changed target brep.</param>
    /// <returns></returns>
    /// <since>8.21</since>
    public static bool CreateFromMatch(BrepEdge edge, Curve targetCurve, MatchSrfSettings settings, out Brep matched, out Brep target)
    {
      return CreateFromMatch(edge, new[] { targetCurve }, settings, out matched, out target);
    }

    /// <summary>
    /// Match an edge to the target curves using the settings provided
    /// </summary>
    /// <param name="edge">The edge to match. This need to be an untrimmed surface edge.</param>
    /// <param name="targetCurves">The curves to match to. These need to be <see cref="BrepEdge"/> if tangent or curvature matching is requested.</param>
    /// <param name="settings">The settings used for matching</param>
    /// <param name="matched">If successful, this contains the matched brep</param>
    /// <param name="target">If successful and <see cref="MatchSrfSettings.Average"/> is true, this contains the changed target brep.</param>
    /// <returns></returns>
    /// <since>8.21</since>
    public static bool CreateFromMatch(BrepEdge edge, IEnumerable<Curve> targetCurves, MatchSrfSettings settings, out Brep matched, out Brep target)
    {

      matched = target = null;

      int continuity = -1;
      switch (settings.Continuity)
      {
        case Continuity.C0_continuous:
          continuity = 0;
          break;
        case Continuity.G1_continuous:
        case Continuity.G1_locus_continuous:
        case Continuity.C1_continuous:
        case Continuity.C1_locus_continuous:
          continuity = 1;
          break;
        case Continuity.G2_continuous:
        case Continuity.G2_locus_continuous:
        case Continuity.C2_continuous:
        case Continuity.C2_locus_continuous:
          continuity = 2;
          break;
        default:
          return false;
      }

      int otherEnd = -1;
      switch (settings.OtherEnd)
      {
        case Continuity.None:
          otherEnd = 0;
          break;
        case Continuity.C0_continuous:
          otherEnd = 1;
          break;
        case Continuity.G1_continuous:
        case Continuity.G1_locus_continuous:
        case Continuity.C1_continuous:
        case Continuity.C1_locus_continuous:
          otherEnd = 2;
          break;
        case Continuity.G2_continuous:
        case Continuity.G2_locus_continuous:
        case Continuity.C2_continuous:
        case Continuity.C2_locus_continuous:
          otherEnd = 3;
          break;
        default:
          return false;
      }

      bool rc = false;
      using (SimpleArrayCurvePointer targetsPtr = new SimpleArrayCurvePointer(targetCurves))
      {
        IntPtr edgePtr = edge.ConstPointer();

        IntPtr matchedPtr = IntPtr.Zero;
        IntPtr targetPtr = IntPtr.Zero;

        rc = UnsafeNativeMethods.RHC_BrepEdgeMatchSrf(edgePtr, targetsPtr.NonConstPointer(), continuity, otherEnd,
          settings.Average, settings.ReverseMatchDirection, settings.ReverseAverageTargetDirection, settings.MatchClosestPoints,
          settings.RefineMatch, settings.RefinePositionalTolerance, settings.RefineAngleToleranceRadians, settings.RefineCurvatureTolerance,
          (int)settings.PreserveIso, ref matchedPtr, ref targetPtr);

        if (matchedPtr != IntPtr.Zero)
          matched = new Brep(matchedPtr, null);
        if (targetPtr != IntPtr.Zero)
          target = new Brep(targetPtr, null);
      }
      GC.KeepAlive(edge);
      //GC.KeepAlive(targetCurves) not needed because SimpleArrayCurvePointer will do that
      GC.KeepAlive(matched);
      GC.KeepAlive(target);

      return rc;
    }



#endif
    #endregion

    #region constructors
    /// <summary>Initializes a new empty brep</summary>
    /// <since>5.4</since>
    public Brep()
    {
      IntPtr ptr = UnsafeNativeMethods.ON_Brep_New(IntPtr.Zero);
      ConstructNonConstObject(ptr);
      ApplyMemoryPressure();
    }

    internal Brep(IntPtr ptr, object parent)
      : base(ptr, parent, -1)
    {
      if (null == parent)
      {
        ApplyMemoryPressure();
        if (IntPtr.Zero != ptr)
        {
          if (!_setTolerancesBoxesAndFlagsOnConstruct.HasValue)
          {
            _setTolerancesBoxesAndFlagsOnConstruct = true;
#if RHINO_SDK
            var settings = PersistentSettings.RhinoAppSettings;
            if (settings != null)
            {
              _setTolerancesBoxesAndFlagsOnConstruct = settings.GetBool("ComputeBrepCacheOnConstruct", true);
            }
#endif
          }
          if (_setTolerancesBoxesAndFlagsOnConstruct.Value)
          {
            UnsafeNativeMethods.ON_Brep_SetTolerancesBoxesAndFlags(ptr, true, true, true, true, true, true, true, true);
          }
        }
      }
    }
    static bool? _setTolerancesBoxesAndFlagsOnConstruct = null;

    /// <summary>
    /// Protected constructor used in serialization.
    /// </summary>
    protected Brep(SerializationInfo info, StreamingContext context)
      : base(info, context)
    {
      IntPtr ptr = NonConstPointer();
      if (IntPtr.Zero != ptr)
      {
        if (!_setTolerancesBoxesAndFlagsOnConstruct.HasValue)
        {
          _setTolerancesBoxesAndFlagsOnConstruct = true;
#if RHINO_SDK
          var settings = PersistentSettings.RhinoAppSettings;
          if (settings != null)
          {
            _setTolerancesBoxesAndFlagsOnConstruct = settings.GetBool("ComputeBrepCacheOnConstruct", true);
          }
#endif
        }
        if (_setTolerancesBoxesAndFlagsOnConstruct.Value)
        {
          UnsafeNativeMethods.ON_Brep_SetTolerancesBoxesAndFlags(ptr, true, true, true, true, true, true, true, true);
        }
      }
    }
    #endregion

    #region properties

    Collections.BrepVertexList m_vertexlist;
    /// <summary>
    /// Gets the brep vertices list accessor.
    /// </summary>
    /// <since>5.5</since>
    public Collections.BrepVertexList Vertices
    {
      get { return m_vertexlist ?? (m_vertexlist = new Collections.BrepVertexList(this)); }
    }

    Collections.BrepSurfaceList m_surfacelist;
    /// <summary> Parametric surfaces used by faces </summary>
    /// <since>5.4</since>
    public Collections.BrepSurfaceList Surfaces
    {
      get { return m_surfacelist ?? (m_surfacelist = new Collections.BrepSurfaceList(this)); }
    }

    Collections.BrepEdgeList m_edgelist;
    /// <summary>
    /// Gets the brep edges list accessor.
    /// </summary>
    /// <since>5.0</since>
    public Collections.BrepEdgeList Edges
    {
      get { return m_edgelist ?? (m_edgelist = new Collections.BrepEdgeList(this)); }
    }

    Collections.BrepTrimList m_trimlist;
    /// <summary>
    /// Gets the brep trims list accessor.
    /// </summary>
    /// <since>5.1</since>
    public Collections.BrepTrimList Trims
    {
      get { return m_trimlist ?? (m_trimlist = new Collections.BrepTrimList(this)); }
    }

    Collections.BrepLoopList m_looplist;
    /// <summary>
    /// Gets the brep loop list accessor.
    /// </summary>
    /// <since>5.0</since>
    public Collections.BrepLoopList Loops
    {
      get { return m_looplist ?? (m_looplist = new Collections.BrepLoopList(this)); }
    }

    Collections.BrepFaceList m_facelist;
    /// <summary>
    /// Gets the brep faces list accessor.
    /// </summary>
    /// <since>5.0</since>
    public Collections.BrepFaceList Faces
    {
      get { return m_facelist ?? (m_facelist = new Collections.BrepFaceList(this)); }
    }

    Collections.BrepCurveList m_c2;
    /// <summary>
    /// Parameter space trimming curves (used by trims)
    /// </summary>
    /// <since>5.6</since>
    public Collections.BrepCurveList Curves2D
    {
      get { return m_c2 ?? (m_c2 = new Collections.BrepCurveList(this, true)); }
    }

    Collections.BrepCurveList m_c3;
    /// <summary>
    /// Pointers to 3d curves (used by edges)
    /// </summary>
    /// <since>5.6</since>
    public Collections.BrepCurveList Curves3D
    {
      get { return m_c3 ?? (m_c3 = new Collections.BrepCurveList(this, false)); }
    }

    /// <summary>
    /// Determines whether this brep is a solid, or a closed oriented manifold.
    /// </summary>
    /// <example>
    /// <code source='examples\vbnet\ex_isbrepbox.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_isbrepbox.cs' lang='cs'/>
    /// <code source='examples\py\ex_isbrepbox.py' lang='py'/>
    /// </example>
    /// <since>5.0</since>
    public bool IsSolid
    {
      get
      {
        IntPtr const_ptr_this = ConstPointer();
        // 23-Jun-2016 Dale Fugier, http://mcneel.myjetbrains.com/youtrack/issue/RH-34697
        //int rc = UnsafeNativeMethods.ON_Brep_GetInt(ptr, idxSolidOrientation);
        //return rc != 0;
        bool rc = UnsafeNativeMethods.ON_Brep_IsSolid(const_ptr_this);
        GC.KeepAlive(this);
        return rc;
      }
    }

    /// <summary>
    /// Gets the solid orientation state of this Brep.
    /// </summary>
    /// <since>5.0</since>
    public BrepSolidOrientation SolidOrientation
    {
      get
      {
        IntPtr const_ptr_this = ConstPointer();
        int rc = UnsafeNativeMethods.ON_Brep_GetInt(const_ptr_this, UnsafeNativeMethods.BrepInt.SolidOrientation);
        GC.KeepAlive(this);
        return (BrepSolidOrientation)rc;
      }
    }

    /// <summary>
    /// Gets a value indicating whether or not the Brep is manifold. 
    /// Non manifold breps have at least one edge that is shared among three or more faces.
    /// </summary>
    /// <since>5.0</since>
    public bool IsManifold
    {
      get
      {
        IntPtr const_ptr_this = ConstPointer();
        int rc = UnsafeNativeMethods.ON_Brep_GetInt(const_ptr_this, UnsafeNativeMethods.BrepInt.IsManifold);
        GC.KeepAlive(this);
        return rc != 0;
      }
    }

    /// <summary>
    /// Test a Brep to see if it is an oriented manifold.
    /// Non manifold Breps have at least one edge that is shared among three or more faces.
    /// </summary>
    /// <param name="isOriented">
    /// Set to true if the Brep is an oriented manifold, or false if the Brep is not an oriented manifold.
    /// </param>
    /// <param name="hasBoundary">
    /// Set to true if the Brep has a boundary edge, or false if the Brep does not have a boundary edge.
    /// </param>
    /// <returns>
    /// If the Brep is a manifold, true is returned. Otherwise false is returned.
    /// </returns>
    /// <since>8.26</since>
    public bool IsOrientedManifold(out bool isOriented, out bool hasBoundary)
    {
      isOriented = hasBoundary = false;
      IntPtr const_ptr_this = ConstPointer();
      bool rc = UnsafeNativeMethods.ON_Brep_IsManifold(const_ptr_this, ref isOriented, ref hasBoundary);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// Returns true if the Brep has a single face and that face is geometrically the same
    /// as the underlying surface.  I.e., the face has trivial trimming.
    /// <para>In this case, the surface is the first face surface. The flag
    /// Brep.Faces[0].OrientationIsReversed records the correspondence between the surface's
    /// natural parametric orientation and the orientation of the Brep.</para>
    /// <para>trivial trimming here means that there is only one loop curve in the brep
    /// and that loop curve is the same as the underlying surface boundary.</para>
    /// </summary>
    /// <since>5.0</since>
    public bool IsSurface
    {
      get
      {
        IntPtr const_ptr_this = ConstPointer();
        bool rc = UnsafeNativeMethods.ON_Brep_FaceIsSurface(const_ptr_this, -1);
        GC.KeepAlive(this);
        return rc;
      }
    }

    /*
    BrepRegionTopology m_brep_region_topology;
    /// <summary>Rarely used region topology information.</summary>
    public BrepRegionTopology RegionTopology
    {
      get
      {
        return m_brep_region_topology ?? (m_brep_region_topology = new BrepRegionTopology(this));
      }
    }
    */

#if RHINO_SDK

    /// <summary>
    /// Returns true if the Brep has region topology information, false otherwise.
    /// </summary>
    /// <since>7.13</since>
    public bool HasRegionTopology
    {
      get
      {
        IntPtr const_ptr_this = ConstPointer();
        bool rc = UnsafeNativeMethods.ON_Brep_HasRegionTopology(const_ptr_this);
        GC.KeepAlive(this);
        return rc;
      }
    }

    /// <summary>
    /// Destroys a Brep's region topology information.
    /// </summary>
    /// <since>7.13</since>
    public void DestroyRegionTopology()
    {
      IntPtr ptr_this = NonConstPointer();
      UnsafeNativeMethods.ON_Brep_DestroyRegionTopology(ptr_this);
      GC.KeepAlive(this);
    }

    /// <summary>
    /// Gets an array containing all regions in this brep.
    /// </summary>
    /// <returns>An array of regions in this brep. This array can be empty, but not null.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public BrepRegion[] GetRegions()
    {
      IntPtr const_ptr_this = ConstPointer();
      int count = UnsafeNativeMethods.ON_Brep_RegionTopologyCount(const_ptr_this, true);
      BrepRegion[] rc = new BrepRegion[count];
      for (int i = 0; i < count; i++)
        rc[i] = new BrepRegion(this, i);
      GC.KeepAlive(this);
      return rc;
    }
#endif

    #endregion

    #region methods
    /// <summary>
    /// Copies this brep.
    /// </summary>
    /// <returns>A brep.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public override GeometryBase Duplicate()
    {
      IntPtr const_ptr_this = ConstPointer();
      IntPtr ptr_brep = UnsafeNativeMethods.ON_Brep_New(const_ptr_this);
      GC.KeepAlive(this);
      return new Brep(ptr_brep, null);
    }

    /// <summary>
    /// Same as <see cref="Duplicate()"/>, but already performs a cast to a brep.
    /// <para>This cast always succeeds.</para>
    /// </summary>
    /// <returns>A brep.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public Brep DuplicateBrep()
    {
      return Duplicate() as Brep;
    }

    /// <summary>
    /// Copy a subset of this Brep into another Brep.
    /// </summary>
    /// <param name="faceIndices">
    /// array of face indices in this brep to copy.
    /// (If any values in faceIndices are out of range or if faceIndices contains
    /// duplicates, this function will return null.)
    /// </param>
    /// <returns>A brep, or null on error.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public Brep DuplicateSubBrep(IEnumerable<int> faceIndices)
    {
      var indices = new List<int>(faceIndices);
      int[] indices_array = indices.ToArray();
      IntPtr ptr_const_this = ConstPointer();
      IntPtr ptr_brep = UnsafeNativeMethods.ON_Brep_SubBrep(ptr_const_this, indices_array.Length, indices_array);
      GC.KeepAlive(this);
      return CreateGeometryHelper(ptr_brep, null) as Brep;
    }

    /// <summary>
    /// Duplicate all the edges of this Brep.
    /// </summary>
    /// <returns>An array of edge curves.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public Curve[] DuplicateEdgeCurves()
    {
      return DuplicateEdgeCurves(false);
    }

    /// <summary>
    /// Duplicate edges of this Brep.
    /// </summary>
    /// <param name="nakedOnly">
    /// If true, then only the "naked" edges are duplicated.
    /// If false, then all edges are duplicated.
    /// </param>
    /// <returns>Array of edge curves on success.</returns>
    /// <example>
    /// <code source='examples\vbnet\ex_dupborder.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_dupborder.cs' lang='cs'/>
    /// <code source='examples\py\ex_dupborder.py' lang='py'/>
    /// </example>
    /// <since>5.0</since>
    [ConstOperation]
    public Curve[] DuplicateEdgeCurves(bool nakedOnly)
    {
      IntPtr const_ptr_this = ConstPointer();
      using (var output = new SimpleArrayCurvePointer())
      {
      IntPtr ptr_output = output.NonConstPointer();

      UnsafeNativeMethods.ON_Brep_DuplicateEdgeCurves(const_ptr_this, ptr_output, nakedOnly, true, true);
      GC.KeepAlive(this);
      return output.ToNonConstArray();
    }
    }

    /// <summary>
    /// Duplicate naked edges of this Brep.
    /// </summary>
    /// <param name="nakedOuter">Return naked edges that are part of an outer loop.</param>
    /// <param name="nakedInner">Return naked edges that are part of an inner loop.</param>
    /// <returns>Array of edge curves on success.</returns>
    /// <since>5.7</since>
    [ConstOperation]
    public Curve[] DuplicateNakedEdgeCurves(bool nakedOuter, bool nakedInner)
    {
      IntPtr const_ptr_this = ConstPointer();
      using (var output = new SimpleArrayCurvePointer())
      {
        IntPtr output_curves_ptr = output.NonConstPointer();
        UnsafeNativeMethods.ON_Brep_DuplicateEdgeCurves(const_ptr_this, output_curves_ptr, true, nakedOuter, nakedInner);
        GC.KeepAlive(this);
        return output.ToNonConstArray();
      }
    }

    /// <summary>
    /// If this Brep has two or more connected components, then duplicates of the connected components are returned.
    /// </summary>
    /// <returns>An array of connected components, or an empty array.</returns>
    /// <since>7.18</since>
    public Brep[] GetConnectedComponents()
    {
      using (var rc = new SimpleArrayBrepPointer())
      {
        IntPtr const_ptr_this = ConstPointer();
        IntPtr ptr_breps = rc.NonConstPointer();
        UnsafeNativeMethods.ON_Brep_GetConnectedComponents(const_ptr_this, ptr_breps);
        GC.KeepAlive(this);
        return rc.ToNonConstArray();
      }
    }

#if RHINO_SDK
    /// <summary>
    /// If this Brep has two or more components connected by tangent edges,
    /// then duplicates of the connected components are returned.
    /// </summary>
    /// <param name="angleTolerance">The angle tolerance, in radians, used to determine tangent edges.</param>
    /// <param name="includeMeshes">If true, any cached meshes on this Brep are copied to the returned Breps.</param>
    /// <returns>An array of tangent edge connected components, or an empty array.</returns>
    /// <since>8.7</since>
    [ConstOperation]
    public Brep[] GetTangentConnectedComponents(double angleTolerance, bool includeMeshes)
    {
      using (var rc = new SimpleArrayBrepPointer())
      {
        IntPtr const_ptr_this = ConstPointer();
        IntPtr ptr_breps = rc.NonConstPointer();
        UnsafeNativeMethods.ON_Brep_GetTangentConnectedComponents(const_ptr_this, angleTolerance, includeMeshes, ptr_breps);
        GC.KeepAlive(this);
        return rc.ToNonConstArray();
      }
    }

    /// <summary>
    /// Constructs all the Wireframe curves for this Brep.
    /// </summary>
    /// <param name="density">Wireframe density. Valid values range between -1 and 99.</param>
    /// <returns>An array of Wireframe curves or null on failure.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public Curve[] GetWireframe(int density)
    {
      IntPtr const_ptr_this = ConstPointer();
      using (var output = new SimpleArrayCurvePointer())
      {
      IntPtr ptr_output = output.NonConstPointer();

      UnsafeNativeMethods.ON_Brep_GetWireframe(const_ptr_this, density, ptr_output);
      GC.KeepAlive(this);
      return output.ToNonConstArray();
    }
    }
#endif

    /// <summary>
    /// Duplicate all the corner vertices of this Brep.
    /// </summary>
    /// <returns>An array or corner vertices.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public Point3d[] DuplicateVertices()
    {
      IntPtr const_ptr_this = ConstPointer();

      using (var output_points = new SimpleArrayPoint3d())
      {
        IntPtr output_points_ptr = output_points.NonConstPointer();

        UnsafeNativeMethods.ON_Brep_DuplicateVertices(const_ptr_this, output_points_ptr);
        GC.KeepAlive(this);
        return output_points.ToArray();
      }
    }


    /// <summary>
    /// Reverses entire brep orientation of all faces.
    /// </summary>
    /// <since>5.0</since>
    public void Flip()
    {
      IntPtr ptr_this = NonConstPointer();
      UnsafeNativeMethods.ON_Brep_Flip(ptr_this);
      GC.KeepAlive(this);
    }

    /// <summary>
    /// Extrudes this Brep along a path. Each naked edge becomes a side face and,
    /// if requested, every face is copied to the end of the path as a cap.
    /// </summary>
    /// <param name="pathCurve">
    /// The path to extrude along. The side faces follow the shape of the curve,
    /// and the cap faces are moved from the start of the curve to its end.
    /// </param>
    /// <param name="cap">If true, the extrusion is capped with a translated copy of this Brep's faces.</param>
    /// <returns>A new Brep with this Brep's faces and the new faces on success, or null on failure.</returns>
    /// <remarks>
    /// This is intended for open surfaces and polysurfaces. A closed Brep has no naked edges,
    /// so only the caps are added.
    /// The new faces are oriented to match this Brep's faces, so a closed result can have normals
    /// that point inward. Check <see cref="SolidOrientation"/> and call <see cref="Flip"/> if needed.
    /// The caller is responsible for making sure the result does not self-intersect.
    /// </remarks>
    /// <since>9.0</since>
    [ConstOperation]
    public Brep CreateExtrusion(Curve pathCurve, bool cap)
    {
      if (null == pathCurve)
        throw new ArgumentNullException(nameof(pathCurve));
      IntPtr const_ptr_this = ConstPointer();
      IntPtr const_ptr_curve = pathCurve.ConstPointer();
      IntPtr ptr_brep = UnsafeNativeMethods.ON_Brep_BrepExtrude(const_ptr_this, const_ptr_curve, cap);
      GC.KeepAlive(this);
      GC.KeepAlive(pathCurve);
      if (IntPtr.Zero == ptr_brep)
        return null;
      return CreateGeometryHelper(ptr_brep, null) as Brep;
    }

    /// <summary>See if this and other are same brep geometry.</summary>
    /// <param name="other">other brep.</param>
    /// <param name="tolerance">tolerance to use when comparing control points.</param>
    /// <returns>true if breps are the same.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public bool IsDuplicate(Brep other, double tolerance)
    {
      IntPtr const_ptr_this = ConstPointer();
      IntPtr const_ptr_other = other.ConstPointer();
      bool rc = UnsafeNativeMethods.ON_Brep_IsDuplicate(const_ptr_this, const_ptr_other, tolerance);
      GC.KeepAlive(other);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// Tests the brep to see if its topology information is valid.
    /// </summary>
    /// <param name="log">
    /// If the brep topology is not valid, then a brief English description of
    /// the problem is appended to the log.  The information appended to log is
    /// suitable for low-level debugging purposes by programmers and is not
    /// intended to be useful as a high level user interface tool.
    /// </param>
    /// <returns>true if the topology is valid; false otherwise.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public bool IsValidTopology(out string log)
    {
      using (var sh = new StringHolder())
      {
        IntPtr const_ptr_this = ConstPointer();
        IntPtr ptr_string = sh.NonConstPointer();
        bool rc = UnsafeNativeMethods.ON_Brep_IsValidTest(const_ptr_this, UnsafeNativeMethods.BrepValidTest.IsValidTopology, ptr_string);
        GC.KeepAlive(this);
        log = sh.ToString();
        return rc;
      }
    }

    /// <summary>
    /// Expert user function that tests the brep to see if its geometry information is valid.
    /// The value of brep.IsValidTopology() must be true before brep.IsValidGeometry() can be
    /// safely called.
    /// </summary>
    /// <param name="log">
    /// If the brep geometry is not valid, then a brief description of the problem
    /// in English is assigned to this out parameter. The information is suitable for
    /// low-level debugging purposes by programmers and is not intended to be
    /// useful as a high level user interface tool. Otherwise, <see cref="string.Empty"/>.
    /// </param>
    /// <returns>A value that indicates whether the geometry is valid.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public bool IsValidGeometry(out string log)
    {
      using (var sh = new StringHolder())
      {
        IntPtr const_ptr_this = ConstPointer();
        IntPtr ptr_string = sh.NonConstPointer();
        bool rc = UnsafeNativeMethods.ON_Brep_IsValidTest(const_ptr_this, UnsafeNativeMethods.BrepValidTest.IsValidGeometry, ptr_string);
        GC.KeepAlive(this);
        log = sh.ToString();
        return rc;
      }
    }

    /// <summary>
    /// Expert user function that tests the brep to see if its tolerances and
    /// flags are valid.  The values of brep.IsValidTopology() and
    /// brep.IsValidGeometry() must be true before brep.IsValidTolerancesAndFlags()
    /// can be safely called.
    /// </summary>
    /// <param name="log">
    /// If the brep tolerance or flags are not valid, then a brief description 
    /// of the problem in English is assigned to this out parameter. The information is
    /// suitable for low-level debugging purposes by programmers and is not
    /// intended to be useful as a high level user interface tool. Otherwise, <see cref="string.Empty"/>.
    /// </param>
    /// <returns>A value that indicates </returns>
    /// <since>5.0</since>
    [ConstOperation]
    public bool IsValidTolerancesAndFlags(out string log)
    {
      using (var sh = new StringHolder())
      {
        IntPtr const_ptr_this = ConstPointer();
        IntPtr ptr_string = sh.NonConstPointer();
        bool rc = UnsafeNativeMethods.ON_Brep_IsValidTest(const_ptr_this, UnsafeNativeMethods.BrepValidTest.IsValidTolerancesAndFlags, ptr_string);
        GC.KeepAlive(this);
        log = sh.ToString();
        return rc;
      }
    }

#if RHINO_SDK
    /// <summary>
    /// Finds a point on the brep that is closest to testPoint.
    /// </summary>
    /// <param name="testPoint">Base point to project to brep.</param>
    /// <returns>The point on the Brep closest to testPoint or Point3d.Unset if the operation failed.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public Point3d ClosestPoint(Point3d testPoint)
    {
      Point3d pt_cp;
      Vector3d vc_cp;
      ComponentIndex ci;
      double s, t;

      if (!ClosestPoint(testPoint, out pt_cp, out ci, out s, out t, double.MaxValue, out vc_cp))
      {
        return Point3d.Unset;
      }
      return pt_cp;
    }

    /// <summary>
    /// Finds a point on the Brep that is closest to testPoint.
    /// The method searches all Brep faces looking for the one closest to testPoint.
    /// When found, if the closest point falls on the inactive region of the face, then 
    /// the method finds the face's edge that is closest to testPoint.
    /// </summary>
    /// <param name="testPoint">Base point to project to surface.</param>
    /// <param name="closestPoint">Location of the closest Brep point.</param>
    /// <param name="ci">Component index of the Brep component that contains the closest point. 
    /// Possible component index types are ComponentIndexType.BrepEdge and ComponentIndexType.BrepFace.</param>
    /// <param name="s">If ci.ComponentIndexType == ComponentIndexType.BrepEdge, then s is the parameter of the closest edge point.</param>
    /// <param name="t">If ci.ComponentIndexType == ComponentIndexType.BrepFace, then (s,t) is the parameter of the closest face point.</param>
    /// <param name="maximumDistance">
    /// If maximumDistance &gt; 0, then only points whose distance is &lt;= maximumDistance will be returned.
    /// Using a positive value of maximumDistance can substantially speed up the search.</param>
    /// <param name="normal">
    /// If ci.ComponentIndexType == ComponentIndexType.BrepEdge, then this is the tangent to the edge at s.
    /// If ci.ComponentIndexType == ComponentIndexType.BrepFace, then this is the normal to the face at (s,t).
    /// </param>
    /// <returns>true if the operation succeeded, false otherwise.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public bool ClosestPoint(Point3d testPoint,
      out Point3d closestPoint, out ComponentIndex ci,
      out double s, out double t, double maximumDistance, out Vector3d normal)
    {
      ci = Geometry.ComponentIndex.Unset;
      s = RhinoMath.UnsetValue;
      t = RhinoMath.UnsetValue;
      normal = Vector3d.Unset;
      closestPoint = Point3d.Unset;

      IntPtr const_ptr_this = ConstPointer();
      bool rc = UnsafeNativeMethods.ON_Brep_GetClosestPoint(const_ptr_this, testPoint,
        ref closestPoint, ref ci, ref s, ref t, maximumDistance, ref normal);
      GC.KeepAlive(this);

      return rc;
    }

    /// <summary>
    /// Measures how far apart two Breps are where they overlap, such as a surface and its refit.
    /// Both directions are measured, at about 10000 samples on each Brep.
    /// </summary>
    /// <param name="brepA">The first Brep.</param>
    /// <param name="brepB">The second Brep.</param>
    /// <param name="tolerance">
    /// A sample past a naked edge of the other Brep by no more than tolerance still has a counterpart.
    /// The maximum is refined until its location changes by less than tolerance/1000.
    /// </param>
    /// <returns>The deviation, or null if a Brep has no faces or tolerance is not positive.</returns>
    internal static BrepDeviation ComputeDeviation(Brep brepA, Brep brepB, double tolerance)
    {
      return ComputeDeviation(brepA, brepB, tolerance, null);
    }

    /// <summary>
    /// Measures how far apart two Breps are where they overlap, such as a surface and its refit.
    /// See <see cref="BrepDeviationMeasure"/>.
    /// </summary>
    /// <param name="brepA">The first Brep.</param>
    /// <param name="brepB">The second Brep.</param>
    /// <param name="tolerance">
    /// A sample past a naked edge of the other Brep by no more than tolerance still has a counterpart.
    /// The maximum is refined until its location changes by less than tolerance/1000.
    /// </param>
    /// <param name="options">See <see cref="BrepDeviationOptions"/>. Null for the defaults.</param>
    /// <returns>
    /// The deviation, or null if a Brep has no faces, tolerance is not positive,
    /// <see cref="BrepDeviationOptions.SampleCount"/> is less than 1, or the computation was cancelled.
    /// </returns>
    /// <remarks>
    /// The maximum is refined from the largest samples, so a peak narrower than the sample spacing can be
    /// missed. A bound on the error cannot be given.
    /// The faces of each Brep are sampled on a grid within the bounding box of their outer loop, with cells
    /// of about equal length along the isocurves, and their edges other than seams at about equal lengths.
    /// The mean is over the face samples only.
    /// </remarks>
    internal static BrepDeviation ComputeDeviation(Brep brepA, Brep brepB, double tolerance, BrepDeviationOptions options)
    {
      if (brepA == null) throw new ArgumentNullException(nameof(brepA));
      if (brepB == null) throw new ArgumentNullException(nameof(brepB));
      if (options == null) options = new BrepDeviationOptions();

      // Not Runtime.Interop.MarshalProgressAndCancelToken: see Intersect.Intersection.GeometryPlane.
      ThreadTerminator terminator = null;
      var registration = default(CancellationTokenRegistration);
      if (options.CancellationToken.CanBeCanceled)
      {
        terminator = new ThreadTerminator();
        registration = options.CancellationToken.Register(terminator.RequestCancel);
      }
      ProgressReporter reporter = null;
      if (options.ProgressReporter != null)
      {
        reporter = new ProgressReporter(options.ProgressReporter);
        reporter.Enable();
      }
      IntPtr ptr_deviation = UnsafeNativeMethods.CRhinoBrepDeviation_New();
      try
      {
        bool rc = UnsafeNativeMethods.RHC_RhinoBrepDeviation(brepA.ConstPointer(), brepB.ConstPointer(), tolerance,
          options.BothDirections, options.SampleCount, options.KeepSamples, options.SampleMesh,
          terminator != null ? terminator.NonConstPointer() : IntPtr.Zero, reporter != null ? reporter.SerialNumber : 0, ptr_deviation);
        GC.KeepAlive(brepA);
        GC.KeepAlive(brepB);
        if (!rc)
          return null;
        return new BrepDeviation(new BrepDeviationMeasure(ptr_deviation, false),
          options.BothDirections ? new BrepDeviationMeasure(ptr_deviation, true) : null);
      }
      finally
      {
        UnsafeNativeMethods.CRhinoBrepDeviation_Delete(ptr_deviation);
        // Dispose waits for a callback that is running, so none runs after the terminator is deleted.
        registration.Dispose();
        if (terminator != null) terminator.Dispose();
        if (reporter != null) reporter.Disable();
      }
    }

    /// <summary>
    /// Find the indices of all brep faces, edges and vertices that are within tolerance of a test-point.
    /// </summary>
    /// <param name="point">Test point.</param>
    /// <param name="tolerance">Coincidence tolerance.</param>
    /// <param name="faces">Array of BrepFace indices.</param>
    /// <param name="edges">Array of BrepEdge indices.</param>
    /// <param name="vertices">Array of BrepVertex indices.</param>
    /// <since>6.2</since>
    [ConstOperation]
    public void FindCoincidentBrepComponents(
      Point3d point,
      double tolerance,
      out int[] faces,
      out int[] edges,
      out int[] vertices)
    {
      tolerance = Math.Max(tolerance, 1e-64);

      if (!point.IsValid)
      {
        faces = new int[0];
        edges = new int[0];
        vertices = new int[0];
        return;
      }

      // No possible solutions if point is too far away from the brep.
      BoundingBox box = GetBoundingBox(false);
      if (box.ClosestPoint(point).DistanceTo(point) > tolerance)
      {
        faces = new int[0];
        edges = new int[0];
        vertices = new int[0];
        return;
      }

      // Arrays of lengths that match the vertices, edges and faces.
      // FALSE = do not include, TRUE = include
      bool[] vertexMap = new bool[Vertices.Count];
      bool[] edgeMap = new bool[Edges.Count];
      bool[] faceMap = new bool[Faces.Count];

      // First iterate over all vertices.
      foreach (BrepVertex vertex in Vertices)
      {
        double distance = vertex.Location.DistanceTo(point);
        if (distance <= tolerance)
        {
          // This vertex is within tolerance of the point, 
          // which means that all adjacent edges and faces are too.
          vertexMap[vertex.VertexIndex] = true;
          int[] edgeList = vertex.EdgeIndices();
          foreach (int edgeIndex in edgeList)
            if (!edgeMap[edgeIndex])
            {
              edgeMap[edgeIndex] = true;
              int[] faceList = Edges[edgeIndex].AdjacentFaces();
              for (int i = 0; i < faceList.Length; i++)
                faceMap[faceList[i]] = true;
            }
        }
      }

      // Then iterate over all edges.
      foreach (BrepEdge edge in Edges)
        if (!edgeMap[edge.EdgeIndex])
          if (edge.ClosestPoint(point, out double t, tolerance))
          {
            double distance = edge.PointAt(t).DistanceTo(point);
            if (distance <= tolerance)
            {
              // This edge is within tolerance of the point, 
              // which means that all adjacent faces are too.
              edgeMap[edge.EdgeIndex] = true;
              int[] faceList = edge.AdjacentFaces();
              for (int i = 0; i < faceList.Length; i++)
                faceMap[faceList[i]] = true;
            }
          }

      // Finally iterate over all faces.
      foreach (BrepFace face in Faces)
        if (!faceMap[face.FaceIndex])
          if (face.ClosestPoint(point, out double u, out double v)) // Remember, this uses ON_Surface closest point logic.
            if (face.IsPointOnFace(u, v) != PointFaceRelation.Exterior)
            {
              double distance = face.PointAt(u, v).DistanceTo(point);
              if (distance <= tolerance)
                faceMap[face.FaceIndex] = true;
            }

      faces = ToIndexArray(faceMap);
      edges = ToIndexArray(edgeMap);
      vertices = ToIndexArray(vertexMap);
    }
    /// <summary>
    /// Set all indexed values in a Boolean array to true.
    /// Utility function for above.
    /// </summary>
    /// <param name="ints">Array of indices.</param>
    /// <param name="bools">Boolean array.</param>
    private static void AssignIndices(int[] ints, bool[] bools)
    {
      for (int i = 0; i < ints.Length; i++)
        bools[ints[i]] = true;
    }
    private static int[] ToIndexArray(bool[] map)
    {
      int count = 0;
      for (int i = 0; i < map.Length; i++)
        if (map[i]) count++;

      int[] array = new int[count];
      int k = 0;

      if (count > 0)
        for (int i = 0; i < map.Length; i++)
          if (map[i])
            array[k++] = i;

      return array;
    }

    /// <summary>
    /// Determines if point is inside a Brep.  This question only makes sense when
    /// the brep is a closed and manifold.  This function does not check for
    /// closed or manifold, so result is not valid in those cases.  Intersects
    /// a line through point with brep, finds the intersection point Q closest
    /// to point, and looks at face normal at Q.  If the point Q is on an edge
    /// or the intersection is not transverse at Q, then another line is used.
    /// </summary>
    /// <param name="point">3d point to test.</param>
    /// <param name="tolerance">
    /// 3d distance tolerance used for intersection and determining strict inclusion.
    /// A good default is RhinoMath.SqrtEpsilon.
    /// </param>
    /// <param name="strictlyIn">
    /// if true, point is in if inside brep by at least tolerance.
    /// if false, point is in if truly in or within tolerance of boundary.
    /// </param>
    /// <returns>
    /// true if point is in, false if not.
    /// </returns>
    /// <since>5.0</since>
    [ConstOperation]
    public bool IsPointInside(Point3d point, double tolerance, bool strictlyIn)
    {
      IntPtr const_ptr_this = ConstPointer();
      bool rc = UnsafeNativeMethods.RHC_RhinoIsPointInBrep(const_ptr_this, point, tolerance, strictlyIn);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// Finds a point inside of a solid Brep.
    /// </summary>
    /// <param name="tolerance">
    /// Used for intersecting rays and is not necessarily related to the distance from the brep to the found point.
    /// When in doubt, use the document's model absolute tolerance.
    /// </param>
    /// <param name="point">A point inside the solid Brep.</param>
    /// <returns>
    /// Returns false if the input is not solid and manifold, if the Brep's bounding box is less than 2.0 * tolerance wide, 
    /// or if no point could be found due to ray shooting or other errors. Otherwise, true is returned.
    /// </returns>
    /// <since>6.19</since>
    [ConstOperation]
    public bool GetPointInside(double tolerance, out Point3d point)
    {
      point = Point3d.Unset;
      IntPtr const_ptr_this = ConstPointer();
      bool rc = UnsafeNativeMethods.RHC_RhinoGetPointInSolidBrep(const_ptr_this, tolerance, ref point);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// Prepares this Brep for a Boolean or intersection operation by applying the
    /// same cleanup Rhino performs when a Brep is added to the document. Breps that
    /// have never been added to a document can fail these operations, or return
    /// unexpected results, without it.
    /// </summary>
    /// <returns>true if the Brep is ready to use, false otherwise.</returns>
    /// <remarks>
    /// Because kinked surfaces can cause problems downstream, Rhino, by default,
    /// splits kinked surfaces when adding Breps to the document. So this method
    /// splits all kinky Brep faces. Also, because inward pointing face normals for
    /// solid Breps can cause problems, Rhino flips inward pointing normals for solids
    /// when adding Breps to the document. So this method checks the solid orientation
    /// and, if inward, flips the face normals.
    /// <para>
    /// This method modifies the Brep in place. If it returns false, then the Brep was
    /// modified but is no longer valid. Duplicate the Brep first if you need to keep
    /// the original, and note that flipping an inward pointing solid discards a
    /// deliberately inside out orientation.
    /// </para>
    /// </remarks>
    /// <since>9.0</since>
    public bool PrepareForBooleans()
    {
      return PrepareForBooleans(RhinoMath.DefaultAngleTolerance);
    }

    /// <summary>
    /// Prepares this Brep for a Boolean or intersection operation by applying the
    /// same cleanup Rhino performs when a Brep is added to the document. Breps that
    /// have never been added to a document can fail these operations, or return
    /// unexpected results, without it.
    /// </summary>
    /// <param name="angleToleranceRadians">
    /// Angle tolerance, in radians, used to split kinky faces.
    /// When in doubt, use the document's model angle tolerance.
    /// </param>
    /// <returns>true if the Brep is ready to use, false otherwise.</returns>
    /// <remarks>
    /// Because kinked surfaces can cause problems downstream, Rhino, by default,
    /// splits kinked surfaces when adding Breps to the document. So this method
    /// splits all kinky Brep faces. Also, because inward pointing face normals for
    /// solid Breps can cause problems, Rhino flips inward pointing normals for solids
    /// when adding Breps to the document. So this method checks the solid orientation
    /// and, if inward, flips the face normals.
    /// <para>
    /// This method modifies the Brep in place. If it returns false, then the Brep was
    /// modified but is no longer valid. Duplicate the Brep first if you need to keep
    /// the original, and note that flipping an inward pointing solid discards a
    /// deliberately inside out orientation.
    /// </para>
    /// </remarks>
    /// <since>9.0</since>
    public bool PrepareForBooleans(double angleToleranceRadians)
    {
      int face_count = Faces.Count;
      int edge_count = Edges.Count;

      Faces.SplitKinkyFaces(angleToleranceRadians, true);
      bool modified = face_count != Faces.Count || edge_count != Edges.Count;

      if (BrepSolidOrientation.Inward == SolidOrientation)
      {
        Flip();
        modified = true;
      }

      // Validating an unmodified Brep is expensive and pointless.
      return !modified || IsValid;
    }

    /// <summary>
    /// Returns a new Brep that is equivalent to this Brep with all planar holes capped.
    /// </summary>
    /// <param name="tolerance">Tolerance to use for capping.</param>
    /// <returns>New brep on success. null on error.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public Brep CapPlanarHoles(double tolerance)
    {
      IntPtr const_ptr_this = ConstPointer();
      IntPtr ptr_brep = UnsafeNativeMethods.RHC_CapPlanarHoles(const_ptr_this, tolerance);
      GC.KeepAlive(this);
      return IntPtr.Zero == ptr_brep ? null : new Brep(ptr_brep, null);
    }

    /// <summary>
    /// If any edges of this brep overlap edges of otherBrep, merge a copy of otherBrep into this
    /// brep joining all edges that overlap within tolerance.
    /// </summary>
    /// <param name="otherBrep">Brep to be added to this brep.</param>
    /// <param name="tolerance">3d distance tolerance for detecting overlapping edges.</param>
    /// <param name="compact">if true, set brep flags and tolerances, remove unused faces and edges.</param>
    /// <returns>true if any edges were joined.</returns>
    /// <remarks>
    /// if no edges overlap, this brep is unchanged.
    /// otherBrep is copied if it is merged with this, and otherBrep is always unchanged
    /// Use this to join a list of breps in a series.
    /// When joining multiple breps in series, compact should be set to false.
    /// Call compact on the last Join.
    /// </remarks>
    /// <since>5.0</since>
    public bool Join(Brep otherBrep, double tolerance, bool compact)
    {
      IntPtr ptr_this = NonConstPointer();
      IntPtr const_ptr_other = otherBrep.ConstPointer();
      bool rc = UnsafeNativeMethods.RHC_RhinoJoinBreps2(ptr_this, const_ptr_other, tolerance, compact);
      GC.KeepAlive(otherBrep);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// Joins naked edge pairs within the same brep that overlap within tolerance.
    /// </summary>
    /// <param name="tolerance">The tolerance value.</param>
    /// <returns>number of joins made.</returns>
    /// <since>5.0</since>
    public int JoinNakedEdges(double tolerance)
    {
      IntPtr ptr_this = NonConstPointer();
      int rc = UnsafeNativeMethods.RHC_RhinoJoinBrepNakedEdges(ptr_this, tolerance);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// Merges adjacent coplanar faces into single faces.
    /// </summary>
    /// <param name="tolerance">
    /// Tolerance for determining when edges are adjacent.
    /// When in doubt, use the document's ModelAbsoluteTolerance property.
    /// </param>
    /// <returns>true if faces were merged, false if no faces were merged.</returns>
    /// <since>5.0</since>
    public bool MergeCoplanarFaces(double tolerance)
    {
      return MergeCoplanarFaces(tolerance, RhinoMath.UnsetValue);
    }

    /// <summary>
    /// Merges adjacent coplanar faces into single faces.
    /// </summary>
    /// <param name="tolerance">
    /// Tolerance for determining when edges are adjacent.
    /// When in doubt, use the document's ModelAbsoluteTolerance property.
    /// </param>
    /// <param name="angleTolerance">
    /// Angle tolerance, in radians, for determining when faces are parallel.
    /// When in doubt, use the document's ModelAngleToleranceRadians property.
    /// </param>
    /// <returns>true if faces were merged, false if no faces were merged.</returns>
    /// <since>6.10</since>
    public bool MergeCoplanarFaces(double tolerance, double angleTolerance)
    {
      IntPtr ptr_this = NonConstPointer();
      bool rc = UnsafeNativeMethods.RHC_RhinoMergeCoplanarFaces(ptr_this, tolerance, angleTolerance);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// Merges coplanar faces adjacent to Brep face into a single face.
    /// </summary>
    /// <param name="faceIndex">The index of the Brep face to search.</param>
    /// <param name="tolerance">
    /// Tolerance for determining when edges are adjacent.
    /// When in doubt, use the document's ModelAbsoluteTolerance property.
    /// </param>
    /// <param name="angleTolerance">
    /// Angle tolerance, in radians, for determining when faces are parallel.
    /// When in doubt, use the document's ModelAngleToleranceRadians property.
    /// </param>
    /// <returns>true if faces were merged, false if no faces were merged.</returns>
    /// <since>7.19</since>
    public bool MergeCoplanarFaces(int faceIndex, double tolerance, double angleTolerance)
    {
      IntPtr ptr_this = NonConstPointer();
      bool rc = UnsafeNativeMethods.RHC_RhinoMergeCoplanarFaces2(ptr_this, faceIndex, tolerance, angleTolerance);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// Merges two coplanar, adjacent Brep faces into a single face.
    /// </summary>
    /// <param name="faceIndex0">The index of the first Brep face.</param>
    /// <param name="faceIndex1">The index of the second Brep face.</param>
    /// <param name="tolerance">
    /// Tolerance for determining when edges are adjacent.
    /// When in doubt, use the document's ModelAbsoluteTolerance property.
    /// </param>
    /// <param name="angleTolerance">
    /// Angle tolerance, in radians, for determining when faces are parallel.
    /// When in doubt, use the document's ModelAngleToleranceRadians property.
    /// </param>
    /// <returns>true if faces were merged, false if no faces were merged.</returns>
    /// <since>7.19</since>
    public bool MergeCoplanarFaces(int faceIndex0, int faceIndex1, double tolerance, double angleTolerance)
    {
      IntPtr ptr_this = NonConstPointer();
      bool rc = UnsafeNativeMethods.RHC_RhinoMergeCoplanarFaces3(ptr_this, faceIndex0, faceIndex1, tolerance, angleTolerance);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// Merges two adjacent Brep faces that lie on the same cylinder into a single face.
    /// The merged face keeps the outer boundary and any holes of the two faces.
    /// </summary>
    /// <param name="faceIndex0">The index of the first Brep face.</param>
    /// <param name="faceIndex1">The index of the second Brep face.</param>
    /// <param name="tolerance">
    /// Tolerance for determining when the faces share the same underlying cylinder.
    /// When in doubt, use the document's ModelAbsoluteTolerance property.
    /// </param>
    /// <param name="angleTolerance">
    /// Angle tolerance, in radians, for determining when the cylinder axes are parallel.
    /// When in doubt, use the document's ModelAngleToleranceRadians property.
    /// </param>
    /// <returns>
    /// true if the faces were merged. false if they were not, in which case the Brep is unchanged.
    /// </returns>
    /// <remarks>
    /// When the faces are merged, the face, edge and trim indices of the Brep can change.
    /// </remarks>
    public bool MergeCylindricalFaces(int faceIndex0, int faceIndex1, double tolerance, double angleTolerance)
    {
      IntPtr ptr_this = NonConstPointer();
      bool rc = UnsafeNativeMethods.RHC_RhinoMergeCylindricalFaces(ptr_this, faceIndex0, faceIndex1, tolerance, angleTolerance);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// Splits a Brep into pieces using a Brep as a cutter.
    /// </summary>
    /// <param name="cutter">The Brep to use as a cutter.</param>
    /// <param name="intersectionTolerance">The tolerance with which to compute intersections.</param>
    /// <returns>A new array of Breps. This array can be empty.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public Brep[] Split(Brep cutter, double intersectionTolerance)
    {
      bool raised;
      return Split(cutter, intersectionTolerance, out raised);
    }

    /// <summary>
    /// Splits a Brep into pieces using a Brep as a cutter.
    /// </summary>
    /// <param name="cutter">The Brep to use as a cutter.</param>
    /// <param name="intersectionTolerance">The tolerance with which to compute intersections.</param>
    /// <param name="toleranceWasRaised">
    /// Set to true if the split failed at intersectionTolerance but succeeded
    /// when the tolerance was increased to twice intersectionTolerance.
    /// </param>
    /// <returns>A new array of Breps. This array can be empty.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public Brep[] Split(Brep cutter, double intersectionTolerance, out bool toleranceWasRaised)
    {
      toleranceWasRaised = false;
      IntPtr const_ptr_this = ConstPointer();
      IntPtr const_ptr_cutter = cutter.ConstPointer();
      using (var breps = new SimpleArrayBrepPointer())
      {
        IntPtr const_ptr_breps = breps.NonConstPointer();
        UnsafeNativeMethods.RHC_RhinoBrepSplit(const_ptr_this, const_ptr_cutter, const_ptr_breps, intersectionTolerance, ref toleranceWasRaised);
        GC.KeepAlive(cutter);
        GC.KeepAlive(this);
        return breps.ToNonConstArray();
      }
    }

    /// <summary>
    /// Splits a Brep into pieces using Breps as cutters.
    /// </summary>
    /// <param name="cutters">One or more Breps to use as cutters.</param>
    /// <param name="intersectionTolerance">The tolerance with which to compute intersections.</param>
    /// <returns>A new array of Breps. This array can be empty.</returns>
    /// <since>6.13</since>
    [ConstOperation]
    public Brep[] Split(IEnumerable<Brep> cutters, double intersectionTolerance)
    {
      IntPtr const_ptr_this = ConstPointer();
      using (var inbreps = new SimpleArrayBrepPointer())
      {
        foreach (Brep b in cutters)
          inbreps.Add(b, true);
        using (var outbreps = new SimpleArrayBrepPointer())
        {
          IntPtr const_ptr_inbreps = inbreps.ConstPointer();
          IntPtr ptr_outbreps = outbreps.NonConstPointer();
          UnsafeNativeMethods.RHC_RhinoBrepSplit2(const_ptr_this, const_ptr_inbreps, ptr_outbreps, intersectionTolerance);
          GC.KeepAlive(cutters);
          GC.KeepAlive(this);
          return outbreps.ToNonConstArray();
        }
      }
    }

    /// <summary>
    /// Splits a Brep into pieces using curves, at least partially on the Brep, as cutters.
    /// </summary>
    /// <param name="cutters">The splitting curves. Only the portion of the curve on the Brep surface will be used for cutting.</param>
    /// <param name="intersectionTolerance">The tolerance with which to compute intersections.</param>
    /// <returns>A new array of Breps. This array can be empty.</returns>
    /// <since>6.13</since>
    [ConstOperation]
    public Brep[] Split(IEnumerable<Curve> cutters, double intersectionTolerance)
    {
      IntPtr const_ptr_this = ConstPointer();
      using (var incurves = new SimpleArrayCurvePointer(cutters))
      using (var outbreps = new SimpleArrayBrepPointer())
      {
        IntPtr const_ptr_incurves = incurves.ConstPointer();
        IntPtr ptr_outbreps = outbreps.NonConstPointer();
        UnsafeNativeMethods.RHC_RhinoBrepSplit3(const_ptr_this, const_ptr_incurves, ptr_outbreps, intersectionTolerance);
        GC.KeepAlive(cutters);
        GC.KeepAlive(this);
        return outbreps.ToNonConstArray();
      }
    }

    /// <summary>
    /// Splits a Brep into pieces using a combination of curves, to be extruded, and Breps as cutters.
    /// </summary>
    /// <param name="cutters">The curves, surfaces, faces and Breps to be used as cutters. Any other geometry is ignored.</param>
    /// <param name="normal">A construction plane normal, used in deciding how to extrude a curve into a cutter.</param>
    /// <param name="planView">Set true if the assume view is a plan, or parallel projection, view.</param>
    /// <param name="intersectionTolerance">The tolerance with which to compute intersections.</param>
    /// <returns>A new array of Breps. This array can be empty.</returns>
    /// <remarks>
    /// A Curve in cutters is extruded to produce a surface to use as a cutter. The extrusion direction is chosen, as in the Rhino Split command,
    /// based on the properties of the active view. In particular the construction plane Normal and whether the active view is a plan view, 
    /// a parallel projection with construction plane normal as the view direction. If planView is false and the curve is planar then the curve
    /// is extruded perpendicular to the curve, otherwise the curve is extruded in the normal direction.
    /// </remarks>
    /// <since>6.13</since>
    [ConstOperation]
    public Brep[] Split(IEnumerable<GeometryBase> cutters, Vector3d normal, bool planView, double intersectionTolerance)
    {
      IntPtr const_ptr_this = ConstPointer();
      using (var ingeometry = new SimpleArrayGeometryPointer(cutters))
      using (var outbreps = new SimpleArrayBrepPointer())
      {
        IntPtr const_ptr_ingeometry = ingeometry.ConstPointer();
        IntPtr ptr_outbreps = outbreps.NonConstPointer();
        UnsafeNativeMethods.RHC_RhinoBrepSplit4(const_ptr_this, const_ptr_ingeometry, normal, planView, intersectionTolerance, ptr_outbreps);
        GC.KeepAlive(cutters);
        GC.KeepAlive(this);
        return outbreps.ToNonConstArray();
      }
    }

    /// <summary>
    /// Trims a brep with an oriented cutter. The parts of the brep that lie inside
    /// (opposite the normal) of the cutter are retained while the parts to the
    /// outside (in the direction of the normal) are discarded.  If the Cutter is
    /// closed, then a connected component of the Brep that does not intersect the
    /// cutter is kept if and only if it is contained in the inside of cutter.
    /// That is the region bounded by cutter opposite from the normal of cutter,
    /// If cutter is not closed all these components are kept.
    /// </summary>
    /// <param name="cutter">A cutting brep.</param>
    /// <param name="intersectionTolerance">A tolerance value with which to compute intersections.</param>
    /// <returns>This Brep is not modified, the trim results are returned in an array.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public Brep[] Trim(Brep cutter, double intersectionTolerance)
    {
      IntPtr const_ptr_this = ConstPointer();
      IntPtr const_ptr_cutter = cutter.ConstPointer();
      using (var rc = new SimpleArrayBrepPointer())
      {
        IntPtr ptr_breps = rc.NonConstPointer();
        if (UnsafeNativeMethods.RHC_RhinoBrepTrim1(const_ptr_this, const_ptr_cutter, intersectionTolerance, ptr_breps) > 0)
          return rc.ToNonConstArray();
        GC.KeepAlive(cutter);
        GC.KeepAlive(this);
      }
      return new Brep[0];
    }

    /// <summary>
    /// Trims a Brep with an oriented cutter.  The parts of Brep that lie inside
    /// (opposite the normal) of the cutter are retained while the parts to the
    /// outside ( in the direction of the normal ) are discarded. A connected
    /// component of Brep that does not intersect the cutter is kept if and only
    /// if it is contained in the inside of Cutter.  That is the region bounded by
    /// cutter opposite from the normal of cutter, or in the case of a Plane cutter
    /// the half space opposite from the plane normal.
    /// </summary>
    /// <param name="cutter">A cutting plane.</param>
    /// <param name="intersectionTolerance">A tolerance value with which to compute intersections.</param>
    /// <returns>This Brep is not modified, the trim results are returned in an array.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public Brep[] Trim(Plane cutter, double intersectionTolerance)
    {
      IntPtr const_ptr_this = ConstPointer();
      using (var rc = new SimpleArrayBrepPointer())
      {
        IntPtr ptr_breps = rc.NonConstPointer();
        if (UnsafeNativeMethods.RHC_RhinoBrepTrim2(const_ptr_this, ref cutter, intersectionTolerance, ptr_breps) > 0)
          return rc.ToNonConstArray();
      }
      GC.KeepAlive(this);
      return new Brep[0];
    }

    /// <summary>
    /// Un-joins, or separates, edges within the Brep. Note, seams in closed surfaces will not separate.
    /// </summary>
    /// <param name="edgesToUnjoin">The indices of the Brep edges to un-join.</param>
    /// <returns>This Brep is not modified, the trim results are returned in an array.</returns>
    /// <since>6.0</since>
    [ConstOperation]
    public Brep[] UnjoinEdges(IEnumerable<int> edgesToUnjoin)
    {
      IntPtr const_ptr_this = ConstPointer();
      if (null == edgesToUnjoin) { throw new ArgumentNullException(nameof(edgesToUnjoin)); }
      using (var output = new SimpleArrayBrepPointer())
      {
        var list_edges_to_unjoin = new List<int>(edgesToUnjoin);
        int[] array_edges_to_unjoin = list_edges_to_unjoin.ToArray();
        IntPtr ptr_output = output.NonConstPointer();
        if (UnsafeNativeMethods.RHC_RhinoUnjoinEdges(const_ptr_this, array_edges_to_unjoin.Length, array_edges_to_unjoin, ptr_output))
          return output.ToNonConstArray();
      }
      GC.KeepAlive(this);
      return new Brep[0];
    }

    /// <summary>
    /// Joins two naked edges, or edges that are coincident or close together.
    /// </summary>
    /// <param name="edgeIndex0">The first edge index.</param>
    /// <param name="edgeIndex1">The second edge index.</param>
    /// <param name="joinTolerance">The join tolerance.</param>
    /// <param name="compact">
    /// If joining more than one edge pair and want the edge indices of subsequent pairs to remain valid, 
    /// set to false. But then call Brep.Compact() on the final result.
    /// </param>
    /// <returns>true if successful, false otherwise.</returns>
    /// <since>6.0</since>
    public bool JoinEdges(int edgeIndex0, int edgeIndex1, double joinTolerance, bool compact)
    {
      IntPtr ptr_this = NonConstPointer();
      bool rc = UnsafeNativeMethods.RHC_RhinoJoinEdges(ptr_this, edgeIndex0, edgeIndex1, joinTolerance, compact);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// Transform an array of Brep components, bend neighbors to match, and leave the rest fixed.
    /// </summary>
    /// <param name="components">The Brep components to transform.</param>
    /// <param name="xform">The transformation to apply.</param>
    /// <param name="tolerance">The desired fitting tolerance to use when bending faces that share edges with both fixed and transformed components.</param>
    /// <param name="timeLimit">
    /// If the deformation is extreme, it can take a long time to calculate the result.
    /// If time_limit > 0, then the value specifies the maximum amount of time in seconds you want to spend before giving up.
    /// </param>
    /// <param name="useMultipleThreads">True if multiple threads can be used.</param>
    /// <returns>true if successful, false otherwise.</returns>
    /// <since>6.0</since>
    public bool TransformComponent(IEnumerable<ComponentIndex> components, Transform xform, double tolerance, double timeLimit, bool useMultipleThreads)
    {
      IntPtr ptr_this = NonConstPointer();
      ComponentIndex[] arr_components = components.ToArray();
      bool rc = UnsafeNativeMethods.RHC_RhinoTransformBrepComponents(
        ptr_this,
        arr_components.Length, arr_components,
        ref xform, tolerance, timeLimit, useMultipleThreads
        );
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// Compute the Area of the Brep. If you want proper Area data with moments 
    /// and error information, use the AreaMassProperties class.
    /// </summary>
    /// <returns>The area of the Brep.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public double GetArea()
    {
      return GetArea(1.0e-6, 1.0e-6);
    }
    /// <summary>
    /// Compute the Area of the Brep. If you want proper Area data with moments 
    /// and error information, use the AreaMassProperties class.
    /// </summary>
    /// <param name="relativeTolerance">Relative tolerance to use for area calculation.</param>
    /// <param name="absoluteTolerance">Absolute tolerance to use for area calculation.</param>
    /// <returns>The area of the Brep.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public double GetArea(double relativeTolerance, double absoluteTolerance)
    {
      IntPtr const_ptr_this = ConstPointer();
      double area = UnsafeNativeMethods.ON_Brep_Area(const_ptr_this, relativeTolerance, absoluteTolerance);
      GC.KeepAlive(this);
      return area;
    }

    /// <summary>
    /// Compute the Volume of the Brep. If you want proper Volume data with moments 
    /// and error information, use the VolumeMassProperties class.
    /// </summary>
    /// <returns>The volume of the Brep.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public double GetVolume()
    {
      return GetVolume(1.0e-6, 1.0e-6);
    }
    /// <summary>
    /// Compute the Volume of the Brep. If you want proper Volume data with moments 
    /// and error information, use the VolumeMassProperties class.
    /// </summary>
    /// <param name="relativeTolerance">Relative tolerance to use for area calculation.</param>
    /// <param name="absoluteTolerance">Absolute tolerance to use for area calculation.</param>
    /// <returns>The volume of the Brep.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public double GetVolume(double relativeTolerance, double absoluteTolerance)
    {
      IntPtr const_ptr_this = ConstPointer();
      double rc = UnsafeNativeMethods.ON_Brep_Volume(const_ptr_this, relativeTolerance, absoluteTolerance);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// Individually insets faces of a brep by offsetting the faces outer edges inward and inner edges out then splitting the face with the offset curves.
    /// </summary>
    /// <param name="faceIndices">the indices of the faces to inset</param>
    /// <param name="distance">The distance to offset along the face</param>
    /// <param name="loose">If true, offset by moving edit points otherwise offset within tolerance.</param>
    /// <param name="ignoreSeams">If true, the seam edges are not offset and adjacent edges are extended to meet the seam. Otherwise offset normally.</param>
    /// <param name="creaseCorners">If true, splitting curves will be made between the creases on edge curves and creases on the inset curves.</param>
    /// <param name="tolerance">The fitting tolerance for the offset. When in doubt, use the document's absolute tolerance.</param>
    /// <param name="angleTolerance">The angle tolerance in radians for identifying creases when creasing corners.  When in doubt, use the document's angle tolerance.</param>
    /// <returns>The brep with inset faces on success. Null on error.</returns>
    /// <since>8.8</since>
    [ConstOperation]
    public Brep InsetFaces(IEnumerable<int> faceIndices, double distance, bool loose, bool ignoreSeams, bool creaseCorners, double tolerance, double angleTolerance)
    {
      if (faceIndices == null || faceIndices.Count() == 0)
      {
        return null;
      }

      IntPtr ptr_brep = ConstPointer();

      IntPtr ptr_newbrep = IntPtr.Zero;

      using (var faces = new SimpleArrayInt(faceIndices))
      {
        ptr_newbrep = UnsafeNativeMethods.RHC_RhinoInsetBrepFaces(ptr_brep, faces.ConstPointer(), distance, loose, ignoreSeams, creaseCorners, tolerance, angleTolerance);
      }
      GC.KeepAlive(this);

      return ptr_newbrep != IntPtr.Zero ? new Brep(ptr_newbrep, null) : null;
    }

    /// <summary>
    /// If the brep.Faces[faceIndex] is planar, and all the adjacent faces are planar, this function transforms brep.Faces[faceIndex]
    /// with the transform parameter and recomputes the adjacent faces. See the PushPull commands extend mode.
    /// </summary>
    /// <param name="faceIndex">The index of the face being transformed</param>
    /// <param name="transform">The transformation</param>
    /// <param name="tolerance">The tolerance for planarity checks. When in doubt, use the document's absolute tolerance.</param>
    /// <returns>The brep with the transformed face on success. Null on error.</returns>
    /// <since>8.16</since>
    public Brep PushPullExtend(int faceIndex, Transform transform, double tolerance)
    {
      IntPtr ptr_brep = ConstPointer();

      IntPtr ptr_new_brep = UnsafeNativeMethods.RHC_RhinoPushPullExtend(ptr_brep, faceIndex, ref transform, tolerance);
      GC.KeepAlive(this);

      return ptr_new_brep != IntPtr.Zero ? new Brep(ptr_new_brep, null) : null;
    }

#endif
    /// <summary>
    /// Add a 2d curve used by the brep trims
    /// </summary>
    /// <param name="curve"></param>
    /// <returns>
    /// Index used to reference this geometry in the trimming curve list
    /// </returns>
    /// <since>5.4</since>
    public int AddTrimCurve(Curve curve)
    {
      // Use const curve, the C function will duplicate the curve
      IntPtr const_ptr_curve = curve.ConstPointer();
      IntPtr ptr_this = NonConstPointer();
      int rc = UnsafeNativeMethods.ON_Brep_AddTrimCurve(ptr_this, const_ptr_curve);
      GC.KeepAlive(curve);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// Add a 3d curve used by the brep edges
    /// </summary>
    /// <param name="curve"></param>
    /// <returns>
    /// Index used to reference this geometry in the edge curve list
    /// </returns>
    /// <since>5.4</since>
    public int AddEdgeCurve(Curve curve)
    {
      // Use const curve, the C function will duplicate the curve
      IntPtr const_ptr_curve = curve.ConstPointer();
      IntPtr ptr_this = NonConstPointer();
      int rc = UnsafeNativeMethods.ON_Brep_AddEdgeCurve(ptr_this, const_ptr_curve);
      GC.KeepAlive(curve);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// Adds a 3D surface used by BrepFace.
    /// </summary>
    /// <param name="surface">A copy of the surface is added to this brep.</param>
    /// <returns>
    /// Index that should be used to reference the geometry.
    /// <para>-1 is returned if the input is not acceptable.</para>
    /// </returns>
    /// <since>5.0</since>
    public int AddSurface(Surface surface)
    {
      IntPtr const_ptr_surface = surface.ConstPointer();
      IntPtr ptr_this = NonConstPointer();
      int rc = UnsafeNativeMethods.ON_Brep_AddSurface(ptr_this, const_ptr_surface);
      GC.KeepAlive(surface);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// Appends a copy of another brep to this and updates indices of appended
    /// brep parts.  Duplicates are not removed
    /// </summary>
    /// <param name="other"></param>
    /// <since>5.4</since>
    public void Append(Brep other)
    {
      IntPtr const_ptr_other = other.ConstPointer();
      IntPtr ptr_this = NonConstPointer();
      UnsafeNativeMethods.ON_Brep_Append(ptr_this, const_ptr_other);
      GC.KeepAlive(other);
      GC.KeepAlive(this);
    }

    /// <summary>
    /// This function can be used to compute vertex information for a
    /// b-rep when everything but the Vertices array is properly filled in.
    /// It is intended to be used when creating a Brep from a 
    /// definition that does not include explicit vertex information.
    /// </summary>
    /// <since>5.4</since>
    public void SetVertices()
    {
      IntPtr ptr_this = NonConstPointer();
      UnsafeNativeMethods.ON_Brep_SetVertices(ptr_this);
      GC.KeepAlive(this);
    }

    /// <summary>
    /// This function can be used to set the BrepTrim::m_iso
    /// flag. It is intended to be used when creating a Brep from
    /// a definition that does not include compatible parameter space
    /// type information.
    /// </summary>
    /// <since>5.4</since>
    public void SetTrimIsoFlags()
    {
      IntPtr ptr_this = NonConstPointer();
      UnsafeNativeMethods.ON_Brep_SetTrimIsoFlags(ptr_this);
      GC.KeepAlive(this);
    }

    /// <summary>
    /// Set tolerances and flags in a Brep.
    /// </summary>
    /// <since>6.0</since>
    public void SetTolerancesBoxesAndFlags()
    {
      SetTolerancesBoxesAndFlags(false, true, true, true, true, true, true, true);
    }

    /// <summary>
    /// Set tolerances and flags in a Brep.
    /// </summary>
    /// <param name="bLazy">If true, only flags and tolerances that are not set will be calculated.</param>
    /// <param name="bSetVertexTolerances">Set true to compute BrepVertex tolerances.</param>
    /// <param name="bSetEdgeTolerances">Set true to compute BrepEdge tolerances.</param>
    /// <param name="bSetTrimTolerances">Set true to compute BrepTrim tolerances.</param>
    /// <param name="bSetTrimIsoFlags">Set true to compute BrepTrim.IsoStatus values.</param>
    /// <param name="bSetTrimTypeFlags">Set true to compute BrepTrim.TrimType values.</param>
    /// <param name="bSetLoopTypeFlags">Set true to compute BrepLoop.BrepLoopType values.</param>
    /// <param name="bSetTrimBoxes">Set true to compute BrepTrim bounding boxes.</param>
    /// <since>6.0</since>
    public void SetTolerancesBoxesAndFlags(
      bool bLazy,
      bool bSetVertexTolerances,
      bool bSetEdgeTolerances,
      bool bSetTrimTolerances,
      bool bSetTrimIsoFlags,
      bool bSetTrimTypeFlags,
      bool bSetLoopTypeFlags,
      bool bSetTrimBoxes
      )
    {
      IntPtr ptr_this = NonConstPointer();
      UnsafeNativeMethods.ON_Brep_SetTolerancesBoxesAndFlags(ptr_this,
        bLazy,
        bSetVertexTolerances,
        bSetEdgeTolerances,
        bSetTrimTolerances,
        bSetTrimIsoFlags,
        bSetTrimTypeFlags,
        bSetLoopTypeFlags,
        bSetTrimBoxes
        );
      GC.KeepAlive(this);
    }

#if RHINO_SDK
    /// <summary>
    /// No support is available for this function.
    /// <para>Expert user function used by MakeValidForV2 to convert trim
    /// curves from one surface to its NURBS form. After calling this function,
    /// you need to change the surface of the face to a NurbsSurface.</para>
    /// </summary>
    /// <param name="face">
    /// Face whose underlying surface has a parameterization that is different
    /// from its NURBS form.
    /// </param>
    /// <param name="nurbsSurface">NURBS form of the face's underlying surface.</param>
    /// <remarks>
    /// Don't call this function unless you know exactly what you are doing.
    /// </remarks>
    /// <since>5.0</since>
    public void RebuildTrimsForV2(BrepFace face, NurbsSurface nurbsSurface)
    {
      IntPtr ptr_this = NonConstPointer();
      IntPtr ptr_face = face.NonConstPointer();
      IntPtr const_ptr_surface = nurbsSurface.ConstPointer();
      UnsafeNativeMethods.ON_Brep_RebuildTrimsForV2(ptr_this, ptr_face, const_ptr_surface);
      Runtime.CommonObject.GcProtect(face, nurbsSurface);
      GC.KeepAlive(this);
    }

    /// <summary>
    /// No support is available for this function.
    /// <para>Expert user function that converts all geometry in Brep to NURB form.</para>
    /// </summary>
    /// <remarks>
    /// Don't call this function unless you know exactly what you are doing.
    /// </remarks>
    /// <since>6.0</since>
    public bool MakeValidForV2()
    {
      IntPtr ptr_this = NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_Brep_MakeValidForV2(ptr_this);
      GC.KeepAlive(this);
      return rc;
    }


#endif

    /// <summary>
    /// Deletes any unreferenced objects from arrays, re-indexes as needed, and
    /// shrinks arrays to minimum required size. Uses CUllUnused* members to
    /// delete any unreferenced objects from arrays.
    /// </summary>
    /// <since>5.0</since>
    public void Compact()
    {
      IntPtr ptr_this = NonConstPointer();
      UnsafeNativeMethods.ON_Brep_Compact(ptr_this);
      GC.KeepAlive(this);
    }

#if RHINO_SDK
    /// <summary>
    /// Fills in missing or fixes incorrect component information from a Brep. 
    /// Useful when reading Brep information from other file formats that do not 
    /// provide as complete of a Brep definition as required by Rhino.
    /// </summary>
    /// <param name="tolerance">The repair tolerance. When in doubt, use the document's model absolute tolerance.</param>
    /// <returns>True on success.</returns>
    /// <since>6.0</since>
    public bool Repair(double tolerance)
    {
      IntPtr ptr_brep = NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_Brep_Repair(ptr_brep, tolerance);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// Splits, or cuts up, a surface. Designed to split the underlying surface of a Brep face with edge curves.
    /// </summary>
    /// <param name="surface">The surface to cut up.</param>
    /// <param name="curves">
    /// The edge curves with consistent orientation.
    /// The curves should lie on the surface.</param>
    /// <param name="flip">If true, the input curves are oriented clockwise.</param>
    /// <param name="fitTolerance">The fitting tolerance.</param>
    /// <param name="keepTolerance">Used to decide which face to keep. For best results, should be at least 2 * fitTolerance.</param>
    /// <returns>The Brep pieces if successful, an empty array on failure.</returns>
    /// <since>8.12</since>
    public static Brep[] CutUpSurface(Surface surface, IEnumerable<Curve> curves, bool flip, double fitTolerance, double keepTolerance)
    {
      using (var curveArray = new SimpleArrayCurvePointer(curves))
      using (var brepArray = new SimpleArrayBrepPointer())
      {
        IntPtr ptr_const_surface = surface.ConstPointer();
        IntPtr ptr_const_curves = curveArray.ConstPointer();
        IntPtr ptr_breps = brepArray.NonConstPointer();
        UnsafeNativeMethods.RHC_RhinoCutUpSurface(ptr_const_surface, ptr_const_curves, flip, fitTolerance, keepTolerance, ptr_breps);
        GC.KeepAlive(surface);
        GC.KeepAlive(curves);
        return brepArray.ToNonConstArray();
      }
    }

    /// <summary>
    /// Remove all inner loops, or holes, in a Brep.
    /// </summary>
    /// <param name="tolerance">The tolerance. When in doubt, use the document's model absolute tolerance.</param>
    /// <returns>The Brep without holes if successful, null otherwise.</returns>
    /// <since>6.0</since>
    [ConstOperation]
    public Brep RemoveHoles(double tolerance)
    {
      IntPtr ptr_const_this = ConstPointer();
      IntPtr ptr_brep = UnsafeNativeMethods.RHC_RhinoBrepRemoveAllInnerLoops(ptr_const_this, tolerance);
      GC.KeepAlive(this);
      return CreateGeometryHelper(ptr_brep, null) as Brep;
    }

    /// <summary>
    /// Removes inner loops, or holes, in a Brep.
    /// </summary>
    /// <param name="loops">A list of BrepLoop component indexes, where BrepLoop.LoopType == Rhino.Geometry.BrepLoopType.Inner.</param>
    /// <param name="tolerance">The tolerance. When in doubt, use the document's model absolute tolerance.</param>
    /// <returns>The Brep without holes if successful, null otherwise.</returns>
    /// <since>6.8</since>
    [ConstOperation]
    public Brep RemoveHoles(IEnumerable<ComponentIndex> loops, double tolerance)
    {
      using (var loop_ci = new INTERNAL_ComponentIndexArray())
      {
        foreach (var ci in loops)
        {
          // Validate component indices
          if (ci.ComponentIndexType == ComponentIndexType.BrepLoop)
          {
            if (ci.Index >= 0 && ci.Index < Loops.Count)
            {
              BrepLoop loop = Loops[ci.Index];
              if (null != loop && loop.LoopType == Rhino.Geometry.BrepLoopType.Inner)
                loop_ci.Add(ci);
            }
          }
        }

        // Bail of no inner loops
        if (0 == loop_ci.Count)
          return null;

        IntPtr ptr_const_this = ConstPointer();
        IntPtr ptr_brep = UnsafeNativeMethods.RHC_RhinoBrepFaceRemoveInnerLoops2(ptr_const_this, loop_ci.Count, loop_ci.ToArray(), tolerance);
        GC.KeepAlive(this);
        return CreateGeometryHelper(ptr_brep, null) as Brep;
      }
    }

    /// <summary>
    /// Untrims the outer boundary of a face, expanding the face back to the boundary
    /// of its underlying surface. Inner loops (holes) are left in place. The outer
    /// boundary is only untrimmed when all of its edges are naked; otherwise the
    /// operation fails to avoid corrupting adjacent faces.
    /// </summary>
    /// <param name="faceIndex">The index of the face to untrim.</param>
    /// <returns>The untrimmed Brep if successful, null otherwise.</returns>
    /// <since>9.0</since>
    [ConstOperation]
    public Brep UntrimOuterLoop(int faceIndex)
    {
      IntPtr ptr_const_this = ConstPointer();
      IntPtr ptr_brep = UnsafeNativeMethods.RHC_RhinoBrepUntrimOuterLoop(ptr_const_this, faceIndex);
      GC.KeepAlive(this);
      return CreateGeometryHelper(ptr_brep, null) as Brep;
    }

    /// <summary>
    /// Untrims a face completely, expanding it back to its underlying surface: the
    /// outer boundary is untrimmed and all inner loops (holes) are removed.
    /// </summary>
    /// <param name="faceIndex">The index of the face to untrim.</param>
    /// <param name="tolerance">The tolerance. When in doubt, use the document's model absolute tolerance.</param>
    /// <returns>The untrimmed Brep if successful, null otherwise.</returns>
    /// <since>9.0</since>
    [ConstOperation]
    public Brep UntrimFace(int faceIndex, double tolerance)
    {
      IntPtr ptr_const_this = ConstPointer();
      IntPtr ptr_brep = UnsafeNativeMethods.RHC_RhinoBrepUntrimFace(ptr_const_this, faceIndex, tolerance);
      GC.KeepAlive(this);
      return CreateGeometryHelper(ptr_brep, null) as Brep;
    }

    /// <summary>
    /// Re-trims the given edges of this single-face Brep, replacing each deleted edge
    /// with new boundary geometry. This is the SDK equivalent of the ReplaceEdge command.
    /// </summary>
    /// <param name="edgeIndices">The indices of the edges to replace.</param>
    /// <param name="method">How the deleted edges are re-trimmed.</param>
    /// <param name="replacementCurve">
    /// The curve used to re-trim when <paramref name="method"/> is
    /// <see cref="BrepReplaceEdgeMethod.Curve"/>; ignored (may be null) otherwise.
    /// </param>
    /// <param name="tolerance">The tolerance. When in doubt, use the document's model absolute tolerance.</param>
    /// <returns>The modified Brep if successful, null otherwise (for example, if this Brep has more than one face).</returns>
    /// <since>9.0</since>
    [ConstOperation]
    public Brep ReplaceEdge(IEnumerable<int> edgeIndices, BrepReplaceEdgeMethod method, Curve replacementCurve, double tolerance)
    {
      if (edgeIndices == null)
        throw new ArgumentNullException(nameof(edgeIndices));
      int[] indices = edgeIndices.ToArray();
      if (indices.Length == 0)
        return null;

      IntPtr ptr_const_this = ConstPointer();
      IntPtr ptr_const_curve = replacementCurve == null ? IntPtr.Zero : replacementCurve.ConstPointer();
      IntPtr ptr_brep = UnsafeNativeMethods.RHC_RhinoBrepReplaceEdges(ptr_const_this, indices.Length, indices, (int)method, ptr_const_curve, tolerance);
      GC.KeepAlive(this);
      GC.KeepAlive(replacementCurve);
      return CreateGeometryHelper(ptr_brep, null) as Brep;
    }

#endif

    bool CullUnusedHelper(UnsafeNativeMethods.BrepCullUnused which)
    {
      IntPtr ptr_this = NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_Brep_CullUnused(ptr_this, which);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>Culls faces with m_face_index == -1.</summary>
    /// <returns>true if operation succeeded; false otherwise.</returns>
    /// <since>5.0</since>
    public bool CullUnusedFaces()
    {
      return CullUnusedHelper(UnsafeNativeMethods.BrepCullUnused.CullUnusedFaces);
    }

    /// <summary>Culls loops with m_loop_index == -1.</summary>
    /// <returns>true if operation succeeded; false otherwise.</returns>
    /// <since>5.0</since>
    public bool CullUnusedLoops()
    {
      return CullUnusedHelper(UnsafeNativeMethods.BrepCullUnused.CullUnusedLoops);
    }

    /// <summary>Culls trims with m_trim_index == -1.</summary>
    /// <returns>true if operation succeeded; false otherwise.</returns>
    /// <since>5.0</since>
    public bool CullUnusedTrims()
    {
      return CullUnusedHelper(UnsafeNativeMethods.BrepCullUnused.CullUnusedTrims);
    }

    /// <summary>Culls edges with m_edge_index == -1.</summary>
    /// <returns>true if operation succeeded; false otherwise.</returns>
    /// <since>5.0</since>
    public bool CullUnusedEdges()
    {
      return CullUnusedHelper(UnsafeNativeMethods.BrepCullUnused.CullUnusedEdges);
    }

    /// <summary>Culls vertices with m_vertex_index == -1.</summary>
    /// <returns>true if operation succeeded; false otherwise.</returns>
    /// <since>5.0</since>
    public bool CullUnusedVertices()
    {
      return CullUnusedHelper(UnsafeNativeMethods.BrepCullUnused.CullUnusedVertices);
    }

    /// <summary>Culls 2d curves not referenced by a trim.</summary>
    /// <returns>true if operation succeeded; false otherwise.</returns>
    /// <since>5.0</since>
    public bool CullUnused3dCurves()
    {
      return CullUnusedHelper(UnsafeNativeMethods.BrepCullUnused.CullUnused3dCurves);
    }

    /// <summary>Culls 3d curves not referenced by an edge.</summary>
    /// <returns>true if operation succeeded; false otherwise.</returns>
    /// <since>5.0</since>
    public bool CullUnused2dCurves()
    {
      return CullUnusedHelper(UnsafeNativeMethods.BrepCullUnused.CullUnused2dCurves);
    }

    /// <summary>Culls surfaces not referenced by a face.</summary>
    /// <returns>true if operation succeeded; false otherwise.</returns>
    /// <since>5.0</since>
    public bool CullUnusedSurfaces()
    {
      return CullUnusedHelper(UnsafeNativeMethods.BrepCullUnused.CullUnusedSurfaces);
    }

    /// <summary>
    /// Standardizes all trims, edges, and faces in the brep.
    /// After standardizing, there may be unused curves and surfaces in the
    /// brep.  Call Brep.Compact to remove these unused curves and surfaces.
    /// </summary>
    /// <since>5.0</since>
    public void Standardize()
    {
      IntPtr ptr_this = NonConstPointer();
      UnsafeNativeMethods.ON_Brep_Standardize(ptr_this);
      GC.KeepAlive(this);
    }
    #endregion

    #region internal helpers

    internal override GeometryBase DuplicateShallowHelper()
    {
      var rc = new Brep(IntPtr.Zero, null);
      return rc;
    }

    #endregion
  }

  /// <summary>
  /// Enumerates the possible point/BrepFace spatial relationships.
  /// </summary>
  /// <since>5.0</since>
  public enum PointFaceRelation
  {
    /// <summary>
    /// Point is on the exterior (the trimmed part) of the face.
    /// </summary>
    Exterior = 0,

    /// <summary>
    /// Point is on the interior (the existing part) of the face.
    /// </summary>
    Interior = 1,

    /// <summary>
    /// Point is in limbo.
    /// </summary>
    Boundary = 2
  }

  /// <summary>
  /// Enumerates all possible Solid Orientations for a Brep.
  /// </summary>
  /// <since>5.0</since>
  public enum BrepSolidOrientation
  {
    /// <summary>
    /// Brep is not a Solid.
    /// </summary>
    None = 0,

    /// <summary>
    /// Brep is a Solid with inward facing normals.
    /// </summary>
    Inward = -1,

    /// <summary>
    /// Brep is a Solid with outward facing normals.
    /// </summary>
    Outward = 1,

    /// <summary>
    /// Breps is a Solid but no orientation could be computed.
    /// </summary>
    Unknown = 2
  }

  /// <summary>
  /// Enumerates all possible Topological Edge adjacency types.
  /// </summary>
  /// <since>5.0</since>
  public enum EdgeAdjacency
  {
    /// <summary>
    /// Edge is not used by any faces and is therefore superfluous.
    /// </summary>
    None = 0,

    /// <summary>
    /// Edge is used by a single face.
    /// </summary>
    Naked = 1,

    /// <summary>
    /// Edge is used by two adjacent faces.
    /// </summary>
    Interior = 2,

    /// <summary>
    /// Edge is used by three or more adjacent faces.
    /// </summary>
    NonManifold = 3
  }

  /// <summary>
  /// Enumerates the possible types of edge concavity types.
  /// </summary>
  /// <since>6.2</since>
  public enum Concavity
  {
    /// <summary>
    /// Concavity is not relevant, for example naked and non-manifold edges
    /// cannot have a concavity measure.
    /// </summary>
    None = -1,
    /// <summary>
    /// Faces on either side of the edge are tangent within tolerance.
    /// </summary>
    Tangent = 0,
    /// <summary>
    /// Faces on either side of the edge are convex.
    /// </summary>
    Convex = 1,
    /// <summary>
    /// Faces on either side of the edge are concave.
    /// </summary>
    Concave = 2
  }

#if RHINO_SDK
  // Brep.ComputeDeviation and these classes are internal until the RefitTrim deviation design is settled for 10
  // (RH-100143). The Commands plug-in reaches them through InternalsVisibleTo.

  /// <summary>
  /// Options for <see cref="Brep.ComputeDeviation(Brep, Brep, double, BrepDeviationOptions)"/>.
  /// </summary>
  internal sealed class BrepDeviationOptions
  {
    /// <summary>
    /// If true, the deviation is also measured from brepB to brepA. The default is true.
    /// </summary>
    public bool BothDirections { get; set; } = true;

    /// <summary>
    /// About this many points are sampled on each Brep that is measured from, spaced by length along the
    /// isocurves of its faces and along its edges. The time taken is about proportional to it. The default
    /// is 10000.
    /// </summary>
    public int SampleCount { get; set; } = 10000;

    /// <summary>
    /// If true, <see cref="BrepDeviationMeasure.Samples"/> holds every sample. The default is false.
    /// </summary>
    public bool KeepSamples { get; set; }

    /// <summary>
    /// If true, <see cref="BrepDeviationMeasure.Mesh"/> and <see cref="BrepDeviationMeasure.VertexDeviations"/>
    /// hold the face samples as a mesh, with the deviation at each vertex. The default is false.
    /// </summary>
    public bool SampleMesh { get; set; }

    /// <summary>
    /// Checked between samples.
    /// </summary>
    public CancellationToken CancellationToken { get; set; }

    /// <summary>
    /// Receives the fraction done. Can be null.
    /// </summary>
    public IProgress<double> ProgressReporter { get; set; }
  }

  /// <summary>
  /// A point that <see cref="Brep.ComputeDeviation(Brep, Brep, double, BrepDeviationOptions)"/> sampled on the
  /// measured Brep.
  /// </summary>
  internal sealed class BrepDeviationSample
  {
    // An empty sample when ptrConstSample is IntPtr.Zero.
    internal BrepDeviationSample(IntPtr ptrConstSample)
    {
      Line line = Line.Unset;
      bool hasCounterpart = false;
      ComponentIndex component = ComponentIndex.Unset, counterpartComponent = ComponentIndex.Unset;
      Point2d parameters = Point2d.Unset, counterpartParameters = Point2d.Unset;
      UnsafeNativeMethods.CRhinoBrepDeviationSample_Get(ptrConstSample, ref line, ref hasCounterpart, ref component, ref parameters,
        ref counterpartComponent, ref counterpartParameters);
      // Native reports an empty sample with NaN points.
      Line = line.From.IsValid ? line : Line.Unset;
      HasCounterpart = hasCounterpart;
      Component = component;
      Parameters = parameters;
      CounterpartComponent = counterpartComponent;
      CounterpartParameters = counterpartParameters;
    }

    /// <summary>
    /// From the point towards the other Brep. Its length is the deviation. Line.Unset in an empty sample. Not
    /// valid where the deviation is zero, so test <see cref="Deviation"/>, not Line.IsValid.
    /// </summary>
    public Line Line { get; }

    /// <summary>
    /// The length of <see cref="Line"/>. NaN in an empty sample.
    /// </summary>
    public double Deviation
    {
      get { return Line.From.IsValid ? Line.Length : double.NaN; }
    }

    /// <summary>
    /// False where the other Brep does not overlap the measured one.
    /// </summary>
    public bool HasCounterpart { get; }

    /// <summary>
    /// The face or edge of the measured Brep that the point is on. ComponentIndex.Unset in an empty sample.
    /// </summary>
    public ComponentIndex Component { get; }

    /// <summary>
    /// The point's parameters on <see cref="Component"/>: (s,t) on a face, s on an edge, with t unset.
    /// When <see cref="BrepDeviationMeasure.Maximum"/> is moved to an edge, s is the parameter of the closest
    /// point on the edge, within the tolerance of the line's start.
    /// </summary>
    public Point2d Parameters { get; }

    /// <summary>
    /// The face, edge or vertex of the other Brep closest to the point. When the line ends on the tangent plane
    /// of a face at a naked edge, that face. ComponentIndex.Unset in an empty sample.
    /// </summary>
    public ComponentIndex CounterpartComponent { get; }

    /// <summary>
    /// The parameters on <see cref="CounterpartComponent"/>: (s,t) on a face, s on an edge with t unset, both
    /// unset at a vertex. When the line ends on the tangent plane of a face at a naked edge, the parameters of
    /// the edge's point on that face.
    /// </summary>
    public Point2d CounterpartParameters { get; }
  }

  /// <summary>
  /// The result of <see cref="Brep.ComputeDeviation(Brep, Brep, double, BrepDeviationOptions)"/>.
  /// </summary>
  internal sealed class BrepDeviation
  {
    internal BrepDeviation(BrepDeviationMeasure aToB, BrepDeviationMeasure bToA)
    {
      AToB = aToB;
      BToA = bToA;
    }

    /// <summary>
    /// Measured at samples on brepA.
    /// </summary>
    public BrepDeviationMeasure AToB { get; }

    /// <summary>
    /// Measured at samples on brepB. Null when <see cref="BrepDeviationOptions.BothDirections"/> was false.
    /// </summary>
    public BrepDeviationMeasure BToA { get; }

    /// <summary>
    /// The <see cref="BrepDeviationMeasure.Maximum"/> of the two directions with the larger deviation. An empty
    /// sample when no sample has a counterpart.
    /// </summary>
    public BrepDeviationSample Maximum
    {
      get
      {
        double a = AToB.Maximum.Deviation, b = BToA?.Maximum.Deviation ?? double.NaN;
        return (b > a || (double.IsNaN(a) && !double.IsNaN(b))) ? BToA.Maximum : AToB.Maximum;
      }
    }
  }

  /// <summary>
  /// The deviation from one Brep to another, measured at points sampled on the first. The deviation at a
  /// sample is its distance to the closest point of the other Brep. When the sample is past a naked edge
  /// of the other Brep by no more than the tolerance, it is the distance along the normal of the edge's face,
  /// and the sample's line ends on that face's tangent plane at the edge, off the other Brep by no more
  /// than the tolerance.
  /// A sample has no counterpart when that closest point is on a naked edge of the other Brep and the
  /// sample is past the edge by more than the tolerance, measured in the tangent plane of the edge's face.
  /// These samples are where the Breps do not overlap. They are counted, but are not part of
  /// <see cref="Maximum"/> or <see cref="MeanDeviation"/>.
  /// </summary>
  internal sealed class BrepDeviationMeasure
  {
    internal BrepDeviationMeasure(IntPtr ptrConstDeviation, bool bToA)
    {
      double mean = double.NaN;
      int overlapCount = 0, outsideCount = 0;
      UnsafeNativeMethods.CRhinoBrepDeviation_GetMeasure(ptrConstDeviation, bToA, ref mean, ref overlapCount, ref outsideCount);
      MeanDeviation = mean;
      OverlapCount = overlapCount;
      OutsideCount = outsideCount;
      Maximum = new BrepDeviationSample(UnsafeNativeMethods.CRhinoBrepDeviation_Maximum(ptrConstDeviation, bToA, false));
      MaximumOutside = new BrepDeviationSample(UnsafeNativeMethods.CRhinoBrepDeviation_Maximum(ptrConstDeviation, bToA, true));

      var samples = new BrepDeviationSample[UnsafeNativeMethods.CRhinoBrepDeviation_SampleCount(ptrConstDeviation, bToA)];
      for (int i = 0; i < samples.Length; i++)
        samples[i] = new BrepDeviationSample(UnsafeNativeMethods.CRhinoBrepDeviation_Sample(ptrConstDeviation, bToA, i));
      Samples = Array.AsReadOnly(samples);

      IntPtr ptrMesh = UnsafeNativeMethods.CRhinoBrepDeviation_DuplicateMesh(ptrConstDeviation, bToA);
      Mesh = IntPtr.Zero != ptrMesh ? GeometryBase.CreateGeometryHelper(ptrMesh, null) as Mesh : null;
      using (var deviations = new SimpleArrayDouble())
      {
        UnsafeNativeMethods.CRhinoBrepDeviation_GetVertexDeviations(ptrConstDeviation, bToA, deviations.NonConstPointer());
        VertexDeviations = Array.AsReadOnly(deviations.ToArray());
      }
    }

    /// <summary>
    /// The sample with a counterpart with the largest deviation, refined to a local maximum. Its
    /// <see cref="BrepDeviationSample.Component"/> is an edge when it is within the tolerance of an edge of the
    /// measured Brep, other than a seam, and a face otherwise. An empty sample when no sample has a counterpart.
    /// </summary>
    public BrepDeviationSample Maximum { get; }

    /// <summary>
    /// The mean deviation of the face samples with a counterpart, weighted by area. NaN when there are none.
    /// </summary>
    public double MeanDeviation { get; }

    /// <summary>
    /// The number of samples with a counterpart.
    /// </summary>
    public int OverlapCount { get; }

    /// <summary>
    /// The number of samples without a counterpart.
    /// </summary>
    public int OutsideCount { get; }

    /// <summary>
    /// The sample without a counterpart with the largest deviation. Not refined. An empty sample when there are
    /// none.
    /// </summary>
    public BrepDeviationSample MaximumOutside { get; }

    /// <summary>
    /// When <see cref="BrepDeviationOptions.KeepSamples"/> was true, every sample. Otherwise empty. The
    /// mesh's extra vertices are not samples.
    /// </summary>
    public IReadOnlyList<BrepDeviationSample> Samples { get; }

    /// <summary>
    /// When <see cref="BrepDeviationOptions.SampleMesh"/> was true, the face samples as a mesh. Each face's
    /// samples are a grid, joined into quads. Points on the sides of the grid, and where the face's trims cross
    /// the grid lines, are added so the mesh reaches the sides and the trims, with straight segments between
    /// those points. They are evaluated and refined from like samples, also when SampleMesh is false, but are
    /// not samples. A trim feature smaller than a grid cell can be covered by the mesh or missed by it. Edge
    /// samples are not in the mesh. The point of <see cref="Maximum"/> is a vertex when its face has mesh
    /// faces, and no vertex deviation is larger than its. Otherwise, or when the mesh has no faces, null.
    /// </summary>
    public Mesh Mesh { get; }

    /// <summary>
    /// The deviation at each vertex of <see cref="Mesh"/>, NaN where the vertex has no counterpart or its
    /// closest point on the other Brep was not found. Empty when there is no mesh.
    /// </summary>
    public IReadOnlyList<double> VertexDeviations { get; }
  }
#endif

  /// <summary>
  /// Brep vertex information
  /// </summary>
  public class BrepVertex : Point
  {
    internal BrepVertex(int index, Brep owner) : base(IntPtr.Zero, null)
    {
      VertexIndex = index;
      Brep = owner;
    }

    #region properties
    /// <summary>
    /// Gets the Brep that owns this vertex.
    /// </summary>
    /// <since>5.4</since>
    public Brep Brep { get; }

    /// <summary>
    /// Gets the index of this vertex in the Brep.Vertices collection.
    /// </summary>
    /// <since>5.4</since>
    public int VertexIndex { get; }

    /// <summary>
    /// Accuracy of vertex point, either &gt;=0.0 or <see cref="RhinoMath.UnsetValue"/>.
    /// A value of <see cref="RhinoMath.UnsetValue"/> indicates that the tolerance should be computed.
    /// A value of 0.0 indicates that the distance from the vertex to any applicable
    /// edge or trim end is &lt;= <see cref="RhinoMath.ZeroTolerance"/>.
    /// If an edge begins or ends at this vertex, then the distance from the vertex's
    /// 3d point to the appropriate end of the edge's 3d curve must be &lt;= this tolerance.
    /// If a trim begins or ends at this vertex, then the distance from the vertex's
    /// 3d point to the 3d point on the surface obtained by evaluating the surface at
    /// the appropriate end of the trimming curve must be  &lt;= this tolerance.
    /// </summary>
    /// <since>7.26</since>
    public double Tolerance
    {
      get
      {
        IntPtr ptr_const_brep = Brep.ConstPointer();
        return UnsafeNativeMethods.ON_BrepVertex_Tolerance(ptr_const_brep, VertexIndex);
      }
    }

    #endregion

#if RHINO_SDK
    /// <summary>
    /// If this vertex is part of a brep created by SubD.ProxyBrep(), 
    /// then the subd component id of the corresponding SubD vertex is returned.
    /// Otherwise 0 is returned.
    /// </summary>
    /// <since>7.19</since>
    [CLSCompliant(false)]
    public uint ProxyBrepSubDVertexId
    {
      get
      {
        IntPtr ptr_const_brep = Brep.ConstPointer();
        return UnsafeNativeMethods.ON_BrepVertex_ProxyBrepSubDVertexId(ptr_const_brep, VertexIndex);
      }
    }
#endif

    #region methods
    /// <summary>
    /// Gets the indices of all edges associated with this vertex.
    /// </summary>
    /// <returns>Empty array on failure.</returns>
    /// <since>5.12</since>
    [ConstOperation]
    public int[] EdgeIndices()
    {
      IntPtr ptr_const_brep = Brep.ConstPointer();
      using (var ei = new SimpleArrayInt())
      {
        int rc = UnsafeNativeMethods.ON_BrepVertex_EdgeIndices(ptr_const_brep, VertexIndex, ei.m_ptr);
        return rc == 0 ? new int[0] : ei.ToArray();
      }
    }
    #endregion

    internal override IntPtr _InternalGetConstPointer()
    {
      IntPtr ptr_const_brep = Brep.ConstPointer();
      return UnsafeNativeMethods.ON_BrepVertex_GetPointer(ptr_const_brep, VertexIndex);
    }

    internal override IntPtr NonConstPointer()
    {
      IntPtr ptr_const_brep = Brep.NonConstPointer();
      return UnsafeNativeMethods.ON_BrepVertex_GetPointer(ptr_const_brep, VertexIndex);
    }
  }

  /// <summary>
  /// Represents a single edge curve in a Brep object.
  /// </summary>
  public class BrepEdge : CurveProxy
  {
    internal BrepEdge(int index, Brep owner)
    {
      EdgeIndex = index;
      Brep = owner;
    }

    #region properties

    //    ON_U m_edge_user;
    //    ON_BrepTrim* Trim( int eti ) const;
    //    ON_BrepVertex* Vertex(int evi) const;
    //    int EdgeCurveIndexOf() const;
    //    const ON_Curve* EdgeCurveOf() const;
    //    bool ChangeEdgeCurve( int c3i );
    //    void UnsetPlineEdgeParameters();
    //    int m_c3i;
    //    int m_vi[2];
    //    ON_SimpleArray<int> m_ti;

    /// <summary>
    /// Gets or sets the accuracy of the edge curve (>=0.0 or RhinoMath.UnsetValue)
    /// A value of UnsetValue indicates that the tolerance should be computed.
    ///
    /// The maximum distance from the edge's 3d curve to any surface of a face
    /// that has this edge as a portion of its boundary must be &lt;= this tolerance.
    /// </summary>
    /// <since>5.0</since>
    public double Tolerance
    {
      get
      {
        IntPtr ptr_const_this = ConstPointer();
        double rc = UnsafeNativeMethods.ON_BrepEdge_GetTolerance(ptr_const_this);
        GC.KeepAlive(this);
        return rc;
      }
      set
      {
        IntPtr ptr_this = NonConstPointer();
        UnsafeNativeMethods.ON_BrepEdge_SetTolerance(ptr_this, value);
        GC.KeepAlive(this);
      }
    }

    /// <summary>
    /// Gets the number of trim-curves that use this edge.
    /// </summary>
    /// <since>5.0</since>
    public int TrimCount
    {
      get
      {
        IntPtr ptr_const_brep = Brep.ConstPointer();
        int rc = UnsafeNativeMethods.ON_Brep_EdgeTrimCount(ptr_const_brep, EdgeIndex);
        GC.KeepAlive(this);
        return rc;
      }
    }

    /// <summary>
    /// Gets the topological valency of this edge. The topological valency 
    /// is defined by how many adjacent faces share this edge.
    /// </summary>
    /// <since>5.0</since>
    public EdgeAdjacency Valence
    {
      get
      {
        switch (TrimCount)
        {
          case 0:
            return EdgeAdjacency.None;

          case 1:
            return EdgeAdjacency.Naked;

          case 2:
            return EdgeAdjacency.Interior;

          default:
            return EdgeAdjacency.NonManifold;
        }
      }
    }

    /// <summary>
    /// Gets the Brep that owns this edge.
    /// </summary>
    /// <since>5.0</since>
    public Brep Brep { get; }

    /// <summary>
    /// Gets the index of this edge in the Brep.Edges collection.
    /// </summary>
    /// <since>5.0</since>
    public int EdgeIndex { get; }

#if RHINO_SDK
    /// <summary>
    /// If this edge is part of a brep created by SubD.ProxyBrep(), 
    /// then the subd component id of the corresponding SubD edge is returned.
    /// Otherwise 0 is returned.
    /// </summary>
    /// <since>7.19</since>
    [CLSCompliant(false)]
    public uint ProxyBrepSubDEdgeId
    {
      get
      {
        IntPtr ptr_const_brep = Brep.ConstPointer();
        return UnsafeNativeMethods.ON_BrepEdge_ProxyBrepSubDEdgeId(ptr_const_brep, EdgeIndex);
      }
    }

    /// <summary>
    /// Determine the concavity of this edge at a specific parameter.
    /// </summary>
    /// <param name="t">Edge curve parameter.</param>
    /// <param name="tolerance">Angle tolerance for tangent faces.</param>
    /// <returns>Concavity measure at parameter.</returns>
    /// <since>6.2</since>
    [ConstOperation]
    public Concavity ConcavityAt(double t, double tolerance)
    {
      tolerance = Math.Cos(tolerance); // TODO: Ask Chuck about this.

      IntPtr ptr_const_edge = ConstPointer();
      int measure = UnsafeNativeMethods.ON_Brep_EdgeConcavity(ptr_const_edge, t, tolerance);
      GC.KeepAlive(this);
      switch (measure)
      {
        case 0: return Concavity.Tangent;
        case 1: return Concavity.Convex;
        case 2: return Concavity.Concave;
        default: return Concavity.None;
      }
    }
#endif
    #endregion

    #region methods

#if RHINO_SDK

    /// <summary>
    /// For each trim at this edge, find the 3d unit vector at the edge parameter in the trim's surface tangent plane,
    /// perpendicular to the edge, which points to the active side of the trim.
    /// </summary>
    /// <param name="t">edge parameter where vectors and normals are evaluated</param>
    /// <param name="vectors">3d vectors point into the face(s). One for each trim, in order of <see cref="BrepEdge.TrimIndices"/></param>
    /// <param name="normals">Surface normals at edge parameter. Perpendicular to the 3d vectors.</param>
    /// <returns>True if vectors can be found. False if edge tangent or surface normals can't be found, or if input is bad.</returns>
    /// <since>9.0</since>
    [ConstOperation]
    public bool Get3dVectorsIntoFaces(double t, out Vector3d[] vectors, out Vector3d[] normals)
    {
      vectors = normals = null;
      bool rc = false;
      IntPtr ptr_const_this = ConstPointer();
      using (SimpleArrayVector3d vs = new SimpleArrayVector3d())
      using (SimpleArrayVector3d ns = new SimpleArrayVector3d())
      {
        rc = UnsafeNativeMethods.RHC_BrepEdge_Get3dVectorsIntoFaces(ptr_const_this, t, vs.NonConstPointer(), ns.NonConstPointer());
        if (rc)
        {
          vectors = vs.ToArray();
          normals = ns.ToArray();
        }  
      }
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// For a manifold, non-boundary edge, decides whether or not the two surfaces
    /// on either side meet smoothly.
    /// </summary>
    /// <param name="angleToleranceRadians">
    /// used to decide if surface normals on either side are parallel.
    /// </param>
    /// <returns>
    /// true if edge is manifold, has exactly 2 trims, and surface normals on either
    /// side agree to within angle_tolerance.
    /// </returns>
    /// <since>5.0</since>
    [ConstOperation]
    public bool IsSmoothManifoldEdge([Optional, DefaultParameterValue(RhinoMath.DefaultAngleTolerance)] double angleToleranceRadians)
    {
      //NOTE!! don't ever use default parameters in RhinoCommon. They just lead to headache
      IntPtr ptr_const_this = ConstPointer();
      bool rc = UnsafeNativeMethods.ON_BrepEdge_IsSmoothManifoldEdge(ptr_const_this, angleToleranceRadians);
      GC.KeepAlive(this);
      return rc;
    }
#endif

    /// <summary>
    /// Gets the indices of all the BrepFaces that use this edge.
    /// </summary>
    /// <since>5.0</since>
    [ConstOperation]
    public int[] AdjacentFaces()
    {
      IntPtr ptr_const_brep = Brep.ConstPointer();
      using (var fi = new SimpleArrayInt())
      {
        int rc = UnsafeNativeMethods.ON_Brep_EdgeFaceIndices(ptr_const_brep, EdgeIndex, fi.m_ptr);
        return rc == 0 ? new int[0] : fi.ToArray();
      }
    }


    /// <summary>
    /// Gets the indices of all trims associated with this edge.
    /// </summary>
    /// <returns>Empty array on failure.</returns>
    /// <since>5.12</since>
    [ConstOperation]
    public int[] TrimIndices()
    {
      IntPtr ptr_const_brep = Brep.ConstPointer();
      using (var ti = new SimpleArrayInt())
      {
        int rc = UnsafeNativeMethods.ON_BrepEdge_TrimIndices(ptr_const_brep, EdgeIndex, ti.m_ptr);
        return rc == 0 ? new int[0] : ti.ToArray();
      }
    }

#if RHINO_SDK
    /// <summary>
    /// Get corresponding edge parameter for given trim at given trim parameter.
    /// </summary>
    /// <param name="trimIndex"></param>
    /// <param name="trimParameter"></param>
    /// <param name="edgeParameter"></param>
    /// <returns>true on success</returns>
    /// <since>5.12</since>
    [ConstOperation]
    public bool GetEdgeParameter(int trimIndex, double trimParameter, out double edgeParameter)
    {
      edgeParameter = RhinoMath.UnsetValue;
      IntPtr ptr_const_brep = Brep.ConstPointer();
      return UnsafeNativeMethods.ON_Brep_GetEdgeParameter(ptr_const_brep, trimIndex, trimParameter, ref edgeParameter);
    }
#endif

      /// <summary>
      /// Get the brep.Curves3D[] index of the 3d curve geometry used by this edge or -1.
      /// </summary>
      /// <since>6.0</since>
    public int EdgeCurveIndex
    {
      get
      {
        IntPtr const_ptr_this = ConstPointer();
        int rc = UnsafeNativeMethods.ON_BrepEdge_EdgeCurveIndex(const_ptr_this);
        GC.KeepAlive(this);
        return rc;
      }
    }

    /// <summary>
    /// Get the brep.Curves3D[] 3d curve geometry used by this edge or null.
    /// </summary>
    /// <since>6.0</since>
    public Curve EdgeCurve
    {
      get
      {
        int index = EdgeCurveIndex;
        if (index < 0)
          return null;
        return Brep.Curves3D[index];
      }
    }

    /// <summary>
    /// Set 3d curve geometry used by a b-rep edge.
    /// </summary>
    /// <param name="curve3dIndex">index of 3d curve in m_C3[] array</param>
    /// <returns>true if successful</returns>
    /// <since>5.4</since>
    public bool SetEdgeCurve(int curve3dIndex)
    {
      IntPtr ptr_brep = Brep.NonConstPointer();
      return UnsafeNativeMethods.ON_Brep_SetEdgeCurve(ptr_brep, EdgeIndex, curve3dIndex, Interval.Unset);
    }

    /// <summary>
    /// Set 3d curve geometry used by a b-rep edge.
    /// </summary>
    /// <param name="curve3dIndex">index of 3d curve in m_C3[] array</param>
    /// <param name="subDomain"></param>
    /// <returns>true if successful</returns>
    /// <since>5.4</since>
    public bool SetEdgeCurve(int curve3dIndex, Interval subDomain)
    {
      IntPtr ptr_brep = Brep.NonConstPointer();
      return UnsafeNativeMethods.ON_Brep_SetEdgeCurve(ptr_brep, EdgeIndex, curve3dIndex, subDomain);
    }

    /// <summary>
    /// BrepVertex at start of edge
    /// </summary>
    /// <since>5.10</since>
    public BrepVertex StartVertex
    {
      get
      {
        IntPtr const_ptr_this = ConstPointer();
        int index = UnsafeNativeMethods.ON_BrepEdge_BrepVertex(const_ptr_this, 0);
        if (index < 0)
          return null;
        GC.KeepAlive(this);
        return new BrepVertex(index, Brep);
      }
    }

    /// <summary>
    /// BrepVertex at end of edge
    /// </summary>
    /// <since>5.10</since>
    public BrepVertex EndVertex
    {
      get
      {
        IntPtr const_ptr_this = ConstPointer();
        int index = UnsafeNativeMethods.ON_BrepEdge_BrepVertex(const_ptr_this, 1);
        if (index < 0)
          return null;
        GC.KeepAlive(this);
        return new BrepVertex(index, Brep);
      }
    }

    internal override IntPtr _InternalGetConstPointer()
    {
      if (null != Brep)
      {
        IntPtr ptr_const_brep = Brep.ConstPointer();
        return UnsafeNativeMethods.ON_Brep_BrepEdgePointer(ptr_const_brep, EdgeIndex);
      }
      return IntPtr.Zero;
    }
    #endregion
  }

  /// <summary>
  /// Each brep trim has a defined type.
  /// </summary>
  /// <since>5.1</since>
  public enum BrepTrimType
  {
    /// <summary>Unknown type</summary>
    Unknown = 0,
    /// <summary>
    /// Trim is connected to an edge, is part of an outer, inner or
    /// slit loop, and is the only trim connected to the edge.
    /// </summary>
    Boundary = 1,
    /// <summary>
    /// Trim is connected to an edge, is part of an outer, inner or slit loop,
    /// no other trim from the same loop is connected to the edge, and at least
    /// one trim from a different loop is connected to the edge.
    /// </summary>
    Mated = 2,
    /// <summary>
    /// trim is connected to an edge, is part of an outer, inner or slit loop,
    /// and one other trim from the same loop is connected to the edge.
    /// (There can be other mated trims that are also connected to the edge.
    /// For example, the non-manifold edge that results when a surface edge lies
    /// in the middle of another surface.)  Non-manifold "cuts" have seam trims too.
    /// </summary>
    Seam = 3,
    /// <summary>
    /// Trim is part of an outer loop, the trim's 2d curve runs along the singular
    /// side of a surface, and the trim is NOT connected to an edge. (There is
    /// no 3d edge because the surface side is singular.)
    /// </summary>
    Singular = 4,
    /// <summary>
    /// Trim is connected to an edge, is the only trim in a curve-on-surface loop, and
    /// is the only trim connected to the edge.
    /// </summary>
    CurveOnSurface = 5,
    /// <summary>
    /// Trim is a point on a surface, trim.m_pbox is records surface parameters,
    /// and is the only trim in a point-on-surface loop.  This trim is not connected to
    /// an edge and has no 2d curve.
    /// </summary>
    PointOnSurface = 6,
    /// <summary></summary>
    Slit = 7
  }


  /// <summary>
  /// Brep trim information is stored in BrepTrim classes. Brep.Trims is an
  /// array of all the trims in the brep. A BrepTrim is derived from CurveProxy
  /// so the trim can supply easy to use evaluation tools via the Curve virtual
  /// member functions.
  /// Note well that the domains and orientations of the curve m_C2[trim.m_c2i]
  /// and the trim as a curve may not agree.
  /// </summary>
  public class BrepTrim : CurveProxy
  {
    #region fields
    int m_index;

    internal BrepTrim(int index, Brep owner)
    {
      m_index = index;
      Brep = owner;
    }
    #endregion

    /// <summary>
    /// Gets the Brep that owns this trim.
    /// </summary>
    /// <since>5.1</since>
    public Brep Brep { get; }

    int GetItemIndex(UnsafeNativeMethods.BrepTrimType which)
    {
      IntPtr ptr_const_brep = Brep.ConstPointer();
      return UnsafeNativeMethods.ON_BrepTrim_ItemIndex(ptr_const_brep, m_index, which);
    }

    /// <summary>
    /// Loop that this trim belongs to
    /// </summary>
    /// <since>5.1</since>
    public BrepLoop Loop
    {
      get
      {
        int index = GetItemIndex(UnsafeNativeMethods.BrepTrimType.LoopIndex);
        if (index < 0)
          return null;
        return Brep.Loops[index];
      }
    }

    /// <summary>
    /// Brep face this trim belongs to
    /// </summary>
    /// <since>5.1</since>
    public BrepFace Face
    {
      get
      {
        int index = GetItemIndex(UnsafeNativeMethods.BrepTrimType.FaceIndex);
        if (index < 0)
          return null;
        return Brep.Faces[index];
      }
    }

    /// <summary>
    /// Brep edge this trim belongs to. This will be null for singular trims
    /// </summary>
    /// <since>5.1</since>
    public BrepEdge Edge
    {
      get
      {
        int index = GetItemIndex(UnsafeNativeMethods.BrepTrimType.EdgeIndex);
        if (index < 0)
          return null;
        return Brep.Edges[index];
      }
    }

    /// <summary>
    /// Gets the Brep.Curves2D 2d curve index of the 2d curve geometry used by this trim, or -1.
    /// </summary>
    /// <since>6.0</since>
    public int TrimCurveIndex
    {
      get { return GetItemIndex(UnsafeNativeMethods.BrepTrimType.Curve2dIndex); }
    }

    /// <summary>
    /// Gets the Brep.Curves2D 2d curve geometry used by this trim, or null.
    /// </summary>
    /// <since>6.0</since>
    public Curve TrimCurve
    {
      get
      {
        int index = GetItemIndex(UnsafeNativeMethods.BrepTrimType.Curve2dIndex);
        if (index < 0)
          return null;
        return Brep.Curves2D[index];
      }
    }

    /// <summary>
    /// Gets the index of this trim in the Brep.Trims collection.
    /// </summary>
    /// <since>5.1</since>
    public int TrimIndex
    {
      get { return m_index; }
    }

    /// <summary>Type of trim</summary>
    /// <since>5.1</since>
    public BrepTrimType TrimType
    {
      get
      {
        IntPtr ptr_const_brep = Brep.ConstPointer();
        return (BrepTrimType)UnsafeNativeMethods.ON_BrepTrim_Type(ptr_const_brep, m_index);
      }
      set
      {
        IntPtr ptr_brep = Brep.NonConstPointer();
        UnsafeNativeMethods.ON_BrepTrim_SetType(ptr_brep, m_index, (int)value);
      }
    }

    /// <summary></summary>
    /// <since>5.6</since>
    public IsoStatus IsoStatus
    {
      get
      {
        IntPtr ptr_const_brep = Brep.ConstPointer();
        return (IsoStatus)UnsafeNativeMethods.ON_BrepTrim_Iso(ptr_const_brep, m_index);
      }
      set
      {
        IntPtr ptr_brep = Brep.NonConstPointer();
        UnsafeNativeMethods.ON_BrepTrim_SetIso(ptr_brep, m_index, (int)value);
      }
    }

    /// <summary>
    /// Get orientation of trim with respect to it's corresponding edge.
    /// </summary>
    /// <returns>true if the 2d trim and 3d edge have opposite orientations</returns>
    /// <since>5.12</since>
    [ConstOperation]
    public bool IsReversed()
    {
      IntPtr const_ptr_this = ConstPointer();
      bool rc = UnsafeNativeMethods.ON_BrepTrim_GetRevFlag(const_ptr_this);
      GC.KeepAlive(this);
      return rc;
    }

#if RHINO_SDK
    /// <summary>
    /// Get corresponding trim parameter at given edge parameter.
    /// </summary>
    /// <param name="edgeParameter"></param>
    /// <param name="trimParameter"></param>
    /// <returns>true on success</returns>
    /// <since>5.12</since>
    [ConstOperation]
    public bool GetTrimParameter(double edgeParameter, out double trimParameter)
    {
      trimParameter = RhinoMath.UnsetValue;
      IntPtr ptr_const_brep = Brep.ConstPointer();
      return UnsafeNativeMethods.ON_Brep_GetTrimParameter(ptr_const_brep, TrimIndex, edgeParameter, ref trimParameter);
    }
#endif

    /// <summary>
    /// The values in tolerance[] record the accuracy of the parameter space
    /// trimming curves.
    /// </summary>
    /// <remarks>
    /// <para>tolerance[0] = accuracy of parameter space curve in first ("u") parameter</para>
    /// <para>tolerance[1] = accuracy of parameter space curve in second ("v") parameter</para>
    /// <para>
    /// A value of RhinoMath.UnsetValue indicates that the tolerance should be computed.
    /// If the value &gt;= 0.0, then the tolerance is set.
    /// If the value is RhinoMath.UnsetValue, then the tolerance needs to be computed.
    /// </para>
    /// <para>
    /// If the trim is not singular, then the trim must have an edge. If P is a
    /// 3d point on the edge's curve and surface(u,v) = Q is the point on the
    /// surface that is closest to P, then there must be a parameter t in the
    /// interval [m_t[0], m_t[1]] such that
    ///  |u - curve2d(t)[0]| &lt;= tolerance[0]
    /// and
    ///  |v - curve2d(t)[1]| &lt;= tolerance[1]
    ///
    /// If P is the 3d point for the vertex brep.m_V[m_vi[k]] and (uk,vk) is the
    /// corresponding end of the trim's parameter space curve, then there must be
    /// a surface parameter (u,v) such that:
    /// </para>
    /// <list type="bullet">
    /// <item><description>
    /// the distance from the 3d point surface(u,v) to P is &lt;= brep.m_V[m_vi[k]].m_tolerance,
    /// </description></item>
    /// <item><description>|u-uk| &lt;= tolerance[0].</description></item>
    /// <item><description>|v-vk| &lt;= tolerance[1].</description></item>
    /// </list>
    /// </remarks>
    /// <param name="toleranceU"></param>
    /// <param name="toleranceV"></param>
    /// <since>5.6</since>
    [ConstOperation]
    public void GetTolerances(out double toleranceU, out double toleranceV)
    {
      IntPtr ptr_const_brep = Brep.ConstPointer();
      toleranceU = UnsafeNativeMethods.ON_BrepTrim_Tolerance(ptr_const_brep, m_index, 0);
      toleranceV = UnsafeNativeMethods.ON_BrepTrim_Tolerance(ptr_const_brep, m_index, 1);
    }


    /// <summary>
    /// The values in tolerance[] record the accuracy of the parameter space
    /// trimming curves.
    /// </summary>
    /// <remarks>
    /// <para>tolerance[0] = accuracy of parameter space curve in first ("u") parameter</para>
    /// <para>tolerance[1] = accuracy of parameter space curve in second ("v") parameter</para>
    /// <para>
    /// A value of RhinoMath.UnsetValue indicates that the tolerance should be computed.
    /// If the value &gt;= 0.0, then the tolerance is set.
    /// If the value is RhinoMath.UnsetValue, then the tolerance needs to be computed.
    /// </para>
    /// <para>
    /// If the trim is not singular, then the trim must have an edge. If P is a
    /// 3d point on the edge's curve and surface(u,v) = Q is the point on the
    /// surface that is closest to P, then there must be a parameter t in the
    /// interval [m_t[0], m_t[1]] such that
    ///  |u - curve2d(t)[0]| &lt;= tolerance[0]
    /// and
    ///  |v - curve2d(t)[1]| &lt;= tolerance[1]
    ///
    /// If P is the 3d point for the vertex brep.m_V[m_vi[k]] and (uk,vk) is the
    /// corresponding end of the trim's parameter space curve, then there must be
    /// a surface parameter (u,v) such that:
    /// </para>
    /// <list type="bullet">
    /// <item><description>
    /// the distance from the 3d point surface(u,v) to P is &lt;= brep.m_V[m_vi[k]].m_tolerance,
    /// </description></item>
    /// <item><description>|u-uk| &lt;= tolerance[0].</description></item>
    /// <item><description>|v-vk| &lt;= tolerance[1].</description></item>
    /// </list>
    /// </remarks>
    /// <param name="toleranceU"></param>
    /// <param name="toleranceV"></param>
    /// <since>5.6</since>
    public void SetTolerances(double toleranceU, double toleranceV)
    {
      IntPtr ptr_brep = Brep.NonConstPointer();
      UnsafeNativeMethods.ON_BrepTrim_SetTolerance(ptr_brep, m_index, 0, toleranceU);
      UnsafeNativeMethods.ON_BrepTrim_SetTolerance(ptr_brep, m_index, 1, toleranceV);
    }

    /// <summary>
    /// Set 2d curve geometry used by a b-rep trim.
    /// </summary>
    /// <param name="curve2dIndex">index of 2d curve in m_C2[] array</param>
    /// <returns>true if successful</returns>
    /// <since>5.4</since>
    public bool SetTrimCurve(int curve2dIndex)
    {
      IntPtr ptr_brep = Brep.NonConstPointer();
      return UnsafeNativeMethods.ON_Brep_SetTrimCurve(ptr_brep, m_index, curve2dIndex, Interval.Unset);
    }

    /// <summary>
    /// BrepVertex at start of trim
    /// </summary>
    /// <since>6.0</since>
    public BrepVertex StartVertex
    {
      get
      {
        IntPtr const_ptr_this = ConstPointer();
        int index = UnsafeNativeMethods.ON_BrepTrim_BrepVertex(const_ptr_this, 0);
        if (index < 0)
          return null;
        GC.KeepAlive(this);
        return new BrepVertex(index, Brep);
      }
    }

    /// <summary>
    /// BrepVertex at end of trim
    /// </summary>
    /// <since>6.0</since>
    public BrepVertex EndVertex
    {
      get
      {
        IntPtr const_ptr_this = ConstPointer();
        int index = UnsafeNativeMethods.ON_BrepTrim_BrepVertex(const_ptr_this, 1);
        if (index < 0)
          return null;
        GC.KeepAlive(this);
        return new BrepVertex(index, Brep);
      }
    }

    /// <summary>
    /// Set 2d curve geometry used by a b-rep trim.
    /// </summary>
    /// <param name="curve2dIndex">index of 2d curve in m_C2[] array</param>
    /// <param name="subDomain"></param>
    /// <returns>true if successful</returns>
    /// <since>5.4</since>
    public bool SetTrimCurve(int curve2dIndex, Interval subDomain)
    {
      IntPtr ptr_brep = Brep.NonConstPointer();
      return UnsafeNativeMethods.ON_Brep_SetTrimCurve(ptr_brep, m_index, curve2dIndex, subDomain);
    }

    internal override IntPtr _InternalGetConstPointer()
    {
      if (null != Brep)
      {
        IntPtr ptr_const_brep = Brep.ConstPointer();
        return UnsafeNativeMethods.ON_Brep_BrepTrimPointer(ptr_const_brep, m_index);
      }
      return IntPtr.Zero;
    }
  }

  /// <summary>
  /// Each brep loop has a defined type, e.g. outer, inner or point on surface.
  /// </summary>
  /// <since>5.0</since>
  public enum BrepLoopType
  {
    /// <summary>
    /// Unknown loop type.
    /// </summary>
    Unknown = 0,
    /// <summary>
    /// 2d loop curves form a simple closed curve with a counterclockwise orientation.
    /// </summary>
    Outer = 1,
    /// <summary>
    /// 2d loop curves form a simple closed curve with a clockwise orientation.
    /// </summary>
    Inner = 2,
    /// <summary>
    /// Always closed - used internally during splitting operations.
    /// </summary>
    Slit = 3,
    /// <summary>
    /// "loop" is a curve-on-surface made from a single (open or closed) trim that
    /// has type TrimType.CurveOnSurface.
    /// </summary>
    CurveOnSurface = 4,
    /// <summary>
    /// "loop" is a PointOnSurface made from a single trim that has
    /// type TrimType.PointOnSurface.
    /// </summary>
    PointOnSurface = 5
  }

  /// <summary>
  /// Represent a single loop in a Brep object. A loop is composed
  /// of a list of trim curves.
  /// </summary>
  public class BrepLoop : GeometryBase
  {
    internal BrepLoop(int index, Brep owner)
    {
      ConstructConstObject(owner, index);
      LoopIndex = index;
      Brep = owner;
    }

    internal override IntPtr _InternalGetConstPointer()
    {
      IntPtr ptr_const_brep = Brep.ConstPointer();
      return UnsafeNativeMethods.ON_BrepLoop_GetPointer(ptr_const_brep, LoopIndex);
    }

    #region properties
    /// <summary>
    /// Gets the Brep that owns this loop.
    /// </summary>
    /// <since>5.0</since>
    public Brep Brep { get; }

    /// <summary>
    /// Gets the index of this loop in the Brep.Loops collection.
    /// </summary>
    /// <since>5.0</since>
    public int LoopIndex { get; }

    /// <summary>
    /// BrepFace this loop belongs to.
    /// </summary>
    /// <since>5.0</since>
    public BrepFace Face
    {
      get
      {
        IntPtr ptr_const_brep = Brep.ConstPointer();
        int face_index = UnsafeNativeMethods.ON_BrepLoop_FaceIndex(ptr_const_brep, LoopIndex);
        if (face_index < 0)
          return null;
        return Brep.Faces[face_index];
      }
    }

    /// <summary>
    /// type of loop.
    /// </summary>
    /// <since>5.0</since>
    public BrepLoopType LoopType
    {
      get
      {
        IntPtr ptr_const_brep = Brep.ConstPointer();
        return (BrepLoopType)UnsafeNativeMethods.ON_BrepLoop_Type(ptr_const_brep, LoopIndex);
      }
    }

    Collections.BrepTrimList m_trims;
    /// <summary>
    /// List of trims for this loop
    /// </summary>
    /// <since>5.1</since>
    public Collections.BrepTrimList Trims
    {
      get { return m_trims ?? (m_trims = new Collections.BrepTrimList(this)); }
    }

    /// <summary>
    /// True if the loop's trims all run along the edge's of the underlying surface's parameter space.
    /// </summary>
    /// <since>8.20</since>
    public bool IsSurfaceBoundary
    {
      get
      {
        IntPtr ptr_const_brep = Brep.ConstPointer();
        return UnsafeNativeMethods.ON_Brep_LoopIsSurfaceBoundary(ptr_const_brep, LoopIndex);
      }
    }

    #endregion

    #region methods

    /// <summary>
    /// Create a 3D curve that approximates the loop geometry.
    /// </summary>
    /// <returns>A 3D curve that approximates the loop or null on failure.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public Curve To3dCurve()
    {
      IntPtr ptr_const_brep = Brep.ConstPointer();
      IntPtr ptr_loop_curve = UnsafeNativeMethods.ON_BrepLoop_GetCurve3d(ptr_const_brep, LoopIndex);
      return CreateGeometryHelper(ptr_loop_curve, null) as Curve;
    }

    /// <summary>
    /// Create a 2d curve that traces the entire loop
    /// </summary>
    /// <returns></returns>
    /// <since>5.1</since>
    [ConstOperation]
    public Curve To2dCurve()
    {
      IntPtr ptr_const_brep = Brep.ConstPointer();
      IntPtr ptr_loop_curve = UnsafeNativeMethods.ON_BrepLoop_GetCurve2d(ptr_const_brep, LoopIndex);
      return CreateGeometryHelper(ptr_loop_curve, null) as Curve;
    }

    /// <summary>
    /// Extrudes this loop along a path. Each trim of the loop that has an edge becomes a side face.
    /// </summary>
    /// <param name="pathCurve">
    /// The path to extrude along. The side faces follow the shape of the curve,
    /// and the cap face is moved from the start of the curve to its end.
    /// </param>
    /// <param name="cap">
    /// If true and this is an outer or inner loop, the extrusion is capped with a translated copy
    /// of the face's surface, trimmed by a copy of this loop only.
    /// </param>
    /// <returns>A new Brep with the owning Brep's faces and the new faces on success, or null on failure.</returns>
    /// <remarks>The caller is responsible for making sure the result does not self-intersect.</remarks>
    /// <since>9.0</since>
    [ConstOperation]
    public Brep CreateExtrusion(Curve pathCurve, bool cap)
    {
      if (null == pathCurve)
        throw new ArgumentNullException(nameof(pathCurve));
      IntPtr ptr_const_brep = Brep.ConstPointer();
      IntPtr const_ptr_curve = pathCurve.ConstPointer();
      IntPtr ptr_brep = UnsafeNativeMethods.ON_BrepLoop_BrepExtrudeLoop(ptr_const_brep, LoopIndex, const_ptr_curve, cap);
      GC.KeepAlive(Brep);
      GC.KeepAlive(pathCurve);
      if (IntPtr.Zero == ptr_brep)
        return null;
      return CreateGeometryHelper(ptr_brep, null) as Brep;
    }
    #endregion
  }

  /// <summary>
  /// Provides strongly-typed access to brep faces.
  /// <para>A Brep face is composed of one surface and trimming curves.</para>
  /// </summary>
  public class BrepFace : SurfaceProxy
  {
    #region fields
    internal Brep m_brep;
    #endregion

    #region constructors
    internal BrepFace(int index, Brep owner)
    {
      FaceIndex = index;
      m_brep = owner;
    }
    #endregion

    #region properties

    /// <summary>
    /// Gets the Brep that owns this face.
    /// </summary>
    /// <since>6.9</since>
    public Brep Brep => m_brep;

    /// <summary>
    /// true if face orientation is opposite of natural surface orientation.
    /// </summary>
    /// <example>
    /// <code source='examples\vbnet\ex_evnormal.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_evnormal.cs' lang='cs'/>
    /// <code source='examples\py\ex_evnormal.py' lang='py'/>
    /// </example>
    /// <since>5.0</since>
    public bool OrientationIsReversed
    {
      get
      {
        IntPtr ptr_const_this = ConstPointer();
        bool rc = UnsafeNativeMethods.ON_BrepFace_IsReversed(ptr_const_this);
        GC.KeepAlive(this);
        return rc;
      }
      set
      {
        IntPtr ptr_this = NonConstPointer();
        UnsafeNativeMethods.ON_BrepFace_SetIsReversed(ptr_this, value);
        GC.KeepAlive(this);
      }
    }

    /// <summary>
    /// Gets a value indicating whether the face is synonymous with the underlying surface. 
    /// If a Face has no trimming curves then it is considered a Surface.
    /// </summary>
    /// <since>5.0</since>
    public bool IsSurface
    {
      get
      {
        IntPtr ptr_const_brep = m_brep.ConstPointer();
        bool rc = UnsafeNativeMethods.ON_Brep_FaceIsSurface(ptr_const_brep, FaceIndex);
        GC.KeepAlive(m_brep);
        return rc;
      }
    }

    /// <summary>Index of face in Brep.Faces array.</summary>
    /// <since>5.0</since>
    public int FaceIndex { get; }

    /// <summary>
    /// Surface index of the 3d surface geometry used by this face or -1
    /// </summary>
    /// <since>5.6</since>
    public int SurfaceIndex
    {
      get
      {
        IntPtr ptr_const_this = ConstPointer();
        int rc = UnsafeNativeMethods.ON_BrepFace_SurfaceIndex(ptr_const_this);
        GC.KeepAlive(this);
        return rc;
      }
    }

    Collections.BrepLoopList m_loop_list;
    /// <summary>
    /// Loops in this face.
    /// </summary>
    /// <since>5.0</since>
    public Collections.BrepLoopList Loops
    {
      get
      {
        return m_loop_list ?? (m_loop_list = new Collections.BrepLoopList(this));
      }
    }

    /// <summary>
    /// Every face has a single outer loop.
    /// </summary>
    /// <since>5.0</since>
    public BrepLoop OuterLoop
    {
      get
      {
        IntPtr ptr_const_this = ConstPointer();
        int index = UnsafeNativeMethods.ON_BrepFace_OuterLoopIndex(ptr_const_this);
        if (index < 0)
          return null;
        GC.KeepAlive(this);
        return Loops[index];
      }
    }

    /// <summary>
    /// This face's rendering material channel index.
    /// </summary>
    /// <since>6.26</since>
    public int MaterialChannelIndex
    {
      get
      {
        IntPtr ptr_const_this = ConstPointer();
        int rc = UnsafeNativeMethods.ON_BrepFace_MaterialChannelIndex(ptr_const_this);
        GC.KeepAlive(this);
        return rc;
      }
      set
      {
        IntPtr ptr_this = NonConstPointer();
        UnsafeNativeMethods.ON_BrepFace_SetMaterialChannelIndex(ptr_this, value);
        GC.KeepAlive(this);
      }
    }
    #endregion

    #region methods
    internal override IntPtr _InternalGetConstPointer()
    {
      if (null != m_brep)
      {
        IntPtr ptr_const_brep = m_brep.ConstPointer();
        return UnsafeNativeMethods.ON_Brep_BrepFacePointer(ptr_const_brep, FaceIndex);
      }
      return IntPtr.Zero;
    }
    internal override IntPtr NonConstPointer()
    {
      if (null != m_brep)
      {
        IntPtr ptr_brep = m_brep.NonConstPointer();
        return UnsafeNativeMethods.ON_Brep_BrepFacePointer(ptr_brep, FaceIndex);
      }
      return base.NonConstPointer();
    }

#if RHINO_SDK
    /// <summary>
    /// Pulls one or more points to a brep face.
    /// </summary>
    /// <param name="points">Points to pull.</param>
    /// <param name="tolerance">Tolerance for pulling operation. Only points that are closer than tolerance will be pulled to the face.</param>
    /// <returns>An array of pulled points.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public Point3d[] PullPointsToFace(IEnumerable<Point3d> points, double tolerance)
    {
      int count;
      Point3d[] inpoints = Rhino.Collections.RhinoListHelpers.GetConstArray(points, out count);
      if (inpoints == null || inpoints.Length < 1)
        return null;
      IntPtr const_ptr_brep = m_brep.ConstPointer();
      using (var outpoints = new SimpleArrayPoint3d())
      {
        IntPtr ptr_outpoints = outpoints.NonConstPointer();
        int points_pulled = UnsafeNativeMethods.RHC_RhinoPullPointsToFace(const_ptr_brep, FaceIndex, count, inpoints, ptr_outpoints, tolerance);
        GC.KeepAlive(m_brep);
        return points_pulled < 1 ? new Point3d[0] : outpoints.ToArray();
      }
    }

    /// <summary>
    ///  Returns the surface draft angle and point at a parameter.
    /// </summary>
    /// <param name="testPoint">The u,v parameter on the face to evaluate.</param>
    /// <param name="testAngle">The angle in radians to test.</param>
    /// <param name="pullDirection">The pull direction.</param>
    /// <param name="edge">Restricts the point placement to an edge.</param>
    /// <param name="draftPoint">The draft angle point.</param>
    /// <param name="draftAngle">The draft angle in radians.</param>
    /// <returns>True if successful, false otherwise.</returns>
    /// <since>6.0</since>
    [ConstOperation]
    public bool DraftAnglePoint(Point2d testPoint, double testAngle, Vector3d pullDirection, bool edge, out Point3d draftPoint, out double draftAngle)
    {
      draftPoint = Point3d.Unset;
      draftAngle = RhinoMath.UnsetValue;
      IntPtr ptr_const_this = ConstPointer();
      var rc = UnsafeNativeMethods.RHC_RhinoDraftAnglePoint(ptr_const_this, testPoint, testAngle, pullDirection, edge, ref draftPoint, ref draftAngle);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// Remove all inner loops, or holes, from a Brep face.
    /// </summary>
    /// <param name="tolerance"></param>
    /// <returns></returns>
    /// <since>6.0</since>
    [ConstOperation]
    public Brep RemoveHoles(double tolerance)
    {
      IntPtr ptr_const_this = ConstPointer();
      ComponentIndex ci = ComponentIndex();
      IntPtr ptr_brep = UnsafeNativeMethods.RHC_RhinoBrepFaceRemoveInnerLoops(ptr_const_this, ref ci, tolerance);
      GC.KeepAlive(this);
      return CreateGeometryHelper(ptr_brep, null) as Brep;
    }

    /// <summary>
    /// Get the closest point to this face. Closest point finding respects the trims on the face.
    /// </summary>
    /// <param name="testPoint"></param>
    /// <param name="maximumDistance">The maximum allowed distance.
    /// <para>Past this distance, the search is given up and false is returned.</para>
    /// <para>Use 0 to turn off this parameter.</para></param>
    /// <param name="u">The surface u-parameter for the closest point</param>
    /// <param name="v">The surface v-parameter for the closest point</param>
    /// <returns></returns>
    /// <since>9.0</since>
    [ConstOperation]
    public bool ClosestPointOnFace(Point3d testPoint, out double u, out double v, double maximumDistance)
    {
      u = v = RhinoMath.UnsetValue;
      IntPtr ptr_const_this = ConstPointer();
      bool rc = UnsafeNativeMethods.RHC_RhinoBrepFaceGetClosestPoint(ptr_const_this, testPoint, maximumDistance, ref u, ref v);
      GC.KeepAlive(this);
      return rc;
    }

#endif

    /// <summary>
    /// Extrude a face in a Brep.
    /// </summary>
    /// <param name="pathCurve">The path to extrude along. Note, the direction of the extrusion will follow the direction of the curve.</param>
    /// <param name="cap">If true, the extrusion is capped with a translation of the face being extruded</param>
    /// <returns>A Brep on success or null on failure.</returns>
    /// <since>5.3</since>
    [ConstOperation]
    public Brep CreateExtrusion(Curve pathCurve, bool cap)
    {
      IntPtr ptr_const_brep = m_brep.ConstPointer();
      IntPtr const_ptr_curve = pathCurve.ConstPointer();
      IntPtr ptr_brep = UnsafeNativeMethods.ON_BrepFace_BrepExtrudeFace(ptr_const_brep, FaceIndex, const_ptr_curve, cap);
      if (IntPtr.Zero == ptr_brep)
        return null;
      GC.KeepAlive(pathCurve);
      GC.KeepAlive(m_brep);
      // CreateGeometryHelper will create the "actual" surface type (Nurbs, Sum, Rev,...)
      return CreateGeometryHelper(ptr_brep, null) as Brep;
    }

    /// <summary>
    /// Extrudes this face to a point. Each trim of the face that has an edge becomes
    /// a side face that tapers to the apex point.
    /// </summary>
    /// <param name="apexPoint">The point the side faces taper to.</param>
    /// <returns>A new Brep with the owning Brep's faces and the new faces on success, or null on failure.</returns>
    /// <remarks>
    /// The new faces are oriented to match this face, so a closed result can have normals
    /// that point inward. Check <see cref="Brep.SolidOrientation"/> and call <see cref="Brep.Flip"/> if needed.
    /// The caller is responsible for making sure the result does not self-intersect.
    /// </remarks>
    /// <since>9.0</since>
    [ConstOperation]
    public Brep CreateExtrusionToPoint(Point3d apexPoint)
    {
      IntPtr ptr_const_brep = m_brep.ConstPointer();
      IntPtr ptr_brep = UnsafeNativeMethods.ON_BrepFace_BrepConeFace(ptr_const_brep, FaceIndex, apexPoint);
      GC.KeepAlive(m_brep);
      if (IntPtr.Zero == ptr_brep)
        return null;
      return CreateGeometryHelper(ptr_brep, null) as Brep;
    }

    /// <summary>
    /// Defines bitwise mask flags indicating what side of a surface to not shrink.
    /// </summary>
    /// <since>6.0</since>
    [Flags]
    public enum ShrinkDisableSide
    {
      /// <summary>
      /// Shrink on all four sides.
      /// </summary>
      ShrinkAllSides = 0x0000,
      /// <summary>
      /// Do not shrink on the west side of domain.
      /// </summary>
      DoNotShrinkWestSide = 0x0001,
      /// <summary>
      /// Do not shrink on the south side of domain.
      /// </summary>
      DoNotShrinkSouthSide = 0x0002,
      /// <summary>
      /// Do not shrink on the east side of domain.
      /// </summary>
      DoNotShrinkEastSide = 0x0004,
      /// <summary>
      /// Do not shrink on the north side of domain.
      /// </summary>
      DoNotShrinkNorthSide = 0x0008
    }

    /// <summary>
    /// Shrinks the underlying untrimmed surface of this Brep face close to trimming boundaries.
    /// Shrinking a surface is like extending smoothly, only backwards. knot of full multiplicity
    /// are added where you want the surface to be cut off. Then the remaining control points are
    /// thrown away.  
    /// </summary>
    /// <param name="disableSide">The side(s) of the surface to not shrink.</param>
    /// <returns>true on success, false on failure.</returns>
    /// <since>6.0</since>
    public bool ShrinkFace(ShrinkDisableSide disableSide)
    {
      // https://mcneel.myjetbrains.com/youtrack/issue/RH-39877
      // This function should be named ShrinkSurface. But there is already a BrepFaceList::ShrinkFaces() method. 
      // So I am just perpetuating the incorrect term for the sake of consistency.
      IntPtr ptr_brep = m_brep.NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_Brep_ShrinkFace(ptr_brep, FaceIndex, (int)disableSide);
      GC.KeepAlive(m_brep);
      return rc;
    }

#if RHINO_SDK
    /// <summary>
    /// The RefitTrim command replaces a trimmed surface edge with an untrimmed edge.
    /// </summary>
    /// <param name="edge">The edge to fit.</param>
    /// <param name="knots">The custom knot vector to use, or an empty vector to use the existing knots of the surface.</param>
    /// <param name="tolerance">The 3d tolerance for projection, splitting, and fitting.</param>
    /// <param name="bSections">If true, the surface is divided into separate surface patches at all knots.</param>
    /// <param name="fitQuality">A measure of the 3d fit to the trim curve.</param>
    /// <returns>The trimmed surfaces.</returns>
    /// <since>7.0</since>
    public Surface[] RefitTrim(BrepEdge edge, IEnumerable<double> knots, double tolerance, bool bSections, ref double fitQuality)
    {
      using (var simpleKnots = new SimpleArrayDouble(knots))
      using (var output = new SimpleArraySurfacePointer())
      {
        IntPtr ptr_output = output.NonConstPointer();
        Surface[] fitSurfaces;
        int nSurfaces = UnsafeNativeMethods.RHC_RhFitTrimSurface(this.ConstPointer(), edge.ConstPointer(), simpleKnots.ConstPointer(), tolerance, bSections, ptr_output, ref fitQuality);
        if (nSurfaces > 0) fitSurfaces = output.ToNonConstArray();
        else fitSurfaces = new Surface[0];
        GC.KeepAlive(edge);
        GC.KeepAlive(this);
        return fitSurfaces;
      }
    }

    /// <summary>
    /// Refits this face so that a trimmed edge becomes an untrimmed side, and re-applies the face's
    /// other trims to the refit surface. Unlike
    /// <see cref="RefitTrim(BrepEdge, IEnumerable{double}, double, bool, ref double)"/>, this works on
    /// faces trimmed on more than one side.
    /// </summary>
    /// <param name="edge">
    /// An edge of this face's outer loop, from the same Brep. Its trim must run across the face in U
    /// or V without turning back. The face may have only one loop.
    /// </param>
    /// <param name="knots">
    /// Knots to add in the direction the edge runs across the face, as normalized parameters from 0
    /// to 1. Empty or null keeps the surface's knots.
    /// </param>
    /// <param name="degree">The minimum degree of the refit surface in that direction; 0 keeps the surface's degree.</param>
    /// <param name="bezierSections">If true, the result has one face per span of the refit surface in that direction.</param>
    /// <param name="tolerance">The 3d tolerance for projection, splitting, and fitting.</param>
    /// <param name="maxDeviation">
    /// The largest deviation of the result from this face: from the new side to edge, or from a
    /// re-applied edge to the trimmed edge it replaces. <see cref="Line.Unset"/> when it could not be measured.
    /// </param>
    /// <param name="failure">Why no Brep was returned; <see cref="RefitTrimFailure.None"/> on success.</param>
    /// <returns>A Brep with one face, or one face per section; or null on failure.</returns>
    public Brep RefitTrim(BrepEdge edge, IEnumerable<double> knots, int degree, bool bezierSections, double tolerance,
      out Line maxDeviation, out RefitTrimFailure failure)
    {
      if (null == edge)
        throw new ArgumentNullException(nameof(edge));
      maxDeviation = Line.Unset;
      Line deviation = Line.Unset;
      int why = 0;
      IntPtr ptr_brep;
      using (var simpleKnots = new SimpleArrayDouble(knots ?? new double[0]))
      {
        ptr_brep = UnsafeNativeMethods.RHC_RhinoRefitTrimEdge(ConstPointer(), edge.ConstPointer(), simpleKnots.ConstPointer(),
          degree, bezierSections, tolerance, ref deviation, ref why);
      }
      GC.KeepAlive(edge);
      GC.KeepAlive(this);
      failure = (RefitTrimFailure)why;
      if (IntPtr.Zero == ptr_brep)
        return null;
      if (deviation.From.IsValid && deviation.To.IsValid)
        maxDeviation = deviation;
      return new Brep(ptr_brep, null);
    }

    /// <summary>
    /// Shrinks the underlying untrimmed surface of this Brep face right to the trimming boundaries.
    /// Note, shrinking the trimmed surface can sometimes cause problems later since having
    /// the edges so close to the trimming boundaries can cause commands that use the surface
    /// edges as input to fail.
    /// </summary>
    /// <returns>true on success, false on failure.</returns>
    /// <since>6.16</since>
    public bool ShrinkSurfaceToEdge()
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      bool rc = UnsafeNativeMethods.RHC_RhinoBrepShrinkSurfaceToEdge(ptr_brep, FaceIndex);
      GC.KeepAlive(m_brep);
      return rc;
    }
#endif

    /// <summary>
    /// Sets the surface domain of this face.
    /// </summary>
    /// <param name="direction">Direction of face to set (0 = U, 1 = V).</param>
    /// <param name="domain">Domain to apply.</param>
    /// <returns>true on success, false on failure.</returns>
    /// <since>5.0</since>
    public override bool SetDomain(int direction, Interval domain)
    {
      bool rc = false;
      IntPtr ptr_brep = m_brep.NonConstPointer();
      IntPtr ptr_brep_face = UnsafeNativeMethods.ON_Brep_BrepFacePointer(ptr_brep, FaceIndex);
      if (IntPtr.Zero != ptr_brep_face)
      {
        rc = UnsafeNativeMethods.ON_Surface_SetDomain(ptr_brep_face, direction, domain);
      }
      GC.KeepAlive(m_brep);
      return rc;
    }

    /// <summary>
    /// Duplicate a face from the brep to create new single face brep.
    /// </summary>
    /// <param name="duplicateMeshes">If true, shading meshes will be copied as well.</param>
    /// <returns>A new single-face brep synonymous with the current Face.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public Brep DuplicateFace(bool duplicateMeshes)
    {
      IntPtr ptr_const_brep = m_brep.ConstPointer();
      IntPtr ptr_new_brep = UnsafeNativeMethods.ON_Brep_DuplicateFace(ptr_const_brep, FaceIndex, duplicateMeshes);
      GC.KeepAlive(m_brep);
      return IntPtr.Zero == ptr_new_brep ? null : new Brep(ptr_new_brep, null);
    }
    /// <summary>
    /// Gets a copy to the untrimmed surface that this face is based on.
    /// </summary>
    /// <returns>A copy of this face's underlying surface.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public Surface DuplicateSurface()
    {
      IntPtr ptr_const_brep = m_brep.ConstPointer();
      IntPtr ptr_surface = UnsafeNativeMethods.ON_Brep_DuplicateFaceSurface(ptr_const_brep, FaceIndex);
      GC.KeepAlive(m_brep);
      return CreateGeometryHelper(ptr_surface, null) as Surface;
    }

    /// <summary>
    /// Gets the untrimmed surface that is the base of this face.
    /// </summary>
    /// <returns>A surface, or null on error.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public Surface UnderlyingSurface()
    {
      IntPtr ptr_const_brep = m_brep.ConstPointer();
      IntPtr ptr_surface = UnsafeNativeMethods.ON_BrepFace_SurfaceOf(ptr_const_brep, FaceIndex);
      GC.KeepAlive(m_brep);
      return CreateGeometryHelper(ptr_surface, new SurfaceOfHolder(this)) as Surface;
    }

#if RHINO_SDK
    /// <summary>
    /// Split this face using 3D trimming curves.
    /// </summary>
    /// <param name="curves">Curves to split with.</param>
    /// <param name="tolerance">Tolerance for splitting, when in doubt use the Document Absolute Tolerance.</param>
    /// <returns>
    /// A copy of the entire parent brep, with this face split into fragments, or null on failure.
    /// </returns>
    /// <remarks>
    /// The returned brep contains all of the faces of the parent brep, not just the split fragments.
    /// The split fragments share new edges and remain joined to the rest of the brep.
    /// One of the fragments keeps this face's index. Any additional fragments are appended to the end of the face list.
    /// The indices of the other faces are unchanged; edge and trim indices may change.
    /// The returned brep has already been compacted.
    /// </remarks>
    /// <example>
    /// <code source='examples\vbnet\ex_tightboundingbox.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_tightboundingbox.cs' lang='cs'/>
    /// <code source='examples\py\ex_tightboundingbox.py' lang='py'/>
    /// </example>
    /// <since>5.0</since>
    [ConstOperation]
    public Brep Split(IEnumerable<Curve> curves, double tolerance)
    {
      if (null == curves) { return DuplicateFace(false); }

      using (var curve_array = new SimpleArrayCurvePointer(curves))
      {
        IntPtr ptr_curve_array = curve_array.ConstPointer();
        IntPtr ptr_const_brep = m_brep.ConstPointer();
        IntPtr rc = UnsafeNativeMethods.ON_Brep_SplitFace(ptr_const_brep, FaceIndex, ptr_curve_array, tolerance);
        GC.KeepAlive(curves);
        GC.KeepAlive(m_brep);
        return IntPtr.Zero == rc ? null : new Brep(rc, null);
      }
    }

    /// <summary>
    /// Tests if a parameter space point is in the active region of a face.
    /// </summary>
    /// <param name="u">Parameter space point U value.</param>
    /// <param name="v">Parameter space point V value.</param>
    /// <returns>A value describing the relationship between the point and the face.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public PointFaceRelation IsPointOnFace(double u, double v)
    {
      IntPtr ptr_const_brep = m_brep.ConstPointer();
      int rc = UnsafeNativeMethods.TL_Brep_PointIsOnFace(ptr_const_brep, FaceIndex, u, v, 0.0);
      GC.KeepAlive(m_brep);
      if (1 == rc)
        return PointFaceRelation.Interior;
      return 2 == rc ? PointFaceRelation.Boundary : PointFaceRelation.Exterior;
    }

    /// <summary>
    /// Tests if a parameter space point is in the active region of a face.
    /// </summary>
    /// <param name="u">Parameter space point U value.</param>
    /// <param name="v">Parameter space point V value.</param>
    /// <param name="tolerance">3D tolerance used when checking to see if the point is on a face or inside of a loop.</param>
    /// <returns>A value describing the relationship between the point and the face.</returns>
    /// <since>7.0</since>
    [ConstOperation]
    public PointFaceRelation IsPointOnFace(double u, double v, double tolerance)
    {
      IntPtr ptr_const_brep = m_brep.ConstPointer();
      int rc = UnsafeNativeMethods.TL_Brep_PointIsOnFace(ptr_const_brep, FaceIndex, u, v, tolerance);
      GC.KeepAlive(m_brep);
      if (1 == rc)
        return PointFaceRelation.Interior;
      return 2 == rc ? PointFaceRelation.Boundary : PointFaceRelation.Exterior;
    }

#if RHINO_SDK
    /// <summary>
    /// Tries to get a 3-D point that is comfortably in the interior of this face,
    /// which is useful for face labeling and for face classification.
    /// </summary>
    /// <param name="point">The interior point if successful.</param>
    /// <returns>true if successful, false otherwise.</returns>
    /// <remarks>
    /// The returned point is not necessarily the point on the face that is
    /// furthest away from the face's boundary. It is just a point that is
    /// relatively far away from all of the face's trimming curves.
    /// </remarks>
    /// <since>9.0</since>
    [ConstOperation]
    public bool TryGetInteriorPoint(out Point3d point)
    {
      point = Point3d.Unset;
      IntPtr ptr_const_brep = m_brep.ConstPointer();
      bool rc = UnsafeNativeMethods.TL_Brep_FaceInteriorPoint(ptr_const_brep, FaceIndex, RhinoMath.SqrtEpsilon, ref point);
      GC.KeepAlive(m_brep);
      if (!rc)
        point = Point3d.Unset;
      return rc;
    }
#endif

    /// <summary>
    /// Gets intervals where the iso curve exists on a BrepFace (trimmed surface)
    /// </summary>
    /// <param name="direction">Direction of isocurve.
    /// <para>0 = Isocurve connects all points with a constant U value.</para>
    /// <para>1 = Isocurve connects all points with a constant V value.</para>
    /// </param>
    /// <param name="constantParameter">Surface parameter that remains identical along the isocurves.</param>
    /// <returns>
    /// If direction = 0, the parameter space iso interval connects the 2d points
    /// (intervals[i][0],iso_constant) and (intervals[i][1],iso_constant).
    /// If direction = 1, the parameter space iso interval connects the 2d points
    /// (iso_constant,intervals[i][0]) and (iso_constant,intervals[i][1]).
    /// </returns>
    /// <since>5.0</since>
    [ConstOperation]
    public Interval[] TrimAwareIsoIntervals(int direction, double constantParameter)
    {
      using (var rc = new SimpleArrayInterval())
      {
        IntPtr ptr_const_brep = m_brep.ConstPointer();
        IntPtr ptr_intervals = rc.NonConstPointer();
        UnsafeNativeMethods.RHC_RhinoGetBrepFaceIsoIntervals(ptr_const_brep, FaceIndex, direction, constantParameter, ptr_intervals);
        GC.KeepAlive(m_brep);
        return rc.ToArray();
      }
    }

    /// <summary>
    /// Similar to IsoCurve function, except this function pays attention to trims on faces 
    /// and may return multiple curves.
    /// </summary>
    /// <param name="direction">Direction of isocurve.
    /// <para>0 = Isocurve connects all points with a constant V value (the curve runs in the U direction).</para>
    /// <para>1 = Isocurve connects all points with a constant U value (the curve runs in the V direction).</para>
    /// </param>
    /// <param name="constantParameter">Surface parameter that remains identical along the isocurves.</param>
    /// <returns>Isoparametric curves connecting all points with the constantParameter value.</returns>
    /// <remarks>
    /// The direction convention is the same as <see cref="Surface.IsoCurve(int, double)"/>.
    /// </remarks>
    /// <since>5.0</since>
    [ConstOperation]
    public Curve[] TrimAwareIsoCurve(int direction, double constantParameter)
    {
      IntPtr ptr_const_brep = m_brep.ConstPointer();
      using (var curves = new SimpleArrayCurvePointer())
      {
        IntPtr ptr_curves = curves.NonConstPointer();
        int count = UnsafeNativeMethods.RHC_RhinoGetBrepFaceIsoCurves(ptr_const_brep, FaceIndex, direction, constantParameter, ptr_curves);
        Curve[] rc = new Curve[0];
        if (count > 0)
          rc = curves.ToNonConstArray();
        GC.KeepAlive(m_brep);
        return rc;
      }
    }
#endif

    /// <summary>
    /// Obtains a reference to a specified type of mesh for this brep face.
    /// </summary>
    /// <param name="meshType">The mesh type.</param>
    /// <returns>A mesh.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public Mesh GetMesh(MeshType meshType)
    {
      IntPtr ptr_const_brep = m_brep.ConstPointer();
      IntPtr const_ptr_mesh = UnsafeNativeMethods.ON_BrepFace_Mesh(ptr_const_brep, FaceIndex, (int)meshType);
      GC.KeepAlive(m_brep);
      return CreateGeometryHelper(const_ptr_mesh, new MeshHolder(this, meshType)) as Mesh;
    }

    /// <summary>
    /// Sets a reference to a specified type of mesh for this brep face.
    /// </summary>
    /// <param name="meshType">The mesh type.</param>
    /// <param name="mesh">The new mesh.</param>
    /// <returns>true if the operation succeeded; otherwise false.</returns>
    /// <since>5.0</since>
    public bool SetMesh(MeshType meshType, Mesh mesh)
    {
      IntPtr ptr_this = NonConstPointer();

      //make sure the mesh isn't parented to any other object
      mesh.EnsurePrivateCopy();
      IntPtr ptr_mesh = mesh.NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_BrepFace_SetMesh(ptr_this, ptr_mesh, (int)meshType);
      MeshHolder mh = new MeshHolder(this, meshType);
      mesh.SetParent(mh);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// Gets the indices of all the BrepEdges that delineate this Face.
    /// </summary>
    /// <since>5.0</since>
    [ConstOperation]
    public int[] AdjacentEdges()
    {
      IntPtr ptr_const_brep = m_brep.ConstPointer();
      using (var ei = new SimpleArrayInt())
      {
        int rc = UnsafeNativeMethods.ON_Brep_FaceEdgeIndices(ptr_const_brep, FaceIndex, ei.m_ptr);
        GC.KeepAlive(m_brep);
        return rc == 0 ? new int[0] : ei.ToArray();
      }
    }
    /// <summary>
    /// Gets the indices of all the BrepFaces that surround (are adjacent to) this face.
    /// </summary>
    /// <since>5.0</since>
    [ConstOperation]
    public int[] AdjacentFaces()
    {
      IntPtr ptr_const_brep = m_brep.ConstPointer();
      using (var fi = new SimpleArrayInt())
      {
        int rc = UnsafeNativeMethods.ON_Brep_FaceFaceIndices(ptr_const_brep, FaceIndex, fi.m_ptr);
        GC.KeepAlive(m_brep);
        return rc == 0 ? new int[0] : fi.ToArray();
      }
    }

#if RHINO_SDK
    /// <summary>
    /// Expert user tool that replaces the 3d surface geometry use by the face.
    /// </summary>
    /// <param name="surfaceIndex">brep surface index of new surface.</param>
    /// <returns>true if successful.</returns>
    /// <remarks>
    /// If the face had a surface and new surface has a different shape, then
    /// you probably want to call something like RebuildEdges() to move
    /// the 3d edge curves so they will lie on the new surface. This doesn't
    /// delete the old surface; call Brep.CullUnusedSurfaces() or Brep.Compact()
    /// to remove unused surfaces.
    /// </remarks>
    /// <since>5.0</since>
    public bool ChangeSurface(int surfaceIndex)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_BrepFace_ChangeSurface(ptr_brep, FaceIndex, surfaceIndex);
      GC.KeepAlive(m_brep);
      return rc;
    }

    /// <summary>
    /// Rebuild the edges used by a face so they lie on the surface.
    /// </summary>
    /// <param name="tolerance">tolerance for fitting 3d edge curves.</param>
    /// <param name="rebuildSharedEdges">
    /// if false and edge is used by this face and a neighbor, then the edge
    /// will be skipped.
    /// </param>
    /// <param name="rebuildVertices">
    /// if true, vertex locations are updated to lie on the surface.
    /// </param>
    /// <returns>true on success.</returns>
    /// <since>5.0</since>
    public bool RebuildEdges(double tolerance, bool rebuildSharedEdges, bool rebuildVertices)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_Brep_RebuildEdges(ptr_brep, FaceIndex, tolerance, rebuildSharedEdges, rebuildVertices);
      GC.KeepAlive(m_brep);
      return rc;
    }

    /// <summary>
    /// Used by SubD functions that create breps to transmit the subd face SubDFace.PackId value 
    /// to the brep face or faces generated from the subd face.
    /// Unless you are an expert and doing something very carefully and very fancy, to not call this function.
    /// </summary>
    /// <param name="packId">The pack id.</param>
    /// <since>7.19</since>
    [CLSCompliant(false)]
    public void SetPackId(uint packId)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      UnsafeNativeMethods.ON_BrepFace_SetPackIdForExperts(ptr_brep, FaceIndex, packId);
      GC.KeepAlive(m_brep);
    }

    /// <summary>
    /// Sets BrepFace.PackId to 0.
    /// </summary>
    /// <since>7.19</since>
    public void ClearPackId()
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      UnsafeNativeMethods.ON_BrepFace_ClearPackId(ptr_brep, FaceIndex);
      GC.KeepAlive(m_brep);
    }

    /// <summary>
    /// 0 if the pack it is unset, or &gt;0 if the set pack id.
    /// </summary>
    /// <remarks>
    /// PackId values assigned to brep faces are inheritied from the PackId values
    /// assigned to subd faces when a subd is converted into a brep.
    /// These faces are "trivially trimmed" which means the boundary of the face
    /// is identical to the boundary of the underlying surface.
    /// There are two types of face packs in a subd, quad grid packs and singleton packs.
    /// A subd quad grid pack is a set of subd quads that form a rectangular grid.
    /// A subd singleton pack is a single face, quad or n-gon, that is not part of
    /// a quad grid pack.
    /// There are three types of face packs in a brep created from a subd,
    /// grid packs, star packs and singleton packs.
    /// A brep "grid pack" comes from a rectangular grid of subd quads. A grid pack of brep faces can
    /// be converted into a single larger trivially trimmed brep face.
    /// A brep "star pack" of brep faces comes from a singel subd n-gon (n = 3, 5 or more). The star pack
    /// will have n faces with a star center vertex and shared edges radiating from the star center.
    /// A brep "singleton" pack comes from a single subd quad that could not be grouped into a larger
    /// subd quad grid pack.
    /// </remarks>
    /// <since>7.19</since>
    [CLSCompliant(false)]
    public uint PackId
    {
      get
      {
        IntPtr ptr_const_this = m_brep.ConstPointer();
        uint rc = UnsafeNativeMethods.ON_BrepFace_PackId(ptr_const_this, FaceIndex);
        GC.KeepAlive(m_brep);
        return rc;
      }
    }

    /// <summary>
    /// If this face is part of a brep created by SubD.ProxyBrep(), then
    /// the subd component id of the corresponding SubD face is returned.
    /// Otherwise 0 is returned.
    /// </summary>
    /// <since>7.19</since>
    [CLSCompliant(false)]
    public uint ProxyBrepSubDFaceId
    {
      get
      {
        IntPtr ptr_const_this = m_brep.ConstPointer();
        uint rc = UnsafeNativeMethods.ON_BrepFace_ProxyBrepSubDFaceId(ptr_const_this, FaceIndex);
        GC.KeepAlive(m_brep);
        return rc;
      }
    }
#endif

    /// <summary>
    /// Gets or sets the persistent id of this Brep face. By default, the id is Guid.Zero.
    /// Note, Rhino does not set this id. Thus, the property is available for use 
    /// as a way of tracking Brep faces.
    /// </summary>
    /// <since>7.7</since>
    public Guid Id
    {
      get
      {
        IntPtr const_ptr_this = ConstPointer();
        Guid rc = UnsafeNativeMethods.ON_BrepFace_GetFaceId(const_ptr_this);
        GC.KeepAlive(this);
        return rc;
      }
      set
      {
        IntPtr ptr_this = NonConstPointer();
        UnsafeNativeMethods.ON_BrepFace_SetFaceId(ptr_this, value);
        GC.KeepAlive(this);
      }
    }

    /// <summary>
    /// If per-face color is "Empty", then this face does not have a custom color
    /// </summary>
    /// <since>7.0</since>
    public System.Drawing.Color PerFaceColor
    {
      get
      {
        IntPtr const_ptr_brep = m_brep.ConstPointer();
        int argb = 0;
        if (!UnsafeNativeMethods.ON_BrepFace_GetPerFaceColor(const_ptr_brep, FaceIndex, ref argb))
          return System.Drawing.Color.Empty;
        GC.KeepAlive(m_brep);
        return System.Drawing.Color.FromArgb(argb);
      }
      set
      {
        IntPtr ptr_brep = m_brep.NonConstPointer();
        int argb = value.ToArgb();
        UnsafeNativeMethods.ON_BrepFace_SetPerFaceColor(ptr_brep, FaceIndex, argb);
        GC.KeepAlive(m_brep);
      }
    }

    /// <summary>
    /// Clear this face's rendering material channel index.
    /// </summary>
    /// <since>6.26</since>
    public void ClearMaterialChannelIndex()
    {
      IntPtr ptr_this = NonConstPointer();
      UnsafeNativeMethods.ON_BrepFace_ClearMaterialChannelIndex(ptr_this);
      GC.KeepAlive(this);
    }

#if RHINO_SDK
    /// <summary>
    /// Creates a surface between two surfaces, with a fixed rail curve on the first surface.
    /// </summary>
    /// <param name="curveOnFace">A curve on this face</param>
    /// <param name="secondFace">The second face</param>
    /// <param name="u1">A parameter in the u direction of the second face at the side you want to keep after filleting.</param>
    /// <param name="v1">A parameter in the v direction of the second face at the side you want to keep after filleting.</param>
    /// <param name="railDegree">Desired fillet degree (3 or 5) in the u-direction, along the rails</param>
    /// <param name="arcDegree">esired fillet degree (2, 3, 4, or 5) in the v-direction, along the fillet arcs.If 2, then the surface is rational in v</param>
    /// <param name="arcSliders">Array of 2 sliders to shape the fillet in the arc direction, used for arcDegree = 3, 4, or 5; input { 0.0, 0.0 } to ignore
    /// [0] (-1 to 1) slides tangent arms from base (-1) to theoretical(1)
    /// [1] (-1 to 1) slides inner CV(s) from base (-1) to theoretical(1)</param>
    /// <param name="numBezierSrfs">If >0, this indicates the number of equally-spaced fillet surfaces to be output in the rail direction, each surface Bézier in u.</param>
    /// <param name="extend">If true, then when one input surface is longer than the other, the fillet surface is extended to the input surface edges.</param>
    /// <param name="split_type">The split type</param>
    /// <param name="tolerance">The tolerance. In in doubt, the document's absolute tolerance.</param>
    /// <param name="out_fillets">The results of the fillet calculation.</param>
    /// <param name="out_breps0">The trim or split results of the Brep owned by faceWithCurve.</param>
    /// <param name="out_breps1">The trim or split results of the Brep owned by pFace1.</param>
    /// <param name="fitResults">array of doubles indicating fitting results:
    /// [0] max 3d point deviation along surface 0
    /// [1] max 3d point deviation along surface 1
    /// [2] max angle deviation along surface 0 (in degrees)
    /// [3] max angle deviation along surface 1 (in degrees)
    /// [4] max angle deviation between Bézier surfaces(in degrees)
    /// [5] max curvature difference between Bézier surfaces</param>
    /// <returns> true if successful, false otherwise.</returns>
    /// <remarks>The trim or split input Breps are in OutBreps0, and OutBreps1. If the input faces are
    /// from the same Brep, nothing will be added to OutBreps1.If you specified a split type
    /// of RhinoFilletSurfaceSplitType::Nothing, then nothing will be added to either OutBreps0
    /// or OutBreps1.</remarks>
    /// <since>8.0</since>
    [ConstOperation]
    public bool FilletSurfaceToRail(Curve curveOnFace, BrepFace secondFace,
      double u1, double v1,
      int railDegree,
      int arcDegree,
      IEnumerable<double> arcSliders,
      int numBezierSrfs,
      bool extend,
      FilletSurfaceSplitType split_type,
      double tolerance,
      List<Brep> out_fillets,
      List<Brep> out_breps0,
      List<Brep> out_breps1,
      out double[] fitResults
    )
    {
      if (curveOnFace != null)
        return curveOnFace.FilletSurfaceToRail(this, secondFace, u1, v1, railDegree, arcDegree, arcSliders, numBezierSrfs,
          extend, split_type, tolerance, out_fillets, out_breps0, out_breps1, out fitResults);
      else
      {
        fitResults = new double[0];
      }

      return false;

    }
    /// <summary>
    /// Creates a constant-radius fillet surface between a surface and the curve.
    /// </summary>
    /// <param name="curve">the curve to which this face is being filleted.</param>
    /// <param name="t">A parameter on the curve, indicating region of fillet.</param>
    /// <param name="u">A parameter in the u direction of the face indicating which side of the curve to fillet.</param>
    /// <param name="v">A parameter in the v direction of the face indicating which side of the curve to fillet.</param>
    /// <param name="radius">The radius of the constant-radius fillet desired. NOTE: using arcSliders will change the shape of the arcs themselves</param>
    /// <param name="alignToCurve">Does the user want the fillet to align to the curve?
    /// 0 - No, ignore the curve's b-spline structure
    /// 1 - Yes, match the curves's degree, spans, CVs as much as possible
    /// 2 - Same as 1, but iterate to fit to tolerance
    /// Note that a value of 1 or 2 will cause nBezierSrfs to be ignored</param>
    /// <param name="railDegree">Desired fillet degree (3 or 5) in the u-direction, along the curve</param>
    /// <param name="arcDegree">Desired fillet degree (2, 3, 4, or 5) in the v-direction, along the fillet arcs.If 2, then the surface is rational in v</param>
    /// <param name="arcSliders">Array of 2 sliders to shape the fillet in the arc direction, used for arcDegree = 3, 4, or 5; input { 0.0, 0.0 } to ignore
    /// [0] (-1 to 1) slides tangent arms from base (-1) to theoretical(1)
    /// [1] (-1 to 1) slides inner CV(s) from base (-1) to theoretical(1)</param>
    /// <param name="numBezierSrfs">If >0, this indicates the number of equally-spaced fillet surfaces to be output in the rail direction, each surface Bézier in u.</param>
    /// <param name="tolerance">The tolerance. In in doubt, the document's absolute tolerance.</param>
    /// <param name="out_fillets">he results of the fillet calculation.</param>
    /// <param name="fitResults">array of doubles indicating fitting results:
    /// [0] max 3d point deviation along curve
    /// [1] max 3d point deviation along face
    /// [2] max angle deviation along face(in degrees)
    /// [3] max angle deviation between Bézier surfaces(in degrees)
    /// [4] max curvature difference between Bézier surfaces</param>
    /// <returns>true if successful, false otherwise.</returns>
    /// <since>8.0</since>
    public bool FilletSurfaceToCurve(
      Curve curve,
      double t,
      double u, double v,
      double radius,
      int alignToCurve,
      int railDegree,
      int arcDegree,
      IEnumerable<double> arcSliders,
      int numBezierSrfs,
      double tolerance,
      List<Brep> out_fillets,
      out double[] fitResults
    )
    {
      if (curve != null)
      {
        return curve.FilletSurfaceToCurve(this, t, u, v, radius, alignToCurve, railDegree, arcDegree, arcSliders,
          numBezierSrfs, tolerance, out_fillets, out fitResults);
      }
      else
      {
        fitResults = new double[0];
      }
      return false;
    }
#endif
    #endregion
  }


#if RHINO_SDK
  /// <summary>
  /// Represents a brep topological region that has sides.
  /// </summary>
  public class BrepRegion : Runtime.CommonObject
  {
    internal BrepRegion(Brep brep, int index)
    {
      Brep = brep;
      Index = index;
    }

    /// <summary>Gets a reference to the Brep this region belongs to.</summary>
    /// <since>5.0</since>
    public Brep Brep { get; }

    /// <summary>Gets the index of region in the RegionTopology array.</summary>
    /// <since>5.0</since>
    public int Index { get; }

    /// <summary>
    /// Gets a value indicating whether this region is finite.
    /// </summary>
    /// <since>5.0</since>
    public bool IsFinite
    {
      get
      {
        IntPtr const_ptr_brep = Brep.ConstPointer();
        bool rc = UnsafeNativeMethods.ON_BrepRegion_IsFinite(const_ptr_brep, Index);
        GC.KeepAlive(this);
        return rc;
      }
    }

    /// <summary>Gets the region bounding box.</summary>
    /// <since>5.0</since>
    public BoundingBox BoundingBox
    {
      get
      {
        IntPtr ptr_const_brep = Brep.ConstPointer();
        var rc = new BoundingBox();
        UnsafeNativeMethods.ON_BrepRegion_BoundingBox(ptr_const_brep, Index, ref rc);
        GC.KeepAlive(this);
        return rc;
      }
    }

    /// <summary>
    /// Gets the boundary of a region as a brep object. If the region is finite,
    /// the boundary will be a closed  manifold brep. The boundary may have more than one
    /// connected component.
    /// </summary>
    /// <returns>A brep or null on error.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public Brep BoundaryBrep()
    {
      IntPtr ptr_const_brep = Brep.ConstPointer();
      IntPtr ptr_brep = UnsafeNativeMethods.ON_BrepRegion_RegionBoundaryBrep(ptr_const_brep, Index);
      GC.KeepAlive(this);
      return GeometryBase.CreateGeometryHelper(ptr_brep, null) as Brep;
    }

    /// <summary>
    /// Gets an array of <see cref="BrepRegionFaceSide"/> entities delimiting this region.
    /// </summary>
    /// <returns>An array of region face sides. This array might be empty on failure.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public BrepRegionFaceSide[] GetFaceSides()
    {
      IntPtr ptr_const_brep = Brep.ConstPointer();
      int count = UnsafeNativeMethods.ON_BrepRegion_FaceSideCount(ptr_const_brep, Index);
      var rc = new BrepRegionFaceSide[count];
      for (int i = 0; i < count; i++)
        rc[i] = new BrepRegionFaceSide(this, i);
      return rc;
    }

    internal override IntPtr NonConstPointer()
    {
      NonConstOperation();
      IntPtr ptr_brep = Brep.NonConstPointer();
      return UnsafeNativeMethods.ON_Brep_BrepRegion(ptr_brep, Index);
    }

    /// <summary> </summary>
    protected override void NonConstOperation()
    {
      // force the parent brep to be non-const
      Brep.NonConstPointer();
    }

    internal override IntPtr _InternalGetConstPointer()
    {
      IntPtr const_ptr_brep = Brep.ConstPointer();
      return UnsafeNativeMethods.ON_Brep_BrepRegion(const_ptr_brep, Index);
    }

    internal override IntPtr _InternalDuplicate(out bool applymempressure)
    {
      throw new NotImplementedException("This should never be called since we are directly overriding NonConstOperation.");
    }
  }

  /// <summary>
  /// Represents a side of a <see cref="BrepRegion"/> entity.
  /// </summary>
  public class BrepRegionFaceSide : Runtime.CommonObject
  {
    readonly BrepRegion m_parent;
    readonly int m_index;

    internal BrepRegionFaceSide(BrepRegion parent, int index)
    {
      m_parent = parent;
      m_index = index;
    }

    /// <summary>
    /// The brep this side belongs to.
    /// </summary>
    /// <since>5.0</since>
    public Brep Brep => m_parent.Brep;

    /// <summary>
    /// The region this side belongs to.
    /// </summary>
    /// <since>5.0</since>
    public BrepRegion Region => m_parent;

    /// <summary>
    /// Gets true if BrepFace's surface normal points into region; false otherwise.
    /// </summary>
    /// <since>5.0</since>
    public bool SurfaceNormalPointsIntoRegion
    {
      get
      {
        IntPtr ptr_const_brep = m_parent.Brep.ConstPointer();
        int region_index = m_parent.Index;
        bool rc = UnsafeNativeMethods.ON_BrepFaceSide_SurfaceNormalDirection(ptr_const_brep, region_index, m_index) == 1;
        GC.KeepAlive(m_parent);
        return rc;
      }
    }

    /// <summary>Gets the face this side belongs to.</summary>
    /// <since>5.0</since>
    public BrepFace Face
    {
      get
      {
        IntPtr ptr_const_brep = m_parent.Brep.ConstPointer();
        int region_index = m_parent.Index;
        int face_index = UnsafeNativeMethods.ON_BrepFaceSide_Face(ptr_const_brep, region_index, m_index);
        if (face_index < 0)
          return null;
        GC.KeepAlive(m_parent);
        return new BrepFace(face_index, Brep);
      }
    }

    internal override IntPtr NonConstPointer()
    {
      NonConstOperation();
      IntPtr ptr_region = m_parent.NonConstPointer();
      return UnsafeNativeMethods.ON_BrepRegion_FaceSide(ptr_region, m_index);
    }

    /// <summary> </summary>
    protected override void NonConstOperation()
    {
      // force the parent region to be non-const
      m_parent.NonConstPointer();
    }

    internal override IntPtr _InternalGetConstPointer()
    {
      IntPtr const_ptr_region = m_parent.ConstPointer();
      return UnsafeNativeMethods.ON_BrepRegion_FaceSide(const_ptr_region, m_index);
    }

    internal override IntPtr _InternalDuplicate(out bool applymempressure)
    {
      throw new NotImplementedException("This should never be called since we are directly overriding NonConstOperation.");
    }
  }
#endif

  class MeshHolder
  {
    readonly BrepFace m_face;
    readonly Extrusion m_extrusion;
    readonly MeshType m_meshtype;
#if RHINO_SDK
#pragma warning disable 0618
    Render.RenderPrimitive m_primitive;
    Render.RenderPrimitiveList m_parent_list;
#pragma warning restore 0618
    readonly int m_index;
#endif

    public MeshHolder(BrepFace face, MeshType meshType)
    {
      m_face = face;
      m_meshtype = meshType;
    }
    public MeshHolder(Extrusion extrusion, MeshType meshType)
    {
      m_extrusion = extrusion;
      m_meshtype = meshType;
    }
#if RHINO_SDK
#pragma warning disable 0618
    public MeshHolder(Render.RenderPrimitiveList parentList, int index)
    {
      m_parent_list = parentList;
      m_index = index;
      m_parent_list?.IncrementDependencyCount();
    }

    public MeshHolder(Render.RenderPrimitive primitive)
    {
      m_primitive = primitive;
    }
#pragma warning restore 0618
#endif

    public void ReleaseMesh()
    {
#if RHINO_SDK
      if (m_parent_list != null)
      {
        m_parent_list.DecrementDependencyCount();
        m_parent_list = null;
      }
      m_primitive = null;
#endif
    }

    public IntPtr MeshPointer()
    {
      if (m_face != null)
      {
        IntPtr ptr_const_brep = m_face.m_brep.ConstPointer();
        return UnsafeNativeMethods.ON_BrepFace_Mesh(ptr_const_brep, m_face.FaceIndex, (int)m_meshtype);
      }
      if (m_extrusion != null)
      {
        IntPtr ptr_const_extrusion = m_extrusion.ConstPointer();
        return UnsafeNativeMethods.ON_Extrusion_GetMesh(ptr_const_extrusion, (int)m_meshtype);
      }
#if RHINO_SDK
      if (m_parent_list != null)
      {
        IntPtr const_ptr_parent = m_parent_list.ConstPointer();
        return UnsafeNativeMethods.Rdk_CustomMeshes_Mesh(const_ptr_parent, m_index);
      }
      if (m_primitive != null)
      {
        IntPtr const_ptr_primitive = m_primitive.ConstPointer();
        return UnsafeNativeMethods.Rdk_RenderMesh_Mesh(const_ptr_primitive);
      }
#endif
      return IntPtr.Zero;
    }
  }

  class SurfaceOfHolder
  {
    readonly BrepFace m_face;
    public SurfaceOfHolder(BrepFace face)
    {
      m_face = face;
    }
    public IntPtr SurfacePointer()
    {
      IntPtr ptr_brep = m_face.m_brep.ConstPointer();
      return UnsafeNativeMethods.ON_BrepFace_SurfaceOf(ptr_brep, m_face.FaceIndex);
    }
  }

  class SurfaceHolder
  {
    readonly Brep m_brep;
    readonly int m_index;
    public SurfaceHolder(Brep brep, int index)
    {
      m_brep = brep;
      m_index = index;
    }

    public IntPtr ConstSurfacePointer()
    {
      IntPtr ptr_const_brep = m_brep.ConstPointer();
      return UnsafeNativeMethods.ON_Brep_BrepSurfacePointer(ptr_const_brep, m_index);
    }
  }

  class CurveHolder
  {
    readonly Leader m_leader;
    readonly Brep m_brep;
    readonly RevSurface m_revsurface;
    readonly SumSurface m_sumsurface;
    readonly int m_index;
    readonly bool m_c2;
    public CurveHolder(Brep brep, int index, bool c2)
    {
      m_brep = brep;
      m_index = index;
      m_c2 = c2;
    }
    public CurveHolder(Leader leader)
    {
      m_leader = leader;
    }
    public CurveHolder(RevSurface revSurface)
    {
      m_revsurface = revSurface;
    }
    public CurveHolder(SumSurface sumSurface, int direction)
    {
      m_sumsurface = sumSurface;
      m_index = direction;
    }

    public IntPtr ConstCurvePointer()
    {
      if (m_brep != null)
      {
        IntPtr ptr_const_brep = m_brep.ConstPointer();
        return UnsafeNativeMethods.ON_Brep_BrepCurvePointer(ptr_const_brep, m_index, m_c2);
      }
      if (m_leader != null)
      {
        IntPtr const_ptr_leader = m_leader.ConstPointer();
        return UnsafeNativeMethods.ON_V6_Leader_Curve(const_ptr_leader, IntPtr.Zero); //Null Dimstyle
      }
      if (m_revsurface != null)
      {
        IntPtr const_ptr_revsrf = m_revsurface.ConstPointer();
        return UnsafeNativeMethods.ON_RevSurface_Curve(const_ptr_revsrf);
      }
      if (m_sumsurface != null)
      {
        IntPtr const_ptr_sumsrf = m_sumsurface.ConstPointer();
        return UnsafeNativeMethods.ON_SumSurface_Curve(const_ptr_sumsrf, m_index);
      }
      return IntPtr.Zero;
    }
    public IntPtr NonConstCurvePointer()
    {
      if (m_brep != null)
      {
        IntPtr ptr_brep = m_brep.NonConstPointer();
        return UnsafeNativeMethods.ON_Brep_BrepCurvePointer(ptr_brep, m_index, m_c2);
      }
      if (m_leader != null)
      {
        IntPtr ptr_leader = m_leader.NonConstPointer();
        return UnsafeNativeMethods.ON_V6_Leader_Curve(ptr_leader, IntPtr.Zero); //Null Dimstyle
      }
      if (m_revsurface != null)
      {
        IntPtr ptr_revsrf = m_revsurface.NonConstPointer();
        return UnsafeNativeMethods.ON_RevSurface_Curve(ptr_revsrf);
      }
      if (m_sumsurface != null)
      {
        IntPtr ptr_sumsrf = m_sumsurface.NonConstPointer();
        return UnsafeNativeMethods.ON_SumSurface_Curve(ptr_sumsrf, m_index);
      }
      return IntPtr.Zero;
    }
  }

  /// <summary>
  /// Boolean operations on Breps that report which inputs produced each result.
  /// </summary>
  /// <remarks>
  /// Overlapping cutters are unioned into one, so a difference credits both of them even when
  /// only one reached the input.
  ///
  /// An input consumed entirely is usually reported by its absence, because no result
  /// describes it. Absence is not proof of consumption: a non-manifold Brep when manifoldOnly
  /// is true, and every input of a failed operation, are also absent. Less often the kernel
  /// does return a result for it, carrying <see cref="BrepBooleanOutcome.Removed"/> and a null
  /// Brep, so a caller must handle both forms.
  ///
  /// The reported indices are positions in the sequence passed in, so these methods reject a
  /// null element with <see cref="ArgumentException"/> rather than skipping it and renumbering
  /// the elements after it. That is stricter than the <see cref="Brep"/> CreateBoolean
  /// methods, which drop nulls silently and report no indices.
  /// </remarks>

// The Brep Boolean helpers use RHINO_SDK-only types (BrepBooleanOutcome) and
// RHC_* exports, so they are excluded from the stand-alone opennurbs (Rhino3dm) build.
#if RHINO_SDK
  // Internal until B Cook, D Rutten, J Kennedy and S Baer can review the following issues:
  //
  // First, a flat int[] cannot express the results. Three things in the kernel prevent it:
  //
  // 1. Input-side merging: both sets are unioned before the Boolean operation runs, and
  //    individual members of a set lose their separate identity at that step.
  //    * An input lying entirely inside another is absorbed and contributes no geometry. Its
  //      slot would have to be -1, its own removed entry, or the index of the input that
  //      absorbed it.
  //    * Overlapping cutters are merged into one, so a difference credits both even when only
  //      one reached the input. A second source of the same problem.
  //
  // 2. Output-side splitting: a result that consists of several disconnected pieces is
  //    separated into one result per piece, and each piece receives a copy of the whole
  //    provenance list.
  //    * One input can belong to several results. A Brep holding two disjoint shells produces
  //      one result per shell, and a flat map has one slot for them.
  //    * A result can credit an input it never touched, because the provenance is copied
  //      before anything checks which piece the geometry reached. The answer is a superset
  //      presented as exact.
  //    * The BooleanUnion command splits its outputs again after the kernel finishes, so at
  //      command level one input maps to more objects still.
  //
  // 3. Absence: an input consumed entirely does not appear in the results, so it belongs to no
  //    index and the format cannot record why. A caller would see removed in all these cases:
  //    * Input-side absorption: one Brep absorbed by another when the set is unioned
  //    * Output-side absorption: a Brep consumed by another during the user's operation
  //    * Intersected nothing - met no member of the second set
  //    * Never entered the operation - filtered by bManifoldOnly, or skipped by
  //      TL_Brep::Promote
  //    * Its Boolean failed
  //
  // Second, TL has a defect: when a Brep holds two disjoint shells and only one of them
  // overlaps another Brep, a union silently drops the non-overlapping shell. See the test
  // command TestBooleanUnionDropsShell.
  //
  internal static class BrepBoolean
  {
    /// <summary>
    /// Computes the Boolean union of a set of Breps.
    /// </summary>
    /// <param name="breps">Breps to union.</param>
    /// <param name="tolerance">Tolerance to use for the union operation.</param>
    /// <param name="manifoldOnly">If true, non-manifold input Breps are ignored.</param>
    /// <param name="stopOnFirstError">
    /// If false, keep going after a failure and process as many of the inputs as possible.
    /// </param>
    /// <param name="tryLooserTolerance">
    /// If true, an operation that fails at <paramref name="tolerance"/> is attempted again at
    /// twice it, and <see cref="BrepBooleanResults.RaisedTolerance"/> reports whether that
    /// happened. Pass false to keep the result at the tolerance asked for.
    /// </param>
    /// <returns>The results of the operation, never null.</returns>
    /// <remarks>
    /// A union input lying entirely inside another input is absorbed by it and contributes
    /// no geometry. The Boolean kernel does not record which result absorbed it, so it
    /// produces no result of its own and is not credited to the result that swallowed it.
    ///
    /// An input whose shells are disjoint yields one result per shell, each naming that input
    /// and each reporting <see cref="BrepBooleanOutcome.Divided"/>. None of them is the whole
    /// input.
    /// </remarks>
    public static BrepBooleanResults Union(IEnumerable<Brep> breps, double tolerance, bool manifoldOnly, bool stopOnFirstError, bool tryLooserTolerance)
    {
      if (breps == null) { throw new ArgumentNullException(nameof(breps)); }

      using (var input = new SimpleArrayBrepPointer())
      {
        AddAll(input, breps, nameof(breps));

        IntPtr const_ptr_input = input.ConstPointer();
        IntPtr ptr_results = UnsafeNativeMethods.RHC_BrepBooleanResults_Union(const_ptr_input, tolerance, manifoldOnly, stopOnFirstError, tryLooserTolerance);
        GC.KeepAlive(breps);

        return BrepBooleanResults.FromNativePointer(ptr_results);
      }
    }

    /// <summary>
    /// Computes the Boolean union of a set of Breps.
    /// </summary>
    /// <param name="breps">Breps to union.</param>
    /// <param name="tolerance">Tolerance to use for the union operation.</param>
    /// <returns>The results of the operation, never null.</returns>
    /// <remarks>
    /// Matches what <see cref="Brep.CreateBooleanUnion(IEnumerable{Brep}, double)"/> does
    /// reporting which inputs produced each result on top of it.
    ///
    /// Unlike the <see cref="Intersection(Brep, IEnumerable{Brep}, double)"/> and
    /// <see cref="Difference(Brep, IEnumerable{Brep}, double)"/> short overloads, this one does
    /// not retry at twice <paramref name="tolerance"/>, because CreateBooleanUnion does not
    /// either. Use the longer overload to ask for the retry. The rule these short overloads
    /// follow is the behaviour of the matching Brep.CreateBoolean method, which is not the same
    /// flag in every case.
    /// </remarks>
    public static BrepBooleanResults Union(IEnumerable<Brep> breps, double tolerance)
    {
      return Union(breps, tolerance, true, true, false);
    }

    /// <summary>
    /// Computes the solid intersection of two sets of Breps.
    /// </summary>
    /// <param name="firstSet">First set of Breps.</param>
    /// <param name="secondSet">Second set of Breps.</param>
    /// <param name="tolerance">Tolerance to use for the intersection operation.</param>
    /// <param name="manifoldOnly">If true, non-manifold input Breps are ignored.</param>
    /// <param name="stopOnFirstError">
    /// If false, keep going after a failure and process as many of the inputs as possible.
    /// </param>
    /// <param name="tryLooserTolerance">
    /// If true, an operation that fails at <paramref name="tolerance"/> is attempted again at
    /// twice it, and <see cref="BrepBooleanResults.RaisedTolerance"/> reports whether that
    /// happened. Pass false to keep the result at the tolerance asked for.
    /// </param>
    /// <returns>The results of the operation, never null.</returns>
    /// <remarks>
    /// A result with an empty <see cref="BrepBooleanResult.SecondSetIndices"/> was not sliced:
    /// <paramref name="secondSet"/> enclosed it. That is usually the whole of an input from
    /// <paramref name="firstSet"/>, but it can also be one shell of a multi-shell input whose
    /// other shells the intersection removed. Both report
    /// <see cref="BrepBooleanOutcome.Unchanged"/>, because the first set is unioned before
    /// intersecting and the division is not visible afterwards, so compare the geometry against
    /// the input if you need to tell them apart.
    ///
    /// An input that meets nothing in the other set
    /// intersects to nothing, so it usually produces no result at all and is named by no
    /// entry in <see cref="BrepBooleanResults.Results"/>. That applies to both sets: a member of
    /// <paramref name="secondSet"/> that meets nothing is reported nowhere either.
    ///
    /// Intersecting is symmetric in geometry but these results are not.
    /// <see cref="BrepBooleanResult.Outcome"/> describes what happened to
    /// <paramref name="firstSet"/>. A Brep in <paramref name="secondSet"/> lying entirely
    /// inside <paramref name="firstSet"/> comes back whole, but reports
    /// <see cref="BrepBooleanOutcome.Modified"/> with an empty
    /// <see cref="BrepBooleanResult.FirstSetIndices"/>, where the same pair passed the
    /// other way round reports <see cref="BrepBooleanOutcome.Unchanged"/>. Read the index
    /// arrays rather than the outcome when that distinction matters.
    ///
    /// The solid orientation of the Breps makes a difference when calling this function.
    /// </remarks>
    public static BrepBooleanResults Intersection(IEnumerable<Brep> firstSet, IEnumerable<Brep> secondSet, double tolerance, bool manifoldOnly, bool stopOnFirstError, bool tryLooserTolerance)
    {
      return TwoSetHelper(firstSet, secondSet, tolerance, manifoldOnly, stopOnFirstError, tryLooserTolerance, true);
    }

    /// <summary>
    /// Computes the solid intersection of a Brep with a set of Breps.
    /// </summary>
    /// <param name="brep">The Brep to intersect.</param>
    /// <param name="others">The Breps to intersect it with.</param>
    /// <param name="tolerance">Tolerance to use for the intersection operation.</param>
    /// <returns>The results of the operation, never null.</returns>
    /// <remarks>
    /// Retries at twice <paramref name="tolerance"/> if the intersection fails, matching what
    /// <see cref="Brep.CreateBooleanIntersection(IEnumerable{Brep}, IEnumerable{Brep}, double)"/>
    /// does. Use the longer overload to decline that.
    /// </remarks>
    public static BrepBooleanResults Intersection(Brep brep, IEnumerable<Brep> others, double tolerance)
    {
      if (brep == null) { throw new ArgumentNullException(nameof(brep)); }

      return Intersection(new[] { brep }, others, tolerance, true, true, true);
    }

    /// <summary>
    /// Computes the solid difference of two sets of Breps.
    /// </summary>
    /// <param name="firstSet">First set of Breps (the set to subtract from).</param>
    /// <param name="secondSet">Second set of Breps (the set to subtract).</param>
    /// <param name="tolerance">Tolerance to use for the difference operation.</param>
    /// <param name="manifoldOnly">If true, non-manifold input Breps are ignored.</param>
    /// <param name="stopOnFirstError">
    /// If false, keep going after a failure and process as many of the inputs as possible.
    /// </param>
    /// <param name="tryLooserTolerance">
    /// If true, an operation that fails at <paramref name="tolerance"/> is attempted again at
    /// twice it, and <see cref="BrepBooleanResults.RaisedTolerance"/> reports whether that
    /// happened. Pass false to keep the result at the tolerance asked for.
    /// </param>
    /// <returns>The results of the operation, never null.</returns>
    /// <remarks>
    /// A result with an empty <see cref="BrepBooleanResult.SecondSetIndices"/> is an input 
    /// no cutter reached. An input the cutters removed entirely usually produces no result at
    /// all, so it is named by no entry in <see cref="BrepBooleanResults.Results"/>, though the
    /// kernel does sometimes hand one back carrying
    /// <see cref="BrepBooleanOutcome.Removed"/> and a null Brep.
    /// </remarks>
    public static BrepBooleanResults Difference(IEnumerable<Brep> firstSet, IEnumerable<Brep> secondSet, double tolerance, bool manifoldOnly, bool stopOnFirstError, bool tryLooserTolerance)
    {
      return TwoSetHelper(firstSet, secondSet, tolerance, manifoldOnly, stopOnFirstError, tryLooserTolerance, false);
    }

    /// <summary>
    /// Subtracts a set of cutters from a single Brep.
    /// </summary>
    /// <param name="brep">The Brep to subtract from.</param>
    /// <param name="cutters">The Breps to subtract.</param>
    /// <param name="tolerance">Tolerance to use for the difference operation.</param>
    /// <returns>The results of the operation, never null.</returns>
    /// <remarks>
    /// A single result reporting <see cref="BrepBooleanOutcome.Unchanged"/> means no cutter
    /// reached the Brep. No result at all, or one reporting
    /// <see cref="BrepBooleanOutcome.Removed"/>, means the cutters consumed it entirely, or
    /// that the operation could not process it, which
    /// <see cref="BrepBooleanResults.Succeeded"/> and
    /// <see cref="BrepBooleanResults.Failures"/> tell apart.
    ///
    /// Retries at twice <paramref name="tolerance"/> if the difference fails, matching what
    /// <see cref="Brep.CreateBooleanDifference(IEnumerable{Brep}, IEnumerable{Brep}, double)"/>
    /// does. Use the longer overload to decline that.
    /// </remarks>
    public static BrepBooleanResults Difference(Brep brep, IEnumerable<Brep> cutters, double tolerance)
    {
      if (brep == null) { throw new ArgumentNullException(nameof(brep)); }

      return Difference(new[] { brep }, cutters, tolerance, true, true, true);
    }

    // SimpleArrayBrepPointer.Add ignores a null Brep, which would hand the native side a
    // shorter array than the caller passed and shift the reported index of everything
    // after the gap. Those indices are the reason this class exists, so a null is refused
    // rather than silently renumbering the inputs that follow it. This is stricter than
    // the Brep.CreateBoolean methods, which drop nulls and report no indices at all.
    static void AddAll(SimpleArrayBrepPointer array, IEnumerable<Brep> breps, string paramName)
    {
      int index = 0;

      foreach (var brep in breps)
      {
        if (brep == null)
        {
          throw new ArgumentException(
            string.Format("Null Brep at index {0}. The reported indices are positions in this sequence, so it cannot contain nulls.", index),
            paramName);
        }

        array.Add(brep, true);
        index++;
      }
    }

    static BrepBooleanResults TwoSetHelper(IEnumerable<Brep> firstSet, IEnumerable<Brep> secondSet, double tolerance, bool manifoldOnly, bool stopOnFirstError, bool tryLooserTolerance, bool intersection)
    {
      if (firstSet == null) { throw new ArgumentNullException(nameof(firstSet)); }
      if (secondSet == null) { throw new ArgumentNullException(nameof(secondSet)); }

      using (var input_set1 = new SimpleArrayBrepPointer())
      using (var input_set2 = new SimpleArrayBrepPointer())
      {
        AddAll(input_set1, firstSet, nameof(firstSet));
        AddAll(input_set2, secondSet, nameof(secondSet));

        IntPtr const_ptr_inputset1 = input_set1.ConstPointer();
        IntPtr const_ptr_inputset2 = input_set2.ConstPointer();

        IntPtr ptr_results = intersection
          ? UnsafeNativeMethods.RHC_BrepBooleanResults_Intersection(const_ptr_inputset1, const_ptr_inputset2, tolerance, manifoldOnly, stopOnFirstError, tryLooserTolerance)
          : UnsafeNativeMethods.RHC_BrepBooleanResults_Difference(const_ptr_inputset1, const_ptr_inputset2, tolerance, manifoldOnly, stopOnFirstError, tryLooserTolerance);

        GC.KeepAlive(firstSet);
        GC.KeepAlive(secondSet);

        return BrepBooleanResults.FromNativePointer(ptr_results);
      }
    }
  }

  /// <summary>
  /// One result of a Boolean operation on Breps, along with which inputs produced it.
  /// </summary>
  /// <remarks>
  /// An input that no cutter reached and an input that was consumed entirely both come back
  /// as an empty set of Breps, so the resulting geometry alone cannot tell the two apart.
  /// That is what <see cref="Outcome"/> and the index properties are for.
  /// </remarks>
  // Internal for the reasons given on BrepBoolean above.
  internal class BrepBooleanResult
  {
    internal BrepBooleanResult(Brep brep, BrepBooleanOutcome outcome, bool success, int[] firstSetIndices, int[] secondSetIndices, Point3d[] nakedEdgePoints, Point3d[] badIntersectionPoints, Point3d[] nonManifoldEdgePoints)
    {
      Brep = brep;
      Outcome = outcome;
      Success = success;
      FirstSetIndices = firstSetIndices;
      SecondSetIndices = secondSetIndices;
      NakedEdgePoints = nakedEdgePoints;
      BadIntersectionPoints = badIntersectionPoints;
      NonManifoldEdgePoints = nonManifoldEdgePoints;
    }

    /// <summary>
    /// The resulting Brep. Null when <see cref="Outcome"/> is
    /// <see cref="BrepBooleanOutcome.Removed"/>, and for every entry in
    /// <see cref="BrepBooleanResults.Failures"/>.
    /// </summary>
    public Brep Brep { get; }

    /// <summary>
    /// How the operation treated the inputs named by <see cref="FirstSetIndices"/> and
    /// <see cref="SecondSetIndices"/>.
    /// </summary>
    /// <remarks>
    /// Stated from the first set's point of view. A result built only from second-set
    /// material reports <see cref="BrepBooleanOutcome.Modified"/> even when nothing
    /// reshaped it, so use the index arrays rather than this when what matters is which
    /// inputs a result came from.
    /// </remarks>
    public BrepBooleanOutcome Outcome { get; }

    /// <summary>
    /// False if the Boolean operation failed, in which case the point properties may say where.
    /// </summary>
    public bool Success { get; }

    /// <summary>
    /// Indices into the first set of input Breps that produced this result. Never null.
    /// </summary>
    /// <remarks>
    /// If two cutters overlap each other they are unioned into one, and differencing then
    /// credits both of them even when only one of them reached the input.
    /// </remarks>
    public int[] FirstSetIndices { get; }

    /// <summary>
    /// Indices into the second set of input Breps that produced this result. Never null, and
    /// always empty for a union, which takes a single set of inputs.
    /// </summary>
    public int[] SecondSetIndices { get; }

    /// <summary>
    /// If the Boolean failed because an intersection hit a naked edge, a point where the
    /// intersection hits the edge. Never null.
    /// </summary>
    public Point3d[] NakedEdgePoints { get; }

    /// <summary>
    /// If the Boolean failed because an intersection ends on the interior of both surfaces, a
    /// point there. This happens when the surface intersector fails. Never null.
    /// </summary>
    public Point3d[] BadIntersectionPoints { get; }

    /// <summary>
    /// If the Boolean failed because an intersection hit a non-manifold edge, a point where
    /// the intersection hits the edge. Never null.
    /// </summary>
    public Point3d[] NonManifoldEdgePoints { get; }
  }

  /// <summary>
  /// The results of a Boolean operation on Breps.
  /// </summary>
  // Internal for the reasons given on BrepBoolean above.
  internal class BrepBooleanResults
  {
    static readonly BrepBooleanResult[] EmptyResults = new BrepBooleanResult[0];

    BrepBooleanResults(bool succeeded, bool somethingHappened, bool raisedTolerance, BrepBooleanResult[] results, BrepBooleanResult[] failures)
    {
      Succeeded = succeeded;
      SomethingHappened = somethingHappened;
      RaisedTolerance = raisedTolerance;
      Results = results;
      Failures = failures;
    }

    /// <summary>
    /// False if the operation errored out.
    /// </summary>
    public bool Succeeded { get; }

    /// <summary>
    /// True if any of the Breps had intersecting faces.
    /// </summary>
    /// <remarks>
    /// This cannot distinguish an input no cutter reached from an input that was consumed
    /// entirely, since it is false in both cases. Use <see cref="BrepBooleanResult.Outcome"/>
    /// for that.
    /// </remarks>
    public bool SomethingHappened { get; }

    /// <summary>
    /// True if the operation failed at the requested tolerance but succeeded at twice it, in
    /// which case the results were built to that looser tolerance. Always false when the
    /// operation was asked not to try a looser tolerance.
    /// </summary>
    public bool RaisedTolerance { get; }

    /// <summary>
    /// The successful results. Never null.
    /// </summary>
    public BrepBooleanResult[] Results { get; }

    /// <summary>
    /// Failure information for inputs the Boolean could not process. Never null.
    /// </summary>
    /// <remarks>
    /// Stopping on the first error still reports that error here, so this holds at most one
    /// entry in that case and may hold several when the operation was asked to keep going.
    /// These entries report <see cref="BrepBooleanOutcome.Unset"/>, since an input the
    /// operation could not process was not left alone, reshaped or removed.
    /// </remarks>
    public BrepBooleanResult[] Failures { get; }

    // Reads everything out of the native results and frees them, so nothing unmanaged
    // outlives this call.
    internal static BrepBooleanResults FromNativePointer(IntPtr ptrResults)
    {
      if (ptrResults == IntPtr.Zero)
        return new BrepBooleanResults(false, false, false, EmptyResults, EmptyResults);

      try
      {
        bool succeeded = UnsafeNativeMethods.RHC_BrepBooleanResults_Succeeded(ptrResults);
        bool something_happened = UnsafeNativeMethods.RHC_BrepBooleanResults_SomethingHappened(ptrResults);
        bool raised_tolerance = UnsafeNativeMethods.RHC_BrepBooleanResults_RaisedTolerance(ptrResults);

        return new BrepBooleanResults(
          succeeded,
          something_happened,
          raised_tolerance,
          ReadAll(ptrResults, false),
          ReadAll(ptrResults, true));
      }
      finally
      {
        UnsafeNativeMethods.RHC_BrepBooleanResults_Delete(ptrResults);
      }
    }

    static BrepBooleanResult[] ReadAll(IntPtr ptrResults, bool failures)
    {
      int count = UnsafeNativeMethods.RHC_BrepBooleanResults_Count(ptrResults, failures);
      if (count < 1)
        return EmptyResults;

      var rc = new BrepBooleanResult[count];
      for (int i = 0; i < count; i++)
        rc[i] = ReadOne(ptrResults, failures, i);

      return rc;
    }

    static BrepBooleanResult ReadOne(IntPtr ptrResults, bool failures, int index)
    {
      var outcome = UnsafeNativeMethods.RHC_BrepBooleanResults_Outcome(ptrResults, failures, index);
      bool success = UnsafeNativeMethods.RHC_BrepBooleanResults_Success(ptrResults, failures, index);

      // Null for a Removed result and for every failure
      IntPtr ptr_brep = UnsafeNativeMethods.RHC_BrepBooleanResults_HarvestBrep(ptrResults, failures, index);

      Brep brep = null;
      if (ptr_brep != IntPtr.Zero)
      {
        GeometryBase geometry = GeometryBase.CreateGeometryHelper(ptr_brep, null);
        brep = geometry as Brep;

        // A wrapper the helper made owns ptr_brep, so deleting it is ours to do only when it
        // made none.
        if (geometry == null)
          UnsafeNativeMethods.ON_Object_Delete(ptr_brep);
      }

      using (var first_set = new SimpleArrayInt())
      using (var second_set = new SimpleArrayInt())
      using (var naked_edge_points = new SimpleArrayPoint3d())
      using (var bad_intersection_points = new SimpleArrayPoint3d())
      using (var non_manifold_edge_points = new SimpleArrayPoint3d())
      {
        UnsafeNativeMethods.RHC_BrepBooleanResults_GetIndices(ptrResults, failures, index, false, first_set.NonConstPointer());
        UnsafeNativeMethods.RHC_BrepBooleanResults_GetIndices(ptrResults, failures, index, true, second_set.NonConstPointer());
        UnsafeNativeMethods.RHC_BrepBooleanResults_GetPoints(
          ptrResults,
          failures,
          index,
          naked_edge_points.NonConstPointer(),
          bad_intersection_points.NonConstPointer(),
          non_manifold_edge_points.NonConstPointer());

        return new BrepBooleanResult(
          brep,
          outcome,
          success,
          first_set.ToArray(),
          second_set.ToArray(),
          naked_edge_points.ToArray(),
          bad_intersection_points.ToArray(),
          non_manifold_edge_points.ToArray());
      }
    }
  }
#endif
}

namespace Rhino.Geometry.Collections
{
  /// <summary>
  /// Provides access to all the Vertices in a Brep object
  /// </summary>
  public class BrepVertexList : IEnumerable<BrepVertex>, Rhino.Collections.IRhinoTable<BrepVertex>
  {
    readonly Brep m_brep;
    internal BrepVertexList(Brep ownerBrep)
    {
      m_brep = ownerBrep;
    }

    #region properties
    /// <summary>
    /// Gets the number of brep vertices.
    /// </summary>
    /// <since>5.4</since>
    public int Count
    {
      get
      {
        IntPtr ptr_const_brep = m_brep.ConstPointer();
        int rc = UnsafeNativeMethods.ON_Brep_GetInt(ptr_const_brep, UnsafeNativeMethods.BrepInt.VertexCount);
        GC.KeepAlive(m_brep);
        return rc;
      }
    }

    /// <summary>
    /// Gets the BrepVertex at the given index. 
    /// The index must be valid or an IndexOutOfRangeException will be thrown.
    /// </summary>
    /// <param name="index">Index of BrepVertex to access.</param>
    /// <exception cref="IndexOutOfRangeException">Thrown when the index is invalid.</exception>
    /// <returns>The BrepVertex at [index].</returns>
    public BrepVertex this[int index]
    {
      get
      {
        int count = Count;
        if (index < 0 || index >= count)
          throw new IndexOutOfRangeException();

        return new BrepVertex(index, m_brep);
      }
    }
    #endregion

    /// <summary>
    /// Create and add a new vertex to this list
    /// </summary>
    /// <returns></returns>
    /// <since>5.4</since>
    public BrepVertex Add()
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      int index = UnsafeNativeMethods.ON_Brep_NewVertex(ptr_brep);
      if (index < 0)
        return null;
      GC.KeepAlive(m_brep);
      return new BrepVertex(index, m_brep);
    }

    /// <summary>
    /// Create and add a new vertex to this list
    /// </summary>
    /// <param name="point"></param>
    /// <param name="vertexTolerance">Use RhinoMath.UnsetTolerance if you are unsure</param>
    /// <returns></returns>
    /// <since>5.4</since>
    public BrepVertex Add(Point3d point, double vertexTolerance)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      int index = UnsafeNativeMethods.ON_Brep_NewVertex2(ptr_brep, point, vertexTolerance);
      if (index < 0)
        return null;
      GC.KeepAlive(m_brep);
      return new BrepVertex(index, m_brep);
    }

    /// <summary>Adds a new point on face to the brep</summary>
    /// <param name="face">face that vertex lies on</param>
    /// <param name="s">surface parameters</param>
    /// <param name="t">surface parameters</param>
    /// <returns>new vertex that represents the point on face</returns>
    /// <remarks>
    /// If a vertex is a point on a face, then brep.Edges[edge_index] will
    /// be an edge with no 3d curve.  This edge will have a single
    /// trim with type BrepTrimType.CurveOnSurface.  There will be a loop
    /// containing this single trim.
    /// </remarks>
    /// <since>5.4</since>
    public BrepVertex AddPointOnFace(BrepFace face, double s, double t)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      int index = UnsafeNativeMethods.ON_Brep_NewPointOnFace(ptr_brep, face.FaceIndex, s, t);
      if (index < 0)
        return null;
      GC.KeepAlive(m_brep);
      return new BrepVertex(index, m_brep);
    }

    #region IEnumerable Implementation

    /// <summary>
    /// Gets the same enumerator as <see cref="GetEnumerator"/>.
    /// </summary>
    /// <returns>The enumerator.</returns>
    /// <since>5.4</since>
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
      return GetEnumerator();
    }

    /// <summary>
    /// Gets an enumerator that visits all surfaces.
    /// </summary>
    /// <returns>The enumerator.</returns>
    /// <since>5.4</since>
    public IEnumerator<BrepVertex> GetEnumerator()
    {
      return new Rhino.Collections.TableEnumerator<BrepVertexList, BrepVertex>(this);
    }
    #endregion
  }

  /// <summary>
  /// Provides access to all the Faces in a Brep object.
  /// </summary>
  public class BrepFaceList : IEnumerable<BrepFace>, Rhino.Collections.IRhinoTable<BrepFace>
  {
    readonly Brep m_brep;

    #region constructors
    internal BrepFaceList(Brep ownerBrep)
    {
      m_brep = ownerBrep;
    }
    #endregion

    #region properties
    /// <summary>
    /// Gets the number of brep faces.
    /// </summary>
    /// <since>5.0</since>
    public int Count
    {
      get
      {
        IntPtr ptr_const_brep = m_brep.ConstPointer();
        int rc = UnsafeNativeMethods.ON_Brep_GetInt(ptr_const_brep, UnsafeNativeMethods.BrepInt.FaceCount);
        GC.KeepAlive(m_brep);
        return rc;
      }
    }

    /// <summary>
    /// Gets the BrepFace at the given index. 
    /// The index must be valid or an IndexOutOfRangeException will be thrown.
    /// </summary>
    /// <param name="index">Index of BrepFace to access.</param>
    /// <exception cref="IndexOutOfRangeException">Thrown when the index is invalid.</exception>
    /// <returns>The BrepFace at [index].</returns>
    public BrepFace this[int index]
    {
      get
      {
        int count = Count;
        if (index < 0 || index >= count)
        {
          throw new IndexOutOfRangeException();
        }
        if (m_faces == null)
          m_faces = new List<BrepFace>(count);
        int existing_list_count = m_faces.Count;
        for (int i = existing_list_count; i < count; i++)
        {
          m_faces.Add(new BrepFace(i, m_brep));
        }

        return m_faces[index];
      }
    }
    List<BrepFace> m_faces; // = null; initialized to null by runtime
    #endregion

    #region methods
    /// <summary>
    /// Shrinks all the underlying surfaces in this Brep. 
    /// Sometimes the surfaces extend far beyond the trimming boundaries of the Brep Face. 
    /// This function will remove those portions of the surfaces that are not used.
    /// </summary>
    /// <returns>true on success, false on failure.</returns>
    /// <since>5.0</since>
    public bool ShrinkFaces()
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_Brep_ShrinkFaces(ptr_brep);
      GC.KeepAlive(m_brep);
      return rc;
    }

#if RHINO_SDK
    /// <summary>
    /// Splits any faces with creases into G1 pieces.
    /// </summary>
    /// <returns>true on success, false on failure.</returns>
    /// <remarks>If you need to detect whether splitting occurred, 
    /// compare the before and after values of Faces.Count </remarks>
    /// <since>5.0</since>
    public bool SplitKinkyFaces()
    {
      return SplitKinkyFaces(1e-2, false);
    }
    /// <summary>
    /// Splits any faces with creases into G1 pieces.
    /// </summary>
    /// <param name="kinkTolerance">Tolerance (in radians) to use for crease detection.</param>
    /// <returns>true on success, false on failure.</returns>
    /// <remarks>If you need to detect whether splitting occurred, 
    /// compare the before and after values of Faces.Count </remarks>
    /// <since>5.0</since>
    public bool SplitKinkyFaces(double kinkTolerance)
    {
      return SplitKinkyFaces(kinkTolerance, false);
    }
    /// <summary>
    /// Splits any faces with creases into G1 pieces.
    /// </summary>
    /// <param name="kinkTolerance">Tolerance (in radians) to use for crease detection.</param>
    /// <param name="compact">If true, the Brep will be compacted if possible.</param>
    /// <returns>true on success, false on failure.</returns>
    /// <remarks>If you need to detect whether splitting occurred, 
    /// compare the before and after values of Faces.Count </remarks>
    /// <since>5.0</since>
    public bool SplitKinkyFaces(double kinkTolerance, bool compact)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_Brep_SplitKinkyFaces(ptr_brep, kinkTolerance, compact);
      GC.KeepAlive(m_brep);
      return rc;
    }

    /// <summary>
    /// Splits a single face into G1 pieces.
    /// </summary>
    /// <param name="faceIndex">The index of the face to split.</param>
    /// <param name="kinkTolerance">Tolerance (in radians) to use for crease detection.</param>
    /// <returns>true on success, false on failure.</returns>
    /// <remarks>
    /// This function leaves deleted stuff in the brep.  Call Brep.Compact() to
    /// remove deleted stuff.
    /// </remarks>
    /// <since>5.0</since>
    public bool SplitKinkyFace(int faceIndex, double kinkTolerance)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_Brep_SplitKinkyFace(ptr_brep, faceIndex, kinkTolerance);
      GC.KeepAlive(m_brep);
      return rc;
    }

    /// <summary>
    /// Splits closed surfaces so they are not closed.
    /// </summary>
    /// <param name="minimumDegree">
    /// If the degree of the surface &lt; min_degree, the surface is not split.
    /// In some cases, minimumDegree = 2 is useful to preserve piecewise linear
    /// surfaces.
    /// </param>
    /// <returns>true if successful.</returns>
    /// <since>5.0</since>
    public bool SplitClosedFaces(int minimumDegree)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_Brep_SplitClosedFaces(ptr_brep, minimumDegree);
      GC.KeepAlive(m_brep);
      return rc;
    }

    /// <summary>
    /// Splits surfaces with two singularities, like spheres, so the results
    /// have at most one singularity.
    /// </summary>
    /// <returns>true if successful.</returns>
    /// <since>5.0</since>
    public bool SplitBipolarFaces()
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_Brep_SplitBipolarFaces(ptr_brep);
      GC.KeepAlive(m_brep);
      return rc;
    }

    /// <summary>
    /// Splits all of the faces of a Brep at tangent locations.
    /// The face surfaces will be split at locations of curvature discontinuities with constant tangents.
    /// </summary>
    /// <returns>True if successful, false otherwise.</returns>
    /// <since>6.0</since>
    public bool SplitFacesAtTangents()
    {
      return SplitFacesAtTangents(true);
    }

    /// <summary>
    /// Splits all of the faces of a Brep at tangent locations.
    /// </summary>
    /// <param name="aggressiveMode">
    /// If aggressive mode is true, the face surfaces will be split at locations of curvature discontinuities with constant tangents.
    /// If aggressive mode is false, only split when the curvature change is from no curvature to some curvature or when the curvature vector directions are opposite.
    /// </param>
    /// <returns>True if successful, false otherwise.</returns>
    /// <since>9.0</since>
    public bool SplitFacesAtTangents(bool aggressiveMode)
    {

      IntPtr ptr_brep = m_brep.NonConstPointer();
      bool rc = UnsafeNativeMethods.RHC_RhinoSplitFacesAtTangents(ptr_brep, aggressiveMode);
      GC.KeepAlive(m_brep);
      return rc;
    }

    /// <summary>
    /// Splits the face of a Brep at tangent locations.
    /// The face surface will be split at locations of curvature discontinuities with constant tangents.
    /// </summary>
    /// <param name="faceIndex">The index of the face to split.</param>
    /// <returns>True if successful, false otherwise.</returns>
    /// <since>6.0</since>
    public bool SplitFaceAtTangents(int faceIndex)
    {
      return SplitFaceAtTangents(faceIndex, true);
    }

    /// <summary>
    /// Splits the face of a Brep at tangent locations.
    /// The face surface will be split at locations of curvature discontinuities with constant tangents.
    /// </summary>
    /// <param name="faceIndex">The index of the face to split.</param>
    /// <param name="aggressiveMode">
    /// If aggressive mode is true, the face surface will be split at locations of curvature discontinuities with constant tangents.
    /// If aggressive mode is false, only split when the curvature change is from no curvature to some curvature or when the curvature vector directions are opposite.
    /// </param>    /// <returns>True if successful, false otherwise.</returns>
    /// <since>6.0</since>
    public bool SplitFaceAtTangents(int faceIndex, bool aggressiveMode)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      bool rc = UnsafeNativeMethods.RHC_RhinoSplitFaceAtTangents(ptr_brep, faceIndex, aggressiveMode);
      GC.KeepAlive(m_brep);
      return rc;
    }


#endif

    /// <summary>
    /// True if one or more faces on the active level have per face color overrides.
    /// </summary>
    /// <remarks>
    /// Per face colors are a mutable property on <see cref="BrepFace"/> and are set with  <see cref="BrepFace.PerFaceColor"/>.
    /// </remarks>
    /// <since>8.18</since>
    public bool HasPerFaceColors
    {
      get
      {
        IntPtr const_ptr_this = m_brep.ConstPointer();
        bool rc = UnsafeNativeMethods.ON_Brep_HasPerFaceColors(const_ptr_this);
        GC.KeepAlive(m_brep);
        return rc;
      }
    }

    /// <summary>
    /// Removes all per face color overrides on the active level.
    /// </summary>
    /// <returns>Number of changed faces.</returns>
    /// <remarks>
    /// Per face colors are a mutable property on <see cref="BrepFace"/> and are set with  <see cref="BrepFace.PerFaceColor"/>.
    /// </remarks>
    /// <since>8.18</since>
    [CLSCompliant(false)]
    public uint ClearPerFaceColors()
    {
      IntPtr ptr_this = m_brep.NonConstPointer();
      uint rc = UnsafeNativeMethods.ON_Brep_ClearPerFaceColors(ptr_this);
      GC.KeepAlive(m_brep);
      return rc;
    }

    /// <summary>
    /// Flips the orientation of faces.
    /// </summary>
    /// <param name="onlyReversedFaces">
    /// If true, clears all BrepFace.OrientationIsReversed flags by calling BrepFace.Transpose()
    /// on each face with a true OrientationIsReversed setting.
    /// If false, all of the faces are flipped regardless of their orientation.
    /// </param>
    /// <since>5.0</since>
    public void Flip(bool onlyReversedFaces)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      if (onlyReversedFaces)
        UnsafeNativeMethods.ON_Brep_FlipReversedSurfaces(ptr_brep);
      else
        UnsafeNativeMethods.ON_Brep_Flip(ptr_brep);
      GC.KeepAlive(m_brep);
    }

    /// <summary>
    /// Deletes a face at a specified index.
    /// </summary>
    /// <param name="faceIndex">The index of the mesh face.</param>
    /// <since>5.0</since>
    public void RemoveAt(int faceIndex)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      UnsafeNativeMethods.ON_Brep_DeleteFace(ptr_brep, faceIndex);
      GC.KeepAlive(m_brep);
      m_faces = null;
    }

    /// <summary>
    /// Extracts a face from a Brep.
    /// </summary>
    /// <param name="faceIndex">A face index</param>
    /// <returns>A brep. This can be null.</returns>
    /// <since>5.0</since>
    public Brep ExtractFace(int faceIndex)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      IntPtr ptr_new_brep = UnsafeNativeMethods.ON_Brep_ExtractFace(ptr_brep, faceIndex);
      GC.KeepAlive(m_brep);
      return GeometryBase.CreateGeometryHelper(ptr_new_brep, null) as Brep;
    }

    /// <summary>
    /// Standardizes the relationship between a BrepFace and the 3d surface it
    /// uses.  When done, the face will be the only face that references its 3d
    /// surface, and the orientations of the face and 3d surface will be the same. 
    /// </summary>
    /// <param name="faceIndex">The index of the face.</param>
    /// <returns>true if successful.</returns>
    /// <since>5.0</since>
    public bool StandardizeFaceSurface(int faceIndex)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_Brep_StandardizeFaceSurface(ptr_brep, faceIndex);
      GC.KeepAlive(m_brep);
      return rc;
    }

    /// <summary>Standardize all faces in the brep.</summary>
    /// <since>5.0</since>
    public void StandardizeFaceSurfaces()
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      UnsafeNativeMethods.ON_Brep_StandardizeFaceSurfaces(ptr_brep);
      GC.KeepAlive(m_brep);
    }

    /// <summary>
    /// Create and add a new face to this list. An incomplete face is added.
    /// The caller must create and fill in the loops used by the face.
    /// </summary>
    /// <param name="surfaceIndex">index of surface in brep's Surfaces list</param>
    /// <returns></returns>
    /// <since>5.4</since>
    public BrepFace Add(int surfaceIndex)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      int index = UnsafeNativeMethods.ON_Brep_NewFace(ptr_brep, surfaceIndex);
      GC.KeepAlive(m_brep);
      if (index < 0)
        return null;
      return this[index];
    }

    /// <summary>
    /// Add a new face to a brep.  This creates a complete face with
    /// new vertices at the surface corners, new edges along the surface
    /// boundary, etc.  The loop of the returned face has four trims that
    /// correspond to the south, east, north, and west side of the 
    /// surface in that order.  If you use this version of Add to
    /// add an exiting brep, then you are responsible for using a tool
    /// like JoinEdges() to hook the new face to its neighbors.
    /// </summary>
    /// <param name="surface">surface is copied</param>
    /// <returns></returns>
    /// <since>5.4</since>
    public BrepFace Add(Surface surface)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      IntPtr const_ptr_surface = surface.ConstPointer();
      int index = UnsafeNativeMethods.ON_Brep_NewFace2(ptr_brep, const_ptr_surface);
      GC.KeepAlive(surface);
      GC.KeepAlive(m_brep);
      return index < 0 ? null : this[index];
    }

    /// <summary>
    /// Add a new face to the brep whose surface geometry is a 
    /// ruled surface between two edges.
    /// </summary>
    /// <param name="edgeA">
    /// The south side of the face's surface will run along edgeA.
    /// </param>
    /// <param name="revEdgeA">
    /// true if the new face's outer boundary orientation along
    /// edgeA is opposite the orientation of edgeA.
    /// </param>
    /// <param name="edgeB">
    /// The north side of the face's surface will run along edgeA
    /// </param>
    /// <param name="revEdgeB">
    /// true if the new face's outer boundary orientation along
    /// edgeB is opposite the orientation of edgeB
    /// </param>
    /// <returns></returns>
    /// <since>5.4</since>
    public BrepFace AddRuledFace(BrepEdge edgeA, bool revEdgeA, BrepEdge edgeB, bool revEdgeB)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      int index = UnsafeNativeMethods.ON_Brep_NewRuledFace(ptr_brep, edgeA.EdgeIndex, revEdgeA, edgeB.EdgeIndex, revEdgeB);
      GC.KeepAlive(m_brep);
      if (index < 0)
        return null;
      return this[index];
    }

    /// <summary>
    /// Add a new face to the brep whose surface geometry is a 
    /// ruled cone with the edge as the base and the vertex as
    /// the apex point.
    /// </summary>
    /// <param name="vertex">
    /// The apex of the cone will be at this vertex.
    /// The north side of the surface's parameter
    /// space will be a singular point at the vertex.
    /// </param>
    /// <param name="edge">
    /// The south side of the face's surface will run along this edge.
    /// </param>
    /// <param name="revEdge">
    /// true if the new face's outer boundary orientation along
    /// the edge is opposite the orientation of edge.
    /// </param>
    /// <returns></returns>
    /// <since>5.4</since>
    public BrepFace AddConeFace(BrepVertex vertex, BrepEdge edge, bool revEdge)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      int index = UnsafeNativeMethods.ON_Brep_NewConeFace(ptr_brep, vertex.VertexIndex, edge.EdgeIndex, revEdge);
      GC.KeepAlive(m_brep);
      if (index < 0)
        return null;
      return this[index];
    }

    /// <summary>
    /// Remove slit trims and slit boundaries from each face.
    /// </summary>
    /// <returns>true if any slits were removed</returns>
    /// <since>5.10</since>
    public bool RemoveSlits()
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_Brep_RemoveSlits(ptr_brep);
      GC.KeepAlive(m_brep);
      return rc;
    }

    /*
    /// <summary>
    /// If faceIndex0 != faceIndex1 and Faces[faceIndex0] and Faces[faceIndex1]
    /// have the same surface, and they are joined along a set of edges that do
    /// not have any other faces, then this will combine the two faces into one.
    /// </summary>
    /// <param name="faceIndex0">-</param>
    /// <param name="faceIndex1">-</param>
    /// <returns>index of merged face if faces were successfully merged. -1 if not merged.</returns>
    /// <remarks>Caller should call Compact when done</remarks>
    public int MergeFaces(int faceIndex0, int faceIndex1)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      return UnsafeNativeMethods.ON_Brep_MergeFaces(ptr_brep, faceIndex0, faceIndex1);
    }

    /// <summary>Merge all possible faces that have same underlying surface.</summary>
    /// <returns>true if any faces were successfully merged.</returns>
    /// <remarks>Caller should call Compact() when done</remarks>
    public bool MergeFaces()
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      return UnsafeNativeMethods.ON_Brep_MergeFaces2(ptr_brep);
    }
    */
    #endregion

    #region IEnumerable Implementation

    /// <summary>
    /// Gets the same enumerator as <see cref="GetEnumerator"/>.
    /// </summary>
    /// <returns>The enumerator.</returns>
    /// <since>5.0</since>
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
      return GetEnumerator();
    }

    /// <summary>
    /// Gets an enumerators that yields <see cref="BrepFace"/> objects.
    /// </summary>
    /// <returns>The enumerator.</returns>
    /// <since>5.0</since>
    public IEnumerator<BrepFace> GetEnumerator()
    {
      return new Rhino.Collections.TableEnumerator<BrepFaceList, BrepFace>(this);
    }
    #endregion
  }

  /// <summary>
  /// Provides access to all the underlying surfaces in a Brep object.
  /// </summary>
  public class BrepSurfaceList : IEnumerable<Surface>, Rhino.Collections.IRhinoTable<Surface>
  {
    readonly Brep m_brep;

    #region constructors
    internal BrepSurfaceList(Brep ownerBrep)
    {
      m_brep = ownerBrep;
    }
    #endregion

    #region properties
    /// <summary>
    /// Gets the number of surfaces in a brep.
    /// </summary>
    /// <since>5.4</since>
    public int Count
    {
      get
      {
        IntPtr ptr_const_brep = m_brep.ConstPointer();
        int rc = UnsafeNativeMethods.ON_Brep_GetInt(ptr_const_brep, UnsafeNativeMethods.BrepInt.SurfaceCount);
        GC.KeepAlive(m_brep);
        return rc;
      }
    }

    /// <summary>
    /// Gets the Surface at the given index. 
    /// The index must be valid or an IndexOutOfRangeException will be thrown.
    /// </summary>
    /// <param name="index">Index of Surface to access.</param>
    /// <exception cref="IndexOutOfRangeException">Thrown when the index is invalid.</exception>
    /// <returns>The Surface at [index].</returns>
    public Surface this[int index]
    {
      get
      {
        int count = Count;
        if (index < 0 || index >= count)
        {
          throw new IndexOutOfRangeException();
        }
        if (m_surfaces == null)
          m_surfaces = new List<Surface>(count);

        int existing_list_count = m_surfaces.Count;
        if (existing_list_count < count)
        {
          IntPtr ptr_const_brep = m_brep.ConstPointer();
          for (int i = existing_list_count; i < count; i++)
          {
            IntPtr ptr_surface = UnsafeNativeMethods.ON_Brep_BrepSurfacePointer(ptr_const_brep, i);
            var srf = GeometryBase.CreateGeometryHelper(ptr_surface, new SurfaceHolder(m_brep, i)) as Surface;
            m_surfaces.Add(srf);
          }
          GC.KeepAlive(m_brep);
        }
        return m_surfaces[index];
      }
    }
    List<Surface> m_surfaces; // = null; initialized to null by runtime
    #endregion

    #region IEnumerable Implementation

    /// <summary>
    /// Gets the same enumerator as <see cref="GetEnumerator"/>.
    /// </summary>
    /// <returns>The enumerator.</returns>
    /// <since>5.4</since>
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
      return GetEnumerator();
    }

    /// <summary>
    /// Gets an enumerator that visits all surfaces.
    /// </summary>
    /// <returns>The enumerator.</returns>
    /// <since>5.4</since>
    public IEnumerator<Surface> GetEnumerator()
    {
      return new Rhino.Collections.TableEnumerator<BrepSurfaceList, Surface>(this);
    }
    #endregion
  }

  /// <summary>
  /// Provides access to all the underlying curves in a Brep object.
  /// </summary>
  public class BrepCurveList : IEnumerable<Curve>, Rhino.Collections.IRhinoTable<Curve>
  {
    readonly Brep m_brep;
    readonly bool m_c2list; // if false, then m_c3

    #region constructors
    internal BrepCurveList(Brep ownerBrep, bool c2)
    {
      m_brep = ownerBrep;
      m_c2list = c2;
    }
    #endregion

    #region properties
    /// <summary>Gets the number of curves in this list.</summary>
    /// <since>5.6</since>
    public int Count
    {
      get
      {
        IntPtr ptr_const_brep = m_brep.ConstPointer();
        var which = m_c2list ? UnsafeNativeMethods.BrepInt.C2Count : UnsafeNativeMethods.BrepInt.C3Count;
        int rc = UnsafeNativeMethods.ON_Brep_GetInt(ptr_const_brep, which);
        GC.KeepAlive(m_brep);
        return rc;
      }
    }

    /// <summary>
    /// Gets the Curve at the given index. 
    /// The index must be valid or an IndexOutOfRangeException will be thrown.
    /// </summary>
    /// <param name="index">Index of Curve to access.</param>
    /// <exception cref="IndexOutOfRangeException">Thrown when the index is invalid.</exception>
    /// <returns>The Curve at [index].</returns>
    public Curve this[int index]
    {
      get
      {
        int count = Count;
        if (index < 0 || index >= count)
        {
          throw new IndexOutOfRangeException();
        }
        if (m_curves == null)
          m_curves = new List<Curve>(count);

        int existing_list_count = m_curves.Count;
        if (existing_list_count < count)
        {
          IntPtr ptr_const_brep = m_brep.ConstPointer();
          for (int i = existing_list_count; i < count; i++)
          {
            IntPtr ptr_curve = UnsafeNativeMethods.ON_Brep_BrepCurvePointer(ptr_const_brep, i, m_c2list);
            Curve crv = GeometryBase.CreateGeometryHelper(ptr_curve, new CurveHolder(m_brep, i, m_c2list)) as Curve;
            m_curves.Add(crv);
          }
          GC.KeepAlive(m_brep);
        }
        return m_curves[index];
      }
    }
    List<Curve> m_curves; // = null; initialized to null by runtime
    #endregion

    #region methods
    /// <summary>Adds a curve</summary>
    /// <param name="curve">A copy of the curve is added to this brep</param>
    /// <returns>
    /// Index that should be used to reference the geometry.
    /// <para>-1 is returned if the input is not acceptable.</para>
    /// </returns>
    /// <since>5.6</since>
    public int Add(Curve curve)
    {
      IntPtr const_ptr_curve = curve.ConstPointer();
      IntPtr ptr_brep = m_brep.NonConstPointer();
      int rc = UnsafeNativeMethods.ON_Brep_AddCurve(ptr_brep, const_ptr_curve, m_c2list);
      GC.KeepAlive(curve);
      GC.KeepAlive(m_brep);
      return rc;
    }
    #endregion

    #region IEnumerable Implementation

    /// <summary>
    /// Gets the same enumerator as <see cref="GetEnumerator"/>.
    /// </summary>
    /// <returns>The enumerator.</returns>
    /// <since>5.6</since>
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
      return GetEnumerator();
    }

    /// <summary>Get an enumerator that visits all curves.</summary>
    /// <returns>The enumerator.</returns>
    /// <since>5.6</since>
    public IEnumerator<Curve> GetEnumerator()
    {
      return new Rhino.Collections.TableEnumerator<BrepCurveList, Curve>(this);
    }
    #endregion
  }

  /// <summary>
  /// Provides access to all the Edges in a Brep object.
  /// </summary>
  public class BrepEdgeList : IEnumerable<BrepEdge>, Rhino.Collections.IRhinoTable<BrepEdge>
  {
    readonly Brep m_brep;
    List<BrepEdge> m_edges; // = null; initialized to null by runtime

    #region constructors
    internal BrepEdgeList(Brep ownerBrep)
    {
      m_brep = ownerBrep;
    }
    #endregion

    #region properties
    /// <summary>
    /// Gets the number of brep edges.
    /// </summary>
    /// <since>5.0</since>
    public int Count
    {
      get
      {
        IntPtr ptr_const_brep = m_brep.ConstPointer();
        int rc = UnsafeNativeMethods.ON_Brep_GetInt(ptr_const_brep, UnsafeNativeMethods.BrepInt.EdgeCount);
        GC.KeepAlive(m_brep);
        return rc;
      }
    }

    /// <summary>
    /// Gets the BrepEdge at the given index. 
    /// The index must be valid or an IndexOutOfRangeException will be thrown.
    /// </summary>
    /// <param name="index">Index of BrepEdge to access.</param>
    /// <exception cref="IndexOutOfRangeException">Thrown when the index is invalid.</exception>
    /// <returns>The BrepEdge at [index].</returns>
    public BrepEdge this[int index]
    {
      get
      {
        int count = Count;
        if (index < 0 || index >= count)
        {
          throw new IndexOutOfRangeException();
        }
        if (m_edges == null)
          m_edges = new List<BrepEdge>(count);
        int existing_list_count = m_edges.Count;
        for (int i = existing_list_count; i < count; i++)
        {
          m_edges.Add(new BrepEdge(i, m_brep));
        }

        return m_edges[index];
      }
    }
    #endregion

    #region methods
#if RHINO_SDK

    /// <summary>
    /// Finds any naked edges with the same start and end vertex and an arc-length less than tolerance
    /// and attempts to remove them by removing trims and extending the adjacent to meet.
    /// </summary>
    /// <param name="tolerance">The tolerance. When in doubt, use the document's model absolute tolerance.</param>
    /// <returns>The number of naked micro edges that were removed.</returns>
    /// <since>7.0</since>
    public int RemoveNakedMicroEdges(double tolerance)
    {
      return RemoveNakedMicroEdges(tolerance, true);
    }

    /// <summary>
    /// Finds any naked edges with the same start and end vertex and an arc-length less than tolerance
    /// and attempts to remove them by removing trims and extending the adjacent to meet.
    /// </summary>
    /// <param name="tolerance">The tolerance. When in doubt, use the document's model absolute tolerance.</param>
    /// <param name="cleanUp">
    /// If true, then the method cleans up the Brep by setting tolerances, boxes, flags, and then compacts.
    /// If false, then the caller should do this at some point.
    /// </param>
    /// <returns>The number of naked micro edges that were removed.</returns>
    /// <since>7.0</since>
    public int RemoveNakedMicroEdges(double tolerance, bool cleanUp)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      int rc = UnsafeNativeMethods.TLC_RemoveAllNakedMicroEdges(ptr_brep, tolerance, cleanUp);
      GC.KeepAlive(m_brep);
      return rc;
    }

    /// <summary>
    /// Merge adjacent edges to a specified edge recursively.
    /// A pair of adjacent edges in a Brep  are mergeable if the angle between them is less than tolerance and the valence of the shared vertex is 2.
    /// </summary>
    /// <param name="edgeIndex">>Index of edge to merge.</param>
    /// <param name="angleTolerance">The maximum allowable difference of angle in radian between adjacent edges that can be merged.</param>
    /// <returns>The number of edges merged.</returns>
    /// <since>6.23</since>
    public int MergeEdge(int edgeIndex, double angleTolerance)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      int rc = UnsafeNativeMethods.RHC_RhinoMergeAdjoiningEdges(ptr_brep, edgeIndex, angleTolerance);
      GC.KeepAlive(m_brep);
      return rc;
    }

    /// <summary>
    /// Merges all possible Brep edges. Edges across kinks cannot be merged.
    /// A pair of adjacent edges in a Brep  are mergeable if the angle between them is less than tolerance and the valence of the shared vertex is 2.
    /// </summary>
    /// <param name="angleTolerance">The maximum allowable difference of angle in radian between adjacent edges that can be merged.</param>
    /// <returns>The number of edges merged.</returns>
    /// <since>6.23</since>
    public int MergeAllEdges(double angleTolerance)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      int rc = UnsafeNativeMethods.RHC_RhinoMergeAllEdges(ptr_brep, angleTolerance);
      GC.KeepAlive(m_brep);
      return rc;
    }

    /// <summary>Splits the edge into G1 pieces.</summary>
    /// <param name="edgeIndex">Index of edge to test and split.</param>
    /// <param name="kinkToleranceRadians">The split tolerance in radians.</param>
    /// <returns>true if successful.</returns>
    /// <remarks>
    /// This function leaves deleted stuff in the brep.  Call Brep.Compact() to
    /// remove deleted stuff.
    /// </remarks>
    /// <since>5.0</since>
    public bool SplitKinkyEdge(int edgeIndex, double kinkToleranceRadians)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_Brep_SplitKinkyEdge(ptr_brep, edgeIndex, kinkToleranceRadians);
      GC.KeepAlive(m_brep);
      return rc;
    }

    /// <summary>
    /// Splits an edge at the specified parameters.
    /// </summary>
    /// <param name="edgeIndex">The index of the edge to be addressed.</param>
    /// <param name="edgeParameters">The parameter along that edge.</param>
    /// <returns>
    /// Number of splits applied to the edge.
    /// </returns>
    /// <remarks>
    /// This function leaves deleted stuff in the brep.  Call Brep.Compact() to
    /// remove deleted stuff.
    /// </remarks>
    /// <since>5.0</since>
    public int SplitEdgeAtParameters(int edgeIndex, IEnumerable<double> edgeParameters)
    {
      List<double> t = new List<double>(edgeParameters);
      double[] t_array = t.ToArray();
      IntPtr ptr_brep = m_brep.NonConstPointer();
      int rc = UnsafeNativeMethods.ON_Brep_SplitEdgeAtParameters(ptr_brep, edgeIndex, t_array.Length, t_array);
      GC.KeepAlive(m_brep);
      return rc;
    }
#endif

    /// <summary>
    /// Create and add a new edge to this list
    /// </summary>
    /// <param name="curve3dIndex"></param>
    /// <returns></returns>
    /// <since>5.4</since>
    public BrepEdge Add(int curve3dIndex)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      int index = UnsafeNativeMethods.ON_Brep_NewEdge(ptr_brep, curve3dIndex);
      GC.KeepAlive(m_brep);
      if (index < 0)
        return null;
      return this[index]; // this way the BrepEdge is properly in the list
    }

    /// <summary>
    /// Create and add a new edge to this list
    /// </summary>
    /// <param name="startVertex"></param>
    /// <param name="endVertex"></param>
    /// <param name="curve3dIndex"></param>
    /// <param name="subDomain"></param>
    /// <param name="edgeTolerance"></param>
    /// <returns></returns>
    /// <since>5.4</since>
    public BrepEdge Add(BrepVertex startVertex, BrepVertex endVertex, int curve3dIndex, Interval subDomain, double edgeTolerance)
    {
      return Add(startVertex.VertexIndex, endVertex.VertexIndex, curve3dIndex, subDomain, edgeTolerance);
    }

    /// <summary>
    /// Create and add a new edge to this list
    /// </summary>
    /// <param name="startVertex"></param>
    /// <param name="endVertex"></param>
    /// <param name="curve3dIndex"></param>
    /// <param name="edgeTolerance"></param>
    /// <returns></returns>
    /// <since>5.4</since>
    public BrepEdge Add(BrepVertex startVertex, BrepVertex endVertex, int curve3dIndex, double edgeTolerance)
    {
      return Add(startVertex, endVertex, curve3dIndex, Interval.Unset, edgeTolerance);
    }

    /// <summary>
    /// Create and add a new edge to this list
    /// </summary>
    /// <param name="startVertexIndex"></param>
    /// <param name="endVertexIndex"></param>
    /// <param name="curve3dIndex"></param>
    /// <param name="subDomain"></param>
    /// <param name="edgeTolerance"></param>
    /// <returns></returns>
    /// <since>5.6</since>
    public BrepEdge Add(int startVertexIndex, int endVertexIndex, int curve3dIndex, Interval subDomain, double edgeTolerance)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      int index = UnsafeNativeMethods.ON_Brep_NewEdge2(ptr_brep, startVertexIndex, endVertexIndex, curve3dIndex, subDomain, edgeTolerance);
      GC.KeepAlive(m_brep);
      if (index < 0)
        return null;
      return this[index]; // this way the BrepEdge is properly in the list
    }

    /// <summary>
    /// Create and add a new edge to this list
    /// </summary>
    /// <param name="startVertexIndex"></param>
    /// <param name="endVertexIndex"></param>
    /// <param name="curve3dIndex"></param>
    /// <param name="edgeTolerance"></param>
    /// <returns></returns>
    /// <since>5.6</since>
    public BrepEdge Add(int startVertexIndex, int endVertexIndex, int curve3dIndex, double edgeTolerance)
    {
      return Add(startVertexIndex, endVertexIndex, curve3dIndex, Interval.Unset, edgeTolerance);
    }
    #endregion

    #region IEnumerable Implementation

    /// <summary>
    /// Gets the same enumerator as <see cref="GetEnumerator"/>.
    /// </summary>
    /// <returns>The enumerator.</returns>
    /// <since>5.0</since>
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
      return GetEnumerator();
    }

    /// <summary>
    /// Gets an enumerator that visits all edges.
    /// </summary>
    /// <returns>The enumerator.</returns>
    /// <since>5.0</since>
    public IEnumerator<BrepEdge> GetEnumerator()
    {
      return new Rhino.Collections.TableEnumerator<BrepEdgeList, BrepEdge>(this);
    }
    #endregion
  }

  /// <summary>
  /// Provides access to all the Trims in a Brep object
  /// </summary>
  public class BrepTrimList : IEnumerable<BrepTrim>, Rhino.Collections.IRhinoTable<BrepTrim>
  {
    readonly Brep m_brep;
    readonly BrepLoop m_breploop;
    #region constructors
    internal BrepTrimList(Brep ownerBrep)
    {
      m_brep = ownerBrep;
      m_breploop = null;
    }
    internal BrepTrimList(BrepLoop ownerLoop)
    {
      m_brep = ownerLoop.Brep;
      m_breploop = ownerLoop;
    }
    #endregion

    #region properties
    /// <summary>
    /// Gets the number of brep trims.
    /// </summary>
    /// <since>5.1</since>
    public int Count
    {
      get
      {
        if (m_breploop != null)
        {
          IntPtr const_ptr_loop = m_breploop.ConstPointer();
          int rc = UnsafeNativeMethods.ON_BrepLoop_TrimCount(const_ptr_loop);
          GC.KeepAlive(m_breploop);
          return rc;
        }
        IntPtr ptr_const_brep = m_brep.ConstPointer();
        int rc2 = UnsafeNativeMethods.ON_Brep_GetInt(ptr_const_brep, UnsafeNativeMethods.BrepInt.TrimCount);
        GC.KeepAlive(m_brep);
        return rc2;
      }
    }

    /// <summary>
    /// Gets the BrepTrim at the given index. 
    /// The index must be valid or an IndexOutOfRangeException will be thrown.
    /// </summary>
    /// <param name="index">Index of BrepTrim to access.</param>
    /// <exception cref="IndexOutOfRangeException">Thrown when the index is invalid.</exception>
    /// <returns>The BrepTrim at [index].</returns>
    public BrepTrim this[int index]
    {
      get
      {
        int count = Count;
        if (index < 0 || index >= count)
        {
          throw new IndexOutOfRangeException();
        }
        if (m_trims == null)
          m_trims = new List<BrepTrim>(count);
        int existing_list_count = m_trims.Count;

        IntPtr const_ptr_loop = IntPtr.Zero;
        if (m_breploop != null)
          const_ptr_loop = m_breploop.ConstPointer();

        for (int i = existing_list_count; i < count; i++)
        {
          int trim_index = i;
          if (const_ptr_loop != IntPtr.Zero)
            trim_index = UnsafeNativeMethods.ON_BrepLoop_TrimIndex(const_ptr_loop, i);
          m_trims.Add(new BrepTrim(trim_index, m_brep));
        }
        GC.KeepAlive(m_breploop);

        return m_trims[index];
      }
    }
    List<BrepTrim> m_trims; // = null; initialized to null by runtime
    #endregion

    #region methods
    /// <summary>
    /// Add a new trim that will be part of an inner, outer, or slit loop
    /// to the brep.
    /// </summary>
    /// <param name="curve2dIndex">index of 2d trimming curve</param>
    /// <returns>New Trim</returns>
    /// <remarks>
    /// You should set the trim's Tolerance, TrimType, and IsoStatus values.
    /// In general, you should try to use the
    /// Add( edge, bRev3d, loop, c2i ) version of NewTrim.
    /// If you want to add a singular trim, use AddSingularTrim.
    /// If you want to add a curve-on-surface trim, use AddCurveOnFace.
    /// If you want to add a point-on-surface trim, use AddPointOnFace.
    /// </remarks>
    /// <since>5.4</since>
    public BrepTrim Add(int curve2dIndex)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      int index = UnsafeNativeMethods.ON_Brep_NewTrim(ptr_brep, curve2dIndex);
      GC.KeepAlive(m_brep);
      return index < 0 ? null : this[index]; // this way the BrepTrim is properly in the list
    }

    /// <summary>
    /// Add a new trim that will be part of an inner, outer, or slit loop
    /// to the brep
    /// </summary>
    /// <param name="rev3d">
    /// true if the edge and trim have opposite directions
    /// </param>
    /// <param name="loop">trim is appended to this loop</param>
    /// <param name="curve2dIndex">index of 2d trimming curve</param>
    /// <returns>new trim</returns>
    /// <since>5.4</since>
    public BrepTrim Add(bool rev3d, BrepLoop loop, int curve2dIndex)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      int index = UnsafeNativeMethods.ON_Brep_NewTrim2(ptr_brep, rev3d, loop.LoopIndex, curve2dIndex);
      GC.KeepAlive(m_brep);
      return index < 0 ? null : this[index]; // this way the BrepTrim is properly in the list 
    }

    /// <summary>
    /// Add a new trim that will be part of an inner, outer, or slit loop
    /// to the brep
    /// </summary>
    /// <param name="rev3d">
    /// true if the edge and trim have opposite directions
    /// </param>
    /// <param name="edge">3d edge associated with this trim</param>
    /// <param name="curve2dIndex">index of 2d trimming curve</param>
    /// <returns>new trim</returns>
    /// <since>5.4</since>
    public BrepTrim Add(bool rev3d, BrepEdge edge, int curve2dIndex)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      int index = UnsafeNativeMethods.ON_Brep_NewTrim3(ptr_brep, rev3d, edge.EdgeIndex, curve2dIndex);
      GC.KeepAlive(m_brep);
      return index < 0 ? null : this[index]; // this way the BrepTrim is properly in the list 
    }

    /// <summary>
    /// Add a new trim that will be part of an inner, outer, or slit loop
    /// to the brep.
    /// </summary>
    /// <param name="edge">3d edge associated with this trim</param>
    /// <param name="rev3d">
    /// true if the edge and trim have opposite directions
    /// </param>
    /// <param name="loop">trim is appended to this loop</param>
    /// <param name="curve2dIndex">index of 2d trimming curve</param>
    /// <returns>new trim</returns>
    /// <since>5.4</since>
    public BrepTrim Add(BrepEdge edge, bool rev3d, BrepLoop loop, int curve2dIndex)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      int index = UnsafeNativeMethods.ON_Brep_NewTrim4(ptr_brep, edge.EdgeIndex, rev3d, loop.LoopIndex, curve2dIndex);
      GC.KeepAlive(m_brep);
      return index < 0 ? null : this[index]; // this way the BrepTrim is properly in the list 
    }

    /// <summary> Add a new singular trim to the brep. </summary>
    /// <param name="vertex">vertex along collapsed surface edge</param>
    /// <param name="loop">trim is appended to this loop</param>
    /// <param name="iso"></param>
    /// <param name="curve2dIndex">index of 2d trimming curve</param>
    /// <returns>new trim</returns>
    /// <since>5.4</since>
    public BrepTrim AddSingularTrim(BrepVertex vertex, BrepLoop loop, IsoStatus iso, int curve2dIndex)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      int index = UnsafeNativeMethods.ON_Brep_NewSingularTrim(ptr_brep, vertex.VertexIndex, loop.LoopIndex, (int)iso, curve2dIndex);
      GC.KeepAlive(m_brep);
      return index < 0 ? null : this[index]; // this way the BrepTrim is properly in the list 
    }

    /// <summary>Add a new curve on face to the brep</summary>
    /// <param name="face">face that curve lies on</param>
    /// <param name="edge">3d edge associated with this curve on surface</param>
    /// <param name="rev3d">
    /// true if the 3d edge and the 2d parameter space curve have opposite directions.
    /// </param>
    /// <param name="curve2dIndex">index of 2d curve in face's parameter space</param>
    /// <returns>new trim that represents the curve on surface</returns>
    /// <remarks>
    /// You should set the trim's tolerance and iso values.
    /// </remarks>
    /// <since>5.4</since>
    public BrepTrim AddCurveOnFace(BrepFace face, BrepEdge edge, bool rev3d, int curve2dIndex)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      int index = UnsafeNativeMethods.ON_Brep_NewCurveOnFace(ptr_brep, face.FaceIndex, edge.EdgeIndex, rev3d, curve2dIndex);
      GC.KeepAlive(m_brep);
      return index < 0 ? null : this[index]; // this way the BrepTrim is properly in the list 
    }

    /// <summary>
    /// Matches the endpoints of all trims in the Brep.
    /// </summary>
    /// <returns>true if any trim's 2d curve is changed, false otherwise.</returns>
    /// <since>6.19</since>
    public bool MatchEnds()
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_Brep_MatchTrimEnds1(ptr_brep);
      GC.KeepAlive(m_brep);
      return rc;
    }

    /// <summary>
    /// Match the endpoints of a trim to the next and previous trim.
    /// </summary>
    /// <param name="trimIndex"></param>
    /// <returns>true if any trim's 2d curve is changed, false otherwise.</returns>
    /// <since>6.19</since>
    public bool MatchEnds(int trimIndex)
    {
      if (trimIndex < 0 || trimIndex > m_brep.Trims.Count)
        throw new IndexOutOfRangeException(nameof(trimIndex));
      IntPtr ptr_brep = m_brep.NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_Brep_MatchTrimEnds2(ptr_brep, trimIndex);
      GC.KeepAlive(m_brep);
      return rc;
    }

    /// <summary>
    /// Match the end of a trim to the start of the next trim.
    /// </summary>
    /// <param name="trim0">The Brep trim.</param>
    /// <param name="trim1">Brep trim that comes immediately after trim0 in the same loop.</param>
    /// <returns>true if either trim's 2d curve is changed, false otherwise.</returns>
    /// <since>6.19</since>
    public bool MatchEnds(BrepTrim trim0, BrepTrim trim1)
    {
      if (null == trim0)
        throw new NullReferenceException(nameof(trim0));
      if (null == trim1)
        throw new NullReferenceException(nameof(trim1));
      IntPtr ptr_brep = m_brep.NonConstPointer();
      IntPtr ptr_trim0 = trim0.NonConstPointer();
      IntPtr ptr_trim1 = trim1.NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_Brep_MatchTrimEnds3(ptr_brep, ptr_trim0, ptr_trim1);
      GC.KeepAlive(trim0);
      GC.KeepAlive(trim1);
      GC.KeepAlive(m_brep);
      return rc;
    }

    /// <summary>
    /// Match the endpoints of all trims in a loop.
    /// </summary>
    /// <param name="loop">The Brep loop.</param>
    /// <returns>true if any trim's 2d curve is changed, false otherwise.</returns>
    /// <since>6.19</since>
    public bool MatchEnds(BrepLoop loop)
    {
      if (null == loop)
        throw new NullReferenceException(nameof(loop));
      IntPtr ptr_brep = m_brep.NonConstPointer();
      IntPtr ptr_loop = loop.NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_Brep_MatchTrimEnds4(ptr_brep, ptr_loop);
      GC.KeepAlive(loop);
      GC.KeepAlive(m_brep);
      return rc;
    }

    #endregion

    #region IEnumerable Implementation

    /// <summary>
    /// Gets the same enumerator as <see cref="GetEnumerator"/>.
    /// </summary>
    /// <returns>The enumerator.</returns>
    /// <since>5.1</since>
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
      return GetEnumerator();
    }

    /// <summary>
    /// Gets an enumerator that visits all edges.
    /// </summary>
    /// <returns>The enumerator.</returns>
    /// <since>5.1</since>
    public IEnumerator<BrepTrim> GetEnumerator()
    {
      return new Rhino.Collections.TableEnumerator<BrepTrimList, BrepTrim>(this);
    }
    #endregion
  }

  /// <summary>
  /// Provides access to all the Loops in a Brep object.
  /// </summary>
  public class BrepLoopList : IEnumerable<BrepLoop>, Rhino.Collections.IRhinoTable<BrepLoop>
  {
    readonly Brep m_brep;
    readonly BrepFace m_brepface;

    #region constructors
    internal BrepLoopList(Brep ownerBrep)
    {
      m_brep = ownerBrep;
      m_brepface = null;
    }
    internal BrepLoopList(BrepFace ownerFace)
    {
      m_brep = ownerFace.m_brep;
      m_brepface = ownerFace;
    }
    #endregion

    #region properties
    /// <summary>
    /// Gets the number of brep loops.
    /// </summary>
    /// <since>5.0</since>
    public int Count
    {
      get
      {
        if (m_brepface != null)
        {
          IntPtr const_ptr_face = m_brepface.ConstPointer();
          return UnsafeNativeMethods.ON_BrepFace_LoopCount(const_ptr_face);
        }
        IntPtr ptr_const_brep = m_brep.ConstPointer();
        int rc = UnsafeNativeMethods.ON_Brep_GetInt(ptr_const_brep, UnsafeNativeMethods.BrepInt.LoopCount);
        GC.KeepAlive(m_brep);
        return rc;
      }
    }

    /// <summary>
    /// Gets the BrepLoop at the given index. 
    /// The index must be valid or an IndexOutOfRangeException will be thrown.
    /// </summary>
    /// <param name="index">Index of BrepLoop to access.</param>
    /// <exception cref="IndexOutOfRangeException">Thrown when the index is invalid.</exception>
    /// <returns>The BrepLoop at [index].</returns>
    public BrepLoop this[int index]
    {
      get
      {
        int count = Count;
        if (index < 0 || index >= count)
        {
          throw new IndexOutOfRangeException();
        }
        if (m_loops == null)
          m_loops = new List<BrepLoop>(count);
        int existing_list_count = m_loops.Count;

        IntPtr const_ptr_face = IntPtr.Zero;
        if (m_brepface != null)
          const_ptr_face = m_brepface.ConstPointer();

        for (int i = existing_list_count; i < count; i++)
        {
          int loop_index = i;
          if (const_ptr_face != IntPtr.Zero)
            loop_index = UnsafeNativeMethods.ON_BrepFace_LoopIndex(const_ptr_face, i);
          m_loops.Add(new BrepLoop(loop_index, m_brep));
        }
        GC.KeepAlive(m_brepface);

        return m_loops[index];
      }
    }
    List<BrepLoop> m_loops; // = null; initialized to null by runtime
    #endregion

    #region methods
    /// <summary>
    /// Create a new empty boundary loop. The new loop will not be part of a face and
    /// will not include any trim curves.
    /// </summary>
    /// <param name="loopType"></param>
    /// <returns></returns>
    /// <since>5.4</since>
    public BrepLoop Add(BrepLoopType loopType)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      int index = UnsafeNativeMethods.ON_Brep_NewLoop(ptr_brep, (int)loopType, -1);
      GC.KeepAlive(m_brep);
      return index < 0 ? null : this[index];
    }

    /// <summary>
    /// Create a new boundary loop on a face.  After you get this
    /// BrepLoop, you still need to create the vertices, edges, 
    /// and trims that define the loop.
    /// </summary>
    /// <param name="loopType"></param>
    /// <param name="face"></param>
    /// <returns>New loop that needs to be filled in</returns>
    /// <since>5.4</since>
    public BrepLoop Add(BrepLoopType loopType, BrepFace face)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      int faceindex = face.FaceIndex;
      int index = UnsafeNativeMethods.ON_Brep_NewLoop(ptr_brep, (int)loopType, faceindex);
      GC.KeepAlive(m_brep);
      return index < 0 ? null : this[index];
    }

    /// <summary>
    /// Create a new outer boundary loop that runs along the sides
    /// of the face's surface.  All the necessary trims, edges,
    /// and vertices are created and added to the brep.
    /// </summary>
    /// <param name="faceIndex">
    /// index of face that needs an outer boundary
    /// that runs along the sides of its surface.
    /// </param>
    /// <returns>New outer boundary loop that is complete.</returns>
    /// <since>5.4</since>
    public BrepLoop AddOuterLoop(int faceIndex)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      int index = UnsafeNativeMethods.ON_Brep_NewOuterLoop(ptr_brep, faceIndex);
      GC.KeepAlive(m_brep);
      return index < 0 ? null : this[index];
    }

    /// <summary>
    /// Add a planar trimming loop to a planar face
    /// </summary>
    /// <param name="faceIndex">
    /// index of planar face.  The underlying surface must be a PlaneSurface
    /// </param>
    /// <param name="loopType">
    /// type of loop to add.  If loopType is Unknown, then the loop direction
    /// is tested and the new loops type will be set to Outer or Inner.
    /// If the loopType is Outer, then the direction of the new loop is tested
    /// and flipped if it is clockwise. If the loopType is Inner, then the
    /// direction of the new loop is tested and flipped if it is counter-clockwise.
    /// </param>
    /// <param name="boundaryCurves">
    /// list of 3d curves that form a simple (no self intersections) closed
    /// curve.  These curves define the 3d edge geometry and should be near
    /// the planar surface.
    /// </param>
    /// <returns>new loop if successful</returns>
    /// <since>5.4</since>
    public BrepLoop AddPlanarFaceLoop(int faceIndex, BrepLoopType loopType, IEnumerable<Curve> boundaryCurves)
    {
      IntPtr ptr_brep = m_brep.NonConstPointer();
      using (var crvs = new SimpleArrayCurvePointer(boundaryCurves))
      {
        IntPtr const_ptr_curves = crvs.ConstPointer();
        int index = UnsafeNativeMethods.ON_Brep_NewPlanarFaceLoop(ptr_brep, faceIndex, (int)loopType, const_ptr_curves);
        GC.KeepAlive(boundaryCurves);
        GC.KeepAlive(m_brep);
        return index < 0 ? null : this[index];
      }
    }
    #endregion

    #region IEnumerable Implementation

    /// <summary>
    /// Gets the same enumerator as <see cref="GetEnumerator"/>.
    /// </summary>
    /// <returns>The enumerator.</returns>
    /// <since>5.0</since>
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
      return GetEnumerator();
    }

    /// <summary>
    /// Gets an enumerator that visits all edges.
    /// </summary>
    /// <returns>The enumerator.</returns>
    /// <since>5.0</since>
    public IEnumerator<BrepLoop> GetEnumerator()
    {
      return new Rhino.Collections.TableEnumerator<BrepLoopList, BrepLoop>(this);
    }
    #endregion
  }
}
