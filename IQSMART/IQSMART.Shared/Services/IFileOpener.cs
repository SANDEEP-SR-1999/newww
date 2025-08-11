namespace IQSMART.Shared.Services
{
    public interface IFileOpener
    {
        Task<bool> OpenAsync(string path);
    }
}
