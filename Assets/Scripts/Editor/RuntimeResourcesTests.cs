#if UNITY_EDITOR
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Tokimemo.Simulation;
using UnityEngine;

/// <summary>
/// Aset yang dimuat GameManager lewat Resources.Load harus benar-benar berada di folder
/// Resources sebagai Sprite. Kalau tidak, latar hanya berganti di Editor dan gagal diam-diam di build.
/// </summary>
[TestFixture]
public class RuntimeResourcesTests
{
    [TestCase("Textures/ingame_bedroom_bg")]
    [TestCase("Textures/campus_gate_bg")]
    [TestCase("Textures/dialogue_hallway_sunset_bg")]
    [TestCase("Textures/Backgrounds/bg_dorm_room_night")]
    [TestCase("Textures/Backgrounds/bg_campus_walkway")]
    [TestCase("Textures/Backgrounds/bg_dorm_lobby")]
    [TestCase("Textures/Backgrounds/bg_classroom_lecture")]
    [TestCase("Textures/Backgrounds/bg_it_lab")]
    [TestCase("Textures/Backgrounds/bg_campus_canteen")]
    [TestCase("Textures/Backgrounds/bg_library")]
    [TestCase("Textures/Backgrounds/bg_professor_office")]
    public void BackgroundSprite_IsLoadableFromResources(string resPath)
    {
        Assert.IsNotNull(Resources.Load<Sprite>(resPath), $"Sprite '{resPath}' tidak ditemukan di Resources.");
    }

    [Test]
    public void BedroomNightResolution_ReturnsNightSpriteAtMalam()
    {
        string resolved = GameManager.ResolveBackgroundResourcePath("Textures/ingame_bedroom_bg", TimeBlock.Malam);
        Assert.AreEqual("Textures/Backgrounds/bg_dorm_room_night", resolved);
        Assert.IsNotNull(Resources.Load<Sprite>(resolved));
    }

