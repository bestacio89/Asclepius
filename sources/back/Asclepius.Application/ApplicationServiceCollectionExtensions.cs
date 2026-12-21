using Franz.Common.Mapping.Extensions;
using Franz.Common.Mediator.Extensions;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;


namespace Asclepius.Application;
public static class ApplicationServiceCollectionExtensions
{
  public static IServiceCollection RegisterApplicationServices(this IServiceCollection collection)
  {


   collection.AddAsclepiusMapping(Assembly.GetExecutingAssembly());
   collection.AddAsclepiusMediatorV2Default(null, Assembly.GetExecutingAssembly());

    return collection;
  }

}
