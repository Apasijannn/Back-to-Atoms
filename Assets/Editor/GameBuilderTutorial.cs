using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static partial class GameBuilder
{
    public const string TutorialScene="Assets/Scenes/Tutorial.unity";
    static readonly Color TutorialDim=new Color(.035f,.068f,.063f,.90f);
    static readonly Color TutorialCream=Hex("#FFF8EA");
    static readonly Vector2 TutorialCenter=new Vector2(.5f,.5f);
    static readonly Vector2 TutorialTopLeft=new Vector2(0f,1f);

    static void BuildTutorialUi(Transform canvas,GameSession session,ToolController controller,Hud hud,CardPopup card,CollectionPanel collection,Camera camera,Interactions interactions)
    {
        var director=session.gameObject.AddComponent<TutorialDirector>();
        director.session=session;
        director.tools=controller;
        director.interactions=interactions;
        director.hud=hud;
        director.cards=card;
        director.collection=collection;
        director.gameCamera=camera;
        director.spotlight=BuildSpotlight(canvas);

        director.intro=TutorialScrim(canvas,"Pengenalan");
        var intro=director.intro.transform;
        var introNext=intro.gameObject.AddComponent<Button>();
        introNext.targetGraphic=intro.GetComponent<Image>();
        Style(introNext);
        introNext.transition=Selectable.Transition.None;
        director.introNext=introNext;
        var logo=Rect(intro,"Atom",TutorialCenter,new Vector2(0f,150f),new Vector2(84f,84f),TutorialCenter).gameObject.AddComponent<Image>();
        logo.sprite=LoadSprite("logo_atom");
        logo.color=Mint;
        logo.preserveAspect=true;
        logo.raycastTarget=false;
        director.introBody=TutorialNarration(intro,"Narasi pembuka",new Vector2(0f,86f),new Vector2(760f,172f));
        director.introPage=Text(intro,"Halaman","1 / 3",19f,Mint,TextAlignmentOptions.Center,FontStyles.Bold,
            TutorialCenter,new Vector2(0f,-94f),new Vector2(210f,26f),TutorialCenter);
        director.introNextLabel=Text(intro,"Lanjut","",20f,Butter,TextAlignmentOptions.Center,FontStyles.Bold,
            TutorialCenter,new Vector2(0f,-128f),new Vector2(540f,30f),TutorialCenter);

        director.finish=TutorialScrim(canvas,"Tutorial selesai");
        var finish=director.finish.transform;
        director.finishBody=TutorialNarration(finish,"Narasi penutup",new Vector2(0f,106f),new Vector2(790f,204f));
        var (menu,menuLabel)=Button(finish,"Menu","Ke menu utama",TutorialCenter,new Vector2(-135f,-136f),new Vector2(226f,56f),false);
        var (play,playLabel)=Button(finish,"Mulai","Mulai Kiriman 1",TutorialCenter,new Vector2(135f,-136f),new Vector2(244f,56f),true);
        menuLabel.fontSize=playLabel.fontSize=23f;
        director.finishMenu=menu;
        director.finishPlay=play;

        var (skip,skipLabel)=Button(canvas,"Lewati tutorial","Lewati tutorial",new Vector2(1f,0f),new Vector2(-134f,25f),new Vector2(216f,54f),false);
        skipLabel.fontSize=21f;
        director.skip=skip;
        director.spotlight.skip=(RectTransform)skip.transform;

        collection.overlay.transform.SetAsLastSibling();
        card.overlay.transform.SetAsLastSibling();
        director.spotlight.transform.SetAsLastSibling();
        intro.SetAsLastSibling();
        skip.transform.SetAsLastSibling();
        finish.SetAsLastSibling();
        canvas.GetComponent<CanvasScaler>().screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
    }

    static CanvasGroup TutorialScrim(Transform parent,string name)
    {
        var rect=Stretch(parent,name);
        rect.gameObject.AddComponent<Image>().color=TutorialDim;
        var group=rect.gameObject.AddComponent<CanvasGroup>();
        rect.gameObject.SetActive(false);
        return group;
    }

    static TMP_Text TutorialNarration(Transform parent,string name,Vector2 position,Vector2 size)
    {
        var text=Text(parent,name,"",32f,TutorialCream,TextAlignmentOptions.Top,FontStyles.Normal,
            TutorialCenter,position,size,new Vector2(.5f,1f));
        text.lineSpacing=8f;
        return text;
    }

    static SpotlightOverlay BuildSpotlight(Transform canvas)
    {
        var root=Stretch(canvas,"Spotlight");
        var spot=root.gameObject.AddComponent<SpotlightOverlay>();
        spot.mask=Stretch(root,"Sorotan").gameObject.AddComponent<SpotlightMask>();
        spot.mask.color=TutorialDim;
        spot.mask.focusShader=AssetDatabase.LoadAssetAtPath<Shader>("Assets/Art/Shaders/TutorialSpotlight.shader");

        var caption=Rect(root,"Teks panduan",Vector2.zero,Vector2.zero,new Vector2(536f,210f),Vector2.zero);
        spot.caption=caption;
        spot.stepLabel=Text(caption,"Bagian","TUR LAYAR",17f,Mint,TextAlignmentOptions.Left,FontStyles.Bold,
            TutorialTopLeft,new Vector2(26f,-10f),new Vector2(484f,24f),TutorialTopLeft);
        spot.stepLabel.characterSpacing=1.5f;
        spot.body=Text(caption,"Narasi","",27f,TutorialCream,TextAlignmentOptions.TopLeft,FontStyles.Normal,
            TutorialTopLeft,new Vector2(26f,-32f),new Vector2(484f,134f),TutorialTopLeft);
        spot.body.lineSpacing=6f;
        spot.clickHint=Text(caption,"Lanjut","Klik / Spasi / Enter",17f,Butter,TextAlignmentOptions.Left,FontStyles.Bold,
            TutorialTopLeft,new Vector2(26f,-169f),new Vector2(484f,26f),TutorialTopLeft);
        root.gameObject.SetActive(false);
        return spot;
    }
}
