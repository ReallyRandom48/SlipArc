using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using Slip;
using static GL;
public sealed class Overlay : ICanvas
{
    readonly Bitmap bmp = new Bitmap(960, 540, PixelFormat.Format32bppArgb);
    Graphics g;
    Dictionary<int, Font> fonts = new Dictionary<int, Font>();
    SolidBrush brush = new SolidBrush(System.Drawing.Color.White);
    public Overlay()
    {
        g = Graphics.FromImage(bmp);
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
    }
    readonly Pen stroke = new Pen(System.Drawing.Color.White);
    public void Line(int x, int y, int endX, int endY, int width, int color)
    {
        stroke.Color = System.Drawing.Color.FromArgb(unchecked((int)0xff000000) | color);
        stroke.Width = width;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.DrawLine(stroke, x, y, endX, endY);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
    }
    public void Rect(int x, int y, int w, int h, int c)
    {
        brush.Color = System.Drawing.Color.FromArgb(unchecked((int)0xff000000) | c);
        g.FillRectangle(brush, x, y, w, h);
    }
    public void Text(int x, int y, int s, int c, string value)
    {
        if (!fonts.TryGetValue(s, out Font f))
            fonts[s] = f = new Font("Segoe UI", s, FontStyle.Bold, GraphicsUnit.Pixel);
        brush.Color = System.Drawing.Color.FromArgb(unchecked((int)0xff000000) | c);
        g.DrawString(value, f, brush, x, y);
    }
    public void Paint(Game game, int w, int h)
    {
        g.Clear(System.Drawing.Color.Transparent);
        game.Paint(this);
        g.Flush();
        var data = bmp.LockBits(new Rectangle(0, 0, 960, 540), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        glDisable(2912);
        glDisable(2929);
        glEnable(3042);
        glBlendFunc(770, 771);
        glMatrixMode(5889);
        glLoadIdentity();
        glMatrixMode(5888);
        glLoadIdentity();
        glRasterPos2f(-1, 1);
        glPixelZoom(w / 960f, -h / 540f);
        glDrawPixels(960, 540, 32993, 5121, data.Scan0);
        glDisable(3042);
        bmp.UnlockBits(data);
    }
#if !SHIPPING
    [DllImport("opengl32.dll")] static extern void glReadPixels(int x, int y, int w, int h, int format, int type, IntPtr dest);
    public static void Capture(int w, int h, string path)
    {
        using (var shot = new Bitmap(w, h, PixelFormat.Format24bppRgb))
        {
            var b = shot.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            glReadPixels(0, 0, w, h, 32992, 5121, b.Scan0);
            shot.UnlockBits(b);
            shot.RotateFlip(RotateFlipType.RotateNoneFlipY);
            shot.Save(path, ImageFormat.Png);
        }
    }
#endif
}
public static class Controller
{
    [StructLayout(LayoutKind.Sequential)]
    struct State
    {
        public uint n; public ushort buttons; public byte l, r; public short x, y, u, v;
    }
    [DllImport("xinput1_4.dll")] static extern int XInputGetState(int id, out State s);
    public static PadInput Poll()
    {
        if (XInputGetState(0, out State s) != 0)
            return default;
        int z = s.buttons;
        return new PadInput
        {
            x = s.x / 32768f,
            y = s.y / 32768f,
            gas = s.r / 255f,
            brake = s.l / 255f,
            left = (z & 256) > 0,
            right = (z & 512) > 0,
            fire = (z & 4096) > 0,
            back = (z & 8192) > 0,
            rear = (z & 8192) > 0,
            start = (z & 16) > 0,
            recover = (z & 32768) > 0,
            cam = (z & 16384) > 0,
            prev = (z & 4) > 0 || s.x < -18000,
            next = (z & 8) > 0 || s.x > 18000,
            up = (z & 1) > 0 || s.y > 18000,
            down = (z & 2) > 0 || s.y < -18000
        };
    }
}
