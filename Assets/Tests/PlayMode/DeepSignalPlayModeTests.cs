using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.SceneManagement;

public class DeepSignalPlayModeTests
{
    private const BindingFlags StaticFlags = BindingFlags.Public | BindingFlags.Static;
    private const BindingFlags InstanceFlags = BindingFlags.Public | BindingFlags.NonPublic |
                                               BindingFlags.Instance;

    private static Type GameType(string name)
    {
        var direct = Type.GetType(name + ", Assembly-CSharp");
        if (direct != null) return direct;
        foreach (var candidate in Assembly.Load("Assembly-CSharp").GetTypes())
            if (candidate.Name == name) return candidate;
        Assert.Fail("Type not found in Assembly-CSharp: " + name);
        return null;
    }

    private static GameObject FindAny(string name)
    {
        foreach (var go in Resources.FindObjectsOfTypeAll<GameObject>())
            if (go.name == name) return go;
        return null;
    }

    private static object CallStatic(Type type, string method, params object[] args)
    {
        var mi = type.GetMethod(method, StaticFlags);
        Assert.IsNotNull(mi, type.Name + "." + method + " missing");
        return mi.Invoke(null, args);
    }

    private static object CallInstance(object target, string method, params object[] args)
    {
        var mi = target.GetType().GetMethod(method, InstanceFlags);
        Assert.IsNotNull(mi, target.GetType().Name + "." + method + " missing");
        return mi.Invoke(target, args);
    }

    private static object GetValue(object target, string name)
    {
        var pi = target.GetType().GetProperty(name, InstanceFlags);
        if (pi != null) return pi.GetValue(target, null);
        var fi = target.GetType().GetField(name, InstanceFlags);
        Assert.IsNotNull(fi, target.GetType().Name + "." + name + " missing");
        return fi.GetValue(target);
    }

    private static object GetStaticValue(Type type, string name)
    {
        var pi = type.GetProperty(name, StaticFlags);
        if (pi != null) return pi.GetValue(null, null);
        var fi = type.GetField(name, StaticFlags);
        Assert.IsNotNull(fi, type.Name + "." + name + " missing");
        return fi.GetValue(null);
    }

    private static IEnumerator WaitForScene(string sceneName)
    {
        int entryFrame = Time.frameCount;
        bool loadedEvent = false;
        UnityEngine.Events.UnityAction<Scene, LoadSceneMode> onLoaded = (scene, mode) =>
        {
            if (scene.name == sceneName) loadedEvent = true;
        };
        SceneManager.sceneLoaded += onLoaded;
        try
        {
            float deadline = Time.realtimeSinceStartup + 8f;
            while (Time.realtimeSinceStartup < deadline)
            {
                Scene active = SceneManager.GetActiveScene();
                // Require at least one frame after entering the wait so queued/deferred loads
                // cannot be mistaken for an already-loaded scene with the same name.
                if (active.name == sceneName && active.isLoaded &&
                    (loadedEvent || Time.frameCount > entryFrame))
                    break;
                yield return null;
            }
            Assert.AreEqual(sceneName, SceneManager.GetActiveScene().name);
            yield return new WaitForSecondsRealtime(0.2f);
        }
        finally
        {
            SceneManager.sceneLoaded -= onLoaded;
        }
    }

    [TearDown]
    public void CleanUp()
    {
        Time.timeScale = 1f;
        CallStatic(GameType("GameProgress"), "Clear");
    }

