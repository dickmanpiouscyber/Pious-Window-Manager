using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
public partial class ModelLab : Node3D
{
    private Node3D model;
    private Camera3D camera;
    private Label status;
    private AnimationPlayer player;
    private ItemList list;
    private readonly List<ActionEntry> actions=new();
    private bool probe; private bool suit; private readonly List<MeshInstance3D> smileMeshes=new();
    private int frames; 
    private float orbit=.4f;
    private float zoom=2.7f;
    private bool turn=true;
    private string filter="";
    private readonly Dictionary<string,(Color Shell,Color Accent,Color Energy)> palettes=new()
    {
        ["Pink Heart"]=(new Color("#edd8ee"),new Color("#1d8fda"),new Color("#ff46b1")),
        ["White"]=(new Color("#ecf4ff"),new Color("#2461a5"),new Color("#ff329c")),
        ["Black"]=(new Color("#182131"),new Color("#384b71"),new Color("#78d9ff")),
        ["Red"]=(new Color("#f64959"),new Color("#6d2330"),new Color("#ffcf5c")),
        ["Yellow"]=(new Color("#ffd95a"),new Color("#bb8a1d"),new Color("#70eaff")),
        ["Green"]=(new Color("#5ce0a0"),new Color("#156950"),new Color("#a0ff85")),
        ["Blue"]=(new Color("#64aaff"),new Color("#224872"),new Color("#65eaff")),
        ["Purple"]=(new Color("#a18aff"),new Color("#5c319d"),new Color("#ff80d9"))
    };
    private readonly Dictionary<string,List<StandardMaterial3D>> colorMaterials=new();
    private string selectedPalette="White";
    private Label selectedColorLabel;
    private void CacheMaterials(Node node)
    {
        if(node is MeshInstance3D mi&&mi.Mesh!=null)
        {
            if(mi.Name.ToString().Replace(" ","").Replace("_","").ToLowerInvariant().Contains("robotledsmile")){smileMeshes.Add(mi);mi.Visible=false;}
            for(int i=0;i<mi.Mesh.GetSurfaceCount();i++)
            {
                if(mi.GetActiveMaterial(i) is not StandardMaterial3D m)continue;
                string name=m.ResourceName??"";
                string kind=name.Contains("Pearlescent",StringComparison.OrdinalIgnoreCase)||name.Contains("ceramic",StringComparison.OrdinalIgnoreCase)?"shell":
                    name.Contains("Anodized",StringComparison.OrdinalIgnoreCase)?"accent":
                    name.Contains("Heart neon",StringComparison.OrdinalIgnoreCase)?"energy":"";
                if(kind=="")continue;
                var copy=(StandardMaterial3D)m.Duplicate();mi.SetSurfaceOverrideMaterial(i,copy);
                if(!colorMaterials.TryGetValue(kind,out var arr)){arr=new List<StandardMaterial3D>();colorMaterials[kind]=arr;}
                arr.Add(copy);
            }
        }
        foreach(Node child in node.GetChildren())CacheMaterials(child);
    }
    private void SetPalette(string name,bool save)
    {
        if(!palettes.TryGetValue(name,out var p))return;
        selectedPalette=name;
        if(colorMaterials.TryGetValue("shell",out var shell))foreach(var m in shell)m.AlbedoColor=p.Shell;
        if(colorMaterials.TryGetValue("accent",out var accent))foreach(var m in accent)m.AlbedoColor=p.Accent;
        if(colorMaterials.TryGetValue("energy",out var energy))foreach(var m in energy){var e=suit?new Color("#ff2998"):p.Energy;m.AlbedoColor=e;m.EmissionEnabled=true;m.Emission=e;m.EmissionEnergyMultiplier=suit?5.0f:3.5f;}
        if(selectedColorLabel!=null)selectedColorLabel.Text="Robot appearance: "+name;
        if(save){var cfg=new ConfigFile();cfg.SetValue("appearance","palette",name);cfg.Save("user://minibot-appearance-white-reference.cfg");}
        GD.Print("PALETTE ",name," shell=",colorMaterials.GetValueOrDefault("shell")?.Count??0," accent=",colorMaterials.GetValueOrDefault("accent")?.Count??0," energy=",colorMaterials.GetValueOrDefault("energy")?.Count??0);
    }
    private void BuildPaletteUi(CanvasLayer layer)
    {
        var panel=new PanelContainer{Position=new Vector2(845,18),Size=new Vector2(258,360)};layer.AddChild(panel);
        var vb=new VBoxContainer();panel.AddChild(vb);selectedColorLabel=new Label{Text="Robot appearance: "+selectedPalette,AutowrapMode=TextServer.AutowrapMode.WordSmart};vb.AddChild(selectedColorLabel);
        foreach(var pair in palettes)
        {
            string key=pair.Key;var b=new Button{Text=key,CustomMinimumSize=new Vector2(230,35)};
            var style=new StyleBoxFlat { BgColor=pair.Value.Shell,BorderColor=pair.Value.Energy,BorderWidthLeft=2,BorderWidthRight=2,BorderWidthTop=2,BorderWidthBottom=2,CornerRadiusTopLeft=8,CornerRadiusTopRight=8,CornerRadiusBottomLeft=8,CornerRadiusBottomRight=8 };
            b.AddThemeStyleboxOverride("normal",style);var hover=(StyleBoxFlat)style.Duplicate();hover.BgColor=pair.Value.Shell.Lightened(.13f);b.AddThemeStyleboxOverride("hover",hover);
            b.AddThemeColorOverride("font_color",(pair.Value.Shell.R*.2126f+pair.Value.Shell.G*.7152f+pair.Value.Shell.B*.0722f)<.32f?Colors.White:new Color("#17213b"));
            b.Pressed+=()=>SetPalette(key,true);vb.AddChild(b);
        }
    }

