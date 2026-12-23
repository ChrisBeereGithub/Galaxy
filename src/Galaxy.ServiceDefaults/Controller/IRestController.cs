using Galaxy.ServiceDefaults.Reads.Controller;
using Galaxy.ServiceDefaults.Writes.Controller;

namespace Galaxy.ServiceDefaults.Controller;

/// <summary>
/// Full REST surface for a resource: GET (list, batch, get), POST, PUT, PATCH and DELETE. Controllers that support only
/// some verbs should implement the individual interfaces instead.
/// </summary>
public interface IRestController<TKey, TDto, TFilter, TCreate, TUpdate, TPatch>
    : IReadController<TKey, TDto, TFilter>,
      ICreateController<TDto, TCreate>,
      IUpdateController<TKey, TDto, TUpdate>,
      IPatchController<TKey, TDto, TPatch>,
      IDeleteController<TKey>;
