using System.Reflection;

namespace Post.Data.Consumers;

public class Consumers
{
    void AddConsumers(Func<Type, bool> filter, params Assembly[] assemblies);
}