import bpy, math, os, json
from mathutils import Vector
from pathlib import Path

ROOT=Path(__file__).resolve().parent.parent.parent
ASSETS=ROOT/"Robot3D"/"Assets"/"Models"
ASSETS.mkdir(parents=True,exist_ok=True)
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete(use_global=False)
for x in list(bpy.data.materials):
    if x.users==0: bpy.data.materials.remove(x)

def mat(name, color, metallic=0.0, rough=.35, coat=.0, emission=None, strength=0):
    m=bpy.data.materials.new(name);m.use_nodes=True
    p=m.node_tree.nodes.get("Principled BSDF")
    p.inputs["Base Color"].default_value=(*color,1)
    p.inputs["Metallic"].default_value=metallic
    p.inputs["Roughness"].default_value=rough
    if "Coat Weight" in p.inputs:p.inputs["Coat Weight"].default_value=coat
    if emission:
        p.inputs["Emission Color"].default_value=(*emission,1)
        p.inputs["Emission Strength"].default_value=strength
    return m
ceramic=mat("Pearlescent ceramic",(0.95,.965,.985),.10,.18,.56)
titanium=mat("Satin titanium",(.29,.35,.43),.82,.27,.14)
glass=mat("Black visor glass",(.009,.014,.026),.48,.12,.7)
blue=mat("Anodized cobalt",(.025,.22,.58),.72,.24,.32)
cyan=mat("Cyan energy",(.06,.70,.94),.14,.2,.2,(.05,.72,1),3.5)
rubber=mat("Carbon rubber",(.027,.035,.046),.1,.62)
silver=mat("Polished silver",(.48,.55,.65),.94,.14,.28)
backlit=mat("Dim cyan",(.04,.18,.28),.25,.3,.12,(.02,.32,.55),.7)
pink=mat("Warm cheek accents",(.43,.05,.11),.2,.33,.22,(.6,.08,.14),.3)
neon=mat("Heart neon emission",(.98,.025,.34),.12,.19,.44,(1.0,.005,.23),5.5)
lens=mat("Sapphire eye glass",(.012,.09,.24),.62,.12,.75,(.015,.10,.42),.22)
highlight=mat("Eye reflection",(.98,.96,1),.1,.13,.4,(1,.85,.98),2.0)
white_eye=mat("Neutral white eye",(.86,.97,1),.06,.16,.2,(.82,.95,1),3.0)

# Armature: individual mechanical segments, all positions are in Blender world coordinates.
arm=bpy.data.armatures.new("MiniBotSkeleton")
rig=bpy.data.objects.new("PiousMiniBot_Rig",arm);bpy.context.collection.objects.link(rig)
bpy.context.view_layer.objects.active=rig;rig.select_set(True);bpy.ops.object.mode_set(mode='EDIT')
bones={}
def bone(name,head,tail,parent=None):
    b=arm.edit_bones.new(name);b.head=head;b.tail=tail
    if parent:b.parent=bones[parent]
    bones[name]=b
    return b
bone("RobotRoot",(0,0,.04),(0,0,.24))
bone("Pelvis",(0,0,.53),(0,0,.75),"RobotRoot")
bone("Spine01",(0,0,.75),(0,0,.94),"Pelvis")
bone("Spine02",(0,0,.94),(0,0,1.10),"Spine01")
bone("Chest",(0,0,1.10),(0,0,1.27),"Spine02")
bone("Neck",(0,0,1.27),(0,0,1.39),"Chest")
bone("Head",(0,0,1.39),(0,0,1.71),"Neck")
for side,x in [("L",-.179),("R",.179)]:
    bone("Eye"+side,(x,-.580,1.69),(x,-.61,1.69),"Head")
    bone("Eyelid"+side,(x,-.52,1.75),(x,-.58,1.75),"Head")
