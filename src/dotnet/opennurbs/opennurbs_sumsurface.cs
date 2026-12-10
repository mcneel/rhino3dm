using System;
using System.Runtime.Serialization;
using Rhino.Runtime;

namespace Rhino.Geometry
{
  /// <summary>
  /// Represents a sum surface, or an extrusion of a curve along a curved path.
  /// </summary>
  [Serializable]
  public class SumSurface : Surface
  {
    /// <summary>
    /// Constructs a new sum surface by extruding a curve A along a path B.
    /// </summary>
    /// <param name="curveA">The curve used as extrusion profile.</param>
    /// <param name="curveB">The curve used as path.</param>
    /// <returns>A new sum surface on success; null on failure.</returns>
    /// <since>5.0</since>
    public static SumSurface Create(Curve curveA, Curve curveB)
    {
      IntPtr pConstCurveA = curveA.ConstPointer();
      IntPtr pConstCurveB = curveB.ConstPointer();
      IntPtr pSumSurface = UnsafeNativeMethods.ON_SumSurface_Create(pConstCurveA, pConstCurveB);
      if (IntPtr.Zero == pSumSurface)
        return null;
      Runtime.CommonObject.GcProtect(curveA, curveB);
      return new SumSurface(pSumSurface, null);
    }

    /// <summary>
    /// Constructs a new sum surface by extruding a curve in a specified direction.
    /// </summary>
    /// <param name="curve">The curve used as extrusion profile.</param>
    /// <param name="extrusionDirection">The extrusion vector (must be non-zero).</param>
    /// <returns>A new sum surface on success; null on failure.</returns>
    /// <since>7.18</since>
    public static SumSurface Create(Curve curve, Vector3d extrusionDirection)
    {
      IntPtr pConstCurve = curve.ConstPointer();
      IntPtr pSumSurface = UnsafeNativeMethods.ON_SumSurface_Create2(pConstCurve, extrusionDirection);
      if (IntPtr.Zero == pSumSurface)
        return null;
      GC.KeepAlive(curve);
      return new SumSurface(pSumSurface, null);
    }

    /// <summary>
    /// Gets one of the two curves that define the surface, where
    /// PointAt(u, v) = Curve(0).PointAt(u) + Curve(1).PointAt(v) + BasePoint.
    /// </summary>
    /// <param name="direction">0 for the curve in the u direction, 1 for the curve in the v direction.</param>
    /// <returns>The curve, or null if direction is not 0 or 1.</returns>
    /// <since>9.2</since>
    [ConstOperation]
    public Curve Curve(int direction)
    {
      if (0 != direction && 1 != direction)
        return null;
      IntPtr const_ptr_this = ConstPointer();
      IntPtr const_ptr_curve = UnsafeNativeMethods.ON_SumSurface_Curve(const_ptr_this, direction);
      GC.KeepAlive(this);
      if (IntPtr.Zero == const_ptr_curve)
        return null;
      CurveHolder ch = new CurveHolder(this, direction);
      return GeometryBase.CreateGeometryHelper(const_ptr_curve, ch) as Curve;
    }

    /// <summary>
    /// Gets the offset added to the sum of the two curves, where
    /// PointAt(u, v) = Curve(0).PointAt(u) + Curve(1).PointAt(v) + BasePoint.
    /// </summary>
    /// <since>9.2</since>
    public Vector3d BasePoint
    {
      get
      {
        IntPtr const_ptr_this = ConstPointer();
        Vector3d rc = Vector3d.Zero;
        UnsafeNativeMethods.ON_SumSurface_BasePoint(const_ptr_this, ref rc);
        GC.KeepAlive(this);
        return rc;
      }
    }

    internal SumSurface(IntPtr ptr, object parent)
      : base(ptr, parent)
    { }

    /// <summary>
    /// Protected constructor for internal use.
    /// </summary>
    /// <param name="info">Serialization data.</param>
    /// <param name="context">Serialization stream.</param>
    protected SumSurface(SerializationInfo info, StreamingContext context)
      : base (info, context)
    {
    }

    internal override GeometryBase DuplicateShallowHelper()
    {
      return new SumSurface(IntPtr.Zero, null);
    }
  }
}
