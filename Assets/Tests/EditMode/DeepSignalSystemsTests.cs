using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class DeepSignalSystemsTests
{
    private static Type ProgressType => Type.GetType("GameProgress, Assembly-CSharp");

    private static object Call(string method, params object[] args)
    {
        Assert.IsNotNull(ProgressType, "GameProgress type not found in Assembly-CSharp");
        var mi = ProgressType.GetMethod(method, BindingFlags.Public | BindingFlags.Static);
        Assert.IsNotNull(mi, "GameProgress." + method + " not found");
        return mi.Invoke(null, args);
    }

    private static bool GetBool(string property)
    {
        var pi = ProgressType.GetProperty(property, BindingFlags.Public | BindingFlags.Static);
        Assert.IsNotNull(pi, "GameProgress." + property + " not found");
        return (bool)pi.GetValue(null);
    }

    [TearDown]
    public void CleanUp()
    {
        if (ProgressType != null) Call("Clear");
    }

    [Test]
    public void CheckpointSavesAndRestoresMap()
    {
        Call("Clear");
        Assert.AreEqual(0, Call("GetStartMap"));
        Assert.IsFalse(GetBool("HasCheckpoint"));

        Call("SaveMap", 1);
        Assert.AreEqual(1, Call("GetSavedMap"));
        Assert.AreEqual(1, Call("GetStartMap"));
        Assert.IsTrue(GetBool("HasCheckpoint"));
        Assert.IsFalse(GetBool("IsCompleted"));

        Call("SaveCompleted");
        Assert.IsTrue(GetBool("IsCompleted"));
        Assert.AreEqual(0, Call("GetStartMap"));
        Assert.IsTrue(GetBool("HasCheckpoint"));

        Call("Clear");
        Assert.AreEqual(0, Call("GetSavedMap"));
        Assert.IsFalse(GetBool("IsCompleted"));
        Assert.IsFalse(GetBool("HasCheckpoint"));
    }

    [Test]
    public void SoundEffectsAreAvailableAsResources()
    {
        string[] clips =
        {
            "portal_teleport", "laser_connect", "failure",
            "door_open", "ui_click", "victory"
        };

        foreach (string name in clips)
        {
            AudioClip clip = Resources.Load<AudioClip>("Audio/" + name);
            Assert.IsNotNull(clip, "Missing audio clip: " + name);
            Assert.Greater(clip.length, 0.05f, "Empty audio clip: " + name);
        }
    }

    [Test]
    public void MenuAndGameplayScenesAreInBuildSettings()
    {
#if UNITY_EDITOR
        bool hasMains = false;
        bool hasRoom = false;
        foreach (var scene in EditorBuildSettings.scenes)
        {
            if (scene.path == "Assets/Scenes/Mains.unity") hasMains = true;
            if (scene.path == "Assets/Scenes/Room.unity") hasRoom = true;
        }

        Assert.IsTrue(hasMains, "Mains.unity must be in EditorBuildSettings");
        Assert.IsTrue(hasRoom, "Room.unity must be in EditorBuildSettings");
        Assert.IsTrue(EditorBuildSettings.scenes[0].path.Contains("Mains"),
            "Mains.unity should be the first scene");
#endif
    }
}
