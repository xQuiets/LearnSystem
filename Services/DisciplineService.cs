using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace LearnSystem.Services
{
    public class DisciplineService
    {
        private readonly ProtectedLocalStorage _localStorage;
        private string? _selectedDiscipline;

        public event Action? OnChange;

        public DisciplineService(ProtectedLocalStorage localStorage)
        {
            _localStorage = localStorage;
        }

        public async Task<string?> GetSelectedAsync()
        {
            if (_selectedDiscipline == null)
            {
                var result = await _localStorage.GetAsync<string>("SelectedDiscipline");
                _selectedDiscipline = result.Success ? result.Value : null;
            }
            return _selectedDiscipline;
        }

        public async Task SetSelectedAsync(string discipline)
        {
            _selectedDiscipline = discipline;
            await _localStorage.SetAsync("SelectedDiscipline", discipline);
            OnChange?.Invoke();
        }
    }
}