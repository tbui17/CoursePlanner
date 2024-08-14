

using ViewModels.Interfaces;
using ViewModels.PageViewModels;

namespace CoursePlanner.Pages;

public partial class EditTermPage : IRefreshablePage<EditTermViewModel>
{
    public EditTermViewModel Model { get; set; }

    public EditTermPage(EditTermViewModel model)
    {
        Model = model;
        InitializeComponent();
        HideSoftInputOnTapped = true;
        BindingContext = Model;
    }


}