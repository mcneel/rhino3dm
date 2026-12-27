#include "stdafx.h"


RH_C_FUNCTION ON_Markup* ON_Markup_New(const ON_Markup* pConstMarkup)
{
  if (pConstMarkup)
    return new ON_Markup(*pConstMarkup);
  return new ON_Markup();
}

RH_C_FUNCTION bool ON_Markup_IsUnset(const ON_Markup* markup)
{
  if (markup)
    return markup->MarkupAttributesEqual(ON_Markup::Unset);
  return true;
}

RH_C_FUNCTION void ON_Markup_Name(const ON_Markup* markup, ON_wString* wstring)
{
  if (markup)
  {
    (*wstring) = markup->Name();
  }
}

RH_C_FUNCTION void ON_Markup_SetName(unsigned int doc_sn, ON_Markup* markup, ON_wString* wstring)
{
  if (nullptr == markup || nullptr == wstring)
    return;
  // RH-97279: mutate the markup we were handed (the managed wrapper's non-const pointer) in place, so
  // a following setter starts from this change instead of a stale copy that silently reverts it. Push
  // to the table only when doc-backed; doc_sn 0 (a non-doc markup) just updates the object.
  markup->SetName(*wstring);
#if !defined(RHINO3DM_BUILD)
  CRhinoDoc* doc = CRhinoDoc::FromRuntimeSerialNumber(doc_sn);
  if (doc)
    doc->MarkupTable().ModifyMarkup(*markup, markup->Index(), true);
#endif
}

RH_C_FUNCTION void ON_Markup_Comments(const ON_Markup* markup, ON_wString* wstring)
{
  if (markup)
  {
    (*wstring) = markup->Comments();
  }
}

RH_C_FUNCTION void ON_Markup_SetComments(unsigned int doc_sn, ON_Markup* markup, ON_wString* wstring)
{
  if (nullptr == markup || nullptr == wstring)
    return;
  // RH-97279: mutate in place (see ON_Markup_SetName) so the Name and Comments setters no longer
  // revert each other; push to the table only when doc-backed.
  markup->SetComments(*wstring);
#if !defined(RHINO3DM_BUILD)
  CRhinoDoc* doc = CRhinoDoc::FromRuntimeSerialNumber(doc_sn);
  if (doc)
    doc->MarkupTable().ModifyMarkup(*markup, markup->Index(), true);
#endif
}

RH_C_FUNCTION const ON_3dmRevisionHistory* ON_Markup_ReadRevisionHistory(const ON_Markup* markup, ON_wString* pStringCreated, ON_wString* pStringLastEdited, int* pRevision)
{
  const ON_3dmRevisionHistory* rc = nullptr;
  if (markup && pStringCreated && pStringLastEdited && pRevision)
  {
    const ON_3dmRevisionHistory& revision_history = markup->RevisionHistory();
    *pStringCreated = revision_history.m_sCreatedBy;
    *pStringLastEdited = revision_history.m_sLastEditedBy;
    *pRevision = revision_history.m_revision_count;
    rc = &revision_history;
  }
  return rc;
}

RH_C_FUNCTION const ON_Viewport* ON_Markup_Viewport(const ON_Markup* markup)
{
  return markup ? &markup->Viewport() : nullptr;
}

RH_C_FUNCTION bool ON_Markup_IsPageView(const ON_Markup* markup)
{
  return markup && markup->IsPageView();
}

// RH-99883: ON_WindowsBitmap holds a Windows DIB, so .bmp file bytes are a file header in front of its pixels.
RH_C_FUNCTION bool ON_Markup_GetBackgroundImageBytes(const ON_Markup* markup, ON_SimpleArray<unsigned char>* bytes)
{
  if (nullptr == markup || nullptr == bytes)
    return false;
  const ON_WindowsBitmap& bitmap = markup->BackgroundBitmap();
  const int bits_per_pixel = bitmap.BitsPerPixel();
  const unsigned char* bits = bitmap.Bits(0);
  if (bitmap.Width() < 1 || 0 == bitmap.Height() || (24 != bits_per_pixel && 32 != bits_per_pixel) || nullptr == bits)
    return false;

  const unsigned int header_size = 14 + 40;
  const unsigned int image_size = (unsigned int)bitmap.SizeofImage();
  bytes->SetCount(0);
  bytes->Reserve(header_size + image_size);
  auto put = [bytes](unsigned int value, int byte_count)
  {
    for (int i = 0; i < byte_count; i++)
      bytes->Append((unsigned char)((value >> (8 * i)) & 0xFF));
  };
  put('B', 1); put('M', 1); put(header_size + image_size, 4); put(0, 4); put(header_size, 4);
  put(40, 4); put((unsigned int)bitmap.Width(), 4); put((unsigned int)bitmap.Height(), 4);
  put(1, 2); put((unsigned int)bits_per_pixel, 2); put(0, 4); put(image_size, 4);
  put(2835, 4); put(2835, 4); put(0, 4); put(0, 4);
  bytes->Append((int)image_size, bits);
  return true;
}

