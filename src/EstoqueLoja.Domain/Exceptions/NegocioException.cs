namespace EstoqueLoja.Domain.Exceptions;

// Lançada quando uma regra de negócio é violada (vira HTTP 400 na API).
public class NegocioException : Exception
{
    public NegocioException(string mensagem) : base(mensagem) { }
}
