using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using CUE4Parse.FileProvider;
using CUE4Parse.UE4.Assets.Exports;
using CUE4Parse.UE4.Assets.Exports.Material;
using CUE4Parse.UE4.Assets.Exports.SkeletalMesh;
using CUE4Parse.UE4.Assets.Exports.StaticMesh;
using CUE4Parse.UE4.Assets.Objects;
using CUE4Parse.UE4.Objects.Core.Math;
using CUE4Parse.UE4.Objects.UObject;
using ValorantPorting.Services.Endpoints;

namespace ValorantPorting.Export;

// Finishers (the kill effect of a skin line's top level): Equippables/Finishers/<skin codename>/. Each is played by its
// FXC_Finisher_<name>_Victim effect, placed where the victim fell: the models it shows are its mesh components (Prime's
// wolf), the ones it spawns from script or particles (Yokai's mask) are only in the finisher's Models folder.
public static class FinisherExport
{
    public record Finisher(string Name, string Folder, string FxcPath, IReadOnlyList<(string Name, string FxcPath)> Chromas);

    private const string Root = "ShooterGame/Content/Equippables/Finishers/";
    private static readonly Regex VictimFxc = new(@"^FXC_Finisher_.*Victim[^/]*\.uasset$", RegexOptions.IgnoreCase);

    // one per finisher folder, named by its skin line ("Hypebeast" -> "Prime"), its chromas' versions beside it
    public static List<Finisher> List(IFileProvider provider)
    {
        var byFolder = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (var file in provider.Files.Keys)
        {
            if (!file.StartsWith(Root, StringComparison.OrdinalIgnoreCase) || !VictimFxc.IsMatch(file[(file.LastIndexOf('/') + 1)..])) continue;
            var folder = file[Root.Length..file.IndexOf('/', Root.Length)];
            if (folder.StartsWith('_')) continue; // _Core: the base effects
            if (!byFolder.TryGetValue(folder, out var list)) byFolder[folder] = list = [];
            list.Add(file[..^".uasset".Length]);
        }

        var result = new List<Finisher>();
        foreach (var (folder, files) in byFolder)
        {
            var isChroma = (string f) => f.Contains("/Chromas/", StringComparison.OrdinalIgnoreCase);
            // the finisher itself: outside the Chromas folder, not a defuse/variant one when there's a plain one
            var main = files.Where(f => !isChroma(f)).OrderBy(f => Regex.IsMatch(f, @"Victim$", RegexOptions.IgnoreCase) ? 0 : 1)
                .ThenBy(f => f.Length).FirstOrDefault() ?? files.OrderBy(f => f).First();
            var chromas = files.Where(f => f != main && isChroma(f)).OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
                .Select(f => (Regex.Match(f, @"/Chromas/([^/]+)/", RegexOptions.IgnoreCase).Groups[1].Value.ToUpperInvariant(), f)).ToList();
            result.Add(new Finisher(NameOf(folder), folder, main, chromas));
        }

        return result.OrderBy(f => f.Name, StringComparer.OrdinalIgnoreCase).ToList();
    }

    // "Hypebeast" -> "Prime", "HypeBeast2" -> "Prime 2.0" (the skin line, from the skins' folders), else the codename made readable
    private static string NameOf(string folder)
    {
        if (ValorantNames.Skins.TryGetValue(folder, out var name)) return name;
        return Regex.Replace(folder, "(?<=[a-z])(?=[A-Z0-9])", " ");
    }

    // One model the finisher shows: placed like in game relative to where the victim fell (null: at the victim, for the
    // ones spawned from script), its material overrides and the animation it plays (Prime's wolf pouncing)
    public record Model(UObject Mesh, PartPlacement? Placement, UMaterialInstanceConstant?[]? Overrides, string? Animation);

