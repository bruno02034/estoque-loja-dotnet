namespace EstoqueLoja.Domain.Exceptions;

// Lançada quando o registro procurado não existe (vira HTTP 404 na API).
public class NaoEncontradoException : Exception
{
    public NaoEncontradoException(string mensagem) : base(mensagem) { }
}
