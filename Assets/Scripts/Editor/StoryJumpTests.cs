#if UNITY_EDITOR
using System;
using System.Data.SQLite;
using System.IO;
using NUnit.Framework;
using Tokimemo.Simulation;
using UnityEngine;

/// <summary>
/// EditMode test untuk penyiapan sesi StoryJumpWindow. Bekerja pada salinan di folder temp;
/// DB project dan DB runtime tidak pernah ditulis.
/// </summary>
[TestFixture]
public class StoryJumpTests
{
    private string _dir;
    private string _db;
    private static string Template => Path.Combine(Application.streamingAssetsPath, "game_database.db");

    [SetUp]
    public void CreateTempDb()
    {
        _dir = Path.Combine(Path.GetTempPath(), "story_jump_test_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_dir);
        _db = Path.Combine(_dir, "game_database.db");
        File.Copy(Template, _db);
    }

    [TearDown]
    public void DeleteTempDir()
    {
        CalendarDays.ResetToDefault();
        NpcPresence.ResetToDefault();
        SQLiteConnection.ClearAllPools();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        try { Directory.Delete(_dir, true); } catch (IOException) { }
    }

    private long Scalar(string sql)
    {
        using (var conn = new SQLiteConnection("Data Source=" + _db + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = sql;
                return Convert.ToInt64(cmd.ExecuteScalar());
            }
        }
    }

    [Test]
    public void PrepareEvent_StMs4_CarriesEarlierStoryAndLeavesSavesAlone()
    {
        Scalar("INSERT OR REPLACE INTO tbl_save_metadata (slot_id, slot_title, current_day, time_block, ph_snapshot, mh_snapshot) " +
               "VALUES (3, 'Slot Pemain', 12, 'Siang', 70, 60); SELECT 0;");
        long savesBefore = Scalar("SELECT COUNT(*) FROM tbl_save_metadata;");
        GameEvent ms4 = StoryJumpWindow.LoadEvents(Template).Find(e => e.eventId == 1503);

        var when = StoryJumpWindow.PrepareEvent(Template, _db, ms4);

        Assert.That(when.day, Is.InRange(45, 47));
        Assert.AreEqual(when.day, Scalar("SELECT current_day FROM tbl_player_profile WHERE player_id = 1;"));
        Assert.AreEqual(1, Scalar("SELECT flag_value FROM tbl_story_flags WHERE flag_name = 'ms3_selesai';"));
        Assert.AreEqual(1, Scalar("SELECT flag_value FROM tbl_story_flags WHERE flag_name = 'prologue_completed';"));
        Assert.AreEqual(1, Scalar("SELECT is_completed FROM tbl_events WHERE event_id = 1502;"));
        Assert.AreEqual(0, Scalar("SELECT is_completed FROM tbl_events WHERE event_id = 1503;"), "Event tujuan belum boleh selesai.");
        Assert.AreEqual(0, Scalar($"SELECT COUNT(*) FROM tbl_event_log WHERE day >= {when.day};"), "Hari tujuan belum dimainkan.");
        Assert.AreEqual(savesBefore, Scalar("SELECT COUNT(*) FROM tbl_save_metadata;"));
        Assert.AreEqual(12, Scalar("SELECT current_day FROM tbl_save_metadata WHERE slot_id = 3;"), "Slot simpanan tidak boleh berubah.");
    }

    [Test]
    public void FindDay_EveryActiveEvent_StaysInsideItsDayRange()
    {
        var sim = new StoryJumpWindow.Sim(Template);
        var events = StoryJumpWindow.LoadEvents(Template);
        Assert.IsNotEmpty(events);
        foreach (GameEvent e in events)
        {
            int day = sim.FindDay(e).day;
            Assert.That(day, Is.InRange(Mathf.Max(1, e.minDay), e.maxDay), $"{e.eventTitle} (#{e.eventId})");
        }
    }
}
#endif
