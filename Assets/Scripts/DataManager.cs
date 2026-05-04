using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class DataManager : MonoBehaviour
{
    private const string SaveFileName = "timeshift_save.json";

    [System.Serializable]
    public class SaveData
    {
        public int affection;
        public bool loopFlag;
        public int currentIndex;
    }

    public List<LogData> BuildPrototypeLogs()
    {
        return new List<LogData>
        {
            new LogData
            {
                day = 1,
                text = "少女『森に行かないで…』",
                canIntervene = true,
                affectionChange = 0,
                branchId = 0,
                choices = new[] {"A: 信じる", "B: 無視", "C: 様子を見る"},
                choiceAffectionChanges = new[] { 10, -10, 0 },
                choiceBranchIds = new[] { 1, 2, 3 }
            },
            new LogData
            {
                day = 2,
                text = "Day2: 森へ進む（分岐あり）",
                canIntervene = false,
                affectionChange = 0,
                branchId = 0
            },
            new LogData
            {
                day = 3,
                text = "魔物が襲来。少女が危ない！",
                canIntervene = true,
                affectionChange = 0,
                branchId = 0,
                choices = new[] {"A: 少女を守る", "B: 勇者優先", "C: 何もしない"},
                choiceAffectionChanges = new[] { 12, -5, -10 },
                choiceBranchIds = new[] { 4, 5, 6 }
            },
            new LogData
            {
                day = 5,
                text = "Day5: 少女が消える",
                canIntervene = false,
                affectionChange = 0,
                branchId = 0
            }
        };
    }

    public void SaveGame(SaveData data)
    {
        string path = Path.Combine(Application.persistentDataPath, SaveFileName);
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);
    }

    public SaveData LoadGame()
    {
        string path = Path.Combine(Application.persistentDataPath, SaveFileName);
        if (!File.Exists(path)) return null;

        string json = File.ReadAllText(path);
        return JsonUtility.FromJson<SaveData>(json);
    }
}
