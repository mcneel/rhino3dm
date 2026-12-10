#pragma warning disable 1591
using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

#if RHINO_SDK
namespace Rhino.Display
{
  /// <summary>
  /// Description of a how Rhino will display in a viewport. These are the modes
  /// that are listed under "Advanced display" in the options dialog.
  /// </summary>
  [Serializable]
  public class DisplayModeDescription : IDisposable, ISerializable
  {
    #region pointer tracking
    // A local copy of a DisplayAttrsMgrListDesc is made every time
    // so we don't need to worry about it being deleted by core Rhino
    private IntPtr m_ptr; // DisplayAttrsMgrListDesc*

    internal DisplayModeDescription(IntPtr ptr)
    {
      m_ptr = ptr;
    }

    private DisplayModeDescription(SerializationInfo info, StreamingContext context)
    {
      m_ptr = UnsafeNativeMethods.DisplayAttrsMgrListDesc_New();
      InMenu = info.GetBoolean("InMenu");
      SupportsShadeCommand = info.GetBoolean("SupportsShadeCommand");
      SupportsShading = info.GetBoolean("SupportsShading");
      AllowObjectAssignment = info.GetBoolean("AllowObjectAssignment");
      ShadedPipelineRequired = info.GetBoolean("ShadedPipelineRequired");
      WireframePipelineRequired = info.GetBoolean("WireframePipelineRequired");
      PipelineLocked = info.GetBoolean("PipelineLocked");

      Rhino.Display.DisplayPipelineAttributes attrs = info.GetValue("DisplayAttributes", typeof(Rhino.Display.DisplayPipelineAttributes)) as Rhino.Display.DisplayPipelineAttributes;
      Rhino.Display.DisplayPipelineAttributes current = DisplayAttributes;
      current.CopyContents(attrs);
    }

