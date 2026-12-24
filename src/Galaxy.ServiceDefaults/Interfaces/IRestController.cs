using Galaxy.ServiceDefaults.Reads.Controller;
using Galaxy.ServiceDefaults.Writes.Controller;

namespace Galaxy.ServiceDefaults.Controller;

public interface IRestController<TKey, TDto, TFilter, TCreate, TUpdate, TPatch>
    : IReadController<TKey, TDto, TFilter>,
      ICreateController<TDto, TCreate>,
      IUpdateController<TKey, TDto, TUpdate>,
      IPatchController<TKey, TDto, TPatch>,
      IDeleteController<TKey>;