bone("Mouth",(0,-.456,1.51),(0,-.50,1.51),"Head")
bone("Antenna01",(.50,.02,2.00),(.65,.02,2.14),"Head")
bone("Antenna02",(.65,.02,2.14),(.72,.02,2.25),"Antenna01")
def finger_points(sign,i):
    if i==0:
        return [(sign*(.502-.021*j),-.018-.006*j,.572-.026*j) for j in range(4)]
    x=sign*(.520+(i-1)*.033)
    length=[.120,.140,.129,.100][i-1]
    z=.522-[.006,0,.004,.015][i-1]
    return [(x+sign*(i-2.5)*.003*j,-.025-.006*j,z-length*j/3) for j in range(4)]
for side,sign in [("L",-1),("R",1)]:
    x=sign*.42
    bone("Shoulder"+side,(sign*.30,0,1.15),(x,0,1.11),"Chest")
    bone("UpperArm"+side,(x,0,1.11),(sign*.50,0,.88),"Shoulder"+side)
    bone("Elbow"+side,(sign*.50,0,.88),(sign*.51,0,.81),"UpperArm"+side)
    bone("Forearm"+side,(sign*.51,0,.81),(sign*.54,0,.65),"Elbow"+side)
    bone("Wrist"+side,(sign*.54,0,.65),(sign*.56,0,.59),"Forearm"+side)
    bone("Hand"+side,(sign*.56,0,.59),(sign*.57,0,.49),"Wrist"+side)
    for i,finger in enumerate(["Thumb","Index","Middle","Ring","Pinky"]):
        pts=finger_points(sign,i)
        for j in range(3):
            pname="Hand"+side if j==0 else f"{finger}{side}{j}"
            bone(f"{finger}{side}{j+1}",pts[j],pts[j+1],pname)
    hx=sign*.170
    bone("Hip"+side,(hx,0,.65),(hx,0,.59),"Pelvis")
    bone("Thigh"+side,(hx,0,.59),(hx,0,.39),"Hip"+side)
    bone("Knee"+side,(hx,0,.39),(hx,0,.33),"Thigh"+side)
    bone("Shin"+side,(hx,0,.33),(hx,0,.17),"Knee"+side)
    bone("Ankle"+side,(hx,0,.17),(hx,0,.10),"Shin"+side)
    bone("Foot"+side,(hx,0,.10),(hx,-.18,.10),"Ankle"+side)
    bone("Toe"+side,(hx,-.18,.10),(hx,-.27,.10),"Foot"+side)
bone("Jetpack",(0,.24,1.09),(0,.39,1.09),"Chest")
for side,sgn in [("L",-1),("R",1)]:
    bone("Wing"+side,(sgn*.2,.24,1.13),(sgn*.62,.29,1.25),"Jetpack")
    bone("Thruster"+side,(sgn*.18,.24,.80),(sgn*.18,.24,.62),"Jetpack")
bone("PropL",(-.57,-.16,.53),(-.57,-.27,.53),"HandL")
bone("PropR",(.57,-.16,.53),(.57,-.27,.53),"HandR")
bpy.ops.object.mode_set(mode='OBJECT')
rig.show_in_front=True
for pb in rig.pose.bones:pb.rotation_mode='XYZ'

def bind(obj,bone_name,material):
    obj.data.materials.append(material)
    for poly in obj.data.polygons:poly.use_smooth=True
    # Rigid skin weights preserve mechanical part geometry.
    grp=obj.vertex_groups.new(name=bone_name);grp.add(list(range(len(obj.data.vertices))),1,'REPLACE')
    mod=obj.modifiers.new("MiniBot articulated rig",'ARMATURE');mod.object=rig
    obj.parent=rig
    return obj

def select(obj):
    bpy.ops.object.select_all(action='DESELECT');obj.select_set(True);bpy.context.view_layer.objects.active=obj

def ell(name,pos,scale,material,bone_name,seg=32,rings=20):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=seg,ring_count=rings,location=pos)
    o=bpy.context.object;o.name=name;o.scale=scale
    bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
    return bind(o,bone_name,material)

def box(name,pos,scale,material,bone_name,r=.045,segments=4):
    bpy.ops.mesh.primitive_cube_add(size=2,location=pos);o=bpy.context.object;o.name=name;o.scale=scale
    bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
    mod=o.modifiers.new("Precision bevel","BEVEL");mod.width=r;mod.segments=segments
    bpy.ops.object.modifier_apply(modifier=mod.name)
    return bind(o,bone_name,material)

