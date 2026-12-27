using System;
using System.Diagnostics;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Media.Imaging;

sealed class Mascot:Grid {
 public bool Walking,Projecting,Speaking;
 double panicUntil=-100,panicStart=-100,panicRelease=-100;Pose panicFrom;
 internal void Panic(){double t=age.Elapsed.TotalSeconds;if(t>panicUntil){panicStart=t;panicFrom=shownPose;}panicUntil=t+.48;panicRelease=-100;}
 internal void EndPanic(){double t=age.Elapsed.TotalSeconds;if(t<panicUntil){panicUntil=t;panicRelease=t;panicFrom=shownPose;}}
 static Pose PanicPose(double t){double w=Math.Sin(t*22),v=Math.Sin(t*24+1.4);return new Pose{roll=8*w,yaw=8*v,headZ=10*v,headX=-8,axL=-15+38*w,axR=-15-38*w,azL=-35+15*v,azR=35-15*v,exL=25+18*w,exR=25-18*w,lxL=30*v,lxR=-30*v,lzL=10,lzR=-10,kxL=28+18*v,kxR=28-18*v,eye=1.38,mouth=1.5};}
 internal bool TestPanic(){var a=PanicPose(0);var b=PanicPose(.13);return Math.Abs(a.axL-b.axL)>1&&Math.Abs(a.axR-b.axR)>1&&Math.Abs(a.lxL-b.lxL)>1&&Math.Abs(a.lxR-b.lxR)>1;}