    public static List<Model> Models(IFileProvider provider, string fxcPath)
    {
        var models = new List<Model>();
        var exports = provider.LoadPackage(fxcPath).GetExports().ToList();
        var added = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // the blueprint's components: name -> (template, parent name)
        var nodes = new Dictionary<string, (UObject Template, string? Parent)>(StringComparer.OrdinalIgnoreCase);
        foreach (var node in exports.Where(e => e.ExportType == "SCS_Node"))
        {
            if (node.GetOrDefault<FPackageIndex>("ComponentTemplate")?.Load() is not { } template) continue;
            var parent = node.GetOrDefault<FName>("ParentComponentOrVariableName").Text;
            nodes[node.GetOrDefault<FName>("InternalVariableName").Text] = (template, string.IsNullOrEmpty(parent) || parent == "None" ? null : parent);
        }

        FTransform Relative(UObject component) => new(component.GetOrDefault("RelativeRotation", FRotator.ZeroRotator),
            component.GetOrDefault("RelativeLocation", FVector.ZeroVector), component.GetOrDefault("RelativeScale3D", FVector.OneVector));

        foreach (var (name, (template, _)) in nodes)
        {
            if (template.GetOrDefault("bHiddenInGame", false) || !template.GetOrDefault("bVisible", true)) continue;
            var mesh = (template.GetOrDefault<FPackageIndex>("SkeletalMesh") ?? template.GetOrDefault<FPackageIndex>("SkinnedAsset") ??
                        template.GetOrDefault<FPackageIndex>("StaticMesh"))?.Load();
            if (mesh is not (USkeletalMesh or UStaticMesh) || !Shown(mesh.GetPathName()) || IsScreenCapture(template)) continue;

            // where it sits: its own offset, then each parent's
            var transform = Relative(template);
            var parentName = nodes[name].Parent;
            for (var depth = 0; parentName != null && nodes.TryGetValue(parentName, out var parent) && depth < 16; depth++)
            {
                transform *= Relative(parent.Template);
                parentName = parent.Parent;
            }

            added.Add(mesh.GetPathName());
            template.TryGetValue(out UMaterialInstanceConstant?[] overrides, "OverrideMaterials");
            string? animation = null;
            if (template.TryGetValue(out FStructFallback animationData, "AnimationData") &&
                animationData.TryGetValue(out FPackageIndex toPlay, "AnimToPlay") && toPlay.Load() is { } sequence)
                animation = sequence.GetPathName();
            models.Add(new Model(mesh, new PartPlacement(transform.Translation, transform.Rotator(), transform.Scale3D), overrides, animation));
        }

        // models the effect spawns from script or particles: from the finisher's own Models folder (at the victim)
        var folder = fxcPath[..fxcPath.IndexOf('/', Root.Length)] + "/Models/";
        foreach (var file in provider.Files.Keys.Where(k => k.StartsWith(folder, StringComparison.OrdinalIgnoreCase) &&
                                                             k.EndsWith(".uasset", StringComparison.OrdinalIgnoreCase) &&
                                                             !Regex.IsMatch(k, "Skeleton|Physics|AnimBlueprint|AnimGraph|_LOD", RegexOptions.IgnoreCase))
                     .OrderBy(k => k, StringComparer.OrdinalIgnoreCase))
        {
            if (!provider.TryLoadPackageObject(file[..^".uasset".Length], out UObject model)) continue;
            if (model is not (USkeletalMesh or UStaticMesh) || !Shown(model.GetPathName()) || !added.Add(model.GetPathName())) continue;
            models.Add(new Model(model, null, null, null));
        }

        // models with only a stand-in material (WorldGridMaterial, lambert1): the game draws them through a particle
        // emitter that gives them their real one (Blackthorn's rose); without one they're invisible rigs moving particles
        // (Ion, Sovereign's sword) or particle bits, left for the effects
        var users = AbilityResolver.Shared(provider);
        var finisherFolder = fxcPath[..fxcPath.IndexOf('/', Root.Length)] + "/";
        for (var i = models.Count - 1; i >= 0; i--)
        {
            if (models[i].Overrides?.Any(o => o != null) == true || !AbilityResolver.HasOnlyPlaceholderMaterials(provider, models[i].Mesh.GetPathName())) continue;
            if (ParticleMaterial(provider, users, models[i].Mesh, finisherFolder) is { } material)
                models[i] = models[i] with { Overrides = Enumerable.Repeat<UMaterialInstanceConstant?>(material, SlotCount(models[i].Mesh)).ToArray() };
            else
                models.RemoveAt(i);
        }

        return models;
    }

