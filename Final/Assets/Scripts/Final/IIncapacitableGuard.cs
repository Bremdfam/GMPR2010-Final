public interface IIncapacitableGuard
{
    bool IsIncapacitated { get; }

    void Incapacitate();
}