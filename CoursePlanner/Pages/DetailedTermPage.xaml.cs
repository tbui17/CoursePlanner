using ViewModels.PageViewModels;

namespace CoursePlanner.Pages;

public partial class DetailedTermPage
{
    public DetailedTermViewModel Model { get; set; }

    public DetailedTermPage(DetailedTermViewModel model)
    {
        Model = model;
        InitializeComponent();
        HideSoftInputOnTapped = true;
        BindingContext = model;
    }


}