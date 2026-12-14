
using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace GW4KArmor;

/// <summary>Root mod entry point that initializes the GrimWorld apparel painting system.</summary>
[StaticConstructorOnStartup]
public class Core : Mod
{
    public static HashSet<CompProperties_TriColorMask> AllMaskable = new();

    public static Material MaskMaterial { get; private set; }
    public static Shader MaskShader { get; private set; }
    public static Harmony HarmonyInstance { get; private set; }

    public Core(ModContentPack content) : base(content)
    {
        Log("Hello, world!");

        try
        {
            HarmonyInstance = new Harmony(Content.PackageId);
            HarmonyInstance.PatchAll(typeof(Core).Assembly);
        }
        catch (Exception e)
        {
            Error("Harmony patching failed:", e);
        }

        LongEventHandler.QueueLongEvent(
            FindMaskableThings,
            "GW4KArmor.LoadText",
            false,
            null
        );

        LongEventHandler.QueueLongEvent(
            LoadNativeShader,
            "GW4KArmor.LoadText",
            false,
            null
        );
    }

    private void LoadNativeShader()
    {
        try
        {
            Log("Loading native Waylith three-colour mask shader.");

            var shaderDef = DefDatabase<ShaderTypeDef>
                .GetNamedSilentFail("GW4KTriColorMask");

            if (shaderDef == null)
            {
                Error("GW4KTriColorMask ShaderTypeDef was not found.");
                return;
            }

            var shader = shaderDef.Shader;

            if (shader == null)
            {
                Error("Failed to load the native GW4KTriColorMask shader.");
                return;
            }

            InitializeMaskMaterial(shader);

            Log("Successfully loaded native Waylith three-colour mask shader.");
        }
        catch (Exception e)
        {
            Error("Failed to initialize the native Waylith shader:", e);
        }
    }

    private static void InitializeMaskMaterial(Shader shader)
    {
        MaskShader = shader;
        MaskShader.hideFlags = HideFlags.DontUnloadUnusedAsset;

        MaskMaterial = new Material(MaskShader);

        MaskMaterial.SetColor("_Color", Color.red);
        MaskMaterial.SetColor("_ColorTwo", Color.green);
        MaskMaterial.SetColor("_ColorThree", Color.blue);

        MaskMaterial.SetTexture("_MainTex", Texture2D.whiteTexture);
        MaskMaterial.SetTexture("_MaskTex", Texture2D.blackTexture);

        MaskMaterial.hideFlags = HideFlags.DontUnloadUnusedAsset;

        GW4KArmor.UI.MaterialPool.StaticMask =
            new Material(MaskMaterial);

        GW4KArmor.UI.MaterialPool.StaticMask.hideFlags =
            HideFlags.DontUnloadUnusedAsset;
    }

    public static Material GetOrRebuildMaskMaterial()
    {
        if (MaskMaterial != null)
            return MaskMaterial;

        Log("MaskMaterial was destroyed between game cycles — rebuilding.");

        var shader = MaskShader != null
            ? MaskShader
            : DefDatabase<ShaderTypeDef>
                .GetNamedSilentFail("GW4KTriColorMask")?.Shader;

        if (shader == null)
        {
            Error("Cannot rebuild MaskMaterial: native shader not found.");
            return null;
        }

        InitializeMaskMaterial(shader);

        return MaskMaterial;
    }

    private static void FindMaskableThings()
    {
        foreach (var thingDef in DefDatabase<ThingDef>.AllDefsListForReading)
        {
            var compProperties =
                thingDef.GetCompProperties<CompProperties_TriColorMask>();

            if (compProperties == null)
                continue;

            compProperties.Def = thingDef;
            AllMaskable.Add(compProperties);
        }

        Log($"Found {AllMaskable.Count} maskable armor or weapons.");
    }

    public static void Log(string msg)
    {
        Verse.Log.Message(
            "<color=magenta>[GW4kArmor]</color> " +
            (msg ?? "<i><null></i>")
        );
    }

    public static void Error(string msg, Exception e = null)
    {
        Verse.Log.Error(
            "<color=magenta>[GW4kArmor]</color> " +
            (msg ?? "<i><null></i>")
        );

        if (e != null)
            Verse.Log.Error(e.ToString());
    }
}
