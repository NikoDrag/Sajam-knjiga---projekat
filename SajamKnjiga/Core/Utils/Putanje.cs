using System;
using System.IO;

namespace Core.Utils
{
    public static class Putanje
    {
        public static readonly string Podaci = NadjiFolderPodaci();

        private static string NadjiFolderPodaci()
        {
            DirectoryInfo? folder = new DirectoryInfo(AppContext.BaseDirectory);
            while (folder != null)
            {
                if (File.Exists(Path.Combine(folder.FullName, "SajamKnjiga.sln")))
                {
                    return Path.Combine(folder.FullName, "Podaci");
                }
                folder = folder.Parent;
            }
            return "Podaci";
        }
    }
}
