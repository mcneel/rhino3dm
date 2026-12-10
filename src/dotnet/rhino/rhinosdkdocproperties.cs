#pragma warning disable 1591
using Rhino.Runtime.InteropWrappers;
using System;
using System.Collections.Generic;
using System.Linq;

#if RHINO_SDK
namespace Rhino.DocObjects.Tables
{
  /// <summary>
  /// Contains all named construction planes in a rhino document.
  /// <para>This class cannot be inherited.</para>
  /// </summary>
  public sealed class NamedConstructionPlaneTable : IEnumerable<ConstructionPlane>, Collections.IRhinoTable<ConstructionPlane>
  {
    private readonly RhinoDoc m_doc;
    internal NamedConstructionPlaneTable(RhinoDoc doc)
    {
      m_doc = doc;
    }

    /// <summary>Gets the document that owns this table.</summary>
    /// <since>5.0</since>
    public RhinoDoc Document
    {
      get { return m_doc; }
    }

    /// <summary>Number of construction planes in the table.</summary>
    /// <since>5.0</since>
    public int Count
    {
      get
      {
        return UnsafeNativeMethods.CRhinoDocProperties_CPlaneCount(m_doc.RuntimeSerialNumber);
      }
    }

    /// <summary>
    /// Conceptually, the named construction plane table is an array of ConstructionPlanes
    /// and their associated names. The operator[] can be used to get individual ConstructionPlanes.
    /// </summary>
    /// <param name="index">Zero based array index.</param>
    /// <returns>
    /// A construction plane at the index, or null on error.
    /// </returns>
    public ConstructionPlane this[int index]
    {
      get
      {
        IntPtr ptr_construction_plane = UnsafeNativeMethods.CRhinoDocProperties_GetCPlane(m_doc.RuntimeSerialNumber, index);
        return ConstructionPlane.FromIntPtr(ptr_construction_plane);
      }
    }

    /// <summary>Finds a named construction plane.</summary>
    /// <param name="name">
    /// Name of construction plane to search for.
    /// </param>
    /// <returns>
    /// &gt;=0 index of the construction plane with the given name.
    /// -1 no construction plane found with the given name.
    /// </returns>
    /// <since>5.0</since>
    public int Find(string name)
    {
      return UnsafeNativeMethods.CRhinoDocProperties_FindCPlane(m_doc.RuntimeSerialNumber, name);
    }

    /// <summary>
    /// Adds named construction plane to document.
    /// </summary>
    /// <param name="name">
    /// If name is empty, a unique name is automatically created.
    /// If there is already a named construction plane with the same name, that 
    /// construction plane is replaced.
    /// </param>
    /// <param name="plane">The plane value.</param>
    /// <returns>
    /// 0 based index of named construction plane.
    /// -1 on failure.
    /// </returns>
    /// <since>5.0</since>
    public int Add(string name, Geometry.Plane plane)
    {
      return UnsafeNativeMethods.CRhinoDocProperties_AddCPlane(m_doc.RuntimeSerialNumber, name, ref plane);
    }

    /// <summary>
    /// Adds named construction plane to document.
    /// </summary>
    /// <param name="constructionPlane">The construction plane value.</param>
    /// <returns>
    /// 0 based index of named construction plane.
    /// -1 on failure.
    /// </returns>
    /// <since>8.18</since>
    public int Add(ConstructionPlane constructionPlane)
    {
      IntPtr constPtr = constructionPlane.CopyToNative();
      try
      {
        return UnsafeNativeMethods.CRhinoDocProperties_AddNamedConstructionPlane(m_doc.RuntimeSerialNumber, constPtr);
      }
      finally 
      {
        UnsafeNativeMethods.ON_3dmConstructionPlane_Delete(constPtr);
      }
    }

    /// <summary>
    /// Remove named construction plane from the document.
    /// </summary>
    /// <param name="index">zero based array index.</param>
    /// <returns>true if successful.</returns>
    /// <since>5.0</since>
    public bool Delete(int index)
    {
      return UnsafeNativeMethods.CRhinoDocProperties_RemoveCPlane(m_doc.RuntimeSerialNumber, index);
    }

    /// <summary>
    /// Remove named construction plane from the document.
    /// </summary>
    /// <param name="name">name of the construction plane.</param>
    /// <returns>true if successful.</returns>
    /// <since>5.0</since>
    public bool Delete(string name)
    {
      int index = Find(name);
      return Delete(index);
    }