def cyl(name,a,b,r,material,bone_name,vertices=24):
    a,b=Vector(a),Vector(b);v=b-a
    bpy.ops.mesh.primitive_cylinder_add(vertices=vertices,radius=r,depth=v.length,location=(a+b)*.5)
    o=bpy.context.object;o.name=name;o.rotation_euler=v.to_track_quat('Z','Y').to_euler()
    bpy.ops.object.transform_apply(location=False,rotation=True,scale=True)
    mod=o.modifiers.new("Rounded machining","BEVEL");mod.width=min(.018,r*.3);mod.segments=3;bpy.ops.object.modifier_apply(modifier=mod.name)
    return bind(o,bone_name,material)

def torus(name,pos,major,minor,material,bone_name,rot=(math.pi/2,0,0)):
    bpy.ops.mesh.primitive_torus_add(major_segments=40,minor_segments=10,location=pos,rotation=rot,major_radius=major,minor_radius=minor)
    o=bpy.context.object;o.name=name;bpy.ops.object.transform_apply(location=False,rotation=True,scale=True);return bind(o,bone_name,material)

def heart_outline(name, center, size, material, bone_name, thickness=.014):
    cx,cy,cz=center
    data=bpy.data.curves.new(name,'CURVE');data.dimensions='3D';data.resolution_u=16;data.bevel_depth=thickness;data.bevel_resolution=4
    spline=data.splines.new('POLY');n=72;spline.points.add(n-1)
    for i in range(n):
        a=2*math.pi*i/n
        x=16*math.sin(a)**3/16;z=(13*math.cos(a)-5*math.cos(2*a)-2*math.cos(3*a)-math.cos(4*a))/16
        spline.points[i].co=(cx+x*size,cy,cz+z*size,1)
    spline.use_cyclic_u=True;o=bpy.data.objects.new(name,data);bpy.context.collection.objects.link(o);select(o);bpy.ops.object.convert(target='MESH')
    return bind(bpy.context.object,bone_name,material)

def heart_solid(name,center,size,material,bone_name,depth=.045):
    cx,cy,cz=center;n=64;verts=[];faces=[]
    for y in [cy-depth/2,cy+depth/2]:
        for i in range(n):
            a=2*math.pi*i/n;x=16*math.sin(a)**3/16;z=(13*math.cos(a)-5*math.cos(2*a)-2*math.cos(3*a)-math.cos(4*a))/16
            verts.append((cx+size*x,y,cz+size*z))
    faces.append(tuple(reversed(range(n))));faces.append(tuple(range(n,2*n)))
    for i in range(n):j=(i+1)%n;faces.append((i,j,n+j,n+i))
    mesh=bpy.data.meshes.new(name);mesh.from_pydata(verts,[],faces);mesh.update();o=bpy.data.objects.new(name,mesh);bpy.context.collection.objects.link(o)
    select(o);m=o.modifiers.new("Heart rounded bevel",'BEVEL');m.width=.008;m.segments=3;bpy.ops.object.modifier_apply(modifier=m.name)
    return bind(o,bone_name,material)

def signed_pow(v,e):
    return math.copysign(abs(v)**e,v)

def super_shell(name,pos,scales,material,bone_name,roundness=.54,rings=38,slices=60,taper=0):
    rx,ry,rz=scales;verts=[];faces=[]
    for i in range(rings+1):
        v=-math.pi/2+math.pi*i/rings;cv=signed_pow(math.cos(v),roundness);z=signed_pow(math.sin(v),roundness)
        for j in range(slices):
            u=2*math.pi*j/slices
            verts.append((pos[0]+rx*cv*signed_pow(math.cos(u),roundness)*(1+taper*z),pos[1]+ry*cv*signed_pow(math.sin(u),roundness),pos[2]+rz*z))
    for i in range(rings):
        for j in range(slices):
            k=i*slices+j;n=i*slices+(j+1)%slices;faces.append((k,n,n+slices,k+slices))
    mesh=bpy.data.meshes.new(name);mesh.from_pydata(verts,[],faces);mesh.update();o=bpy.data.objects.new(name,mesh);bpy.context.collection.objects.link(o);return bind(o,bone_name,material)

