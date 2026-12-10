using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Rhino.DocObjects;
using Rhino.FileIO;
using Rhino.Runtime;
using Rhino.Runtime.InteropWrappers;

namespace Rhino.Geometry
{
  /// <summary>
  /// Provides a common base for most geometric classes. This class is abstract.
  /// </summary>
  [Serializable]
  public abstract class GeometryBase : Runtime.CommonObject
  {
    #region constructors / wrapped pointer manipulation
    GeometryBase m_shallow_parent;

    // make internal so outside DLLs can't directly subclass GeometryBase
    internal GeometryBase() { }

    /// <summary>
    /// Protected constructor for internal use.
    /// </summary>
    /// <param name="info">Serialization data.</param>
    /// <param name="context">Serialization stream.</param>
    protected GeometryBase(SerializationInfo info, StreamingContext context)
      :base(info, context)
    {
    }

    internal override IntPtr _InternalDuplicate(out bool applymempressure)
    {
      applymempressure = true;
      IntPtr const_ptr_this = ConstPointer();
      IntPtr rc = UnsafeNativeMethods.ON_Object_Duplicate(const_ptr_this);
      GC.KeepAlive(this);
      return rc;
    }

    internal override IntPtr _InternalGetConstPointer()
    {
      if (null != m_shallow_parent)
        return m_shallow_parent.ConstPointer();

#if RHINO_SDK
      ObjRef obj_ref = m__parent as ObjRef;
      if (null != obj_ref)
        return obj_ref.GetGeometryConstPointer(this);

      if (m__parent is HiddenLineDrawingObject hld_object)
        return hld_object.ConstGeometryPointer();

      RhinoObject parent_object = ParentRhinoObject();
      if (parent_object == null)
      {
        FileIO.File3dmObject fileobject = m__parent as FileIO.File3dmObject;
        if (null != fileobject)
          return fileobject.GetGeometryConstPointer();
      }

      uint serial_number = 0;
      IntPtr ptr_parent_rhinoobject = IntPtr.Zero;
      if (null != parent_object)
      {
        serial_number = parent_object.m_rhinoobject_serial_number;
        ptr_parent_rhinoobject = parent_object.m_pRhinoObject;
        if(IntPtr.Zero == ptr_parent_rhinoobject && 
           parent_object.m__parent != null &&
           parent_object.m__parent is ObjRef)
        {
          ObjRef objref = parent_object.m__parent as ObjRef;
          IntPtr constPtrObjRef = objref.ConstPointer();
          ptr_parent_rhinoobject = UnsafeNativeMethods.CRhinoObjRef_Object(constPtrObjRef);
        }
      }
      ComponentIndex ci = new ComponentIndex();
      // There are a few cases (like in ReplaceObject callback) where the parent
      // rhino object temporarily holds onto the CRhinoObject* because the object
      // is not officially in the document yet.
      if (ptr_parent_rhinoobject != IntPtr.Zero)
        return UnsafeNativeMethods.CRhinoObject_Geometry(ptr_parent_rhinoobject, ci);
      return UnsafeNativeMethods.CRhinoObject_Geometry2(serial_number, ci);
#else
      var fileobject = m__parent as Rhino.FileIO.File3dmObject;
      if (null != fileobject)
        return fileobject.GetGeometryConstPointer();
      return IntPtr.Zero;
#endif
    }

    internal override object _GetConstObjectParent()
    {
      if (!IsDocumentControlled)
        return null;
      if (null != m_shallow_parent)
        return m_shallow_parent;
      return base._GetConstObjectParent();
    }

    /// <summary>
    /// Is called when a non-constant operation occurs.
    /// </summary>
    protected override void OnSwitchToNonConst()
    {
      m_shallow_parent = null;
      base.OnSwitchToNonConst();
    }

    /// <summary>
    /// If true this object may not be modified. Any properties or functions that attempt
    /// to modify this object when it is set to "IsReadOnly" will throw a NotSupportedException.
    /// </summary>
    /// <since>5.0</since>
    public sealed override bool IsDocumentControlled
    {
      get
      {
        if (null != m_shallow_parent)
          return m_shallow_parent.IsDocumentControlled;
        return base.IsDocumentControlled;
      }
    }

