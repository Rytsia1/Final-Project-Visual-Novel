#if UNITY_EDITOR
using UnityEditor;
using Tokimemo.Simulation;

/// <summary>
/// Mendaftarkan penyedia SimEventDataset dari SQLite agar HeadlessSimulationRunner
/// otomatis mengevaluasi tbl_events saat dipanggil dari menu Editor maupun tes EditMode.
/// </summary>
[InitializeOnLoad]
public static class SimEventDatasetEditorRegistrar
{
    static SimEventDatasetEditorRegistrar()
    {
        EnsureRegistered();
    }

    public static void EnsureRegistered()
    {
        SimEventDatasetLoader.SyncCalendarDaysFromSqliteFile(SimEventDatasetLoader.DefaultDatabasePath);
        SimEventDatasetLoader.SyncNpcPresenceFromSqliteFile(SimEventDatasetLoader.DefaultDatabasePath);
        if (HeadlessSimulationRunner.DefaultEventDatasetProvider == null)
        {
            HeadlessSimulationRunner.DefaultEventDatasetProvider = () => SimEventDatasetLoader.LoadDefault();
        }
    }
}
#endif
