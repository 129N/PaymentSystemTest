# PaymentSystemTest

The Database Test system is on C#.
# 勤務表と支払い管理ツール（C# WinForms）/ PaymentSystemTest

This is a **C# WinForms** application for managing work records and calculating payments based on a user-selected work list.
これは、**C# WinForms** を用いた勤務記録・支払い計算のためのツールです。

## 主な機能/Features

- `sheet.txt` から勤務表データを読み込む（セミコロン区切り）/ Load the worksheet data from sheet.txt
- 勤務内容（作業名・所要時間・材料費）の確認・編集 / Display work name, required time, and material costs
- チェックボックスによる作業選択と支払い対象の絞り込み / - Checkboxes to select tasks and narrow down payment targets
- 選択された作業に基づく支払い額の合計計算（時間 + 材料費）/ Calculate total payment based on work selected (time + materials)
- フォーム間の連携とイベント駆動によるデータ更新 / Collaboration between forms and event-driven data update


---

## 使用技術 / Technologies Used

- `C#` (.NET Framework)
- `WinForms` UI Framework
- ファイル入出力 / File I/O
- カスタムイベント処理 / Event Handling
- 複数フォーム間のデータ共有 / Data sharing between forms

  
## 使い方 /  How to Use

1. アプリを起動し、`Load Sheet` メニューから `sheet.txt` を選択  
   Launch the app and choose `sheet.txt` from the `Load Sheet` menu.

2. 勤務表が読み込まれ、`Worksheet` メニューが有効になります  
   The `Worksheet` menu becomes active after loading.

3. 必要な作業にチェックを入れて `Save` をクリックすると、  
   選択された作業のみが `Payment` に渡されます  
   Select work items via checkboxes and click `Save` to continue.

4. `Payment` 画面で合計支払い金額（材料費＋サービス料）を確認  
   Confirm total payment cost in the `Payment` view.

---

## フォルダ構成 / Folder Structure

- `Form1.cs`：メインメニューと画面遷移の管理 / main display, manages all functions.
- `worksheet.cs`：勤務内容の表示・選択画面 / selection view and denote thier working contents.
- `Payment.cs`：支払い計算画面（未提示）/ payment view
- `Work.cs`：勤務データ構造の定義 / define working data
- `Loader.cs`：テキストファイルの読み込みロジック / the logic the text file.
- `common.cs`：金額計算用の補助関数（切り上げ処理含む） /  Auxiliary functions for calculating amounts

