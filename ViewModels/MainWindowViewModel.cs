using K8sManager.Models;
using K8sManager.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Threading.Tasks;
using Avalonia.Controls;

namespace K8sManager.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private readonly ApiService _apiService = new();
    private string _apiUrl = "http://localhost:8080";
    private string _apiKey = "";
    private bool _isConnected = false;
    private bool _isLoading = false;
    private string _statusMessage = "Not connected";
    private AppImage? _selectedApp;
    private Deployment? _selectedDeployment;
    private string _newDomain = "";

    public string ApiUrl
    {
        get => _apiUrl;
        set => SetProperty(ref _apiUrl, value);
    }

    public string ApiKey
    {
        get => _apiKey;
        set => SetProperty(ref _apiKey, value);
    }

    public bool IsConnected
    {
        get => _isConnected;
        set => SetProperty(ref _isConnected, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public string NewDomain
    {
        get => _newDomain;
        set => SetProperty(ref _newDomain, value);
    }

    public AppImage? SelectedApp
    {
        get => _selectedApp;
        set => SetProperty(ref _selectedApp, value);
    }

    public Deployment? SelectedDeployment
    {
        get => _selectedDeployment;
        set => SetProperty(ref _selectedDeployment, value);
    }

    public ObservableCollection<AppImage> Apps { get; } = new();
    public ObservableCollection<Deployment> Deployments { get; } = new();

    public ICommand ConnectCommand { get; }
    public ICommand LoadAppsCommand { get; }
    public ICommand LoadDeploymentsCommand { get; }
    public ICommand CreateDeploymentCommand { get; }
    public ICommand DeleteDeploymentCommand { get; }
    public ICommand StartContainerCommand { get; }
    public ICommand StopContainerCommand { get; }

    public MainWindowViewModel()
    {
        ConnectCommand = new RelayCommand(async () => await ConnectAsync());
        LoadAppsCommand = new RelayCommand(async () => await LoadAppsAsync());
        LoadDeploymentsCommand = new RelayCommand(async () => await LoadDeploymentsAsync());
        CreateDeploymentCommand = new RelayCommand(async () => await CreateDeploymentAsync(), () => SelectedApp != null && !string.IsNullOrEmpty(NewDomain));
        DeleteDeploymentCommand = new RelayCommand(async () => await DeleteDeploymentAsync(), () => SelectedDeployment != null);
        StartContainerCommand = new RelayCommand(async () => await StartContainerAsync(), () => SelectedDeployment != null);
        StopContainerCommand = new RelayCommand(async () => await StopContainerAsync(), () => SelectedDeployment != null);
    }

    private async Task ConnectAsync()
    {
        IsLoading = true;
        StatusMessage = "Connecting...";

        var success = await _apiService.ConnectAsync(ApiUrl, ApiKey);
        
        IsConnected = success;
        StatusMessage = success ? "Connected!" : "Connection failed!";
        
        if (success)
        {
            await LoadAppsAsync();
            await LoadDeploymentsAsync();
        }

        IsLoading = false;
    }

    private async Task LoadAppsAsync()
    {
        IsLoading = true;
        Apps.Clear();
        
        var apps = await _apiService.GetAppsAsync();
        foreach (var app in apps)
        {
            Apps.Add(app);
        }

        IsLoading = false;
    }

    private async Task LoadDeploymentsAsync()
    {
        IsLoading = true;
        Deployments.Clear();
        
        var deployments = await _apiService.GetDeploymentsAsync();
        foreach (var deployment in deployments)
        {
            Deployments.Add(deployment);
        }

        IsLoading = false;
    }

    private async Task CreateDeploymentAsync()
    {
        if (SelectedApp == null || string.IsNullOrEmpty(NewDomain)) return;

        IsLoading = true;
        StatusMessage = $"Creating {SelectedApp.Name}...";

        var deployment = await _apiService.CreateDeploymentAsync(SelectedApp.Id, NewDomain);
        
        if (deployment != null)
        {
            Deployments.Add(deployment);
            StatusMessage = $"✅ {SelectedApp.Name} created successfully!";
            NewDomain = "";
        }
        else
        {
            StatusMessage = "❌ Failed to create deployment!";
        }

        IsLoading = false;
    }

    private async Task DeleteDeploymentAsync()
    {
        if (SelectedDeployment == null) return;

        IsLoading = true;
        StatusMessage = $"Deleting {SelectedDeployment.Name}...";

        var success = await _apiService.DeleteDeploymentAsync(SelectedDeployment.Id);
        
        if (success)
        {
            Deployments.Remove(SelectedDeployment);
            StatusMessage = "✅ Deployment deleted!";
        }
        else
        {
            StatusMessage = "❌ Failed to delete!";
        }

        IsLoading = false;
    }

    private async Task StartContainerAsync()
    {
        if (SelectedDeployment == null) return;

        IsLoading = true;
        var success = await _apiService.StartContainerAsync(SelectedDeployment.Id);
        StatusMessage = success ? "✅ Container started!" : "❌ Failed to start!";
        
        if (success) await LoadDeploymentsAsync();
        
        IsLoading = false;
    }

    private async Task StopContainerAsync()
    {
        if (SelectedDeployment == null) return;

        IsLoading = true;
        var success = await _apiService.StopContainerAsync(SelectedDeployment.Id);
        StatusMessage = success ? "✅ Container stopped!" : "❌ Failed to stop!";
        
        if (success) await LoadDeploymentsAsync();
        
        IsLoading = false;
    }
}

public class RelayCommand : ICommand
{
    private readonly Func<Task> _execute;
    private readonly Func<bool>? _canExecute;

    public event EventHandler? CanExecuteChanged;

    public RelayCommand(Func<Task> execute, Func<bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

    public async void Execute(object? parameter) => await _execute();

    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
