using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private UIManager _ui;
    private DataManager _data;
    private List<LogData> _logs;

    private int _index;
    private int _affection;
    private bool _loopFlag;

    private void Start()
    {
        _ui = FindObjectOfType<UIManager>();
        _data = FindObjectOfType<DataManager>();

        if (_ui == null) _ui = gameObject.AddComponent<UIManager>();
        if (_data == null) _data = gameObject.AddComponent<DataManager>();

        _logs = _data.BuildPrototypeLogs();

        _ui.interveneButton.onClick.AddListener(OnIntervene);
        ShowCurrentLog();
    }

    private void ShowCurrentLog()
    {
        if (_index >= _logs.Count)
        {
            StartCoroutine(ShowEnd());
            return;
        }

        LogData log = _logs[_index];
        _ui.AddLogItem($"Day{log.day}: {log.text}");
        _ui.SetDialogue("少女", log.text);
        _ui.SetAffection(_affection);
        _ui.interveneButton.interactable = log.canIntervene;

        if (log.HasChoices)
        {
            _ui.BindChoices(log.choices, OnChoiceSelected);
        }
        else
        {
            _ui.BindChoices(new string[0], null);
            StartCoroutine(AutoAdvanceAfterDelay(1f));
        }

        StartCoroutine(_ui.FadeInLog());
    }

    private void OnChoiceSelected(int choiceIndex)
    {
        LogData log = _logs[_index];
        _affection += log.choiceAffectionChanges[choiceIndex];
        _ui.SetAffection(_affection);

        StartCoroutine(PauseAndAdvance(0.5f));
    }

    private void OnIntervene()
    {
        _affection += 3;
        _ui.SetAffection(_affection);
        _ui.AddLogItem("介入成功：微小な未来改変が発生");
    }

    private IEnumerator PauseAndAdvance(float wait)
    {
        yield return new WaitForSeconds(wait);
        _index++;
        ShowCurrentLog();
    }

    private IEnumerator AutoAdvanceAfterDelay(float wait)
    {
        yield return new WaitForSeconds(wait);
        _index++;
        ShowCurrentLog();
    }

    private IEnumerator ShowEnd()
    {
        string endText = _affection >= 20 ? "END: あなたは彼女を救った" : "END: あなたは救えなかった";
        _ui.SetDialogue("SYSTEM", endText);
        _ui.AddLogItem(endText);

        _loopFlag = true;
        _data.SaveGame(new DataManager.SaveData
        {
            affection = _affection,
            loopFlag = _loopFlag,
            currentIndex = _index
        });

        yield return StartCoroutine(_ui.EndFadeToBlack());

        TextMeshProUGUI summary = new GameObject("EndSummary", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        summary.transform.SetParent(FindObjectOfType<Canvas>().transform, false);
        summary.text = "周回フラグON";
        summary.alignment = TextAlignmentOptions.Center;
        summary.fontSize = 48;
        summary.color = Color.white;
        RectTransform rt = summary.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.35f, 0.45f);
        rt.anchorMax = new Vector2(0.65f, 0.55f);
    }
}
