using System;
using System.Runtime.Serialization;

namespace Rhino.Geometry
{
  /// <summary>
  /// Represents a surface of revolution.
  /// <para>Revolutions can be incomplete (they can form arcs).</para>
  /// </summary>
  [Serializable]
  public class RevSurface : Surface
  {
    #region public properties

    /// <summary>
    /// Gets the revolute curve.
    /// </summary>
    /// <since>6.0</since>
    public Curve Curve
    {
      get
      {
        IntPtr const_ptr_this = ConstPointer();
        IntPtr const_ptr_curve = UnsafeNativeMethods.ON_RevSurface_Curve(const_ptr_this);
        GC.KeepAlive(this);
        CurveHolder ch = new CurveHolder(this);
        return GeometryBase.CreateGeometryHelper(const_ptr_curve, ch) as Curve;
      }
    }

    /// <summary>
    /// Gets the axis of revolution.
    /// </summary>
    /// <since>6.0</since>
    public Line Axis
    {
      get
      {
        IntPtr const_ptr_this = ConstPointer();
        var rc = new Line();
        UnsafeNativeMethods.ON_RevSurface_Axis(const_ptr_this, ref rc);
        GC.KeepAlive(this);
        return rc;
      }
    }

    /// <summary>
    /// Gets the start and end angles of revolution in radians. 
    /// The interval angle must be increasing and satisfy 
    /// RhinoMath.ZeroTolerance &lt; Angle.Length&lt;= 2.0 * System.Math.PI.
    /// </summary>
    /// <since>6.0</since>
    public Interval Angle
    {
      get
      {
        IntPtr const_ptr_this = ConstPointer();
        var rc = new Interval();
        UnsafeNativeMethods.ON_RevSurface_Angle(const_ptr_this, ref rc);
        GC.KeepAlive(this);
        return rc;
      }
    }

    /// <summary>
    /// Interval specifies the parameterization for the angular parameter.
    /// Interval must be an increasing interval.
    /// The parameter Interval[0] corresponds to Angle[0] and 
    /// the parameter Interval[1] corresponds to Angle[1].
    /// </summary>
    /// <since>8.4</since>
    public Interval Interval
    {
      get
      {
        IntPtr const_ptr_this = ConstPointer();
        Interval rc = new Interval();
        UnsafeNativeMethods.ON_RevSurface_Interval(const_ptr_this, ref rc);
        GC.KeepAlive(this);
        return rc;
      }
    }

    /// <summary>
    /// If false, the "u" parameter is the angle parameter and the "v" parameter is the curve parameter.  
    /// If true, the "u" parameter is the curve parameter and the "v" parameter is the angle parameter.  
    /// </summary>
    /// <since>8.4</since>
    public bool IsTransposed
    {
      get
      {
        IntPtr const_ptr_this = ConstPointer();
        bool rc = UnsafeNativeMethods.ON_RevSurface_IsTransposed(const_ptr_this);
        GC.KeepAlive(this);
        return rc;
      }
    }

    /// <summary>
    /// Detemines if the axis of revolution and the curve are co-planar.
    /// </summary>
    /// <returns>
    /// true if the axis of revolution and the curve are co-planar, false otherwise.
    /// </returns>
    /// <since>9.0</since>
    public bool AxisAndCurveCoplanar()
    {
      IntPtr const_ptr_this = ConstPointer();
      return UnsafeNativeMethods.ON_RevSurface_AxisAndCurveCoplanar(const_ptr_this);
    }

    /// <summary>
    /// Gets the arc swept by the point on the revolute curve at a given curve parameter.
    /// </summary>
    /// <param name="curveParameter">A parameter on the revolute curve.</param>
    /// <returns>
    /// The arc, which has zero radius if the point is on the axis of revolution,
    /// or <see cref="Arc.Unset"/> on failure.
    /// </returns>
    /// <since>9.2</since>
    public Arc IsoArc(double curveParameter)
    {
      IntPtr const_ptr_this = ConstPointer();
      Arc rc = Arc.Unset;
      UnsafeNativeMethods.ON_RevSurface_IsoArc(const_ptr_this, curveParameter, ref rc);
      GC.KeepAlive(this);
      return rc;
    }

