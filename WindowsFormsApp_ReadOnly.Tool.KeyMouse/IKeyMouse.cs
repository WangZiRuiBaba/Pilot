using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly.Tool.KeyMouse;

/// <summary>
/// I按键鼠标。调用方依赖的方法集合。
/// </summary>
internal interface IKeyMouse
{
	bool Connect(string[] args);

	void Close();

	void KeyDown(int key);

	void KeyUp(int key);

	void ReleaseAllKeys();

	void MouseMove(int x, int y);

	void MouseUp(int x, int y, int button);

	void MouseDown(int x, int y, int button);

	void MouseWheel(int x, int y, byte direction);

	void MouseDrag(int startX, int startY, int endX, int endY);

	int KeysToKeyCode(Keys key);
}