    private class ActionEntry { public int id{get;set;} public string name{get;set;}="";public string category{get;set;}="";public string status{get;set;}="";public string clip{get;set;}=""; }
    public override void _Ready()
    {
        probe=OS.GetCmdlineUserArgs().Contains("--model-probe");
        var win=GetWindow();win.Title="Pious Mini-Bot | 3D Animation Lab";win.Transparent=probe;win.Borderless=probe;win.AlwaysOnTop=false;win.Size=probe?new Vector2I(640,640):new Vector2I(1120,740);
        GetViewport().TransparentBg=probe;
        AddChild(new DirectionalLight3D{LightColor=new Color(1f,.96f,.91f),LightEnergy=1.7f,RotationDegrees=new Vector3(-45,-30,0)});
        AddChild(new DirectionalLight3D{LightColor=new Color(.43f,.72f,1),LightEnergy=.9f,RotationDegrees=new Vector3(25,120,0)});
        var env=new Godot.Environment{AmbientLightSource=Godot.Environment.AmbientSource.Color,AmbientLightColor=new Color(.50f,.61f,.78f),AmbientLightEnergy=.62f,BackgroundMode=Godot.Environment.BGMode.Color,BackgroundColor=new Color(.025f,.04f,.08f)};
        AddChild(new WorldEnvironment{Environment=env});
        string file=ResourceLoader.Exists("res://Assets/Models/MiniBot-animated.glb")?"res://Assets/Models/MiniBot-animated.glb":"res://Assets/Models/MiniBot.glb";
        suit=true; file="res://Assets/Models/AnimatedSuit-motion.glb"; var scene=GD.Load<PackedScene>(file);if(scene==null){GD.PushError("Model import missing");GetTree().Quit(2);return;}
        model=(Node3D)scene.Instantiate();AddChild(model);CacheMaterials(model);var cfg=new ConfigFile();if(cfg.Load("user://minibot-appearance-white-reference.cfg")==Error.Ok)selectedPalette=cfg.GetValue("appearance","palette","White").AsString();if(!palettes.ContainsKey(selectedPalette))selectedPalette="White";SetPalette(selectedPalette,false);
        var skeleton=Find<Skeleton3D>(model);player=Find<AnimationPlayer>(model);
        GD.Print("MODEL_IMPORTED bones=",skeleton?.GetBoneCount()??0," clips=",player?.GetAnimationList().Length??0);
        if(probe&&suit&&player!=null&&skeleton!=null)
        {
            int varied=0;
            foreach(var clip in player.GetAnimationList())
            {
                player.Play(clip);player.Advance(0);
                var baseline=new Quaternion[skeleton.GetBoneCount()];
                for(int k=0;k<baseline.Length;k++)baseline[k]=skeleton.GetBonePoseRotation(k);
                var len=player.GetAnimation(clip).Length;player.Seek(len*.37,true);player.Advance(0);
                int changed=0;for(int k=0;k<baseline.Length;k++)if(Mathf.Abs(baseline[k].Dot(skeleton.GetBonePoseRotation(k)))<.99995f)changed++;
                if(changed>0)varied++;
                GD.Print("DRAFT_MOTION_TEST ",clip," changed_rotations=",changed," duration=",len);
            }
            GD.Print("DRAFT_MOTION_VARIATION ",varied,"/",player.GetAnimationList().Length);
            if(player.HasAnimation("A001_NormalWalking"))player.Play("A001_NormalWalking");
        }
        camera=new Camera3D{Projection=Camera3D.ProjectionType.Orthogonal,Size=zoom,Position=new Vector3(2,1.55f,7)};AddChild(camera);camera.LookAt(new Vector3(0,1.05f,0));camera.MakeCurrent();
        if(!probe)BuildUi();else{foreach(var key in palettes.Keys)SetPalette(key,false);SetPalette("White",false);}
        if(probe&&(skeleton==null||skeleton.GetBoneCount()<60)){GetTree().Quit(3);}
    }
    private static T Find<T>(Node n) where T:Node {if(n is T t)return t;foreach(Node c in n.GetChildren()){var v=Find<T>(c);if(v!=null)return v;}return null;}
    private void BuildUi()
    {
        var layer=new CanvasLayer();AddChild(layer);
        var panel=new PanelContainer{Position=new Vector2(15,15),Size=new Vector2(365,680)};layer.AddChild(panel);
        var vb=new VBoxContainer();panel.AddChild(vb);vb.AddChild(new Label{Text="PIOUS MINI-BOT  /  ANIMATION LAB"});
        vb.AddChild(new Label{Text="Exact 100-action catalog • actual clip status"});
        var search=new LineEdit{PlaceholderText="Search ID, name or category"};vb.AddChild(search);
        list=new ItemList{CustomMinimumSize=new Vector2(345,425),SizeFlagsVertical=Control.SizeFlags.ExpandFill};vb.AddChild(list);
        var row=new HBoxContainer();vb.AddChild(row);var play=new Button{Text="Play"};var stop=new Button{Text="Stop"};var replay=new Button{Text="Replay"};row.AddChild(play);row.AddChild(stop);row.AddChild(replay);
        var cameraControls=new HBoxContainer();vb.AddChild(cameraControls);var rotate=new Button{Text="Rotate ON"};var near=new Button{Text="Zoom +"};var far=new Button{Text="Zoom −"};cameraControls.AddChild(rotate);cameraControls.AddChild(near);cameraControls.AddChild(far);
        status=new Label{Text="Select an action. Entries without validated clips are not playable.",AutowrapMode=TextServer.AutowrapMode.WordSmart};vb.AddChild(status);
        try{var a=JsonSerializer.Deserialize<List<ActionEntry>>(FileAccess.GetFileAsString(suit?"res://Data/AnimatedSuitActions.json":"res://Data/Actions.json"));if(a!=null)actions.AddRange(a);}catch(Exception e){status.Text=e.Message;}
        void Fill(){list.Clear();foreach(var a in actions.Where(a=>$"{a.id:000} {a.name} {a.category}".Contains(filter,StringComparison.OrdinalIgnoreCase))){int i=list.AddItem($"{a.id:000}  {a.name}  [{(ClipExists(a)?(suit?"Draft clip":"Clip available"):"Pending")}]");list.SetItemMetadata(i,a.id);}}
        Fill();search.TextChanged+=x=>{filter=x;Fill();};
        Action playback=()=>{var selected=list.GetSelectedItems();if(selected.Length==0)return;int id=(int)list.GetItemMetadata(selected[0]);var a=actions.Find(z=>z.id==id);if(a==null||!ClipExists(a)){status.Text="No imported animation clip yet: "+a?.name;return;}player.Play(a.clip);foreach(var mouth in smileMeshes)mouth.Visible=new[]{16,17,21,23,24,39,40,58,99}.Contains(a.id);status.Text=(suit?"Playing draft: ":"Playing ")+a.name;};
        play.Pressed+=playback;replay.Pressed+=()=>{player?.Stop();playback();};stop.Pressed+=()=>{player?.Stop();foreach(var mouth in smileMeshes)mouth.Visible=false;status.Text="Stopped.";};rotate.Pressed+=()=>{turn=!turn;rotate.Text=turn?"Rotate ON":"Rotate OFF";};near.Pressed+=()=>{zoom=Mathf.Max(1.4f,zoom-.2f);camera.Size=zoom;};far.Pressed+=()=>{zoom=Mathf.Min(5,zoom+.2f);camera.Size=zoom;};
        camera.HOffset=.12f;BuildPaletteUi(layer);
    }
    private bool ClipExists(ActionEntry a)=>player!=null&&!string.IsNullOrWhiteSpace(a.clip)&&player.HasAnimation(a.clip);
    public override void _Process(double delta)
    {
        if(model==null)return;
        frames++;if(turn){orbit+=(float)delta*.21f;camera.Position=new Vector3(Mathf.Sin(orbit)*7,1.55f,Mathf.Cos(orbit)*7);camera.LookAt(new Vector3(0,1.05f,0));}
        if(probe&&frames==75){var img=GetViewport().GetTexture().GetImage();if(img!=null&&!img.IsEmpty()){img.SavePng(ProjectSettings.GlobalizePath("res://model-probe.png"));GD.Print("MODEL_FRAME_SAVED "+img.GetSize());}GetTree().Quit();}
    }
}




