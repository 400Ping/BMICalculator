# BMI Calculator

簡單的 C# Windows Forms BMI 計算機範例專案。

這個專案提供基本的 BMI 計算、輸入驗證、結果分類顯示，另外加入了深夜模式切換。

## Screenshots

### 日間模式

![BMI Calculator Light Mode](docs/images/bmi-light-mode.png)

### 深夜模式

![BMI Calculator Dark Mode](docs/images/bmi-dark-mode.png)

### 計算結果

![BMI Calculator Result Dialog](docs/images/bmi-result-dialog.png)

## Features

- 輸入身高（cm）與體重（kg）後計算 BMI
- 使用 `double.TryParse` 驗證輸入內容
- 防止非數字、空值與小於等於 0 的輸入
- 顯示 BMI 數值與中文分類結果
- 依 BMI 分類改變結果區塊顏色
- 使用 `MessageBox` 顯示計算結果與提示圖示
- 支援 Enter 快速觸發計算
- 支援深夜模式切換

## Tech Stack

- C#
- .NET Framework Windows Forms
- Visual Studio on Windows

## Project Structure

```text
BMI.slnx
BMI/
  Program.cs
  frmBMI.cs
  frmBMI.Designer.cs
  frmBMI.resx
  BMI.csproj
```

## Run Locally

1. 在 Windows 上安裝 Visual Studio
2. 安裝 `.NET 桌面開發` 工作負載
3. 開啟 `BMI.slnx`
4. 直接執行專案

## How It Works

1. 輸入身高與體重
2. 程式先檢查輸入是否為有效數字
3. 將身高從公分轉成公尺
4. 使用公式計算 BMI

```text
BMI = 體重(kg) / 身高(m)^2
```

5. 根據結果顯示分類與顏色

## 深夜模式

專案右下角提供 `夜間模式` 切換按鈕，按下後會切換成深色介面，再次按下會切回 `日間模式`。

深夜模式目前會調整：

- 表單背景色
- `GroupBox`、`Label`、`TextBox` 的前景與背景顏色
- 一般按鈕與切換按鈕的顏色樣式
- 視窗縮放後，切換按鈕會維持在右下角位置

這個功能的實作主要在 [BMI/frmBMI.cs](/Users/jiec/視窗/BMI/frmBMI.cs) 中的 `ApplyDarkMode`、`UpdateControlColors` 與 `btnToggleDark_Click`。

## BMI Categories

| BMI 範圍 | 分類 |
| --- | --- |
| `< 18.5` | 體重過輕 |
| `18.5 ~ < 24` | 健康體位 |
| `24 ~ < 27` | 體位過重 |
| `27 ~ < 30` | 輕度肥胖 |
| `30 ~ < 35` | 中度肥胖 |
| `>= 35` | 重度肥胖 |

## Notes

- 這個專案是 Windows Forms，所以需要 Windows 環境執行。
- `Visual Studio for Mac` 已停止支援，macOS 上無法直接使用 WinForms 設計與執行流程。
- 如果你使用 Mac，建議改在 Windows、虛擬機或遠端 Windows 環境中開啟此專案。

## Author

- GitHub: [400Ping](https://github.com/400Ping)
