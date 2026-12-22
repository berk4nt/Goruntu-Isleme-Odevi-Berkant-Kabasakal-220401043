using System;
using System.Windows.Forms;

namespace GoruntuIsleme
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            var form = new AnaForm();
            // İsteğe bağlı: "--odev w1-o4" ile program doğrudan o ödevle açılır.
            int i = Array.IndexOf(args, "--odev");
            if (i >= 0 && i + 1 < args.Length) form.Shown += (s, e) => form.OdevAc(args[i + 1]);
            // "--sekme 0|1|2": Görev, Ayarlar ya da Açıklama sekmesiyle açılır.
            int k = Array.IndexOf(args, "--sekme");
            if (k >= 0 && k + 1 < args.Length) form.Shown += (s, e) => form.SekmeSec(int.Parse(args[k + 1]));
            // "--tikla g:x,y;c:x,y": test için resim koordinatlarında tıklama dizisi (bkz. AnaForm.TestTikla).
            int t = Array.IndexOf(args, "--tikla");
            if (t >= 0 && t + 1 < args.Length) form.Shown += (s, e) => form.TestTikla(args[t + 1]);
            Application.Run(form);
        }
    }
}