    /// <summary>
    /// Constructs a light copy of this object. By "light", it is meant that the same
    /// underlying data is used until something is done to attempt to change it. For example,
    /// you could have a shallow copy of a very heavy mesh object and the same underlying
    /// data will be used when doing things like inspecting the number of faces on the mesh.
    /// If you modify the location of one of the mesh vertices, the shallow copy will create
    /// a full duplicate of the underlying mesh data and the shallow copy will become a
    /// deep copy.
    /// </summary>
    /// <returns>An object of the same type as this object.
    /// <para>This behavior is overridden by implementing classes.</para></returns>
    /// <since>5.0</since>
    public GeometryBase DuplicateShallow()
    {
      GeometryBase rc = DuplicateShallowHelper();
      if (null != rc)
        rc.m_shallow_parent = this;
      return rc;
    }
    internal virtual GeometryBase DuplicateShallowHelper()
    {
      return null;
    }

    /// <summary>
    /// Is this instance a 'shallow copy'. Shallow copies are no different
    /// than regular instances with the exception that they will convert to
    /// complete independent 'deep' copies if a non const operation is
    /// perform on the instance (something that mutates the internal data)
    /// </summary>
    /// <since>8.27</since>
    public bool IsShallowDuplicate
    {
      get { return m_shallow_parent != null; }
    }

    /// <summary>
    /// Constructs a deep (full) copy of this object.
    /// </summary>
    /// <returns>An object of the same type as this, with the same properties and behavior.</returns>
    /// <since>5.0</since>
    public virtual GeometryBase Duplicate()
    {
      IntPtr ptr = ConstPointer();
      IntPtr ptr_new_geometry = UnsafeNativeMethods.ON_Object_Duplicate(ptr);
      GC.KeepAlive(this);
      return CreateGeometryHelper(ptr_new_geometry, null);
    }

    internal GeometryBase(IntPtr raw_ptr, object parent, int subobjectIndex)
    {
      if (subobjectIndex >= 0 && parent == null)
      {
        throw new ArgumentException();
      }

      if (null == parent)
      {
        ConstructNonConstObject(raw_ptr);
      }
      else
      {
        ConstructConstObject(parent, subobjectIndex);
      }
    }

    internal static GeometryBase CreateGeometryHelper(IntPtr pGeometry, object parent)
    {
      return CreateGeometryHelper(pGeometry, parent, -1);
    }

    internal static GeometryBase CreateGeometryHelper(IntPtr pGeometry, object parent, int subobjectIndex)
    {
      if (IntPtr.Zero == pGeometry)
        return null;

      var type = UnsafeNativeMethods.ON_Geometry_GetGeometryType(pGeometry);
      if (type < 0)
        return null;

      switch (type)
      {
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_Curve: //1
          return new Curve(pGeometry, parent, subobjectIndex);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_NurbsCurve: //2
          return new NurbsCurve(pGeometry, parent, subobjectIndex);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_PolyCurve: // 3
          return new PolyCurve(pGeometry, parent, subobjectIndex);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_PolylineCurve: //4
          return new PolylineCurve(pGeometry, parent, subobjectIndex);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_ArcCurve: //5
          return new ArcCurve(pGeometry, parent, subobjectIndex);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_LineCurve: //6
          return new LineCurve(pGeometry, parent, subobjectIndex);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_Mesh: //7
          return new Mesh(pGeometry, parent);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_Point: //8
          return new Point(pGeometry, parent);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_TextDot: //9
          return new TextDot(pGeometry, parent);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_Surface: //10
          return new Surface(pGeometry, parent);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_Brep: //11
          return new Brep(pGeometry, parent);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_NurbsSurface: //12
          return new NurbsSurface(pGeometry, parent);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_RevSurface: //13
          return new RevSurface(pGeometry, parent);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_PlaneSurface: //14
          return new PlaneSurface(pGeometry, parent);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_ClippingPlaneSurface: //15
          return new ClippingPlaneSurface(pGeometry, parent);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_Hatch: // 17
          return new Hatch(pGeometry, parent);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_SumSurface: //19
          return new SumSurface(pGeometry, parent);
#pragma warning disable CA2000 // The returned component keeps the brep alive.
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_BrepFace: //20
          {
            int faceindex = -1;
            IntPtr ptr_brep = UnsafeNativeMethods.ON_BrepSubItem_Brep(pGeometry, ref faceindex);
            if (ptr_brep != IntPtr.Zero && faceindex >= 0)
            {
              Brep b = new Brep(ptr_brep, parent);
              return b.Faces[faceindex];  //This object has a back pointer to Brep
            }
          }
          break;
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_BrepEdge: // 21
          {
            int edgeindex = -1;
            IntPtr ptr_brep = UnsafeNativeMethods.ON_BrepSubItem_Brep(pGeometry, ref edgeindex);
            if (ptr_brep != IntPtr.Zero && edgeindex >= 0)
            {
              Brep b = new Brep(ptr_brep, parent);
              return b.Edges[edgeindex];//This object has a back pointer to Brep
            }
          }
          break;
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_BrepLoop: //35
          {
            int loopindex = -1;
            IntPtr ptr_brep = UnsafeNativeMethods.ON_BrepSubItem_Brep(pGeometry, ref loopindex);
            if (ptr_brep != IntPtr.Zero && loopindex >= 0)
            {
              Brep b = new Brep(ptr_brep, parent);
              return b.Loops[loopindex];//This object has a back pointer to Brep
            }
          }
          break;
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_BrepTrim: // 36
          {
            int trimindex = -1;
            IntPtr ptr_brep = UnsafeNativeMethods.ON_BrepSubItem_Brep(pGeometry, ref trimindex);
            if (ptr_brep != IntPtr.Zero && trimindex >= 0)
            {
              Brep b = new Brep(ptr_brep, parent);
              return b.Trims[trimindex];//This object has a back pointer to Brep
            }
          }
          break;
#pragma warning restore CA2000
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_InstanceReference: // 23
          return new InstanceReferenceGeometry(pGeometry, parent);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_Extrusion: //24
          return new Extrusion(pGeometry, parent);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_PointCloud: // 26
          return new PointCloud(pGeometry, parent);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_DetailView: // 27
          return new DetailView(pGeometry, parent);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_Light: //32
          return new Light(pGeometry, parent);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_PointGrid: //33
          return new Point3dGrid(pGeometry, parent);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_MorphControl: //34
          return new MorphControl(pGeometry, parent);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_Leader: // 38
          return new Leader(pGeometry, parent);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_SubD: // 39
          return new SubD(pGeometry, parent);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_DimLinear: //40
          return new LinearDimension(pGeometry, parent);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_DimAngular: //41
          return new AngularDimension(pGeometry, parent);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_DimRadial: //42
          return new RadialDimension(pGeometry, parent);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_DimOrdinate: //43
          return new OrdinateDimension(pGeometry, parent);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_Centermark: //44
          return new Centermark(pGeometry, parent);
        case UnsafeNativeMethods.OnGeometryTypeConsts.ON_Text: //45
          return new TextEntity(pGeometry, parent);
        default:
          return new UnknownGeometry(pGeometry, parent, subobjectIndex);
      }

      return null;
    }

