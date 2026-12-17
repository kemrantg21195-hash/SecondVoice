using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editor-only tool. Creates a new mesh asset; never edits the imported FBX.
public static class WoodBoardColors
{
    private const string Menu = "Tools/Art/Randomize Board Colors";

    [MenuItem(Menu)]
    private static void Paint()
    {
        GameObject obj = Selection.activeGameObject;
        MeshFilter filter = obj == null ? null : obj.GetComponent<MeshFilter>();
        if (filter == null || filter.sharedMesh == null || EditorUtility.IsPersistent(obj))
        {
            EditorUtility.DisplayDialog("Board colors", "Select a scene object with a Mesh Filter (Wall_Siding).", "OK");
            return;
        }
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        Mesh source = filter.sharedMesh;
        Vector3[] positions = source.vertices;
        if (positions.Length == 0) return;
        var groups = new UnionFind(positions.Length);
        // Join coincident positions for grouping only, including UV/normal seams.
        // Does not weld or modify the actual geometry. Touching boards can merge.
        float tolerance = Mathf.Max(source.bounds.size.magnitude * 0.000001f, 0.000000001f);
        var byPosition = new Dictionary<Vector3Int, int>();
        Vector3 origin = source.bounds.min;
        for (int i = 0; i < positions.Length; i++)
        {
            Vector3 p = (positions[i] - origin) / tolerance;
            var key = new Vector3Int(Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y), Mathf.RoundToInt(p.z));
            if (byPosition.TryGetValue(key, out int other)) groups.Join(i, other);
            else byPosition.Add(key, i);
        }
        for (int sub = 0; sub < source.subMeshCount; sub++)
        {
            if (source.GetTopology(sub) != MeshTopology.Triangles)
            {
                EditorUtility.DisplayDialog("Board colors", "This tool requires triangle meshes.", "OK");
                return;
            }
            int[] triangles = source.GetTriangles(sub);
            for (int t = 0; t < triangles.Length; t += 3)
            {
                groups.Join(triangles[t], triangles[t + 1]);
                groups.Join(triangles[t], triangles[t + 2]);
            }
        }
        var shades = new Dictionary<int, Color32>();
        var random = new System.Random(20261214);
        var colors = new Color32[positions.Length];
        for (int i = 0; i < colors.Length; i++)
        {
            int root = groups.Find(i);
            if (!shades.TryGetValue(root, out Color32 shade))
            {
                byte value = (byte)random.Next(190, 256);
                shade = new Color32(value, value, value, 255);
                shades.Add(root, shade);
            }
            colors[i] = shade;
        }
        if (shades.Count < 2)
        {
            EditorUtility.DisplayDialog("Board colors", "Only one connected group found. No changes made. Boards may touch or be joined; inspect in Blender.", "OK");
            return;
        }
        if (!EditorUtility.DisplayDialog("Board colors", $"Found {shades.Count} connected groups. Create a colored mesh copy?", "Create", "Cancel")) return;
        string path = EditorUtility.SaveFilePanelInProject("Save colored mesh", obj.name + "_Colors", "asset", "Save in your project's Models folder.");
        if (string.IsNullOrEmpty(path)) return;
        // Never replace any existing asset.
        path = AssetDatabase.GenerateUniqueAssetPath(path);
        Mesh copy = UnityEngine.Object.Instantiate(source);
        copy.name = Path.GetFileNameWithoutExtension(path);
        copy.colors32 = colors;
        AssetDatabase.CreateAsset(copy, path);
        Undo.RecordObject(filter, "Assign board color mesh");
        filter.sharedMesh = copy;
        PrefabUtility.RecordPrefabInstancePropertyModifications(filter);
        EditorSceneManager.MarkSceneDirty(obj.scene);
        AssetDatabase.SaveAssets();
        Debug.Log($"Board colors: {shades.Count} groups; {positions.Length} vertices unchanged. New mesh: {path}", obj);
    }

    [MenuItem(Menu, true)]
    private static bool CanPaint()
    {
        GameObject obj = Selection.activeGameObject;
        return !EditorApplication.isPlayingOrWillChangePlaymode && obj != null && !EditorUtility.IsPersistent(obj) && obj.GetComponent<MeshFilter>() != null;
    }

    private sealed class UnionFind
    {
        private readonly int[] parent;
        public UnionFind(int size)
        {
            parent = new int[size];
            for (int i = 0; i < size; i++) parent[i] = i;
        }
        public int Find(int i)
        {
            while (parent[i] != i) { parent[i] = parent[parent[i]]; i = parent[i]; }
            return i;
        }
        public void Join(int a, int b)
        {
            a = Find(a); b = Find(b);
            if (a != b) parent[Math.Max(a, b)] = Math.Min(a, b);
        }
    }
}
