import json,struct,numpy as np
from pathlib import Path
R=Path(r"C:\Pious window manager\Robot3D\Assets\Models")
with open(R/"AnimatedSuit-motion.glb","rb") as f:
    f.read(12);n,_=struct.unpack("<II",f.read(8));d=json.loads(f.read(n));n,_=struct.unpack("<II",f.read(8));bin=f.read(n)
def acc(i):
    a=d["accessors"][i];v=d["bufferViews"][a["bufferView"]];size={"SCALAR":1,"VEC2":2,"VEC3":3,"VEC4":4,"MAT4":16}[a["type"]]
    t={5121:"u1",5123:"<u2",5125:"<u4",5126:"<f4"}[a["componentType"]]
    dt=np.dtype(t);offset=v.get("byteOffset",0)+a.get("byteOffset",0);stride=v.get("byteStride",size*dt.itemsize)
    return np.ndarray((a["count"],size),dtype=dt,buffer=bin,offset=offset,strides=(stride,dt.itemsize)).copy()
def local(n):
    if "matrix" in n:return np.array(n["matrix"],dtype=np.float32).reshape(4,4,order="F")
    t=np.array(n.get("translation",[0,0,0]));x,y,z,w=n.get("rotation",[0,0,0,1]);sc=np.array(n.get("scale",[1,1,1]))
    q=np.array([[1-2*(y*y+z*z),2*(x*y-z*w),2*(x*z+y*w)],[2*(x*y+z*w),1-2*(x*x+z*z),2*(y*z-x*w)],[2*(x*z-y*w),2*(y*z+x*w),1-2*(x*x+y*y)]])
    M=np.eye(4);M[:3,:3]=q@np.diag(sc);M[:3,3]=t;return M
nodes=d["nodes"];skin=d["skins"][0];joints=skin["joints"];jid={node:i for i,node in enumerate(joints)};parents={}
for i,n in enumerate(nodes):
    for c in n.get("children",[]):parents[c]=i
ibm=acc(skin["inverseBindMatrices"])
meshes=[]
for node in nodes:
    if "mesh" not in node:continue
    for p in d["meshes"][node["mesh"]]["primitives"]:
        at=p["attributes"];pos=acc(at["POSITION"]);norm=acc(at["NORMAL"]);j=acc(at["JOINTS_0"]);w=acc(at["WEIGHTS_0"])
        used=j[w>.001];assert len(set(used.tolist()))==1,(node.get("name"),set(used.tolist()))
        bone=int(used[0]);idx=acc(p["indices"]).reshape(-1).astype("<i4")
        meshes.append((node.get("name","mesh"),bone,p["material"],pos.astype("<f4"),norm.astype("<f4"),idx))
lo=min(float(m[3][:,1].min()) for m in meshes);hi=max(float(m[3][:,1].max()) for m in meshes)
# 133 independently articulated mesh primitives; every mesh is rigid weighted to one real joint.
def ws(f,s):
    b=s.encode("utf8");f.write(struct.pack("<i",len(b)));f.write(b)
def wi(f,n):f.write(struct.pack("<i",n))
def wf(f,n):f.write(struct.pack("<f",n))
def color(c):
    a=np.clip(np.array(c[:3]),0,1);return bytes(np.clip(np.where(a<=.0031308,12.92*a,1.055*a**(1/2.4)-.055)*255,0,255).astype(np.uint8))
with open(R/"PiousRig.pmb","wb") as f:
    f.write(b"PMB1");wf(f,(lo+hi)/2);wf(f,hi-lo)
    wi(f,len(d["materials"]))
    for m in d["materials"]:
        ws(f,m.get("name","Material"));p=m.get("pbrMetallicRoughness",{});f.write(color(p.get("baseColorFactor",[1,1,1,1])));f.write(color(m.get("emissiveFactor",[0,0,0])));wf(f,p.get("metallicFactor",0));wf(f,p.get("roughnessFactor",.5))
    wi(f,len(joints))
    for j,i in enumerate(joints):
        ws(f,nodes[i].get("name",str(i)));wi(f,jid.get(parents.get(i,-1),-1));f.write(local(nodes[i]).astype("<f4").flatten(order="F").tobytes());f.write(ibm[j].astype("<f4").tobytes())
    wi(f,len(meshes))
    for name,bone,mat,p,n,idx in meshes:
        ws(f,name);wi(f,bone);wi(f,mat);wi(f,len(p));wi(f,len(idx));f.write(p.tobytes());f.write(n.tobytes());f.write(idx.tobytes())
print("RIG_ASSET",len(joints),"bones",len(meshes),"rigid meshes","height",hi-lo,"bytes",(R/"PiousRig.pmb").stat().st_size)
