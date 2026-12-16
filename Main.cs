using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace McModJiang
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Server server = new Server();
                Application.Run(new MainForm(server));
            }
            catch (Exception ex)
            {
                WriteLog(ex);
                MessageBox.Show(ex.ToString(), "MC mod匠", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void WriteLog(Exception ex)
        {
            // 不落地日志文件；异常通过弹窗提示。
        }
    }

    internal class Server
    {
        private HttpListener listener;
        private List<Dictionary<string, object>> hotCache = new List<Dictionary<string, object>>();
        private List<Dictionary<string, object>> staticCache = new List<Dictionary<string, object>>();
        private readonly object hotLock = new object();

        private static string ModKey(Dictionary<string, object> d)
        {
            string n = Convert.ToString(d["name"]).ToLowerInvariant();
            if (!string.IsNullOrEmpty(n)) return "name:" + n;
            string s = d.ContainsKey("slug") ? Convert.ToString(d["slug"]) : "";
            return "slug:" + s.ToLowerInvariant();
        }
        private Dictionary<string, byte[]> iconCache = new Dictionary<string, byte[]>();
        private Dictionary<string, string> iconType = new Dictionary<string, string>();
        private const int IconLimit = 120;
        private Dictionary<string, string> translateCache = new Dictionary<string, string>();
        private readonly object translateLock = new object();
        private const int TransLimit = 200;
        private readonly ManualResetEvent hotReady = new ManualResetEvent(false);

        public void WaitHotReady(int ms) { hotReady.WaitOne(ms); }
        public string RootUrl { get; private set; }
        public string DownloadDir { get; private set; }
        public int Port { get; private set; }

        public Server()
        {
            DownloadDir = GetDownloadDir();
            SeedStatic();
            StartListener();
            RootUrl = "http://127.0.0.1:" + Port + "/";
            try { File.WriteAllText(Path.Combine(Path.GetTempPath(), "mc_modjiang_runtime.txt"), RootUrl); } catch { }
            Thread t = new Thread(new ThreadStart(delegate()
            {
                while (listener.IsListening)
                {
                    try
                    {
                        HttpListenerContext ctx = listener.GetContext();
                        ThreadPool.QueueUserWorkItem(delegate { Handle(ctx); });
                    }
                    catch { break; }
                }
            }));
            t.IsBackground = true;
            t.Start();

            Thread online = new Thread(new ThreadStart(delegate { RefreshOnline(); }));
            online.IsBackground = true;
            online.Start();
        }

        public void Stop()
        {
            try { if (listener != null && listener.IsListening) listener.Stop(); } catch { }
        }

        private void StartListener()
        {
            Random r = new Random();
            for (int i = 0; i < 10; i++)
            {
                int p = r.Next(20000, 50000);
                try
                {
                    listener = new HttpListener();
                    listener.Prefixes.Add("http://127.0.0.1:" + p + "/");
                    listener.Start();
                    Port = p;
                    return;
                }
                catch
                {
                    listener = null;
                }
            }
            throw new Exception("无法启动本地 HTTP 服务（端口占用）");
        }

        // ---------------- 数据 ----------------

        private void SeedStatic()
        {
            lock (hotLock)
            {
                foreach (object[] r in Data.StaticMods)
                {
                    Dictionary<string, object> d = new Dictionary<string, object>();
                    d["name"] = r[0];
                    d["author"] = r[1];
                    d["desc"] = r[2];
                    d["loaders"] = r[3];
                    d["versions"] = r[4];
                    d["url"] = r[5];
                    d["source"] = r[6];
                    d["downloads"] = -1L;
                    d["slug"] = ExtractModrinthSlug(Convert.ToString(r[5]));
                    d["iconUrl"] = "";
                    d["dateModified"] = "";
                    d["category"] = "";
                    staticCache.Add(d);
                    hotCache.Add(d);
                }
            }
        }

        private void RefreshOnline()
        {
            try
            {
                string url = "https://api.modrinth.com/v2/search?facets=%5B%5B%22project_type:mod%22%5D%5D&index=downloads&limit=24";
                string json = HttpGet(url, 8000);
                JavaScriptSerializer ser = new JavaScriptSerializer();
                Dictionary<string, object> root = (Dictionary<string, object>)ser.DeserializeObject(json);
                object[] hits = JArr(root, "hits");
                List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
                foreach (object o in hits)
                {
                    Dictionary<string, object> h = (Dictionary<string, object>)o;
                    list.Add(MapHit(h));
                }
                if (list.Count > 0)
                {
                    HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    List<Dictionary<string, object>> merged = new List<Dictionary<string, object>>();
                    foreach (Dictionary<string, object> d in list)
                    {
                        if (seen.Add(ModKey(d))) merged.Add(d);
                    }
                    lock (hotLock)
                    {
                        foreach (Dictionary<string, object> d in staticCache)
                        {
                            if (seen.Add(ModKey(d))) merged.Add(d);
                        }
                        hotCache = merged;
                    }
                }
            }
            catch { }
            finally { hotReady.Set(); }
        }

        private Dictionary<string, object> MapHit(Dictionary<string, object> h)
        {
            Dictionary<string, object> d = new Dictionary<string, object>();
            d["name"] = JStr(h, "title");
            d["author"] = JStr(h, "author");
            d["desc"] = Translate(JStr(h, "description"), "zh-CN");
            d["downloads"] = JLong(h, "downloads");
            d["slug"] = JStr(h, "slug");
            d["iconUrl"] = JStr(h, "icon_url");
            d["dateModified"] = RelativeTime(JStr(h, "date_modified"));
            d["url"] = "https://modrinth.com/mod/" + d["slug"];
            d["source"] = "Modrinth";

            List<string> loaders = new List<string>();
            foreach (object c in JArr(h, "categories"))
            {
                string cc = Convert.ToString(c).ToLower();
                if (cc == "forge" || cc == "fabric" || cc == "quilt" || cc == "neoforge")
                {
                    string disp = cc == "neoforge" ? "NeoForge" : char.ToUpper(cc[0]) + cc.Substring(1);
                    loaders.Add(disp);
                }
            }
            d["loaders"] = loaders.Count > 0 ? string.Join(" / ", loaders.ToArray()) : "通用";

            object[] versions = JArr(h, "versions");
            List<string> vlist = new List<string>();
            int vc = Math.Min(3, versions.Length);
            for (int i = 0; i < vc; i++) vlist.Add(Convert.ToString(versions[i]));
            d["versions"] = vlist.Count > 0 ? string.Join(" / ", vlist.ToArray()) : "";
            d["category"] = "";
            return d;
        }

        private void Search(HttpListenerContext ctx)
        {
            string q = ctx.Request.QueryString["query"];
            List<Dictionary<string, object>> results = new List<Dictionary<string, object>>();
            bool online = true;
            string message = "";
            if (!string.IsNullOrWhiteSpace(q))
            {
                try
                {
                    string url = "https://api.modrinth.com/v2/search?query=" + Uri.EscapeDataString(q.Trim())
                        + "&facets=%5B%5B%22project_type:mod%22%5D%5D&index=relevance&limit=20";
                    string json = HttpGet(url, 8000);
                    JavaScriptSerializer ser = new JavaScriptSerializer();
                    Dictionary<string, object> root = (Dictionary<string, object>)ser.DeserializeObject(json);
                    object[] hits = JArr(root, "hits");
                    HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach (object o in hits)
                    {
                        Dictionary<string, object> h = (Dictionary<string, object>)o;
                        Dictionary<string, object> d = MapHit(h);
                        if (seen.Add(ModKey(d))) results.Add(d);
                    }
                }
                catch (Exception ex)
                {
                    online = false;
                    message = ex.Message;
                }
            }
            Dictionary<string, object> resp = new Dictionary<string, object>();
            resp["results"] = results;
            resp["online"] = online;
            resp["message"] = message;
            SendJson(ctx, 200, resp);
        }

        private static string ExtractModrinthSlug(string url)
        {
            if (string.IsNullOrEmpty(url)) return "";
            Match m = Regex.Match(url, "modrinth\\.com/mod/([^/?#]+)", RegexOptions.IgnoreCase);
            return m.Success ? m.Groups[1].Value : "";
        }

        // ---------------- 路由 ----------------

        private void Handle(HttpListenerContext ctx)
        {
            try
            {
                string path = ctx.Request.Url.AbsolutePath;
                string slug = ctx.Request.QueryString["slug"];
                string url = ctx.Request.QueryString["url"];
                string name = ctx.Request.QueryString["name"];
                string text = ctx.Request.QueryString["text"];

                if (path == "/" || path.ToLower() == "/index.html") Page(ctx);
                else if (path == "/api/channels") Channels(ctx);
                else if (path == "/api/hot") Hot(ctx);
                else if (path == "/api/search") Search(ctx);
                else if (path == "/api/versions") Versions(ctx, slug);
                else if (path == "/api/download") Download(ctx, url, name);
                else if (path == "/api/icon") Icon(ctx, url);
                else if (path == "/api/favicon") Favicon(ctx, url);
                else if (path == "/api/translate") TranslateEndpoint(ctx, url);
                else if (path == "/api/qtranslate") QTranslate(ctx);
                else if (path == "/api/ready") Ready(ctx);
                else if (path == "/api/opendir") OpenDir(ctx);
                else if (path == "/api/meta") Meta(ctx);
                else if (path == "/loading.gif") StaticFile(ctx, "loading.gif", "image/gif");
                else if (path == "/app.png") StaticFile(ctx, "app.png", "image/png");
                else SendJson(ctx, 404, new Dictionary<string, object> { { "ok", false }, { "message", "not found" } });
            }
            catch (Exception ex)
            {
                try { SendJson(ctx, 500, new Dictionary<string, object> { { "ok", false }, { "message", ex.Message } }); } catch { }
            }
        }

        private void Page(HttpListenerContext ctx)
        {
            string html = LoadEmbeddedPage();
            SendText(ctx, html, "text/html");
        }

        private void Channels(HttpListenerContext ctx)
        {
            List<object> arr = new List<object>();
            foreach (object[] r in Data.Channels)
            {
                Dictionary<string, object> d = new Dictionary<string, object>();
                d["cat"] = r[0];
                d["name"] = r[1];
                d["url"] = r[2];
                d["desc"] = r[3];
                d["note"] = r[4];
                d["tags"] = r[5];
                d["risk"] = r[6];
                arr.Add(d);
            }
            SendJson(ctx, 200, arr);
        }

        private void Hot(HttpListenerContext ctx)
        {
            List<Dictionary<string, object>> copy;
            lock (hotLock) copy = new List<Dictionary<string, object>>(hotCache);
            SendJson(ctx, 200, copy);
        }

        private void Versions(HttpListenerContext ctx, string slug)
        {
            if (string.IsNullOrEmpty(slug)) { SendJson(ctx, 400, new Dictionary<string, object> { { "ok", false }, { "message", "missing slug" } }); return; }
            string api = "https://api.modrinth.com/v2/project/" + Uri.EscapeDataString(slug) + "/version";
            string json = HttpGet(api, 8000);
            JavaScriptSerializer ser = new JavaScriptSerializer();
            object[] arr = (object[])ser.DeserializeObject(json);
            List<object> list = new List<object>();
            if (arr != null)
            {
                foreach (object o in arr)
                {
                    Dictionary<string, object> v = (Dictionary<string, object>)o;
                    Dictionary<string, object> vd = new Dictionary<string, object>();
                    vd["versionNumber"] = JStr(v, "version_number");
                    vd["mcVersions"] = ArrToList(JArr(v, "game_versions"));
                    vd["loaders"] = TitleCaseList(JArr(v, "loaders"));

                    object[] files = JArr(v, "files");
                    Dictionary<string, object> file = null;
                    foreach (object fo in files)
                    {
                        Dictionary<string, object> f = (Dictionary<string, object>)fo;
                        object pv;
                        if (f.TryGetValue("primary", out pv) && pv != null && Convert.ToBoolean(pv)) { file = f; break; }
                    }
                    if (file == null && files.Length > 0) file = (Dictionary<string, object>)files[0];
                    if (file != null)
                    {
                        vd["fileUrl"] = JStr(file, "url");
                        vd["fileName"] = JStr(file, "filename");
                        vd["size"] = JLong(file, "size");
                    }
                    else
                    {
                        vd["fileUrl"] = "";
                        vd["fileName"] = "";
                    }
                    vd["downloads"] = JLong(v, "downloads");
                    vd["datePublished"] = RelativeTime(JStr(v, "date_published"));
                    list.Add(vd);
                }
            }
            SendJson(ctx, 200, list);
        }

        private void Download(HttpListenerContext ctx, string url, string name)
        {
            if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(name))
            {
                SendJson(ctx, 400, new Dictionary<string, object> { { "ok", false }, { "message", "missing url or name" } });
                return;
            }
            Uri uri;
            if (!Uri.TryCreate(url, UriKind.Absolute, out uri) || !uri.Host.ToLower().EndsWith("modrinth.com"))
            {
                SendJson(ctx, 403, new Dictionary<string, object> { { "ok", false }, { "message", "域名不在允许列表" } });
                return;
            }
            string safe = Path.GetFileName(name);
            if (string.IsNullOrEmpty(safe)) safe = "mod.jar";
            foreach (char c in Path.GetInvalidFileNameChars()) safe = safe.Replace(c, '_');
            string path = Path.Combine(DownloadDir, safe);
            if (File.Exists(path))
            {
                SendJson(ctx, 200, new Dictionary<string, object> { { "ok", true }, { "exists", true }, { "path", path } });
                return;
            }
            try
            {
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                req.Timeout = 30000;
                req.AllowAutoRedirect = true;
                req.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/159.0.0.0 Safari/537.36";
                using (WebResponse resp = req.GetResponse())
                using (Stream rs = resp.GetResponseStream())
                using (FileStream fs = File.Create(path))
                {
                    rs.CopyTo(fs);
                }
                LogDownload("OK " + url + " -> " + path);
                SendJson(ctx, 200, new Dictionary<string, object> { { "ok", true }, { "exists", false }, { "path", path } });
            }
            catch (Exception ex)
            {
                if (File.Exists(path)) { try { File.Delete(path); } catch { } }
                LogDownload("FAIL " + url + " " + ex);
                SendJson(ctx, 500, new Dictionary<string, object> { { "ok", false }, { "message", "下载失败：" + ex.Message } });
            }
        }

        private void OpenDir(HttpListenerContext ctx)
        {
            try { System.Diagnostics.Process.Start(DownloadDir); } catch { }
            SendJson(ctx, 200, new Dictionary<string, object> { { "ok", true }, { "dir", DownloadDir } });
        }

        private void StaticFile(HttpListenerContext ctx, string file, string mime)
        {
            try
            {
                string f = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, file);
                if (!File.Exists(f)) { SendJson(ctx, 404, new Dictionary<string, object> { { "ok", false }, { "message", "file missing" } }); return; }
                byte[] b = File.ReadAllBytes(f);
                ctx.Response.StatusCode = 200;
                ctx.Response.ContentType = mime;
                ctx.Response.ContentLength64 = b.Length;
                ctx.Response.Headers.Add("Cache-Control", "public, max-age=86400");
                ctx.Response.OutputStream.Write(b, 0, b.Length);
                ctx.Response.Close();
            }
            catch (Exception ex)
            {
                SendJson(ctx, 500, new Dictionary<string, object> { { "ok", false }, { "message", ex.Message } });
            }
        }

        private static void LogDownload(string msg)
        {
            // 不落地下载日志。
        }

        private void Icon(HttpListenerContext ctx, string url)
        {
            if (string.IsNullOrEmpty(url)) { ctx.Response.StatusCode = 404; ctx.Response.Close(); return; }
            ServeCachedImage(ctx, url, url);
        }

        private void Favicon(HttpListenerContext ctx, string pageUrl)
        {
            if (string.IsNullOrEmpty(pageUrl)) { NotFound(ctx); return; }
            Uri page;
            if (!Uri.TryCreate(pageUrl, UriKind.Absolute, out page)) { NotFound(ctx); return; }
            string host = page.Host.ToLower();
            string key = "fav:" + host;
            byte[] cached;
            if (iconCache.TryGetValue(key, out cached))
            {
                SendBytes(ctx, cached, iconType[key]);
                return;
            }

            string iconHref = null;
            string appleHref = null;
            try
            {
                string html = HttpGet(pageUrl, 6000);
                if (!string.IsNullOrEmpty(html))
                {
                    foreach (Match m in Regex.Matches(html, "<link\\b[^>]*>", RegexOptions.IgnoreCase))
                    {
                        string tag = m.Value;
                        Match rm = Regex.Match(tag, "rel\\s*=\\s*[\"']([^\"']*)[\"']", RegexOptions.IgnoreCase);
                        if (!rm.Success) continue;
                        string[] rels = rm.Groups[1].Value.ToLower().Split(' ');
                        bool isIcon = false;
                        bool isApple = false;
                        foreach (string r in rels)
                        {
                            if (r == "icon" || r == "shortcut") isIcon = true;
                            if (r == "apple-touch-icon" || r == "apple-touch-icon-precomposed") isApple = true;
                        }
                        if (!isIcon && !isApple) continue;
                        Match hm = Regex.Match(tag, "href\\s*=\\s*[\"']([^\"']+)[\"']", RegexOptions.IgnoreCase);
                        if (!hm.Success) continue;
                        string href = hm.Groups[1].Value;
                        string abs;
                        try { abs = new Uri(page, href).AbsoluteUri; } catch { abs = null; }
                        if (string.IsNullOrEmpty(abs)) continue;
                        if (isApple) appleHref = abs; else if (iconHref == null) iconHref = abs;
                    }
                }
            }
            catch { }

            List<string> candidates = new List<string>();
            if (!string.IsNullOrEmpty(appleHref)) candidates.Add(appleHref);
            if (!string.IsNullOrEmpty(iconHref)) candidates.Add(iconHref);
            candidates.Add(page.Scheme + "://" + host + "/favicon.ico");
            candidates.Add("https://www.google.com/s2/favicons?domain=" + Uri.EscapeDataString(host) + "&sz=128");

            foreach (string cu in candidates)
            {
                string ct;
                byte[] bytes = FetchImage(cu, out ct);
                if (bytes != null)
                {
                    lock (iconCache)
                    {
                        if (iconCache.Count >= IconLimit)
                        {
                            var en = iconCache.Keys.GetEnumerator();
                            en.MoveNext();
                            string oldKey = en.Current;
                            iconCache.Remove(oldKey);
                            iconType.Remove(oldKey);
                        }
                        iconCache[key] = bytes;
                        iconType[key] = ct;
                    }
                    SendBytes(ctx, bytes, ct);
                    return;
                }
            }
            NotFound(ctx);
        }

        private static void NotFound(HttpListenerContext ctx)
        {
            ctx.Response.StatusCode = 404;
            ctx.Response.Close();
        }

        private void ServeCachedImage(HttpListenerContext ctx, string cacheKey, string remoteUrl)
        {
            byte[] cached;
            if (iconCache.TryGetValue(cacheKey, out cached))
            {
                SendBytes(ctx, cached, iconType[cacheKey]);
                return;
            }
            string ct;
            byte[] bytes = FetchImage(remoteUrl, out ct);
            if (bytes == null) { ctx.Response.StatusCode = 404; ctx.Response.Close(); return; }
            lock (iconCache)
            {
                if (iconCache.Count >= IconLimit)
                {
                    var en = iconCache.Keys.GetEnumerator();
                    en.MoveNext();
                    string oldKey = en.Current;
                    iconCache.Remove(oldKey);
                    iconType.Remove(oldKey);
                }
                iconCache[cacheKey] = bytes;
                iconType[cacheKey] = ct;
            }
            SendBytes(ctx, bytes, ct);
        }

        private static byte[] FetchImage(string remoteUrl, out string contentType)
        {
            contentType = null;
            if (string.IsNullOrEmpty(remoteUrl)) return null;
            try
            {
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(remoteUrl);
                req.Timeout = 8000;
                req.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/159.0.0.0 Safari/537.36";
                using (WebResponse resp = req.GetResponse())
                using (Stream rs = resp.GetResponseStream())
                using (MemoryStream ms = new MemoryStream())
                {
                    rs.CopyTo(ms);
                    byte[] bytes = ms.ToArray();
                    if (bytes.Length == 0 || bytes.Length > 2 * 1024 * 1024) return null;
                    contentType = resp.ContentType;
                    return bytes;
                }
            }
            catch { return null; }
        }

        private void Meta(HttpListenerContext ctx)
        {
            int hot;
            lock (hotLock) hot = hotCache.Count;
            Dictionary<string, object> d = new Dictionary<string, object>();
            d["dir"] = DownloadDir;
            d["hot"] = hot;
            d["channels"] = Data.Channels.Length;
            SendJson(ctx, 200, d);
        }

        private void TranslateEndpoint(HttpListenerContext ctx, string text)
        {
            SendJson(ctx, 200, new Dictionary<string, object> { { "text", Translate(text, "zh-CN") } });
        }

        private void QTranslate(HttpListenerContext ctx)
        {
            string text = "";
            try
            {
                using (StreamReader sr = new StreamReader(ctx.Request.InputStream, Encoding.UTF8))
                {
                    string body = sr.ReadToEnd();
                    if (!string.IsNullOrEmpty(body))
                    {
                        JavaScriptSerializer ser = new JavaScriptSerializer();
                        Dictionary<string, object> o = (Dictionary<string, object>)ser.DeserializeObject(body);
                        if (o != null && o.ContainsKey("text")) text = Convert.ToString(o["text"]);
                    }
                }
            }
            catch { text = ""; }
            if (string.IsNullOrWhiteSpace(text))
            {
                SendJson(ctx, 200, new Dictionary<string, object> { { "q", "" }, { "alt", "" }, { "altLang", "" } });
                return;
            }
            bool cjk = Regex.IsMatch(text, "[\\u4e00-\\u9fff]");
            string dst = cjk ? "en" : "zh-CN";
            SendJson(ctx, 200, new Dictionary<string, object> { { "q", text }, { "alt", Translate(text, dst) }, { "altLang", dst } });
        }

        private void Ready(HttpListenerContext ctx)
        {
            SendJson(ctx, 200, new Dictionary<string, object> { { "ready", hotReady.WaitOne(0) } });
        }

        private string Translate(string text, string tl)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";
            text = text.Trim();
            if (text.Length > 1500) text = text.Substring(0, 1500);
            bool cjk = Regex.IsMatch(text, "[\\u4e00-\\u9fff]");
            if (cjk && tl == "zh-CN") return text;
            if (!cjk && tl == "en") return text;
            string ck = tl + " " + text;
            lock (translateLock)
            {
                string cached;
                if (translateCache.TryGetValue(ck, out cached)) return cached;
            }
            string result = text;
            try
            {
                string url = "https://translate.googleapis.com/translate_a/single?client=gtx&sl=auto&tl=" + Uri.EscapeDataString(tl) + "&dt=t&q=" + Uri.EscapeDataString(text);
                string json = HttpGet(url, 6000);
                if (!string.IsNullOrEmpty(json))
                {
                    JavaScriptSerializer ser = new JavaScriptSerializer();
                    object[] root = (object[])ser.DeserializeObject(json);
                    if (root != null && root.Length > 0)
                    {
                        object[] segs = root[0] as object[];
                        StringBuilder sb = new StringBuilder();
                        if (segs != null)
                        {
                            foreach (object s in segs)
                            {
                                object[] seg = s as object[];
                                if (seg != null && seg.Length > 0 && seg[0] != null) sb.Append(Convert.ToString(seg[0]));
                            }
                        }
                        if (sb.Length > 0) result = sb.ToString();
                    }
                }
            }
            catch { result = text; }
            result = Polish(result);
            lock (translateLock)
            {
                if (translateCache.Count >= TransLimit)
                {
                    var en = translateCache.Keys.GetEnumerator();
                    en.MoveNext();
                    translateCache.Remove(en.Current);
                }
                translateCache[ck] = result;
            }
            return result;
        }

        private static string Polish(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            s = Regex.Replace(s, @"[ \t]+", " ");
            s = Regex.Replace(s, @"\bmods?\b", "模组", RegexOptions.IgnoreCase);
            s = Regex.Replace(s, @"\s+([，。！？、；：])", "$1");
            return s.Trim();
        }

        // ---------------- 响应辅助 ----------------

        private void SendText(HttpListenerContext ctx, string text, string contentType)
        {
            byte[] b = Encoding.UTF8.GetBytes(text);
            ctx.Response.ContentType = contentType + "; charset=utf-8";
            ctx.Response.ContentLength64 = b.Length;
            ctx.Response.OutputStream.Write(b, 0, b.Length);
            ctx.Response.Close();
        }

        private void SendJson(HttpListenerContext ctx, int status, object obj)
        {
            JavaScriptSerializer ser = new JavaScriptSerializer();
            byte[] b = Encoding.UTF8.GetBytes(ser.Serialize(obj));
            ctx.Response.StatusCode = status;
            ctx.Response.ContentType = "application/json; charset=utf-8";
            ctx.Response.ContentLength64 = b.Length;
            ctx.Response.OutputStream.Write(b, 0, b.Length);
            ctx.Response.Close();
        }

        private void SendBytes(HttpListenerContext ctx, byte[] bytes, string contentType)
        {
            if (string.IsNullOrEmpty(contentType)) contentType = "application/octet-stream";
            ctx.Response.ContentType = contentType;
            ctx.Response.ContentLength64 = bytes.Length;
            ctx.Response.OutputStream.Write(bytes, 0, bytes.Length);
            ctx.Response.Close();
        }

        private static string LoadEmbeddedPage()
        {
            Assembly asm = Assembly.GetExecutingAssembly();
            foreach (string n in asm.GetManifestResourceNames())
            {
                if (n.ToLower().EndsWith("ui.html"))
                {
                    using (Stream s = asm.GetManifestResourceStream(n))
                    using (StreamReader r = new StreamReader(s, Encoding.UTF8))
                        return r.ReadToEnd();
                }
            }
            return "<h1>ui.html 未嵌入</h1>";
        }

        // ---------------- 静态工具 ----------------

        public static string GetDownloadDir()
        {
            string cfg = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "mods_dir.txt");
            string dir = null;
            try { if (File.Exists(cfg)) dir = File.ReadAllText(cfg).Trim(); } catch { }
            if (string.IsNullOrEmpty(dir))
            {
                dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", "MC mod匠");
            }
            Directory.CreateDirectory(dir);
            return dir;
        }

        private static object[] JArr(Dictionary<string, object> d, string k)
        {
            object v;
            if (d == null || !d.TryGetValue(k, out v) || v == null) return new object[0];
            return v as object[] ?? new object[0];
        }

        private static string JStr(Dictionary<string, object> d, string k)
        {
            object v;
            if (d != null && d.TryGetValue(k, out v) && v != null) return Convert.ToString(v);
            return "";
        }

        private static long JLong(Dictionary<string, object> d, string k)
        {
            object v;
            if (d != null && d.TryGetValue(k, out v) && v != null)
            {
                try { return Convert.ToInt64(v); } catch { }
            }
            return -1;
        }

        private static List<string> ArrToList(object[] arr)
        {
            List<string> l = new List<string>();
            foreach (object o in arr) l.Add(Convert.ToString(o));
            return l;
        }

        private static List<string> TitleCaseList(object[] arr)
        {
            List<string> l = new List<string>();
            foreach (object o in arr)
            {
                string s = Convert.ToString(o);
                if (s.Length > 0) l.Add(char.ToUpper(s[0]) + s.Substring(1));
            }
            return l;
        }

        private static string HttpGet(string url, int timeout)
        {
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            req.Timeout = timeout;
            req.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/159.0.0.0 Safari/537.36";
            using (WebResponse resp = req.GetResponse())
            using (Stream s = resp.GetResponseStream())
            using (StreamReader r = new StreamReader(s))
                return r.ReadToEnd();
        }

        private static string RelativeTime(string iso)
        {
            if (string.IsNullOrEmpty(iso)) return "";
            DateTime dt;
            if (!DateTime.TryParse(iso, out dt)) return "";
            TimeSpan sp = DateTime.UtcNow - dt.ToUniversalTime();
            if (sp.TotalSeconds < 0) return "最近";
            if (sp.TotalDays >= 30) return (int)(sp.TotalDays / 30) + " 个月前";
            if (sp.TotalDays >= 1) return (int)sp.TotalDays + " 天前";
            if (sp.TotalHours >= 1) return (int)sp.TotalHours + " 小时前";
            return "最近";
        }
    }

    internal class MainForm : Form
    {
        private Server server;
        private WebView2 wv;

        public MainForm(Server s)
        {
            server = s;
            Text = "MC mod匠 · Mod整合下载器";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            try { Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            Rectangle work = Screen.PrimaryScreen.WorkingArea;
            int w = Math.Max(920, (int)(work.Width * 0.60));
            int h = Math.Max(580, (int)(work.Height * 0.68));
            w = Math.Min(w, (int)(work.Width * 0.95));
            h = Math.Min(h, (int)(work.Height * 0.95));
            Size = new Size(w, h);
            MinimumSize = new Size(860, 540);

            wv = new WebView2();
            wv.Dock = DockStyle.Fill;
            Controls.Add(wv);
            wv.CoreWebView2InitializationCompleted += delegate(object sender, CoreWebView2InitializationCompletedEventArgs e)
            {
                if (!e.IsSuccess)
                {
                    Log(e.InitializationException);
                    Fallback();
                }
            };

            Load += delegate { InitWebView(); };
            FormClosing += delegate { server.Stop(); };
        }

        private async void InitWebView()
        {
            try
            {
                string ud = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MC mod匠", "WebView2");
                Directory.CreateDirectory(ud);
                CoreWebView2Environment env = await CoreWebView2Environment.CreateAsync(null, ud, new CoreWebView2EnvironmentOptions());
                await wv.EnsureCoreWebView2Async(env);
                wv.CoreWebView2.NewWindowRequested += delegate(object s, CoreWebView2NewWindowRequestedEventArgs ne)
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(ne.Uri) && !ne.Uri.StartsWith(server.RootUrl))
                        {
                            System.Diagnostics.Process.Start(ne.Uri);
                            ne.Handled = true;
                        }
                    }
                    catch { }
                };
                wv.CoreWebView2.Navigate(server.RootUrl);
            }
            catch (Exception ex)
            {
                Log(ex);
                Fallback();
            }
        }

        private void Fallback()
        {
            try { System.Diagnostics.Process.Start(server.RootUrl); } catch { }
        }

        private static void Log(Exception ex)
        {
            // 不落地日志文件。
        }
    }
}
