#pragma warning disable 1591
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Rhino.Geometry;


namespace Rhino.DocObjects
{
  /// <summary>
  /// Markup elements that store image data when users create markups
  /// </summary>
  [Serializable]
  public sealed class Markup : ModelComponent
  {
    // Represents a ON_Markup or CRhinoMarkup
    readonly Guid m_id = Guid.Empty;
#if RHINO_SDK
    readonly Rhino.RhinoDoc m_doc;
#endif

    #region constructors
    /// <summary>Create a new instance of a Markup</summary>
    /// <since>9.0</since>
    public Markup() : base()
    {
      // Creates a new non-document control ON_Linetype
      IntPtr pMarkup = UnsafeNativeMethods.ON_Markup_New(IntPtr.Zero);
      ConstructNonConstObject(pMarkup);
    }

    /// <summary>Create a new Markup that is a copy of another Markup</summary>
    /// <since>9.0</since>
    public Markup(Markup other) : base()
    {
      IntPtr pOther = other.ConstPointer();
      IntPtr pMarkup = UnsafeNativeMethods.ON_Markup_New(pOther);
      GC.KeepAlive(other);
      ConstructNonConstObject(pMarkup);
    }

    internal Markup(IntPtr pMarkup)
       : base()
    {
      ConstructNonConstObject(pMarkup);
    }

    internal Markup(Guid id, Rhino.FileIO.File3dm parent)
    {
      m_id = id;
      m__parent = parent;
    }

    // serialization constructor
    private Markup(SerializationInfo info, StreamingContext context)
      : base(info, context)
    {
    }

#if RHINO_SDK
    internal Markup(int index, Rhino.RhinoDoc doc) : base()
    {
      m_id = UnsafeNativeMethods.CRhinoMarkupTable_GetMarkupId(doc.RuntimeSerialNumber, index);
      m_doc = doc;
      m__parent = m_doc;
    }

    internal Markup(Tables.MarkupTableEventArgs parent)
    {
      m__parent = parent;
    }

#endif

    #endregion

    internal override IntPtr _InternalGetConstPointer()
    {
#if RHINO_SDK
      if (m_doc != null)
      {
        var rc = UnsafeNativeMethods.CRhinoMarkupTable_GetMarkupPointer2(m_doc.RuntimeSerialNumber, m_id);
        if (rc == IntPtr.Zero)
          throw new Runtime.DocumentCollectedException($"Could not find Markup with ID {m_id}");
        return rc;
      }
#endif
      if (m__parent is Rhino.FileIO.File3dm parent_file)
      {
        IntPtr ptr_model = parent_file.NonConstPointer();
        return UnsafeNativeMethods.ONX_Model_GetModelComponentPointer(ptr_model, m_id);
      }
      return IntPtr.Zero;
    }

    internal override IntPtr NonConstPointer()
    {
      if (m__parent is Rhino.FileIO.File3dm)
        return _InternalGetConstPointer();

      return base.NonConstPointer();
    }

    internal override IntPtr _InternalDuplicate(out bool applymempressure)
    {
      applymempressure = false;
      IntPtr pConstPointer = ConstPointer();
      IntPtr rc = UnsafeNativeMethods.ON_Object_Duplicate(pConstPointer);
      GC.KeepAlive(this);
      return rc;
    }

#if RHINO_SDK
    /// <since>9.0</since>
    public System.Drawing.Bitmap Thumbnail(int height)
    {
      IntPtr pConstPointer = ConstPointer();
      // RH-97510: pass the owning doc so strokes come from this markup's document, not the active one
      // (0 for non-doc-backed markups, see Name).
      uint doc_sn = m_doc?.RuntimeSerialNumber ?? 0;
      var dib = UnsafeNativeMethods.ON_Markup_Thumbnail(doc_sn, pConstPointer, height);

      if (dib == IntPtr.Zero)
        return null;

      var bmp = Rhino.Runtime.InteropWrappers.RhinoDib.ToBitmap(dib, true);
      if (bmp == null)
        return null;

      return bmp;
    }

    /// <since>9.0</since>
    public void CopyToClipboard()
    {
      IntPtr pConstPointer = ConstPointer();
      uint doc_sn = m_doc?.RuntimeSerialNumber ?? 0; // RH-97510: owning doc, not active (see Thumbnail)
      UnsafeNativeMethods.ON_Markup_CopyToClipboard(doc_sn, pConstPointer);
    }

