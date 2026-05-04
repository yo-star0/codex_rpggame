using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("Auto generated refs")]
    public TextMeshProUGUI dialogueNameText;
    public TextMeshProUGUI dialogueText;
    public Image characterImage;
    public RectTransform logContent;
    public Slider affectionSlider;
    public TextMeshProUGUI affectionValueText;
    public Button interveneButton;
    public Button[] choiceButtons;
    public CanvasGroup fadeOverlay;

    private readonly Color _panelColor = new Color(0f, 0f, 0f, 0.4f);

    private void Awake()
    {
        BuildRuntimeUI();
    }

    public void SetDialogue(string speaker, string text)
    {
        dialogueNameText.text = speaker;
        dialogueText.text = text;
    }

    public void SetAffection(int value)
    {
        affectionSlider.value = Mathf.Clamp(value, -30, 30);
        affectionValueText.text = value.ToString();
    }

    public void AddLogItem(string text)
    {
        GameObject item = new GameObject("LogItem", typeof(RectTransform), typeof(TextMeshProUGUI));
        item.transform.SetParent(logContent, false);

        TextMeshProUGUI itemText = item.GetComponent<TextMeshProUGUI>();
        itemText.text = text;
        itemText.fontSize = 24;
        itemText.color = Color.white;
        itemText.alignment = TextAlignmentOptions.Left;
    }

    public void BindChoices(string[] labels, Action<int> onSelected)
    {
        for (int i = 0; i < choiceButtons.Length; i++)
        {
            int idx = i;
            bool active = labels != null && i < labels.Length;
            choiceButtons[i].gameObject.SetActive(active);
            if (!active) continue;

            choiceButtons[i].onClick.RemoveAllListeners();
            choiceButtons[i].onClick.AddListener(() => onSelected?.Invoke(idx));
            choiceButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = labels[i];
        }
    }

    public IEnumerator FadeInLog(float duration = 0.3f)
    {
        CanvasGroup group = dialogueText.GetComponent<CanvasGroup>();
        if (group == null) group = dialogueText.gameObject.AddComponent<CanvasGroup>();

        group.alpha = 0f;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            group.alpha = Mathf.Lerp(0f, 1f, t / duration);
            yield return null;
        }
        group.alpha = 1f;
    }

    public IEnumerator EndFadeToBlack(float duration = 1.0f)
    {
        fadeOverlay.gameObject.SetActive(true);
        fadeOverlay.alpha = 0f;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            fadeOverlay.alpha = Mathf.Lerp(0f, 1f, t / duration);
            yield return null;
        }
        fadeOverlay.alpha = 1f;
    }

    private void BuildRuntimeUI()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = canvasObj.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasObj.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920, 1080);
        }

        CreateMapArea(canvas.transform);
        CreateLogPanel(canvas.transform);
        CreateDialogueArea(canvas.transform);
        CreateChoicePanel(canvas.transform);
        CreateAffectionPanel(canvas.transform);
        CreateIntervenePanel(canvas.transform);
        CreateFadeOverlay(canvas.transform);
    }

    private void CreateMapArea(Transform parent)
    {
        CreatePanel(parent, "MapArea", new Vector2(0f, 1f), new Vector2(0.6f, 1f), new Vector2(0f, 0.75f), new Vector2(0.62f, 1f));
    }

    private void CreateLogPanel(Transform parent)
    {
        GameObject panel = CreatePanel(parent, "LogPanel", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(0.63f, 0.45f), new Vector2(1f, 1f));
        GameObject scroll = new GameObject("ScrollView", typeof(RectTransform), typeof(Image), typeof(ScrollRect));
        scroll.transform.SetParent(panel.transform, false);
        StretchFull(scroll.GetComponent<RectTransform>());

        GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
        viewport.transform.SetParent(scroll.transform, false);
        StretchFull(viewport.GetComponent<RectTransform>());
        viewport.GetComponent<Image>().color = new Color(0, 0, 0, 0.1f);
        viewport.GetComponent<Mask>().showMaskGraphic = false;

        GameObject content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
        content.transform.SetParent(viewport.transform, false);
        RectTransform contentRect = content.GetComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0f, 1f);
        contentRect.anchorMax = new Vector2(1f, 1f);
        contentRect.pivot = new Vector2(0.5f, 1f);
        contentRect.anchoredPosition = Vector2.zero;

        var layout = content.GetComponent<VerticalLayoutGroup>();
        layout.childControlHeight = true;
        layout.childControlWidth = true;
        layout.childForceExpandHeight = false;

        content.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        ScrollRect sr = scroll.GetComponent<ScrollRect>();
        sr.viewport = viewport.GetComponent<RectTransform>();
        sr.content = contentRect;
        sr.horizontal = false;

        logContent = contentRect;
    }

    private void CreateDialogueArea(Transform parent)
    {
        GameObject panel = CreatePanel(parent, "DialoguePanel", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.2f, 0.12f), new Vector2(0.8f, 0.44f));
        dialogueNameText = CreateTMP(panel.transform, "Name", "少女", 30, new Vector2(0.02f, 0.8f), new Vector2(0.3f, 0.98f));
        dialogueText = CreateTMP(panel.transform, "Dialogue", "...", 28, new Vector2(0.02f, 0.1f), new Vector2(0.98f, 0.78f));

        GameObject portrait = new GameObject("CharacterUI", typeof(RectTransform), typeof(Image));
        portrait.transform.SetParent(panel.transform, false);
        RectTransform pRect = portrait.GetComponent<RectTransform>();
        pRect.anchorMin = new Vector2(0.8f, 0f);
        pRect.anchorMax = new Vector2(0.98f, 0.98f);
        characterImage = portrait.GetComponent<Image>();
        characterImage.color = new Color(1f, 1f, 1f, 0.15f);
    }

    private void CreateChoicePanel(Transform parent)
    {
        GameObject panel = CreatePanel(parent, "ChoicePanel", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.26f, 0.45f), new Vector2(0.74f, 0.68f));
        choiceButtons = new Button[3];
        for (int i = 0; i < 3; i++)
        {
            GameObject buttonObj = CreateButton(panel.transform, $"ChoiceButton{i + 1}", $"Choice {i + 1}",
                new Vector2(0.05f, 0.68f - i * 0.3f), new Vector2(0.95f, 0.9f - i * 0.3f));
            choiceButtons[i] = buttonObj.GetComponent<Button>();
        }
    }

    private void CreateAffectionPanel(Transform parent)
    {
        GameObject panel = CreatePanel(parent, "AffectionPanel", new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(0.75f, 0f), new Vector2(1f, 0.18f));
        affectionValueText = CreateTMP(panel.transform, "AffectionValue", "0", 28, new Vector2(0.72f, 0.55f), new Vector2(0.98f, 0.95f));

        GameObject sliderObj = new GameObject("AffectionSlider", typeof(RectTransform), typeof(Slider));
        sliderObj.transform.SetParent(panel.transform, false);
        RectTransform sRect = sliderObj.GetComponent<RectTransform>();
        sRect.anchorMin = new Vector2(0.05f, 0.35f);
        sRect.anchorMax = new Vector2(0.95f, 0.7f);

        affectionSlider = sliderObj.GetComponent<Slider>();
        affectionSlider.minValue = -30;
        affectionSlider.maxValue = 30;
    }

    private void CreateIntervenePanel(Transform parent)
    {
        GameObject panel = CreatePanel(parent, "IntervenePanel", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0.2f, 0.15f));
        interveneButton = CreateButton(panel.transform, "InterveneButton", "介入", new Vector2(0.08f, 0.2f), new Vector2(0.92f, 0.85f)).GetComponent<Button>();
    }

    private void CreateFadeOverlay(Transform parent)
    {
        GameObject overlay = new GameObject("FadeOverlay", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
        overlay.transform.SetParent(parent, false);
        StretchFull(overlay.GetComponent<RectTransform>());
        overlay.GetComponent<Image>().color = Color.black;
        fadeOverlay = overlay.GetComponent<CanvasGroup>();
        fadeOverlay.gameObject.SetActive(false);
    }

    private GameObject CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 minNorm, Vector2 maxNorm)
    {
        GameObject panel = new GameObject(name, typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(parent, false);
        RectTransform rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = new Vector2(minNorm.x * 1920f - 960f, minNorm.y * 1080f - 540f);
        rt.offsetMax = new Vector2(maxNorm.x * 1920f - 960f, maxNorm.y * 1080f - 540f);
        panel.GetComponent<Image>().color = _panelColor;
        return panel;
    }

    private GameObject CreateButton(Transform parent, string name, string label, Vector2 min, Vector2 max)
    {
        GameObject buttonObj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObj.transform.SetParent(parent, false);
        RectTransform rt = buttonObj.GetComponent<RectTransform>();
        rt.anchorMin = min;
        rt.anchorMax = max;

        TextMeshProUGUI txt = CreateTMP(buttonObj.transform, "Text", label, 28, new Vector2(0f, 0f), new Vector2(1f, 1f));
        txt.alignment = TextAlignmentOptions.Center;
        return buttonObj;
    }

    private TextMeshProUGUI CreateTMP(Transform parent, string name, string text, int size, Vector2 min, Vector2 max)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = min;
        rt.anchorMax = max;
        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = Color.white;
        return tmp;
    }

    private void StretchFull(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}
