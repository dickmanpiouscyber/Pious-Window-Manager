import bpy, math, json
from pathlib import Path
from mathutils import Vector
P=Path(r"C:\Pious window manager")
R=P/"Robot3D"
rig=bpy.data.objects["PiousMiniBot_Rig"]
sc=bpy.context.scene;sc.render.fps=24
rig.animation_data_create()
for a in bpy.data.actions:
    if a.users==0:bpy.data.actions.remove(a)
def pose(**vals):return vals
def merge(*items):
    d={}
    for i in items:d.update(i)
    return d
A={}
def clip(id,name,poses):
    action=bpy.data.actions.new(f"A{id:03d}_{name}");action.use_fake_user=True
    rig.animation_data.action=action
    names=set().union(*(p.keys() for _,p in poses))
    for frame,p in poses:
        for n in names:
            b=rig.pose.bones.get(n)
            if b is None:continue
            b.rotation_mode="XYZ";b.rotation_euler=(0,0,0);b.location=(0,0,0);b.scale=(1,1,1)
            d=p.get(n,(0,0,0))
            if isinstance(d,dict):
                b.rotation_euler=tuple(math.radians(v) for v in d.get("r",(0,0,0)))
                b.location=d.get("p",(0,0,0));b.scale=d.get("s",(1,1,1))
            else:b.rotation_euler=tuple(math.radians(v) for v in d)
            b.keyframe_insert(data_path="rotation_euler",frame=frame,group=n)
            if any(isinstance(x.get(n),dict) and "p" in x[n] for _,x in poses):b.keyframe_insert("location",frame=frame,group=n)
            if any(isinstance(x.get(n),dict) and "s" in x[n] for _,x in poses):b.keyframe_insert("scale",frame=frame,group=n)
    rig.animation_data.action=None
    t=rig.animation_data.nla_tracks.new();t.name=action.name;t.strips.new(action.name,int(poses[0][0]),action)
    t.mute=True
    A[id]=action.name
def locomotion(ampl,dur,bob,pace,back=False,tipoe=False):
    poses=[]
    for j in range(9):
        t=j/8*2*math.pi; a=math.sin(t)*ampl*(-1 if back else 1); kneeL=max(0,-math.cos(t))*pace;kneeR=max(0,math.cos(t))*pace
        poses.append((1+round(dur*j/8),pose(ThighL=(a,0,0),ThighR=(-a,0,0),KneeL=(kneeL,0,0),KneeR=(kneeR,0,0),ShinL=(max(0,kneeL*.15),0,0),ShinR=(max(0,kneeR*.15),0,0),FootL=(-a*.30- (15 if tipoe else 0),0,0),FootR=(a*.30-(15 if tipoe else 0),0,0),UpperArmL=(-a*.64,0,0),UpperArmR=(a*.64,0,0),ElbowL=(pace*.25,0,0),ElbowR=(pace*.25,0,0),Chest=(3 if pace>40 else 0,0,math.sin(t)*3),Head=(0,-math.sin(t)*3,0),RobotRoot={"p":(0,bob*abs(math.sin(t)),0)})))
    return poses