    /// <since>9.0</since>
    public void WriteToFile()
    {
      IntPtr pConstPointer = ConstPointer();
      uint doc_sn = m_doc?.RuntimeSerialNumber ?? 0; // RH-97510: owning doc, not active (see Thumbnail)
      UnsafeNativeMethods.ON_Markup_WriteToFile(doc_sn, pConstPointer);
    }
#endif

    #region properties

    /// <summary>Returns true if the markup is unset.</summary>
    /// <since>9.0</since>
    public bool IsUnset
    {
      get
      {
        IntPtr pConstPointer = ConstPointer();
        return UnsafeNativeMethods.ON_Markup_IsUnset(pConstPointer);
      }
    }

    /// <summary>
    /// Returns <see cref="ModelComponentType.Markup"/>.
    /// </summary>
    /// <since>8.0</since>
    public override ModelComponentType ComponentType => ModelComponentType.Markup;

    /// <since>9.0</since>
    public bool ReadRevisionHistory(out string createdBy, out string lastEditedBy, out int revision, out DateTime createdOn, out DateTime lastEditedOn)
    {
      IntPtr pConstPointer = ConstPointer();
      createdBy = "";
      lastEditedBy = "";
      revision = 0;
      createdOn = DateTime.MinValue;
      lastEditedOn = DateTime.MinValue;

      using (var sh_created = new Rhino.Runtime.InteropWrappers.StringWrapper())
      using (var sh_edited = new Rhino.Runtime.InteropWrappers.StringWrapper())
      {
        IntPtr ptr_created = sh_created.NonConstPointer;
        IntPtr ptr_edited = sh_edited.NonConstPointer;
        IntPtr ptr_revhist = UnsafeNativeMethods.ON_Markup_ReadRevisionHistory(pConstPointer, ptr_created, ptr_edited, ref revision);
        bool rc = ptr_revhist != IntPtr.Zero;
        if (rc)
        {
          int second = 0, minute = 0, hour = 0, month = 0, day = 0, year = 0;
          if (UnsafeNativeMethods.ON_3dmRevisionHistory_GetDate(ptr_revhist, true, ref second, ref minute, ref hour, ref day, ref month, ref year))
            createdOn = new DateTime(year, month+1, day, hour, minute, second);
          if (UnsafeNativeMethods.ON_3dmRevisionHistory_GetDate(ptr_revhist, false, ref second, ref minute, ref hour, ref day, ref month, ref year))
            lastEditedOn = new DateTime(year, month+1, day, hour, minute, second);
          createdBy = sh_created.ToString();
          lastEditedBy = sh_edited.ToString();
        }
        return rc;
      }
    }

    /// <since>9.0</since>
    public string CreatedBy
    {
      get
      {
        ReadRevisionHistory(out string createdBy, out string lastEditedBy, out int revisionCount, out DateTime createdOn, out DateTime lastEditedOn);
        return createdBy;
      }
    }

    /// <since>9.0</since>
    public string ModifiedBy
    {
      get
      {
        ReadRevisionHistory(out string createdBy, out string lastEditedBy, out int revisionCount, out DateTime createdOn, out DateTime lastEditedOn);
        return lastEditedBy;
      }
    }

    /// <since>9.0</since>
    public DateTime Created
    {
      get
      {
        ReadRevisionHistory(out string createdBy, out string lastEditedBy, out int revisionCount, out DateTime createdOn, out DateTime lastEditedOn);
        return createdOn;
      }
    }

    /// <since>9.0</since>
    public DateTime Modified
    {
      get
      {
        ReadRevisionHistory(out string createdBy, out string lastEditedBy, out int revisionCount, out DateTime createdOn, out DateTime lastEditedOn);
        return lastEditedOn;
      }
    }