    [UnityTest]
    public IEnumerator PauseMenuAndCheckpointFlow()
    {
        var progress = GameType("GameProgress");
        CallStatic(progress, "Clear");
        SceneManager.LoadScene("Room");
        yield return WaitForScene("Room");

        var menuGo = GameObject.Find("GameplayMenu");
        Assert.IsNotNull(menuGo, "Runtime gameplay menu should be created");
        object menu = menuGo.GetComponent(GameType("GameplayMenuController"));
        Assert.IsNotNull(menu);
        Assert.IsNotNull(GameObject.Find("DeepSignalAudio"), "Audio manager should auto-initialize");
        Assert.IsFalse(FindAny("Dimmer").activeSelf, "Gameplay should not be dimmed while playing");

        Component maps = (Component)UnityEngine.Object.FindAnyObjectByType(GameType("MapManager"));
        Assert.IsNotNull(maps);
        Assert.AreEqual(1, GetValue(maps, "CurrentMapNumber"));

        CallInstance(menu, "ShowPause");
        yield return null;
        Assert.AreEqual(0f, Time.timeScale);
        Assert.IsTrue(FindAny("PausePanel").activeSelf);
        Assert.IsTrue(FindAny("Dimmer").activeSelf);
        Assert.IsFalse(FindAny("EndingPanel").activeSelf);
        Assert.IsTrue((bool)GetStaticValue(GameType("GameplayMenuController"), "IsMenuOpen"));

        CallInstance(menu, "Resume");
        yield return null;
        Assert.AreEqual(1f, Time.timeScale);
        Assert.IsFalse(FindAny("PausePanel").activeSelf);
        Assert.IsFalse(FindAny("Dimmer").activeSelf);

        Assert.AreEqual(true, CallInstance(maps, "MoveToMap", 2));
        yield return new WaitForSeconds(0.7f);
        Assert.AreEqual(3, GetValue(maps, "CurrentMapNumber"));
        Assert.AreEqual(2, CallStatic(progress, "GetSavedMap"));
        Assert.AreEqual(0f, GameObject.FindWithTag("User").GetComponent<Rigidbody2D>().gravityScale);
        Assert.AreEqual(3, GetValue(GameObject.FindWithTag("User").GetComponent(GameType("PlayerMovecs")), "MapIndex"));

        // TEMP: the ending overlay is disabled on map 4 (End Room), so play continues normally.
        Assert.AreEqual(true, CallInstance(maps, "MoveToEnd"));
        yield return new WaitForSeconds(0.7f);
        Assert.AreEqual(1f, Time.timeScale);
        Assert.IsFalse(FindAny("EndingPanel").activeSelf);
        Assert.IsFalse(FindAny("Dimmer").activeSelf);
        Assert.IsFalse(FindAny("PausePanel").activeSelf);
        Assert.AreEqual(false, GetStaticValue(GameType("GameplayMenuController"), "IsMenuOpen"));
        Assert.AreEqual(true, GetStaticValue(progress, "IsCompleted"));

        CallInstance(menu, "PlayAgain");
        yield return WaitForScene("Room");
        Assert.AreEqual(1f, Time.timeScale);
        Assert.IsFalse(FindAny("Dimmer").activeSelf);
        Assert.AreEqual(0, CallStatic(progress, "GetSavedMap"));
        Assert.AreEqual(1, GetValue(UnityEngine.Object.FindAnyObjectByType(GameType("MapManager")), "CurrentMapNumber"));
    }

    [UnityTest]
    public IEnumerator ContinueFromCheckpointOnMainMenu()
    {
        var progress = GameType("GameProgress");
        CallStatic(progress, "SaveMap", 1);

        SceneManager.LoadScene("Mains");
        yield return WaitForScene("Mains");

        var play = GameObject.Find("PlayButton");
        Assert.IsNotNull(play);
        var label = play.transform.Find("Label").GetComponent<TMPro.TMP_Text>();
        Assert.AreEqual("CONTINUE // MAP 2", label.text);
        var newGame = GameObject.Find("NewGameButton");
        Assert.IsNotNull(newGame, "NEW GAME button should appear when a checkpoint exists");
        Assert.AreEqual("NEW GAME", newGame.transform.Find("Label").GetComponent<TMPro.TMP_Text>().text);

        // All five buttons must be spaced vertically without overlapping.
        string[] buttonNames = { "PlayButton", "NewGameButton", "SettingsButton", "CreditsButton", "QuitButton" };
        float[] expectedY = { 0f, -62f, -124f, -186f, -248f };
        for (int i = 0; i < buttonNames.Length; i++)
        {
            var rect = GameObject.Find(buttonNames[i]).GetComponent<RectTransform>();
            Assert.AreEqual(expectedY[i], rect.anchoredPosition.y, 0.01f,
                buttonNames[i] + " should not overlap other menu buttons");
        }

        Component menuController = (Component)UnityEngine.Object.FindAnyObjectByType(GameType("MainMenuController"));
        Assert.IsNotNull(menuController);
        CallInstance(menuController, "PlayGame");
        yield return WaitForScene("Room");

        Component maps = (Component)UnityEngine.Object.FindAnyObjectByType(GameType("MapManager"));
        Assert.IsNotNull(maps);
        Assert.AreEqual(2, GetValue(maps, "CurrentMapNumber"));
        // Room 2 keeps the scene's default gravity; gravity 0 applies only to Room 3 (CurrentMap == 2).
        Assert.AreEqual((float)GetValue(maps, "DefaultGravity"),
            GameObject.FindWithTag("User").GetComponent<Rigidbody2D>().gravityScale);
        Assert.AreEqual(2, GetValue(GameObject.FindWithTag("User").GetComponent(GameType("PlayerMovecs")), "MapIndex"));
    }
}