def visor_panel(name,center,rx,rz,material,bone_name,bulge=.11,rings=13,slices=80):
    cx,cy,cz=center;verts=[];faces=[]
    for i in range(rings+1):
        r=max(.0001,i/rings)
        for j in range(slices):
            a=2*math.pi*j/slices;x=rx*r*signed_pow(math.cos(a),.83 if name=="Curved black glass visor" else .58);z=rz*r*signed_pow(math.sin(a),.83 if name=="Curved black glass visor" else .58)
            if name=="Curved black glass visor":
                # The visor lies directly on the helmet superellipsoid; no floating gap.
                cv=max(.00001,1-(abs(cz+z-1.70)/.442)**(2/.94))**(.94/2)
                yf=max(0,1-(abs(x)/(.615*cv))**(2/.94))**(.94/2)
                y=.005-.417*cv*yf-.009
            else:
                y=cy-bulge*(1-r*r)
            verts.append((cx+x,y,cz+z))
    for i in range(rings):
        for j in range(slices):
            k=i*slices+j;n=i*slices+(j+1)%slices;faces.append((k,k+slices,n+slices,n))
    mesh=bpy.data.meshes.new(name);mesh.from_pydata(verts,[],faces);mesh.update();o=bpy.data.objects.new(name,mesh);bpy.context.collection.objects.link(o);select(o)
    m=o.modifiers.new("Glass panel thickness",'SOLIDIFY');m.thickness=.012;bpy.ops.object.modifier_apply(modifier=m.name)
    return bind(o,bone_name,material)

def visor_trim(name,center,rx,rz,material,bone_name):
    cx,cy,cz=center;data=bpy.data.curves.new(name,'CURVE');data.dimensions='3D';data.bevel_depth=.009;data.bevel_resolution=4
    spl=data.splines.new('POLY');n=80;spl.points.add(n-1)
    for i in range(n):
        a=2*math.pi*i/n;spl.points[i].co=(cx+rx*signed_pow(math.cos(a),.58),cy,cz+rz*signed_pow(math.sin(a),.58),1)
    spl.use_cyclic_u=True;o=bpy.data.objects.new(name,data);bpy.context.collection.objects.link(o);select(o);bpy.ops.object.convert(target='MESH');return bind(bpy.context.object,bone_name,material)

# The animated armor keeps the approved original robot helmet: no human face.
suit=mat("Graphite flexible suit",(.024,.039,.077),.15,.38,.08)
amber=mat("Amber panel details",(.95,.38,.06),.10,.21,.3,(1,.21,.025),1.8)
# White / cobalt edition based on the user's selected reference, without its background logo.
super_shell("Rounded pearl white helmet",(0,.005,1.70),(.615,.417,.442),ceramic,"Head",.94,42,64)
visor_panel("Curved black glass visor",(0,-.430,1.685),.488,.291,glass,"Head",.056)
# The glass surface shares the exact helmet contour with no separate floating rim.
for side,sgn in [("L",-1),("R",1)]:
    x=sgn*.179
    ell("White oval eye "+side,(x,-.431,1.695),(.055,.018,.094),white_eye,"Eye"+side,36,24)
    ell("Cyan eye inner light "+side,(x,-.448,1.695),(.032,.004,.062),white_eye,"Eye"+side,24,16)
    ell("Ear dark coupling "+side,(sgn*.594,.003,1.70),(.070,.112,.151),glass,"Head")
    super_shell("Cobalt ear cap "+side,(sgn*.627,-.002,1.70),(.063,.113,.147),blue,"Head",.68,24,32)
    ell("Ear silver bevel "+side,(sgn*.655,-.003,1.70),(.027,.082,.115),silver,"Head",24,16)
