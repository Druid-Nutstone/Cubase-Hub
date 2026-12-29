namespace Cubase.Macro.Services.Scripts.Project
{
    public interface IScriptProjectService
    {
        string? GetCubaseProjectScriptPath();

        string? GetCubaseProjectScriptDataPath();

        bool IsCubaseActive();

        string? GetScriptDataPath();
    }
}
