using NevanaGear.Application.Common;
using NevanaGear.Application.DTOs.Auth;
using NevanaGear.Application.Interfaces;
using NevanaGear.Domain.Entities;

namespace NevanaGear.Application.Services;

public sealed class AuthService(
    IUserRepository users,
    IPasswordHasher passwordHasher,
    ITokenService tokenService)
{
    public IReadOnlyList<SecretQuestionOption> GetSecretQuestions()
    {
        return SecretQuestions.All
            .Select(question => new SecretQuestionOption(question.Key, question.Value))
            .ToList();
    }

    public async Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var validation = ValidateRegistration(request);
        if (!validation.IsSuccess)
        {
            return Result<AuthResponse>.Failure(validation.Error!);
        }

        var username = NormalizeUsername(request.Username);
        if (await users.GetByUsernameAsync(username, cancellationToken) is not null)
        {
            return Result<AuthResponse>.Failure("Este usuário já está cadastrado.");
        }

        var user = new User
        {
            Name = request.Name.Trim(),
            Username = username,
            PasswordHash = passwordHasher.Hash(request.Password),
            SecretQuestionId = request.SecretQuestionId,
            SecretAnswerHash = passwordHasher.Hash(NormalizeSecretAnswer(request.SecretAnswer)),
            CreatedAt = DateTime.UtcNow
        };

        user.Id = await users.CreateAsync(user, cancellationToken);

        return Result<AuthResponse>.Success(tokenService.CreateToken(user));
    }

    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var username = NormalizeUsername(request.Username);
        var user = await users.GetByUsernameAsync(username, cancellationToken);
        if (user is null || !passwordHasher.Verify(user.PasswordHash, request.Password))
        {
            return Result<AuthResponse>.Failure("Usuário ou senha inválidos.");
        }

        return Result<AuthResponse>.Success(tokenService.CreateToken(user));
    }

    public async Task<Result<RecoveryQuestionResponse>> GetRecoveryQuestionAsync(string username, CancellationToken cancellationToken)
    {
        var normalizedUsername = NormalizeUsername(username);
        var user = await users.GetByUsernameAsync(normalizedUsername, cancellationToken);
        if (user is null || !SecretQuestions.All.TryGetValue(user.SecretQuestionId, out var question))
        {
            return Result<RecoveryQuestionResponse>.Failure("Usuário não encontrado.");
        }

        return Result<RecoveryQuestionResponse>.Success(new RecoveryQuestionResponse(user.Username, user.SecretQuestionId, question));
    }

    public async Task<Result> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        if (request.NewPassword != request.ConfirmPassword)
        {
            return Result.Failure("A confirmação de senha não confere.");
        }

        if (request.NewPassword.Length < 8)
        {
            return Result.Failure("A nova senha deve ter pelo menos 8 caracteres.");
        }

        var user = await users.GetByUsernameAsync(NormalizeUsername(request.Username), cancellationToken);
        if (user is null || !passwordHasher.Verify(user.SecretAnswerHash, NormalizeSecretAnswer(request.SecretAnswer)))
        {
            return Result.Failure("Resposta secreta inválida.");
        }

        await users.UpdatePasswordAsync(user.Id, passwordHasher.Hash(request.NewPassword), cancellationToken);
        return Result.Success();
    }

    private static Result ValidateRegistration(RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure("Informe o nome.");
        }

        if (string.IsNullOrWhiteSpace(request.Username))
        {
            return Result.Failure("Informe o usuário.");
        }

        if (!SecretQuestions.Exists(request.SecretQuestionId))
        {
            return Result.Failure("Selecione uma pergunta secreta válida.");
        }

        if (string.IsNullOrWhiteSpace(request.SecretAnswer))
        {
            return Result.Failure("Informe a resposta da pergunta secreta.");
        }

        if (request.Password.Length < 8)
        {
            return Result.Failure("A senha deve ter pelo menos 8 caracteres.");
        }

        if (request.Password != request.ConfirmPassword)
        {
            return Result.Failure("A confirmação de senha não confere.");
        }

        return Result.Success();
    }

    private static string NormalizeUsername(string username) => username.Trim().ToLowerInvariant();

    private static string NormalizeSecretAnswer(string answer) => answer.Trim().ToLowerInvariant();
}