# A tiny LED smile follows the exact visor surface. Runtime controls show it only for expressions.
def visor_front(x,z):
    cv=max(.00001,1-(abs(z-1.70)/.442)**(2/.94))**(.94/2)
    yf=max(0,1-(abs(x)/(.615*cv))**(2/.94))**(.94/2)
    return .005-.417*cv*yf-.016
d=bpy.data.curves.new("Robot LED smile",'CURVE');d.dimensions='3D';d.bevel_depth=.008;d.bevel_resolution=4
sp=d.splines.new('POLY');sp.points.add(48)
for i in range(49):
    x=-.084+.168*i/48
    z=1.523+.032*(x/.084)**2
    sp.points[i].co=(x,visor_front(x,z),z,1)
o=bpy.data.objects.new("Robot LED smile",d);bpy.context.collection.objects.link(o);select(o);bpy.ops.object.convert(target='MESH');bind(bpy.context.object,"Mouth",white_eye)
cyl("Neck coupling",(0,0,1.24),(0,0,1.42),.115,titanium,"Neck")
torus("Neck blue energy ring",(0,0,1.31),.115,.012,blue,"Neck",(0,0,0))

# Slim futuristic animated suit: continuous undersuit and sculpted armor plates.
ell("Flexible graphite torso",(0,0,.972),(.284,.188,.334),suit,"Spine02")
super_shell("Tapered silver chest armor",(0,-.015,1.065),(.294,.197,.244),ceramic,"Chest",.64,36,48,.23)
ell("Continuous articulated waist",(0,-.006,.790),(.169,.129,.112),suit,"Spine01")
ell("Compact hidden hip coupler",(0,.035,.652),(.132,.081,.069),suit,"Pelvis")
# Chest heart is a conformal inlay, not a floating object.
def chest_front(x,z):
    zn=(z-1.065)/.244
    cv=max(.00001,1-abs(zn)**(2/.64))**(.64/2)
    xf=.294*cv*(1+.23*zn)
    yfront=-.015-.197*cv*max(0,1-(abs(x)/xf)**(2/.64))**(.64/2)
    return yfront
def hcoords(a,r):
    x=.122*r*math.sin(a)**3
    z=1.073+.122*r*(13*math.cos(a)-5*math.cos(2*a)-2*math.cos(3*a)-math.cos(4*a))/16
    return x,z
verts=[];faces=[];N=72;R=12
for i in range(R+1):
    for j in range(N):
        x,z=hcoords(j*2*math.pi/N,max(.0001,i/R))
        verts.append((x,chest_front(x,z)-.003,z))
for i in range(R):
    for j in range(N):
        k=i*N+j;l=i*N+(j+1)%N;faces.append((k,l,l+N,k+N))
me=bpy.data.meshes.new("Chest heart flush inlay");me.from_pydata(verts,[],faces);me.update();o=bpy.data.objects.new("Chest heart flush inlay",me);bpy.context.collection.objects.link(o);heart_fill=mat("Heart pink inlay",(.80,.015,.22),.06,.32,.15,(.95,.018,.26),1.5);bind(o,"Chest",heart_fill)
d=bpy.data.curves.new("Glowing pink heart reactor",'CURVE');d.dimensions='3D';d.bevel_depth=.009;d.bevel_resolution=4
sp=d.splines.new('POLY');sp.points.add(N-1)
for i in range(N):
    x,z=hcoords(i*2*math.pi/N,1)
    sp.points[i].co=(x,chest_front(x,z)-.006,z,1)
sp.use_cyclic_u=True;o=bpy.data.objects.new("Glowing pink heart reactor",d);bpy.context.collection.objects.link(o);select(o);bpy.ops.object.convert(target='MESH');bind(bpy.context.object,"Chest",neon)
# Collar armor plates, unobtrusive shoulder and back.
for sign,side in [(-1,"L"),(1,"R")]:
    super_shell("Silver chest collar "+side,(sign*.156,-.012,1.249),(.169,.134,.062),ceramic,"Chest",.72,20,32)
    box("Cobalt collar detail "+side,(sign*.17,-.134,1.249),(.055,.017,.023),blue,"Chest",.010)
