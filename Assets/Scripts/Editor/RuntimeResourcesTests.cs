#if UNITY_EDITOR
using System.Data.SQLite;
using System.IO;
using NUnit.Framework;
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
}
#endif
