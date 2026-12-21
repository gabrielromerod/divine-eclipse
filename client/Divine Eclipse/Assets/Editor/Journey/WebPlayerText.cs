#if UNITY_WEBGL
using System.IO;
using System;
using System.Security.Cryptography;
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
            // Keep the gateway allowlist unchanged. Append the local, pinned SDK once.
            string bridge=Path.Combine(root,"phantom.js");
            File.WriteAllText(bridge,File.ReadAllText("Assets/WebGLTemplates/Eclipse/phantom.js")+"\n"+
                File.ReadAllText("Assets/Editor/Journey/MetaMaskClient.txt"));
            var assets=Directory.CreateDirectory(Path.Combine(root,"TemplateData"));
            // Copy the pinned browser serializer from the same lockfile as the server.
            string sdk=Environment.GetEnvironmentVariable("DE_SOLANA_WEB3")??
                Path.GetFullPath("../../server/tools/chain/node_modules/@solana/web3.js");
            string js=Path.Combine(sdk,"lib","index.iife.min.js");
            if(!File.Exists(js))throw new BuildFailedException("Install the locked server/tools/chain dependencies first");
            using(var hash=SHA256.Create())
            {
                var digest=BitConverter.ToString(hash.ComputeHash(File.ReadAllBytes(js))).Replace("-","").ToLowerInvariant();
                if(digest!="ecfdbe556175b8e7598c7b4189c5abd5b37858671bbb115799fa2b7c0b3715f4")
                    throw new BuildFailedException("Unexpected web3.js browser build");
            }
            File.Copy(js,Path.Combine(assets.FullName,"solana-web3.js"),true);
            File.Copy(Path.Combine(sdk,"LICENSE"),Path.Combine(assets.FullName,"solana-web3-LICENSE.txt"),true);
            foreach(string file in new[]{"Cinzel.ttf","cinzel-OFL.txt"})
                File.Copy("Assets/Journey/Fonts/"+file,Path.Combine(assets.FullName,file),true);
        }
    }
}
#endif