# Clean back without backpack.

# Articulated arms, wrists and ten fingers / thirty segments.
for side,sgn in [("L",-1),("R",1)]:
    x=sgn*.42
    ell("Internal shoulder joint "+side,(x,0,1.11),(.084,.089,.091),suit,"Shoulder"+side); super_shell("Silver shoulder armor "+side,(sgn*.408,-.012,1.151),(.122,.104,.081),ceramic,"Shoulder"+side,.68,22,32)
    cyl("Flexible upper arm "+side,(sgn*.428,0,1.113),(sgn*.493,0,.908),.073,suit,"UpperArm"+side); super_shell("Upper arm silver panel "+side,(sgn*.461,-.043,1.002),(.067,.065,.115),ceramic,"UpperArm"+side,.77,22,32)
    ell("Elbow internal joint "+side,(sgn*.50,0,.879),(.064,.068,.064),suit,"Elbow"+side)
    cyl("Forearm undersuit "+side,(sgn*.510,0,.852),(sgn*.548,0,.655),.064,suit,"Forearm"+side); super_shell("Shaped silver forearm armor "+side,(sgn*.532,-.024,.747),(.092,.089,.125),ceramic,"Forearm"+side,.68,26,34,.09)
    ell("Simple wrist joint "+side,(sgn*.55,0,.633),(.052,.051,.056),suit,"Wrist"+side)
    super_shell("Rounded low-profile palm "+side,(sgn*.565,0,.566),(.080,.049,.072),suit,"Hand"+side,.83,20,28,.06)
    for i,finger in enumerate(["Thumb","Index","Middle","Ring","Pinky"]):
        pts=finger_points(sgn,i)
        for j in range(3):
            bn=f"{finger}{side}{j+1}"
            a,b=Vector(pts[j]),Vector(pts[j+1])
            r=([.021,.016,.017,.016,.013][i])*(1-.09*j)
            ell("Finger joint "+bn,a,(r*.89,r*.89,r*.89),suit,bn,16,10)
            cyl("Smooth articulated finger "+bn,a,b,r,suit,bn,16)
            if j==2:ell("Rounded fingertip "+bn,b,(r,r,r),suit,bn,16,10)
    hx=sgn*.170
    ell("Compact covered hip joint "+side,(hx,0,.59),(.084,.085,.079),suit,"Hip"+side)
    ell("Thigh armor "+side,(hx,0,.485),(.110,.112,.160),ceramic,"Thigh"+side)
    ell("Knee ball "+side,(hx,0,.39),(.102,.105,.10),suit,"Knee"+side)
    ell("Knee guard "+side,(hx,-.077,.39),(.094,.044,.076),suit,"Knee"+side)
    super_shell("Silver shin armor "+side,(hx,0,.255),(.125,.125,.160),ceramic,"Shin"+side,.70,26,38); box("Shin amber marker "+side,(hx,-.117,.215),(.058,.014,.017),amber,"Shin"+side,.009)
    torus("Ankle swivel "+side,(hx,0,.145),.084,.014,titanium,"Ankle"+side,(0,0,0))
    box("Chunky foot sole "+side,(hx,-.071,.06),(.145,.221,.043),rubber,"Foot"+side,.04)
    super_shell("Rounded glossy foot armor "+side,(hx,-.069,.123),(.146,.214,.104),ceramic,"Foot"+side,.62,24,36)
    box("Foot trim "+side,(hx,-.075,.075),(.142,.19,.02),blue,"Foot"+side,.012)

# Travel equipment is not attached to the base robot.

# White reference: longer legs, smaller rounded helmet, unchanged mechanical rig identity.
def warp_z(z):
    return z*.90 if z<=.65 else z*.86+.026
def headpart(name):
    return name=="Head" or name.startswith(("Eye","Eyelid","Mouth","Antenna"))
