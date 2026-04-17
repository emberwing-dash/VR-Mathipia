using UnityEngine;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif
using SimpleFileBrowser;
using Dummiesman;
using System.IO;
using System.Collections.Generic;

public class OBJLoaderVR : MonoBehaviour
{
    [Header("UI")]
    public GameObject fileBrowserUI;

    [Header("Spawn")]
    public Transform spawnPoint;
    public float spawnHeightOffset = 1f;

    [Header("Scale")]
    public float defaultScale = 0.5f;

    [Header("Materials")]
    public Material hologramMaterial;     // assign URP hologram material in inspector
    public Material defaultMaterial;      // assign URP/Lit material in inspector (IMPORTANT)

    [Header("Runtime")]
    public GameObject loadedModel;

    private bool isHologram = false;

    void Start()
    {
        if (fileBrowserUI != null)
            fileBrowserUI.SetActive(false);

        RequestStoragePermission();
    }

    void RequestStoragePermission()
    {
#if UNITY_ANDROID
        // Request standard read permission for Android/Quest
        if (!Permission.HasUserAuthorizedPermission(Permission.ExternalStorageRead))
        {
            Permission.RequestUserPermission(Permission.ExternalStorageRead);
        }
#endif
    }

    // ================= LOAD =================
    public void OpenFilePicker()
    {
        fileBrowserUI.SetActive(true);

        FileBrowser.SetFilters(true, new FileBrowser.Filter("OBJ Files", ".obj"));

        FileBrowser.ShowLoadDialog(
            OnFileSelected,
            OnCancel,
            FileBrowser.PickMode.Files
        );
    }

    void OnCancel()
    {
        fileBrowserUI.SetActive(false);
    }

    void OnFileSelected(string[] paths)
    {
        fileBrowserUI.SetActive(false);

        if (paths != null && paths.Length > 0)
            LoadOBJ(paths[0]);
    }

    void LoadOBJ(string path)
    {
        GameObject obj;

        using (FileStream fs = new FileStream(path, FileMode.Open))
        {
            obj = new OBJLoader().Load(fs);
        }

        if (loadedModel != null)
            Destroy(loadedModel);

        loadedModel = obj;

        Vector3 spawnPos = spawnPoint != null
            ? spawnPoint.position + Vector3.up * spawnHeightOffset
            : Camera.main.transform.position + Camera.main.transform.forward * 2f;

        obj.transform.position = spawnPos;
        obj.transform.localScale = Vector3.one * defaultScale;

        obj.AddComponent<FloatEffect>();

        // Apply default material to eliminate pink built-in materials
        ApplyBaseMaterial(obj);

        Debug.Log("✅ OBJ Loaded");
    }

    // ================= APPLY BASE MATERIAL =================
    void ApplyBaseMaterial(GameObject obj)
    {
        Material matToApply = defaultMaterial != null 
            ? defaultMaterial 
            : new Material(Shader.Find("Universal Render Pipeline/Lit"));

        foreach (var r in obj.GetComponentsInChildren<Renderer>())
        {
            Material[] mats = new Material[r.materials.Length];
            for (int i = 0; i < mats.Length; i++)
            {
                mats[i] = matToApply;
            }
            r.materials = mats;
        }
    }

    // ================= HOLOGRAM TOGGLE (FIXED) =================
    public void ToggleHologram()
    {
        if (loadedModel == null)
            return;

        isHologram = !isHologram;

        Material activeMat = isHologram ? hologramMaterial : defaultMaterial;
        
        // Safety fallback in case materials aren't assigned
        if (activeMat == null)
        {
            activeMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        }

        foreach (var r in loadedModel.GetComponentsInChildren<Renderer>())
        {
            Material[] mats = new Material[r.materials.Length];
            for (int i = 0; i < mats.Length; i++)
            {
                mats[i] = activeMat;
            }
            r.materials = mats;
        }
    }

    // ================= RESIZE MODEL =================
    public void UpdateModelScale(float newScale)
    {
        defaultScale = newScale;
        
        if (loadedModel != null)
        {
            loadedModel.transform.localScale = Vector3.one * newScale;
        }
    }
}