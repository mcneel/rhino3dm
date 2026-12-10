using System;

namespace Rhino
{
  /// <summary>
  /// This class probably does not have to be publicly exposed
  /// </summary>
  class ThreadTerminator : IDisposable
  {
    IntPtr m_ptr_terminator; // ON_Terminator*
    System.Threading.CancellationTokenRegistration m_cancel_registration;

    public ThreadTerminator()
    {
      m_ptr_terminator = UnsafeNativeMethods.ON_Terminator_New();
    }

    ~ThreadTerminator() { Dispose(false); }

    public void Dispose()
    {
      Dispose(true);
      GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
      // Waits for a RequestCancel running on another thread, so the native terminator outlives it.
      if (disposing)
        m_cancel_registration.Dispose();

      if (IntPtr.Zero != m_ptr_terminator)
      {
        UnsafeNativeMethods.ON_Terminator_Delete(m_ptr_terminator);
      }
      m_ptr_terminator = IntPtr.Zero;
    }

    // Cancelling the token requests termination until this terminator is disposed.
    public void RequestCancelWhen(System.Threading.CancellationToken cancel)
    {
      m_cancel_registration = cancel.Register(RequestCancel);
    }

    public void RequestCancel()
    {
      UnsafeNativeMethods.ON_Terminator_Cancel(m_ptr_terminator);
    }

    public IntPtr NonConstPointer()
    {
      return m_ptr_terminator;
    }
  }
}