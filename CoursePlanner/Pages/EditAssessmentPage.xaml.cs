using ViewModels.Interfaces;
using ViewModels.PageViewModels;

namespace CoursePlanner.Pages;

public partial class EditAssessmentPage : ContentPage, IRefreshablePage<EditAssessmentViewModel>
{
    public EditAssessmentPage(EditAssessmentViewModel model)
    {
        Model = model;
        InitializeComponent();
        HideSoftInputOnTapped = true;
        BindingContext = Model;
    }



    public EditAssessmentViewModel Model { get; set; }
}