    /// <since>9.0</since>
    override public string Name
    {
      get
      {
        IntPtr pConstPointer = ConstPointer();
        using (var sw = new Rhino.Runtime.InteropWrappers.StringWrapper())
        {
          IntPtr ptr_string = sw.NonConstPointer;
          UnsafeNativeMethods.ON_Markup_Name(pConstPointer, ptr_string);
          return sw.ToString();
        }
      }
      set
      {
        IntPtr pPointer = NonConstPointer();
        using (var sw = new Rhino.Runtime.InteropWrappers.StringWrapper())
        {
          sw.SetString(value);
          IntPtr ptr_string = sw.ConstPointer;
          // RH-97279: m_doc is null for non-doc-backed markups (parameterless/copy/IntPtr ctors) - pass
          // 0 so the native side just updates the object rather than dereferencing a null doc.
          uint doc_sn = DocSerialNumber;
          UnsafeNativeMethods.ON_Markup_SetName(doc_sn, pPointer, ptr_string);
        }
      }
    }

    /// <since>9.0</since>
    public string Comments
    {
      get
      {
        IntPtr pConstPointer = ConstPointer();
        using (var sw = new Rhino.Runtime.InteropWrappers.StringWrapper())
        {
          IntPtr ptr_string = sw.NonConstPointer;
          UnsafeNativeMethods.ON_Markup_Comments(pConstPointer, ptr_string);
          return sw.ToString();
        }
      }
      set
      {
        IntPtr pPointer = NonConstPointer();
        using (var sw = new Rhino.Runtime.InteropWrappers.StringWrapper())
        {
          sw.SetString(value);
          IntPtr ptr_string = sw.ConstPointer;
          uint doc_sn = DocSerialNumber; // RH-97279: 0 for non-doc-backed markups (see Name)
          UnsafeNativeMethods.ON_Markup_SetComments(doc_sn, pPointer, ptr_string);
        }
      }
    }

#if RHINO_SDK
    /// <since>9.0</since>
    public System.Drawing.Bitmap Bitmap
    {
      get
      {
        IntPtr pConstPointer = ConstPointer();
        uint doc_sn = m_doc?.RuntimeSerialNumber ?? 0; // RH-97510: owning doc, not active (see Thumbnail)
        var dib = UnsafeNativeMethods.ON_Markup_Bitmap(doc_sn, pConstPointer);

        if (dib == IntPtr.Zero)
          return null;

        var bmp = Rhino.Runtime.InteropWrappers.RhinoDib.ToBitmap(dib, true);
        if (bmp == null)
          return null;

        return bmp;
      }
    }
#endif

    uint DocSerialNumber
    {
      get
      {
#if RHINO_SDK
        return m_doc?.RuntimeSerialNumber ?? 0;
#else
        return 0;
#endif
      }
    }

    /// <summary>
    /// The view the markup was made in. To map it onto the background image, fit a copy to the image size:
    /// SetScreenPort(0, width, height, 0, 0, 0) and FrustumAspect = width / height.
    /// </summary>
    /// <example>
    /// <code source='examples\cs\ex_readmarkups.cs' lang='cs'/>
    /// </example>
    /// <since>9.3</since>
    public ViewportInfo Viewport
    {
      get
      {
        IntPtr const_ptr_this = ConstPointer();
        IntPtr const_ptr_viewport = UnsafeNativeMethods.ON_Markup_Viewport(const_ptr_this);
        ViewportInfo rc = IntPtr.Zero == const_ptr_viewport ? null : new ViewportInfo(const_ptr_viewport);
        GC.KeepAlive(this);
        return rc;
      }
    }

    /// <summary>
    /// True when the markup was made in a layout (page) view, false for a model view.
    /// </summary>
    /// <since>9.3</since>
    public bool IsPageView
    {
      get
      {
        IntPtr const_ptr_this = ConstPointer();
        bool rc = UnsafeNativeMethods.ON_Markup_IsPageView(const_ptr_this);
        GC.KeepAlive(this);
        return rc;
      }
    }

    #endregion

    #region background image