    #endregion

    #region static create functions

    /// <summary>
    /// Constructs a new surface of revolution from a generatrix curve and an axis.
    /// <para>This overload accepts a slice start and end angles.</para>
    /// </summary>
    /// <param name="revoluteCurve">A generatrix.</param>
    /// <param name="axisOfRevolution">An axis.</param>
    /// <param name="startAngleRadians">An angle in radians for the start.</param>
    /// <param name="endAngleRadians">An angle in radians for the end.</param>
    /// <returns>A new surface of revolution, or null if any of the inputs is invalid or on error.</returns>
    /// <since>5.0</since>
    public static RevSurface Create(Curve revoluteCurve, Line axisOfRevolution, double startAngleRadians, double endAngleRadians)
    {
      IntPtr pConstCurve = revoluteCurve.ConstPointer();
      IntPtr pRevSurface = UnsafeNativeMethods.ON_RevSurface_Create(pConstCurve, ref axisOfRevolution, startAngleRadians, endAngleRadians);
      if (IntPtr.Zero == pRevSurface)
        return null;
      GC.KeepAlive(revoluteCurve);
      return new RevSurface(pRevSurface, null);
    }

    /// <summary>
    /// Constructs a new surface of revolution from a generatrix curve and an axis.
    /// </summary>
    /// <param name="revoluteCurve">A generatrix.</param>
    /// <param name="axisOfRevolution">An axis.</param>
    /// <returns>A new surface of revolution, or null if any of the inputs is invalid or on error.</returns>
    /// <example>
    /// <code source='examples\vbnet\ex_addtruncatedcone.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_addtruncatedcone.cs' lang='cs'/>
    /// <code source='examples\py\ex_addtruncatedcone.py' lang='py'/>
    /// </example>
    /// <since>5.0</since>
    public static RevSurface Create(Curve revoluteCurve, Line axisOfRevolution)
    {
      return Create(revoluteCurve, axisOfRevolution, 0, 2.0 * Math.PI);
    }

    /// <summary>
    /// Constructs a new surface of revolution from a generatrix line and an axis.
    /// <para>This overload accepts a slice start and end angles.</para>
    /// <para>Results can be (truncated) cones, cylinders and circular hyperboloids, or can fail.</para>
    /// </summary>
    /// <param name="revoluteLine">A generatrix.</param>
    /// <param name="axisOfRevolution">An axis.</param>
    /// <param name="startAngleRadians">An angle in radians for the start.</param>
    /// <param name="endAngleRadians">An angle in radians for the end.</param>
    /// <returns>A new surface of revolution, or null if any of the inputs is invalid or on error.</returns>
    /// <since>5.0</since>
    public static RevSurface Create(Line revoluteLine, Line axisOfRevolution, double startAngleRadians, double endAngleRadians)
    {
      using (LineCurve lc = new LineCurve(revoluteLine))
      {
        return Create(lc, axisOfRevolution, startAngleRadians, endAngleRadians);
      }
    }

    /// <summary>
    /// Constructs a new surface of revolution from a generatrix line and an axis.
    /// <para>If the operation succeeds, results can be (truncated) cones, cylinders and circular hyperboloids.</para>
    /// </summary>
    /// <param name="revoluteLine">A generatrix.</param>
    /// <param name="axisOfRevolution">An axis.</param>
    /// <returns>A new surface of revolution, or null if any of the inputs is invalid or on error.</returns>
    /// <since>5.0</since>
    public static RevSurface Create(Line revoluteLine, Line axisOfRevolution)
    {
      return Create(revoluteLine, axisOfRevolution, 0, 2.0 * Math.PI);
    }

