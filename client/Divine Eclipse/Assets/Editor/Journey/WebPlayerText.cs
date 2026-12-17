#if UNITY_WEBGL
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace DivineEclipse.Tools
{
    // The host draws only the loader, activation button and retry control.
    // The same English table also supplies the text before WebAssembly runs.
    sealed class WebPlayerText : IPostprocessBuildWithReport
    {
        public int callbackOrder => 100;
        public void OnPostprocessBuild(BuildReport report)
        {
            if(report.summary.platform!=BuildTarget.WebGL || PlayerSettings.WebGL.template!="PROJECT:Eclipse")
                return;
            string root=report.summary.outputPath;
            string page=Path.Combine(root,"index.html");
            var words=File.ReadLines("Assets/Resources/Journey/English.txt")
                .Where(line=>line.Contains('\t')).Select(line=>line.Split('\t'))
                .ToDictionary(row=>row[0],row=>row[1]);
            var html=Regex.Replace(File.ReadAllText(page),"@@([A-Za-z0-9_.-]+)@@",
                match=>WebUtility.HtmlEncode(words[match.Groups[1].Value]));
            if(html.Contains("@@"))throw new BuildFailedException("Unresolved Web player text");
            File.WriteAllText(page,html);
            var assets=Directory.CreateDirectory(Path.Combine(root,"TemplateData"));
            foreach(string file in new[]{"Cinzel.ttf","cinzel-OFL.txt"})
                File.Copy("Assets/Journey/Fonts/"+file,Path.Combine(assets.FullName,file),true);
        }
    }
}
#endif
