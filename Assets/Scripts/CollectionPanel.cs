using TMPro;
using UnityEngine;

public class CollectionPanel : MonoBehaviour
{
    public TMP_Text content;
    static readonly string[] Symbols={"H","He","Li","Be","B","C","N","O","F","Ne","Na","Mg","Al","Si","P","S","Cl","Ar"};
    void OnEnable()
    {
        if (!content) return;
        content.text="UNSUR DITEMUKAN\n";
        for(int i=0;i<Symbols.Length;i++)
        {
            bool found=false;
            for(int level=1;level<=4;level++) found |= SaveSystem.Found(level,Symbols[i]);
            content.text += found ? "["+Symbols[i]+" ✓]  " : "["+Symbols[i]+"]  ";
            if(i==1 || i==9) content.text+="\n";
        }
    }
}
