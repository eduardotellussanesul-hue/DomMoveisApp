namespace DomMoveisApp.Shared.Constants;

public static class ErrorMessages
{
    // Auth
    public const string DefaultLoginError = "Erro ao fazer login. Tente novamente.";
    public const string InvalidTokens = "Tokens inválidos retornados pela API.";
    public const string InvalidCredentials = "Credenciais inválidas. Verifique email e senha.";
    public const string UserInactive = "Usuário inativo. Entre em contato com o administrador.";
    public const string Unauthorized = "Você não está autorizado a acessar este recurso.";

    // Network
    public const string NetworkError = "Erro de rede. Verifique sua conexão.";
    public const string TimeoutError = "A requisição excedeu o tempo limite.";
    public const string ServerError = "Erro interno do servidor.";

    // Validation
    public const string RequiredField = "Este campo é obrigatório.";
    public const string InvalidEmail = "Digite um email válido.";
    public const string PasswordMinLength = "A senha deve ter no mínimo 6 caracteres.";

    // Generic
    public const string UnknownError = "Ocorreu um erro inesperado.";
}