    #endregion

    /// <summary>
    /// Useful for switch statements that need to differentiate between
    /// basic object types like points, curves, surfaces, and so on.
    /// </summary>
    /// <since>5.0</since>
    [CLSCompliant(false)]
    public ObjectType ObjectType
    {
      get
      {
        IntPtr ptr = ConstPointer();
        uint rc = UnsafeNativeMethods.ON_Object_ObjectType(ptr);
        GC.KeepAlive(this);
        return (ObjectType)rc;
      }
    }

    #region Transforms
    /// <summary>
    /// Transforms the geometry. If the input Transform has a SimilarityType of
    /// OrientationReversing, you may want to consider flipping the transformed
    /// geometry after calling this function when it makes sense. For example,
    /// you may want to call Flip() on a Brep after transforming it.
    /// </summary>
    /// <param name="xform">
    /// Transformation to apply to geometry.
    /// </param>
    /// <returns>true if geometry successfully transformed.</returns>
    /// <since>5.0</since>
    public bool Transform(Transform xform)
    {
      if (xform.IsIdentity)
        return true;

      IntPtr ptr = NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_Geometry_Transform(ptr, ref xform);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>Translates the object along the specified vector.</summary>
    /// <param name="translationVector">A moving vector.</param>
    /// <returns>true if geometry successfully translated.</returns>
    /// <since>5.0</since>
    public bool Translate(Vector3d translationVector)
    {
      IntPtr ptr = NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_Geometry_Translate(ptr, translationVector);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>Translates the object along the specified vector.</summary>
    /// <param name="x">The X component.</param>
    /// <param name="y">The Y component.</param>
    /// <param name="z">The Z component.</param>
    /// <returns>true if geometry successfully translated.</returns>
    /// <since>5.0</since>
    public bool Translate(double x, double y, double z)
    {
      Vector3d t = new Vector3d(x, y, z);
      return Translate(t);
    }

    /// <summary>
    /// Scales the object by the specified factor. The scale is centered at the origin.
    /// </summary>
    /// <param name="scaleFactor">The uniform scaling factor.</param>
    /// <returns>true if geometry successfully scaled.</returns>
    /// <since>5.0</since>
    public bool Scale(double scaleFactor)
    {
      IntPtr ptr = NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_Geometry_Scale(ptr, scaleFactor);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// Rotates the object about the specified axis. A positive rotation 
    /// angle results in a counter-clockwise rotation about the axis (right hand rule).
    /// </summary>
    /// <param name="angleRadians">Angle of rotation in radians.</param>
    /// <param name="rotationAxis">Direction of the axis of rotation.</param>
    /// <param name="rotationCenter">Point on the axis of rotation.</param>
    /// <returns>true if geometry successfully rotated.</returns>
    /// <since>5.0</since>
    public bool Rotate(double angleRadians, Vector3d rotationAxis, Point3d rotationCenter)
    {
      IntPtr ptr = NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_Geometry_Rotate(ptr, angleRadians, rotationAxis, rotationCenter);
      GC.KeepAlive(this);
      return rc;
    }
    #endregion

    /// <summary>
    /// Computes an estimate of the number of bytes that this object is using in memory.
    /// </summary>
    /// <returns>An estimated memory footprint.</returns>
    /// <since>5.0</since>
    [CLSCompliant(false)]
    [ConstOperation]
    public uint MemoryEstimate()
    {
      IntPtr const_ptr_this = ConstPointer();
      uint rc = UnsafeNativeMethods.ON_Object_SizeOf(const_ptr_this);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// Returns a CRC calculated from the information that defines the object.
    /// This CRC can be used as a quick way to see if two objects are not identical.
    /// </summary>
    /// <param name="currentRemainder">The current remainder value.</param>
    /// <returns>CRC of the information the defines the object.</returns>
    /// <since>7.20</since>
    [CLSCompliant(false)]
    public uint DataCRC(uint currentRemainder)
    {
      // https://mcneel.myjetbrains.com/youtrack/issue/RH-68961
      var const_ptr = ConstPointer();
      uint rc = UnsafeNativeMethods.ON_Geometry_DataCRC(const_ptr, currentRemainder);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// Bounding box solver. Gets the world axis aligned bounding box for the geometry.
    /// </summary>
    /// <param name="accurate">If true, a physically accurate bounding box will be computed. 
    /// If not, a bounding box estimate will be computed. For some geometry types there is no 
    /// difference between the estimate and the accurate bounding box. Estimated bounding boxes 
    /// can be computed much (much) faster than accurate (or "tight") bounding boxes. 
    /// Estimated bounding boxes are always similar to or larger than accurate bounding boxes.</param>
    /// <returns>
    /// The bounding box of the geometry in world coordinates or BoundingBox.Empty 
    /// if not bounding box could be found.
    /// </returns>
    /// <example>
    /// <code source='examples\vbnet\ex_curveboundingbox.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_curveboundingbox.cs' lang='cs'/>
    /// <code source='examples\py\ex_curveboundingbox.py' lang='py'/>
    /// </example>
    /// <since>5.0</since>
    [ConstOperation]
    public BoundingBox GetBoundingBox(bool accurate)
    {
#if RHINO_SDK
      RhinoObject parent_object = ParentRhinoObject();
#endif
      if (accurate)
      {
        BoundingBox bbox = new BoundingBox();
        Transform xf = new Transform();
#if RHINO_SDK
        // 3 July 2018 S. Baer (RH-46926)
        // When the object is non-const there is a good chance the geometry is
        // different than what is in the original parent object' geometry. Skip
        // using the parent's bbox getter when in this situation
        if (null != parent_object && !IsNonConst)
        {
          IntPtr ptr_parent_rhinoobject = parent_object.ConstPointer();
          if (UnsafeNativeMethods.CRhinoObject_GetTightBoundingBox(ptr_parent_rhinoobject, ref bbox, ref xf, false))
            return bbox;
        }
#endif
        AnnotationBase ann = this as AnnotationBase;
        if (ann != null)
          return ann.InternalGetBoundingBox();

        IntPtr ptr = ConstPointer();
        bool rc = UnsafeNativeMethods.ON_Geometry_GetTightBoundingBox(ptr, ref bbox, ref xf, false);
        GC.KeepAlive(this);
        return rc ? bbox : BoundingBox.Empty;
      }
      else
      {
        BoundingBox rc = new BoundingBox();
#if RHINO_SDK
        if (null != parent_object && !IsNonConst)
        {
          IntPtr ptr_parent_rhinoobject = parent_object.ConstPointer();
          if (UnsafeNativeMethods.CRhinoObject_BoundingBox(ptr_parent_rhinoobject, ref rc))
            return rc;
        }
#endif
        AnnotationBase ann = this as AnnotationBase;
        if (ann != null)
          return ann.InternalGetBoundingBox();

        IntPtr ptr = ConstPointer();
        UnsafeNativeMethods.ON_Geometry_BoundingBox(ptr, ref rc);
        GC.KeepAlive(this);
        return rc;
      }
    }
    /// <summary>
    /// Aligned Bounding box solver. Gets the world axis aligned bounding box for the transformed geometry.
    /// </summary>
    /// <param name="xform">Transformation to apply to object prior to the BoundingBox computation. 
    /// The geometry itself is not modified.</param>
    /// <returns>The accurate bounding box of the transformed geometry in world coordinates 
    /// or BoundingBox.Empty if not bounding box could be found.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public virtual BoundingBox GetBoundingBox(Transform xform)
    {
      BoundingBox bbox = BoundingBox.Empty;

#if RHINO_SDK
      // In cases like breps and curves, the CRhinoBrepObject and CRhinoCurveObject
      // can compute a better tight bounding box
      RhinoObject parent_object = ParentRhinoObject();
      if (parent_object != null)
      {
        IntPtr ptr_parent = parent_object.ConstPointer();
        if (UnsafeNativeMethods.CRhinoObject_GetTightBoundingBox(ptr_parent, ref bbox, ref xform, true))
          return bbox;
      }
#endif
      IntPtr ptr = ConstPointer();
      bool rc = UnsafeNativeMethods.ON_Geometry_GetTightBoundingBox(ptr, ref bbox, ref xform, true);
      GC.KeepAlive(this);
      return rc ? bbox : BoundingBox.Empty;
    }
    /// <summary>
    /// Aligned Bounding box solver. Gets the plane aligned bounding box.
    /// </summary>
    /// <param name="plane">Orientation plane for BoundingBox.</param>
    /// <returns>A BoundingBox in plane coordinates.</returns>
    /// <example>
    /// <code source='examples\vbnet\ex_curveboundingbox.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_curveboundingbox.cs' lang='cs'/>
    /// <code source='examples\py\ex_curveboundingbox.py' lang='py'/>
    /// </example>
    /// <since>5.0</since>
    [ConstOperation]
    public BoundingBox GetBoundingBox(Plane plane)
    {
      if (!plane.IsValid) { return BoundingBox.Unset; }

      Transform xform = Geometry.Transform.ChangeBasis(Plane.WorldXY, plane);
      BoundingBox rc = GetBoundingBox(xform);
      return rc;
    }
    /// <summary>
    /// Aligned Bounding box solver. Gets the plane aligned bounding box.
    /// </summary>
    /// <param name="plane">Orientation plane for BoundingBox.</param>
    /// <param name="worldBox">Aligned box in World coordinates.</param>
    /// <returns>A BoundingBox in plane coordinates.</returns>
    /// <since>5.0</since>
    [ConstOperation]
    public BoundingBox GetBoundingBox(Plane plane, out Box worldBox)
    {
      worldBox = Box.Unset;

      if (!plane.IsValid) { return BoundingBox.Unset; }

      Transform xform = Geometry.Transform.ChangeBasis(Plane.WorldXY, plane);
      BoundingBox rc = GetBoundingBox(xform);

      worldBox = new Box(plane, rc);
      return rc;
    }

    #region GetBool constants
    const int idxIsDeformable = 0;
    const int idxMakeDeformable = 1;
    internal const int idxIsMorphable = 2;
    const int idxHasBrepForm = 3;
    #endregion

    /// <summary>
    /// true if object can be accurately modified with "squishy" transformations like
    /// projections, shears, and non-uniform scaling.
    /// </summary>
    /// <since>5.0</since>
    public bool IsDeformable
    {
      get
      {
        IntPtr ptr = ConstPointer();
        bool rc = UnsafeNativeMethods.ON_Geometry_GetBool(ptr, idxIsDeformable);
        GC.KeepAlive(this);
        return rc;
      }
    }

    /// <summary>
    /// If possible, converts the object into a form that can be accurately modified
    /// with "squishy" transformations like projections, shears, an non-uniform scaling.
    /// </summary>
    /// <returns>
    /// false if object cannot be converted to a deformable object. true if object was
    /// already deformable or was converted into a deformable object.
    /// </returns>
    /// <since>5.0</since>
    public bool MakeDeformable()
    {
      IntPtr ptr = NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_Geometry_GetBool(ptr, idxMakeDeformable);
      GC.KeepAlive(this);
      return rc;
    }

    // [skipping] BOOL SwapCoordinates( int i, int j );

    // Not exposed here
    // virtual bool Morph( const ON_SpaceMorph& morph );
    // virtual bool IsMorphable() const;
    // Moved to SpaceMorph class

    /// <summary>
    /// Returns true if the Brep.TryConvertBrep function will be successful for this object
    /// </summary>
    /// <since>5.6</since>
    public bool HasBrepForm
    {
      get
      {
        IntPtr ptr = ConstPointer();
        bool rc = UnsafeNativeMethods.ON_Geometry_GetBool(ptr, idxHasBrepForm);
        GC.KeepAlive(this);
        return rc;
      }
    }

    // Not exposed here
    // ON_Brep* BrepForm( ON_Brep* brep = NULL ) const;
    // Implemented in static Brep.TryConvertBrep function

    /// <summary>
    /// If this piece of geometry is a component in something larger, like a BrepEdge
    /// in a Brep, then this function returns the component index.
    /// </summary>
    /// <returns>
    /// This object's component index.  If this object is not a sub-piece of a larger
    /// geometric entity, then the returned index has 
    /// m_type = ComponentIndex.InvalidType
    /// and m_index = -1.
    /// </returns>
    /// <since>5.0</since>
    [ConstOperation]
    public ComponentIndex ComponentIndex()
    {
      ComponentIndex ci = new ComponentIndex();
      IntPtr ptr = ConstPointer();
      UnsafeNativeMethods.ON_Geometry_ComponentIndex(ptr, ref ci);
      GC.KeepAlive(this);
      return ci;
    }

    // [skipping]
    // bool EvaluatePoint( const class ON_ObjRef& objref, ON_3dPoint& P ) const;

    #region user strings
    /// <summary>
    /// Attach a user string (key,value combination) to this geometry.
    /// </summary>
    /// <param name="key">id used to retrieve this string.</param>
    /// <param name="value">string associated with key.</param>
    /// <returns>true on success.</returns>
    /// <remarks>
    /// User strings are not subject to copy-on-write. If this geometry is owned by a document object
    /// (see <see cref="CommonObject.IsDocumentControlled"/>), the document object's geometry is changed
    /// immediately; no call to <c>RhinoObject.CommitChanges()</c> is required.
    /// </remarks>
    /// <since>5.0</since>
    public bool SetUserString(string key, string value) => _SetUserString(key, value);

    /// <summary>
    /// Gets user string from this geometry.
    /// </summary>
    /// <param name="key">id used to retrieve the string.</param>
    /// <returns>string associated with the key if successful. null if no key was found.</returns>
    /// <since>5.0</since>
    public string GetUserString(string key) => _GetUserString(key);

    /// <summary>
    /// Gets the amount of user strings.
    /// </summary>
    /// <since>5.0</since>
    public int UserStringCount => _UserStringCount;

    /// <summary>
    /// Gets a copy of all (user key string, user value string) pairs attached to this geometry.
    /// </summary>
    /// <returns>A new collection.</returns>
    /// <since>5.0</since>
    public System.Collections.Specialized.NameValueCollection GetUserStrings() => _GetUserStrings();

    /// <summary>
    /// Removes a user string from this geometry.
    /// </summary>
    /// <param name="key">id of the string to remove.</param>
    /// <returns>true on success.</returns>
    /// <remarks>
    /// User strings are not subject to copy-on-write. If this geometry is owned by a document object
    /// (see <see cref="CommonObject.IsDocumentControlled"/>), the document object's geometry is changed
    /// immediately; no call to <c>RhinoObject.CommitChanges()</c> is required.
    /// </remarks>
    /// <since>8.9</since>
    public bool DeleteUserString(string key) => SetUserString(key, null);

    /// <summary>
    /// Removes all user strings from this geometry.
    /// </summary>
    /// <remarks>
    /// User strings are not subject to copy-on-write. If this geometry is owned by a document object
    /// (see <see cref="CommonObject.IsDocumentControlled"/>), the document object's geometry is changed
    /// immediately; no call to <c>RhinoObject.CommitChanges()</c> is required.
    /// </remarks>
    /// <since>8.9</since>
    public void DeleteAllUserStrings() => _DeleteAllUserStrings();
    #endregion

    /// <summary>
    /// Overridden in order to destroy local display cache information
    /// </summary>
    /// <param name="disposing"></param>
    protected override void Dispose(bool disposing)
    {
      base.Dispose(disposing);
      DestroyCacheHandle();
    }

    /// <summary>
    /// Destroy cache handle
    /// </summary>
    protected override void NonConstOperation()
    {
      DestroyCacheHandle();
      base.NonConstOperation();
    }

    internal IntPtr NonConstPointer(bool preserveDisplayCache)
    {
      if (preserveDisplayCache)
      {
        IntPtr temp = m_ptr_cache_handle;
        m_ptr_cache_handle = IntPtr.Zero;
        IntPtr rc = NonConstPointer();
        m_ptr_cache_handle = temp;
        return rc;
      }
      return NonConstPointer();
    }

    // We may want a version of NonConstPointer that tells the system not
    // to nuke the display cache. This way we don't nuke the cache when
    // performing operations that really have no effect on the cache
    IntPtr m_ptr_cache_handle = IntPtr.Zero;
    internal IntPtr CacheHandle()
    {
#if RHINO_SDK
      if (IntPtr.Zero == m_ptr_cache_handle)
        m_ptr_cache_handle = UnsafeNativeMethods.CRhinoCacheHandle_New();
#endif
      // 10 Jan 2019 S. BAer (RH-50309)
      // Use the shallow parent's cache handle if it exists. There
      // is no need to create a new cache handle when the geometry
      // is exactly the same
      if (IntPtr.Zero == m_ptr_cache_handle && m_shallow_parent != null)
        return m_shallow_parent.CacheHandle();
      return m_ptr_cache_handle;
    }

    void DestroyCacheHandle()
    {
#if RHINO_SDK
      if (m_ptr_cache_handle != IntPtr.Zero)
      {
        UnsafeNativeMethods.CRhinoCacheHandle_Delete(m_ptr_cache_handle);
        m_ptr_cache_handle = IntPtr.Zero;
      }
#endif
    }

#if RHINO_SDK
    /// <summary>
    /// Determines if two geometries equal one another, in pure geometrical shape.
    /// This version only compares the geometry itself and does not include any user
    /// data comparisons.
    /// This is a comparison by value: for two identical items it will be true, no matter
    /// where in memory they may be stored.
    /// </summary>
    /// <param name="first">The first geometry</param>
    /// <param name="second">The second geometry</param>
    /// <returns>The indication of equality</returns>
    /// <since>6.0</since>
    public static bool GeometryEquals(GeometryBase first, GeometryBase second)
    {
      if (first == null && second == null)
        return true;
      if (first == null || second == null)
        return false;

      IntPtr first_ptr = first.ConstPointer();
      IntPtr second_ptr = second.ConstPointer();

      bool rc = UnsafeNativeMethods.RH_RhinoCompareGeometry(first_ptr, second_ptr);
      Runtime.CommonObject.GcProtect(first, second);
      return rc;
    }
#endif

    /// <summary>
    /// Determines if two objects are respectively shallow copies,
    /// new managed instantiations of the same geometry, or similar
    /// internal references to the exact same geometry, both in managed and in unmanaged code.
    /// </summary>
    /// <param name="one">The first object</param>
    /// <param name="other">The other object</param>
    /// <returns>True if indeed the objects are really the same. False otherwise.</returns>
    /// <since>7.2</since>
    public static bool GeometryReferenceEquals(GeometryBase one, GeometryBase other)
    {
      if (object.ReferenceEquals(one, other)) return true;
      if (object.ReferenceEquals(one, null)) return false;
      if (object.ReferenceEquals(other, null)) return false;
      if (one.ConstPointer() != IntPtr.Zero && one.ConstPointer() == other.ConstPointer()) return true;
      if (one.m_shallow_parent != null && other.ConstPointer() != IntPtr.Zero && one.m_shallow_parent.ConstPointer() == other.ConstPointer()) return true;
      if (other.m_shallow_parent != null && one.ConstPointer() != IntPtr.Zero && other.m_shallow_parent.ConstPointer() == one.ConstPointer()) return true;
      if (one.m_shallow_parent != null && other.m_shallow_parent != null && other.m_shallow_parent.ConstPointer() != IntPtr.Zero
        && one.m_shallow_parent.ConstPointer() == one.m_shallow_parent.ConstPointer()) return true;
      GC.KeepAlive(one);
      GC.KeepAlive(other);
      return false;
    }

// Backed by native exports that are unavailable in an opennurbs-only (Rhino3dm)
// build, so this is excluded there.
#if RHINO_SDK
    /// <summary>
    /// Detects overlapping regions among a set of input objects after they are
    /// orthogonally projected onto the supplied plane, and reports what should
    /// happen to each input object so that the overlaps can be removed.
    /// </summary>
    /// <param name="objects">
    /// The geometry to test for overlaps. Supported types are <see cref="Curve"/>
    /// (curves), <see cref="Point"/> (single points), and <see cref="PointCloud"/>
    /// (sets of points). Objects of any other type, as well as null or invalid
    /// objects, are silently ignored.
    /// </param>
    /// <param name="plane">
    /// The plane the geometry is orthogonally projected onto before testing.
    /// Use Plane.WorldXY to test in the world XY plane (dropping Z).
    /// </param>
    /// <param name="tolerance">The overlap distance tolerance, measured in the projected plane.</param>
    /// <param name="wholeCurves">
    /// When true, an overlapping curve is treated as a single unit; when false,
    /// curves may be split at segment boundaries so that only the overlapping
    /// portions are affected.
    /// </param>
    /// <param name="locked">
    /// Geometry that participates in the overlap test but is never itself
    /// modified. May be null or empty.
    /// </param>
    /// <param name="lockedExclusive">
    /// When true, overlaps are only reported where an input object overlaps a
    /// locked object; overlaps purely among the input objects are ignored.
    /// </param>
    /// <param name="entire">
    /// For each returned object index, true if the entire object is an overlap
    /// and should be removed. This out parameter is assigned during this call.
    /// </param>
    /// <param name="deadSegments">
    /// For each returned object index, the component indices of the segments
    /// that overlap and should be removed. This out parameter is assigned during
    /// this call.
    /// </param>
    /// <param name="replacements">
    /// For each returned object index, an optional replacement curve to use in
    /// place of the original, or null when no replacement is produced. This out
    /// parameter is assigned during this call.
    /// </param>
    /// <returns>
    /// The indices, into <paramref name="objects"/>, of the objects that are
    /// affected by an overlap. The <paramref name="entire"/>,
    /// <paramref name="deadSegments"/>, and <paramref name="replacements"/>
    /// arrays are parallel to the returned array.
    /// </returns>
    /// <exception cref="ArgumentNullException">If objects is null.</exception>
    /// <since>9.0</since>
    public static int[] GetOverlaps(
      IEnumerable<GeometryBase> objects,
      Plane plane,
      double tolerance,
      bool wholeCurves,
      IEnumerable<GeometryBase> locked,
      bool lockedExclusive,
      out bool[] entire,
      out ComponentIndex[][] deadSegments,
      out Curve[] replacements)
    {
      if (objects == null) throw new ArgumentNullException("objects");

      using (var objectArray = new SimpleArrayGeometryPointer(objects))
      using (var lockedArray = new SimpleArrayGeometryPointer(locked ?? new GeometryBase[0]))
      {
        IntPtr pObjects = objectArray.ConstPointer();
        IntPtr pLocked = lockedArray.ConstPointer();
        IntPtr pFates = UnsafeNativeMethods.RHC_RhinoOverlapFateArray_New();
        try
        {
          bool ok = UnsafeNativeMethods.RHC_RhinoGetOverlaps(
            pObjects, ref plane, tolerance, wholeCurves,
            pLocked, lockedExclusive, pFates, IntPtr.Zero);
          GC.KeepAlive(objects);
          GC.KeepAlive(locked);

          int count = ok ? UnsafeNativeMethods.RHC_RhinoOverlapFate_Count(pFates) : 0;
          var indices = new int[count];
          entire = new bool[count];
          deadSegments = new ComponentIndex[count][];
          replacements = new Curve[count];

          for (int i = 0; i < count; i++)
          {
            indices[i] = UnsafeNativeMethods.RHC_RhinoOverlapFate_ObjectIndex(pFates, i);
            entire[i] = UnsafeNativeMethods.RHC_RhinoOverlapFate_Entire(pFates, i);

            int segmentCount = UnsafeNativeMethods.RHC_RhinoOverlapFate_DeadSegmentCount(pFates, i);
            var segments = new ComponentIndex[segmentCount];
            if (segmentCount > 0)
              UnsafeNativeMethods.RHC_RhinoOverlapFate_GetDeadSegments(pFates, i, segments);
            deadSegments[i] = segments;

            IntPtr pReplacement = UnsafeNativeMethods.RHC_RhinoOverlapFate_DuplicateReplacement(pFates, i);
            replacements[i] = GeometryBase.CreateGeometryHelper(pReplacement, null) as Curve;
          }

          return indices;
        }
        finally
        {
          UnsafeNativeMethods.RHC_RhinoOverlapFateArray_Delete(pFates);
        }
      }
    }
#endif
  }

  // DO NOT make public
  class UnknownGeometry : GeometryBase
  {
    public UnknownGeometry(IntPtr ptr, object parent, int subobjectIndex)
      : base(ptr, parent, subobjectIndex)
    {
    }
  }
}
