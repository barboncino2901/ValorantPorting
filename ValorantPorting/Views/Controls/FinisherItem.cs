using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using ValorantPorting.AppUtils;
using ValorantPorting.Export;

namespace ValorantPorting.Views.Controls;

// One finisher in the Finishers tab, e.g. Prime -> Equippables/Finishers/Hypebeast/FXC_Finisher_Hypebeast_Victim.
public partial class FinisherItem : ObservableObject, ILibraryItem
{
    public FinisherItem(FinisherExport.Finisher finisher, int modelCount)
    {
        Name = finisher.Name;
        Folder = finisher.Folder;
        Versions = [new Version("Base", finisher.FxcPath), ..finisher.Chromas.Select(c => new Version($"Chroma {c.Name}", c.FxcPath))];
        Details = $"{modelCount} model{(modelCount == 1 ? "" : "s")}{(Versions.Count > 1 ? $"  ·  {Versions.Count - 1} chromas" : "")}  ·  {Folder}";
        IsFavorite = UserLibrary.IsFavorite(LibraryId);
    }

    public record Version(string Label, string FxcPath)
    {
        public override string ToString() => Label;
    }

    [ObservableProperty] private bool isFavorite;
    public string LibraryId => "finisher:" + Folder;
    public int RecentRank => UserLibrary.RecentRank(LibraryId);

    public string Name { get; }    // "Prime" (the skin line)
    public string Folder { get; }  // "Hypebeast" (its codename in the game files)
    public string Details { get; } // "1 model · Hypebeast"
    public IReadOnlyList<Version> Versions { get; } // the base finisher, then its chromas' versions

    public bool Match(string filter)
    {
        foreach (var word in filter.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (!Name.Contains(word, StringComparison.OrdinalIgnoreCase) &&
                !Details.Contains(word, StringComparison.OrdinalIgnoreCase))
                return false;
        }

        return true;
    }
}
