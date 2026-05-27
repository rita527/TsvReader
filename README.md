# 📄 TSV 資料檔讀取程式

視窗程式設計(II) 上課練習(7) — TSV Data File Reader

## 功能介紹

- 📂 **開啟 TSV/TXT 檔案**（支援拖放）
- 📊 **DataGridView 顯示資料**（自動欄寬）
- 🔍 **關鍵字搜尋**（全欄位搜尋）
- ↑↓ **排序功能**（升冪/降冪，點欄位標頭也可排序）
- 📋 **資料摘要**：顯示筆數、欄位、前3筆預覽
- 🗒 **內建範例資料**（學生成績 TSV）
- 🧩 **自訂類別集合**：DataRecord、DataCollection

## 執行方式

```bash
dotnet run
```

## 自訂類別說明

| 類別 | 功能 |
|------|------|
| `DataRecord` | 儲存 TSV 一筆資料，支援索引存取欄位 |
| `DataCollection` | 管理多筆 DataRecord，提供載入、搜尋、排序功能 |

## 操作說明

1. 點「📂 開啟 TSV」或直接拖放 `.tsv` 檔案
2. 點「🗒 範例資料」查看內建示範
3. 在搜尋框輸入關鍵字後按 Enter 或點「🔍 搜尋」
4. 點欄位標頭或選排序欄位後點↑↓按鈕排序

## 專案結構

```
TsvReader/
├── TsvReader.csproj
├── Program.cs         # 進入點
├── DataRecord.cs      # 自訂類別：DataRecord + DataCollection
├── MainForm.cs        # 主視窗 + 互動邏輯
├── .gitignore
└── README.md
```