for o in list(bpy.context.scene.objects):
    if o.type=="MESH" and o.parent==rig:
        inv=o.matrix_world.inverted();is_head=bool(o.vertex_groups and headpart(o.vertex_groups[0].name))
        for v in o.data.vertices:
            w=o.matrix_world@v.co
            if is_head:
                w.x*=1.04;w.y*=1.00;w.z=1.26+(w.z-1.26)*1.23
            w.z=warp_z(w.z);v.co=inv@w
bpy.ops.object.select_all(action='DESELECT');rig.select_set(True);bpy.context.view_layer.objects.active=rig;bpy.ops.object.mode_set(mode='EDIT')
for b in rig.data.edit_bones:
    h=b.head.copy();t=b.tail.copy()
    if headpart(b.name):
        for v in (h,t):v.x*=1.04;v.y*=1.00;v.z=1.26+(v.z-1.26)*1.23
    h.z=warp_z(h.z);t.z=warp_z(t.z);b.head=h;b.tail=t
bpy.ops.object.mode_set(mode='OBJECT')
# Preview scene: neutral studio lighting, transparent world.
scene=bpy.context.scene;scene.render.engine='BLENDER_EEVEE_NEXT'
scene.render.resolution_x=512;scene.render.resolution_y=512;scene.render.resolution_percentage=100
scene.render.film_transparent=True;scene.render.image_settings.file_format='PNG'
scene.world.color=(.22,.22,.22)
def light(name,loc,power,color,size):
    data=bpy.data.lights.new(name,'AREA');data.energy=power;data.color=color;data.shape='DISK';data.size=size
    ob=bpy.data.objects.new(name,data);scene.collection.objects.link(ob);ob.location=loc
    ob.rotation_euler=(Vector((0,0,.94))-ob.location).to_track_quat('-Z','Y').to_euler()
light("White studio key",(-3,-4,5),680,(1,.96,.91),4)
light("Blue studio rim",(3,-3,3),420,(.43,.72,1),3)
light("Neutral rim",(-2,3,4),410,(.8,.9,1),3)
cam=bpy.data.objects.new("Preview camera",bpy.data.cameras.new("Preview camera"));scene.collection.objects.link(cam)
cam.location=(1.5,-7.2,2.32);cam.rotation_euler=(Vector((0,0,1.03))-cam.location).to_track_quat('-Z','Y').to_euler();cam.data.type='ORTHO';cam.data.ortho_scale=2.34;scene.camera=cam
scene.render.filepath=str(ASSETS/"AnimatedSuit-preview.png")
scene.use_nodes=True
nodes=scene.node_tree.nodes;nodes.clear()
rl=nodes.new("CompositorNodeRLayers");gl=nodes.new("CompositorNodeGlare");gl.glare_type="FOG_GLOW";gl.quality="HIGH"
co=nodes.new("CompositorNodeComposite")
scene.node_tree.links.new(rl.outputs["Image"],gl.inputs["Image"])
scene.node_tree.links.new(gl.outputs["Image"],co.inputs["Image"])
select(rig)
# Preserve hand-editable source and export only rig/model, not the preview camera or lighting.
blend=Path(__file__).resolve().parent/"AnimatedSuit.blend";bpy.ops.wm.save_as_mainfile(filepath=str(blend))
for o in bpy.context.scene.objects:o.select_set(o==rig or (o.type=="MESH" and o.parent==rig))
bpy.context.view_layer.objects.active=rig
bpy.ops.export_scene.gltf(filepath=str(ASSETS/"AnimatedSuit.glb"),export_format='GLB',use_selection=True,export_animations=False,export_cameras=False,export_lights=False)
scene.render.filepath=str(ASSETS/"AnimatedSuit-preview.png")
bpy.ops.render.render(write_still=True)
stats={"bones":len(rig.data.bones),"meshes":len([o for o in scene.objects if o.type=="MESH"]),"triangles":sum(sum(len(p.vertices)-2 for p in o.data.polygons) for o in scene.objects if o.type=="MESH"),"stage":"Rigged original model, no completed action clips yet"}
(ASSETS/"animated-suit-validation.json").write_text(json.dumps(stats,indent=2),encoding="utf-8")
print("MODEL_VALIDATION",json.dumps(stats))