RH_C_FUNCTION bool ON_Markup_IsEraser(const ON_3dmObjectAttributes* pConstAttributes)
{
  return pConstAttributes && ON_Markup::IsEraser(*pConstAttributes);
}

// RH-99883: each transform comes back as 16 doubles, row-major.
RH_C_FUNCTION int ON_Markup_GetErasersHiding(const ON_3dmObjectAttributes* pConstInk, const ON_SimpleArray<const ON_3dmObjectAttributes*>* pConstObjects, ON_SimpleArray<int>* pEraserIndices, ON_SimpleArray<double>* pEraserXforms)
{
  if (nullptr == pConstInk || nullptr == pConstObjects || nullptr == pEraserIndices || nullptr == pEraserXforms)
    return 0;
  ON_SimpleArray<ON_Xform> xforms;
  const int count = ON_Markup::GetErasersHiding(*pConstInk, *pConstObjects, *pEraserIndices, xforms);
  pEraserXforms->SetCount(0);
  for (int i = 0; i < xforms.Count(); i++)
    pEraserXforms->Append(16, &xforms[i].m_xform[0][0]);
  return count;
}

// RH-99883: Rhino-only from here on; rhino3dm builds the OpenNURBS wrappers above.
#if !defined(RHINO3DM_BUILD)
RH_C_FUNCTION bool ON_Markup_GetBackgroundImage(const ON_Markup* markup, CRhinoDib* pRhinoDib)
{
  return nullptr != markup && nullptr != pRhinoDib && pRhinoDib->FromOnWindowsBitmap(markup->BackgroundBitmap());
}

RH_C_FUNCTION CRhinoDib* ON_Markup_Bitmap(unsigned int doc_sn, const ON_Markup* markup)
{
  if (nullptr != markup)
  {
    CRhinoDib* dib = new CRhinoDib();
    if (RhCreateMarkupImage(doc_sn, markup, *dib))
    {
      return dib;
    }
    else
    {
      delete dib;
      dib = nullptr;
    }
  }
  return nullptr;
}

RH_C_FUNCTION CRhinoDib* ON_Markup_Thumbnail(unsigned int doc_sn, const ON_Markup* markup, int height)
{
  if (nullptr != markup)
  {
    CRhinoDib* dib = new CRhinoDib();
    if (RhCreateMarkupImage(doc_sn, markup, *dib, height))
    {
      return dib;
    }
    else
    {
      delete dib;
      dib = nullptr;
    }
  }
  return nullptr;
}

RH_C_FUNCTION void ON_Markup_CopyToClipboard(unsigned int doc_sn, const ON_Markup* markup)
{
  if (nullptr != markup)
  {
    CRhinoDib dib;
    RhCreateMarkupImage(doc_sn, markup, dib);
    dib.CopyToClipboard();
  }
}

RH_C_FUNCTION void ON_Markup_WriteToFile(unsigned int doc_sn, const ON_Markup* markup)
{
  if (nullptr != markup)
  {
    CRhinoDib dib;
    if (RhCreateMarkupImage(doc_sn, markup, dib))
    {
      dib.WriteToFile();
    }
  }
}

RH_C_FUNCTION void Markup_Active_View(unsigned int docSerialNumber, ON_PLANE_STRUCT* planeOut)
{
  ON_Plane plane  = RhGetMarkupViewPlane(docSerialNumber);
  if (planeOut) CopyToPlaneStruct(*planeOut, plane);
}

RH_C_FUNCTION void ON_Markup_Active_Tool(unsigned int docSerialNumber, ON_wString* wstring)
{
  ON_wString toolCommand = RhMarkupActiveToolCommand(docSerialNumber);
  (*wstring) = toolCommand;
}

RH_C_FUNCTION int ON_Markup_viewing_index(unsigned int docSerialNumber)
{
  return RhDocIsViewingMarkupIndex(docSerialNumber);
}

RH_C_FUNCTION void ON_Markup_WriteToFiles(ON_SimpleArray<int>* markups, unsigned int docSerialNumber)
{
  CRhinoDoc* doc = CRhinoDoc::FromRuntimeSerialNumber(docSerialNumber);
  if (doc)
  {
    if (markups->Count() > 0)
    {
      ON_wString dir;
      CRhinoCommand::result getFolder = CRhinoFileUtilities::GetDirectory(dir);

      if (getFolder == CRhinoCommand::success)
      {
        for (int i = 0; i < markups->Count(); i++)
        {
          int* markupIndex = markups->At(i);
          const CRhinoMarkup* markup = doc->MarkupTable().MarkupFromIndex(*markupIndex, false);
          if (markup)
          {
            CRhinoDib dib;
            if (RhCreateMarkupImage(docSerialNumber, markup, dib))
            {
              ON_wString filePath;
              ON_wString modelName = doc->GetTitle();
              ON_wString markupName = markup->Name();
              ON_wString fileName;
              fileName.Format(L"%s_%s", modelName.Array(), markupName.Array());
              CRhinoFileUtilities::MakeFullPath(filePath, dir, fileName, L"jpg");
              dib.WriteToFile(filePath);
            }
          }
        }
      }

    }
  }
}
#endif
