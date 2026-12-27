using System;
using System.IO;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Linq;
sealed class ApprovedRigAsset {
 public readonly Model3DGroup Group=new Model3DGroup();
 readonly Dictionary<string,int> joints=new Dictionary<string,int>();
 readonly Matrix3D[] rest,inv,global,delta;
 readonly int[] parent;readonly bool[] done;
 readonly MatrixTransform3D[] skin;
 readonly List<Tuple<GeometryModel3D,Material>> mouth=new List<Tuple<GeometryModel3D,Material>>();
 readonly double center; readonly List<Tuple<int,Point3D>> heartCenters=new List<Tuple<int,Point3D>>();readonly List<Tuple<int,Point3D>> eyeCenters=new List<Tuple<int,Point3D>>();
 public int BoneCount{get{return rest.Length;}}
 public int MeshCount{get{return Group.Children.Count;}}
 static string Text(BinaryReader r){int n=r.ReadInt32();if(n<0||n>4096)throw new InvalidDataException("Invalid asset string");return System.Text.Encoding.UTF8.GetString(r.ReadBytes(n));}
 static Matrix3D Mat(BinaryReader r){return new Matrix3D(r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle());}
 static Color Col(BinaryReader r){return Color.FromRgb(r.ReadByte(),r.ReadByte(),r.ReadByte());}
 public ApprovedRigAsset(string path){
  using(var r=new BinaryReader(File.OpenRead(path))){
   if(System.Text.Encoding.ASCII.GetString(r.ReadBytes(4))!="PMB1")throw new InvalidDataException("Invalid robot asset");
   center=r.ReadSingle();double height=r.ReadSingle();int nm=r.ReadInt32();var materials=new Material[nm];
   for(int i=0;i<nm;i++){
    string name=Text(r);Color c=Col(r),em=Col(r);float metal=r.ReadSingle(),rough=r.ReadSingle();
    var mat=new MaterialGroup();mat.Children.Add(new DiffuseMaterial(new SolidColorBrush(c)));
    byte spec=(byte)Math.Max(30,Math.Min(230,70+150*metal));mat.Children.Add(new SpecularMaterial(new SolidColorBrush(Color.FromRgb(spec,spec,spec)),Math.Max(12,95*(1-rough))));
    if(name.IndexOf("Heart",StringComparison.OrdinalIgnoreCase)>=0)mat.Children.Add(new EmissiveMaterial(new SolidColorBrush(Color.FromRgb(255,30,141))));
    else if(em.R+em.G+em.B>0)mat.Children.Add(new EmissiveMaterial(new SolidColorBrush(em)));
    mat.Freeze();materials[i]=mat;
   }
   int n=r.ReadInt32();parent=new int[n];rest=new Matrix3D[n];inv=new Matrix3D[n];global=new Matrix3D[n];delta=new Matrix3D[n];done=new bool[n];skin=new MatrixTransform3D[n];
   for(int i=0;i<n;i++){joints[Text(r)]=i;parent[i]=r.ReadInt32();rest[i]=Mat(r);inv[i]=Mat(r);delta[i]=Matrix3D.Identity;skin[i]=new MatrixTransform3D();}
   int meshes=r.ReadInt32();
   for(int i=0;i<meshes;i++){
    string name=Text(r);int j=r.ReadInt32(),m=r.ReadInt32(),v=r.ReadInt32(),ic=r.ReadInt32();if(j<0||j>=n||m<0||m>=nm||v<=0||ic<=0)throw new InvalidDataException("Invalid rigid mesh");
    var g=new MeshGeometry3D();var pts=new Point3DCollection(v);var normals=new Vector3DCollection(v);var indices=new Int32Collection(ic);
    for(int k=0;k<v;k++)pts.Add(new Point3D(r.ReadSingle(),r.ReadSingle(),r.ReadSingle()));
    for(int k=0;k<v;k++)normals.Add(new Vector3D(r.ReadSingle(),r.ReadSingle(),r.ReadSingle()));
    for(int k=0;k<ic;k++)indices.Add(r.ReadInt32());g.Positions=pts;g.Normals=normals;g.TriangleIndices=indices;g.Freeze();
    var geom=new GeometryModel3D(g,materials[m]){BackMaterial=materials[m],Transform=skin[j]};Group.Children.Add(geom);
    if(name.IndexOf("White oval eye",StringComparison.OrdinalIgnoreCase)>=0){Rect3D b=g.Bounds;eyeCenters.Add(Tuple.Create(j,new Point3D(b.X+b.SizeX*.5,b.Y+b.SizeY*.5,b.Z+b.SizeZ*.5)));}
    if(name.IndexOf("heart",StringComparison.OrdinalIgnoreCase)>=0){Rect3D b=g.Bounds;heartCenters.Add(Tuple.Create(j,new Point3D(b.X+b.SizeX*.5,b.Y+b.SizeY*.5,b.Z+b.SizeZ*.5)));}
    if(name.IndexOf("Robot LED smile",StringComparison.OrdinalIgnoreCase)>=0)mouth.Add(Tuple.Create(geom,materials[m]));
   }
  }
  SetMouth(false);UpdateSkin();Group.Transform=new TranslateTransform3D(0,-center,0);
 }
 Matrix3D Global(int i){if(done[i])return global[i];Matrix3D m=delta[i]*rest[i];if(parent[i]>=0)m=m*Global(parent[i]);global[i]=m;done[i]=true;return m;}
 void UpdateSkin(){Array.Clear(done,0,done.Length);for(int i=0;i<rest.Length;i++){var m=inv[i]*Global(i);if(skin[i].Matrix!=m)skin[i].Matrix=m;}}
 void SetMouth(bool visible){foreach(var x in mouth){x.Item1.Material=visible?x.Item2:null;x.Item1.BackMaterial=visible?x.Item2:null;}}
 static Matrix3D Rotation(double x,double y,double z){var m=Matrix3D.Identity;if(x!=0)m.Rotate(new Quaternion(new Vector3D(1,0,0),x));if(y!=0)m.Rotate(new Quaternion(new Vector3D(0,1,0),y));if(z!=0)m.Rotate(new Quaternion(new Vector3D(0,0,1),z));return m;}
 void Joint(string name,double x,double y,double z){int i;if(joints.TryGetValue(name,out i))delta[i]=Rotation(x,y,z);}
 void Scl(string name,double x,double y,double z){int i;if(joints.TryGetValue(name,out i)){var m=Matrix3D.Identity;m.Scale(new Vector3D(x,y,z));delta[i]=m;}}
 // Preserve the existing WPF activity choreography; drive the actual imported joints.
 public Point HeartScreen(double size,double width){if(heartCenters.Count==0)return new Point(size*.5,size*.59);double x=0,y=0;foreach(var e in heartCenters){Point3D w=Group.Transform.Transform(skin[e.Item1].Transform(e.Item2));x+=size*.5+w.X/width*size;y+=size*.5-(w.Y+.04)/width*size;}return new Point(x/heartCenters.Count,y/heartCenters.Count);}
 public Point[] EyeScreen(double size,double width){
  var output=new List<Point>();
  foreach(var e in eyeCenters){Point3D w=Group.Transform.Transform(skin[e.Item1].Transform(e.Item2));output.Add(new Point(size*.5+w.X/width*size,size*.5-(w.Y+.04)/width*size));}
  return output.OrderBy(v=>v.X).ToArray();
 }
 public void Apply(double pitch,double yaw,double roll,double bob,double hx,double hy,double hz,double axL,double axR,double azL,double azR,double exL,double exR,double lxL,double lxR,double lzL,double lzR,double kxL,double kxR,double eye,bool smile,bool projecting,bool sleeping=false)
 {
  for(int i=0;i<delta.Length;i++)delta[i]=Matrix3D.Identity;
  Joint("Head",hx,hy,hz);
  {
   Joint("UpperArmL",axL,0,azL);Joint("UpperArmR",axR,0,azR);
   Joint("ElbowL",exL,0,0);Joint("ElbowR",exR,0,0);
   Joint("ThighL",lxL,0,lzL);Joint("ThighR",lxR,0,lzR);
   Joint("KneeL",kxL,0,0);Joint("KneeR",kxR,0,0);
  }
  Scl("EyeL",1,1,Math.Max(.12,Math.Min(projecting?1.45:1.25,eye)));Scl("EyeR",1,1,Math.Max(.12,Math.Min(projecting?1.45:1.25,eye)));
  UpdateSkin();var body=Matrix3D.Identity;body.Translate(new Vector3D(0,-center,0));{if(sleeping)body=body*Rotation(pitch,0,roll)*Rotation(0,yaw,0);else body=body*Rotation(pitch,yaw,roll);}body.Translate(new Vector3D(0,bob,0));Group.Transform=new MatrixTransform3D(body);SetMouth(smile);
 }
}