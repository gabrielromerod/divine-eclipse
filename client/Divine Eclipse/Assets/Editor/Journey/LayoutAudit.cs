using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Tools
{
    public sealed partial class JourneyRecorder
    {
        // This is a diagnostic, not a substitute for visual review. Scroll views
        // are allowed to clip along their scroll axis. Hidden elements, grid
        // thumbnails and deliberate ellipses are not measured as full lines.
        int measured;
        void Layout(VisualElement root,string name)
        {
            var file=Folder+"/layout.tsv";
            if(measured++==0)File.WriteAllText(file,"name\tissue\tcontrol\twidth\theight\ttext\n");
            var area=root.worldBound;
            var rows=new List<string>();
            void Report(TextElement t,string issue)
            {
                string sample=t.text.Replace('\n',' ').Replace('\t',' ');
                var size=t.worldBound;
                rows.Add($"{name}\t{issue}\t{t.name}\t{size.width:F1}\t{size.height:F1}\t{sample.Substring(0,Math.Min(80,sample.Length))}");
            }
            foreach(var t in root.Query<TextElement>().ToList())
            {
                if(string.IsNullOrWhiteSpace(t.text)||t.worldBound.size.sqrMagnitude<1||!t.visible)continue;
                var bounds=t.worldBound;
                bool skip=false;
                for(var a=t.parent;a!=null;a=a.parent)
                {
                    if(a.resolvedStyle.opacity<.05f||a.resolvedStyle.display==DisplayStyle.None){skip=true;break;}
                }
                if(skip||t.resolvedStyle.opacity<.05f)continue;
                if(bounds.xMin<area.xMin-3||bounds.xMax>area.xMax+3)Report(t,"horizontal");
                var scroll=t.GetFirstAncestorOfType<ScrollView>();
                if(scroll==null&&(bounds.yMin<area.yMin-3||bounds.yMax>area.yMax+3))Report(t,"vertical");
                var css=t.resolvedStyle;
                if(t.contentRect.width<1||t.contentRect.height<1||css.textOverflow==TextOverflow.Ellipsis)continue;
                bool wrap=css.whiteSpace==WhiteSpace.Normal;
                var size=t.MeasureTextSize(t.text,wrap?t.contentRect.width:0,wrap?VisualElement.MeasureMode.AtMost:
                    VisualElement.MeasureMode.Undefined,0,VisualElement.MeasureMode.Undefined);
                if(size.x>t.contentRect.width+3)Report(t,"text width +"+Mathf.CeilToInt(size.x-t.contentRect.width));
                if(size.y>t.contentRect.height+3)Report(t,"text height +"+Mathf.CeilToInt(size.y-t.contentRect.height));
            }
            File.AppendAllLines(file,rows);
        }
    }
}
