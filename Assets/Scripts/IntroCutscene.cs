using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IntroCutscene : MonoBehaviour
{
    public static bool PlayOnNextLoad;

    [System.Serializable]
    public class Line
    {
        public string speaker;
        [TextArea(2, 4)] public string text;
    }

    public List<Line> lines = new List<Line>();
    public List<GameObject> introOnlyObjects = new List<GameObject>();
    public GameObject realCheddley;
    public float startDelay = 0.5f;

    IEnumerator Start()
    {
        if (!PlayOnNextLoad)
        {
            SetIntroObjects(false);      // no intro: hide the fake NPCs right away
            yield break;
        }
        PlayOnNextLoad = false;
        SetIntroObjects(true);

        yield return new WaitForSecondsRealtime(startDelay);
        if (DialogueBox.Instance == null || lines.Count == 0)
        {
            SetIntroObjects(false);
            yield break;
        }

        var names = new string[lines.Count];
        var texts = new string[lines.Count];
        for (int i = 0; i < lines.Count; i++)
        {
            names[i] = lines[i].speaker;
            texts[i] = lines[i].text;
        }
        DialogueBox.Instance.ShowConversation(names, texts);
        if (MetricsTracker.Instance != null) MetricsTracker.Instance.Event("Intro started");

        // Wait until the conversation is finished, then remove the fake NPCs
        yield return new WaitUntil(() => !DialogueBox.IsOpen);
        SetIntroObjects(false);
        if (MetricsTracker.Instance != null) MetricsTracker.Instance.Event("Intro finished");
    }

    void SetIntroObjects(bool on)
    {
        realCheddley.SetActive(!on);

        foreach (var obj in introOnlyObjects)
            if (obj != null) obj.SetActive(on);
    }
}