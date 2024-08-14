using ViewModels.Interfaces;
using ViewModels.PageViewModels;

namespace CoursePlanner.Pages;

public partial class InstructorFormPage : ContentPage, IRefreshablePage<InstructorFormViewModel>
{
    public InstructorFormPage(InstructorFormViewModel model)
    {
        Model = model;
        InitializeComponent();
        HideSoftInputOnTapped = true;
        BindingContext = Model;
    }

    public InstructorFormViewModel Model { get; set; }
}