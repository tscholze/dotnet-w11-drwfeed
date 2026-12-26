using System.Diagnostics;
using System.Runtime.InteropServices;

namespace DrWindowsWidget;

/// <summary>Erklärt beim Start aus dem Startmenü, wie das Widget angeheftet wird.</summary>
internal static class WelcomeDialog
{
    private const int OpenBoard = 100;
    private const int OpenWebsite = 101;

    public static void Show()
    {
        switch (ShowDialog())
        {
            case OpenBoard:
                Open("ms-widgetboard:");
                break;
            case OpenWebsite:
                Open("https://www.drwindows.de/news");
                break;
        }
    }

    private static void Open(string uri)
    {
        using var process = Process.Start(new ProcessStartInfo(uri) { UseShellExecute = true });
    }

    private static int ShowDialog()
    {
        var buttons = new[]
        {
            new TaskDialogButton { Id = OpenBoard, Text = Marshal.StringToCoTaskMemUni("Widgetboard öffnen") },
            new TaskDialogButton { Id = OpenWebsite, Text = Marshal.StringToCoTaskMemUni("Dr. Windows im Browser öffnen") },
        };
        var pinnedButtons = GCHandle.Alloc(buttons, GCHandleType.Pinned);
        var icon = LoadImage(GetModuleHandle(null), ApplicationIconId, ImageIcon, 64, 64, 0);
        try
        {
            var config = new TaskDialogConfig
            {
                Size = (uint)Marshal.SizeOf<TaskDialogConfig>(),
                Flags = AllowCancellation | UseCommandLinks | (icon == IntPtr.Zero ? 0 : UseMainIconHandle),
                CommonButtons = CloseButton,
                WindowTitle = "Dr. Windows Widget",
                MainIcon = icon,
                MainInstruction = "Dr. Windows in deinem Widgetboard",
                Content = "So heftest du das Widget an:\n\n"
                    + "1. Öffne das Widgetboard mit Win+W.\n"
                    + "2. Klicke auf „+“.\n"
                    + "3. Wähle „Dr. Windows News“ und hefte es an.\n\n"
                    + "Die Größe änderst du über das Menü „…“ am Widget.",
                ButtonCount = (uint)buttons.Length,
                Buttons = pinnedButtons.AddrOfPinnedObject(),
                DefaultButton = OpenBoard,
                Footer = "Von Fans für Fans",
            };
            Marshal.ThrowExceptionForHR(TaskDialogIndirect(in config, out var pressed, IntPtr.Zero, IntPtr.Zero));
            return pressed;
        }
        finally
        {
            pinnedButtons.Free();
            foreach (var button in buttons)
            {
                Marshal.FreeCoTaskMem(button.Text);
            }

            if (icon != IntPtr.Zero)
            {
                DestroyIcon(icon);
            }
        }
    }

    private const uint UseMainIconHandle = 0x2;
    private const uint AllowCancellation = 0x8;
    private const uint UseCommandLinks = 0x10;
    private const uint CloseButton = 0x20;
    private const uint ImageIcon = 1;
    private const nint ApplicationIconId = 32512;

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    private struct TaskDialogButton
    {
        public int Id;
        public IntPtr Text;
    }

    // Reihenfolge und Packung entsprechen TASKDIALOGCONFIG in commctrl.h.
    [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Unicode)]
    private struct TaskDialogConfig
    {
        public uint Size;
        public IntPtr Parent;
        public IntPtr Instance;
        public uint Flags;
        public uint CommonButtons;
        public string? WindowTitle;
        public IntPtr MainIcon;
        public string? MainInstruction;
        public string? Content;
        public uint ButtonCount;
        public IntPtr Buttons;
        public int DefaultButton;
        public uint RadioButtonCount;
        public IntPtr RadioButtons;
        public int DefaultRadioButton;
        public string? VerificationText;
        public string? ExpandedInformation;
        public string? ExpandedControlText;
        public string? CollapsedControlText;
        public IntPtr FooterIcon;
        public string? Footer;
        public IntPtr Callback;
        public IntPtr CallbackData;
        public uint Width;
    }

    [DllImport("comctl32.dll", CharSet = CharSet.Unicode)]
    private static extern int TaskDialogIndirect(in TaskDialogConfig config, out int button, IntPtr radioButton, IntPtr verification);

    [DllImport("user32.dll", EntryPoint = "LoadImageW")]
    private static extern IntPtr LoadImage(IntPtr instance, nint name, uint type, int width, int height, uint flags);

    [DllImport("user32.dll")]
    private static extern bool DestroyIcon(IntPtr icon);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr GetModuleHandle(string? name);
}