    #region enumerator
    /// <since>5.0</since>
    public IEnumerator<ConstructionPlane> GetEnumerator()
    {
      return new Collections.TableEnumerator<NamedConstructionPlaneTable, ConstructionPlane>(this);
    }
    /// <since>5.0</since>
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
      return new Collections.TableEnumerator<NamedConstructionPlaneTable, ConstructionPlane>(this);
    }
    #endregion
  }

  /// <summary>
  /// All named views in a rhino document.
  /// </summary>
  public sealed class NamedViewTable : IEnumerable<ViewInfo>, Collections.IRhinoTable<ViewInfo>
  {
    private readonly RhinoDoc m_doc;
    internal NamedViewTable(RhinoDoc doc)
    {
      m_doc = doc;
    }

    /// <summary>Document that owns this table.</summary>
    /// <since>5.0</since>
    public RhinoDoc Document
    {
      get { return m_doc; }
    }

    /// <summary>Number of named views in the table.</summary>
    /// <since>5.0</since>
    public int Count
    {
      get
      {
        return UnsafeNativeMethods.CRhinoDocProperties_NamedViewCount(m_doc.RuntimeSerialNumber);
      }
    }

    /// <summary>
    /// Conceptually, the named view table is an array of ViewInfo and their associated names.
    /// The indexing operator ([] in C#) can be used to get individual ViewInfo items.
    /// </summary>
    /// <param name="index">Zero based array index.</param>
    /// <returns>The view that was found.</returns>
    public ViewInfo this[int index]
    {
      get
      {
        IntPtr ptr_viewinfo = UnsafeNativeMethods.CRhinoDocProperties_GetNamedView(m_doc.RuntimeSerialNumber, index);
        if (IntPtr.Zero == ptr_viewinfo)
          return null;
        return new ViewInfo(m_doc, index);
      }
    }

    /// <summary>Finds a named view.</summary>
    /// <param name="name">name to search for.</param>
    /// <returns>
    /// &gt;=0 index of the found named view
    /// -1 no named view found.
    /// </returns>
    /// <since>5.0</since>
    public int FindByName(string name)
    {
      return UnsafeNativeMethods.CRhinoDocProperties_FindNamedView(m_doc.RuntimeSerialNumber, name);
    }

    /// <summary>
    /// Adds named view to document which is based on an existing viewport.
    /// </summary>
    /// <param name="name">
    /// If name is empty, a unique name is automatically created.
    /// If there is already a named view with the same name, that view is replaced.
    /// </param>
    /// <param name="viewportId">
    /// Id of an existing viewport in the document. View information is copied from this viewport.</param>
    /// <returns>
    /// 0 based index of named view.
    /// -1 on failure.
    /// </returns>
    /// <example>
    /// <code source='examples\vbnet\ex_addnamedview.vb' lang='vbnet'/>
    /// <code source='examples\cs\ex_addnamedview.cs' lang='cs'/>
    /// <code source='examples\py\ex_addnamedview.py' lang='py'/>
    /// </example>
    /// <since>5.0</since>
    public int Add(string name, Guid viewportId)
    {
      return UnsafeNativeMethods.CRhinoDocProperties_AddNamedView(m_doc.RuntimeSerialNumber, name, viewportId);
    }

    /// <since>5.0</since>
    public int Add(ViewInfo view)
    {
      IntPtr ptr_const_view = view.ConstPointer();
      int rc = UnsafeNativeMethods.CRhinoDocProperties_AddNamedView2(m_doc.RuntimeSerialNumber, ptr_const_view);
      GC.KeepAlive(view);
      return rc;
    }

    /// <summary>Remove named view from the document.</summary>
    /// <param name="index">index of the named view in the named view table.</param>
    /// <returns>true if successful.</returns>
    /// <since>5.0</since>
    public bool Delete(int index)
    {
      return UnsafeNativeMethods.CRhinoDocProperties_RemoveNamedView(m_doc.RuntimeSerialNumber, index);
    }

    /// <summary>Remove named view from the document.</summary>
    /// <param name="name">name of the view.</param>
    /// <returns>true if successful.</returns>
    /// <since>5.0</since>
    public bool Delete(string name)
    {
      int index = FindByName(name);
      return Delete(index);
    }

    /// <summary>
    /// Renames a named view.
    /// </summary>
    /// <param name="index">Index of the named view in the named view table.</param>
    /// <param name="newName">The new name.</param>
    /// <returns>true if successful, false otherwise.</returns>
    /// <since>7.0</since>
    public bool Rename(int index, string newName)
    {
      return UnsafeNativeMethods.CRhinoDocProperties_RenameNamedView(m_doc.RuntimeSerialNumber, index, newName);
    }

    /// <summary>
    /// Renames a named view.
    /// </summary>
    /// <param name="oldName">The name of a named view in the named view table.</param>
    /// <param name="newName">The new name.</param>
    /// <returns>true if successful, false otherwise.</returns>
    /// <since>7.0</since>
    public bool Rename(string oldName, string newName)
    {
      int index = FindByName(oldName);
      return Rename(index, newName);
    }

    /// <summary>
    /// Sets the MainViewport of a standard RhinoView to a named views settings
    /// </summary>
    /// <param name="index"></param>
    /// <param name="viewport"></param>
    /// <returns></returns>
    /// 
    /// <since>6.0</since>
    public bool Restore(int index, Display.RhinoViewport viewport)
    {
      IntPtr ptr_const_viewport = viewport.NonConstPointer();
      bool rc = UnsafeNativeMethods.RHC_RhinoRestoreNamedView(m_doc.RuntimeSerialNumber, index, ptr_const_viewport, false, false, false, 0, 0.0, 0);
      GC.KeepAlive(viewport);
      return rc;
    }

    /// <since>6.0</since>
    public bool RestoreWithAspectRatio(int index, Display.RhinoViewport viewport)
    {
      IntPtr ptr_const_viewport = viewport.NonConstPointer();
      bool rc = UnsafeNativeMethods.RHC_RhinoRestoreNamedView(m_doc.RuntimeSerialNumber, index, ptr_const_viewport, true, false, false, 0, 0.0, 0);
      GC.KeepAlive(viewport);
      return rc;
    }

    /// <since>6.0</since>
    public bool RestoreAnimatedConstantSpeed(int index, Display.RhinoViewport viewport, double units_per_frame, int ms_delay)
    {
      IntPtr ptr_const_viewport = viewport.NonConstPointer();
      bool rc = UnsafeNativeMethods.RHC_RhinoRestoreNamedView(m_doc.RuntimeSerialNumber, index, ptr_const_viewport, false, true, true, 10, units_per_frame, ms_delay);
      GC.KeepAlive(viewport);
      return rc;
    }

    /// <since>6.0</since>
    public bool RestoreAnimatedConstantTime(int index, Display.RhinoViewport viewport, int frames, int ms_delay)
    {
      IntPtr ptr_const_viewport = viewport.NonConstPointer();
      bool rc = UnsafeNativeMethods.RHC_RhinoRestoreNamedView(m_doc.RuntimeSerialNumber, index, ptr_const_viewport, false, true, false, frames, 1.0, ms_delay);
      GC.KeepAlive(viewport);
      return rc;
    }

    /// <since>5.0</since>
    /// <deprecated>6.0</deprecated>
    [Obsolete("Support for backgroundBitmap is ended")]
    public bool Restore(int index, Display.RhinoView view, bool backgroundBitmap)
    {
      if (view is Display.RhinoPageView)
        throw new Exception("Use form of Restore that takes a RhinoViewport for layout views");
      return Restore(index, view.MainViewport, backgroundBitmap);
    }

    /// <since>5.9</since>
    /// <deprecated>6.0</deprecated>
    [Obsolete("Support for backgroundBitmap is ended")]
    public bool Restore(int index, Display.RhinoViewport viewport, bool backgroundBitmap)
    {
      IntPtr ptr_const_viewport = viewport.NonConstPointer();
      bool rc = UnsafeNativeMethods.RHC_RhinoRestoreNamedView(m_doc.RuntimeSerialNumber, index, ptr_const_viewport, false, false, false, 0, 0.0, 0);
      GC.KeepAlive(viewport);
      return rc;
    }

    /// <since>5.0</since>
    /// <deprecated>6.0</deprecated>
    [Obsolete("Support for backgroundBitmap is ended")]
    public bool RestoreAnimated(int index, Display.RhinoView view, bool backgroundBitmap)
    {
      return RestoreAnimated(index, view, backgroundBitmap, 100, 10);
    }

    /// <since>5.0</since>
    /// <deprecated>6.0</deprecated>
    [Obsolete("Support for backgroundBitmap is ended")]
    public bool RestoreAnimated(int index, Display.RhinoView view, bool backgroundBitmap, int frames, int frameRate)
    {
      if (view is Display.RhinoPageView)
        throw new Exception("Use form of RestoreAnimated that takes a RhinoViewport for layout views");
      return RestoreAnimated(index, view.MainViewport, backgroundBitmap, frames, frameRate);
    }

    /// <since>5.9</since>
    /// <deprecated>6.0</deprecated>
    [Obsolete("Support for backgroundBitmap is ended")]
    public bool RestoreAnimated(int index, Display.RhinoViewport viewport, bool backgroundBitmap)
    {
      return RestoreAnimated(index, viewport, backgroundBitmap, 100, 10);
    }

    /// <since>5.9</since>
    /// <deprecated>6.0</deprecated>
    [Obsolete("Support for backgroundBitmap is ended")]
    public bool RestoreAnimated(int index, Display.RhinoViewport viewport, bool backgroundBitmap, int frames, int frameRate)
    {
      IntPtr ptr_const_viewport = viewport.NonConstPointer();
      bool rc = UnsafeNativeMethods.RHC_RhinoRestoreNamedView(m_doc.RuntimeSerialNumber, index, ptr_const_viewport, false, true, false, frames, 1.0, frameRate);
      GC.KeepAlive(viewport);
      return rc;
    }

    /// <summary>
    /// Returns the current selection in the Named Views panel. If more than one such panel is open,
    /// it will return the selection in the most recently opened panel.
    /// </summary>
    /// <since>8.5</since>
    public string[] Selection
    {
      get
      {
        using (var names = new ClassArrayString())
        {
          UnsafeNativeMethods.CRhinoDocProperties_GetNamedViewSelection(m_doc.RuntimeSerialNumber, names.NonConstPointer());
          return names.ToArray();
        }
      }
    }

    #region enumerator
    /// <since>5.0</since>
    public IEnumerator<ViewInfo> GetEnumerator()
    {
      return new Collections.TableEnumerator<NamedViewTable, ViewInfo>(this);
    }
    /// <since>5.0</since>
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
      return new Collections.TableEnumerator<NamedViewTable, ViewInfo>(this);
    }
    #endregion

  }

    /// <summary>
    /// All named positions in a rhino document.
    /// </summary>
    public sealed class NamedPositionTable
    {
        private readonly RhinoDoc m_doc;

        internal NamedPositionTable(RhinoDoc doc)
        {
            m_doc = doc;
        }

        /// <summary>Document that owns this table.</summary>
        /// <since>6.0</since>
        public RhinoDoc Document
        {
            get { return m_doc; }
        }

        /// <summary>Number of Named Positions in the table.</summary>
        /// <since>6.0</since>
        public int Count
        {
            get
            {
                return UnsafeNativeMethods.RhNamedPosition_Count(m_doc.RuntimeSerialNumber);
            }
        }

        /// <summary>Array of Named Position Guids.</summary>
        /// <returns>
        /// Guid array of each Named Position in the document.
        /// </returns>
        /// <since>6.0</since>
        public Guid[] Ids
        {
            get
            {
              using (var ids = new Runtime.InteropWrappers.SimpleArrayGuid())
              {
                UnsafeNativeMethods.RhNamedPosition_Ids(m_doc.RuntimeSerialNumber, ids.NonConstPointer());
                return ids.ToArray();
              }
            }
        }

        /// <summary>Array of Named Position names.</summary>
        /// <returns>
        /// A string array with the names all Named Positions in the document.
        /// </returns>
        /// <since>6.0</since>
        public string[] Names
        {
            get
            {
                var names = new List<string>();
                foreach (var id in Ids)
                    names.Add(Name(id));
                return names.ToArray();
            }
        }

        /// <summary>Array of Rhino Objects related to a Named Position.</summary>
        /// <param name="id">
        /// The Guid of the named position from which you want to retrieve the objects.
        /// </param>
        /// <returns>
        /// Array of Rhino Objects which are tracked by the Named Position.
        /// </returns>
        /// <since>6.0</since>
        public RhinoObject[] Objects(Guid id)
        {
          using (var objects = new Runtime.InternalRhinoObjectArray())
          {
            UnsafeNativeMethods.RhNamedPosition_Objects(m_doc.RuntimeSerialNumber, id, objects.NonConstPointer());
            return objects.ToArray();
          }
        }

        /// <summary>Array of Rhino Objects related to a Named Position.</summary>
        /// <param name="name">
        /// The name of the Named Position from which you want to retrieve the objects.
        /// </param>
        /// <returns>
        /// Array of Rhino Objects which are tracked by the Named Position if successful, null if no such Named Position exists.
        /// </returns>
        /// <since>6.0</since>
        public RhinoObject[] Objects(string name)
        {

            var id = Id(name);

            if (id == Guid.Empty)
                return null;

            return Objects(id);
        }

        /// <summary>Array of Rhino Object Guids related to a Named Position.</summary>
        /// <param name="id">
        /// The Guid of the named position from which you want to retrieve the objects.
        /// </param>
        /// <returns>
        /// Array of Guid which pertain to the objects tracked by the Named Position.
        /// </returns>
        /// <since>6.0</since>
        public Guid[] ObjectIds(Guid id)
        {

            var objIds = new List<Guid>();

            foreach (var obj in Objects(id))
                objIds.Add(obj.Id);

            return objIds.ToArray();

        }

        /// <summary>Array of Rhino Object Guids related to a Named Position.</summary>
        /// <param name="name">
        /// The name of the Named Position from which you want to retrieve the objects.
        /// </param>
        /// <returns>
        /// Array of Guid which pertain to the objects tracked by the Named Position, or null in case no such Named Position is found.
        /// </returns>
        /// <since>6.0</since>
        public Guid[] ObjectIds(string name)
        {
            var id = Id(name);

            if (id == Guid.Empty)
                return null;

            return ObjectIds(id);

        }

        /// <summary>Retrieve the Transform of a Rhino Object relate to a Named Position.</summary>
        /// <param name="id">
        /// The Guid of the Named Position
        /// </param>
        /// <param name="obj">
        /// The Rhino Object from which to retrieve the Transform.
        /// </param>
        /// <param name="xform">
        /// The Transform to retrieve.
        /// </param>
        /// <returns>
        /// Transform of the RhinoObject related to the Named Position.
        /// </returns>
        /// <since>6.0</since>
        public bool ObjectXform(Guid id, RhinoObject obj, ref Geometry.Transform xform)
        {
            var objPtr = Runtime.Interop.RhinoObjectConstPointer(obj);
            return UnsafeNativeMethods.RhNamedPosition_ObjectXform(m_doc.RuntimeSerialNumber, id, objPtr, ref xform);
        }

        /// <summary>Retrieve the Transform of a Rhino Object relate to a Named Position.</summary>
        /// <param name="id">
        /// The Guid of the Named Position
        /// </param>
        /// <param name="objId">
        /// The Guid of the Rhino Object from which to retrieve the Transform.
        /// </param>
        /// <param name="xform">
        /// The Transform to retrieve.
        /// </param>
        /// <returns>
        /// Transform of the RhinoObject related to the Named Position.
        /// </returns>
        /// <since>6.0</since>
        public bool ObjectXform(Guid id, Guid objId, ref Geometry.Transform xform)
        {
            var obj = m_doc.Objects.Find(objId);

            if (obj == null)
                return false;

            return ObjectXform(id, obj, ref xform);
        }

        /// <summary>Name of a Named Position.</summary>
        /// <param name="id">
        /// Guid of the Named Position for which you want to retrieve the name.
        /// </param>
        /// <returns>
        /// The name of the Named Position as a string.
        /// </returns>
        /// <since>6.0</since>
        public string Name(Guid id)
        {
            using (var name = new Runtime.InteropWrappers.StringHolder())
            {
                UnsafeNativeMethods.RhNamedPosition_Name(m_doc.RuntimeSerialNumber, id, name.NonConstPointer());
                return name.ToString();
            }
        }

        /// <summary>Guid of a Named Position.</summary>
        /// <param name="name">
        /// Name of the Named Position for which you want to retrieve the Guid.
        /// </param>
        /// <returns>
        /// The Guid of the Named Position.  If not found, an empty Guid is returned.
        /// </returns>
        /// <since>6.0</since>
        public Guid Id(string name)
        {
            foreach (var id in Ids)
            {
                if (Name(id) == name)
                    return id;
            }
            return Guid.Empty;
        }

        /// <summary>Restore a Named Position.</summary>
        /// <param name="id">
        /// Guid of the Named Position to restore.
        /// </param>
        /// <returns>
        /// True or False based on whether the Named Position was able to be restored.
        /// </returns>
        /// <since>6.0</since>
        public bool Restore(Guid id)
        {
            return UnsafeNativeMethods.RhNamedPosition_Restore(m_doc.RuntimeSerialNumber, id);
        }

        /// <summary>Restore a Named Position.</summary>
        /// <param name="name">
        /// Name of the Named Position to restore.
        /// </param>
        /// <returns>
        /// True or False based on whether the Named Position was able to be restored.
        /// </returns>
        /// <since>6.0</since>
        public bool Restore(string name)
        {
            var id = Id(name);

            if (id == Guid.Empty)
                return false;

            return Restore(id);
        }

        /// <summary>Save a new Named Position.</summary>
        /// <param name="name">
        /// Name for this Named Position.
        /// </param>
        /// <param name="objects">
        /// Array of Rhino Objects which should be included in this Named Position.
        /// </param>
        /// <returns>
        /// Guid of the newly saved Named Position.
        /// </returns>
        /// <since>6.0</since>
        public Guid Save(string name, IEnumerable<RhinoObject> objects)
        {
          using (var intObjects = new Runtime.InternalRhinoObjectArray(objects))
          {
            return UnsafeNativeMethods.RhNamedPosition_Save(m_doc.RuntimeSerialNumber, name, intObjects.NonConstPointer());
          }
        }

        /// <summary>Save a new Named Position.</summary>
        /// <param name="name">
        /// Name for this Named Position.
        /// </param>
        /// <param name="objectIds">
        /// Array of Rhino Object Ids which should be included in this Named Position.
        /// </param>
        /// <returns>
        /// Guid of the newly saved Named Position.
        /// </returns>
        /// <since>6.0</since>
        public Guid Save(string name, IEnumerable<Guid> objectIds)
        {
            var objects = new List<RhinoObject>();

            foreach (var id in objectIds)
                objects.Add(m_doc.Objects.Find(id));

            return Save(name, objects);

        }

        /// <summary>Delete a Named Position.</summary>
        /// <param name="id">
        /// Guid of the Named Position which you want to delete.
        /// </param>
        /// <returns>
        /// True or False depending on whether the Delete was successful, Null in case the id does not exist as a Named Position.
        /// </returns>
        /// <since>6.0</since>
        public bool Delete(Guid id)
        {
            return UnsafeNativeMethods.RhNamedPosition_Delete(m_doc.RuntimeSerialNumber, id);
        }

        /// <summary>Delete a Named Position.</summary>
        /// <param name="name">
        /// Name of the Named Position which you want to delete.
        /// </param>
        /// <returns>
        /// True or False depending on whether the Delete was successful, Null in case the id does not exist as a Named Position.
        /// </returns>
        /// <since>6.0</since>
        public bool Delete(string name)
        {
            var id = Id(name);

            if (id == Guid.Empty)
                return false;

            return Delete(id);
        }

        /// <summary>
        /// Updates a Named Position, effectively storing the current positions of the objects which the Named Position is tracking.
        /// </summary>
        /// <param name="id">
        /// Guid of the Named Position which you want to update.
        /// </param>
        /// <returns>
        /// True or False depending on whether the Update was successful.
        /// </returns>
        /// <since>6.0</since>
        public bool Update(Guid id)
        {
            return UnsafeNativeMethods.RhNamedPosition_Update(m_doc.RuntimeSerialNumber, id);
        }

        /// <summary>
        /// Updates a Named Position, effectively storing the current positions of the objects which the Named Position is tracking.
        /// </summary>
        /// <param name="name">
        /// Name of the Named Position which you want to update.
        /// </param>
        /// <returns>
        /// True or False depending on whether the Update was successful.
        /// </returns>
        /// <since>6.0</since>
        public bool Update(string name)
        {
            var id = Id(name);

            if (id == Guid.Empty)
                return false;

            return Update(id);
        }

        /// <summary>Rename a Named Position.</summary>
        /// <param name="id">
        /// Guid of the Named Position which you want to rename.
        /// </param>
        /// <param name="name">
        /// New name for the Named Position.
        /// </param>
        /// <returns>
        /// True or False depending on whether the Rename was successful.  For example, this method might return False if you attempt to rename the Named Position with the currently assigned name.
        /// </returns> 
        /// <since>6.0</since>
        public bool Rename(Guid id, string name)
        {
            return UnsafeNativeMethods.RhNamedPosition_Rename(m_doc.RuntimeSerialNumber, id, name);
        }

        /// <summary>Rename a Named Position.</summary>
        /// <param name="oldName">
        /// Current name of the Named Position which you want to rename.
        /// </param>
        /// <param name="name">
        /// New name for the Named Position.
        /// </param>
        /// <returns>
        /// True or False depending on whether the Rename was successful.  For example, this method might return False if you attempt to rename the Named Position with the currently assigned name.
        /// </returns>
        /// <since>6.0</since>
        public bool Rename(string oldName, string name)
        {

            var id = Id(oldName);

            if (id == Guid.Empty)
                return false;

            return Rename(id, name);
        }
       
        /// <summary>Append objects to a Named Position.</summary>
        /// <param name="id">
        /// Guid of the Named Position which you want to append to.
        /// </param>
        /// <param name="objects">
        /// Collection of Rhino Objects to be included in this Named Position.
        /// </param>
        /// <returns>
        /// True or False depending on whether the Append was successful.
        /// </returns> 
        /// <since>6.0</since>
        public bool Append(Guid id, IEnumerable<RhinoObject> objects)
        {
          using (var intObjects = new Runtime.InternalRhinoObjectArray(objects))
          {
            return UnsafeNativeMethods.RhNamedPosition_Append(m_doc.RuntimeSerialNumber, id, intObjects.NonConstPointer());
          }
        }

        /// <summary>Append objects to a Named Position.</summary>
        /// <param name="id">
        /// Guid of the Named Position which you want to append to.
        /// </param>
        /// <param name="objectIds">
        /// New object ids to be included in this Named Position.
        /// </param>
        /// <returns>
        /// True or False depending on whether the Append was successful.
        /// </returns> 
        /// <since>6.0</since>
        public bool Append(Guid id, IEnumerable<Guid> objectIds)
        {

            var objects = new List<RhinoObject>();

            foreach (var objId in objectIds)
                objects.Add(m_doc.Objects.Find(objId));

            return Append(id, objects);

        }

        /// <summary>Append objects to a Named Position.</summary>
        /// <param name="name">
        /// Name of the Named Position which you want to append to.
        /// </param>
        /// <param name="objects">
        /// Collection of Rhino Objects to be included in this Named Position.
        /// </param>
        /// <returns>
        /// True or False depending on whether the Append was successful.
        /// </returns>
        /// <since>6.0</since>
        public bool Append(string name, IEnumerable<RhinoObject> objects)
        {

            var id = Id(name);

            if (id == Guid.Empty)
                return false;

            return Append(id, objects);

        }

        /// <summary>Append objects to a Named Position.</summary>
        /// <param name="name">
        /// Name of the Named Position which you want to append to.
        /// </param>
        /// <param name="objectIds">
        /// New object Guids to be included in this Named Position.
        /// </param>
        /// <returns>
        /// True or False depending on whether the Append was successful.
        /// </returns>
        /// <since>6.0</since>
        public bool Append(string name, IEnumerable<Guid> objectIds)
        {

            var objects = new List<RhinoObject>();

            foreach (var objId in objectIds)
                objects.Add(m_doc.Objects.Find(objId));
            
            var id = Id(name);

            if (id == Guid.Empty)
                return false;

            return Append(id, objects);

        }

    }

  /// <summary>
  /// All snapshots in a rhino document.
  /// </summary>
  public sealed class SnapshotTable
  {
    private readonly RhinoDoc m_doc;

    internal SnapshotTable(RhinoDoc doc)
    {
      m_doc = doc;
    }

    /// <summary>Document that owns this table.</summary>
    /// <since>6.7</since>
    public RhinoDoc Document
    {
      get { return m_doc; }
    }

    /// <summary>Array of Snapshot names.</summary>
    /// <returns>
    /// A string array with the names of all Snapshots in the document.
    /// </returns>
    /// <since>6.7</since>
    public string[] Names
    {
      get
      {
        using (ClassArrayString array = new ClassArrayString())
        {
          UnsafeNativeMethods.ON_3dmSettings_GetSnapShots(m_doc.RuntimeSerialNumber, array.NonConstPointer());
          return array.ToArray();
        }
      }
    }
  }

  /// <summary>
  /// Layer State restoration flags
  /// </summary>
  /// <since>6.14</since>
  [Flags, CLSCompliant(false)]
  public enum RestoreLayerProperties : uint
  {
    /// <summary>
    /// Restore nothing
    /// </summary>
    /// <since>6.14</since>
    None = 0x0,
    /// <summary>
    /// Restore current layer
    /// </summary>
    /// <since>6.14</since>
    Current = 0x1,
    /// <summary>
    /// Restore layer visibility
    /// </summary>
    /// <since>6.14</since>
    Visible = 0x2,
    /// <summary>
    /// Restore layer locked status
    /// </summary>
    /// <since>6.14</since>
    Locked = 0x4,
    /// <summary>
    /// Restore layer color
    /// </summary>
    /// <since>6.14</since>
    Color = 0x8,
    /// <summary>
    /// Restore layer linetype
    /// </summary>
    /// <since>6.14</since>
    Linetype = 0x10,
    /// <summary>
    /// Restore layer print color
    /// </summary>
    /// <since>6.14</since>
    PrintColor = 0x20,
    /// <summary>
    /// Restore layer print width
    /// </summary>
    /// <since>6.14</since>
    PrintWidth = 0x40,
    /// <summary>
    /// Restore per-viewport layer visibility
    /// </summary>
    /// <since>6.14</since>
    ViewportVisible = 0x80,
    /// <summary>
    /// Restore per-viewport layer color
    /// </summary>
    /// <since>6.14</since>
    ViewportColor = 0x100,
    /// <summary>
    /// Restore per-viewport layer print color
    /// </summary>
    /// <since>6.14</since>
    ViewportPrintColor = 0x200,
    /// <summary>
    /// Restore per-viewport layer print width
    /// </summary>
    /// <since>6.14</since>
    ViewportPrintWidth = 0x400,
    /// <summary>
    /// Restore render material
    /// </summary>
    /// <since>6.14</since>
    RenderMaterial = 0x800,
    /// <summary>
    /// Section style
    /// </summary>
    /// <since>8.0</since>
    SectionStyle = 0x1000,
    /// <summary>
    /// New Detail On
    /// </summary>
    /// <since>8.0</since>
    NewDetailOn = 0x2000,
    /// <summary>
    /// Expanded/Collapsed state
    /// </summary>
    /// <since>8.12</since>
    Expanded = 0x4000,
    /// <summary>
    /// Restore all layer properties
    /// </summary>
    /// <since>6.14</since>
    All = 0xFFFFFFFF
  }

  /// <summary>
  /// All named layer states in a Rhino document.
  /// </summary>
  public sealed class NamedLayerStateTable
  {
    private readonly RhinoDoc m_doc;

    internal NamedLayerStateTable(RhinoDoc doc)
    {
      m_doc = doc;
    }

    /// <summary>
    /// Document that owns this table.
    /// </summary>
    /// <since>6.14</since>
    public RhinoDoc Document => m_doc;

    /// <summary>
    /// Returns the number of named layers states in the document.
    /// </summary>
    /// <since>6.14</since>
    public int Count => UnsafeNativeMethods.RHC_RhLayerStateCount(m_doc.RuntimeSerialNumber);

    /// <summary>
    /// Returns the names of named layer states in the document.
    /// </summary>
    /// <since>6.14</since>
    public string[] Names
    {
      get
      {
        using (var strings = new ClassArrayString())
        {
          IntPtr ptr_strings = strings.NonConstPointer();
          UnsafeNativeMethods.RHC_RhLayerStateNames(m_doc.RuntimeSerialNumber, ptr_strings);
          return strings.ToArray();
        }
      }
    }

    /// <summary>
    /// Returns the index of an existing named layer state.
    /// </summary>
    /// <param name="name">The name of the layer state.</param>
    /// <returns>
    /// &gt;0 if successful, -1 if not found.
    /// </returns>
    /// <since>6.14</since>
    public int FindName(string name)
    {
      return UnsafeNativeMethods.RHC_RhLayerStateFind(m_doc.RuntimeSerialNumber, name);
    }

    /// <summary>
    /// Saves or updates a named layer state. 
    /// </summary>
    /// <param name="name">The name of the layer state. If the named layer state already exists, it will be updated.</param>
    /// <returns>The index of the newly added, or updated, layer state.</returns>
    /// <since>6.14</since>
    public int Save(string name)
    {
      return Save(name, Guid.Empty);
    }

    /// <summary>
    /// Saves or updates a named layer state. 
    /// </summary>
    /// <param name="name">The name of the layer state. If the named layer state already exists, it will be updated.</param>
    /// <param name="viewportId">The id of the layout or detail viewport, required to save per viewport layer state properties.</param>
    /// <returns>The index of the newly added, or updated, layer state.</returns>
    /// <since>6.14</since>
    public int Save(string name, Guid viewportId)
    {
      return UnsafeNativeMethods.RHC_RhLayerStateSave(m_doc.RuntimeSerialNumber, name, viewportId);
    }

    /// <summary>
    /// Restores a named layer state.
    /// </summary>
    /// <param name="name">The name of the layer state.</param>
    /// <param name="properties">The layer properties to restore.</param>
    /// <returns>True if successful, false otherwise.</returns>
    /// <since>6.14</since>
    [CLSCompliant(false)]
    public bool Restore(string name, RestoreLayerProperties properties)
    {
      return Restore(name, properties, Guid.Empty);
    }

    /// <summary>
    /// Restores a named layer state.
    /// </summary>
    /// <param name="name">The name of the layer state.</param>
    /// <param name="properties">The layer properties to restore.</param>
    /// <param name="viewportId">The id of the layout or detail viewport to restore the per-viewport layer properties.</param>
    /// <returns></returns>
    /// <since>6.14</since>
    [CLSCompliant(false)]
    public bool Restore(string name, RestoreLayerProperties properties, Guid viewportId)
    {
      return UnsafeNativeMethods.RHC_RhLayerStateRestore(m_doc.RuntimeSerialNumber, name, (uint)properties, viewportId);
    }

    /// <summary>
    /// Renames an existing named layer state.
    /// </summary>
    /// <param name="oldName">The name of the layer state.</param>
    /// <param name="newName">The new name</param>
    /// <returns>True if successful, false otherwise.</returns>
    /// <since>6.14</since>
    public bool Rename(string oldName, string newName)
    {
      if (string.IsNullOrEmpty(newName))
        return false;
      return UnsafeNativeMethods.RHC_RhLayerStateRename(m_doc.RuntimeSerialNumber, oldName, newName);
    }

    /// <summary>
    /// Deletes an existing named layer state.
    /// </summary>
    /// <param name="name">The name of the layer state.</param>
    /// <returns>True if successful, false otherwise.</returns>
    /// <since>6.14</since>
    public bool Delete(string name)
    {
      return UnsafeNativeMethods.RHC_RhLayerStateDelete(m_doc.RuntimeSerialNumber, name);
    }

    /// <summary>
    /// Imports named layer states from a 3dm file.
    /// </summary>
    /// <param name="filename">The name of the file to import.</param>
    /// <returns>The number of named layers states imported.</returns>
    /// <since>6.15</since>
    public int Import(string filename)
    {
      return UnsafeNativeMethods.RHC_RhLayerStateImport(m_doc.RuntimeSerialNumber, filename);
    }
  }

  /// <summary>
  /// All named selections in a Rhino document.
  /// </summary>
  /// <remarks>
  /// A named selection is a saved set of objects, sub-objects (such as Brep faces or SubD components) and grips,
  /// as listed in the Named Selections panel. Names are not case-sensitive, and more than one named selection
  /// can have the same name; functions that take a name act on all of them.
  /// </remarks>
  public sealed class NamedSelectionTable
  {
    private readonly RhinoDoc m_doc;

    internal NamedSelectionTable(RhinoDoc doc)
    {
      m_doc = doc;
    }

    /// <summary>
    /// Document that owns this table.
    /// </summary>
    /// <since>9.3</since>
    public RhinoDoc Document => m_doc;

    /// <summary>
    /// Number of named selections in the document.
    /// </summary>
    /// <since>9.3</since>
    public int Count => Names.Length;

    /// <summary>
    /// Names of the named selections in the document, in the order the Named Selections panel lists them.
    /// A name appears once for each named selection that has it.
    /// </summary>
    /// <since>9.3</since>
    public string[] Names => Runtime.NamedSelections.Service()?.Names(m_doc) ?? Array.Empty<string>();

    /// <summary>
    /// Saves the currently selected objects, sub-objects and grips as a named selection.
    /// Replaces the contents of any named selection with this name.
    /// </summary>
    /// <param name="name">Name of the named selection. Not case-sensitive.</param>
    /// <returns>true if the named selection was saved; false if nothing is selected.</returns>
    /// <since>9.3</since>
    public bool Save(string name)
    {
      return Runtime.NamedSelections.Service()?.Save(m_doc, name, true) ?? false;
    }

    /// <summary>
    /// Saves objects, sub-objects and grips as a named selection without selecting them.
    /// Replaces the contents of any named selection with this name.
    /// </summary>
    /// <param name="name">Name of the named selection. Not case-sensitive.</param>
    /// <param name="objRefs">
    /// Whole objects as ObjRef(doc, objectId), sub-objects as ObjRef(doc, objectId, componentIndex)
    /// (for example a Brep face or a SubD vertex), and grips as ObjRef(gripObject).
    /// Sub-objects the object doesn't have are skipped.
    /// </param>
    /// <returns>true if the named selection was saved; false if none of the objects or sub-objects are in the document.</returns>
    /// <since>9.3</since>
    public bool Save(string name, IEnumerable<ObjRef> objRefs)
    {
      return Record(name, objRefs, true);
    }

    /// <summary>
    /// Saves whole objects as a named selection without selecting them.
    /// Replaces the contents of any named selection with this name.
    /// </summary>
    /// <param name="name">Name of the named selection. Not case-sensitive.</param>
    /// <param name="objects">Objects to save. Grip objects are saved as grips.</param>
    /// <returns>true if the named selection was saved; false if none of the objects are in the document.</returns>
    /// <since>9.3</since>
    public bool Save(string name, IEnumerable<RhinoObject> objects)
    {
      return Record(name, objects, true);
    }

    /// <summary>
    /// Saves whole objects, given by id, as a named selection without selecting them.
    /// Replaces the contents of any named selection with this name.
    /// </summary>
    /// <param name="name">Name of the named selection. Not case-sensitive.</param>
    /// <param name="objectIds">Ids of the objects to save.</param>
    /// <returns>true if the named selection was saved; false if none of the objects are in the document.</returns>
    /// <since>9.3</since>
    public bool Save(string name, IEnumerable<Guid> objectIds)
    {
      return Record(name, objectIds, true);
    }

    /// <summary>
    /// Adds the currently selected objects, sub-objects and grips to a named selection.
    /// Creates the named selection if there is none with this name.
    /// </summary>
    /// <param name="name">Name of the named selection. Not case-sensitive.</param>
    /// <returns>true if the objects were added; false if nothing is selected.</returns>
    /// <since>9.3</since>
    public bool Append(string name)
    {
      return Runtime.NamedSelections.Service()?.Save(m_doc, name, false) ?? false;
    }

    /// <summary>
    /// Adds objects, sub-objects and grips to a named selection without selecting them.
    /// Creates the named selection if there is none with this name.
    /// </summary>
    /// <param name="name">Name of the named selection. Not case-sensitive.</param>
    /// <param name="objRefs">
    /// Whole objects as ObjRef(doc, objectId), sub-objects as ObjRef(doc, objectId, componentIndex)
    /// (for example a Brep face or a SubD vertex), and grips as ObjRef(gripObject).
    /// Sub-objects the object doesn't have are skipped.
    /// </param>
    /// <returns>true if the objects were added; false if none of the objects or sub-objects are in the document.</returns>
    /// <since>9.3</since>
    public bool Append(string name, IEnumerable<ObjRef> objRefs)
    {
      return Record(name, objRefs, false);
    }

    /// <summary>
    /// Adds whole objects to a named selection without selecting them.
    /// Creates the named selection if there is none with this name.
    /// </summary>
    /// <param name="name">Name of the named selection. Not case-sensitive.</param>
    /// <param name="objects">Objects to add. Grip objects are added as grips.</param>
    /// <returns>true if the objects were added; false if none of the objects are in the document.</returns>
    /// <since>9.3</since>
    public bool Append(string name, IEnumerable<RhinoObject> objects)
    {
      return Record(name, objects, false);
    }

    /// <summary>
    /// Adds whole objects, given by id, to a named selection without selecting them.
    /// Creates the named selection if there is none with this name.
    /// </summary>
    /// <param name="name">Name of the named selection. Not case-sensitive.</param>
    /// <param name="objectIds">Ids of the objects to add.</param>
    /// <returns>true if the objects were added; false if none of the objects are in the document.</returns>
    /// <since>9.3</since>
    public bool Append(string name, IEnumerable<Guid> objectIds)
    {
      return Record(name, objectIds, false);
    }

    private bool Record(string name, IEnumerable<ObjRef> objRefs, bool replace)
    {
      if (objRefs == null)
        return false;
      return Runtime.NamedSelections.Service()?.Save(m_doc, name, objRefs, replace) ?? false;
    }

    private bool Record(string name, IEnumerable<RhinoObject> objects, bool replace) =>
      objects != null && RecordAndDispose(name, objects.Where(o => o != null).Select(o => new ObjRef(o)).ToList(), replace);

    private bool Record(string name, IEnumerable<Guid> objectIds, bool replace) =>
      objectIds != null && RecordAndDispose(name, objectIds.Select(id => new ObjRef(m_doc, id)).ToList(), replace);

    private bool RecordAndDispose(string name, List<ObjRef> objRefs, bool replace)
    {
      try
      {
        return Record(name, objRefs, replace);
      }
      finally
      {
        foreach (var objRef in objRefs)
          objRef.Dispose();
      }
    }

    /// <summary>
    /// Gets the objects, sub-objects and grips saved in a named selection, without selecting them.
    /// </summary>
    /// <param name="name">
    /// Name of the named selection. Not case-sensitive.
    /// Use "Name::Group" to get only one group of it, where Group is a row under the name in the
    /// Named Selections panel, for example "Selection01::curve".
    /// </param>
    /// <returns>
    /// Whole objects (no component index), sub-objects (object and component index) and grips (grip objects).
    /// Empty if there is no named selection with this name. Objects no longer in the document are left out.
    /// </returns>
    /// <remarks>Turns on the grips of objects whose grips are in the named selection, as selecting it does.</remarks>
    /// <since>9.3</since>
    public ObjRef[] Objects(string name)
    {
      return Runtime.NamedSelections.Service()?.Objects(m_doc, name) ?? Array.Empty<ObjRef>();
    }

    /// <summary>
    /// Selects the objects, sub-objects and grips saved in a named selection.
    /// Unselects everything else first.
    /// </summary>
    /// <param name="name">
    /// Name of the named selection. Not case-sensitive.
    /// Use "Name::Group" to select only one group of it, where Group is a row under the name in the
    /// Named Selections panel, for example "Selection01::curve".
    /// </param>
    /// <returns>Number of named selections with this name that were selected; 0 if there is none.</returns>
    /// <since>9.3</since>
    public int Select(string name)
    {
      return Runtime.NamedSelections.Service()?.Select(m_doc, name) ?? 0;
    }

    /// <summary>
    /// Deletes the named selections with this name. The objects in them are not deleted.
    /// </summary>
    /// <param name="name">Name of the named selection. Not case-sensitive.</param>
    /// <returns>true if a named selection was deleted; false if there is none with this name.</returns>
    /// <since>9.3</since>
    public bool Delete(string name)
    {
      return Runtime.NamedSelections.Service()?.Delete(m_doc, name) ?? false;
    }

    /// <summary>
    /// Renames the named selections with this name.
    /// </summary>
    /// <param name="oldName">Current name of the named selection. Not case-sensitive.</param>
    /// <param name="newName">New name. Another named selection may already have it.</param>
    /// <returns>true if a named selection was renamed; false if there is none with the current name.</returns>
    /// <since>9.3</since>
    public bool Rename(string oldName, string newName)
    {
      return Runtime.NamedSelections.Service()?.Rename(m_doc, oldName, newName) ?? false;
    }
  }

}

