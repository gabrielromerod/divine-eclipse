"""Web subsets and stable type masters for the title, English captions and deck."""
from pathlib import Path
from fontTools.ttLib import TTFont
from fontTools import subset
from fontTools.varLib.instancer import instantiateVariableFont
P=Path(__file__).resolve().parents[1]
F=P/'tools/type'
if __name__=='__main__':
    out=P/'.work/type';out.mkdir(exist_ok=True,parents=True)
    for family in ['cinzel','sourcesans3']:
        font=TTFont(F/(family+'.ttf'))
        for wt in (400,500,600,700):
            instance=instantiateVariableFont(font,{'wght':wt},inplace=False,updateFontNames=(wt in (400,700) or family=='sourcesans3'))
            instance.save(out/(family+str(wt)+'.ttf'))
        opt=subset.Options();opt.layout_features=['*'];opt.flavor='woff2'
        opt.name_IDs=[0,1,2,3,4,5,6,13,14,16,17,25]
        ranges=[(32,384),(0x2000,0x2070),(0x20ac,0x20b0),(0x2190,0x21ac),(0x2212,0x2213),(0x2318,0x2319)]
        sub=subset.Subsetter(opt);sub.populate(unicodes=[n for a,b in ranges for n in range(a,b)])
        sub.subset(font);font.flavor='woff2'
        if family=='sourcesans3':
            # This reduced character set has its own family name. Preserve the
            # upstream copyright, licence records and the full original TTF.
            for record in font['name'].names:
                if record.nameID in (1,3,4,6,16,18,20,21,25):
                    name=record.toUnicode().replace('Source Sans 3','Pact Text').replace('SourceSans3','PactText')
                    record.string=name.encode(record.getEncoding())
        font.save(P/'site/fonts'/(family+'.woff2'))
