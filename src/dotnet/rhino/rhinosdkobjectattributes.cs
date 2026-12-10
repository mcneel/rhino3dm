using Rhino.Geometry;
#pragma warning disable 1591
using System;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Rhino.Runtime.InteropWrappers;
using Rhino.FileIO;
using Rhino.Display;

namespace Rhino.DocObjects
{
  /// <summary>
  /// Attributes (color, material, layer,...) associated with a rhino object
  /// </summary>
  [Serializable]
  public class ObjectAttributes : Runtime.CommonObject
  {
#if RHINO_SDK
    /// <since>5.0</since>
    public override bool IsDocumentControlled
    {
      get
      {
        bool rc = base.IsDocumentControlled;
        if (rc)
        {
          var parent = m__parent as RhinoObject;
          if (parent != null)
            rc = parent.m_pRhinoObject == IntPtr.Zero;
        }
        return rc;
      }
    }
#endif
    internal override IntPtr _InternalDuplicate(out bool applymempressure)
    {
      applymempressure = false;
      IntPtr const_ptr_this = ConstPointer();
      IntPtr rc = UnsafeNativeMethods.ON_Object_Duplicate(const_ptr_this);
      GC.KeepAlive(this);
      return rc;
    }

    internal override IntPtr _InternalGetConstPointer()
    {
#if RHINO_SDK
      var parent_object = m__parent as RhinoObject;
      if (null == parent_object)
      {
        var parent_model_object = m__parent as FileIO.File3dmObject;
        if (parent_model_object != null)
          return parent_model_object.GetAttributesConstPointer();
      }
      IntPtr const_ptr_parent = IntPtr.Zero;
      if (null != parent_object)
        const_ptr_parent = parent_object.ConstPointer();
      return UnsafeNativeMethods.CRhinoObject_Attributes(const_ptr_parent);
#else
      var parent_model_object = m__parent as Rhino.FileIO.File3dmObject;
      if (parent_model_object != null)
        return parent_model_object.GetAttributesConstPointer();
      return IntPtr.Zero;
#endif
    }

    internal ObjectAttributes(IntPtr pNonConstAttributes)
    {
      ConstructNonConstObject(pNonConstAttributes);
    }

    internal override IntPtr NonConstPointer()
    {
#if RHINO_SDK
      var rhinoObjectParent = m__parent as RhinoObject;
      if (rhinoObjectParent != null && rhinoObjectParent.m_pRhinoObject != IntPtr.Zero)
      {
        IntPtr ptr_this = UnsafeNativeMethods.CRhinoObjectAttributes_FromRhinoObject(rhinoObjectParent.m_pRhinoObject);
        if (ptr_this != IntPtr.Zero)
          return ptr_this;
      }
#endif
      var file3dmParent = m__parent as FileIO.File3dmObject;
      if (file3dmParent!=null)
      {
        return file3dmParent.GetAttributesNonConstPointer();
      }
      return base.NonConstPointer();
    }
#if RHINO_SDK

    internal ObjectAttributes(RhinoObject parentObject)
    {
      ConstructConstObject(parentObject, -1);
    }
#endif

    internal ObjectAttributes(FileIO.File3dmObject parent)
    {
      ConstructConstObject(parent, -1);
    }

    /// <since>5.0</since>
    public ObjectAttributes()
    {
#if RHINO_SDK
      IntPtr ptr = UnsafeNativeMethods.CRhinoObjectAttributes_New(IntPtr.Zero);
#else
      IntPtr ptr = UnsafeNativeMethods.ON_3dmObjectAttributes_New(IntPtr.Zero);
#endif
      ConstructNonConstObject(ptr);
    }

    // serialization constructor
    protected ObjectAttributes(SerializationInfo info, StreamingContext context)
      : base (info, context)
    {
    }

    /// <summary>
    /// Constructs a copy of this <see cref="ObjectAttributes"/> instance.
    /// </summary>
    /// <returns>A new instance on success, or null on failure.</returns>
    /// <since>5.0</since>
    public ObjectAttributes Duplicate()
    {
      IntPtr ptr_this = ConstPointer();
#if RHINO_SDK
      IntPtr ptr_new = UnsafeNativeMethods.CRhinoObjectAttributes_New(ptr_this);
#else
      IntPtr ptr_new = UnsafeNativeMethods.ON_3dmObjectAttributes_New(ptr_this);
#endif
      if (IntPtr.Zero == ptr_new)
        return null;
      GC.KeepAlive(this);
      return new ObjectAttributes(ptr_new);
    }

    int GetInt(UnsafeNativeMethods.ObjectAttrsInteger which)
    {
      IntPtr ptr = ConstPointer();
      int rc = UnsafeNativeMethods.ON_3dmObjectAttributes_GetSetInt(ptr, which, false, 0);
      GC.KeepAlive(this);
      return rc;
    }
    void SetInt(UnsafeNativeMethods.ObjectAttrsInteger which, int setValue)
    {
      IntPtr ptr = NonConstPointer();
      UnsafeNativeMethods.ON_3dmObjectAttributes_GetSetInt(ptr, which, true, setValue);
      GC.KeepAlive(this);
    }

    double GetDouble(UnsafeNativeMethods.ObjectAttrsDouble which)
    {
      IntPtr ptr = ConstPointer();
      double rc = UnsafeNativeMethods.ON_3dmObjectAttributes_GetSetDouble(ptr, which, false, 0);
      GC.KeepAlive(this);
      return rc;
    }
    void SetDouble(UnsafeNativeMethods.ObjectAttrsDouble which, double setValue)
    {
      IntPtr ptr = NonConstPointer();
      UnsafeNativeMethods.ON_3dmObjectAttributes_GetSetDouble(ptr, which, true, setValue);
      GC.KeepAlive(this);
    }


    /// <summary>
    /// An object must be in one of three modes: normal, locked or hidden.
    /// If an object is in normal mode, then the object's layer controls visibility
    /// and selectability. If an object is locked, then the object's layer controls
    /// visibility by the object cannot be selected. If the object is hidden, it is
    /// not visible and it cannot be selected.
    /// </summary>
    /// <since>5.0</since>
    public ObjectMode Mode
    {
      get
      {
        int rc = GetInt(UnsafeNativeMethods.ObjectAttrsInteger.Mode);
        return (ObjectMode)rc;
      }
      set { SetInt(UnsafeNativeMethods.ObjectAttrsInteger.Mode, (int)value); }
    }

    bool GetBool(UnsafeNativeMethods.ObjectAttrsBool which)
    {
      IntPtr ptr = ConstPointer();
      bool rc = UnsafeNativeMethods.ON_3dmObjectAttributes_GetSetBool(ptr, which, false, false);
      GC.KeepAlive(this);
      return rc;
    }
    void SetBool(UnsafeNativeMethods.ObjectAttrsBool which, bool setValue)
    {
      IntPtr ptr = NonConstPointer();
      UnsafeNativeMethods.ON_3dmObjectAttributes_GetSetBool(ptr, which, true, setValue);
      GC.KeepAlive(this);
    }

    /// <summary>
    /// Apply a transformation.
    /// </summary>
    /// <param name="xform">The transformation.</param>
    /// <returns>true if successful, false otherwise.</returns>
    /// <since>6.0</since>
    public bool Transform(Transform xform)
    {
      var pointer = NonConstPointer();
      var success = UnsafeNativeMethods.ON_3dmObjectAttributes_Transform(pointer, ref xform);
      GC.KeepAlive(this);
      return success;
    }

    /// <summary>
    /// Use this query to determine if an object is part of an instance definition.
    /// </summary>
    /// <since>5.0</since>
    public bool IsInstanceDefinitionObject
    {
      get { return GetBool(UnsafeNativeMethods.ObjectAttrsBool.IsInstanceDefinitionObject); }
    }

