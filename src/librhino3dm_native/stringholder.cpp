#include "stdafx.h"

#if defined(__APPLE__) && defined(RHINO3DM_BUILD)
ON_wString unichar2on(const unichar* inStr)
{
  // RH-78759 unichar strings are UTF-16 and wchar_t is UTF-32 on Apple.
  // Decode surrogate pairs instead of copying one 16-bit unit at a time.
  ON_wString wstr;
  if (nullptr == inStr)
    return wstr;

  int inStrLen = 0;
  while (inStr[inStrLen])
    inStrLen++;
  if (0 == inStrLen)
    return wstr;

  const ON__UINT16* sUTF16 = (const ON__UINT16*)inStr;
  unsigned int error_status = 0;
  const int count = ON_ConvertUTF16ToWideChar(0, sUTF16, inStrLen, nullptr, 0,
                                              &error_status, 0xFFFFFFFF, 0xFFFD, nullptr);
  if (count > 0)
  {
    wstr.SetLength(count);
    error_status = 0;
    ON_ConvertUTF16ToWideChar(0, sUTF16, inStrLen, wstr.Array(), count,
                              &error_status, 0xFFFFFFFF, 0xFFFD, nullptr);
  }
  return wstr;
}
#endif

CRhCmnStringHolder::CRhCmnStringHolder()
{
#if defined(__APPLE__)
  m_macString = NULL;
#endif
}

CRhCmnStringHolder::~CRhCmnStringHolder()
{
#if defined(__APPLE__)
  if( NULL!=m_macString )
    free(m_macString);
#endif
}

void CRhCmnStringHolder::Set(const ON_wString& s)
{
#if defined(__APPLE__)
  if( NULL!=m_macString )
  {
    free(m_macString);
    m_macString = NULL;
  }
  
  const wchar_t* inStr = s.Array();
  if( inStr != NULL )
  {
    // RH-78759 wchar_t is UTF-32 on Apple and unichar is UTF-16.
    // Encode code points above U+FFFF as surrogate pairs instead of
    // truncating each wchar_t to 16 bits.
    static_assert(sizeof(wchar_t) == sizeof(ON__UINT32), "Apple wchar_t is expected to be UTF-32");
    const ON__UINT32* sUTF32 = (const ON__UINT32*)inStr;
    const int strLen = s.Length();
    unsigned int error_status = 0;
    int count = strLen > 0
      ? ON_ConvertUTF32ToUTF16(0, sUTF32, strLen, nullptr, 0, &error_status, 0xFFFFFFFF, 0xFFFD, nullptr)
      : 0;
    if (count < 0)
      count = 0;
    m_macString = (unichar*) calloc (sizeof(unichar), count+1);
    if (count > 0)
    {
      error_status = 0;
      ON_ConvertUTF32ToUTF16(0, sUTF32, strLen, (ON__UINT16*)m_macString, count,
                             &error_status, 0xFFFFFFFF, 0xFFFD, nullptr);
    }
  }
#else
  m_winString = s;
#endif
}

const RHMONO_STRING* CRhCmnStringHolder::Array() const
{
#if defined (_WIN32)
    return m_winString.Array();
#endif
    
#if defined(__APPLE__)
  return m_macString;
#endif

#if defined (ON_RUNTIME_ANDROID) || defined(ON_RUNTIME_LINUX) || defined(ON_RUNTIME_WASM)
  const ON__UINT32* sUTF32 = (const ON__UINT32*)m_winString.Array();
  int length = m_winString.Length();
  unsigned int error_status = 0;
  unsigned int error_mask = 0xFFFFFFFF;
  ON__UINT32 error_code_point = 0xFFFD;
  // RH-78759 code points above U+FFFF need two UTF-16 units, so size the
  // output buffer with a counting pass instead of assuming length units
  int count = length > 0
    ? ON_ConvertUTF32ToUTF16(0, sUTF32, length, nullptr, 0,
                             &error_status, error_mask, error_code_point, 0)
    : 0;
  if (count < 0)
    count = 0;
  CRhCmnStringHolder* pThis = const_cast<CRhCmnStringHolder*>(this);
  pThis->m_android.Reserve(count+1);
  pThis->m_android.Zero();
  ON__UINT16* sUTF16 = pThis->m_android.Array();
  error_status = 0;
  ON_ConvertUTF32ToUTF16( 0, sUTF32, length, sUTF16, count,
                         &error_status, error_mask, error_code_point, 0);
  return sUTF16;
#endif
}
