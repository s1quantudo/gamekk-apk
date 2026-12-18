using System;
using System.Threading;

public class TField : IActionListener
{

    public sealed class __TabState
    {
        public int typeXpeed;
        public int[] MAX_TIME_TO_CONFIRM_KEY;
        public int CARET_HEIGHT;
        public string[] print;
        public string[] printA;
        public string[] printBB;
        public int lastKey;
        public bool isQwerty;
        public int typingModeAreaWidth;
        public int mode;
        public long timeChangeMode;
        public string[] modeNotify;
        public int changeModeKey;
        public sbyte abc;
        public sbyte Abc;
        public sbyte number123;
        public TField currentTField;
        public int changeDau;
        public string printDau;
        public UnityEngine.TouchScreenKeyboard kb;
        public int[][] BBKEY;
    }

    private static void _InitTabState(__TabState s)
    {
        s.typeXpeed = 2;
        s.MAX_TIME_TO_CONFIRM_KEY = new int[7] { 30, 14, 11, 9, 6, 4, 2 };
        s.CARET_HEIGHT = 0;
        s.print = new string[12]
	{
		" 0", ".,@?!_1\"/$-():*+<=>;%&~#%^&*{}[];'/1", "abc2áàảãạâấầẩẫậăắằẳẵặ2", "def3đéèẻẽẹêếềểễệ3", "ghi4íìỉĩị4", "jkl5", "mno6óòỏõọôốồổỗộơớờởỡợ6", "pqrs7", "tuv8úùủũụưứừửữự8", "wxyz9ýỳỷỹỵ9",
		"*", "#"
	};
        s.printA = new string[12]
	{
		"0", "1", "abc2", "def3", "ghi4", "jkl5", "mno6", "pqrs7", "tuv8", "wxyz9",
		"0", "0"
	};
        s.printBB = new string[17]
	{
		" 0", "er1", "ty2", "ui3", "df4", "gh5", "jk6", "cv7", "bn8", "m9",
		"0", "0", "qw!", "as?", "zx", "op.", "l,"
	};
        s.lastKey = -1984;
        s.isQwerty = true;
        s.mode = 0;
        s.modeNotify = new string[4] { "abc", "Abc", "ABC", "123" };
        s.changeModeKey = 11;
        s.abc = 0;
        s.Abc = 1;
        s.number123 = 3;
        s.printDau = "aáàảãạâấầẩẫậăắằẳẵặeéèẻẽẹêếềểễệiíìỉĩịoóòỏõọôốồổỗộơớờởỡợuúùủũụưứừửữựyýỳỷỹỵ";
        s.BBKEY = new int[17][]
	{
		new int[2] { 32, 48 },
		new int[2] { 49, 69 },
		new int[2] { 50, 84 },
		new int[2] { 51, 85 },
		new int[2] { 52, 68 },
		new int[2] { 53, 71 },
		new int[2] { 54, 74 },
		new int[2] { 55, 67 },
		new int[2] { 56, 66 },
		new int[2] { 57, 77 },
		new int[2] { 42, 128 },
		new int[2] { 35, 137 },
		new int[2] { 33, 113 },
		new int[2] { 63, 97 },
		new int[3] { 64, 121, 122 },
		new int[2] { 46, 111 },
		new int[2] { 44, 108 }
	};
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_TField;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_TField = s;
                _InitTabState(s);
            }
            return s;
        }
    }
	public bool isFocus;

	public int x;

	public int y;

	public int width;

	public int height;

	public bool lockArrow;

	public bool justReturnFromTextBox;

	public bool paintFocus = true;

	public const sbyte KEY_LEFT = 14;

	public const sbyte KEY_RIGHT = 15;

	public const sbyte KEY_CLEAR = 19;
    public static ref int typeXpeed => ref _S.typeXpeed;
    private static int[] MAX_TIME_TO_CONFIRM_KEY => _S.MAX_TIME_TO_CONFIRM_KEY;
    private static ref int CARET_HEIGHT => ref _S.CARET_HEIGHT;

	private static readonly int CARET_WIDTH = 1;

	private static readonly int CARET_SHOWING_TIME = 5;

	private static readonly int TEXT_GAP_X = 4;

	private static readonly int MAX_SHOW_CARET_COUNER = 10;

	public static readonly int INPUT_TYPE_ANY = 0;

	public static readonly int INPUT_TYPE_NUMERIC = 1;

	public static readonly int INPUT_TYPE_PASSWORD = 2;

	public static readonly int INPUT_ALPHA_NUMBER_ONLY = 3;
    private static ref string[] print => ref _S.print;
    private static ref string[] printA => ref _S.printA;
    private static ref string[] printBB => ref _S.printBB;

	private string text = string.Empty;

	private string passwordText = string.Empty;

	private string paintedText = string.Empty;

	private int caretPos;

	private int counter;

	private int maxTextLenght = 500;

	private int offsetX;
    private static ref int lastKey => ref _S.lastKey;

	private int keyInActiveState;

	private int indexOfActiveChar;

	private int showCaretCounter = MAX_SHOW_CARET_COUNER;

	private int inputType = INPUT_TYPE_ANY;
    public static ref bool isQwerty => ref _S.isQwerty;
    public static ref int typingModeAreaWidth => ref _S.typingModeAreaWidth;
    public static ref int mode => ref _S.mode;
    public static ref long timeChangeMode => ref _S.timeChangeMode;
    public static string[] modeNotify => _S.modeNotify;

	public static readonly int NOKIA = 0;

	public static readonly int MOTO = 1;

	public static readonly int ORTHER = 2;

	public static readonly int BB = 3;
    public static ref int changeModeKey => ref _S.changeModeKey;
    public static sbyte abc => _S.abc;
    public static sbyte Abc => _S.Abc;

	public static readonly sbyte ABC = 2;
    public static sbyte number123 => _S.number123;
    public static ref TField currentTField => ref _S.currentTField;

	public bool isTfield;

	public string name = string.Empty;

	public string title = string.Empty;

	public string title_Null = string.Empty;

	public Command cmdClear;

	public Command cmdDoneAction;

	private mScreen parentScr;

	private int timeDelayKyCode;

	private int holdCount;
    public static ref int changeDau => ref _S.changeDau;

	private int indexDau = -1;

	private int indexTemplate;

	private int indexCong;

	private long timeDau;
    private static ref string printDau => ref _S.printDau;

	public bool showSubTextField = true;
    public static ref UnityEngine.TouchScreenKeyboard kb => ref _S.kb;
    public static ref int[][] BBKEY => ref _S.BBKEY;

	public TField(mScreen parentScr)
	{
		text = string.Empty;
		this.parentScr = parentScr;
		init();
	}

	public TField()
	{
		text = string.Empty;
		init();
	}

	public TField(int x, int y, int w, int h)
	{
		text = string.Empty;
		init();
		this.x = x;
		this.y = y;
		width = w;
		height = h;
	}

	public TField(string text, int maxLen, int inputType)
	{
		this.text = text;
		maxTextLenght = maxLen;
		this.inputType = inputType;
		init();
		isTfield = true;
	}

	public static bool setNormal(char ch)
	{
		if ((ch < '0' || ch > '9') && (ch < 'A' || ch > 'Z') && (ch < 'a' || ch > 'z'))
		{
			return false;
		}
		return true;
	}

	public static void setVendorTypeMode(int mode)
	{
		if (mode == MOTO)
		{
			print[0] = "0";
			print[10] = " *";
			print[11] = "#";
			changeModeKey = 35;
		}
		else if (mode == NOKIA)
		{
			print[0] = " 0";
			print[10] = "*";
			print[11] = "#";
			changeModeKey = 35;
		}
		else if (mode == ORTHER)
		{
			print[0] = "0";
			print[10] = "*";
			print[11] = " #";
			changeModeKey = 42;
		}
	}

	public void init()
	{
		CARET_HEIGHT = mScreen.ITEM_HEIGHT + 1;
		cmdClear = new Command(mResources.DELETE, this, 1000, null);
		if (Main.isPC)
		{
			typeXpeed = 0;
		}
	}

	public void clearKeyWhenPutText(int keyCode)
	{
		if (keyCode == -8 && timeDelayKyCode <= 0)
		{
			if (timeDelayKyCode <= 0)
			{
				timeDelayKyCode = 3;
			}
			clear();
		}
	}

	public void clear()
	{
		if (caretPos > 0 && text.Length > 0)
		{
			text = text.Substring(0, caretPos - 1);
			caretPos--;
			setOffset(0);
			setPasswordTest();
			if (kb != null)
			{
				kb.text = text;
			}
		}
	}

	public void clearAll()
	{
		if (caretPos > 0 && text.Length > 0)
		{
			text = text.Substring(0, text.Length - 1);
			caretPos--;
			setOffset();
			setPasswordTest();
			setFocusWithKb(true);
			if (kb != null)
			{
				kb.text = string.Empty;
			}
		}
	}

	public void setOffset()
	{
		if (paintedText != null && mFont.tahoma_8b != null)
		{
			if (inputType == INPUT_TYPE_PASSWORD)
			{
				paintedText = passwordText;
			}
			else
			{
				paintedText = text;
			}
			if (offsetX < 0 && mFont.tahoma_8b.getWidth(paintedText) + offsetX < width - TEXT_GAP_X - 13 - typingModeAreaWidth)
			{
				offsetX = width - 10 - typingModeAreaWidth - mFont.tahoma_8b.getWidth(paintedText);
			}
			if (offsetX + mFont.tahoma_8b.getWidth(paintedText.Substring(0, caretPos)) <= 0)
			{
				offsetX = -mFont.tahoma_8b.getWidth(paintedText.Substring(0, caretPos));
				offsetX += 40;
			}
			else if (offsetX + mFont.tahoma_8b.getWidth(paintedText.Substring(0, caretPos)) >= width - 12 - typingModeAreaWidth)
			{
				offsetX = width - 10 - typingModeAreaWidth - mFont.tahoma_8b.getWidth(paintedText.Substring(0, caretPos)) - 2 * TEXT_GAP_X;
			}
			if (offsetX > 0)
			{
				offsetX = 0;
			}
		}
	}

	private void keyPressedAny(int keyCode)
	{
		string[] array = ((inputType != INPUT_TYPE_PASSWORD && inputType != INPUT_ALPHA_NUMBER_ONLY) ? print : printA);
		if (keyCode == lastKey)
		{
			indexOfActiveChar = (indexOfActiveChar + 1) % array[keyCode - 48].Length;
			char c = array[keyCode - 48][indexOfActiveChar];
			string text = string.Concat(arg1: (mode == 0) ? char.ToLower(c) : ((mode == 1) ? char.ToUpper(c) : ((mode != 2) ? array[keyCode - 48][array[keyCode - 48].Length - 1] : char.ToUpper(c))), arg0: this.text.Substring(0, caretPos - 1));
			if (caretPos < this.text.Length)
			{
				text += this.text.Substring(caretPos, this.text.Length);
			}
			this.text = text;
			keyInActiveState = MAX_TIME_TO_CONFIRM_KEY[typeXpeed];
			setPasswordTest();
		}
		else if (this.text.Length < maxTextLenght)
		{
			if (mode == 1 && lastKey != -1984)
			{
				mode = 0;
			}
			indexOfActiveChar = 0;
			char c2 = array[keyCode - 48][indexOfActiveChar];
			string text2 = string.Concat(arg1: (mode == 0) ? char.ToLower(c2) : ((mode == 1) ? char.ToUpper(c2) : ((mode != 2) ? array[keyCode - 48][array[keyCode - 48].Length - 1] : char.ToUpper(c2))), arg0: this.text.Substring(0, caretPos));
			if (caretPos < this.text.Length)
			{
				text2 += this.text.Substring(caretPos, this.text.Length);
			}
			this.text = text2;
			keyInActiveState = MAX_TIME_TO_CONFIRM_KEY[typeXpeed];
			caretPos++;
			setPasswordTest();
			setOffset();
		}
		lastKey = keyCode;
	}

	private void keyPressedAscii(int keyCode)
	{
		if (Main.isPC)
		{
			if (inputType == INPUT_TYPE_NUMERIC)
			{
				if (keyCode < 48 || keyCode > 57)
				{
					return;
				}
			}
			else if (inputType == INPUT_ALPHA_NUMBER_ONLY)
			{
				bool okAlphaNum = (keyCode >= 48 && keyCode <= 57)
					|| (keyCode >= 65 && keyCode <= 90)
					|| (keyCode >= 97 && keyCode <= 122)
					|| keyCode == 95 || keyCode == 64 || keyCode == 46 || keyCode == 45;
				if (!okAlphaNum)
				{
					return;
				}
			}
			else if (inputType == INPUT_TYPE_PASSWORD)
			{
				if (keyCode < 33 || keyCode > 126)
				{
					return;
				}
			}
		}
		else if ((inputType == INPUT_TYPE_PASSWORD || inputType == INPUT_ALPHA_NUMBER_ONLY) && (keyCode < 48 || keyCode > 57) && (keyCode < 65 || keyCode > 90) && (keyCode < 97 || keyCode > 122))
		{
			return;
		}
		if (this.text.Length < maxTextLenght)
		{
			string text = this.text.Substring(0, caretPos) + (char)keyCode;
			if (caretPos < this.text.Length)
			{
				text += this.text.Substring(caretPos, this.text.Length - caretPos);
			}
			this.text = text;
			caretPos++;
			setPasswordTest();
			setOffset(0);
		}
		if (kb != null)
		{
			kb.text = this.text;
		}
	}

	public static void setMode()
	{
		mode++;
		if (mode > 3)
		{
			mode = 0;
		}
		lastKey = changeModeKey;
		timeChangeMode = Environment.TickCount / 1000;
	}

	private void setDau()
	{
		timeDau = Environment.TickCount / 100;
		if (indexDau == -1)
		{
			for (int num = caretPos; num > 0; num--)
			{
				char c = this.text[num - 1];
				for (int i = 0; i < printDau.Length; i++)
				{
					char c2 = printDau[i];
					if (c == c2)
					{
						indexTemplate = i;
						indexCong = 0;
						indexDau = num - 1;
						return;
					}
				}
			}
			indexDau = -1;
		}
		else
		{
			indexCong++;
			if (indexCong >= 6)
			{
				indexCong = 0;
			}
			string text = this.text.Substring(0, indexDau);
			string text2 = this.text.Substring(indexDau + 1);
			string text3 = printDau.Substring(indexTemplate + indexCong, 1);
			this.text = text + text3 + text2;
		}
	}

	public bool keyPressed(int keyCode)
	{
		if (Main.isPC && keyCode == -8)
		{
			clearKeyWhenPutText(-8);
			return true;
		}
		if (keyCode == 8 || keyCode == -8 || keyCode == 204)
		{
			clear();
			return true;
		}
		if (isQwerty && keyCode >= 32)
		{
			keyPressedAscii(keyCode);
			return false;
		}
		if (keyCode == changeDau && inputType == INPUT_TYPE_ANY)
		{
			setDau();
			return false;
		}
		if (keyCode == 42)
		{
			keyCode = 58;
		}
		if (keyCode == 35)
		{
			keyCode = 59;
		}
		if (keyCode >= 48 && keyCode <= 59)
		{
			if (inputType == INPUT_TYPE_ANY || inputType == INPUT_TYPE_PASSWORD || inputType == INPUT_ALPHA_NUMBER_ONLY)
			{
				keyPressedAny(keyCode);
			}
			else if (inputType == INPUT_TYPE_NUMERIC)
			{
				keyPressedAscii(keyCode);
				keyInActiveState = 1;
			}
		}
		else
		{
			indexOfActiveChar = 0;
			lastKey = -1984;
			if (keyCode == 14 && !lockArrow)
			{
				if (caretPos > 0)
				{
					caretPos--;
					setOffset(0);
					showCaretCounter = MAX_SHOW_CARET_COUNER;
					return false;
				}
			}
			else if (keyCode == 15 && !lockArrow)
			{
				if (caretPos < text.Length)
				{
					caretPos++;
					setOffset(0);
					showCaretCounter = MAX_SHOW_CARET_COUNER;
					return false;
				}
			}
			else
			{
				if (keyCode == 19)
				{
					clear();
					return false;
				}
				lastKey = keyCode;
			}
		}
		return true;
	}

	public void setOffset(int index)
	{
		if (inputType == INPUT_TYPE_PASSWORD)
		{
			paintedText = passwordText;
		}
		else
		{
			paintedText = text;
		}
		int num = mFont.tahoma_8b.getWidth(paintedText.Substring(0, caretPos));
		switch (index)
		{
		case -1:
			if (num + offsetX < 15 && caretPos > 0 && caretPos < paintedText.Length)
			{
				offsetX += mFont.tahoma_8b.getWidth(paintedText.Substring(caretPos, 1));
			}
			break;
		case 1:
			if (num + offsetX > width - 25 && caretPos < paintedText.Length && caretPos > 0)
			{
				offsetX -= mFont.tahoma_8b.getWidth(paintedText.Substring(caretPos - 1, 1));
			}
			break;
		default:
			offsetX = -(num - (width - 12));
			break;
		}
		if (offsetX > 0)
		{
			offsetX = 0;
		}
		else if (offsetX < 0)
		{
			int num2 = mFont.tahoma_8b.getWidth(paintedText) - (width - 12);
			if (offsetX < -num2)
			{
				offsetX = -num2;
			}
		}
	}

	public int getVisualHeight()
	{
		return System.Math.Max(height, 27);
	}

	public void paint(mGraphics g)
	{
		g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
		bool flag = isFocused();
		if (inputType == INPUT_TYPE_PASSWORD)
		{
			paintedText = passwordText;
		}
		else
		{
			paintedText = text;
		}
		if (paintedText.Equals(string.Empty))
		{
			paintedText = title_Null;
		}
		int visH = getVisualHeight();
		int innerY = y + 1;
		int innerH = visH - 2;
		GameCanvas.paintz.paintInputTf(g, flag, x, y, width, visH, TEXT_GAP_X + offsetX + x + 1, innerY, paintedText);
		g.setClip(x + 3, innerY, System.Math.Max(1, width - 6), innerH);
		g.setColor(0);
		if (flag)
		{
			if (keyInActiveState == 0 && (showCaretCounter > 0 || counter / CARET_SHOWING_TIME % 4 == 0))
			{
				g.setColor(11184810);
				int caretX = TEXT_GAP_X + offsetX + x + 1 + mFont.tahoma_8b.getWidth(paintedText.Substring(0, caretPos) + "a") - CARET_WIDTH - mFont.tahoma_8b.getWidth("a");
				int caretY = innerY + (innerH - CARET_HEIGHT) / 2;
				g.fillRect(caretX, caretY, CARET_WIDTH, CARET_HEIGHT);
			}
			GameCanvas.resetTrans(g);
			if (text != null && text.Length > 0 && !Main.isPC)
			{
				g.drawImage(GameCanvas.imgClear, x + width - 12, innerY + innerH / 2, mGraphics.VCENTER | mGraphics.HCENTER);
			}
		}
	}

	public void paint_NonSetClip(mGraphics g)
	{
		bool flag = isFocused();
		if (inputType == INPUT_TYPE_PASSWORD)
		{
			paintedText = passwordText;
		}
		else
		{
			paintedText = text;
		}
		if (paintedText.Equals(string.Empty))
		{
			paintedText = title_Null;
		}
		int visH = getVisualHeight();
		int innerY = y + 1;
		int innerH = visH - 2;
		GameCanvas.paintz.paintInputTf_new(g, flag, x, y, width, visH, TEXT_GAP_X + offsetX + x + 1, innerY, paintedText);
		g.setColor(0);
		if (flag)
		{
			if (keyInActiveState == 0 && (showCaretCounter > 0 || counter / CARET_SHOWING_TIME % 4 == 0))
			{
				g.setColor(11184810);
				int caretX = TEXT_GAP_X + offsetX + x + 1 + mFont.tahoma_8b.getWidth(paintedText.Substring(0, caretPos) + "a") - CARET_WIDTH - mFont.tahoma_8b.getWidth("a");
				int caretY = innerY + (innerH - CARET_HEIGHT) / 2;
				g.fillRect(caretX, caretY, CARET_WIDTH, CARET_HEIGHT);
			}
			if (text != null && text.Length > 0 && !Main.isPC)
			{
				g.drawImage(GameCanvas.imgClear, x + width - 12, innerY + innerH / 2, mGraphics.VCENTER | mGraphics.HCENTER);
			}
		}
	}

	private bool isFocused()
	{
		return isFocus;
	}

	public string subString(string str, int index, int indexTo)
	{
		if (index >= 0 && indexTo > str.Length - 1)
		{
			return str.Substring(index);
		}
		if (index < 0 || index > str.Length - 1 || indexTo < 0 || indexTo > str.Length - 1)
		{
			return string.Empty;
		}
		string text = string.Empty;
		for (int i = index; i < indexTo; i++)
		{
			text += str[i];
		}
		return text;
	}

	private void setPasswordTest()
	{
		if (inputType == INPUT_TYPE_PASSWORD)
		{
			passwordText = string.Empty;
			for (int i = 0; i < text.Length; i++)
			{
				passwordText += "*";
			}
			if (keyInActiveState > 0 && caretPos > 0)
			{
				passwordText = passwordText.Substring(0, caretPos - 1) + text[caretPos - 1] + passwordText.Substring(caretPos, passwordText.Length);
			}
		}
	}

	public void update()
	{
		if (Main.isPC)
		{
			if (timeDelayKyCode > 0)
			{
				timeDelayKyCode--;
			}
			if (timeDelayKyCode <= 0)
			{
				timeDelayKyCode = 0;
			}
		}
		if (kb != null && currentTField == this)
		{
			string kbText = kb.text;
			if (kbText != null && kbText.Length <= maxTextLenght && !kbText.Equals(this.text))
			{
				setText(kbText);
			}
			if (kb.done)
			{
				Command doneAction = cmdDoneAction;
				kb.text = string.Empty;
				kb.active = false;
				kb = null;
				currentTField = null;
				if (doneAction != null)
				{
					doneAction.performAction();
				}
			}
			else if (kb.status == UnityEngine.TouchScreenKeyboard.Status.Canceled)
			{
				kb = null;
				currentTField = null;
			}
		}
		counter++;
		if (keyInActiveState > 0)
		{
			keyInActiveState--;
			if (keyInActiveState == 0)
			{
				indexOfActiveChar = 0;
				if (mode == 1 && lastKey != changeModeKey && isFocus)
				{
					mode = 0;
				}
				lastKey = -1984;
				setPasswordTest();
			}
		}
		if (showCaretCounter > 0)
		{
			showCaretCounter--;
		}
		if (GameCanvas.isPointerJustRelease)
		{
			if (GameCanvas.currentScreen == RegisterScr.instance)
			{
				setTextBox(RegisterScr.gI().scroll.cmy);
			}
			else
			{
				setTextBox();
			}
		}
		if (indexDau != -1 && Environment.TickCount / 100 - timeDau > 5)
		{
			indexDau = -1;
		}
	}

	public void setTextBox()
	{
		int hitH = getVisualHeight();
		if (Main.isPC)
		{
			if (GameCanvas.isPointerHoldIn(x, y, width, hitH))
			{
				setFocusWithKb(true);
			}
			return;
		}
		if (GameCanvas.isPointerHoldIn(x + width - 20, y, 40, hitH))
		{
			if (!Main.isPC)
			{
				setFocusWithKb(true);
				if (kb != null)
				{
					kb.text = string.Empty;
				}
				clearAll();
			}
		}
		else if (GameCanvas.isPointerHoldIn(x, y, width - 20, hitH))
		{
			setFocusWithKb(true);
		}
		else
		{
			setFocus(false);
		}
	}

	public void setTextBox(int yCam)
	{
		int hitH = getVisualHeight();
		if (Main.isPC)
		{
			if (GameCanvas.isPointerHoldIn(x, y - yCam, width, hitH))
			{
				setFocusWithKb(true);
			}
			return;
		}
		if (GameCanvas.isPointerHoldIn(x + width - 20, y - yCam, 40, hitH))
		{
			if (!Main.isPC)
			{
				setFocusWithKb(true);
				if (kb != null)
				{
					kb.text = string.Empty;
				}
				clearAll();
			}
		}
		else if (GameCanvas.isPointerHoldIn(x, y - yCam, width - 20, hitH))
		{
			setFocusWithKb(true);
		}
		else
		{
			setFocus(false);
		}
	}

	public void setFocus(bool isFocus)
	{
		if (this.isFocus != isFocus)
		{
			mode = 0;
		}
		lastKey = -1984;
		timeChangeMode = (int)(DateTime.Now.Ticks / 1000);
		this.isFocus = isFocus;
		if (isFocus)
		{
			currentTField = this;
			if (kb != null)
			{
				kb.text = currentTField.text;
			}
		}
	}

	public void setFocusWithKb(bool isFocus)
	{
		if (this.isFocus != isFocus)
		{
			mode = 0;
		}
		lastKey = -1984;
		timeChangeMode = (int)(DateTime.Now.Ticks / 1000);
		this.isFocus = isFocus;
		if (isFocus)
		{
			currentTField = this;
		}
		else if (currentTField == this)
		{
			currentTField = null;
		}
		if (!isFocus)
		{
			if (kb != null)
			{
				kb.text = string.Empty;
				kb.active = false;
				kb = null;
			}
			return;
		}
		if (Thread.CurrentThread.Name == Main.mainThreadName && currentTField != null)
		{
			isFocus = true;
			TouchScreenKeyboard.hideInput = !currentTField.showSubTextField;
			TouchScreenKeyboardType t = TouchScreenKeyboardType.ASCIICapable;
			if (inputType == INPUT_TYPE_NUMERIC)
			{
				t = TouchScreenKeyboardType.NumberPad;
			}
			bool type = false;
			if (inputType == INPUT_TYPE_PASSWORD)
			{
				type = true;
			}
			kb = TouchScreenKeyboard.Open(currentTField.text, t, false, false, type, false, currentTField.name);
			if (kb != null)
			{
				kb.text = currentTField.text;
			}
			Out.LogWarning("SHOW KEYBOARD FOR " + currentTField.text);
		}
	}

	public string getText()
	{
		return text;
	}

	public void setText(string text)
	{
		if (text != null)
		{
			lastKey = -1984;
			keyInActiveState = 0;
			indexOfActiveChar = 0;
			this.text = text;
			paintedText = text;
			setPasswordTest();
			caretPos = text.Length;
			if (text.Length == 0)
			{
				offsetX = 0;
			}
			setOffset();
			if (kb != null && currentTField == this)
			{
				kb.text = text;
			}
		}
	}

	public void clearTextAndKb(bool closeKb)
	{
		setText(string.Empty);
		if (kb != null && (currentTField == this || closeKb))
		{
			kb.text = string.Empty;
			if (closeKb)
			{
				kb.active = false;
				kb = null;
				if (currentTField == this)
				{
					currentTField = null;
				}
			}
		}
		if (closeKb)
		{
			isFocus = false;
		}
	}

	public void insertText(string text)
	{
		this.text = this.text.Substring(0, caretPos) + text + this.text.Substring(caretPos);
		setPasswordTest();
		caretPos += text.Length;
		setOffset();
	}

	public int getMaxTextLenght()
	{
		return maxTextLenght;
	}

	public void setMaxTextLenght(int maxTextLenght)
	{
		this.maxTextLenght = maxTextLenght;
	}

	public int getIputType()
	{
		return inputType;
	}

	public void setIputType(int iputType)
	{
		inputType = iputType;
	}

	public void PasteFromPcClipboard(string clip)
	{
		if (!Main.isPC || string.IsNullOrEmpty(clip))
		{
			return;
		}
		for (int i = 0; i < clip.Length; i++)
		{
			char ch = clip[i];
			if (ch >= ' ' && !char.IsControl(ch))
			{
				keyPressedAscii((int)ch);
			}
		}
	}

	public void perform(int idAction, object p)
	{
		if (idAction == 1000)
		{
			clear();
		}
	}
}
