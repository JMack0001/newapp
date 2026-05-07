using CommunityToolkit.Mvvm.Input;
using newapp.Models;

namespace newapp.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}