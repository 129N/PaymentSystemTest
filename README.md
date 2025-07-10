# PaymentSystemTest

The Database Test system is on C#.
# 勤務表と支払い管理ツール（C# WinForms）

このアプリケーションは、勤務データを読み込んで編集し、支払い処理をサポートするための **C# WinForms** アプリケーションです。
This application is a **C# WinForms** tool designed for managing work sheets and calculating payment based on logged work time.

## 主な機能/Features

- 勤務表（Worksheet）の読み込みと編集 / Load and edit work sheets from external files
- 編集内容を保存し、支払い処理へと連携 / Track and store edited data
- 支払いの合計時間の計算と表示 / Calculate total payment time
- 支払い画面への切り替え（Payment）/ Switch to a dedicated payment window after editing


## 使用技術 / Technologies Used

- C# (.NET Framework)
- WinForms UI Framework
- File I/O for reading work data
- Event handling and multi-form interaction

## 使い方 /  How to Use

1. アプリを起動します。
2. メニューから `Load Sheet` を選び、勤務表ファイルを読み込みます。
3. `Worksheet` メニューが有効化され、勤務内容の編集が可能になります。
4. 編集後に保存すると `Payment` メニューが有効化され、支払い画面で勤務時間の合計が確認できます。

1. Launch the application.
2. Select `Load Sheet` from the menu and choose a work file.
3. The `Worksheet` menu becomes enabled — allowing you to edit records.
4. After saving the edits, the `Payment` menu is enabled to review and calculate payment.