    [SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
    void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
    {
      info.AddValue("InMenu", InMenu);
      info.AddValue("SupportsShadeCommand", SupportsShadeCommand);
      info.AddValue("SupportsShading", SupportsShading);
      info.AddValue("AllowObjectAssignment", AllowObjectAssignment);
      info.AddValue("ShadedPipelineRequired", ShadedPipelineRequired);
      info.AddValue("WireframePipelineRequired", WireframePipelineRequired);
      info.AddValue("PipelineLocked", PipelineLocked);

      info.AddValue("DisplayAttributes", DisplayAttributes);
    }


    ~DisplayModeDescription()
    {
      Dispose(false);
    }

    internal IntPtr ConstPointer() { return m_ptr; }
    internal IntPtr NonConstPointer() { return m_ptr; }

    internal IntPtr DisplayAttributeConstPointer()
    {
      IntPtr pConstThis = ConstPointer();
      return UnsafeNativeMethods.DisplayAttrsMgrListDesc_DisplayAttributes(pConstThis);
    }
    internal IntPtr DisplayAttributeNonConstPointer()
    {
      IntPtr pThis = NonConstPointer();
      return UnsafeNativeMethods.DisplayAttrsMgrListDesc_DisplayAttributes(pThis);
    }

    /// <since>5.0</since>
    public void Dispose()
    {
      Dispose(true);
      GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
      if (IntPtr.Zero != m_ptr)
      {
        UnsafeNativeMethods.DisplayAttrsMgrListDesc_Delete(m_ptr);
        m_ptr = IntPtr.Zero;
      }
    }
#endregion

    #region statics
    /// <summary>
    /// Gets all display mode descriptions that Rhino currently knows about.
    /// </summary>
    /// <returns>
    /// Copies of all of the display mode descriptions. If you want to modify
    /// these descriptions, you must call UpdateDisplayMode or AddDisplayMode.
    /// </returns>
    /// <example>
    /// <code source='examples\vbnet\ex_advanceddisplay.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_advanceddisplay.cs' lang='cs'/>
    /// <code source='examples\py\ex_advanceddisplay.py' lang='py'/>
    /// </example>
    /// <since>5.0</since>
    public static DisplayModeDescription[] GetDisplayModes()
    {
      IntPtr pDisplayAttrsMgrList = UnsafeNativeMethods.DisplayAttrsMgrList_New();
      int count = UnsafeNativeMethods.CRhinoDisplayAttrsMgr_GetDisplayAttrsList(pDisplayAttrsMgrList);
      if (count < 1)
        return new DisplayModeDescription[0];
      DisplayModeDescription[] rc = new DisplayModeDescription[count];
      for (int i = 0; i < count; i++)
      {
        IntPtr pDisplayMode = UnsafeNativeMethods.DisplayAttrsMgrListDesc_NewFromList(pDisplayAttrsMgrList, i);
        if (pDisplayMode != IntPtr.Zero)
          rc[i] = new DisplayModeDescription(pDisplayMode);
      }
      UnsafeNativeMethods.DisplayAttrsMgrList_Delete(pDisplayAttrsMgrList);
      return rc;
    }

    /// <summary>
    /// Gets a display mode description by id.
    /// </summary>
    /// <param name="id">The id of the display mode.</param>
    /// <returns>The display mode description if found, null otherwise.</returns>
    /// <since>5.0</since>
    public static DisplayModeDescription GetDisplayMode(Guid id)
    {
      IntPtr pDisplayMode = UnsafeNativeMethods.DisplayAttrsMgrListDesc_FindById(id);
      if (pDisplayMode != IntPtr.Zero)
        return new DisplayModeDescription(pDisplayMode);
      return null;
    }

    /// <summary>
    /// Finds a display mode description by its English name.
    /// </summary>
    /// <param name="englishName">The English name of the display mode.</param>
    /// <returns>The display mode description if found, null otherwise.</returns>
    /// <since>5.0</since>
    public static DisplayModeDescription FindByName(string englishName)
    {
      DisplayModeDescription[] modes = GetDisplayModes();
      if (modes != null)
      {
        for (int i = 0; i < modes.Length; i++)
        {
          if( string.Compare( modes[i].EnglishName, englishName, StringComparison.OrdinalIgnoreCase )== 0 )
            return modes[i];
        }
      }
      return null;
    }

    /// <summary>
    /// Adds a new display mode from an existing description. Note that this only
    /// registers the mode in memory; call UpdateDisplayMode to persist it to disk.
    /// </summary>
    /// <param name="displayMode">The display mode description to add.</param>
    /// <returns>The id of the new display mode if successful. Guid.Empty on error.</returns>
    /// <since>5.0</since>
    public static Guid AddDisplayMode(DisplayModeDescription displayMode)
    {
      IntPtr pDisplayMode = displayMode.NonConstPointer();
      Guid rc = UnsafeNativeMethods.CRhinoDisplayAttrsMgr_Add(pDisplayMode);
      GC.KeepAlive(displayMode);
      return rc;
    }

    /// <summary>
    /// Adds a new display mode. Note that this only registers the mode in memory;
    /// call UpdateDisplayMode to persist it to disk.
    /// </summary>
    /// <param name="name">The name of the new display mode.</param>
    /// <returns>The id of the new display mode if successful. Guid.Empty on error.</returns>
    /// <since>6.7</since>
    public static Guid AddDisplayMode(string name)
    {
      if (string.IsNullOrEmpty(name))
        return Guid.Empty;
      return UnsafeNativeMethods.CRhinoDisplayAttrsMgr_Add2(name);
    }

    /// <summary>
    /// Copies an existing display mode. Note that this only registers the new mode
    /// in memory; call UpdateDisplayMode to persist it to disk.
    /// </summary>
    /// <param name="id">The id of the existing display mode to copy.</param>
    /// <param name="name">The name of the new display mode.</param>
    /// <returns>The id of the new display mode if successful. Guid.Empty on error.</returns>
    /// <since>6.7</since>
    public static Guid CopyDisplayMode(Guid id, string name)
    {
      if (string.IsNullOrEmpty(name))
        return Guid.Empty;
      return UnsafeNativeMethods.CRhinoDisplayAttrsMgr_Copy(id, name);
    }

    /// <summary>
    /// Updates an existing display mode and immediately saves it to disk. Call this
    /// after AddDisplayMode/CopyDisplayMode or changing DisplayAttributes to persist
    /// the change; otherwise an unrelated settings save elsewhere in Rhino can reload
    /// the display mode list from disk and silently discard the unsaved mode.
    /// </summary>
    /// <param name="displayMode">The display mode description to update.</param>
    /// <returns>true if successful, false otherwise.</returns>
    /// <example>
    /// <code source='examples\vbnet\ex_advanceddisplay.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_advanceddisplay.cs' lang='cs'/>
    /// <code source='examples\py\ex_advanceddisplay.py' lang='py'/>
    /// </example>
    /// <since>5.0</since>
    public static bool UpdateDisplayMode(DisplayModeDescription displayMode)
    {
      IntPtr pConstDisplayMode = displayMode.ConstPointer();
      bool rc = UnsafeNativeMethods.CRhinoDisplayAttrsMgr_Update(pConstDisplayMode);
      GC.KeepAlive(displayMode);
      return rc;
    }

    /// <summary>
    /// Updates an existing display mode.
    /// </summary>
    /// <param name="displayMode">The display mode description to update.</param>
    /// <param name="bSave">True to save the display mode to disk, false otherwise.</param>
    /// <returns>true if successful, false otherwise.</returns>
    /// <since>9.0</since>
    public static bool UpdateDisplayMode(DisplayModeDescription displayMode, bool bSave)
    {
      IntPtr pConstDisplayMode = displayMode.ConstPointer();
      bool rc = UnsafeNativeMethods.CRhinoDisplayAttrsMgr_Update2(pConstDisplayMode, bSave);
      GC.KeepAlive(displayMode);
      return rc;
    }

    /// <summary>
    /// Saves all display modes to disk.
    /// </summary>
    /// <since>9.0</since>
    public static void SaveDisplayModes()
    {
      UnsafeNativeMethods.CRhinoDisplayAttrsMgr_SaveProfile();
    }

    /// <summary>
    /// Deletes an existing display mode.
    /// </summary>
    /// <param name="id">The id of the existing display mode to delete.</param>
    /// <returns>true if successful, false otherwise.</returns>
    /// <since>5.0</since>
    /// <deprecated>7.0</deprecated>
    [Obsolete("Use DisplayModeDescription.DeleteDisplayMode")]
    public static bool DeleteDiplayMode(Guid id)
    {
      return DeleteDisplayMode(id);
    }

    /// <summary>
    /// Deletes an existing display mode.
    /// </summary>
    /// <param name="id">The id of the existing display mode to delete.</param>
    /// <returns>true if successful, false otherwise.</returns>
    /// <since>7.0</since>
    public static bool DeleteDisplayMode(Guid id)
    {
      return UnsafeNativeMethods.CRhinoDisplayAttrsMgr_DeleteDescription(id);
    }

    /// <summary>
    /// Imports a DisplayModeDescription from a Windows-style .ini file.
    /// </summary>
    /// <param name="filename">The name of the file to import.</param>
    /// <returns>The id of the DisplayModeDescription if successful.</returns>
    /// <since>6.0</since>
    public static Guid ImportFromFile(string filename)
    {
      return ImportFromFile(filename, false);
    }

    /// <summary>
    /// Imports a DisplayModeDescription from a Windows-style .ini file.
    /// </summary>
    /// <param name="filename">The name of the file to import.</param>
    /// <param name="interactive">True to show user interface messages, false to suppress any user interface messages.</param>
    /// <returns>The id of the DisplayModeDescription if successful.</returns>
    /// <since>8.27</since>
    public static Guid ImportFromFile(string filename, bool interactive)
    {
      if (string.IsNullOrEmpty(filename))
        return Guid.Empty;
      return UnsafeNativeMethods.RHC_RhImportDisplayAttrsMgrListDesc(filename, interactive);
    }

    /// <summary>
    /// Exports a DisplayModeDescription to a Windows-style .ini file.
    /// </summary>
    /// <param name="displayMode">The DisplayModeDescription to export.</param>
    /// <param name="filename">The name of the file to create.</param>
    /// <returns></returns>
    /// <since>6.0</since>
    public static bool ExportToFile(DisplayModeDescription displayMode, string filename)
    {
      if (null == displayMode || string.IsNullOrEmpty(filename))
        return false;
      return UnsafeNativeMethods.RHC_RhExportDisplayAttrsMgrListDesc(displayMode.Id, filename);
    }

    #endregion

    
    #region properties
    const int idxSupportsShadeCmd = 0;
    const int idxSupportsShading = 1;
    const int idxAddToMenu = 2;
    const int idxAllowObjectAssignment = 3;
    const int idxShadedPipelineRequired = 4;
    const int idxWireframePipelineRequired = 5;
    const int idxPipelineLocked = 6;

    bool GetBool(int which)
    {
      IntPtr pConstThis = ConstPointer();
      bool rc = UnsafeNativeMethods.DisplayAttrsMgrListDesc_GetBool(pConstThis, which);
      GC.KeepAlive(this);
      return rc;
    }
    void SetBool(int which, bool b)
    {
      IntPtr pThis = NonConstPointer();
      UnsafeNativeMethods.DisplayAttrsMgrListDesc_SetBool(pThis, which, b);
      GC.KeepAlive(this);
    }

    /// <since>5.0</since>
    public bool InMenu
    {
      get { return GetBool(idxAddToMenu); }
      set { SetBool(idxAddToMenu, value); }
    }
    /// <since>5.0</since>
    public bool SupportsShadeCommand
    {
      get { return GetBool(idxSupportsShadeCmd); }
      set { SetBool(idxSupportsShadeCmd, value); }
    }
    /// <since>5.0</since>
    public bool SupportsShading
    {
      get { return GetBool(idxSupportsShading); }
      set { SetBool(idxSupportsShading, value); }
    }
    /// <since>5.0</since>
    public bool AllowObjectAssignment
    {
      get { return GetBool(idxAllowObjectAssignment); }
      set { SetBool(idxAllowObjectAssignment, value); }
    }
    /// <since>5.0</since>
    public bool ShadedPipelineRequired
    {
      get { return GetBool(idxShadedPipelineRequired); }
      set { SetBool(idxShadedPipelineRequired, value); }
    }
    /// <since>5.0</since>
    public bool WireframePipelineRequired
    {
      get { return GetBool(idxWireframePipelineRequired); }
      set { SetBool(idxWireframePipelineRequired, value); }
    }
    /// <since>5.0</since>
    public bool PipelineLocked
    {
      get { return GetBool(idxPipelineLocked); }
      set { SetBool(idxPipelineLocked, value); }
    }

    
    /// <summary>
    /// Returns true if the display mode is technical.
    /// </summary>
    /// <returns></returns>
    public bool IsTechnical => UnsafeNativeMethods.CDisplayPipelineAttributes_IsTechnical(Id);
    
    DisplayPipelineAttributes m_display_attrs;
    /// <example>
    /// <code source='examples\vbnet\ex_advanceddisplay.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_advanceddisplay.cs' lang='cs'/>
    /// <code source='examples\py\ex_advanceddisplay.py' lang='py'/>
    /// </example>
    /// <since>5.0</since>
    public DisplayPipelineAttributes DisplayAttributes
    {
      get { return m_display_attrs ?? (m_display_attrs = new DisplayPipelineAttributes(this)); }
    }

    /// <since>5.0</since>
    public string EnglishName
    {
      get { return DisplayAttributes.EnglishName; }
      set { DisplayAttributes.EnglishName = value; }
    }
    /// <since>5.0</since>
    public Guid Id
    {
      get { return DisplayAttributes.Id; }
    }

    /// <since>5.0</since>
    public string LocalName
    {
      get { return DisplayAttributes.LocalName; }
    }

    static Guid SpecialModeId(UnsafeNativeMethods.DisplayModeSpecialType type)
      => UnsafeNativeMethods.ON_MaterialRef_DisplayModeSpecialType(type);

    /// <since>6.26</since>
    public static Guid ArtisticId => SpecialModeId(UnsafeNativeMethods.DisplayModeSpecialType.Artistic);

    /// <since>6.0</since>
    public static Guid GhostedId => SpecialModeId(UnsafeNativeMethods.DisplayModeSpecialType.Ghosted);

    /// <since>6.0</since>
    public static Guid PenId => SpecialModeId(UnsafeNativeMethods.DisplayModeSpecialType.Pen);

    /// <since>6.0</since>
    public static Guid RenderedId => SpecialModeId(UnsafeNativeMethods.DisplayModeSpecialType.Rendered);

    /// <since>6.0</since>
    public static Guid RenderedShadowsId => SpecialModeId(UnsafeNativeMethods.DisplayModeSpecialType.RenderedShadows);

    /// <since>6.0</since>
    public static Guid ShadedId => SpecialModeId(UnsafeNativeMethods.DisplayModeSpecialType.Shaded);

    /// <since>6.0</since>
    public static Guid TechId => SpecialModeId(UnsafeNativeMethods.DisplayModeSpecialType.Tech);

    /// <since>6.0</since>
    public static Guid WireframeId => SpecialModeId(UnsafeNativeMethods.DisplayModeSpecialType.Wireframe);

    /// <since>6.0</since>
    public static Guid XRayId => SpecialModeId(UnsafeNativeMethods.DisplayModeSpecialType.XRay);

    /// <since>6.0</since>
    public static Guid AmbientOcclusionId => SpecialModeId(UnsafeNativeMethods.DisplayModeSpecialType.AmbientOcclusion);

    /// <since>6.0</since>
    public static Guid RaytracedId => SpecialModeId(UnsafeNativeMethods.DisplayModeSpecialType.Raytraced);

    /// <since>8.14</since>
    public static Guid MonochromeId => SpecialModeId(UnsafeNativeMethods.DisplayModeSpecialType.Monochrome);
    #endregion

  }
}
#endif
