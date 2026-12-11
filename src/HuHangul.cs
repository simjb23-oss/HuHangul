using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Reflection;

[assembly: AssemblyTitle("HuHangul")]
[assembly: AssemblyProduct("휴한글")]
[assembly: AssemblyCompany("Hurom")]
[assembly: AssemblyVersion("1.2.0.0")]

// 휴한글 — HWP · HWPX 열기 · 글자 고치기. 오픈소스 rhwp(MIT)의 편집기를 이 PC 안에서만 돌려 Edge 앱 창으로 보여 준다.
static class HuHangul
{
    static string root;
    static readonly Dictionary<string, string> Mime = new Dictionary<string, string> {
        {".html","text/html; charset=utf-8"},{".js","text/javascript; charset=utf-8"},{".css","text/css; charset=utf-8"},
        {".json","application/json"},{".webmanifest","application/manifest+json"},{".wasm","application/wasm"},
        {".svg","image/svg+xml"},{".png","image/png"},{".ico","image/x-icon"},{".woff","font/woff"},{".woff2","font/woff2"},
        {".ttf","font/ttf"},{".otf","font/otf"},{".txt","text/plain; charset=utf-8"}
    };

    [STAThread]
    static void Main(string[] args)
    {
        root = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "site");
        if (!Directory.Exists(root)) { MessageBox.Show("site 폴더가 없습니다. 다시 설치해 주세요.", "휴한글"); return; }
        int port = FreePort(); string hp = Environment.GetEnvironmentVariable("HH_PORT"); if (!string.IsNullOrEmpty(hp)) port = int.Parse(hp);
        HttpListener l = new HttpListener();
        l.Prefixes.Add("http://127.0.0.1:" + port + "/");
        try { l.Start(); } catch (Exception e) { MessageBox.Show("시작하지 못했습니다: " + e.Message, "휴한글"); return; }
        Thread t = new Thread(delegate() { Serve(l); });
        t.IsBackground = true; t.Start();

        string url = "http://127.0.0.1:" + port + "/rhwp/";
        string prof = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HuHangul", "profile");
        Directory.CreateDirectory(prof);
        string br = FindBrowser();
        if (br == null) { Process.Start(url); Thread.Sleep(int.MaxValue); return; }
        ProcessStartInfo psi = new ProcessStartInfo(br, "--app=" + url + " --user-data-dir=\"" + prof + "\" --proxy-server=\"127.0.0.1:9\" --proxy-bypass-list=\"127.0.0.1\" --no-first-run --no-default-browser-check --lang=ko --window-size=1280,860");
        psi.UseShellExecute = false;
        Process p = Process.Start(psi);
        // 창을 닫으면 끝낸다. Edge 가 다른 프로세스에 일을 넘기고 먼저 끝나는 일이 있어, 이 프로필을 쓰는 브라우저가 남았는지 직접 본다.
        Thread.Sleep(8000);
        int gone = 0;
        while (gone < 3) { Thread.Sleep(2000); if (Alive(prof)) gone = 0; else gone++; }
    }

    static bool Alive(string prof)
    {
        try
        {
            using (System.Management.ManagementObjectSearcher q = new System.Management.ManagementObjectSearcher("SELECT CommandLine FROM Win32_Process WHERE Name='msedge.exe' OR Name='chrome.exe'"))
                foreach (System.Management.ManagementBaseObject o in q.Get())
                { string cl = o["CommandLine"] as string; if (cl != null && cl.IndexOf(prof, StringComparison.OrdinalIgnoreCase) >= 0) return true; }
        }
        catch { return true; }
        return false;
    }

    static int FreePort()
    {
        TcpListener s = new TcpListener(IPAddress.Loopback, 0); s.Start();
        int port = ((IPEndPoint)s.LocalEndpoint).Port; s.Stop(); return port;
    }

    static string FindBrowser()
    {
        string pf86 = Environment.GetEnvironmentVariable("ProgramFiles(x86)"), pf = Environment.GetEnvironmentVariable("ProgramFiles");
        string lad = Environment.GetEnvironmentVariable("LOCALAPPDATA");
        string[] c = {
            Path.Combine(pf86 ?? "", @"Microsoft\Edge\Application\msedge.exe"), Path.Combine(pf ?? "", @"Microsoft\Edge\Application\msedge.exe"),
            Path.Combine(pf ?? "", @"Google\Chrome\Application\chrome.exe"), Path.Combine(pf86 ?? "", @"Google\Chrome\Application\chrome.exe"),
            Path.Combine(lad ?? "", @"Google\Chrome\Application\chrome.exe") };
        foreach (string x in c) if (File.Exists(x)) return x;
        return null;
    }

    static void Serve(HttpListener l)
    {
        while (true)
        {
            HttpListenerContext c;
            try { c = l.GetContext(); } catch { return; }
            ThreadPool.QueueUserWorkItem(delegate(object o) { Handle((HttpListenerContext)o); }, c);
        }
    }

    static void Handle(HttpListenerContext c)
    {
        try
        {
            string path = Uri.UnescapeDataString(c.Request.Url.AbsolutePath);
            if (path == "/") { c.Response.Redirect("/rhwp/"); c.Response.Close(); return; }
            if (!path.StartsWith("/rhwp/")) { c.Response.StatusCode = 404; c.Response.Close(); return; }
            string rel = path.Substring(6);
            if (rel == "") rel = "index.html";
            string full = Path.GetFullPath(Path.Combine(root, rel.Replace('/', Path.DirectorySeparatorChar)));
            if (!full.StartsWith(root + "\\", StringComparison.OrdinalIgnoreCase) || !File.Exists(full)) { c.Response.StatusCode = 404; c.Response.Close(); return; }
            string mt; if (!Mime.TryGetValue(Path.GetExtension(full).ToLowerInvariant(), out mt)) mt = "application/octet-stream";
            byte[] b = File.ReadAllBytes(full);
            c.Response.ContentType = mt;
            c.Response.ContentLength64 = b.Length;
            c.Response.OutputStream.Write(b, 0, b.Length);
            c.Response.Close();
        }
        catch { try { c.Response.Abort(); } catch { } }
    }
}
