using System.IO;
using System.IO.Compression;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class StackBuild
{
    const string Main = "Assets/Scenes/Main.unity";
    const string Output = "Builds/MidnightStacks";
    static StackBuild()
    {
        EditorSceneManager.sceneOpened += (scene, mode) => Prepare(scene);
        EditorApplication.delayCall += () => Prepare(SceneManager.GetActiveScene());
    }

    static void Prepare(Scene scene)
    {
        if (!scene.isLoaded || scene.path != Main || EditorApplication.isPlayingOrWillChangePlaymode) return;
        foreach(var root in scene.GetRootGameObjects())
        {
            var stage = root.GetComponent<LibraryStage>();
            if (!stage || stage.transform.Find("Ground")) continue;
            if (!AssetDatabase.IsValidFolder("Assets/Stacks")) AssetDatabase.CreateFolder("Assets","Stacks");
            Tile[] tiles = new Tile[LibraryStage.TileCount];
            for(int i=0;i<tiles.Length;i++)
            {
                string path="Assets/Stacks/Tile"+i+".asset";
                tiles[i] = AssetDatabase.LoadAssetAtPath<Tile>(path);
                if (tiles[i]) continue;
                var tile = ScriptableObject.CreateInstance<Tile>();
                tile.sprite = stage.art[i];
                tile.colliderType = Tile.ColliderType.Grid;
                AssetDatabase.CreateAsset(tile,path);
                tiles[i]=tile;
            }
            stage.CreateStage(tiles);
            EditorSceneManager.MarkSceneDirty(scene);
            MakePalette(tiles);
        }
    }

    static void MakePalette(Tile[] tiles)
    {
        const string path="Assets/Stacks/Bookshop.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path)) return;
        var grid=new GameObject("Bookshop",typeof(Grid));
        var layer=new GameObject("Tiles");
        layer.transform.SetParent(grid.transform,false);
        var map=layer.AddComponent<Tilemap>();
        layer.AddComponent<TilemapRenderer>();
        for(int i=0;i<tiles.Length;i++) map.SetTile(new Vector3Int(i,0,0),tiles[i]);
        PrefabUtility.SaveAsPrefabAsset(grid,path);
        Object.DestroyImmediate(grid);
        foreach(var assembly in System.AppDomain.CurrentDomain.GetAssemblies())
        {
            var type=assembly.GetType("UnityEditor.GridPalette") ?? assembly.GetType("UnityEditor.Tilemaps.GridPalette");
            if (type==null || !typeof(ScriptableObject).IsAssignableFrom(type)) continue;
            var settings=ScriptableObject.CreateInstance(type);
            settings.name="Palette Settings";
            AssetDatabase.AddObjectToAsset(settings,path);
            break;
        }
        AssetDatabase.SaveAssets();
    }

    [MenuItem("MG6/Build Web for itch.io")]
    public static void ExportWeb()
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
            throw new BuildFailedException("Install Web Build Support in Unity Hub.");
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene(Main);
        Prepare(scene);
        if (scene.isDirty && !EditorSceneManager.SaveScene(scene)) return;
        Directory.CreateDirectory(Output);
        var build = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { Main },
            locationPathName = Output,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        });
        if (build.summary.result != BuildResult.Succeeded || !File.Exists(Output + "/index.html"))
            throw new BuildFailedException("Web export failed. See the Unity console.");

        string archive = Output + "-Unity-Web.zip";
        using (var stream = File.Create(archive))
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Create))
        {
            foreach (string path in Directory.GetFiles(Output, "*", SearchOption.AllDirectories))
            {
                string relative = path.Substring(Output.Length + 1).Replace('\\', '/');
                if (relative.Contains("DoNotShip") || relative.Contains("ButDontShipItWithYourGame")) continue;
                var entry = zip.CreateEntry(relative, System.IO.Compression.CompressionLevel.Optimal);
                using (var input = File.OpenRead(path))
                using (var dest = entry.Open()) input.CopyTo(dest);
            }
        }
        Debug.Log("Web archive ready at " + Path.GetFullPath(archive));
        if (!Application.isBatchMode) EditorUtility.RevealInFinder(archive);
    }
}
