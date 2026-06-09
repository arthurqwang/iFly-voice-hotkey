using System.Runtime.InteropServices;
using System.Diagnostics;

namespace VoiceHotkey;

/// 右Ctrl→F6：按住右Ctrl触发讯飞语音输入（默认快捷键F6）
static class Program
{
    const int VK_RCTRL = 0xA3, VK_LCTRL = 0xA2, VK_F6 = 0x75;
    static bool _wasDown, _combo;
    static int _lockTicks; // 锁定计时器

    [STAThread]
    static void Main()
    {
        using var m = new Mutex(true, "VoiceHotkey", out bool c);
        if (!c) return;
        ApplicationConfiguration.Initialize();

        var icon = new NotifyIcon
        {
            Icon = MakeIcon(),
            Text = "讯飞热键\n右Ctrl→F6",
            Visible = true
        };
        var menu = new ContextMenuStrip();
        menu.Items.Add("测试F6", null, (_, _) => { SendF6(false); SendF6(true); });
        menu.Items.Add("退出", null, (_, _) => { icon.Visible = false; Application.Exit(); });
        icon.ContextMenuStrip = menu;

        using var f = new Form { WindowState = FormWindowState.Minimized, ShowInTaskbar = false, Size = new(1, 1) };
        f.Load += (_, _) => icon.ShowBalloonTip(2000, "讯飞热键", "已启动", ToolTipIcon.Info);

        var t = new System.Windows.Forms.Timer { Interval = 10 };
        t.Tick += (_, _) =>
        {
            // 锁定期间不处理新按键事件
            if (_lockTicks > 0)
            {
                _lockTicks--;
                if (_lockTicks == 0)
                {
                    // 锁定期结束：重新同步物理状态
                    bool held = (GetAsyncKeyState(VK_RCTRL) & 0x8000) != 0;
                    _wasDown = held;
                    if (!held) { _combo = true; SendF6(true); } // 锁定期内已释放→结束
                }
                return;
            }

            bool rCtrl = (GetAsyncKeyState(VK_RCTRL) & 0x8000) != 0;

            if (rCtrl && !_wasDown)
            {
                // 按下：释放Ctrl→按住F6→锁定300ms等状态稳定
                ReleaseCtrl();
                SendF6(false);
                _combo = false;
                _lockTicks = 30; // 300ms锁定
            }
            else if (rCtrl && _wasDown)
            {
                // 持续按住：检测组合键
                if (!_combo && AnyOtherKey()) { _combo = true; SendF6(true); }
            }
            else if (!rCtrl && _wasDown)
            {
                // 释放
                if (!_combo) SendF6(true);
            }
            _wasDown = rCtrl;
        };
        t.Start();
        Application.Run();
    }

    static void ReleaseCtrl()
    {
        for (int i = 0; i < 3; i++) // 多发几次确保生效
        {
            var inp = new INPUT[1];
            inp[0].type = 1;
            inp[0].u.ki = new KEYBDINPUT { wVk = VK_RCTRL, dwFlags = 2 };
            SendInput(1, inp, INPUT_SIZE);
            keybd_event((byte)VK_RCTRL, 0, 2, 0);
        }
    }

    static void SendF6(bool keyUp)
    {
        uint flags = keyUp ? 2u : 0u;
        var inp = new INPUT[1];
        inp[0].type = 1;
        inp[0].u.ki = new KEYBDINPUT { wVk = VK_F6, dwFlags = flags };
        SendInput(1, inp, INPUT_SIZE);
        keybd_event((byte)VK_F6, 0, flags, 0);
    }

    static bool AnyOtherKey()
    {
        for (int k = 0x41; k <= 0x5A; k++) if ((GetAsyncKeyState(k) & 0x8000) != 0) return true;
        for (int k = 0x30; k <= 0x39; k++) if ((GetAsyncKeyState(k) & 0x8000) != 0) return true;
        int[] ex = [0x08, 0x09, 0x0D, 0x1B, 0x20, 0x25, 0x27, 0x2E, 0x5B, 0x5C, 0xA0, 0xA1, 0xA2, 0xA4];
        foreach (int k in ex) if ((GetAsyncKeyState(k) & 0x8000) != 0) return true;
        return false;
    }

    static Icon MakeIcon()
    {
        using var b = new System.Drawing.Bitmap(16, 16);
        using var g = System.Drawing.Graphics.FromImage(b);
        g.Clear(System.Drawing.Color.Transparent);
        g.FillEllipse(System.Drawing.Brushes.DodgerBlue, 0, 0, 16, 16);
        g.DrawString("F", new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold), System.Drawing.Brushes.White, 2, 2);
        return Icon.FromHandle(b.GetHicon());
    }

    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int v);
    [DllImport("user32.dll")] static extern void keybd_event(byte b, byte s, uint f, UIntPtr x);
    [DllImport("user32.dll", SetLastError = true)]
    static extern uint SendInput(uint n, INPUT[] p, int sz);

    static readonly int INPUT_SIZE = IntPtr.Size == 8 ? 40 : 28;

    [StructLayout(LayoutKind.Explicit)]
    struct INPUT_UNION { [FieldOffset(0)] public MOUSEINPUT mi; [FieldOffset(0)] public KEYBDINPUT ki; [FieldOffset(0)] public HARDWAREINPUT hi; }
    [StructLayout(LayoutKind.Sequential)]
    struct INPUT { public int type; public INPUT_UNION u; }
    [StructLayout(LayoutKind.Sequential)]
    struct KEYBDINPUT { public ushort wVk, wScan; public uint dwFlags, time; public IntPtr dwExtraInfo; }
    [StructLayout(LayoutKind.Sequential)]
    struct MOUSEINPUT { public int dx, dy; public uint mouseData, dwFlags, time; public IntPtr dwExtraInfo; }
    [StructLayout(LayoutKind.Sequential)]
    struct HARDWAREINPUT { public uint uMsg; public ushort wParamL, wParamH; }
}
