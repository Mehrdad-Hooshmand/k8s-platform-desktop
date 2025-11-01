using K8sManager.Models;
using RestSharp;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace K8sManager.Services;

public class ApiService
{
    private RestClient? _client;
    private string _apiKey = string.Empty;

    public bool IsConnected => _client != null;

    public async Task<bool> ConnectAsync(string apiUrl, string apiKey)
    {
        try
        {
            _client = new RestClient(apiUrl);
            _apiKey = apiKey;

            // Test connection
            var request = new RestRequest("/apps", Method.Get);
            request.AddHeader("Authorization", $"Bearer {apiKey}");
            
            var response = await _client.ExecuteAsync(request);
            return response.IsSuccessful;
        }
        catch
        {
            return false;
        }
    }

    public async Task<List<AppImage>> GetAppsAsync()
    {
        if (_client == null) return new List<AppImage>();

        var request = new RestRequest("/apps", Method.Get);
        request.AddHeader("Authorization", $"Bearer {_apiKey}");
        
        var response = await _client.ExecuteAsync<List<AppImage>>(request);
        return response.Data ?? new List<AppImage>();
    }

    public async Task<List<Deployment>> GetDeploymentsAsync()
    {
        if (_client == null) return new List<Deployment>();

        var request = new RestRequest("/deployments", Method.Get);
        request.AddHeader("Authorization", $"Bearer {_apiKey}");
        
        var response = await _client.ExecuteAsync<List<Deployment>>(request);
        return response.Data ?? new List<Deployment>();
    }

    public async Task<Deployment?> CreateDeploymentAsync(int appId, string domain, string? username = null, string? password = null)
    {
        if (_client == null) return null;

        var request = new RestRequest("/deployments", Method.Post);
        request.AddHeader("Authorization", $"Bearer {_apiKey}");
        request.AddJsonBody(new { appId, domain, username, password });
        
        var response = await _client.ExecuteAsync<Deployment>(request);
        return response.Data;
    }

    public async Task<bool> DeleteDeploymentAsync(int deploymentId)
    {
        if (_client == null) return false;

        var request = new RestRequest($"/deployments/{deploymentId}", Method.Delete);
        request.AddHeader("Authorization", $"Bearer {_apiKey}");
        
        var response = await _client.ExecuteAsync(request);
        return response.IsSuccessful;
    }

    public async Task<bool> StartContainerAsync(int deploymentId)
    {
        if (_client == null) return false;

        var request = new RestRequest($"/deployments/{deploymentId}/start", Method.Post);
        request.AddHeader("Authorization", $"Bearer {_apiKey}");
        
        var response = await _client.ExecuteAsync(request);
        return response.IsSuccessful;
    }

    public async Task<bool> StopContainerAsync(int deploymentId)
    {
        if (_client == null) return false;

        var request = new RestRequest($"/deployments/{deploymentId}/stop", Method.Post);
        request.AddHeader("Authorization", $"Bearer {_apiKey}");
        
        var response = await _client.ExecuteAsync(request);
        return response.IsSuccessful;
    }
}
