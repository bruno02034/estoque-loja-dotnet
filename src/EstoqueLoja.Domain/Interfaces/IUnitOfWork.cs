namespace EstoqueLoja.Domain.Interfaces;

// Efetiva (commit) todas as alterações pendentes em uma única transação.
public interface IUnitOfWork
{
    Task<bool> CommitAsync();
}