 Pose shownPose,riseFrom,fallFrom;bool shownSleeping,riseSleeping;double riseStart=-100,fallStart=-100;
 internal bool Rising{get{return Projecting&&age.Elapsed.TotalSeconds-riseStart<1.15;}}
 internal void BeginProjection(bool animate){riseFrom=animate?shownPose:null;riseSleeping=shownSleeping;riseStart=animate?age.Elapsed.TotalSeconds:-100;Projecting=true;}
 internal void EndProjection(bool animate){fallFrom=animate?shownPose:null;fallStart=animate?age.Elapsed.TotalSeconds:-100;Projecting=false;}
 static double Mix(double a,double b,double u){return a+(b-a)*u;}
 static double Angle(double a,double b,double u){double d=((b-a+180)%360+360)%360-180;return a+d*u;}
 static Pose Blend(Pose a,Pose b,double u){return new Pose{
 pitch=Angle(a.pitch,b.pitch,u),yaw=Angle(a.yaw,b.yaw,u),roll=Angle(a.roll,b.roll,u),bob=Mix(a.bob,b.bob,u),
 headX=Mix(a.headX,b.headX,u),headY=Mix(a.headY,b.headY,u),headZ=Mix(a.headZ,b.headZ,u),
 axL=Mix(a.axL,b.axL,u),axR=Mix(a.axR,b.axR,u),azL=Mix(a.azL,b.azL,u),azR=Mix(a.azR,b.azR,u),
 exL=Mix(a.exL,b.exL,u),exR=Mix(a.exR,b.exR,u),lxL=Mix(a.lxL,b.lxL,u),lxR=Mix(a.lxR,b.lxR,u),
 lzL=Mix(a.lzL,b.lzL,u),lzR=Mix(a.lzR,b.lzR,u),kxL=Mix(a.kxL,b.kxL,u),kxR=Mix(a.kxR,b.kxR,u),
 eye=Mix(a.eye,b.eye,u),mouth=Mix(a.mouth,b.mouth,u)};}
 internal bool TestIdleCadence(){double t=idleEpoch;return IdleAt(t+9.9)==IdleAt(t)&&IdleAt(t+10.1)==(IdleAt(t)+1)%100&&IdleAt(t+20.1)==(IdleAt(t)+2)%100;}
 internal bool TestRise(){var a=Motion(0,false,15,0,1,0,0);var b=new Pose{eye=1.45};var z=Blend(a,b,0);var m=Blend(a,b,.5);var e=Blend(a,b,1);return Math.Abs(z.pitch-a.pitch)<.001&&Math.Abs(m.pitch-a.pitch)>1&&Math.Abs(e.pitch%360)<.001&&Math.Abs(e.roll%360)<.001&&Math.Abs(e.eye-1.45)<.001&&Math.Abs(e.kxR)<.001;} public double WalkPhase,Facing=1,Heading;
 readonly Stopwatch age=Stopwatch.StartNew(); int travel,idleStart;double idleEpoch; 
 internal int TravelMode{get{return travel%10;}}
 internal int TravelVariant{get{return travel;}}
 internal int IdleVariant{get{return IdleAt(age.Elapsed.TotalSeconds);}}
 int IdleAt(double time){return (idleStart+(int)Math.Max(0,Math.Floor((time-idleEpoch)/10.0)))%100;}
 internal void StartTravel(int variant){travel=((variant%100)+100)%100;Walking=true;}
 internal void EndTravel(){if(Walking){double now=age.Elapsed.TotalSeconds;idleStart=(IdleAt(now)+1)%100;idleEpoch=now;}Walking=false;Heading=0;}
 readonly Viewport3D viewport=new Viewport3D();
 readonly Model3DGroup scene=new Model3DGroup();
 readonly Joint torso=new Joint(0,0,0),head=new Joint(0,.57,0),antenna=new Joint(0,.40,0),leftArm=new Joint(-.44,.10,0),rightArm=new Joint(.44,.10,0),leftLeg=new Joint(-.17,-.41,0),rightLeg=new Joint(.17,-.41,0);
 readonly Joint leftElbow=new Joint(0,-.25,0),rightElbow=new Joint(0,-.25,0),leftKnee=new Joint(0,-.25,0),rightKnee=new Joint(0,-.25,0);
 readonly ScaleTransform3D leftEyeScale=new ScaleTransform3D(1,1,1),rightEyeScale=new ScaleTransform3D(1,1,1),mouthScale=new ScaleTransform3D(1,1,1);
 readonly TranslateTransform3D rootBob=new TranslateTransform3D(),leftLift=new TranslateTransform3D(),rightLift=new TranslateTransform3D();
 readonly Model3DGroup wings=new Model3DGroup(),propGroup=new Model3DGroup(); int lastProp=-1;
 static readonly MeshGeometry3D ball=SphereMesh(36,24);
 static readonly Material White=MakeMat(Color.FromRgb(230,239,249),Color.FromRgb(255,255,255),90),
 Dark=MakeMat(Color.FromRgb(16,23,36),Color.FromRgb(93,117,145),70),
 Blue=MakeMat(Color.FromRgb(30,126,224),Color.FromRgb(180,229,255),80),
 Cyan=MakeMat(Color.FromRgb(155,244,255),Color.FromRgb(255,255,255),50,true),
 JointMat=MakeMat(Color.FromRgb(44,53,69),Color.FromRgb(130,152,179),30);
 readonly FX fx; readonly ApprovedRigAsset asset; double lastAssetFrame=-1;bool lastFxProject,lastFxFeedback;
 sealed class Joint {
  internal readonly Model3DGroup G=new Model3DGroup();
  internal readonly AxisAngleRotation3D X=new AxisAngleRotation3D(new Vector3D(1,0,0),0),Y=new AxisAngleRotation3D(new Vector3D(0,1,0),0),Z=new AxisAngleRotation3D(new Vector3D(0,0,1),0);
  internal readonly Transform3DGroup T=new Transform3DGroup();
  internal Joint(double x,double y,double z){T.Children.Add(new RotateTransform3D(X));T.Children.Add(new RotateTransform3D(Y));T.Children.Add(new RotateTransform3D(Z));T.Children.Add(new TranslateTransform3D(x,y,z));G.Transform=T;}
  internal void Set(double x,double y,double z){X.Angle=x;Y.Angle=y;Z.Angle=z;}
 }
 static Material MakeMat(Color color,Color spec,double power,bool emissive=false){var m=new MaterialGroup();m.Children.Add(new DiffuseMaterial(new SolidColorBrush(color)));m.Children.Add(new SpecularMaterial(new SolidColorBrush(spec),power));if(emissive)m.Children.Add(new EmissiveMaterial(new SolidColorBrush(Color.FromRgb(40,160,220))));m.Freeze();return m;}
 static MeshGeometry3D SphereMesh(int rings,int slices){
  var m=new MeshGeometry3D();for(int i=0;i<=rings;i++){double p=Math.PI*i/rings;for(int j=0;j<=slices;j++){double a=2*Math.PI*j/slices;var n=new Vector3D(Math.Sin(p)*Math.Cos(a),Math.Cos(p),Math.Sin(p)*Math.Sin(a));m.Positions.Add(new Point3D(n.X,n.Y,n.Z));m.Normals.Add(n);m.TextureCoordinates.Add(new Point((double)j/slices,(double)i/rings));}}
  for(int i=0;i<rings;i++)for(int j=0;j<slices;j++){int a=i*(slices+1)+j,b=a+slices+1;m.TriangleIndices.Add(a);m.TriangleIndices.Add(b);m.TriangleIndices.Add(a+1);m.TriangleIndices.Add(a+1);m.TriangleIndices.Add(b);m.TriangleIndices.Add(b+1);}m.Freeze();return m;
 }
 static GeometryModel3D Ell(Model3DGroup p,Material mat,double x,double y,double z,double a,double b,double c){var m=new GeometryModel3D(ball,mat){BackMaterial=mat};var tr=new Transform3DGroup();tr.Children.Add(new ScaleTransform3D(a,b,c));tr.Children.Add(new TranslateTransform3D(x,y,z));m.Transform=tr;p.Children.Add(m);return m;}
 static Model3DGroup Eye(Model3DGroup parent,double x,ScaleTransform3D scaler){var g=new Model3DGroup();Ell(g,Cyan,0,0,0,.052,.085,.025);var t=new Transform3DGroup();t.Children.Add(scaler);t.Children.Add(new TranslateTransform3D(x,.032,.404));g.Transform=t;parent.Children.Add(g);return g;}
 public Mascot(){
  Width=200;Height=200;Background=Brushes.Transparent;ClipToBounds=false;
  var camera=new OrthographicCamera(new Point3D(0,-.04,5.3),new Vector3D(0,0,-1),new Vector3D(0,1,0),3.0476190476);viewport.Camera=camera;viewport.IsHitTestVisible=false;viewport.ClipToBounds=false;RenderOptions.SetEdgeMode(viewport,EdgeMode.Unspecified);RenderOptions.SetBitmapScalingMode(viewport,BitmapScalingMode.HighQuality);viewport.CacheMode=new BitmapCache(1.25){EnableClearType=false,SnapsToDevicePixels=false};
  scene.Children.Add(new AmbientLight(Color.FromRgb(58,68,90)));scene.Children.Add(new DirectionalLight(Color.FromRgb(216,213,207),new Vector3D(-.52,-.82,-1)));scene.Children.Add(new DirectionalLight(Color.FromRgb(104,142,189),new Vector3D(.85,.1,-.7)));scene.Children.Add(new DirectionalLight(Color.FromRgb(81,112,166),new Vector3D(0,.2,1)));
  torso.T.Children.Add(rootBob);scene.Children.Add(torso.G);
  Ell(torso.G,White,0,-.12,0,.34,.38,.24);Ell(torso.G,Blue,0,-.08,.222,.14,.115,.035);Ell(torso.G,Cyan,0,-.08,.256,.045,.045,.016);Ell(torso.G,JointMat,0,.28,0,.15,.15,.14);Ell(torso.G,Dark,0,-.40,0,.24,.12,.19);
  torso.G.Children.Add(head.G);Ell(head.G,White,0,0,0,.57,.44,.35);Ell(head.G,Dark,0,-.015,.242,.445,.302,.163);Ell(head.G,Blue,-.54,-.015,0,.078,.14,.11);Ell(head.G,Blue,.54,-.015,0,.078,.14,.11);
  Eye(head.G,-.166,leftEyeScale);Eye(head.G,.166,rightEyeScale);
  var mouth=new Model3DGroup();Ell(mouth,Cyan,0,0,0,.072,.018,.018);var mt=new Transform3DGroup();mt.Children.Add(mouthScale);mt.Children.Add(new TranslateTransform3D(0,-.126,.397));mouth.Transform=mt;head.G.Children.Add(mouth);
  head.G.Children.Add(antenna.G);Ell(antenna.G,Blue,0,.075,0,.025,.095,.025);Ell(antenna.G,Cyan,0,.173,0,.051,.051,.051);
  torso.G.Children.Add(leftArm.G);torso.G.Children.Add(rightArm.G);MakeArm(leftArm,leftElbow);MakeArm(rightArm,rightElbow);
  torso.G.Children.Add(leftLeg.G);torso.G.Children.Add(rightLeg.G);leftLeg.T.Children.Add(leftLift);rightLeg.T.Children.Add(rightLift);MakeLeg(leftLeg,leftKnee);MakeLeg(rightLeg,rightKnee);
  // Actual mesh wings and small 3D props; the overlay carries only particles and captions.
  torso.G.Children.Add(wings);torso.G.Children.Add(propGroup);
  asset=new ApprovedRigAsset(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,@"Robot3D\Assets\Models\PiousRig.pmb"));
  scene.Children.Remove(torso.G);scene.Children.Add(asset.Group);scene.Children.Add(wings);scene.Children.Add(propGroup);
  viewport.Children.Add(new ModelVisual3D{Content=scene});Children.Add(viewport);
  fx=new FX(this){IsHitTestVisible=false,Width=120,Height=120,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};Children.Add(fx);
  Tick();
 }
 static void MakeArm(Joint upper,Joint elbow){Ell(upper.G,JointMat,0,0,0,.106,.104,.105);Ell(upper.G,White,0,-.125,0,.112,.16,.115);upper.G.Children.Add(elbow.G);Ell(elbow.G,JointMat,0,0,0,.087,.085,.088);Ell(elbow.G,White,0,-.12,0,.105,.15,.102);Ell(elbow.G,Blue,0,-.23,0,.095,.085,.095);Ell(elbow.G,White,0,-.275,0,.09,.095,.09);}
 static void MakeLeg(Joint upper,Joint knee){Ell(upper.G,JointMat,0,0,0,.105,.095,.105);Ell(upper.G,White,0,-.127,0,.13,.16,.13);upper.G.Children.Add(knee.G);Ell(knee.G,JointMat,0,0,0,.10,.10,.10);Ell(knee.G,White,0,-.125,0,.128,.15,.128);Ell(knee.G,Blue,0,-.254,.052,.133,.055,.19);Ell(knee.G,White,0,-.216,.052,.13,.08,.19);}
 sealed class Pose {
  internal double axL,axR,azL,azR,exL,exR,lxL,lxR,lzL,lzR,kxL,kxR,liftL,liftR,yaw,pitch,roll,bob,headX,headY,headZ,eye=1,mouth=1,antenna;
 }
 static Pose Motion(int mode,bool walking,double time,double phase,double facing,double heading,int variant){
  var p=new Pose();double v=1+variant*.06,s=Math.Sin(time*2.2*v),c=Math.Cos(time*2.2*v),step=Math.Sin(phase),shift=Math.Sin(time*1.1*v);p.antenna=3*shift;p.yaw=7*shift;
  if(walking){
   switch(mode){
    case 0:p.axL=23*step;p.axR=-23*step;p.lxL=-25*step;p.lxR=25*step;p.kxL=15*Math.Max(0,step);p.kxR=15*Math.Max(0,-step);p.liftL=.04*Math.Max(0,step);p.liftR=.04*Math.Max(0,-step);p.bob=.025*Math.Abs(step);p.pitch=8;p.yaw=22*facing;p.roll=-5*facing;break;
    case 1:p.roll=-64*facing;p.yaw=16*facing;p.axL=50*s;p.axR=-50*s;p.exL=24;p.exR=24;p.lxL=p.lxR=14;p.kxL=p.kxR=16;p.bob=.02*c;p.eye=.83;break;
    case 2:p.azL=-65;p.azR=65;p.exL=12;p.exR=12;p.lxL=p.lxR=28;p.kxL=p.kxR=45;p.roll=Math.Max(-28,Math.Min(28,heading+90));p.yaw=16*facing;p.bob=.045*s;break;
    case 3:p.azL=-18;p.azR=18;p.lxL=p.lxR=8;p.kxL=p.kxR=18;p.roll=Math.Max(-80,Math.Min(80,heading+90));p.yaw=12*facing;p.eye=1.2;p.mouth=1.4;break;
    case 4:p.azL=-115;p.azR=30;p.exL=20;p.lxL=22;p.lxR=-25;p.kxL=40;p.kxR=30;p.roll=15*c;p.yaw=18*facing;break;
    case 5:p.yaw=(time*90)%360;p.azL=-45;p.azR=45;p.lxL=p.lxR=15;p.kxL=p.kxR=24;p.bob=.03*c;break;
    case 6:p.azL=-25;p.azR=25;p.lxL=p.lxR=16;p.kxL=p.kxR=35;p.pitch=-8;p.roll=7*s;break;
    case 7:p.azL=-20;p.azR=20;p.lxL=p.lxR=12;p.kxL=p.kxR=23;p.roll=Math.Max(-65,Math.Min(65,heading+90));p.yaw=28*facing;p.eye=1.2;break;
    case 8:p.azL=-32;p.azR=32;p.lxL=-12;p.lxR=12;p.kxL=25;p.kxR=38;p.roll=9*s;p.yaw=25*facing;break;
    default:p.yaw=(time*62)%360;p.azL=-40;p.azR=40;p.lxL=p.lxR=18;p.kxL=p.kxR=35;p.bob=.03*s;break;
   }return p;
  }
  switch(mode){
   case 0:p.pitch=180*Math.Sin(time*2*Math.PI/(111.0+variant*7));p.yaw=180*Math.Sin(time*2*Math.PI/(149.0+variant*9));p.roll=-78+180*Math.Sin(time*2*Math.PI/(173.0+variant*11));p.lxL=20;p.lxR=-15;p.lzL=20;p.lzR=-20;p.kxL=35;p.kxR=55;p.exL=35;p.exR=20;p.eye=.07;p.mouth=.45;p.bob=.013*c;p.antenna=0;break;
   case 1:p.axL=-50;p.axR=-50;p.azL=12;p.azR=-12;p.exL=45;p.exR=45;p.lxL=p.lxR=-35;p.kxL=p.kxR=65;p.headX=13;p.headY=7*s;p.eye=.82;p.mouth=.55;break;
   case 2:p.axL=-30;p.exL=50;p.axR=-50-16*s;p.exR=52+30*s;p.lxL=p.lxR=-28;p.kxL=p.kxR=62;p.headX=7;p.mouth=.6+.7*Math.Abs(s);break;
   case 3:p.axL=-18;p.axR=-56-8*s;p.exR=68+13*s;p.headX=-14;p.lxL=p.lxR=-20;p.kxL=p.kxR=50;p.mouth=.8;break;
   case 4:p.azL=35+40*s;p.azR=-35+40*c;p.lxL=20*c;p.lxR=-20*c;p.kxL=15*Math.Max(0,s);p.kxR=15*Math.Max(0,-s);p.roll=8*s;p.bob=.04*Math.Abs(c);p.mouth=1.2;break;
   case 5:p.axL=p.axR=-17;p.azL=-12;p.azR=12;p.exL=58+48*s;p.exR=58+48*s;p.lxL=p.lxR=-12;p.kxL=p.kxR=18;p.bob=.03*c;p.eye=.72;p.mouth=.55;break;
   case 6:p.lzL=42;p.lzR=-42;p.lxL=p.lxR=-36;p.kxL=p.kxR=72;p.azL=-25;p.azR=25;p.exL=p.exR=28;p.eye=.1;p.mouth=.65;p.bob=.018*c;break;
   case 7:p.azL=-108+24*s;p.exL=35+20*c;p.headZ=9;p.eye=1.1;p.mouth=1.1;break;
   case 8:p.axL=-46+21*s;p.axR=-46-21*s;p.exL=50;p.exR=50;p.headY=11*s;p.eye=1.18;break;
   case 9:p.axL=-40;p.exL=52;p.axR=-50+12*s;p.exR=40+25*c;p.headX=15;p.eye=.65;break;
   case 10:p.axL=p.axR=-58;p.exL=42+10*s;p.exR=42-10*s;p.lxL=p.lxR=-35;p.kxL=p.kxR=65;p.headX=13;p.mouth=.55;break;
   case 11:p.axR=-58;p.exR=70;p.headY=20*s;p.headX=-18;p.eye=1.18;break;
   case 12:p.yaw=(time*62)%360;p.azL=-25;p.azR=25;p.mouth=1.2;break;
   case 13:p.headZ=8*s;p.roll=3*s;p.eye=.68;p.antenna=9*s;break;
   case 14:p.azL=-100;p.azR=100;p.exL=p.exR=10;p.lxL=p.lxR=-5;p.kxL=p.kxR=8;p.bob=.035*Math.Max(0,s);p.headX=-8;break;
   case 15:p.axR=-55;p.exR=70+20*s;p.headY=-9;p.mouth=.55;break;
   case 16:p.axL=-42;p.axR=-48;p.exL=26;p.exR=30;p.roll=8*s;p.bob=.025*c;break;
   case 17:p.axL=-35;p.exL=43;p.axR=-46;p.exR=36+15*s;p.lxL=p.lxR=-25;p.kxL=p.kxR=55;p.headX=15;break;
   case 18:p.axL=p.axR=-55;p.exL=55+9*s;p.exR=55-9*s;p.lxL=p.lxR=-30;p.kxL=p.kxR=65;p.headX=10;p.eye=.82;break;
   case 19:p.headY=15*s;p.eye=1.25;p.mouth=1.2;p.antenna=12*s;break;
   case 20:p.axL=-25;p.axR=-48;p.exR=85;p.headZ=10*s;p.mouth=1.45;p.eye=1.1;p.azL=-20;break;
   case 21:p.axR=-70;p.exR=77;p.headX=-12;p.lxL=p.lxR=-38;p.kxL=p.kxR=65;p.eye=.83;p.mouth=.65;break;
   case 22:p.axL=-35+44*s;p.axR=-35+44*s;p.exL=p.exR=35;p.roll=14*s;p.lxL=-15;p.lxR=20;p.kxL=20;p.kxR=25;p.eye=1.2;break;
   case 23:p.axL=18*s;p.axR=-18*s;p.lxR=35*Math.Max(0,s);p.kxR=20*Math.Max(0,-s);p.lxL=-10;p.roll=6*s;p.bob=.02*c;break;
   default:p.axL=p.axR=-45;p.exL=p.exR=60;p.headZ=7*s;p.lxL=p.lxR=-32;p.kxL=p.kxR=60;p.eye=.88;break;
  }return p;
 }
 internal void ShowTopFeedback(bool enabled){fx.TopSince=age.Elapsed.TotalSeconds;fx.TopState=enabled;fx.InvalidateVisual();}
 internal Point ProjectionHeart(){return asset.HeartScreen(200,3.0476190476);}
 internal Point[] ProjectionEyes(){return asset.EyeScreen(200,3.0476190476);}
 internal void Tick(){double t=age.Elapsed.TotalSeconds;int id=Walking?travel:IdleAt(t);Frame(id,Walking,t);bool feedback=t-fx.TopSince<1.0;if(!Projecting||Projecting!=lastFxProject||feedback||lastFxFeedback)fx.InvalidateVisual();lastFxProject=Projecting;lastFxFeedback=feedback;}
 void Frame(int id,bool walk,double t){
  int mode=walk?id%10:id%25,variant=walk?id/10:id/25;var p=Projecting?new Pose{eye=1.45,mouth=.8,headY=-18+8*Math.Sin(t*.8),headX=8+4*Math.Sin(t*.9),headZ=-2+2*Math.Sin(t*.6)}:Motion(mode,walk,t,WalkPhase,Facing,Heading,variant);bool rising=Projecting&&riseFrom!=null&&t-riseStart<1.15;
  bool sleeping=!walk&&mode==0&&!Projecting;
  if(rising){double u=Math.Max(0,Math.Min(1,(t-riseStart)/1.15));u=u*u*(3-2*u);p=Blend(riseFrom,p,u);sleeping=riseSleeping;}
  if(!Projecting&&fallFrom!=null&&t-fallStart<1.2){double u=Math.Max(0,Math.Min(1,(t-fallStart)/1.2));p=Blend(fallFrom,p,u*u*(3-2*u));}
  bool panicking=!Projecting&&t<panicUntil;
  if(panicking){var scare=PanicPose(t-panicStart);double u=Math.Min(1,(t-panicStart)/.18);p=panicFrom!=null?Blend(panicFrom,scare,u*u*(3-2*u)):scare;sleeping=false;mode=19;walk=false;}
  else if(!Projecting&&t<panicUntil+.36){if(panicRelease<panicUntil){panicRelease=panicUntil;panicFrom=shownPose;}double u=Math.Max(0,Math.Min(1,(t-panicRelease)/.36));if(panicFrom!=null)p=Blend(panicFrom,p,u*u*(3-2*u));sleeping=false;}
  if(Projecting){mode=19;walk=false;}
  torso.Set(p.pitch,p.yaw,p.roll);rootBob.OffsetY=p.bob;head.Set(p.headX,p.headY,p.headZ);antenna.Set(0,0,p.antenna);
  leftArm.Set(p.axL,0,p.azL);rightArm.Set(p.axR,0,p.azR);leftElbow.Set(p.exL,0,0);rightElbow.Set(p.exR,0,0);
  leftLeg.Set(p.lxL,0,p.lzL);rightLeg.Set(p.lxR,0,p.lzR);leftKnee.Set(p.kxL,0,0);rightKnee.Set(p.kxR,0,0);leftLift.OffsetY=p.liftL;rightLift.OffsetY=p.liftR;
  double blink=(Projecting||panicking)?1:t%5.2>5.0?Math.Max(.12,Math.Abs(t%5.2-5.1)/.1):1;leftEyeScale.ScaleY=rightEyeScale.ScaleY=p.eye*blink;
  bool smile=panicking||Speaking||(!walk&&!Projecting&&(mode==20||mode==7||mode==22||t%17<1.8));
  if(lastAssetFrame<0||t<lastAssetFrame||t-lastAssetFrame>=1.0/(Projecting&&!rising?32.0:45.0)){asset.Apply(p.pitch,p.yaw,p.roll,p.bob,p.headX,p.headY,p.headZ,p.axL,p.axR,p.azL,p.azR,p.exL,p.exR,p.lxL,p.lxR,p.lzL,p.lzR,p.kxL,p.kxR,p.eye*blink,smile,Projecting,sleeping);shownPose=p;shownSleeping=sleeping;lastAssetFrame=t;}mouthScale.ScaleY=p.mouth;mouthScale.ScaleX=p.mouth>1.3?.7:1;
  int prop=walk?100+mode:mode;if(prop!=lastProp){lastProp=prop;UpdateProps(mode,walk);}
  fx.Mode=mode;fx.Variant=variant;fx.Walk=walk;fx.T=t;fx.Project=Projecting;
 }
 void UpdateProps(int mode,bool walk){
  wings.Children.Clear();propGroup.Children.Clear();
  if(walk&&mode==2){Ell(wings,White,-.57,.04,-.18,.48,.23,.08);Ell(wings,White,.57,.04,-.18,.48,.23,.08);Ell(wings,Blue,-.72,.05,-.16,.29,.105,.075);Ell(wings,Blue,.72,.05,-.16,.29,.105,.075);}
  if(walk&&(mode==6||mode==8))Ell(propGroup,Blue,0,-1.01,0,.51,.04,.25);
  if(!walk&&(mode==1||mode==10)){Ell(propGroup,Blue,0,-.25,.48,.34,.035,.18);Ell(propGroup,White,0,-.09,.49,.31,.18,.022);}
  if(!walk&&(mode==3||mode==21)){Ell(propGroup,White,.22,-.13,.44,.095,.2,.085);Ell(propGroup,Blue,.22,.052,.44,.097,.044,.09);}
  if(!walk&&mode==5){Ell(propGroup,Dark,0,-.12,.5,.46,.037,.037);Ell(propGroup,Blue,-.4,-.12,.5,.09,.11,.09);Ell(propGroup,Blue,.4,-.12,.5,.09,.11,.09);}
  if(!walk&&mode==23)Ell(propGroup,White,.3,-.87,.2,.14,.14,.14);
 }
 internal void SaveSleepRotation(string folder){
  int clipped=0;
  for(int i=0;i<=24;i++){
   double t=i*7.5;var rot=Motion(0,false,t,0,1,0,0);lastAssetFrame=-1;Frame(0,false,t);fx.InvalidateVisual();UpdateLayout();
   var bmp=new RenderTargetBitmap(200,200,96,96,PixelFormats.Pbgra32);bmp.Render(this);byte[] px=new byte[200*200*4];bmp.CopyPixels(px,800,0);
   int x0=200,y0=200,x1=-1,y1=-1,count=0;for(int y=0;y<200;y++)for(int x=0;x<200;x++)if(px[(y*200+x)*4+3]>20){count++;x0=Math.Min(x0,x);y0=Math.Min(y0,y);x1=Math.Max(x1,x);y1=Math.Max(y1,y);}
   bool cut=count==0||x0<3||y0<3||x1>196||y1>196;if(cut)clipped++;
   System.IO.File.AppendAllText(System.IO.Path.Combine(folder,"sleep-report.txt"),"sleep seconds="+t+" XYZ="+Math.Round(rot.pitch,1)+","+Math.Round(rot.yaw,1)+","+Math.Round(rot.roll,1)+" alpha="+count+" bounds="+x0+","+y0+","+x1+","+y1+" clipped="+cut+Environment.NewLine);
  }
  System.IO.File.AppendAllText(System.IO.Path.Combine(folder,"sleep-report.txt"),"SLEEP_ROTATION XYZ continuous multi-axis | 25 samples | CLIPPED "+clipped+Environment.NewLine);
 }
 internal void SavePoseTest(string folder){
  int clipped=0,checkedCount=0;int[] idle={0,1,4,6,7,10,12,14,20,22,23};int[] moving={0,1,2,3,4,5,6,7,8,9};
  foreach(bool walk in new[]{false,true})foreach(int id in (walk?moving:idle)) {
   Frame(id,walk,1.75+id*.13);fx.InvalidateVisual();UpdateLayout();
   var bmp=new RenderTargetBitmap(200,200,96,96,PixelFormats.Pbgra32);bmp.Render(this);byte[] px=new byte[200*200*4];bmp.CopyPixels(px,800,0);
   int minX=200,minY=200,maxX=-1,maxY=-1,count=0;
   for(int y=0;y<200;y++)for(int x=0;x<200;x++)if(px[(y*200+x)*4+3]>20){count++;minX=Math.Min(x,minX);minY=Math.Min(y,minY);maxX=Math.Max(x,maxX);maxY=Math.Max(y,maxY);}
   bool clip=count==0||minX<3||minY<3||maxX>196||maxY>196;if(clip)clipped++;checkedCount++;
   string name=(walk?"travel-":"idle-")+id.ToString("00"); if(id==0||id==1||id==3||id==5||id==6||id==12||clip){var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(bmp));using(var f=System.IO.File.Create(System.IO.Path.Combine(folder,name+".png")))enc.Save(f);}
   System.IO.File.AppendAllText(System.IO.Path.Combine(folder,"pose-report.txt"),name+" alpha="+count+" bounds="+minX+","+minY+","+maxX+","+maxY+" clipped="+clip+Environment.NewLine);
  }
  System.IO.File.AppendAllText(System.IO.Path.Combine(folder,"pose-report.txt"),"POSE_TEST "+checkedCount+" CLIPPED "+clipped+" BONES "+asset.BoneCount+" MESHES "+asset.MeshCount+Environment.NewLine);
 }
 internal bool TestAllFrames(){try{for(int i=0;i<100;i++){Frame(i,false,1.7+i*.2);fx.ValidateDrawing();Frame(i,true,1.2+i*.17);fx.ValidateDrawing();}bool fixedIdle=IdleAt(idleEpoch+9.9)==idleStart&&IdleAt(idleEpoch+10.1)==(idleStart+1)%100;Tick();UpdateLayout();var bmp=new RenderTargetBitmap(200,200,96,96,PixelFormats.Pbgra32);bmp.Render(this);byte[] pixels=new byte[200*200*4];bmp.CopyPixels(pixels,800,0);return fixedIdle&&pixels.Where((b,j)=>j%4==3&&b>20).Count()>1000;}catch{return false;}}
 sealed class FX:FrameworkElement {
  readonly Mascot owner;public int Mode,Variant;public bool Walk,Project,TopState;public double T,TopSince=-100;
  public FX(Mascot m){owner=m;}
  static Brush C(byte r,byte g,byte b,byte a=255){return new SolidColorBrush(Color.FromArgb(a,r,g,b));}
  static void Text(DrawingContext d,string t,double s,Point p,Brush b){d.DrawText(new FormattedText(t,System.Globalization.CultureInfo.InvariantCulture,FlowDirection.LeftToRight,new Typeface("Segoe UI"),s,b),p);}
  internal void ValidateDrawing(){var v=new DrawingVisual();using(var d=v.RenderOpen()){OnRender(d);}}
  protected override void OnRender(DrawingContext d){
   Brush cyan=C(107,227,255,200),violet=C(147,139,255,190),pink=C(255,91,142,220);double s=Math.Sin(T*3);double pulse=.5+.5*Math.Sin(T*19);
   if(Walk&&Mode==3){d.PushTransform(new RotateTransform(Math.Max(-80,Math.Min(80,owner.Heading+90)),60,60));for(int i=0;i<2;i++){double x=i==0?45:75;double len=12+9*pulse;var flame=new StreamGeometry();using(var f=flame.Open()){f.BeginFigure(new Point(x-8,97),true,true);f.LineTo(new Point(x+8,97),true,false);f.QuadraticBezierTo(new Point(x+2,97+len*.7),new Point(x,Math.Min(119,97+len)),true,false);}d.DrawGeometry(new LinearGradientBrush(Color.FromArgb(255,255,246,145),Color.FromArgb(200,255,59,20),90),null,flame);d.DrawEllipse(C(255,241,140,120),null,new Point(x,100),8,6);}d.Pop();}
   if(Walk&&Mode==1){for(int i=0;i<3;i++){double y=96+5*i;var g=new StreamGeometry();using(var f=g.Open()){f.BeginFigure(new Point(0,y),false,false);for(int k=1;k<=4;k++)f.QuadraticBezierTo(new Point(30*k-15,y+5*Math.Sin(T*2+k)),new Point(30*k,y),true,false);}d.DrawGeometry(null,new Pen(C(65,184,244,160),2),g);}for(int i=0;i<5;i++)d.DrawEllipse(null,new Pen(cyan,1),new Point(9+i*24,98-(T*18+i*13)%70),3,3);}
   if(Walk&&(Mode==4||Mode==7||Mode==9)){if(Mode==4)d.DrawLine(new Pen(cyan,1.3),new Point(60,43),new Point(owner.Facing>0?116:4,2));for(int i=0;i<7;i++){double a=T*2+i*2*Math.PI/7;d.DrawEllipse(i%2==0?cyan:violet,null,new Point(60+49*Math.Cos(a),60+45*Math.Sin(a)),1.8,1.8);}}
   if(!Walk&&Mode==0){Text(d,"z",12, new Point(83,21+3*s),cyan);Text(d,"Z",17,new Point(96,6+3*s),cyan);}
   if(!Walk&&Mode==2){d.DrawEllipse(C(116,150,203),null,new Point(59,88),21,6);for(int i=0;i<4;i++)d.DrawEllipse(C((byte)(220-i*20),(byte)(124+i*24),71),null,new Point(45+9*i,84),4,3);}
   if(!Walk&&Mode==20){for(int i=0;i<3;i++){d.PushTransform(new TranslateTransform(85+i*7,65-(T*10+i*13)%37));d.DrawGeometry(pink,null,Geometry.Parse("M 0,4 C -9,-5 -8,-12 0,-7 C 8,-12 9,-5 0,4 Z"));d.Pop();}if(Variant==2)Text(d,"I love you",8,new Point(73,8),pink);if(Variant==1)Text(d,"muah!",9,new Point(82,9),pink);}
   if(!Walk&&(Mode==4||Mode==8||Mode==12)){for(int i=0;i<3;i++){double a=T*2+i*2.1;d.DrawEllipse(i%2==0?cyan:pink,null,new Point(60+43*Math.Cos(a),50+39*Math.Sin(a)),3,3);}}
   if(!Walk&&Mode==22){d.DrawLine(new Pen(C(229,185,112),5),new Point(85,70),new Point(95+9*s,101));d.DrawEllipse(C(211,61,72),null,new Point(19+23*Math.Abs(s),94),4,4);}
   if(!Project&&!Walk&&Mode==19){d.DrawGeometry(C(84,211,255,75),null,Geometry.Parse("M 73,37 L 117,18 L 117,62 Z"));}
   double feedback=T-TopSince;
   if(feedback>=0&&feedback<.85){
    double q=feedback/.85,rad=18+40*q;byte a=(byte)(220*(1-q));Brush pulseBrush=TopState?C(80,245,225,a):C(232,147,255,a);
    d.DrawEllipse(null,new Pen(pulseBrush,2.3*(1-q)+.5),new Point(60,57),rad,rad*.89);
    for(int i=0;i<10;i++){double ang=i*Math.PI*2/10+feedback*1.8;double rr=27+30*q;d.DrawEllipse(pulseBrush,null,new Point(60+rr*Math.Cos(ang),57+rr*Math.Sin(ang)),1.6*(1-q)+.3,1.6*(1-q)+.3);}
    Text(d,TopState?"TOP ON":"TOP OFF",10,new Point(37,106),pulseBrush);
   }
  }
 }
}



