#if UNITY_ANDROID
using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using UnityEditor.Android;

namespace DivineEclipse.Tools
{
    public sealed class AndroidNetwork : IPostGenerateGradleAndroidProject
    {
        public int callbackOrder=>100;
        public void OnPostGenerateGradleAndroidProject(string path)
        {
            XNamespace android="http://schemas.android.com/apk/res/android";
            string source=Path.Combine(path,"src","main"), manifest=Path.Combine(source,"AndroidManifest.xml");
            var doc=XDocument.Load(manifest);
            var app=doc.Root?.Element("application")??throw new InvalidDataException("Missing Android application");
            app.SetAttributeValue(android+"networkSecurityConfig","@xml/divine_network_security");
            app.SetAttributeValue(android+"usesCleartextTraffic","false");
            app.SetAttributeValue(android+"allowBackup","false");
            var queries=doc.Root.Element("queries");
            if(queries==null){queries=new XElement("queries");doc.Root.Add(queries);}
            if(!queries.Elements("package").Any(p=>(string)p.Attribute(android+"name")=="app.phantom"))
                queries.Add(new XElement("package",new XAttribute(android+"name","app.phantom")));
            doc.Save(manifest);

            string res=Path.Combine(source,"res","xml");
            Directory.CreateDirectory(res);
            File.WriteAllText(Path.Combine(res,"divine_network_security.xml"),
@"<?xml version=""1.0"" encoding=""utf-8""?>
<network-security-config>
    <base-config cleartextTrafficPermitted=""false""/>
    <domain-config cleartextTrafficPermitted=""true"">
        <domain includeSubdomains=""false"">127.0.0.1</domain>
        <domain includeSubdomains=""false"">localhost</domain>
    </domain-config>
</network-security-config>");
        }
    }
}
#endif
