using System;
using System.Runtime.InteropServices;
using UnityEngine;

public static class ClipboardImage
{
    public static bool IsSupported =>
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        true;
#else
        false;
#endif

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
    const uint CF_DIB = 8;
    const uint GMEM_MOVEABLE = 0x0002;

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool OpenClipboard(IntPtr hWndNewOwner);

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool CloseClipboard();

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool EmptyClipboard();

    [DllImport("user32.dll", SetLastError = true)]
    static extern IntPtr SetClipboardData(uint uFormat, IntPtr hMem);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern uint RegisterClipboardFormat(string lpszFormat);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern IntPtr GlobalAlloc(uint uFlags, UIntPtr dwBytes);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern IntPtr GlobalLock(IntPtr hMem);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool GlobalUnlock(IntPtr hMem);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern IntPtr GlobalFree(IntPtr hMem);
#endif

    public static bool TryCopy(Texture2D source, byte[] png, int dibMaxSide)
    {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        if (source == null) return false;

        byte[] dib = BuildDib(source, dibMaxSide);

        if (!OpenClipboard(IntPtr.Zero)) return false;

        try
        {
            EmptyClipboard();

            bool ok = SetData(CF_DIB, dib);

            uint pngFormat = RegisterClipboardFormat("PNG");
            if (png != null && pngFormat != 0)
                ok |= SetData(pngFormat, png);

            return ok;
        }
        finally
        {
            CloseClipboard();
        }
#else
        return false;
#endif
    }

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
    static bool SetData(uint format, byte[] data)
    {
        IntPtr handle = GlobalAlloc(GMEM_MOVEABLE, (UIntPtr)(ulong)data.Length);
        if (handle == IntPtr.Zero) return false;

        IntPtr ptr = GlobalLock(handle);
        if (ptr == IntPtr.Zero)
        {
            GlobalFree(handle);
            return false;
        }

        Marshal.Copy(data, 0, ptr, data.Length);
        GlobalUnlock(handle);

        if (SetClipboardData(format, handle) == IntPtr.Zero)
        {
            GlobalFree(handle);
            return false;
        }

        return true;
    }

    static byte[] BuildDib(Texture2D source, int maxSide)
    {
        Texture2D tex = source;
        bool temporary = false;
        int w = source.width;
        int h = source.height;

        int longest = Mathf.Max(w, h);
        if (maxSide > 0 && longest > maxSide)
        {
            float s = (float)maxSide / longest;
            int nw = Mathf.Max(1, Mathf.RoundToInt(w * s));
            int nh = Mathf.Max(1, Mathf.RoundToInt(h * s));

            RenderTexture rt = RenderTexture.GetTemporary(nw, nh, 0,
                RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            RenderTexture previous = RenderTexture.active;

            Graphics.Blit(source, rt);
            RenderTexture.active = rt;

            tex = new Texture2D(nw, nh, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, nw, nh), 0, 0);

            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(rt);

            temporary = true;
            w = nw;
            h = nh;
        }

        Color32[] pixels = tex.GetPixels32();

        const int headerSize = 40;
        byte[] data = new byte[headerSize + w * h * 4];

        WriteInt(data, 0, headerSize);
        WriteInt(data, 4, w);
        WriteInt(data, 8, h);
        data[12] = 1;
        data[14] = 32;
        WriteInt(data, 16, 0);
        WriteInt(data, 20, w * h * 4);

        int o = headerSize;
        for (int i = 0; i < pixels.Length; i++)
        {
            Color32 c = pixels[i];
            data[o++] = c.b;
            data[o++] = c.g;
            data[o++] = c.r;
            data[o++] = 255;
        }

        if (temporary) UnityEngine.Object.Destroy(tex);

        return data;
    }

    static void WriteInt(byte[] buffer, int offset, int value)
    {
        buffer[offset] = (byte)value;
        buffer[offset + 1] = (byte)(value >> 8);
        buffer[offset + 2] = (byte)(value >> 16);
        buffer[offset + 3] = (byte)(value >> 24);
    }
#endif
}