clip(1,"NormalWalking",locomotion(23,40,.018,28))
clip(2,"SlowWalking",locomotion(15,64,.010,16))
clip(3,"Running",locomotion(36,26,.035,52))
clip(4,"Sprinting",locomotion(48,20,.052,66))
clip(5,"TiptoeWalking",locomotion(17,44,.030,26,tipoe=True))
clip(6,"BackwardWalking",locomotion(19,50,.015,22,back=True))
# Distinct lateral gait: one leg leads while other closes, hip sway, no forward running loop.
clip(7,"SidewaysWalking",[(1,pose(ThighL=(0,0,0),ThighR=(0,0,0),RobotRoot={"p":(0,0,0)})),(11,pose(ThighL=(0,0,-18),ThighR=(0,0,8),KneeL=(16,0,0),UpperArmL=(0,0,-15),Chest=(0,0,-6),RobotRoot={"p":(-.05,.02,0)})),(21,pose(ThighL=(0,0,-8),ThighR=(0,0,-15),KneeR=(15,0,0),Chest=(0,0,5),RobotRoot={"p":(-.08,0,0)})),(31,pose(ThighL=(0,0,0),ThighR=(0,0,0),RobotRoot={"p":(0,0,0)}))])
crouch=pose(ThighL=(-22,0,0),ThighR=(-22,0,0),KneeL=(43,0,0),KneeR=(43,0,0),Chest=(9,0,0),UpperArmL=(30,0,0),UpperArmR=(30,0,0),RobotRoot={"p":(0,-.10,0)})
air=pose(ThighL=(-14,0,0),ThighR=(-14,0,0),KneeL=(23,0,0),KneeR=(23,0,0),UpperArmL=(-63,0,-20),UpperArmR=(-63,0,20),RobotRoot={"p":(0,.32,0)},Head=(-8,0,0))
clip(8,"Jumping",[(1,{}),(10,crouch),(19,air),(26,merge(air,pose(RobotRoot={"p":(0,.42,0)}))),(40,crouch),(51,{})])
clip(9,"HappyJumping",[(1,{}),(7,crouch),(16,pose(RobotRoot={"p":(0,.37,0)},ThighL=(-20,0,0),ThighR=(14,0,0),KneeL=(40,0,0),KneeR=(10,0,0),UpperArmL=(-90,0,-25),UpperArmR=(-90,0,25),Head=(-12,8,0))),(29,crouch),(37,pose(RobotRoot={"p":(0,.28,0)},ThighL=(14,0,0),ThighR=(-20,0,0),KneeL=(10,0,0),KneeR=(40,0,0),UpperArmL=(-70,0,-40),UpperArmR=(-70,0,40))),(50,{})])
clip(10,"Skipping",[(1,{}),(9,pose(ThighL=(-38,0,0),KneeL=(55,0,0),ThighR=(14,0,0),UpperArmL=(25,0,0),UpperArmR=(-35,0,0),RobotRoot={"p":(0,.14,0)})),(18,pose(KneeL=(18,0,0),KneeR=(18,0,0),RobotRoot={"p":(0,.015,0)})),(27,pose(ThighR=(-38,0,0),KneeR=(55,0,0),ThighL=(14,0,0),UpperArmR=(25,0,0),UpperArmL=(-35,0,0),RobotRoot={"p":(0,.14,0)})),(36,{})])
clip(15,"Stretching",[(1,{}),(20,pose(UpperArmL=(-110,0,-20),UpperArmR=(-110,0,20),ElbowL=(12,0,0),ElbowR=(12,0,0),Chest=(-9,0,0),Head=(-9,0,0),RobotRoot={"p":(0,.025,0)})),(48,pose(UpperArmL=(-105,0,-22),UpperArmR=(-105,0,22),Chest=(-8,0,10),Head=(-7,0,7))), (74,{})])
clip(16,"FlyingKiss",[(1,{}),(15,pose(UpperArmR=(-45,0,-22),ForearmR=(-18,0,-20),ElbowR=(92,0,0),Head=(9,-10,0),Mouth={"s":(.60,1,1)})),(30,pose(UpperArmR=(-65,0,15),ForearmR=(0,0,12),ElbowR=(23,0,0),Head=(-5,8,0),Mouth={"s":(1.18,1,1)})),(48,{})])
clip(17,"HandHeart",[(1,{}),(18,pose(UpperArmL=(-46,0,-25),UpperArmR=(-46,0,25),ElbowL=(70,0,0),ElbowR=(70,0,0),ForearmL=(0,0,-25),ForearmR=(0,0,25),WristL=(0,0,-25),WristR=(0,0,25),Head=(7,0,0))),(60,pose(UpperArmL=(-46,0,-25),UpperArmR=(-46,0,25),ElbowL=(70,0,0),ElbowR=(70,0,0),ForearmL=(0,0,-25),ForearmR=(0,0,25),WristL=(0,0,-25),WristR=(0,0,25),Head=(4,5,0))),(84,{})])
clip(21,"Hugging",[(1,{}),(20,pose(UpperArmL=(-65,0,-38),UpperArmR=(-65,0,38),ElbowL=(40,0,0),ElbowR=(40,0,0),Head=(4,0,0))),(44,pose(UpperArmL=(-56,0,15),UpperArmR=(-56,0,-15),ElbowL=(80,0,0),ElbowR=(80,0,0),Chest=(6,0,0),Head=(8,0,-6))),(76,{})])
clip(23,"Winking",[(1,{}),(14,pose(EyeL={"s":(1,1,.09)},EyelidL={"s":(1,1,.09)},Head=(0,7,6),Mouth={"s":(1.16,1,1)})),(23,pose(EyeL={"s":(1,1,.09)},EyelidL={"s":(1,1,.09)},Head=(0,7,6))),(38,{})])
clip(24,"Laughing",[(1,{}),(10,pose(Head=(-13,0,0),Chest=(-4,0,0),Mouth={"s":(1.27,1,2)},EyeL={"s":(1,1,.6)},EyeR={"s":(1,1,.6)},RobotRoot={"p":(0,.025,0)})),(20,pose(Head=(8,0,0),Chest=(8,0,0),Mouth={"s":(1.1,1,1.5)},RobotRoot={"p":(0,-.02,0)})),(30,pose(Head=(-13,0,0),Mouth={"s":(1.27,1,2)},RobotRoot={"p":(0,.026,0)})),(48,{})])
sleep=pose(RobotRoot={"r":(0,0,85),"p":(0,-.20,0)},ThighL=(-20,0,0),ThighR=(-32,0,0),KneeL=(28,0,0),KneeR=(42,0,0),UpperArmL=(-35,0,0),ElbowL=(65,0,0),UpperArmR=(-18,0,0),Head=(8,0,-6),EyeL={"s":(1,1,.08)},EyeR={"s":(1,1,.08)},EyelidL={"s":(1,1,.08)},EyelidR={"s":(1,1,.08)})
clip(38,"Sleeping",[(1,{}),(40,sleep),(80,merge(sleep,pose(Chest=(2,0,0)))),(120,sleep)])
clip(39,"WakingUp",[(1,sleep),(27,pose(RobotRoot={"r":(0,0,36),"p":(0,-.08,0)},Head=(18,0,0),EyeL={"s":(1,1,.4)},EyeR={"s":(1,1,.4)},ElbowL=(38,0,0))),(58,pose(UpperArmL=(-95,0,-25),UpperArmR=(-95,0,25),Head=(-12,0,0))),(83,{})])
clip(40,"Yawning",[(1,{}),(20,pose(UpperArmR=(-48,0,-15),ElbowR=(90,0,0),Head=(-14,0,0),Mouth={"s":(.65,1,2.8)},EyeL={"s":(1,1,.25)},EyeR={"s":(1,1,.25)})),(40,pose(UpperArmR=(-45,0,-15),ElbowR=(80,0,0),Head=(-10,0,0),Mouth={"s":(.8,1,2)})),(62,{})])
clip(57,"Meditation",[(1,{}),(30,pose(RobotRoot={"p":(0,-.19,0)},ThighL=(-52,0,-21),ThighR=(-52,0,21),KneeL=(67,0,0),KneeR=(67,0,0),UpperArmL=(-15,0,-22),UpperArmR=(-15,0,22),ElbowL=(45,0,0),ElbowR=(45,0,0),EyeL={"s":(1,1,.08)},EyeR={"s":(1,1,.08)})),(80,pose(RobotRoot={"p":(0,-.16,0)},ThighL=(-52,0,-21),ThighR=(-52,0,21),KneeL=(67,0,0),KneeR=(67,0,0),UpperArmL=(-15,0,-22),UpperArmR=(-15,0,22),ElbowL=(45,0,0),ElbowR=(45,0,0),EyeL={"s":(1,1,.08)},EyeR={"s":(1,1,.08)}))])
clip(58,"HipHopDancing",[(1,{}),(8,pose(RobotRoot={"p":(-.03,-.04,0)},Chest=(8,-15,-12),Head=(0,10,6),ThighL=(-15,0,-18),KneeL=(36,0,0),UpperArmL=(-45,0,-30),ElbowL=(65,0,0),UpperArmR=(12,0,28))), (17,pose(RobotRoot={"p":(.04,.035,0)},Chest=(-6,18,12),Head=(5,-14,-8),ThighR=(-18,0,17),KneeR=(31,0,0),UpperArmR=(-70,0,22),ElbowR=(45,0,0),UpperArmL=(15,0,-35))),(25,pose(Chest=(15,0,0),Head=(-10,0,0),KneeL=(30,0,0),KneeR=(30,0,0),UpperArmL=(-80,0,-25),UpperArmR=(-80,0,25))),(36,{})])
clip(85,"AntiGravityFloating",[(1,{}),(18,pose(RobotRoot={"p":(0,.15,0)},ThighL=(-10,0,0),ThighR=(-10,0,0),KneeL=(25,0,0),KneeR=(25,0,0),UpperArmL=(0,0,-22),UpperArmR=(0,0,22),Head=(-7,8,0))),(48,pose(RobotRoot={"p":(0,.22,0)},ThighL=(-10,0,0),ThighR=(-10,0,0),KneeL=(25,0,0),KneeR=(25,0,0),UpperArmL=(4,0,-22),UpperArmR=(4,0,22),Head=(-4,-8,0))),(78,pose(RobotRoot={"p":(0,.15,0)},ThighL=(-10,0,0),ThighR=(-10,0,0),KneeL=(25,0,0),KneeR=(25,0,0),UpperArmL=(0,0,-22),UpperArmR=(0,0,22),Head=(-7,8,0)))])
clip(99,"Celebrating",[(1,{}),(10,pose(KneeL=(20,0,0),KneeR=(20,0,0),RobotRoot={"p":(0,-.05,0)},UpperArmL=(-55,0,-30),UpperArmR=(-55,0,30))),(20,pose(RobotRoot={"p":(0,.28,0)},UpperArmL=(-110,0,-15),UpperArmR=(-110,0,15),Head=(-12,0,0),Mouth={"s":(1.3,1,1.5)})),(36,pose(UpperArmL=(-75,0,-35),UpperArmR=(-75,0,35),Head=(6,0,-7))),(60,{})])
# Save every action as editable skeletal asset; NLA tracks are unmuted for distinct export.
for t in rig.animation_data.nla_tracks:t.mute=False
for b in rig.pose.bones:b.rotation_euler=(0,0,0);b.location=(0,0,0);b.scale=(1,1,1)
sc.frame_set(1)
for o in sc.objects:o.select_set(o==rig or (o.type=="MESH" and o.parent==rig))
bpy.context.view_layer.objects.active=rig
bpy.ops.wm.save_as_mainfile(filepath=str(P/"AssetTools"/"Blender"/"AnimatedSuit-motion.blend"))
bpy.ops.export_scene.gltf(filepath=str(R/"Assets"/"Models"/"AnimatedSuit-motion.glb"),export_format="GLB",use_selection=True,export_cameras=False,export_lights=False,export_animations=True,export_animation_mode="NLA_TRACKS",export_force_sampling=True)
(R/"Data"/"AnimatedSuit-base-clips.json").write_text(json.dumps([{"id":k,"clip":v,"status":"Base skeletal clip generated; visual and prop validation pending"} for k,v in A.items()],indent=2))
print("BASE_CLIPS_GENERATED",len(A),list(A.values()),flush=True)
