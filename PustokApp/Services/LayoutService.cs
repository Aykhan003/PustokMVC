using PustokApp.Data;

namespace PustokApp.Services;

public class LayoutService(PustokDbContext dbContext)
{
    public Dictionary<string, string> GetSettings()
    {
        return dbContext.Settings.ToDictionary(x => x.Key, x => x.Value);
    }

}
