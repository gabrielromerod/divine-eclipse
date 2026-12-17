using System;
using System.Collections;
using System.Linq;
using DivineEclipse.Experience;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Object=UnityEngine.Object;

namespace DivineEclipse.Tools
{
    public sealed partial class JourneyRecorder
    {
        IEnumerator TrialPass()
        {
            Expect(Resources.Load<GameSettings>("Journey/GameSettings").backend==Adapter.Mock,"Use offline settings");
            const string best="training.sun.bestSeconds";
            bool existed=PlayerPrefs.HasKey(best);
            float seconds=PlayerPrefs.GetFloat(best);
            SunTrial trial=null;
            UIDocument doc=null;
            void Loaded(Scene level,LoadSceneMode _)
            {
                if(level.name!="SunTrial")return;
                trial=Object.FindAnyObjectByType<SunTrial>();
                lens=Camera.main;
                lens.targetTexture=scene;
                doc=trial.GetComponent<UIDocument>();
                hudPanel=Object.Instantiate(doc.panelSettings);
                Panel(hudPanel,play);doc.panelSettings=hudPanel;
            }
            host.enabled=false;
            Camera.main.gameObject.SetActive(false);
            UI.Root.style.display=DisplayStyle.None;
            SceneManager.sceneLoaded+=Loaded;
            restorePreferences+=()=>{
                SceneManager.sceneLoaded-=Loaded;
                if(existed)PlayerPrefs.SetFloat(best,seconds);
                else PlayerPrefs.DeleteKey(best);
                PlayerPrefs.Save();
            };
            var loading=SceneManager.LoadSceneAsync("SunTrial",LoadSceneMode.Additive);
            yield return WaitFor(()=>loading.isDone&&trial&&doc&&doc.rootVisualElement.Q("start")!=null,"Sun Trial");
            SceneManager.sceneLoaded-=Loaded;
            Application.targetFrameRate=-1;
            void Press(string id)
            {
                var b=doc.rootVisualElement.Q<Button>(id);
                using var e=NavigationSubmitEvent.GetPooled();e.target=b;b.SendEvent(e);
            }
            IEnumerator Verify(SunTrial.Stage expected,string key)
            {
                Expect(trial.State==expected,"Wrong stage before "+key);
                yield return Shot("SunTrial-"+key,4);
                Layout(doc.rootVisualElement,"SunTrial-"+key);
                Log($"{key} {trial.State} remaining {trial.Remaining:F2} carrying {trial.Carrying}");
                Expect(trial.State==expected,"Wrong stage at "+key);
            }
            yield return Verify(SunTrial.Stage.Title,"title");
            var origin=trial.inti.position;
            Press("start");trial.MoveTo(trial.gem.position);
            yield return Verify(SunTrial.Stage.Run,"running");
            Expect(Vector3.Distance(origin,trial.inti.position)>.1,"No movement");
            Press("pause");
            var at=trial.inti.position;float left=trial.Remaining;
            yield return Verify(SunTrial.Stage.Paused,"paused");
            Expect(left==trial.Remaining&&at==trial.inti.position,"Pause moved the player");
            Press("start");trial.MoveTo(trial.gem.position);
            yield return WaitFor(()=>trial.Carrying,"pickup",130);
            yield return Verify(SunTrial.Stage.Run,"pickup");
            trial.MoveTo(trial.gate.position);
            yield return WaitFor(()=>trial.State==SunTrial.Stage.Won,"delivery",140);
            yield return Verify(SunTrial.Stage.Won,"delivery");
            void Restart()
            {
                Press("start");
                Expect(trial.State==SunTrial.Stage.Run&&!trial.Carrying&&trial.Remaining==SunTrial.Duration&&
                    trial.inti.position==origin,"bad reset");
            }
            Restart();
            yield return WaitFor(()=>trial.State==SunTrial.Stage.Lost,"timeout",180);
            Expect(trial.Remaining==0,"timeout with time remaining");
            yield return Verify(SunTrial.Stage.Lost,"timeout");
            Restart();
            yield return Verify(SunTrial.Stage.Run,"retry");
            restorePreferences();restorePreferences=null;
            Expect(existed==PlayerPrefs.HasKey(best)&&PlayerPrefs.GetFloat(best)==seconds,"changed personal best");
            Log("SunTrial loaded additively from Menu with offline defaults. Existing record preserved.");
        }
    }
}
