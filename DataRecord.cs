namespace TsvReader;

/// <summary>TSV 一筆資料記錄（自訂類別）</summary>
public class DataRecord
{
    public List<string> Fields { get; }

    public DataRecord(IEnumerable<string> fields)
    {
        Fields = new List<string>(fields);
    }

    public string this[int index] =>
        index >= 0 && index < Fields.Count ? Fields[index] : "";

    public int FieldCount => Fields.Count;

    public override string ToString() => string.Join("\t", Fields);
}

/// <summary>TSV 資料集合（自訂類別集合）</summary>
public class DataCollection
{
    private readonly List<DataRecord> _records = new();

    public List<string> Headers { get; private set; } = new();
    public int Count => _records.Count;
    public bool HasHeader { get; private set; }
    public string FilePath { get; private set; } = "";

    public DataRecord this[int index] => _records[index];

    public IReadOnlyList<DataRecord> Records => _records.AsReadOnly();

    /// <summary>從 TSV 檔案載入</summary>
    public static DataCollection LoadFromFile(string path, bool firstRowIsHeader = true)
    {
        var col = new DataCollection
        {
            FilePath  = path,
            HasHeader = firstRowIsHeader
        };

        var lines = File.ReadAllLines(path, System.Text.Encoding.UTF8);
        if (lines.Length == 0) return col;

        int start = 0;
        if (firstRowIsHeader && lines.Length > 0)
        {
            col.Headers = lines[0].Split('\t').ToList();
            start = 1;
        }

        for (int i = start; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;
            col._records.Add(new DataRecord(lines[i].Split('\t')));
        }

        // 若無標頭，自動產生 Col1, Col2...
        if (!firstRowIsHeader && col._records.Count > 0)
        {
            col.Headers = Enumerable.Range(1, col._records[0].FieldCount)
                                    .Select(i => $"欄位{i}").ToList();
        }

        return col;
    }

    /// <summary>依欄位索引排序</summary>
    public DataCollection SortBy(int colIndex, bool ascending = true)
    {
        var sorted = new DataCollection
        {
            Headers   = new List<string>(Headers),
            HasHeader = HasHeader,
            FilePath  = FilePath
        };
        var list = ascending
            ? _records.OrderBy(r => r[colIndex]).ToList()
            : _records.OrderByDescending(r => r[colIndex]).ToList();
        sorted._records.AddRange(list);
        return sorted;
    }

    /// <summary>依關鍵字搜尋</summary>
    public DataCollection Search(string keyword)
    {
        var result = new DataCollection
        {
            Headers   = new List<string>(Headers),
            HasHeader = HasHeader,
            FilePath  = FilePath
        };
        result._records.AddRange(
            _records.Where(r => r.Fields.Any(f =>
                f.Contains(keyword, StringComparison.OrdinalIgnoreCase))));
        return result;
    }

    /// <summary>取得統計摘要</summary>
    public string GetSummary()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"檔案：{Path.GetFileName(FilePath)}");
        sb.AppendLine($"資料筆數：{Count}");
        sb.AppendLine($"欄位數：{Headers.Count}");
        sb.AppendLine($"欄位名稱：{string.Join("、", Headers)}");
        return sb.ToString();
    }
}
