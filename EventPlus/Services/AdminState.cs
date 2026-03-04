using Microsoft.JSInterop;
using System.Threading.Tasks;

namespace EventPlus.Services
{
    public class AdminState
    {
        private readonly IJSRuntime _jsRuntime;
        private bool _isAuthorized;

        public bool IsAuthorized 
        { 
            get => _isAuthorized; 
            set 
            {
                if (_isAuthorized != value)
                {
                    _isAuthorized = value;
                    OnStateChanged?.Invoke();
                }
            }
        }

        public event Action? OnStateChanged;

        public AdminState(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public async Task LoadStateAsync()
        {
            try
            {
                var stored = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "isAdminAuthenticated");
                IsAuthorized = stored == "true";
            }
            catch { IsAuthorized = false; }
        }

        public async Task SetStateAsync(bool authorized)
        {
            IsAuthorized = authorized;
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "isAdminAuthenticated", authorized.ToString().ToLower());
        }
    }
}