    /// <summary>
    /// The background image saved with the markup: the view at the time of capture, without the
    /// markup's objects. Unlike the Rhino-only Bitmap property, which draws the objects over it, this
    /// needs no document, so it works for markups read from a <see cref="Rhino.FileIO.File3dm"/>.
    /// </summary>
    /// <returns>The image as the bytes of a .bmp file, or null when the markup has no background image.</returns>
    /// <since>9.3</since>
    public byte[] GetBackgroundImageBytes()
    {
      IntPtr const_ptr_this = ConstPointer();
      using (var bytes = new Rhino.Runtime.InteropWrappers.SimpleArrayByte())
      {
        bool rc = UnsafeNativeMethods.ON_Markup_GetBackgroundImageBytes(const_ptr_this, bytes.NonConstPointer());
        GC.KeepAlive(this);
        return rc ? bytes.ToArray() : null;
      }
    }

#if RHINO_SDK
    /// <summary>
    /// The background image saved with the markup, without the markup's objects. Rhino only;
    /// <see cref="GetBackgroundImageBytes"/> also works in rhino3dm.
    /// </summary>
    /// <returns>The image, or null when the markup has no background image.</returns>
    /// <example>
    /// <code source='examples\cs\ex_readmarkups.cs' lang='cs'/>
    /// </example>
    /// <since>9.3</since>
    public System.Drawing.Bitmap GetBackgroundImage()
    {
      IntPtr const_ptr_this = ConstPointer();
      using (var dib = new Rhino.Runtime.InteropWrappers.RhinoDib())
      {
        bool rc = UnsafeNativeMethods.ON_Markup_GetBackgroundImage(const_ptr_this, dib.NonConstPointer);
        GC.KeepAlive(this);
        return rc ? dib.ToBitmap() : null;
      }
    }
#endif

    #endregion

    #region erasers

    /// <summary>
    /// True when the object is a markup eraser. Erasers are never drawn; they hide the markup's
    /// objects below them in display order.
    /// </summary>
    /// <param name="attributes">The object's attributes.</param>
    /// <since>9.3</since>
    public static bool IsEraser(ObjectAttributes attributes)
    {
      if (null == attributes)
        throw new ArgumentNullException(nameof(attributes));
      IntPtr const_ptr_attributes = attributes.ConstPointer();
      bool rc = UnsafeNativeMethods.ON_Markup_IsEraser(const_ptr_attributes);
      GC.KeepAlive(attributes);
      return rc;
    }

    /// <summary>
    /// Finds the erasers that hide a markup object.
    /// </summary>
    /// <param name="ink">The attributes of the markup object to draw.</param>
    /// <param name="objects">The attributes of the markup's objects, erasers included.</param>
    /// <param name="eraserIndices">Indices into objects of the erasers hiding ink. An eraser can appear twice.</param>
    /// <param name="eraserTransforms">
    /// For each eraser, the transform to apply to the eraser's geometry before it hides ink: identity where it
    /// hides ink in place, or the move ink made after it was erased.
    /// </param>
    /// <returns>The number of erasers hiding ink.</returns>
    /// <since>9.3</since>
    public static int GetErasersHiding(ObjectAttributes ink, IList<ObjectAttributes> objects, out int[] eraserIndices, out Transform[] eraserTransforms)
    {
      if (null == ink)
        throw new ArgumentNullException(nameof(ink));
      if (null == objects)
        throw new ArgumentNullException(nameof(objects));

      IntPtr ptr_objects = UnsafeNativeMethods.ON_SimpleArray_3dmObjectAttributes_New();
      try
      {
        foreach (ObjectAttributes attributes in objects)
        {
          // Native indices must line up with objects
          if (null == attributes)
            throw new ArgumentException("objects cannot contain null", nameof(objects));
          UnsafeNativeMethods.ON_SimpleArray_3dmObjectAttributes_Add(ptr_objects, attributes.ConstPointer());
        }

        using (var indices = new Rhino.Runtime.InteropWrappers.SimpleArrayInt())
        using (var xforms = new Rhino.Runtime.InteropWrappers.SimpleArrayDouble())
        {
          int count = UnsafeNativeMethods.ON_Markup_GetErasersHiding(ink.ConstPointer(), ptr_objects, indices.NonConstPointer(), xforms.NonConstPointer());
          eraserIndices = indices.ToArray();
          double[] values = xforms.ToArray();
          eraserTransforms = new Transform[values.Length / 16];
          for (int i = 0; i < eraserTransforms.Length; i++)
          {
            var xform = new Transform();
            for (int row = 0; row < 4; row++)
              for (int column = 0; column < 4; column++)
                xform[row, column] = values[16 * i + 4 * row + column];
            eraserTransforms[i] = xform;
          }
          return count;
        }
      }
      finally
      {
        UnsafeNativeMethods.ON_SimpleArray_3dmObjectAttributes_Delete(ptr_objects);
        GC.KeepAlive(ink);
        GC.KeepAlive(objects);
      }
    }

    #endregion
  }
}
