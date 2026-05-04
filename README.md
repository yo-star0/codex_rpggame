# TimeShift Love RPG (Prototype)

Unity用の1シーン完結プロトタイプです。`MainScene` に空の GameObject を作成し、以下のコンポーネントを追加してください。

- `GameManager`
- `UIManager`
- `DataManager`

再生するとUIはランタイム自動生成され、以下が動作します。

- ログ進行
- 選択肢分岐（好感度変化）
- 介入ボタン
- END分岐（好感度20以上でポジティブ）
- END時暗転＋周回フラグ保存(JSON)

## Prefab化対象

この実装では以下をランタイム生成しています。必要に応じてエディタ上でPrefab化してください。

- LogItem
- ChoiceButton
- CharacterUI
