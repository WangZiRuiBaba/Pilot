namespace WindowsFormsApp_ReadOnly.Game;

internal interface IMonsterSelector
{
	bool TryGet(out long ptr);
}

internal sealed class BtMonsterSelector : IMonsterSelector
{
	public static readonly BtMonsterSelector Instance = new BtMonsterSelector();

	public bool TryGet(out long ptr)
	{
		ptr = HandleBt.ReadMonsterPointer();
		return ptr > 0L;
	}
}

internal sealed class JqMonsterSelector : IMonsterSelector
{
	public static readonly JqMonsterSelector Instance = new JqMonsterSelector();

	public bool TryGet(out long ptr)
	{
		ptr = HandleJq.ReadMonsterPointer();
		return ptr > 0L;
	}
}

internal sealed class WyMonsterSelector : IMonsterSelector
{
	public static readonly WyMonsterSelector Instance = new WyMonsterSelector();

	public bool TryGet(out long ptr)
	{
		ptr = HandleWy.ReadMonsterPointer();
		return ptr > 0L;
	}
}
