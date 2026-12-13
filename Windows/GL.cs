using System;
using System.Runtime.InteropServices;
using V = System.Numerics.Vector3;
using Slip;
public static class GL
{
    const string dll = "opengl32.dll";
    [DllImport("user32")] public static extern IntPtr GetDC(IntPtr h);
    [DllImport("gdi32")] static extern int ChoosePixelFormat(IntPtr h, byte[] b);
    [DllImport("gdi32")] static extern bool SetPixelFormat(IntPtr h, int i, byte[] b);
    [DllImport("gdi32")] public static extern bool SwapBuffers(IntPtr h);
    [DllImport(dll)] static extern IntPtr wglCreateContext(IntPtr h);
    [DllImport(dll)] static extern bool wglMakeCurrent(IntPtr h, IntPtr c);
    [DllImport(dll)] public static extern void glClearColor(float a, float b, float c, float d);
    [DllImport(dll)] public static extern void glClear(int m);
    [DllImport(dll)] public static extern void glEnable(int k);
    [DllImport(dll)] public static extern void glDisable(int k);
    [DllImport(dll)] public static extern void glViewport(int x, int y, int w, int h);
    [DllImport(dll)] public static extern void glMatrixMode(int k);
    [DllImport(dll)] public static extern void glLoadIdentity();
    [DllImport(dll)] public static extern void glLoadMatrixf(float[] a);
    [DllImport(dll)] public static extern void glMultMatrixf(float[] a);
    [DllImport(dll)] public static extern void glFrustum(double l, double r, double b, double t, double n, double f);
    [DllImport(dll)] public static extern void glBegin(int m);
    [DllImport(dll)] public static extern void glEnd();
    [DllImport(dll)] public static extern void glVertex3f(float x, float y, float z);
    [DllImport(dll)] public static extern void glColor3ub(byte a, byte b, byte c);
    [DllImport(dll)] public static extern void glNewList(int n, int k);
    [DllImport(dll)] public static extern void glEndList();
    [DllImport(dll)] public static extern void glCallList(int n);
    [DllImport(dll)] public static extern void glPushMatrix();
    [DllImport(dll)] public static extern void glPopMatrix();
    [DllImport(dll)] public static extern int glGetError();
    [DllImport(dll)] public static extern void glFogf(int k, float n);
    [DllImport(dll)] public static extern void glFogfv(int k, float[] n);
    [DllImport(dll)] public static extern void glBlendFunc(int a, int b);
    [DllImport(dll)] public static extern void glRasterPos2f(float a, float b);
    [DllImport(dll)] public static extern void glPixelZoom(float x, float y);
    [DllImport(dll)] public static extern void glDrawPixels(int w, int h, int format, int type, IntPtr data);
    [DllImport(dll)] public static extern IntPtr glGetString(int n);
    [DllImport(dll)] public static extern void glFinish();
    public static IntPtr Init(IntPtr h)
    {
        IntPtr dc = GetDC(h);
        byte[] p = new byte[40];
        p[0] = 40;
        p[2] = 1;
        p[4] = 37;
        p[9] = 32;
        p[23] = 24;
        if (!SetPixelFormat(dc, ChoosePixelFormat(dc, p), p) || !wglMakeCurrent(dc, wglCreateContext(dc)))
            throw new Exception("OpenGL context unavailable");
        return dc;
    }
    public static void Color(int c) => glColor3ub((byte)(c >> 16), (byte)(c >> 8), (byte)c);
    public static void Vertex(V v) => glVertex3f(v.X, v.Y, v.Z);
    public static void Draw(Geo g)
    {
        glBegin(4);
        foreach (var f in g.faces)
        {
            Color(f.color);
            Vertex(f.a);
            Vertex(f.b);
            Vertex(f.c);
        }
        glEnd();
    }
    public static void List(int id, Geo g)
    {
        glNewList(id, 4864);
        Draw(g);
        glEndList();
    }
    static float[] matrix = new float[16];
    public static void Object(int id, Pose t)
    {
        V a = t.r, b = t.u, c = t.f, d = t.p;
        var m = matrix;
        m[0] = a.X;
        m[1] = a.Y;
        m[2] = a.Z;
        m[4] = b.X;
        m[5] = b.Y;
        m[6] = b.Z;
        m[8] = c.X;
        m[9] = c.Y;
        m[10] = c.Z;
        m[12] = d.X;
        m[13] = d.Y;
        m[14] = d.Z;
        m[15] = 1;
        glPushMatrix();
        glMultMatrixf(m);
        glCallList(id);
        glPopMatrix();
    }
    public static void Camera(Pose t, float fov, int w, int h, int sky)
    {
        float r = (sky >> 16) / 255f, g = ((sky >> 8) & 255) / 255f, b = (sky & 255) / 255f;
        glClearColor(r, g, b, 1);
        glClear(16640);
        glViewport(0, 0, w, h);
        glEnable(2929);
        glEnable(2912);
        glFogf(2917, 9729);
        glFogf(2915, 105);
        glFogf(2916, 540);
        glFogfv(2918, new[] { r, g, b, 1 });
        glMatrixMode(5889);
        glLoadIdentity();
        double y = .18 * Math.Tan(fov * Math.PI / 360), x = y * w / h;
        glFrustum(-x, x, -y, y, .18, 950);
        glMatrixMode(5888);
        V a = t.r, u = t.u, c = -t.f, p = t.p;
        glLoadMatrixf(new[] { a.X, u.X, c.X, 0, a.Y, u.Y, c.Y, 0, a.Z, u.Z, c.Z, 0, -V.Dot(a, p), -V.Dot(u, p), -V.Dot(c, p), 1 });
    }
}