    /// <summary>Gets or sets an object's visibility.</summary>
    /// <since>5.0</since>
    public bool Visible
    {
      get { return GetBool(UnsafeNativeMethods.ObjectAttrsBool.IsVisible); }
      set { SetBool(UnsafeNativeMethods.ObjectAttrsBool.IsVisible, value); }
    }

    /// <summary>
    /// Gets or sets an object's casts shadows property, or whether or not an object casts shadows on other objects and a ground plane.
    /// </summary>
    /// <since>6.0</since>
    public bool CastsShadows
    {
      get { return GetBool(UnsafeNativeMethods.ObjectAttrsBool.CastsShadows); }
      set { SetBool(UnsafeNativeMethods.ObjectAttrsBool.CastsShadows, value); }
    }

    /// <summary>
    /// Gets or sets an object's receives shadows property, or whether or not an object receives shadows from other objects.
    /// </summary>
    /// <since>6.0</since>
    public bool ReceivesShadows
    {
      get { return GetBool(UnsafeNativeMethods.ObjectAttrsBool.ReceivesShadows); }
      set { SetBool(UnsafeNativeMethods.ObjectAttrsBool.ReceivesShadows, value); }
    }

    /// <summary>
    /// The Linetype used to display an object is specified in one of two ways.
    /// If LinetypeSource is ON::linetype_from_layer, then the object's layer ON_Layer::Linetype() is used.
    /// If LinetypeSource is ON::linetype_from_object, then value of m_linetype is used.
    /// </summary>
    /// <since>5.0</since>
    public ObjectLinetypeSource LinetypeSource
    {
      get
      {
        int rc = GetInt(UnsafeNativeMethods.ObjectAttrsInteger.LineTypeSource);
        return (ObjectLinetypeSource)rc;
      }
      set { SetInt(UnsafeNativeMethods.ObjectAttrsInteger.LineTypeSource, (int)value); }
    }

    /// <summary>
    /// The color used to display an object is specified in one of three ways.
    /// If ColorSource is ON::color_from_layer, then the object's layer ON_Layer::Color() is used.
    /// If ColorSource is ON::color_from_object, then value of m_color is used.
    /// If ColorSource is ON::color_from_material, then the diffuse color of the object's
    /// render material is used.  See ON_3dmObjectAttributes::MaterialSource() to
    /// determine where to get the definition of the object's render material.
    /// </summary>
    /// <example>
    /// <code source='examples\vbnet\ex_modifyobjectcolor.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_modifyobjectcolor.cs' lang='cs'/>
    /// <code source='examples\py\ex_modifyobjectcolor.py' lang='py'/>
    /// </example>
    /// <since>5.0</since>
    public ObjectColorSource ColorSource
    {
      get
      {
        int rc = GetInt(UnsafeNativeMethods.ObjectAttrsInteger.ColorSource);
        return (ObjectColorSource)rc;
      }
      set { SetInt(UnsafeNativeMethods.ObjectAttrsInteger.ColorSource, (int)value); }
    }

    /// <summary>
    /// The color used to plot an object on paper is specified in one of three ways.
    /// If PlotColorSource is ON::plot_color_from_layer, then the object's layer ON_Layer::PlotColor() is used.
    /// If PlotColorSource is ON::plot_color_from_object, then value of PlotColor() is used.
    /// </summary>
    /// <since>5.0</since>
    public ObjectPlotColorSource PlotColorSource
    {
      get
      {
        int rc = GetInt(UnsafeNativeMethods.ObjectAttrsInteger.PlotColorSource);
        return (ObjectPlotColorSource)rc;
      }
      set { SetInt(UnsafeNativeMethods.ObjectAttrsInteger.PlotColorSource, (int)value); }
    }

    /// <since>5.0</since>
    public ObjectPlotWeightSource PlotWeightSource
    {
      get
      {
        int rc = GetInt(UnsafeNativeMethods.ObjectAttrsInteger.PlotWeightSource);
        return (ObjectPlotWeightSource)rc;
      }
      set { SetInt(UnsafeNativeMethods.ObjectAttrsInteger.PlotWeightSource, (int)value); }
    }

// Uses RHINO_SDK-only types; excluded from the stand-alone opennurbs (Rhino3dm) build.
#if RHINO_SDK
    /// <since>9.0</since>
    public SectionStyle ComputedSectionStyle(RhinoDoc doc, ObjectAttributes sectionerAttributes, bool computeColors, Guid viewport_id)
    {
      if (null == doc || null == sectionerAttributes) return null;
      IntPtr const_ptr_this = ConstPointer();
      uint docID = doc.RuntimeSerialNumber;
      IntPtr const_ptr_sectionerAttributes = sectionerAttributes.ConstPointer();
      IntPtr ptr_sectionStyle = UnsafeNativeMethods.ON_3dmObjectAtributes_ComputedSectionStyle(const_ptr_this, docID, const_ptr_sectionerAttributes, computeColors, viewport_id);
      GC.KeepAlive(sectionerAttributes);
      if (ptr_sectionStyle == IntPtr.Zero) return null;
      return new SectionStyle(ptr_sectionStyle);
    }
#endif
    ///<summary>
    /// Get an optional custom section style associated with these attributes.
    ///</summary>
    /// <since>8.0</since>
    public SectionStyle GetCustomSectionStyle()
    {
      IntPtr const_ptr_this = ConstPointer();
      IntPtr ptr_sectionstyle = UnsafeNativeMethods.ON_3dmObjectAttributes_GetCustomSectionStyle(const_ptr_this);
      if (ptr_sectionstyle == IntPtr.Zero)
        return null;
      GC.KeepAlive(this);
      return new SectionStyle(ptr_sectionstyle);
    }

    /// <since>8.0</since>
    public void SetCustomSectionStyle(SectionStyle sectionStyle)
    {
      if (sectionStyle == null)
      {
        RemoveCustomSectionStyle();
        return;
      }

      IntPtr ptr_this = NonConstPointer();
      IntPtr const_ptr_sectionstyle = sectionStyle.ConstPointer();
      UnsafeNativeMethods.ON_3dmObjectAttributes_SetCustomSectionStyle(ptr_this, const_ptr_sectionstyle);
      GC.KeepAlive(sectionStyle);
      GC.KeepAlive(this);
    }

    /// <since>8.0</since>
    public void RemoveCustomSectionStyle()
    {
      IntPtr ptr_this = NonConstPointer();
      UnsafeNativeMethods.ON_3dmObjectAttributes_SetCustomSectionStyle(ptr_this, IntPtr.Zero);
      GC.KeepAlive(this);
    }

    /// <summary>
    /// Where section attributes are read from
    /// </summary>
    /// <since>8.0</since>
    public ObjectSectionAttributesSource SectionAttributesSource
    {
      get
      {
        int rc = GetInt(UnsafeNativeMethods.ObjectAttrsInteger.SectionAttributesSource);
        return (ObjectSectionAttributesSource)rc;
      }
      set { SetInt(UnsafeNativeMethods.ObjectAttrsInteger.SectionAttributesSource, (int)value); }
    }

    /// <summary>
    /// Per object linetype scale
    /// </summary>
    /// <since>8.0</since>
    public double LinetypePatternScale
    {
      get { return GetDouble(UnsafeNativeMethods.ObjectAttrsDouble.LinetypePatternScale); }
      set { SetDouble(UnsafeNativeMethods.ObjectAttrsDouble.LinetypePatternScale, value); }
    }

