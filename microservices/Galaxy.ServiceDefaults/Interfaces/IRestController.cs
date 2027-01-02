using Galaxy.ServiceDefaults.Reads.Controller;
using Galaxy.ServiceDefaults.Writes.Controller;

namespace Galaxy.ServiceDefaults.Controller;

public interface IRestController<TKey, TResponse, TFilter, TCreate, TUpdate>
    : IReadController<TKey, TResponse, TFilter>,
      ICreateController<TResponse, TCreate>,
      IUpdateController<TKey, TResponse, TUpdate>,
      IDeleteController<TKey>;
