#if UNITY_EDITOR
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
    [TestCase("Textures/dialogue_hallway_sunset_bg")]
    public void BackgroundSprite_IsLoadableFromResources(string resPath)
    {
        Assert.IsNotNull(Resources.Load<Sprite>(resPath), $"Sprite '{resPath}' tidak ditemukan di Resources.");
    }
}
#endif
