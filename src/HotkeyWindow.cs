using System;
using System.Windows.Forms;

namespace ScreenOff;

/// <summary>承载全局热键的隐藏窗口：Alt+3 关屏 / Alt+2 解锁。</summary>
internal sealed class HotkeyWindow : NativeWindow, IDisposable
{
    public const int HkOff = 1;     // Alt+3 关屏
    public const int HkRestore = 2; // Alt+2 解锁

    private readonly TrayContext _context;
    private bool _registered;

    public HotkeyWindow(TrayContext context)
    {
        _context = context;
        CreateHandle(new CreateParams());
        Register();
    }

    public bool Registered => _registered;

    private void Register()
    {
        var mods = Native.MOD_ALT | Native.MOD_NOREPEAT;
        _registered =
            Native.RegisterHotKey(Handle, HkRestore, mods, 0x32) &  // Alt+2 解锁
            Native.RegisterHotKey(Handle, HkOff, mods, 0x33);       // Alt+3 关屏
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == Native.WM_HOTKEY)
        {
            _context.OnHotkey(m.WParam.ToInt32());
            return;
        }

        base.WndProc(ref m);
    }

    public void Dispose()
    {
        if (Handle != IntPtr.Zero)
        {
            Native.UnregisterHotKey(Handle, HkOff);
            Native.UnregisterHotKey(Handle, HkRestore);
            DestroyHandle();
        }
    }
}
