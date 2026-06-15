using System.Reflection;
namespace DalApi;
using static DalApi.DalConfig;

public static class Factory
{
    public static IDal Get
    {
        get
        {
            string dalType = s_dalName ?? throw new DalConfigException("DAL name missing");

            if (!s_dalPackages.TryGetValue(dalType, out string? dal) || dal == null)
                throw new DalConfigException($"Package for {dalType} not found");

            string dllPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dal + ".dll");

            Assembly asm = Assembly.LoadFrom(dllPath);

            Type? type = asm.GetTypes().FirstOrDefault(t => t.Name == dal);

            if (type == null)
                throw new DalConfigException($"Class {dal} not found");

            return type.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static)
                       ?.GetValue(null) as IDal
                       ?? throw new DalConfigException($"Instance property not found in {dal}");
        }
    }
}