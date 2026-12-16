using Unity.Insights.Events;
using UnityEngine;

[RequireComponent(typeof(SunTrial))]
public sealed class TrialTelemetry : MonoBehaviour
{
    SunTrial trial;
    bool screen, attempt;

    void Awake()
    {
        trial = GetComponent<SunTrial>();
        Events.Configure().Add(Collectors.GameTelemetry()).Apply();
        Events.EnterSession();
        trial.Changed += Transition;
    }

    void Transition(SunTrial.Stage next)
    {
        if (screen) Events.ExitScreen();
        if (next == SunTrial.Stage.Run && !attempt)
        {
            Events.EnterPlay("mode_training");
            Events.EnterAttempt("node_sun_trial");
            attempt = true;
        }
        if (next == SunTrial.Stage.Won || next == SunTrial.Stage.Lost)
            CloseAttempt(next == SunTrial.Stage.Won ? Outcome.Completed : Outcome.Failed);

        string id = next switch
        {
            SunTrial.Stage.Title => "scr_title",
            SunTrial.Stage.Run => "scr_run",
            SunTrial.Stage.Paused => "scr_pause",
            SunTrial.Stage.Won => "scr_won",
            _ => "scr_lost"
        };
        Events.EnterScreen(id);
        screen = true;
    }

    void CloseAttempt(Outcome outcome)
    {
        if (!attempt) return;
        int count = outcome == Outcome.Completed ? 2 : trial.Carrying ? 1 : 0;
        Events.ExitAttempt(outcome, objectivesDone: count, objectivesTotal: 2);
        Events.ExitPlay(outcome);
        attempt = false;
    }

    // The Insights runtime closes all remaining contexts when the app quits.
    void OnDestroy() => trial.Changed -= Transition;
}
