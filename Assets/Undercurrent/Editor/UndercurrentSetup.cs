using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;
using StillSea;
using V=UnityEngine.Vector3;

public static class UndercurrentSetup
{
    const string Root="Assets/Undercurrent/";
    public const string ScenePath=Root+"Undercurrent.unity";

    public static void Build()
    {
        var scene=EditorSceneManager.OpenScene("Assets/Fathom/Fathom.unity");
        var old=Object.FindFirstObjectByType<FathomDive>();
        var run=old.gameObject.AddComponent<UndercurrentDive>();
        run.shark=old.shark;run.sky=old.sky;run.eye=old.eye;run.swimmer=old.swimmer;run.cruise=old.cruise;
        run.skin=old.skin;run.sea=old.sea;run.wake=old.wake;run.shoal=old.shoal;
        run.volume=old.volume;run.muted=old.muted;run.school=old.school;run.detail=old.detail;run.bottom=old.bottom;
        Object.DestroyImmediate(old);
        EditorSceneManager.SaveScene(scene,ScenePath);
        BakePortraits();
    }

    public static void BakePortraits()
    {
        var scene=EditorSceneManager.OpenScene(ScenePath);
        var run=Object.FindFirstObjectByType<UndercurrentDive>();
        var cam=run.eye;
        GameObject.Find("Shoals").SetActive(false);
        // Render the six poses from the same game rig in a quiet stretch of the bay.
        GameObject.Find("Reef").SetActive(false);
        run.portraits=new Texture2D[RunGrowth.Forms.Length];
        const int w=832,h=516;
        var target=RenderTexture.GetTemporary(w,h,24);
        var tex=new Texture2D(w,h,TextureFormat.RGB24,false);
        cam.targetTexture=target;
        Shader.SetGlobalFloat("_FathomTime",4.28f);
        var visual=new GameObject("Snapshot");

        var frozen=visual.AddComponent<MeshFilter>();
        var single=new Mesh();
        visual.AddComponent<MeshRenderer>().sharedMaterial=run.skin.sharedMaterial;
        run.skin.enabled=false;
        run.shark.rotation=Quaternion.Euler(0,108,0);
        for(int i=0;i<run.portraits.Length;i++)
        {
            run.Pose(i);
            run.skin.BakeMesh(single,true);
            single.RecalculateBounds();
            frozen.sharedMesh=single;
            visual.transform.rotation=run.skin.transform.rotation;
            var ext=single.bounds.size;
            visual.transform.localScale=new V(1,run.shark.localScale.x/run.Body,run.shark.localScale.y/run.Body)*(4.85f/Mathf.Max(ext.x,Mathf.Max(ext.y,ext.z)));
            visual.transform.position=-visual.transform.TransformVector(single.bounds.center);
            Debug.Log("CURRENT shape "+i+" bounds="+single.bounds+" world "+visual.GetComponent<MeshRenderer>().bounds+" rotation "+visual.transform.eulerAngles);
            var center=V.right*.16f;
            cam.transform.position=center+new V(0,.057f,-1).normalized*4.7f;
            cam.transform.LookAt(center+V.up*.08f);
            cam.fieldOfView=2*Mathf.Atan(1.85f/4.7f)*Mathf.Rad2Deg;
            run.sky.position=cam.transform.position;
            cam.Render();RenderTexture.active=target;
            tex.ReadPixels(new Rect(0,0,w,h),0,0);tex.Apply();
            var file=Root+"Profile"+i+".jpg";
            File.WriteAllBytes(file,tex.EncodeToJPG(96));
        }
        cam.targetTexture=null;RenderTexture.active=null;RenderTexture.ReleaseTemporary(target);Object.DestroyImmediate(tex);Object.DestroyImmediate(single);
        AssetDatabase.Refresh();
        scene=EditorSceneManager.OpenScene(ScenePath);
        run=Object.FindFirstObjectByType<UndercurrentDive>();
        run.portraits=new Texture2D[RunGrowth.Forms.Length];
        for(int i=0;i<run.portraits.Length;i++){
            var file=Root+"Profile"+i+".jpg";
            var imp=(TextureImporter)AssetImporter.GetAtPath(file);
            imp.npotScale=TextureImporterNPOTScale.None;imp.mipmapEnabled=false;imp.textureCompression=TextureImporterCompression.CompressedHQ;
            imp.SaveAndReimport();
            run.portraits[i]=AssetDatabase.LoadAssetAtPath<Texture2D>(file);
        }
        EditorUtility.SetDirty(run);
        EditorSceneManager.SaveScene(scene,ScenePath);
        Debug.Log("CURRENT Scene saved. Fish "+run.school.Length+" portraits "+run.portraits.Length);
    }

    public static void Package()
    {
        var build=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
            scenes=new[]{ScenePath},locationPathName="Stage/Windows11/StillSea.exe",
            target=BuildTarget.StandaloneWindows64,options=BuildOptions.None
        }).summary;
        Debug.Log("CURRENT BUILD "+build.result+" errors="+build.totalErrors+" bytes="+build.totalSize);
        if(build.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Build failed");
    }
}
