using System.Collections.ObjectModel;
using CommunityToolkit.Maui.Core.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lib.Models;
using Microsoft.EntityFrameworkCore;
using ViewModels.Interfaces;
using ViewModels.Services;

namespace ViewModels.PageViewModels;

public partial class MainViewModel(IDbContextFactory<LocalDbCtx> factory, INavigationService navService, IAppService appService) : ObservableObject, IRefreshable
{
    [ObservableProperty]
    private ObservableCollection<Term> _terms = [];

    [ObservableProperty]
    private Term? _selectedTerm;

    public async Task RefreshAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        var res = await db
           .Terms
           .Include(x => x.Courses)
           .ToListAsync();

        Terms = res.ToObservableCollection();
    }

    [RelayCommand]
    public async Task AddTermAsync()
    {
        var name = await appService.DisplayNamePromptAsync();
        if (name is null)
        {
            return;
        }

        await using var db = await factory.CreateDbContextAsync();
        db.Terms.Add(new Term { Name = name });
        await db.SaveChangesAsync();
        await RefreshAsync();
    }

    [RelayCommand]
    public async Task DetailedTermAsync()
    {
        if (SelectedTerm is null)
        {
            return;
        }

        await navService.GoToDetailedTermPageAsync(SelectedTerm.Id);
    }


    [RelayCommand]
    public async Task DeleteTermAsync()
    {
        if (SelectedTerm is null)
        {
            return;
        }

        await using var db = await factory.CreateDbContextAsync();
        await Queryable.Where(db
               .Terms, x => x.Id == SelectedTerm.Id)
           .ExecuteDeleteAsync();
        await RefreshAsync();
    }


}