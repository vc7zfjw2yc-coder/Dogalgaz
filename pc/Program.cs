using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace DogalgazTakip
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    class MainForm : Form
    {
        const string Host = "dogalgaz.app";
        readonly WebView2 web = new WebView2 { Dock = DockStyle.Fill };
        readonly string dataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DogalgazTakip");

        public MainForm()
        {
            Text = "Doğalgaz Takip";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(480, 860);
            MinimumSize = new Size(360, 500);
            BackColor = Color.FromArgb(11, 18, 32);
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            web.DefaultBackgroundColor = Color.FromArgb(11, 18, 32);
            Controls.Add(web);
            Load += async (s, e) => await Start();
        }

        async Task Start()
        {
            try
            {
                Directory.CreateDirectory(dataDir);
                var env = await CoreWebView2Environment.CreateAsync(null, dataDir);
                await web.EnsureCoreWebView2Async(env);
                var core = web.CoreWebView2;
                var appDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app");
                core.SetVirtualHostNameToFolderMapping(Host, appDir, CoreWebView2HostResourceAccessKind.Allow);
                core.Settings.IsStatusBarEnabled = false;
                core.Settings.AreDefaultContextMenusEnabled = true;
                // PC'de "Ana ekran" düğmesine gerek yok
                await core.AddScriptToExecuteOnDocumentCreatedAsync(
                    "addEventListener('DOMContentLoaded',function(){var b=document.getElementById('ahb');if(b)b.style.display='none'});");
                core.PermissionRequested += (s, e) =>
                {
                    if (e.PermissionKind == CoreWebView2PermissionKind.Camera ||
                        e.PermissionKind == CoreWebView2PermissionKind.ClipboardRead)
                        e.State = CoreWebView2PermissionState.Allow;
                };
                core.NewWindowRequested += (s, e) => { e.Handled = true; OpenOutside(e.Uri); };
                core.NavigationStarting += (s, e) =>
                {
                    var u = new Uri(e.Uri);
                    if (u.Host != Host && (u.Scheme == "http" || u.Scheme == "https"))
                    { e.Cancel = true; OpenOutside(e.Uri); }
                };
                core.Navigate("https://" + Host + "/index.html");
            }
            catch (Exception ex)
            {
                var r = MessageBox.Show(
                    "Uygulama açılamadı. Bilgisayarda \"Microsoft Edge WebView2\" bileşeni eksik olabilir.\n\n" +
                    "İndirme sayfasını açmak ister misiniz? (Evergreen Bootstrapper'ı kurup uygulamayı yeniden açın.)\n\n" +
                    "Hata: " + ex.Message,
                    "Doğalgaz Takip", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (r == DialogResult.Yes)
                    OpenOutside("https://developer.microsoft.com/microsoft-edge/webview2/");
                Close();
            }
        }

        static void OpenOutside(string url)
        {
            try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); } catch { }
        }
    }
}
