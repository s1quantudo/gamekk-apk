using UnityEngine;
public class TouchScreenKeyboard
{

    public sealed class __TabState
    {
        public bool hideInput;
        public bool visible;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_TouchScreenKeyboard;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_TouchScreenKeyboard = s;
            }
            return s;
        }
    }
    public static ref bool hideInput => ref _S.hideInput;
    public static ref bool visible => ref _S.visible;

	public bool done;

	public string text;

	public static UnityEngine.TouchScreenKeyboard Open(string text, TouchScreenKeyboardType t, bool b1, bool b2, bool type, bool b3, string caption)
	{
		if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
		{
			TouchScreenKeyboard.hideInput = true;
			return UnityEngine.TouchScreenKeyboard.Open(text, (UnityEngine.TouchScreenKeyboardType)(int)t, b1, b2, type, b3, caption);
		}
		return null;
	}

	public static void Clear()
	{
		visible = false;
	}
}