    /// <summary>
    /// Fill color for hatches (default is Color.Empty)
    /// </summary>
    /// <since>8.0</since>
    public System.Drawing.Color HatchBackgroundFillColor
    {
      get { return GetColor(UnsafeNativeMethods.ObjectAttrsColor.HatchBackgroundFillColor); }
      set { SetColor(UnsafeNativeMethods.ObjectAttrsColor.HatchBackgroundFillColor, value); }
    }

    /// <summary>
    /// Fill color for hatches when printing (default is Color.Empty)
    /// </summary>
    /// <since>9.0</since>
    public System.Drawing.Color HatchBackgroundFillPrintColor
    {
      get { return GetColor(UnsafeNativeMethods.ObjectAttrsColor.HatchBackgroundFillColorPrint); }
      set { SetColor(UnsafeNativeMethods.ObjectAttrsColor.HatchBackgroundFillColorPrint, value); }
    }

    /// <summary>
    /// Draw the bounrdaries for a hatch (default is false)
    /// </summary>
    /// <since>8.0</since>
    public bool HatchBoundaryVisible
    {
      get { return GetBool(UnsafeNativeMethods.ObjectAttrsBool.HatchBoundaryVisible); }
      set { SetBool(UnsafeNativeMethods.ObjectAttrsBool.HatchBoundaryVisible, value); }
    }

    /// <summary>
    /// Hatch boundary color override. Default is unset color which means use
    /// the standard attributes and layer colors to determine the boundary color
    /// </summary>
    /// <since>9.0</since>
    public System.Drawing.Color HatchBoundaryColor
    {
      get { return GetColor(UnsafeNativeMethods.ObjectAttrsColor.HatchBoundaryColor); }
      set { SetColor(UnsafeNativeMethods.ObjectAttrsColor.HatchBoundaryColor, value); }
    }

    /// <summary>
    /// Hatch boundary plot color override. Default is unset color which means use
    /// the standard attributes and layer colors to determine the boundary color
    /// </summary>
    /// <since>9.0</since>
    public System.Drawing.Color HatchBoundaryPlotColor
    {
      get { return GetColor(UnsafeNativeMethods.ObjectAttrsColor.HatchBoundaryPrintColor); }
      set { SetColor(UnsafeNativeMethods.ObjectAttrsColor.HatchBoundaryPrintColor, value); }
    }

    /// <summary>
    /// Source for the hatch boundary display color. Determines whether the
    /// boundary color is read from the layer, from the object's main
    /// attribute color, inherited from the parent, or read from the custom
    /// override color set by HatchBoundaryColor (ColorCustom).
    /// </summary>
    /// <since>9.0</since>
    public ItemColorSource HatchBoundaryColorSource
    {
      get { return (ItemColorSource)GetInt(UnsafeNativeMethods.ObjectAttrsInteger.HatchBoundaryColorSource); }
      set { SetInt(UnsafeNativeMethods.ObjectAttrsInteger.HatchBoundaryColorSource, (int)value); }
    }

    /// <summary>
    /// Source for the hatch boundary plot/print color. Determines whether
    /// the boundary plot color is read from the layer, from the object's
    /// main attribute color, inherited from the parent, or read from the
    /// custom override color set by HatchBoundaryPlotColor (ColorCustom).
    /// </summary>
    /// <since>9.0</since>
    public ItemColorSource HatchBoundaryPlotColorSource
    {
      get { return (ItemColorSource)GetInt(UnsafeNativeMethods.ObjectAttrsInteger.HatchBoundaryPrintColorSource); }
      set { SetInt(UnsafeNativeMethods.ObjectAttrsInteger.HatchBoundaryPrintColorSource, (int)value); }
    }

    /// <summary>
    /// Plot width of hatch boundary curves.
    ///  values less than -1 (-10 is default): plot weight is determined by the
    ///                                        m_plot_weight
    ///  -1: do not plot
    ///   0: use default weight defined by the print dialog
    ///   positive values are thicknesses in millimeters to print to
    /// </summary>
    /// <since>9.0</since>
    public double HatchBoundaryPlotWeightMillimeters
    {
      get { return GetDouble(UnsafeNativeMethods.ObjectAttrsDouble.HatchBoundaryPlotWeightMM); }
      set { SetDouble(UnsafeNativeMethods.ObjectAttrsDouble.HatchBoundaryPlotWeightMM, value); }
    }

    /// <summary>
    /// Should the background color show for a detail
    /// </summary>
    /// <since>9.0</since>
    public bool DetailBackgroundVisible
    {
      get { return GetBool(UnsafeNativeMethods.ObjectAttrsBool.DetailBackgroundVisible); }
      set { SetBool(UnsafeNativeMethods.ObjectAttrsBool.DetailBackgroundVisible, value); }
    }

    /// <summary>
    /// Defines how a label for a clipping plane object should be shown
    /// </summary>
    /// <since>8.0</since>
    public SectionLabelStyle ClippingPlaneLabelStyle
    {
      get { return (SectionLabelStyle)GetInt(UnsafeNativeMethods.ObjectAttrsInteger.ClippingPlaneLabelStyle); }
      set { SetInt(UnsafeNativeMethods.ObjectAttrsInteger.ClippingPlaneLabelStyle, (int)value); }
    }

    #region CustomLinetype
    ///<summary>
    /// Get an optional custom linetype associated with these attributes. If null,
    /// then the attributes use the linetype index to determine it's linetype
    ///</summary>
    /// <since>8.0</since>
    public Linetype GetCustomLinetype()
    {
      IntPtr const_ptr_this = ConstPointer();
      IntPtr ptr_linetype = UnsafeNativeMethods.ON_3dmObjectAttributes_GetCustomLinetype(const_ptr_this);
      if (ptr_linetype == IntPtr.Zero)
        return null;
      GC.KeepAlive(this);
      return new Linetype(ptr_linetype);
    }

    /// <since>8.0</since>
    public void SetCustomLinetype(Linetype linetype)
    {
      if (linetype == null)
      {
        RemoveCustomLinetype();
        return;
      }

      IntPtr ptr_this = NonConstPointer();
      IntPtr const_ptr_linetype = linetype.ConstPointer();
      UnsafeNativeMethods.ON_3dmObjectAttributes_SetCustomLinetype(ptr_this, const_ptr_linetype);
      GC.KeepAlive(linetype);
      GC.KeepAlive(this);
    }

    /// <since>8.0</since>
    public void RemoveCustomLinetype()
    {
      IntPtr ptr_this = NonConstPointer();
      UnsafeNativeMethods.ON_3dmObjectAttributes_SetCustomLinetype(ptr_this, IntPtr.Zero);
      GC.KeepAlive(this);
    }
    #endregion