    /// <summary>
    /// Constructs a new surface of revolution from a generatrix polyline and an axis.
    /// <para>This overload accepts a slice start and end angles.</para>
    /// </summary>
    /// <param name="revolutePolyline">A generatrix.</param>
    /// <param name="axisOfRevolution">An axis.</param>
    /// <param name="startAngleRadians">An angle in radians for the start.</param>
    /// <param name="endAngleRadians">An angle in radians for the end.</param>
    /// <returns>A new surface of revolution, or null if any of the inputs is invalid or on error.</returns>
    /// <since>5.0</since>
    public static RevSurface Create(Polyline revolutePolyline, Line axisOfRevolution, double startAngleRadians, double endAngleRadians)
    {
      using (PolylineCurve plc = new PolylineCurve(revolutePolyline))
      {
        return Create(plc, axisOfRevolution, startAngleRadians, endAngleRadians);
      }
    }

    /// <summary>
    /// Constructs a new surface of revolution from a generatrix polyline and an axis.
    /// </summary>
    /// <param name="revolutePolyline">A generatrix.</param>
    /// <param name="axisOfRevolution">An axis.</param>
    /// <returns>A new surface of revolution, or null if any of the inputs is invalid or on error.</returns>
    /// <since>5.0</since>
    public static RevSurface Create(Polyline revolutePolyline, Line axisOfRevolution)
    {
      return Create(revolutePolyline, axisOfRevolution, 0, 2.0 * Math.PI);
    }

    /// <summary>
    /// Constructs a new surface of revolution from the values of a cone.
    /// </summary>
    /// <param name="cone">A cone.</param>
    /// <returns>A new surface of revolution, or null if any of the inputs is invalid or on error.</returns>
    /// <since>5.0</since>
    public static RevSurface CreateFromCone(Cone cone)
    {
      IntPtr pRevSurface = UnsafeNativeMethods.ON_Cone_RevSurfaceForm(ref cone);
      if (IntPtr.Zero == pRevSurface)
        return null;
      return new RevSurface(pRevSurface, null);
    }

    /// <summary>
    /// Constructs a new surface of revolution from the values of a cylinder.
    /// </summary>
    /// <param name="cylinder">A cylinder.</param>
    /// <returns>A new surface of revolution, or null if any of the inputs is invalid or on error.</returns>
    /// <since>5.0</since>
    public static RevSurface CreateFromCylinder(Cylinder cylinder)
    {
      IntPtr pRevSurface = UnsafeNativeMethods.ON_Cylinder_RevSurfaceForm(ref cylinder);
      if (IntPtr.Zero == pRevSurface)
        return null;
      return new RevSurface(pRevSurface, null);
    }

    /// <summary>
    /// Constructs a new surface of revolution from the values of a sphere.
    /// </summary>
    /// <param name="sphere">A sphere.</param>
    /// <returns>A new surface of revolution, or null if any of the inputs is invalid or on error.</returns>
    /// <since>5.0</since>
    public static RevSurface CreateFromSphere(Sphere sphere)
    {
      IntPtr pRevSurface = UnsafeNativeMethods.ON_Sphere_RevSurfaceForm(ref sphere);
      if (IntPtr.Zero == pRevSurface)
        return null;
      return new RevSurface(pRevSurface, null);
    }

    /// <summary>
    /// Constructs a new surface of revolution from the values of a torus.
    /// </summary>
    /// <param name="torus">A torus.</param>
    /// <returns>A new surface of revolution, or null if any of the inputs is invalid or on error.</returns>
    /// <since>5.0</since>
    public static RevSurface CreateFromTorus(Torus torus)
    {
      IntPtr pRevSurface = UnsafeNativeMethods.ON_Torus_RevSurfaceForm(ref torus);
      if (IntPtr.Zero == pRevSurface)
        return null;
      return new RevSurface(pRevSurface, null);
    }
    #endregion

    #region constructors
    internal RevSurface(IntPtr ptr, object parent)
      : base(ptr, parent)
    { }

    /// <summary>
    /// Protected constructor for internal use.
    /// </summary>
    /// <param name="info">Serialization data.</param>
    /// <param name="context">Serialization stream.</param>
    protected RevSurface(SerializationInfo info, StreamingContext context)
      : base (info, context)
    {
    }

    internal override GeometryBase DuplicateShallowHelper()
    {
      return new RevSurface(IntPtr.Zero, null);
    }
    #endregion

  }
}
