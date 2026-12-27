using System;
using System.Runtime.InteropServices;
using UnityEngine;
public static class MoonPad {
 [DllImport("ironmeat_input", CallingConvention=CallingConvention.Cdecl)]
 static extern void ironmeat_input_snapshot(IntPtr p);
 static readonly IntPtr buf=Marshal.AllocHGlobal(160);
 static readonly float[] a=new float[8];
 static readonly int[] mask={256,0,1024,512,16,32,64,128,512,1,2,4,8,4096,8192,16384,32768};
 static bool trace=Environment.GetEnvironmentVariable("MOMODORAMF_TRACE")=="1";
 static bool diag=Environment.GetEnvironmentVariable("MOMODORAMF_DIAG")=="1";
 static bool diag2=Environment.GetEnvironmentVariable("MOMODORAMF_DIAG2")=="1";
 static bool diag3=Environment.GetEnvironmentVariable("MOMODORAMF_DIAG3")=="1";
 static bool diag4=Environment.GetEnvironmentVariable("MOMODORAMF_DIAG4")=="1";
 static bool optGpu=Environment.GetEnvironmentVariable("MOMODORAMF_OPT_GPU")!="0";
 static bool optPhys=Environment.GetEnvironmentVariable("MOMODORAMF_OPT_PHYS")!="0";
 static bool diagDone,diag2Done,diag3Done,diag4Done;
 static float diagAt,diag2At,diag3At,diag4At;
 static float lastPhysSync=-1f;
 static int frame=-1,state;
 static float next;
 static bool attached;
 static int tmpFrame=-1;
 static int lastSceneCount=-1;
 static Camera mapCam;
 static int mapTick;
 static int mapForceFrames;
 static bool camOptDone;
 static Component mapCtrlComp;
 static System.Reflection.FieldInfo mapActiveField;
 static Func<bool> isGlobalPausedFn;
 static readonly System.Collections.Generic.List<ParticleSystem> pausedPs=new System.Collections.Generic.List<ParticleSystem>(256);
 static int lastGlobalPaused=-1;
 static Array enumArr1,enumArr2;
 static int[] enumInts1,enumInts2;
 static readonly Collider[] obTmp=new Collider[64];
 static readonly Collider[][][] obRing=BuildObRing();
 static int obSlot;
 static Collider[][][] BuildObRing(){
  var r=new Collider[4][][];
  for(int s=0;s<4;s++){
   r[s]=new Collider[33][];
   for(int n=0;n<=32;n++)r[s][n]=new Collider[n];
  }
  return r;
 }
 public static Collider[] OverlapBoxFast(Vector3 center, Vector3 halfExtents, Quaternion orientation){
  if(optPhys){
   float ft=Time.fixedTime;
   if(ft!=lastPhysSync){lastPhysSync=ft;Physics.SyncTransforms();}
  }
  int n=Physics.OverlapBoxNonAlloc(center,halfExtents,obTmp,orientation);
  if(n<=0)return obRing[0][0];
  if(n<=32){
   int s=(obSlot++)&3;
   var dst=obRing[s][n];
   Array.Copy(obTmp,0,dst,0,n);
   return dst;
  }
  return Physics.OverlapBox(center,halfExtents,orientation);
 }
 public static bool HasLocalRot(Transform t){
  Quaternion q=t.localRotation;
  return (q.x*q.x+q.y*q.y+q.z*q.z)>1e-8f;
 }
 public static void RotateFast(Transform t, float x, float y, float z, Space sp){
  if(sp==Space.Self && x==0f && y==0f){
   if(z==0f)return;
   float h=z*0.00872664626f;
   float sz=Mathf.Sin(h),cz=Mathf.Cos(h);
   Quaternion q=t.localRotation;
   t.localRotation=new Quaternion(q.x*cz+q.y*sz,q.y*cz-q.x*sz,q.z*cz+q.w*sz,q.w*cz-q.z*sz);
   return;
  }
  t.Rotate(x,y,z,sp);
 }
 public static int GetEnumInt(Array arr, int idx){
  if(ReferenceEquals(arr,enumArr1))return enumInts1[idx];
  if(ReferenceEquals(arr,enumArr2))return enumInts2[idx];
  int len=arr.Length;
  var ints=new int[len];
  for(int i=0;i<len;i++)ints[i]=Convert.ToInt32(arr.GetValue(i));
  if(enumArr1==null){enumArr1=arr;enumInts1=ints;}
  else{enumArr2=arr;enumInts2=ints;}
  return ints[idx];
 }
 public static bool SkipTmpInternal(Canvas cv, float prevScaleY, bool legacyAnim){
  if(cv && !cv.enabled)return true;
  if(!legacyAnim && prevScaleY!=0f && ((Time.frameCount & 15)!=0))return true;
  return false;
 }
 struct GroupCull { public CanvasGroup[] chain; public CanvasRenderer[] crs; public MonoBehaviour[] mbs; public int lastVis; }
 static GroupCull[] cgCullList;
 static UnityEngine.UI.Graphic[] alphaCullList;
 static float[] rescanTimes;
 static int rescanIdx;
 public static void SetLocalRotZ(Transform t, float deg){
  float h=deg*0.00872664626f;
  t.localRotation=new Quaternion(0f,0f,Mathf.Sin(h),Mathf.Cos(h));
 }
 public static void RegisterParticlePause(MonoBehaviour pp, ParticleSystem ps){
  if(ps){
   pausedPs.Add(ps);
   if(lastGlobalPaused==1){var m=ps.main;m.simulationSpeed=0f;}
  }
  if(pp)pp.enabled=false;
 }
 static void SyncParticlePause(){
  if(isGlobalPausedFn==null || pausedPs.Count==0)return;
  int p=isGlobalPausedFn()?1:0;
  if(p==lastGlobalPaused)return;
  lastGlobalPaused=p;
  float spd=p==1?0f:1f;
  for(int i=pausedPs.Count-1;i>=0;i--){
   var ps=pausedPs[i];
   if(!ps){pausedPs.RemoveAt(i);continue;}
   var m=ps.main;m.simulationSpeed=spd;
  }
 }
 static readonly float[] loudLut=BuildLoudLut();
 static float[] BuildLoudLut(){
  var t=new float[257];
  double p=Math.Log(10.0)/Math.Log(4.0);
  for(int i=0;i<=256;i++)t[i]=(float)Math.Pow(i/256.0,p);
  return t;
 }
 public static float GetLoudness(float v){
  if(v<=0f)return 0f;
  if(v>=1f)return 1f;
  return loudLut[(int)(v*256f+0.5f)];
 }
 public static bool SkipTmpPreCull(){
  int fc=Time.frameCount;
  if(fc==tmpFrame)return true;
  tmpFrame=fc;
  return false;
 }
 static void InitGpuOpt(){
  if(!optGpu)return;
  if(isGlobalPausedFn==null){
   foreach(var a in AppDomain.CurrentDomain.GetAssemblies()){
    var ms=a.GetType("MainScr");
    if(ms!=null){
     var mi=ms.GetMethod("isGlobalPaused",System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Static);
     if(mi!=null)isGlobalPausedFn=(Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>),mi);
     break;
    }
   }
  }
  Camera outCam=null,daughterCam=null;
  foreach(var c in Camera.allCameras){
   if(!c)continue;
   if(c.name=="Camera Pixel Perfect")outCam=c;
   else if(c.name=="CamDaughter")daughterCam=c;
   else if(c.targetTexture && c.targetTexture.name=="MapRT")mapCam=c;
  }
  if(outCam){
   outCam.allowHDR=false;
   outCam.allowMSAA=false;
  }
  if(!camOptDone && outCam && daughterCam && daughterCam.targetTexture){
   var gb=daughterCam.GetComponent("GameBrightness") as MonoBehaviour;
   if(gb && gb.enabled){
    gb.enabled=false;
    camOptDone=true;
    Debug.Log("[MMF-OPT] Disabled GameBrightness extra 2-pass blit + disabled PixelPerfect HDR/MSAA");
   }
  }
  if(mapCam && mapCam.enabled){
   mapCam.enabled=false;
   mapForceFrames=4;
   Debug.Log("[MMF-OPT] Throttled MapRT camera (18k verts) to on-demand/low-rate");
  }
  if(mapCtrlComp==null){
   foreach(var mb in UnityEngine.Object.FindObjectsOfType<MonoBehaviour>()){
    if(mb && mb.GetType().Name=="MapController"){
     mapCtrlComp=mb;
     mapActiveField=mb.GetType().GetField("m_mapActive",System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
     break;
    }
   }
  }
  // Disable giant offscreen letterbox bars on Main / Canvas HUD (our display scaler handles 4:3/16:9).
  foreach(var cv in UnityEngine.Object.FindObjectsOfType<Canvas>()){
   if(!cv || !cv.gameObject.activeInHierarchy)continue;
   if(cv.name=="Main / Canvas HUD"){
    foreach(var g in cv.GetComponentsInChildren<UnityEngine.UI.Image>(true)){
     if(g && (g.name=="Top" || g.name=="Bottom" || g.name=="Left" || g.name=="Right"))g.enabled=false;
    }
   }
  }
  // Enable native C++ transparent mesh culling on all CanvasRenderers (skips alpha==0 graphics like Loading/Cutscene/Glow).
  var allCrs=UnityEngine.Object.FindObjectsOfType<CanvasRenderer>();
  for(int i=0;i<allCrs.Length;i++){
   if(allCrs[i])allCrs[i].cullTransparentMesh=true;
  }
  // Track every CanvasGroup and directly cull its owned CanvasRenderers (never disable nested Canvas, which re-parents children!).
  var allCgs=UnityEngine.Object.FindObjectsOfType<CanvasGroup>();
  var cgList=new System.Collections.Generic.List<GroupCull>(allCgs.Length);
  int crTracked=0,mbsTracked=0;
  for(int i=0;i<allCgs.Length;i++){
   var cg=allCgs[i];
   if(!cg || !cg.gameObject.activeInHierarchy)continue;
   var chain=cg.GetComponentsInParent<CanvasGroup>(true);
   var crsRaw=cg.GetComponentsInChildren<CanvasRenderer>(true);
   var ownedCrs=new System.Collections.Generic.List<CanvasRenderer>(crsRaw.Length);
   for(int j=0;j<crsRaw.Length;j++){
    var cr=crsRaw[j];
    if(cr && cr.GetComponentInParent<CanvasGroup>()==cg)ownedCrs.Add(cr);
   }
   var mbsRaw=cg.GetComponentsInChildren<MonoBehaviour>(true);
   var ownedMbs=new System.Collections.Generic.List<MonoBehaviour>();
   for(int j=0;j<mbsRaw.Length;j++){
    var mb=mbsRaw[j];
    if(mb && mb.GetType().Name=="MenuSelectStateTSI" && mb.GetComponentInParent<CanvasGroup>()==cg)ownedMbs.Add(mb);
   }
   if(ownedCrs.Count>0 || ownedMbs.Count>0){
    crTracked+=ownedCrs.Count;
    mbsTracked+=ownedMbs.Count;
    cgList.Add(new GroupCull{chain=chain,crs=ownedCrs.ToArray(),mbs=ownedMbs.Count>0?ownedMbs.ToArray():null,lastVis=-1});
   }
  }
  cgCullList=cgList.ToArray();
  var aList=new System.Collections.Generic.List<UnityEngine.UI.Graphic>();
  foreach(var g in UnityEngine.Object.FindObjectsOfType<UnityEngine.UI.Graphic>()){
   if(!g)continue;
   string gn=g.name;
   if(gn=="Loading Screen (black bg)" || gn=="Cutscene Black Screen" || gn=="Black Thing for Visibility" || gn=="Recover FX" || gn=="Recover FX (1)" || gn=="Recover FX (2)"){
    aList.Add(g);
   }
  }
  alphaCullList=aList.ToArray();
  int animCulled=0;
  if(UnityEngine.SceneManagement.SceneManager.sceneCount>1){
   foreach(var a in UnityEngine.Object.FindObjectsOfType<Animator>()){
    if(!a || a.cullingMode==AnimatorCullingMode.CullCompletely)continue;
    if(a.gameObject.scene.name=="Persistent")continue;
    a.cullingMode=AnimatorCullingMode.CullCompletely;
    animCulled++;
   }
  }
  Debug.Log("[MMF-OPT] Tracking "+cgCullList.Length+" CanvasGroups ("+crTracked+" CRs, "+mbsTracked+" MenuSelectStateTSI, totalCR="+allCrs.Length+", pausedPs="+pausedPs.Count+", animCulled="+animCulled+")");
 }
 static void DumpDiag2(){
  diag2Done=true;
  var mbCounts=new System.Collections.Generic.Dictionary<string,int>();
  foreach(var mb in UnityEngine.Object.FindObjectsOfType<MonoBehaviour>()){
   if(!mb || !mb.enabled || !mb.gameObject.activeInHierarchy)continue;
   var n=mb.GetType().Name;
   mbCounts[n]=mbCounts.TryGetValue(n,out int c)?c+1:1;
  }
  var mbList=new System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<string,int>>(mbCounts);
  mbList.Sort((x,y)=>y.Value.CompareTo(x.Value));
  string s="";
  for(int i=0;i<Mathf.Min(25,mbList.Count);i++)s+=mbList[i].Key+"="+mbList[i].Value+", ";
  Debug.Log("[DIAG2] TOP MB: "+s);
  var shCounts=new System.Collections.Generic.Dictionary<string,int>();
  foreach(var r in UnityEngine.Object.FindObjectsOfType<Renderer>()){
   if(!r || !r.enabled || !r.gameObject.activeInHierarchy)continue;
   var m=r.sharedMaterial;
   var n=(m && m.shader)?(m.shader.name+"|"+m.name):"null";
   shCounts[n]=shCounts.TryGetValue(n,out int c)?c+1:1;
  }
  var shList=new System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<string,int>>(shCounts);
  shList.Sort((x,y)=>y.Value.CompareTo(x.Value));
  s="";
  for(int i=0;i<Mathf.Min(20,shList.Count);i++)s+=shList[i].Key+"("+shList[i].Value+"), ";
  Debug.Log("[DIAG2] TOP SHADERS: "+s);
  int cOn=0,cOff=0;
  string onList="";
  foreach(var cv in UnityEngine.Object.FindObjectsOfType<Canvas>()){
   if(!cv || !cv.gameObject.activeInHierarchy)continue;
   if(cv.enabled){cOn++;onList+=cv.name+",";}else cOff++;
  }
  Debug.Log("[DIAG2] CANVASES on="+cOn+" off="+cOff+" ["+onList+"]");
 }
 static void DumpDiag3(){
  diag3Done=true;
  int totP=0,playP=0;
  foreach(var p in UnityEngine.Object.FindObjectsOfType<ParticleSystem>()){
   if(!p)continue;
   if(p.isPlaying)playP++;
   totP+=p.particleCount;
  }
  int mfVerts=0;
  string bigM="";
  foreach(var mf in UnityEngine.Object.FindObjectsOfType<MeshFilter>()){
   if(!mf || !mf.sharedMesh)continue;
   var r=mf.GetComponent<Renderer>();
   if(!r || !r.enabled)continue;
   int vc=mf.sharedMesh.vertexCount;
   mfVerts+=vc;
   if(vc>=200 && bigM.Length<240)bigM+=mf.name+"("+vc+"),";
  }
  Debug.Log("[DIAG3] autoSync="+Physics.autoSyncTransforms+" fixedDt="+Time.fixedDeltaTime+" maxDt="+Time.maximumDeltaTime+" solver="+Physics.defaultSolverIterations+" rb="+UnityEngine.Object.FindObjectsOfType<Rigidbody>().Length+" col="+UnityEngine.Object.FindObjectsOfType<Collider>().Length+" anim="+UnityEngine.Object.FindObjectsOfType<Animator>().Length+" psPlay="+playP+" psParticles="+totP+" mfVerts="+mfVerts+" ["+bigM+"]");
  int cOn=0,cOff=0; string onL="";
  foreach(var cv in UnityEngine.Object.FindObjectsOfType<Canvas>()){
   if(!cv || !cv.gameObject.activeInHierarchy)continue;
   if(cv.enabled){cOn++;onL+=cv.name+",";}else cOff++;
  }
  Debug.Log("[DIAG3] CANVASES on="+cOn+" off="+cOff+" ["+onL+"]");
 }
 static void DumpDiag4(){
  diag4Done=true;
  Debug.Log("[DIAG4] === ACTIVE ENABLED GRAPHICS ON ENABLED CANVASES ===");
  int tot=0,big=0;
  foreach(var cv in UnityEngine.Object.FindObjectsOfType<Canvas>()){
   if(!cv || !cv.enabled || !cv.gameObject.activeInHierarchy)continue;
   var gs=cv.GetComponentsInChildren<UnityEngine.UI.Graphic>(false);
   int cgCnt=0;
   foreach(var g in gs){
    if(!g || !g.enabled || !g.gameObject.activeInHierarchy)continue;
    if(g.canvas!=cv)continue;
    tot++;cgCnt++;
    float effA=g.color.a;
    var p=g.transform;
    while(p!=null){
     var cg=p.GetComponent<CanvasGroup>();
     if(cg)effA*=cg.alpha;
     p=p.parent;
    }
    var r=g.rectTransform.rect;
    float area=Mathf.Abs(r.width*r.height);
    if(area>=3000f || g.GetComponent<UnityEngine.UI.Mask>()!=null || g.GetComponent<UnityEngine.UI.RectMask2D>()!=null){
     big++;
     var sh=(g.materialForRendering && g.materialForRendering.shader)?g.materialForRendering.shader.name:"null";
     var cr=g.canvasRenderer;
     Debug.Log("[DIAG4] cv='"+cv.name+"' g='"+g.name+"' type="+g.GetType().Name+" "+((int)r.width)+"x"+((int)r.height)+" a="+g.color.a.ToString("F2")+" effA="+effA.ToString("F2")+" cull="+(cr?cr.cull.ToString():"?")+" mask="+(g.GetComponent<UnityEngine.UI.Mask>()!=null?1:0)+" rmask="+(g.GetComponent<UnityEngine.UI.RectMask2D>()!=null?1:0)+" sh="+sh);
    }
   }
   if(cgCnt>0)Debug.Log("[DIAG4] SUMMARY cv='"+cv.name+"' ownActiveG="+cgCnt);
  }
  Debug.Log("[DIAG4] TOTAL activeG="+tot+" big/mask="+big);
 }
 static void TickGpuOpt(){
  if(!optGpu)return;
  SyncParticlePause();
  int sc=UnityEngine.SceneManagement.SceneManager.sceneCount;
  if(sc!=lastSceneCount){
   lastSceneCount=sc;
   float now=Time.unscaledTime;
   rescanTimes=new float[]{now+0.4f,now+2.0f,now+4.5f};
   rescanIdx=0;
   mapForceFrames=6;
  }
  if(rescanTimes!=null && rescanIdx<rescanTimes.Length && Time.unscaledTime>=rescanTimes[rescanIdx]){
   rescanIdx++;
   InitGpuOpt();
  }
  if(cgCullList!=null){
   for(int i=0;i<cgCullList.Length;i++){
    var chain=cgCullList[i].chain;
    if(chain==null || chain.Length==0)continue;
    bool vis=true;
    for(int j=0;j<chain.Length;j++){
     if(chain[j] && chain[j].alpha<=0.001f){vis=false;break;}
    }
    int vInt=vis?1:0;
    if(cgCullList[i].lastVis!=vInt){
     cgCullList[i].lastVis=vInt;
     var crs=cgCullList[i].crs;
     if(crs!=null){
      bool cull=!vis;
      for(int k=0;k<crs.Length;k++)if(crs[k])crs[k].cull=cull;
     }
     var mbs=cgCullList[i].mbs;
     if(mbs!=null){
      for(int k=0;k<mbs.Length;k++)if(mbs[k])mbs[k].enabled=vis;
     }
    }
   }
  }
  if(alphaCullList!=null){
   for(int i=0;i<alphaCullList.Length;i++){
    var g=alphaCullList[i];
    if(!g)continue;
    var cr=g.canvasRenderer;
    if(cr){bool c=g.color.a<=0.001f;if(cr.cull!=c)cr.cull=c;}
   }
  }
  if(mapCam){
   bool wantMap=false;
   if(mapForceFrames>0){mapForceFrames--;wantMap=true;}
   else if((state & 512)!=0){wantMap=true;mapForceFrames=6;}
   else if(sc>1 && (++mapTick>=8)){
    mapTick=0;wantMap=true;
    if(mapCtrlComp!=null && mapActiveField!=null && (bool)mapActiveField.GetValue(mapCtrlComp))mapForceFrames=8;
   }
   if(wantMap)mapCam.Render();
  }
 }
 static void DumpDiag(){
  diagDone=true;
  Debug.Log("[DIAG] === CAMERAS ("+Camera.allCamerasCount+") ===");
  foreach(var c in Camera.allCameras){
   var rt=c.targetTexture;
   string rts=rt?(rt.name+" "+rt.width+"x"+rt.height+" "+rt.format+" d="+rt.depth):"fb0";
   string mbs="";
   foreach(var mb in c.GetComponents<MonoBehaviour>())if(mb)mbs+=mb.GetType().Name+"("+(mb.enabled?"1":"0")+"),";
   Debug.Log("[DIAG] CAM '"+c.name+"' en="+c.enabled+" depth="+c.depth+" px="+c.pixelWidth+"x"+c.pixelHeight+" rt="+rts+" clr="+c.clearFlags+" mask=0x"+c.cullingMask.ToString("X")+" dtm="+c.depthTextureMode+" hdr="+c.allowHDR+" msaa="+c.allowMSAA+" comps="+mbs);
  }
  var canvases=UnityEngine.Object.FindObjectsOfType<Canvas>();
  Debug.Log("[DIAG] === CANVASES ("+canvases.Length+") ===");
  foreach(var cv in canvases){
   if(!cv.gameObject.activeInHierarchy)continue;
   var gs=cv.GetComponentsInChildren<UnityEngine.UI.Graphic>(false);
   int activeG=0,zeroAlphaG=0,bigG=0;
   string bigNames="";
   foreach(var g in gs){
    if(!g.enabled)continue;
    activeG++;
    var cg=g.GetComponentInParent<CanvasGroup>();
    float a=g.color.a*(cg?cg.alpha:1f);
    if(a<=0.001f)zeroAlphaG++;
    var r=g.rectTransform.rect;
    if(r.width*r.height>=100000f){bigG++;if(bigNames.Length<220)bigNames+=g.name+"("+((int)r.width)+"x"+((int)r.height)+",a="+a.ToString("F2")+"),";}
   }
   Debug.Log("[DIAG] CANVAS '"+cv.name+"' en="+cv.enabled+" mode="+cv.renderMode+" ord="+cv.sortingOrder+" g="+activeG+" zA="+zeroAlphaG+" big="+bigG+" ["+bigNames+"]");
  }
  Debug.Log("[DIAG] COUNTS ps="+UnityEngine.Object.FindObjectsOfType<ParticleSystem>().Length+" sr="+UnityEngine.Object.FindObjectsOfType<SpriteRenderer>().Length+" mr="+UnityEngine.Object.FindObjectsOfType<MeshRenderer>().Length+" lights="+UnityEngine.Object.FindObjectsOfType<Light>().Length);
 }
 // Only the title needs this backing. Keep the stock canvas fade and the
 // original additive gradients. The gameplay camera stays enabled as usual.
 public static void Title(Component title){
  var bg=title.transform.Find("Background Effects/CanvasGroup (1)");
  if(!bg || bg.Find("MMF Menu Backing"))return;
  var ps=GameObject.Find("Logo Particle Systems");
  if(ps)foreach(var renderer in ps.GetComponentsInChildren<ParticleSystemRenderer>(true))renderer.enabled=false;
  var g=new GameObject("MMF Menu Backing",typeof(RectTransform),typeof(UnityEngine.UI.Image));
  g.layer=bg.gameObject.layer;
  var img=g.GetComponent<UnityEngine.UI.Image>();
  var rt=img.rectTransform;
  rt.SetParent(bg,false);
  rt.SetAsFirstSibling();
  rt.sizeDelta=new Vector2(640f,360f);
  rt.anchoredPosition=Vector2.zero;
  img.raycastTarget=false;
  img.color=Color.black;
 }
 public static void Init(){
  if(attached)return;
  attached=true;
  if(trace)Debug.unityLogger.filterLogType=LogType.Log;
  QualitySettings.vSyncCount=0;
  Application.targetFrameRate=60;
  if(optPhys){
   Physics.autoSyncTransforms=false;
   Physics.defaultSolverIterations=1;
   Physics.defaultSolverVelocityIterations=1;
   Debug.Log("[MMF-OPT] Physics: autoSyncTransforms=false, solver=1/1");
  }
  Debug.Log("[MMF] SDL pad ready "+ Screen.width+"x"+Screen.height);
 }
 public static void Display(int w,int h,bool full){QualitySettings.vSyncCount=0;Application.targetFrameRate=60;}
 public static void Sync(){
  if(frame==Time.frameCount)return;
  frame=Time.frameCount;
  ironmeat_input_snapshot(buf);
  state=Marshal.ReadInt32(buf);
  Marshal.Copy(IntPtr.Add(buf,8),a,0,8);
  if(a[6]>.45f)state|=64;if(a[7]>.45f)state|=128;
  if(a[4]>.45f||a[0]>.48f)state|=32768;
  if(a[4]<-.45f||a[0]<-.48f)state|=16384;
  if(a[5]>.45f||a[1]>.48f)state|=8192;
  if(a[5]<-.45f||a[1]<-.48f)state|=4096;
  TickGpuOpt();
  if(diag && !diagDone){
   if(UnityEngine.SceneManagement.SceneManager.sceneCount>1){
    if(diagAt==0f)diagAt=Time.unscaledTime+3.5f;
    else if(Time.unscaledTime>=diagAt)DumpDiag();
   }
  }
  if(diag2 && !diag2Done){
   if(UnityEngine.SceneManagement.SceneManager.sceneCount>1){
    if(diag2At==0f)diag2At=Time.unscaledTime+5.0f;
    else if(Time.unscaledTime>=diag2At)DumpDiag2();
   }
  }
  if(diag3 && !diag3Done){
   if(UnityEngine.SceneManagement.SceneManager.sceneCount>1){
    if(diag3At==0f)diag3At=Time.unscaledTime+5.0f;
    else if(Time.unscaledTime>=diag3At)DumpDiag3();
   }
  }
  if(diag4 && !diag4Done){
   if(UnityEngine.SceneManagement.SceneManager.sceneCount>1){
    if(diag4At==0f)diag4At=Time.unscaledTime+5.0f;
    else if(Time.unscaledTime>=diag4At)DumpDiag4();
   }
  }
  if(trace && Time.unscaledTime>next){
   next=Time.unscaledTime+1;
   string sc="";
   for(int i=0;i<UnityEngine.SceneManagement.SceneManager.sceneCount;++i)sc+=" "+UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).name;
   var cam=Camera.main;
   Debug.Log("[MMF] "+sc+" "+Screen.width+"x"+Screen.height+" keys="+state+" cam="+(cam?cam.transform.position.ToString():"-"));
  }
 }
 static float dead(float v){return Mathf.Abs(v)<0.20f?0:v;}
 public static Vector2 Left(){Sync();return new Vector2(dead(a[0]),-dead(a[1]));}
 public static Vector2 Right(){Sync();return new Vector2(dead(a[2]),-dead(a[3]));}
 public static bool Held(int id){Sync();return id>=0 && id<mask.Length && (state & mask[id])!=0;}
}