namespace Rhino.Runtime
{
  /// <summary>
  /// Internal class used by <see cref="DocObjects.Tables.NamedSelectionTable"/> to access the <see cref="INamedSelectionsService"/> instance.
  /// </summary>
  internal static class NamedSelections
  {
    private static readonly Guid PluginId = new Guid("02BF604D-799C-4CC2-830E-8D72F21B14B7");
    private static readonly object Lock = new object();

    /// <summary>
    /// Get the Commands plug-in and pass back the named selections interface
    /// </summary>
    public static INamedSelectionsService Service()
    {
      lock (Lock)
      {
        object obj = RhinoApp.GetPlugInObject(PluginId);
        return obj as INamedSelectionsService;
      }
    }
  }

  /// <summary>
  /// Internal interface used by <see cref="DocObjects.Tables.NamedSelectionTable"/>.
  /// </summary>
  public interface INamedSelectionsService
  {
    /// <summary>
    /// Names of the named selections in the document.
    /// </summary>
    /// <since>9.3</since>
    string[] Names(RhinoDoc doc);

    /// <summary>
    /// Saves the selected objects as a named selection.
    /// </summary>
    /// <since>9.3</since>
    bool Save(RhinoDoc doc, string name, bool replace);

    /// <summary>
    /// Saves objects, sub-objects and grips as a named selection.
    /// </summary>
    /// <since>9.3</since>
    bool Save(RhinoDoc doc, string name, IEnumerable<DocObjects.ObjRef> objRefs, bool replace);

    /// <summary>
    /// The objects, sub-objects and grips of the named selections with this name.
    /// </summary>
    /// <since>9.3</since>
    DocObjects.ObjRef[] Objects(RhinoDoc doc, string name);

    /// <summary>
    /// Selects the named selections with this name.
    /// </summary>
    /// <since>9.3</since>
    int Select(RhinoDoc doc, string name);

    /// <summary>
    /// Deletes the named selections with this name.
    /// </summary>
    /// <since>9.3</since>
    bool Delete(RhinoDoc doc, string name);

    /// <summary>
    /// Renames the named selections with this name.
    /// </summary>
    /// <since>9.3</since>
    bool Rename(RhinoDoc doc, string oldName, string newName);
  }
}

#endif