    #region DisplayModeOverride
    /// <summary>
    /// Determines if an object has a display mode override for a given viewport.
    /// </summary>
    /// <param name="viewportId">Id of a Rhino Viewport.</param>
    /// <returns>true if the object has a display mode override for the viewport; otherwise, false.</returns>
    /// <example>
    /// <code source='examples\vbnet\ex_objectdisplaymode.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_objectdisplaymode.cs' lang='cs'/>
    /// <code source='examples\py\ex_objectdisplaymode.py' lang='py'/>
    /// </example>
    /// <since>5.0</since>
    public bool HasDisplayModeOverride(Guid viewportId)
    {
      IntPtr const_ptr_this = ConstPointer();
      bool rc = UnsafeNativeMethods.ON_3dmObjectAttributes_HasDisplayModeOverride(const_ptr_this, viewportId);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// Returns the id of the display mode of an objects. Object display modes are view based. Thus, it is possible to have an object display different in different views.
    /// </summary>
    /// <param name="viewportId">Id of a Rhino Viewport.</param>
    /// <returns>A display node id if the object has a display mode override for the viewport; otherwise Guid.Empty is returned.</returns>
    /// <since>6.18</since>
    public Guid GetDisplayModeOverride(Guid viewportId)
    {
      IntPtr const_ptr_this = ConstPointer();
      Guid rc = UnsafeNativeMethods.ON_3dmObjectAttributes_GetDisplayModeOverride(const_ptr_this, viewportId);
      GC.KeepAlive(this);
      return rc;
    }

#if RHINO_SDK
    /// <summary>
    /// By default, objects are drawn using the display mode of the viewport that
    /// the object is being drawn in. Setting a specific display mode, instructs
    /// Rhino to always use that display mode, regardless of the viewport's mode.
    /// This version affects the object's display mode for all viewports.
    /// </summary>
    /// <param name="mode">The display mode.</param>
    /// <returns>true if setting was successful.</returns>
    /// <since>5.0</since>
    public bool SetDisplayModeOverride(Display.DisplayModeDescription mode)
    {
      return SetDisplayModeOverride(mode, Guid.Empty);
    }
    /// <summary>
    /// By default, objects are drawn using the display mode of the viewport that
    /// the object is being drawn in. Setting a specific display mode, instructs
    /// Rhino to always use that display mode, regardless of the viewport's mode.
    /// This version sets a display mode for a specific viewport.
    /// </summary>
    /// <param name="mode">The display mode.</param>
    /// <param name="rhinoViewportId">The Rhino viewport ID.</param>
    /// <returns>true on success.</returns>
    /// <example>
    /// <code source='examples\vbnet\ex_objectdisplaymode.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_objectdisplaymode.cs' lang='cs'/>
    /// <code source='examples\py\ex_objectdisplaymode.py' lang='py'/>
    /// </example>
    /// <since>5.0</since>
    public bool SetDisplayModeOverride(Display.DisplayModeDescription mode, Guid rhinoViewportId)
    {
      IntPtr ptr_this = NonConstPointer();
      Guid mode_id = mode.Id;
      bool rc = UnsafeNativeMethods.ON_3dmObjectAttributes_UseDisplayMode(ptr_this, rhinoViewportId, mode_id);
      GC.KeepAlive(this);
      return rc;
    }
#endif

    /// <summary>
    /// By default, objects are drawn using the display mode of the viewport that
    /// the object is being drawn in. Setting a specific display mode, instructs
    /// Rhino to always use that display mode, regardless of the viewport's mode.
    /// This function resets an object to use the viewport's display mode for all
    /// viewports.
    /// </summary>
    /// <since>5.0</since>
    public void RemoveDisplayModeOverride()
    {
      RemoveDisplayModeOverride(Guid.Empty);
    }

    /// <summary>
    /// By default, objects are drawn using the display mode of the viewport that
    /// the object is being drawn in. Setting a specific display mode, instructs
    /// Rhino to always use that display mode, regardless of the viewport's mode.
    /// This function resets an object to use the viewport's display mode.
    /// </summary>
    /// <param name="rhinoViewportId">viewport that display mode overrides should be cleared from.</param>
    /// <example>
    /// <code source='examples\vbnet\ex_objectdisplaymode.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_objectdisplaymode.cs' lang='cs'/>
    /// <code source='examples\py\ex_objectdisplaymode.py' lang='py'/>
    /// </example>
    /// <since>5.0</since>
    public void RemoveDisplayModeOverride(Guid rhinoViewportId)
    {
      IntPtr ptr_this = NonConstPointer();
      UnsafeNativeMethods.ON_3dmObjectAttributes_ClearDisplayMode(ptr_this, rhinoViewportId);
      GC.KeepAlive(this);
    }
    #endregion

    #region HideInDetail
    /// <summary> Make this object hidden in a given detail </summary>
    /// <param name="detailId"></param>
    /// <returns></returns>
    /// <since>6.1</since>
    public bool AddHideInDetailOverride(Guid detailId)
    {
      IntPtr ptrThis = NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_3dmObjectAttributes_HideInDetail(ptrThis, true, detailId);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary> Remove hidden in detail flag for a specific detail </summary>
    /// <param name="detailId"></param>
    /// <returns></returns>
    /// <since>6.1</since>
    public bool RemoveHideInDetailOverride(Guid detailId)
    {
      IntPtr ptrThis = NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_3dmObjectAttributes_HideInDetail(ptrThis, false, detailId);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>Is this object supposed to be hidden in a given detail</summary>
    /// <param name="detailId"></param>
    /// <returns></returns>
    /// <since>6.1</since>
    public bool HasHideInDetailOverrideSet(Guid detailId)
    {
      Guid[] ids = GetHideInDetailOverrides();
      foreach(var id in ids)
      {
        if (id == detailId)
          return true;
      }
      return false;
    }

    /// <summary>
    /// Get list of details that this object is supposed to be hidden in
    /// </summary>
    /// <returns></returns>
    /// <since>6.1</since>
    public Guid[] GetHideInDetailOverrides()
    {
      using (var guids = new SimpleArrayGuid())
      {
        IntPtr constPtrThis = ConstPointer();
        UnsafeNativeMethods.ON_3dmObjectAttributes_GetHideInDetailIds(constPtrThis, guids.NonConstPointer());
        GC.KeepAlive(this);
        return guids.ToArray();
      }
    }
    #endregion

    #region ActiveInViewport
    /// <summary>
    ///
    /// </summary>
    /// <returns></returns>
    /// <since>9.0</since>
    public bool GetActiveInViewportOverrides(out Guid[] viewportIds, out bool active)
    {
      using (var guids = new SimpleArrayGuid())
      {
        IntPtr constPtrThis = ConstPointer();
        active = false;
        var rc = UnsafeNativeMethods.ON_3dmObjectAttributes_GetActiveInViewportOverrides(constPtrThis, guids.NonConstPointer(), ref active);
        GC.KeepAlive(this);
        viewportIds = guids.ToArray();
        return rc;
      }
    }

    /// <summary>
    ///
    /// </summary>
    /// <returns></returns>
    /// <since>9.0</since>
    public bool SetActiveInViewportOverrides(Guid[] viewportIds, bool active)
    {
      IntPtr constPtrThis = ConstPointer();
      var rc = UnsafeNativeMethods.ON_3dmObjectAttributes_SetActiveInViewportOverrides(constPtrThis, viewportIds, viewportIds.Length, active);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    ///
    /// </summary>
    /// <returns></returns>
    /// <since>9.0</since>
    public bool HasActiveInViewportOverride(Guid viewportId, out bool active)
    {
      IntPtr constPtrThis = ConstPointer();
      active = false;
      var rc = UnsafeNativeMethods.ON_3dmObjectAttributes_HasActiveInViewportOverride(constPtrThis, viewportId, ref active);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    ///
    /// </summary>
    /// <returns></returns>
    /// <since>9.0</since>
    public bool AddActiveInViewportOverride(Guid viewportId, bool active)
    {
      IntPtr constPtrThis = ConstPointer();
      var rc = UnsafeNativeMethods.ON_3dmObjectAttributes_AddActiveInViewportOverride(constPtrThis, viewportId, active);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    ///
    /// </summary>
    /// <param name="viewportId"></param>
    /// <param name="active"></param>
    /// <returns></returns>
    /// <since>9.0</since>
    public bool RemoveActiveInViewportOverride(Guid viewportId, bool active)
    {
      IntPtr ptrThis = NonConstPointer();
      bool rc = UnsafeNativeMethods.ON_3dmObjectAttributes_RemoveActiveInViewportOverride(ptrThis, viewportId, active);
      GC.KeepAlive(this);
      return rc;
    }
    #endregion

    /// <summary>
    /// Returns or sets the per-object render meshing parameters, which controls the object's render mesh density.
    /// If this property is null, then the object uses the document's render meshing parameters.
    /// To remove the per-object render meshing parameters, set this property to null.
    /// </summary>
    /// <since>7.6</since>
    public MeshingParameters CustomMeshingParameters
    {
      get
      {
        IntPtr ptr_const_this = ConstPointer();
        IntPtr ptr_meshingparameters = UnsafeNativeMethods.ON_3dmObjectAttributes_CustomRenderMeshParameters(ptr_const_this);
        if (IntPtr.Zero == ptr_meshingparameters)
          return null;
        GC.KeepAlive(this);
        return new MeshingParameters(ptr_meshingparameters);
      }
      set
      {
        IntPtr ptr_this = NonConstPointer();
        IntPtr ptr_const_meshingparameters = IntPtr.Zero;
        if (null != value)
          ptr_const_meshingparameters = value.ConstPointer();
        UnsafeNativeMethods.ON_3dmObjectAttributes_SetCustomRenderMeshParameters(ptr_this, ptr_const_meshingparameters);
        GC.KeepAlive(value);
        GC.KeepAlive(this);
      }
    }

    /// <summary>En/disables the custom meshing parameters enabled state.</summary>
    /// <since>9.0</since>
    public bool EnableCustomMeshingParameters
    {
      get
      {
        IntPtr ptr_const_this = ConstPointer();
        return UnsafeNativeMethods.ON_3dmObjectAttributes_GetEnableCustomRenderMeshParameters(ptr_const_this);
      }
      set
      {
        IntPtr ptr_this = NonConstPointer();
        UnsafeNativeMethods.ON_3dmObjectAttributes_SetEnableCustomRenderMeshParameters(ptr_this, value);
      }
    }

    /*
        /// <summary>
        /// If "this" has attributes (color, plot weight, ...) with "by parent" sources,
        /// then the values of those attributes on parentAttributes are copied.
        /// </summary>
        /// <param name="parentAttributes">-</param>
        /// <param name="controlLimits">
        /// The bits in controlLimits determine which attributes may be copied.
        /// 1: visibility
        /// 2: color
        /// 4: render material
        /// 8: plot color
        /// 0x10: plot weight
        /// 0x20: linetype
        /// </param>
        /// <returns>
        /// The bits in the returned integer indicate which attributes were actually modified.
        /// 1: visibility
        /// 2: color
        /// 4: render material
        /// 8: plot color
        /// 0x10: plot weight
        /// 0x20: linetype.
        /// </returns>
        public int ApplyParentalControl(ObjectAttributes parentAttributes, int controlLimits)
        {
          IntPtr ptr = NonConstPointer();
          IntPtr parentPtr = parentAttributes.ConstPointer();
          return (int)UnsafeNativeMethods.ON_3dmObjectAttributes_ApplyParentalControl(ptr, parentPtr, (uint)controlLimits);
        }
        /// <summary>
        /// If "this" has attributes (color, plot weight, ...) with "by parent" sources,
        /// then the values of those attributes on parentAttributes are copied.
        /// </summary>
        /// <param name="parentAttributes">-</param>
        /// <returns>
        /// The bits in the returned integer indicate which attributes were actually modified.
        /// 1: visibility
        /// 2: color
        /// 4: render material
        /// 8: plot color
        /// 0x10: plot weight
        /// 0x20: linetype.
        /// </returns>
        public int ApplyParentalControl(ObjectAttributes parentAttributes)
        {
          IntPtr ptr = NonConstPointer();
          IntPtr parentPtr = parentAttributes.ConstPointer();
          return (int)UnsafeNativeMethods.ON_3dmObjectAttributes_ApplyParentalControl(ptr, parentPtr, 0xFFFFFFFF);
        }
    */
    /// <summary>
    /// Every object has a Guid (globally unique identifier, also known as UUID, or universally
    /// unique identifier). The default value is Guid.Empty.
    /// <para>
    /// When an object is added to a model, the value is checked.  If the value is Guid.Empty, a
    /// new Guid is created. If the value is not null but it is already used by another object
    /// in the model, a new Guid is created. If the value is not Guid.Empty and it is not used by
    /// another object in the model, then that value persists. When an object is updated, by
    /// a move for example, the value of ObjectId persists.
    /// </para>
    /// <para>This value is the same as the one returned by object.Id.</para>
    /// </summary>
    /// <since>5.0</since>
    public Guid ObjectId
    {
      get
      {
        IntPtr const_ptr_this = ConstPointer();
        Guid rc = UnsafeNativeMethods.ON_3dmObjectAttributes_m_uuid(const_ptr_this);
        GC.KeepAlive(this);
        return rc;
      }
      set
      {
        IntPtr ptr_this = NonConstPointer();
        UnsafeNativeMethods.ON_3dmObjectAttributes_set_m_uuid(ptr_this, value);
        GC.KeepAlive(this);
      }
    }


    const int IDX_NAME = 0;
    const int IDX_URL = 1;
    string GetString(int which)
    {
      IntPtr ptr = ConstPointer();
      using (var sh = new StringHolder())
      {
        IntPtr ptr_string = sh.NonConstPointer();
        UnsafeNativeMethods.ON_3dmObjectAttributes_GetSetString(ptr, which, false, null, ptr_string);
        GC.KeepAlive(this);
        return sh.ToString();
      }
    }
    void SetString(int which, string str)
    {
      IntPtr ptr = NonConstPointer();
      UnsafeNativeMethods.ON_3dmObjectAttributes_GetSetString(ptr, which, true, str, IntPtr.Zero);
      GC.KeepAlive(this);
    }

    /// <summary>
    /// Gets or sets an object optional text name.
    /// <para>More than one object in a model can have the same name and
    /// some objects may have no name.</para>
    /// </summary>
    /// <since>5.0</since>
    public string Name
    {
      get { return GetString(IDX_NAME); }
      set { SetString(IDX_NAME, value); }
    }

    /// <summary>
    /// Objects may have an URL. There are no restrictions on what value this
    /// URL may have. As an example, if the object came from a commercial part
    /// library, the URL might point to the definition of that part.
    /// </summary>
    /// <since>6.8</since>
    public string Url
    {
      get{ return GetString(IDX_URL); }
      set { SetString(IDX_URL, value); }
    }

    /// <summary>
    /// Gets or sets an associated layer index.
    /// <para>Layer definitions in an OpenNURBS model are stored in a layer table.
    /// The layer table is conceptually an array of ON_Layer classes.  Every
    /// OpenNURBS object in a model is on some layer.  The object's layer
    /// is specified by zero based indices into the ON_Layer array.</para>
    /// </summary>
    /// <example>
    /// <code source='examples\vbnet\ex_moveobjectstocurrentlayer.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_moveobjectstocurrentlayer.cs' lang='cs'/>
    /// <code source='examples\py\ex_moveobjectstocurrentlayer.py' lang='py'/>
    /// </example>
    /// <since>5.0</since>
    public int LayerIndex
    {
      get { return GetInt(UnsafeNativeMethods.ObjectAttrsInteger.LayerIndex); }
      set { SetInt(UnsafeNativeMethods.ObjectAttrsInteger.LayerIndex, value); }
    }
    /// <summary>
    /// Gets or sets the linetype index.
    /// <para>Linetype definitions in an OpenNURBS model are stored in a linetype table.
    /// The linetype table is conceptually an array of ON_Linetype classes. Every
    /// OpenNURBS object in a model references some linetype.  The object's linetype
    /// is specified by zero based indices into the ON_Linetype array.</para>
    /// <para>Index 0 is reserved for continuous linetype (no pattern).</para>
    /// </summary>
    /// <since>5.0</since>
    public int LinetypeIndex
    {
      get { return GetInt(UnsafeNativeMethods.ObjectAttrsInteger.LinetypeIndex); }
      set { SetInt(UnsafeNativeMethods.ObjectAttrsInteger.LinetypeIndex, value); }
    }
    /// <summary>
    /// Gets or sets the material index.
    /// <para>If you want something simple and fast, set the index of
    /// the rendering material.</para>
    /// </summary>
    /// <since>5.0</since>
    /// <seealso cref="RenderMaterial"/>
    public int MaterialIndex
    {
      get { return GetInt(UnsafeNativeMethods.ObjectAttrsInteger.MaterialIndex); }
      set { SetInt(UnsafeNativeMethods.ObjectAttrsInteger.MaterialIndex, value); }
    }

    // [skipping]
    // ON_ObjectRenderingAttributes m_rendering_attributes;

    /// <summary>
    /// Determines if the simple material should come from the object or from it's layer.
    /// High quality rendering plug-ins should use m_rendering_attributes.
    /// </summary>
    /// <since>5.0</since>
    /// <seealso cref="RenderMaterial"/>
    public ObjectMaterialSource MaterialSource
    {
      get { return (ObjectMaterialSource)GetInt(UnsafeNativeMethods.ObjectAttrsInteger.MaterialSource); }
      set { SetInt(UnsafeNativeMethods.ObjectAttrsInteger.MaterialSource, (int)value); }
    }

#if RHINO_SDK
    /// <summary>
    /// Gets or sets the section style index.
    /// </summary>
    /// <since>9.0</since>
    public int SectionStyleIndex
    {
      get { return GetInt(UnsafeNativeMethods.ObjectAttrsInteger.SectionStyleIndex); }
      set { SetInt(UnsafeNativeMethods.ObjectAttrsInteger.SectionStyleIndex, value); }
    }
#endif

#if RHINO_SDK
    /// <summary>
    /// Sets the render material for the object - higher level function for setting MaterialSource and MaterialIndex
    /// </summary>
    /// <since>7.8</since>
    public Render.RenderMaterial RenderMaterial
    {
      set
      {
        var doc = value.DocumentOwner;
        if (doc == null)
        {
          throw new ArgumentException("The material is not attached to a document.");
        }

        using (var material = value.ToMaterial(Render.RenderTexture.TextureGeneration.Allow))
        {
          material.RenderMaterialInstanceId = value.Id;

          if (MaterialIndex == -1)
          {
            MaterialIndex = doc.Materials.Add(material);
          }
          else
          {
            doc.Materials.Modify(material, MaterialIndex, true);
          }
        }

        MaterialSource = ObjectMaterialSource.MaterialFromObject;
      }
    }
#endif

    System.Drawing.Color GetColor(UnsafeNativeMethods.ObjectAttrsColor which)
    {
      IntPtr ptr = ConstPointer();
      int argb = UnsafeNativeMethods.ON_3dmObjectAttributes_GetSetColor(ptr, which, false, 0);
      GC.KeepAlive(this);
      return System.Drawing.Color.FromArgb(argb);
    }
    void SetColor(UnsafeNativeMethods.ObjectAttrsColor which, System.Drawing.Color c)
    {
      IntPtr ptr = NonConstPointer();
      int argb = c.ToArgb();
      UnsafeNativeMethods.ON_3dmObjectAttributes_GetSetColor(ptr, which, true, argb);
      GC.KeepAlive(this);
    }

    /// <summary>
    /// Gets all object decals associated with this object.
    /// </summary>
    /// <since>5.10</since>
    public Render.Decals Decals
    {
      get
      {
        if (m_decals == null)
        {
          uint doc_sn = 0;
#if RHINO_SDK
          if ((m__parent is RhinoObject obj) && (obj.Document != null))
            doc_sn = obj.Document.RuntimeSerialNumber;
#endif
          m_decals = new Render.Decals(this, false, doc_sn);
        }

        return m_decals;
      }
    }

    private Render.Decals m_decals;

    /// <summary>
    /// The mapping channel id to use when calling MappingChannel to retrieve the OCS mapping if there is one.
    /// </summary>
    /// <returns>The mapping channel id to use when calling MappingChannel to retrieve the OCS mapping if there is one.</returns>
    /// <since>7.17</since>
    public static int OCSMappingChannelId
    {
      get
      {
        return 100000;
      }
    }

    /// <summary>
    ///
    /// </summary>
    /// <since>8.0</since>
    [Flags]
    public enum ObjectFrameFlags
    {
      /// <summary>
      /// Never returns unset plane.  Will always calculate the plane even if nothing is stored.
      /// </summary>
      Standard = 0,
      /// <summary>
      /// By default, the plane is orientation and rotation only.  But scale transforms are stored if you need them.
      /// </summary>
      IncludeScaleTransforms = 1,
      /// <summary>
      /// The object frame may be stored unset by default.  If this is the case, and you want to know if it really is unset, this will tell you.
      /// </summary>
      ReturnUnset = 2
    }

    /// <since>8.0</since>
    public Plane ObjectFrame()
    {
      var xform = new Transform();
      if (UnsafeNativeMethods.ON_3dmObjectAttributes_ObjectFrame(ConstPointer(), ref xform))
      {
        var plane = Plane.WorldXY;
        plane.Transform(xform);
        return plane;
      }

      GC.KeepAlive(this);
      return Plane.Unset;
    }

    /// <since>8.0</since>
    public void SetObjectFrame(Transform xform)
    {
      UnsafeNativeMethods.ON_3dmObjectAttributes_SetObjectFrame(NonConstPointer(), ref xform);
      GC.KeepAlive(this);
    }

    /// <since>8.0</since>
    public void SetObjectFrame(Plane plane)
    {
      var xform = Geometry.Transform.ChangeBasis(plane, Plane.WorldXY);
      SetObjectFrame(xform);
    }

    /// <summary>
    /// Clears, or resets the rendering attributes.
    /// </summary>
    /// <since>8.28</since>
    public void ClearRenderingAttributes()
    {
      IntPtr ptr_this = NonConstPointer();
      UnsafeNativeMethods.ON_3dmObjectAttributes_ClearRenderingAttributes(ptr_this);
    }

    /// <summary>
    /// Get an object that provides access to mesh modifiers when the attributes is for a File3dmObject.
    /// </summary>
    /// <since>8.0</since>
    public File3dmMeshModifiers File3dmMeshModifiers
    {
      get { return m_file3dm_mesh_modifiers ?? (m_file3dm_mesh_modifiers = new File3dmMeshModifiers(this)); }
    }
    private File3dmMeshModifiers m_file3dm_mesh_modifiers;

    /// <summary>
    /// If you are developing a high quality plug-in renderer, and a user is
    /// assigning a custom render material to this object, then add rendering
    /// material information to the MaterialRefs dictionary.
    ///
    /// Note to developers:
    ///  As soon as the MaterialRefs dictionary contains items rendering
    ///  material queries slow down.  Do not populate the MaterialRefs
    /// dictionary when setting the MaterialIndex will take care of your needs.
    /// </summary>
    /// <since>5.10</since>
    public MaterialRefs MaterialRefs
    {
      get { return m_material_refs ?? (m_material_refs = new MaterialRefs(this)); }
    }
    private MaterialRefs m_material_refs;
    /// <summary>
    /// If ON::color_from_object == ColorSource, then color is the object's display color.
    /// </summary>
    /// <example>
    /// <code source='examples\vbnet\ex_modifyobjectcolor.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_modifyobjectcolor.cs' lang='cs'/>
    /// <code source='examples\py\ex_modifyobjectcolor.py' lang='py'/>
    /// </example>
    /// <since>5.0</since>
    public System.Drawing.Color ObjectColor
    {
      get { return GetColor(UnsafeNativeMethods.ObjectAttrsColor.Color); }
      set { SetColor(UnsafeNativeMethods.ObjectAttrsColor.Color, value); }
    }
    /// <summary>
    /// If plot_color_from_object == PlotColorSource, then PlotColor is the object's plotting color.
    /// </summary>
    /// <since>5.0</since>
    public System.Drawing.Color PlotColor
    {
      get { return GetColor(UnsafeNativeMethods.ObjectAttrsColor.PlotColor); }
      set { SetColor(UnsafeNativeMethods.ObjectAttrsColor.PlotColor, value); }
    }

    /// <summary>
    /// A mapping from any plug-in source is associated with these attributes
    /// Need to do this here to respond correctly to ModifyObjectAttributes event
    /// </summary>
    /// <since>5.10</since>
    public bool HasMapping
    {
      get
      {
        bool rc = UnsafeNativeMethods.ON_3dmObjectAttributes_HasMapping(NonConstPointer());
        GC.KeepAlive(this);
        return rc;
      }
    }

    /// <summary>
    /// Gets the draw color of an object in a file, which is based on the object's color source:
    /// the layer's color, the object's color, or the color of its material (the base color
    /// of a physically based material, else the diffuse color).
    /// Unlike the document overload in Rhino, black and white are never switched to suit
    /// a viewport background.
    /// </summary>
    /// <param name="file">The file that contains the object's layer and material.</param>
    /// <returns>The draw color.</returns>
    /// <since>9.1</since>
    public System.Drawing.Color DrawColor(FileIO.File3dm file)
    {
      return DrawColor(file, Guid.Empty);
    }

    /// <summary>
    /// Gets the draw color of an object in a file, which is based on the object's color source.
    /// See <see cref="DrawColor(FileIO.File3dm)"/>.
    /// </summary>
    /// <param name="file">The file that contains the object's layer and material.</param>
    /// <param name="viewportId">The id of the viewport, for a layer's per-viewport color.</param>
    /// <returns>The draw color.</returns>
    /// <since>9.1</since>
    public System.Drawing.Color DrawColor(FileIO.File3dm file, Guid viewportId)
    {
      IntPtr const_ptr_this = ConstPointer();
      int argb = UnsafeNativeMethods.ON_3dmObjectAttributes_DrawColor(const_ptr_this, file.ConstPointer(), viewportId);
      GC.KeepAlive(this);
      GC.KeepAlive(file);
      return System.Drawing.Color.FromArgb(argb);
    }


#if RHINO_SDK
    /// <summary>
    /// Gets an object's draw color, which is based on the object's color source
    /// </summary>
    /// <param name="document">The object's documnt.</param>
    /// <returns>The draw color.</returns>
    /// <since>5.0</since>
    public System.Drawing.Color DrawColor(RhinoDoc document)
    {
      return DrawColor(document, Guid.Empty);
    }

    /// <summary>
    /// Gets an object's draw color, which is based on the object's color source
    /// </summary>
    /// <param name="document">The object's documnt.</param>
    /// <param name="viewportId">The id of the viewport.</param>
    /// <returns>The draw color.</returns>
    /// <since>5.0</since>
    public System.Drawing.Color DrawColor(RhinoDoc document, Guid viewportId)
    {
      IntPtr const_ptr_this = ConstPointer();
      int argb = UnsafeNativeMethods.CRhinoObjectAttributes_DrawColor(const_ptr_this, document.RuntimeSerialNumber, viewportId);
      GC.KeepAlive(this);
      return System.Drawing.Color.FromArgb(argb);
    }

    /// <since>5.6</since>
    public System.Drawing.Color ComputedPlotColor(RhinoDoc document)
    {
      return ComputedPlotColor(document, Guid.Empty);
    }
    /// <since>5.6</since>
    public System.Drawing.Color ComputedPlotColor(RhinoDoc document, Guid viewportId)
    {
      IntPtr const_ptr_this = ConstPointer();
      int argb = UnsafeNativeMethods.CRhinoObjectAttributes_PlotColor(const_ptr_this, document.RuntimeSerialNumber, viewportId);
      GC.KeepAlive(this);
      return System.Drawing.Color.FromArgb(argb);
    }

    /// <since>5.6</since>
    public double ComputedPlotWeight(RhinoDoc document)
    {
      return ComputedPlotWeight(document, Guid.Empty);
    }
    /// <since>5.6</since>
    public double ComputedPlotWeight(RhinoDoc document, Guid viewportId)
    {
      IntPtr const_ptr_this = ConstPointer();
      double rc = UnsafeNativeMethods.CRhinoObjectAttributes_PlotWeight(const_ptr_this, document.RuntimeSerialNumber, viewportId);
      GC.KeepAlive(this);
      return rc;
    }
#endif

    /// <summary>
    /// Display order used to force objects to be drawn on top or behind each other.
    /// Larger numbers draw on top of smaller numbers.
    /// <para>0  = draw object in standard depth buffered order</para>
    /// <para>&lt;0 = draw object behind "normal" draw order objects</para>
    /// <para>&gt;0 = draw object on top of "normal" draw order objects</para>
    /// </summary>
    /// <example>
    /// <code source='examples\vbnet\ex_displayorder.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_displayorder.cs' lang='cs'/>
    /// <code source='examples\py\ex_displayorder.py' lang='py'/>
    /// </example>
    /// <since>5.10</since>
    public int DisplayOrder
    {
      get
      {
        return GetInt(UnsafeNativeMethods.ObjectAttrsInteger.DisplayOrder);
      }
      set
      {
        SetInt(UnsafeNativeMethods.ObjectAttrsInteger.DisplayOrder, value);
      }
    }

    /// <summary>
    /// Plot weight in millimeters.
    /// =0.0 means use the default width
    /// &lt;0.0 means don't plot (visible for screen display, but does not show on plot)
    /// </summary>
    /// <since>5.0</since>
    public double PlotWeight
    {
      get
      {
        return GetDouble(UnsafeNativeMethods.ObjectAttrsDouble.PlotWeight);
      }
      set
      {
        SetDouble(UnsafeNativeMethods.ObjectAttrsDouble.PlotWeight, value);
      }
    }

    /// <summary>
    /// Used to indicate an object has a decoration (like an arrowhead on a curve)
    /// </summary>
    /// <since>5.0</since>
    public ObjectDecoration ObjectDecoration
    {
      get { return (ObjectDecoration)GetInt(UnsafeNativeMethods.ObjectAttrsInteger.ObjectDecoration); }
      set { SetInt(UnsafeNativeMethods.ObjectAttrsInteger.ObjectDecoration, (int)value); }
    }

    /// <summary>
    /// When a surface object is displayed in wireframe, this controls
    /// how many isoparametric wires are used.
    /// value    number of isoparametric wires
    /// -1       boundary wires (off)
    /// 0        boundary and knot wires
    /// 1        boundary and knot wires and, if there are no interior knots, a single interior wire.
    /// N>=2     boundary and knot wires and (N+1) interior wires.
    /// </summary>
    /// <example>
    /// <code source='examples\vbnet\ex_isocurvedensity.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_isocurvedensity.cs' lang='cs'/>
    /// <code source='examples\py\ex_isocurvedensity.py' lang='py'/>
    /// </example>
    /// <since>5.0</since>
    public int WireDensity
    {
      get { return GetInt(UnsafeNativeMethods.ObjectAttrsInteger.WireDensity); }
      set { SetInt(UnsafeNativeMethods.ObjectAttrsInteger.WireDensity, value); }
    }


    /// <summary>
    /// If ViewportId is nil, the object is active in all viewports. If ViewportId is not nil, then
    /// this object is only active in a specific view. This field is primarily used to assign page
    /// space objects to a specific page, but it can also be used to restrict model space to a
    /// specific view.
    /// </summary>
    /// <since>5.0</since>
    public Guid ViewportId
    {
      get
      {
        IntPtr ptr = ConstPointer();
        Guid rc = UnsafeNativeMethods.ON_3dmObjectAttributes_ViewportId(ptr, false, Guid.Empty);
        GC.KeepAlive(this);
        return rc;
      }
      set
      {
        IntPtr ptr = NonConstPointer();
        UnsafeNativeMethods.ON_3dmObjectAttributes_ViewportId(ptr, true, value);
        GC.KeepAlive(this);
      }
    }

    /// <summary>
    /// The id of the markup the object belongs to, or <see cref="Guid.Empty"/> for an object that is not
    /// part of a markup.
    /// </summary>
    /// <since>9.3</since>
    public Guid MarkupId
    {
      get
      {
        IntPtr const_ptr_this = ConstPointer();
        Guid rc = UnsafeNativeMethods.ON_3dmObjectAttributes_MarkupId(const_ptr_this);
        GC.KeepAlive(this);
        return rc;
      }
    }

    /// <summary>
    /// Starting with V4, objects can be in either model space or page space.
    /// If an object is in page space, then ViewportId is not nil and
    /// identifies the page it is on.
    /// </summary>
    /// <since>5.0</since>
    public ActiveSpace Space
    {
      get { return (ActiveSpace)GetInt(UnsafeNativeMethods.ObjectAttrsInteger.Space); }
      set { SetInt(UnsafeNativeMethods.ObjectAttrsInteger.Space, (int)value); }
    }

    /// <summary>number of groups object belongs to.</summary>
    /// <since>5.0</since>
    public int GroupCount
    {
      get { return GetInt(UnsafeNativeMethods.ObjectAttrsInteger.GroupCount); }
    }


    /// <summary>
    /// Returns an array of GroupCount group indices.  If GroupCount is zero, then GetGroupList() returns null.
    /// </summary>
    /// <returns>An array of group indices. null might be returned in place of an empty array.</returns>
    /// <since>5.0</since>
    public int[] GetGroupList()
    {
      int count = GroupCount;
      if( count < 1 )
        return null;
      int[] rc = new int[count];
      IntPtr ptr = ConstPointer();
      UnsafeNativeMethods.ON_3dmObjectAttributes_GroupList(ptr, rc);
      GC.KeepAlive(this);
      return rc;
    }

    /// <summary>
    /// Determines if an object belong to a group or not.
    /// </summary>
    /// <param name="groupIndex">The index that will be tested.</param>
    /// <returns></returns>
    /// <since>8.11</since>
    public bool IsInGroup(int groupIndex)
    {
      IntPtr ptr = ConstPointer();
      bool rc = UnsafeNativeMethods.ON_3dmObjectAttributes_IsInGroup(ptr, groupIndex);
      GC.KeepAlive(this);
      return rc;
    }

    // [skipping]
    // int TopGroup() const; I'm not sure how this is used
    // BOOL IsInGroup()
    // BOOL IsInGroups()

    const int IDX_ADD_TO_GROUP = 0;
    const int IDX_REMOVE_FROM_GROUP = 1;
    //const int idxRemoveFromTopGroup = 2;
    const int IDX_REMOVE_FROM_ALL_GROUPS = 3;

    /// <summary>
    /// Adds object to the group with specified index by appending index to
    /// group list.
    /// <para>If the object is already in group, nothing is changed.</para>
    /// </summary>
    /// <param name="groupIndex">The index that will be added.</param>
    /// <since>5.0</since>
    public void AddToGroup(int groupIndex)
    {
      IntPtr ptr = NonConstPointer();
      UnsafeNativeMethods.ON_3dmObjectAttributes_GroupOp(ptr, IDX_ADD_TO_GROUP, groupIndex);
      GC.KeepAlive(this);
    }
    /// <summary>
    /// removes object from the group with specified index.
    /// <para>If the object is not in the group, nothing is changed.</para>
    /// </summary>
    /// <param name="groupIndex">The index that will be removed.</param>
    /// <since>5.0</since>
    public void RemoveFromGroup(int groupIndex)
    {
      IntPtr ptr = NonConstPointer();
      UnsafeNativeMethods.ON_3dmObjectAttributes_GroupOp(ptr, IDX_REMOVE_FROM_GROUP, groupIndex);
      GC.KeepAlive(this);
    }

    // [skipping]
    // void RemoveFromTopGroup(); don't understand how this is used

    /// <summary>Removes object from all groups.</summary>
    /// <since>5.0</since>
    public void RemoveFromAllGroups()
    {
      IntPtr ptr = NonConstPointer();
      UnsafeNativeMethods.ON_3dmObjectAttributes_GroupOp(ptr, IDX_REMOVE_FROM_ALL_GROUPS, -1);
      GC.KeepAlive(this);
    }

    // [skipping]
    //  bool FindDisplayMaterialRef(
    //  bool FindDisplayMaterialId(
    //  bool AddDisplayMaterialRef(
    //  bool RemoveDisplayMaterialRef(
    //  void RemoveAllDisplayMaterialRefs();
    //  int DisplayMaterialRefCount() const;
    //  ON_SimpleArray<ON_DisplayMaterialRef> m_dmref;

    #region user strings
    /// <summary>
    /// Attach a user string (key,value combination) to this geometry.
    /// </summary>
    /// <param name="key">id used to retrieve this string.</param>
    /// <param name="value">string associated with key. If null, the key will be removed</param>
    /// <returns>true on success.</returns>
    /// <remarks>
    /// User strings are not subject to copy-on-write. If these attributes are owned by a document object
    /// (see <see cref="Runtime.CommonObject.IsDocumentControlled"/>), the document object's attributes are changed
    /// immediately; no call to <c>RhinoObject.CommitChanges()</c> is required.
    /// </remarks>
    /// <since>5.0</since>
    public bool SetUserString(string key, string value)
    {
      return _SetUserString(key, value);
    }
    /// <summary>
    /// Gets a user string.
    /// </summary>
    /// <param name="key">id used to retrieve the string.</param>
    /// <returns>string associated with the key if successful. null if no key was found.</returns>
    /// <since>5.0</since>
    public string GetUserString(string key)
    {
      return _GetUserString(key);
    }

    /// <since>5.0</since>
    public int UserStringCount
    {
      get
      {
        return _UserStringCount;
      }
    }

    /// <summary>
    /// Gets an independent copy of the collection of (user text key, user text value) pairs attached to this object.
    /// </summary>
    /// <returns>A collection of key strings and values strings. This </returns>
    /// <since>5.0</since>
    public System.Collections.Specialized.NameValueCollection GetUserStrings()
    {
      return _GetUserStrings();
    }

    /// <summary>
    /// Removes a user string.
    /// </summary>
    /// <param name="key">id of the string to remove.</param>
    /// <returns>true on success.</returns>
    /// <remarks>
    /// User strings are not subject to copy-on-write. If these attributes are owned by a document object
    /// (see <see cref="Runtime.CommonObject.IsDocumentControlled"/>), the document object's attributes are changed
    /// immediately; no call to <c>RhinoObject.CommitChanges()</c> is required.
    /// </remarks>
    /// <since>6.0</since>
    public bool DeleteUserString(string key)
    {
      return SetUserString(key, null);
    }

    /// <summary>
    /// Removes all user strings.
    /// </summary>
    /// <remarks>
    /// User strings are not subject to copy-on-write. If these attributes are owned by a document object
    /// (see <see cref="Runtime.CommonObject.IsDocumentControlled"/>), the document object's attributes are changed
    /// immediately; no call to <c>RhinoObject.CommitChanges()</c> is required.
    /// </remarks>
    /// <since>6.0</since>
    public void DeleteAllUserStrings()
    {
      _DeleteAllUserStrings();
    }
    #endregion
  }
}
