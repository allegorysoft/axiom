using Allegory.Axiom.DependencyInjection;

namespace Allegory.Axiom.Application;

// Implement these
public interface IReadOnlyAppService;

public abstract class ReadOnlyAppService : IReadOnlyAppService, ISingletonService;