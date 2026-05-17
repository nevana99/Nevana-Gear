namespace NevanaGear.Application.Common;

public static class SecretQuestions
{
    public static IReadOnlyDictionary<int, string> All { get; } = new Dictionary<int, string>
    {
        [1] = "Qual era o nome do seu primeiro animal de estimação?",
        [2] = "Qual é o nome da cidade onde você nasceu?",
        [3] = "Qual era o apelido da sua infância?",
        [4] = "Qual é o nome da sua primeira escola?",
        [5] = "Qual é o nome do seu melhor amigo de infância?"
    };

    public static bool Exists(int id) => All.ContainsKey(id);
}