    private static int SlotCount(UObject mesh) => mesh switch
    {
        USkeletalMesh skeletal => Math.Max(1, skeletal.Materials.Length),
        UStaticMesh staticMesh => Math.Max(1, staticMesh.StaticMaterials.Length),
        _ => 1
    };

    // the material a particle emitter of this finisher draws the mesh with (a mesh-material module's, else the emitter's
    // own); the emitters that dissolve or distort it in and out come last, its steady look first
    private static UMaterialInstanceConstant? ParticleMaterial(IFileProvider provider, AbilityResolver users, UObject mesh, string finisherFolder)
    {
        var found = new List<UMaterialInstanceConstant>();
        foreach (var file in users.FilesUsing(mesh.GetPathName()).Where(f => f.StartsWith(finisherFolder, StringComparison.OrdinalIgnoreCase)))
        {
            if (!provider.TryLoadPackage(file[..^".uasset".Length], out var package)) continue;
            foreach (var lod in package.GetExports().Where(e => e.ExportType == "ParticleLODLevel" && e.GetOrDefault("bEnabled", true)))
            {
                if (!lod.TryGetValue(out UObject typeData, "TypeDataModule") || !typeData.TryGetValue(out UStaticMesh drawn, "Mesh") ||
                    drawn.GetPathName() != mesh.GetPathName()) continue;
                var material = lod.GetOrDefault("Modules", Array.Empty<FPackageIndex>()).Select(m => m.Load())
                    .Where(m => m?.ExportType == "ParticleModuleMeshMaterial")
                    .Select(m => m!.GetOrDefault("MeshMaterials", Array.Empty<FPackageIndex>()).FirstOrDefault()?.Load())
                    .OfType<UMaterialInstanceConstant>().FirstOrDefault();
                if (material is null && lod.TryGetValue(out UObject required, "RequiredModule"))
                    required.TryGetValue(out material, "Material");
                if (material != null) found.Add(material);
            }
        }

        return found.OrderBy(m => Regex.IsMatch(m.Name, "Dissolve|Distort|Refraction|Flash|Fade", RegexOptions.IgnoreCase) ? 1 : 0).FirstOrDefault();
    }

    // the models as parts for Blender; animations: the one each part plays, by part index
    public static Dictionary<int, string> Parts(IFileProvider provider, string fxcPath, List<ExportPart> parts)
    {
        var animations = new Dictionary<int, string>();
        foreach (var model in Models(provider, fxcPath))
        {
            var index = Add(model.Mesh, parts);
            if (index < 0) continue;
            parts[index].Placement = model.Placement;
            if (model.Overrides is { } overrides) ExportHelpers.OverrideMaterials(overrides, parts[index]);
            if (model.Animation is { } animation) animations[index] = animation;
        }

        return animations;
    }

    private static int Add(UObject mesh, List<ExportPart> parts) => mesh switch
    {
        USkeletalMesh skeletalMesh => ExportHelpers.Mesh(skeletalMesh, parts),
        UStaticMesh staticMesh => ExportHelpers.SMesh(staticMesh, parts),
        _ => -1
    };

    // a model of the finisher's own: not an engine stand-in (a cube for a reflection), not the agent dummies some play
    // the finisher on (Champions 2024's victims), not the single rain drop / splash a rain spawner copies hundreds of
    // times (Kuronami). Models in glowing effect materials stay: Ion's and Sovereign's sword are made of them.
    private static bool Shown(string meshPath) =>
        meshPath.StartsWith("/Game/", StringComparison.OrdinalIgnoreCase) &&
        !meshPath.StartsWith("/Game/Characters/", StringComparison.OrdinalIgnoreCase) &&
        !Regex.IsMatch(meshPath, @"/(Rain|Splash)StaticMesh[^/]*$", RegexOptions.IgnoreCase);

    // planes showing a camera's render target (Yokai's portal): drawn without the camera they're a flat grey card
    private static bool IsScreenCapture(UObject component) =>
        component.TryGetValue(out UMaterialInterface?[] overrides, "OverrideMaterials") &&
        overrides.Any(m => m != null && Regex.IsMatch(m.Name, "RenderTarget|_2D_World|Reflection|Occluder|Emissive_Mat_Inst", RegexOptions.IgnoreCase));
}