    [Test]
    public void AllDatabaseBgTextures_ResolveToValidResourcesSprite()
    {
        string dbPath = Path.Combine(Application.streamingAssetsPath, "game_database.db");
        Assert.IsTrue(File.Exists(dbPath), "game_database.db tidak ditemukan di StreamingAssets.");

        int checkedCount = 0;
        using (var conn = new SQLiteConnection("Data Source=" + dbPath + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT DISTINCT bg_texture FROM tbl_dialogue_nodes WHERE bg_texture IS NOT NULL AND TRIM(bg_texture) <> '';";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string rawPath = reader.GetString(0).Trim();
                        string resolved = GameManager.ResolveBackgroundResourcePath(rawPath, TimeBlock.Pagi);
                        Assert.IsNotNull(Resources.Load<Sprite>(resolved),
                            $"bg_texture '{rawPath}' -> '{resolved}' gagal dimuat dari Resources.");
                        checkedCount++;
                    }
                }
            }
        }

        Assert.GreaterOrEqual(checkedCount, 10, "Ekspektasi minimal 10 variasi bg_texture aktif di tbl_dialogue_nodes.");
    }

    [TestCase("Character/Xiang Bai/Xiang Bai")]
    [TestCase("Character/Li Haoran/Li Haoran")]
    [TestCase("Character/Yang Mei/Yang Mei")]
    [TestCase("Character/Edelweiss/Edelweiss")]
    public void MainCharacterSprite_IsLoadableFromResources(string resPath)
    {
        Assert.IsNotNull(Resources.Load<Sprite>(resPath), $"Sprite karakter '{resPath}' tidak ditemukan di Resources.");
    }

    [Test]
    public void Database_ContainsNoTodoNarasiPlaceholderText()
    {
        string dbPath = Path.Combine(Application.streamingAssetsPath, "game_database.db");
        Assert.IsTrue(File.Exists(dbPath), "game_database.db tidak ditemukan di StreamingAssets.");

        using (var conn = new SQLiteConnection("Data Source=" + dbPath + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM tbl_dialogue_nodes WHERE UPPER(COALESCE(dialogue_text, '')) LIKE '%TODO-NARASI%' OR UPPER(COALESCE(dialogue_text, '')) LIKE '%PLACEHOLDER%';";
                Assert.AreEqual(0L, System.Convert.ToInt64(cmd.ExecuteScalar()), "Masih ada tag [TODO-NARASI]/PLACEHOLDER di tbl_dialogue_nodes.");

                cmd.CommandText = "SELECT COUNT(*) FROM tbl_dialogue_options WHERE UPPER(COALESCE(option_text, '')) LIKE '%TODO-NARASI%' OR UPPER(COALESCE(option_text, '')) LIKE '%PLACEHOLDER%';";
                Assert.AreEqual(0L, System.Convert.ToInt64(cmd.ExecuteScalar()), "Masih ada tag [TODO-NARASI]/PLACEHOLDER di tbl_dialogue_options.");

                cmd.CommandText = "SELECT COUNT(*) FROM tbl_events WHERE UPPER(COALESCE(toast_text, '')) LIKE '%TODO-NARASI%' OR UPPER(COALESCE(toast_text, '')) LIKE '%PLACEHOLDER%';";
                Assert.AreEqual(0L, System.Convert.ToInt64(cmd.ExecuteScalar()), "Masih ada tag [TODO-NARASI]/PLACEHOLDER di tbl_events.toast_text.");
            }
        }
    }

    private static readonly Regex ForbiddenRealWorldNames = new Regex(
        @"Q[iī]ngd[aǎ]o|青岛|D[aà]b[aà]od[aǎ]o|大鲍岛|Santo\s+Mikael|SDUST|Sh[aā]nd[oō]ng|Hu[aá]ngd[aǎ]o|黄岛|Zh[aà]nqi[aá]o|栈桥|" +
        @"WeChat|W[eē]ix[iì]n|微信|WeTalk|Alipay|Zh[iī]f[uù]b[aǎ]o|支付宝|Taobao|T[aá]ob[aǎ]o|淘宝|Baidu|B[aǎ]id[uù]|百度|" +
        @"\bDidi\b|\bD[iī]d[iī]\b|滴滴|12306|Xu[eé]x[ií]t[oō]ng|学习通|Honor\s+of\s+Kings|王者荣耀",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    [Test]
    public void Database_ContainsNoRealWorldBrandOrCityNames()
    {
        string dbPath = Path.Combine(Application.streamingAssetsPath, "game_database.db");
        Assert.IsTrue(File.Exists(dbPath), "game_database.db tidak ditemukan di StreamingAssets.");

        var queries = new (string label, string sql)[]
        {
            ("tbl_dialogue_nodes.speaker_name", "SELECT node_id, COALESCE(speaker_name, '') FROM tbl_dialogue_nodes;"),
            ("tbl_dialogue_nodes.dialogue_text", "SELECT node_id, COALESCE(dialogue_text, '') FROM tbl_dialogue_nodes;"),
            ("tbl_dialogue_options.option_text", "SELECT option_id, COALESCE(option_text, '') FROM tbl_dialogue_options;"),
            ("tbl_activities.activity_name", "SELECT activity_code, COALESCE(activity_name, '') FROM tbl_activities;"),
            ("tbl_activities.description", "SELECT activity_code, COALESCE(description, '') FROM tbl_activities;"),
            ("tbl_events.event_title", "SELECT event_id, COALESCE(event_title, '') FROM tbl_events;"),
            ("tbl_events.toast_text", "SELECT event_id, COALESCE(toast_text, '') FROM tbl_events;"),
            ("tbl_game_events.event_name", "SELECT event_id, COALESCE(event_name, '') FROM tbl_game_events;"),
            ("tbl_game_events.toast_text", "SELECT event_id, COALESCE(toast_text, '') FROM tbl_game_events;")
        };

        var violations = new List<string>();
        using (var conn = new SQLiteConnection("Data Source=" + dbPath + ";Version=3;"))
        {
            conn.Open();
            foreach (var (label, sql) in queries)
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string id = reader.GetValue(0)?.ToString() ?? "";
                            string text = reader.GetString(1);
                            var m = ForbiddenRealWorldNames.Match(text);
                            if (m.Success)
                            {
                                violations.Add($"{label}[{id}] memuat '{m.Value}'");
                            }
                        }
                    }
                }
            }
        }

        Assert.IsEmpty(violations,
            "Masih ditemukan nama kota/kampus/landmark/aplikasi nyata pada teks pemain di DB:\n" +
            string.Join("\n", violations));
    }

    [Test]
    public void CodebasePlayerFacingStrings_ContainNoRealWorldBrandOrCityNames()
    {
        var violations = new List<string>();

        // 1. Label pilihan aplikasi lokal UR-05 (SimState.AllLocalApps)
        CollectionAssert.AreEqual(
            new[] { "Tongxin Pay", "Huipay", "Xiaoshi", "Peta Dituyun" },
            SimState.AllLocalApps,
            "SimState.AllLocalApps (label UR-05) harus memakai nama fiksi sesuai README.");
        foreach (string app in SimState.AllLocalApps)
        {
            var m = ForbiddenRealWorldNames.Match(app);
            if (m.Success) violations.Add($"SimState.AllLocalApps memuat '{m.Value}' ({app})");
        }

        // 2. Katalog fallback aktivitas C# (ActivityDefinition.CreateDefaultV1Catalog)
        foreach (var kv in ActivityDefinition.CreateDefaultV1Catalog())
        {
            var def = kv.Value;
            var mName = ForbiddenRealWorldNames.Match(def.activityName ?? "");
            if (mName.Success) violations.Add($"ActivityDefinition[{kv.Key}].activityName memuat '{mName.Value}'");
            var mDesc = ForbiddenRealWorldNames.Match(def.description ?? "");
            if (mDesc.Success) violations.Add($"ActivityDefinition[{kv.Key}].description memuat '{mDesc.Value}'");
        }

        // 3. String literal pada skrip UI (kecuali nama GameObject internal sesuai README)
        string uiDir = Path.Combine(Application.dataPath, "Scripts", "UI");
        var allowedInternalLiterals = new HashSet<string>(System.StringComparer.Ordinal)
        {
            "Panel_WeChatComposerModal"
        };
        var stringLiteralRegex = new Regex("\"((?:[^\"\\\\]|\\\\.)*)\"", RegexOptions.Compiled);

        if (Directory.Exists(uiDir))
        {
            foreach (string file in Directory.GetFiles(uiDir, "*.cs", SearchOption.AllDirectories))
            {
                string fileName = Path.GetFileName(file);
                string[] lines = File.ReadAllLines(file);
                for (int i = 0; i < lines.Length; i++)
                {
                    foreach (Match sm in stringLiteralRegex.Matches(lines[i]))
                    {
                        string literal = sm.Groups[1].Value;
                        if (allowedInternalLiterals.Contains(literal)) continue;
                        var m = ForbiddenRealWorldNames.Match(literal);
                        if (m.Success)
                        {
                            violations.Add($"{fileName}:{i + 1} memuat '{m.Value}' dalam \"{literal}\"");
                        }
                    }
                }
            }
        }

        Assert.IsEmpty(violations,
            "Masih ditemukan nama kota/kampus/landmark/aplikasi nyata pada string kode C# yang tampil ke pemain/UI:\n" +
            string.Join("\n", violations));
    }
}
#endif
