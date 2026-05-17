namespace NevanaGear.Application.DTOs.Auth;

public sealed record RegisterRequest(
    string Name,
    string Username,
    int SecretQuestionId,
    string SecretAnswer,
    string Password,
    string ConfirmPassword);

public sealed record LoginRequest(string Username, string Password);

public sealed record AuthResponse(int UserId, string Name, string Username, string Token, DateTime ExpiresAt);

public sealed record SecretQuestionOption(int Id, string Question);

public sealed record RecoveryQuestionResponse(string Username, int SecretQuestionId, string SecretQuestion);

public sealed record ResetPasswordRequest(
    string Username,
    string SecretAnswer,
    string NewPassword,
    string ConfirmPassword);
