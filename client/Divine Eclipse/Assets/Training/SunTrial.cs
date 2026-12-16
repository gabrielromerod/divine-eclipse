using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public sealed class SunTrial : MonoBehaviour
{
    public enum Stage { Title, Run, Paused, Won, Lost }
    public Stage State { get; private set; }
    public bool Carrying { get; private set; }
    public float Remaining { get; private set; }
    public const float Duration = 15f;
    public Transform inti, gem, gate, dial;
    public StyleSheet style;
    public Material hazardMaterial, sparkleMaterial;
    public event System.Action<Stage> Changed;
    Transform mantle, left, right, shadow;
    Vector3 home, altar, cameraHome, destination;
    Camera lens;
    bool walking, muted;
    float stride, burst, best;
    Vector3 burstOrigin;
    readonly Transform[] sparks = new Transform[16];
    VisualElement root, card, hud, clockFill;
    Label heading, message, eyebrow, goal, seconds, record;
    Button action, sound;
    InputAction movement;
    AudioSource music, fx;
    AudioClip pick, win, lose, click;
    const string BestKey = "training.sun.bestSeconds";
    static readonly Vector3 Across = new Vector3(1,0,1).normalized;
    static readonly Vector3 Ahead = new Vector3(-1,0,1).normalized;

    void Start()
    {
        Application.targetFrameRate = 60;
        lens = Camera.main;
        cameraHome = lens.transform.position;
        home = inti.position;
        altar = gem.position;
        mantle = inti.Find("Mantle");
        left = inti.Find("Left");
        right = inti.Find("Right");
        movement = InputSystem.actions.FindAction("Player/Move", true);
        movement.Enable();
        best = PlayerPrefs.GetFloat(BestKey);
        muted = PlayerPrefs.GetInt("training.muted") == 1;
        shadow = Shape("Eclipse shadow", PrimitiveType.Cylinder, hazardMaterial);
        shadow.localScale = new Vector3(3.1f,.02f,3.1f);
        for(int i=0;i<sparks.Length;i++)
            sparks[i] = Shape("Sun mote", PrimitiveType.Cube, sparkleMaterial);
        SetupAudio();
        SetupUI();
        Show(Stage.Title);
        SyncRecord();
    }

    Transform Shape(string label, PrimitiveType shape, Material mat)
    {
        var item = GameObject.CreatePrimitive(shape);
        item.name = label;
        Destroy(item.GetComponent<Collider>());
        item.GetComponent<Renderer>().sharedMaterial = mat;
        item.SetActive(false);
        return item.transform;
    }

    void OnApplicationFocus(bool focused)
    {
        if (focused && root != null) SyncRecord();
    }

    void SetupUI()
    {
        root = GetComponent<UIDocument>().rootVisualElement;
        var font = UnityEngine.TextCore.Text.FontAsset.CreateFontAsset(Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));
        root.style.unityFontDefinition = FontDefinition.FromSDFFont(font);
        root.styleSheets.Add(style);
        root.pickingMode = PickingMode.Ignore;
        VisualElement Box(VisualElement parent, string name)
        {
            var x = new VisualElement {name=name};
            parent.Add(x);
            return x;
        }
        Label Text(VisualElement parent, string name, string text="")
        {
            var l = new Label(text) { name=name };
            parent.Add(l);
            return l;
        }
        Button Control(VisualElement parent, string name, string text, System.Action tap)
        {
            var b = new Button(() => { fx.PlayOneShot(click); tap(); }) {name=name,text=text};
            parent.Add(b);
            return b;
        }
        card = Box(root, "card");
        eyebrow = Text(card, "eyebrow");
        heading = Text(card, "heading");
        Text(card, "tag", "WAR OF THE PANTHEONS");
        Box(card,"line");
        message = Text(card, "body");
        action = Control(card, "start", "Begin trial", Advance);
        record = Text(card, "record");
        hud = Box(root, "hud");
        goal = Text(hud, "goal");
        seconds = Text(hud, "seconds");
        clockFill = Box(Box(hud,"clock"),"fill");
        Control(hud, "pause", "Pause", () => Show(Stage.Paused));
        sound = Control(root, "sound", "", () => {
            muted = !muted;
            PlayerPrefs.SetInt("training.muted", muted ? 1 : 0);
            SetSound();
            Unity.Insights.Events.Events.SendSettingsChanged("sound", muted ? "off" : "on");
        });
        SetSound();
        Text(root,"help","WASD  /  ARROWS      •      TAP OR HOLD TO MOVE");
    }

    void Show(Stage next)
    {
        State = next;
        walking = false;
        card.style.display = next==Stage.Run ? DisplayStyle.None : DisplayStyle.Flex;
        hud.style.display = next==Stage.Run ? DisplayStyle.Flex : DisplayStyle.None;
        shadow.gameObject.SetActive(next==Stage.Run || next==Stage.Paused);
        eyebrow.text = "INTI    /    FREE TRAINING";
        heading.text = "Divine\nEclipse";
        message.text = "Find the golden relic. Carry it to the turquoise gate in 15 seconds. The moving shadow slows you.";
        action.text = "Begin trial";
        if(next==Stage.Paused) {
            heading.text="Trial\npaused"; action.text="Resume";
            message.text=Carrying ? "Take the relic to the turquoise gate." : "Reach the floating golden relic.";
        }
        if(next==Stage.Won || next==Stage.Lost) {
            heading.text=next==Stage.Won ? "Relic\nsecured" : "Time\nis up";
            message.text=next==Stage.Won ? $"You reached the sanctuary in {Duration-Remaining:0.00} seconds." : "The eclipse caught you. Try a wider route around the shadow.";
            action.text="Play again";
        }
        record.text=best>0 ? $"BEST TIME    {best:0.00} s" : "TRAINING   /   NO GOLD AT STAKE";
        Changed?.Invoke(next);
    }

    public void Advance()
    {
        if(State==Stage.Run)return;
        if(State!=Stage.Paused) {
            inti.position=home;
            Remaining=Duration;
            Carrying=false;
            burst=0;
            gem.position=altar;
        }
        Show(Stage.Run);
        UpdateHud();
    }

    void UpdateHud()
    {
        goal.text=Carrying ? "02    Reach the turquoise gate" : "01    Collect the golden relic";
        seconds.text=$"{Remaining:0.0} s";
        clockFill.style.width=Length.Percent(100*Remaining/Duration);
    }

    public void MoveTo(Vector3 point)
    {
        if(State!=Stage.Run)return;
        destination=Constrain(point);
        walking=true;
    }

    static Vector3 Constrain(Vector3 p) => new Vector3(Mathf.Clamp(p.x,-7.1f,7.1f),0,Mathf.Clamp(p.z,-7.1f,7.1f));
    static float Distance(Vector3 a, Vector3 b) => Vector3.ProjectOnPlane(a-b, Vector3.up).magnitude;

    void Update()
    {
        float dt=Time.deltaTime;
        var keys=Keyboard.current;
        if(keys!=null && (keys.enterKey.wasPressedThisFrame || keys.spaceKey.wasPressedThisFrame) && root.focusController.focusedElement==null)
            Advance();
        if(keys!=null && keys.escapeKey.wasPressedThisFrame) {
            if(State==Stage.Run)Show(Stage.Paused);
            else if(State==Stage.Paused)Advance();
        }
        bool playing=State==Stage.Run;
        float aspect=lens.aspect;
        float offset=playing ? 0 : Mathf.Min(6.7f,4.3f*aspect);
        lens.orthographicSize=Mathf.Max(11.2f,13.1f/aspect);
        lens.transform.position=Vector3.Lerp(lens.transform.position,cameraHome-Across*offset,1-Mathf.Exp(-8*dt));
        if(State==Stage.Paused)return;
        float t=Time.time;
        gem.Rotate(0,75*dt,0);
        dial.Rotate(0,5*dt,0);
        Vector3 old=inti.position;
        if(playing) {
            Remaining=Mathf.Max(0,Remaining-dt);
            shadow.position=new Vector3(3*Mathf.Sin(Remaining*1.8f),.25f,3.9f*Mathf.Cos(Remaining*1.35f));
            var input=movement.ReadValue<Vector2>();
            var pointer=UnityEngine.InputSystem.Pointer.current;
            if(pointer!=null && (pointer.press.isPressed || pointer.press.wasPressedThisFrame)) {
                Vector2 pixel=pointer.position.ReadValue();
                var xy=RuntimePanelUtils.ScreenToPanel(root.panel,new Vector2(pixel.x,Screen.height-pixel.y));
                var hit = root.panel.Pick(xy);
                if(hit==null || hit==root) {
                    var ray=lens.ScreenPointToRay(pixel);
                    var target = Carrying ? gate.position : gem.position;
                    Vector2 marker = lens.WorldToScreenPoint(target);
                    if(Vector2.Distance(marker,pixel) < Screen.height * .075f)
                        MoveTo(target);
                    else if(new Plane(Vector3.up,0).Raycast(ray,out var dist))
                        MoveTo(ray.GetPoint(dist));
                }
            }
            if(input.sqrMagnitude>.01f) walking=false;
            var dir=walking ? destination-old : Across*input.x+Ahead*input.y;
            float speed=Distance(old,shadow.position)<1.55f ? 1.8f : 5.5f;
            if(dir.sqrMagnitude>.001f) {
                var step=Vector3.ClampMagnitude(dir.normalized*speed*dt,walking ? dir.magnitude : speed*dt);
                inti.position=Constrain(old+step);
                inti.rotation=Quaternion.Slerp(inti.rotation,Quaternion.LookRotation(dir),1-Mathf.Exp(-18*dt));
            }
            if(Remaining<=0) {
                Show(Stage.Lost);fx.PlayOneShot(lose);
            } else if(!Carrying && Distance(inti.position,altar)<1.35f) {
                Carrying=true; Burst(pick);
            } else if(Carrying && Distance(inti.position,gate.position)<1.45f) {
                float elapsed=Duration-Remaining;
                if(best<=0 || elapsed<best) {
                    best=elapsed;PlayerPrefs.SetFloat(BestKey,best);PlayerPrefs.Save();SyncRecord();
                }
                Burst(win); Show(Stage.Won);
            }
            UpdateHud();
        }
        float pace=(inti.position-old).magnitude;
        stride+=pace*2.8f;
        float swing=pace>0 ? Mathf.Sin(stride)*.25f : 0;
        left.localPosition=new Vector3(-.22f,.31f+Mathf.Max(0,swing),swing);
        right.localPosition=new Vector3(.22f,.31f+Mathf.Max(0,-swing),-swing);
        mantle.localPosition=Vector3.up*(.035f*Mathf.Sin(3*t)+Mathf.Abs(swing)*.35f);
        gem.position=(Carrying ? inti.position+Vector3.up*3.28f : altar)+Vector3.up*(.17f*Mathf.Sin(t*3));
        for(int i=0;i<sparks.Length;i++){
            var p=sparks[i];p.gameObject.SetActive(burst>0);
            if(burst<=0)continue;
            float a=2*Mathf.PI*i/sparks.Length;
            p.position=burstOrigin+new Vector3(Mathf.Cos(a),Mathf.Sin(i*8)*.52f+.4f,Mathf.Sin(a))*(1-burst)*3.5f;
            p.localScale=Vector3.one*burst*.27f;
            p.Rotate(new Vector3(240,180,120)*dt);
        }
        burst-=dt*1.4f;
    }

    async void SyncRecord()
    {
        if(!await LiveOps.IsEnabledAsync() || !this)return;
        float saved=await PlayerSave.LoadAsync<float>();
        if(!this)return;
        if(saved>0 && (best<=0 || saved<best)){
            best=saved;
            PlayerPrefs.SetFloat(BestKey,best);
            record.text=$"BEST TIME    {best:0.00} s";
        } else if(best>0 && (saved<=0 || best<saved)) await PlayerSave.SaveAsync(best);
    }

    void Burst(AudioClip soundEffect)
    {
        burstOrigin=inti.position+Vector3.up*1.4f;
        burst=1;
        fx.PlayOneShot(soundEffect);
    }

    void SetSound()
    {
        fx.mute=music.mute=muted;
        sound.text=muted ? "Sound off" : "Sound on";
    }

    void SetupAudio()
    {
        music=gameObject.AddComponent<AudioSource>();fx=gameObject.AddComponent<AudioSource>();
        music.loop=true;music.volume=.15f;fx.volume=.45f;
        music.clip=Notes("Dusk",1.5f,196,293.66f,392,329.63f,246.94f,293.66f,220,164.81f);
        click=Notes("Tap",.08f,554);
        pick=Notes("Relic",.12f,880,1320);
        win=Notes("Return",.17f,523,659,784,1046);
        lose=Notes("Night",.26f,392,293,196);
        music.Play();
    }

    static AudioClip Notes(string title,float duration,params float[] hz)
    {
        const int rate=24000;
        int n=(int)(duration*rate);
        var data=new float[n*hz.Length];
        for(int i=0;i<data.Length;i++) {
            float time=(i%n)/(float)rate;
            float phase=2*Mathf.PI*hz[i/n]*time;
            data[i]=(.52f*Mathf.Sin(phase)+.17f*Mathf.Sin(phase*1.5f))*Mathf.Sin(time/duration*Mathf.PI)*Mathf.Exp(-2*time/duration);
        }
        var clip=AudioClip.Create(title,data.Length,1,rate,false);
        clip.SetData(data,0);return clip;
    }
}
