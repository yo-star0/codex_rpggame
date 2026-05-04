using System;

[Serializable]
public class LogData
{
    public int day;
    public string text;
    public bool canIntervene;
    public int affectionChange;
    public int branchId;
    public string[] choices;
    public int[] choiceAffectionChanges;
    public int[] choiceBranchIds;

    public bool HasChoices => choices != null && choices.Length > 0;
}
