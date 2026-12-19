using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mFont
{
	public static int LEFT;

	public static int RIGHT = 1;

	public static int CENTER = 2;

	public static int RED;

	public static int YELLOW = 1;

	public static int GREEN = 2;

	public static int FATAL = 3;

	public static int MISS = 4;

	public static int ORANGE = 5;

	public static int ADDMONEY = 6;

	public static int MISS_ME = 7;

	public static int FATAL_ME = 8;

	public static int PVP_NORMAL = 9;

	public static int PVP_FATAL = 10;

	public static int PVP_MISS = 11;

	private int space;

	private Image imgFont;

	private string strFont;

	private int[][] fImages;

	public static mFont gI;

	public static mFont tahoma_7b_red;

	public static mFont tahoma_7b_blue;

	public static mFont tahoma_7b_purple;

	public static mFont tahoma_7b_yellow;

	public static mFont tahoma_7b_green;

	public static mFont tahoma_7b_white;

	public static mFont tahoma_7;

	public static mFont tahoma_7_blue1;

	public static mFont tahoma_7_white;

	public static mFont tahoma_7_yellow;

	public static mFont tahoma_7_grey;

	public static mFont tahoma_7_red;

	public static mFont tahoma_7_blue;

	public static mFont tahoma_7_green;

	public static mFont tahoma_8b;

	public static mFont tahoma_7_green2;

	public static mFont tahoma_7_brown;

	public static mFont number_yellow;

	public static mFont number_red;

	public static mFont number_green;

	public static mFont number_white;

	public static mFont number_orange;

	public static mFont numberb_yellow;

	public static mFont numberb_red;

	public static mFont numberb_green;

	public static mFont numberb_white;

	public static mFont numberb_orange;

	public static mFont tahoma_7_white_b;

	public static mFont number_fly_txt;

	public static mFont bigNumber_red;

	public static mFont bigNumber_While;

	public static mFont bigNumber_yellow;

	public static mFont bigNumber_green;

	public static mFont bigNumber_orange;

	public static mFont bigNumber_brown;

	public static mFont bigNumber_blue;

	public static mFont tahoma_7_brown1;

	public static mFont tahoma_7_silver;

	public Font myFont;

	private int height;

	private int wO;

	public Color color1 = Color.white;

	public Color color2 = Color.gray;

	public float customSize;

	public sbyte id;

	public int fstyle;

	private struct SplitCacheKey : IEquatable<SplitCacheKey>
	{
		public readonly string Text;
		public readonly int Width;
		public readonly int Zoom;

		public SplitCacheKey(string text, int width, int zoom)
		{
			Text = text;
			Width = width;
			Zoom = zoom;
		}

		public bool Equals(SplitCacheKey other)
		{
			return Width == other.Width && Zoom == other.Zoom && string.Equals(Text, other.Text, StringComparison.Ordinal);
		}

		public override bool Equals(object obj)
		{
			return obj is SplitCacheKey other && Equals(other);
		}

		public override int GetHashCode()
		{
			unchecked
			{
				int h = (Text != null) ? Text.GetHashCode() : 0;
				h = (h * 397) ^ Width;
				h = (h * 397) ^ Zoom;
				return h;
			}
		}
	}

	private GUIStyle _drawStyle;
	private int _drawStyleDefaultSize;
	private GUIStyle _vcenterStyle;
	private int _vcenterStyleDefaultSize;
	private GUIStyle _measureStyle;
	private int _measureStyleDefaultSize;
	private readonly GUIContent _measureContent = new GUIContent();
	private readonly Dictionary<string, int> _widthCache = new Dictionary<string, int>(128);
	private int _widthCacheZoom = -1;
	private readonly Dictionary<SplitCacheKey, string[]> _splitCache = new Dictionary<SplitCacheKey, string[]>(128);
	private static readonly string[] EmptyStringArray = new string[0];
	private const int MAX_WIDTH_CACHE = 512;
	private const int MAX_SPLIT_CACHE = 256;

	public string st1 = "áàảãạăắằẳẵặâấầẩẫậéèẻẽẹêếềểễệíìỉĩịóòỏõọôốồổỗộơớờởỡợúùủũụưứừửữựýỳỷỹỵđÁÀẢÃẠĂẮẰẲẴẶÂẤẦẨẪẬÉÈẺẼẸÊẾỀỂỄỆÍÌỈĨỊÓÒỎÕỌÔỐỒỔỖỘƠỚỜỞỠỢÚÙỦŨỤƯỨỪỬỮỰÝỲỶỸỴĐ";

	public string st2 = "\u00b8µ¶·¹\u00a8¾»¼½Æ©ÊÇÈÉËÐÌÎÏÑªÕÒÓÔÖÝ×ØÜÞãßáâä«èåæçé¬íêëìîóïñòô\u00adøõö÷ùýúûüþ®\u00b8µ¶·¹¡¾»¼½Æ¢ÊÇÈÉËÐÌÎÏÑ£ÕÒÓÔÖÝ×ØÜÞãßáâä¤èåæçé¥íêëìîóïñòô¦øõö÷ùýúûüþ§";

	public mFont(sbyte id)
	{
		string text = "normalFont2";
		if (id > 0 && id < 8)
		{
			text = "normalFont3";
		}
		else if (id >= 17 && id < 22)
		{
			text = "normalFont0";
		}
		else if (id >= 8 && id <= 15)
		{
			text = "normalFont1";
		}
		else if (id >= 22)
		{
			text = "normalFont4";
		}
		if (id >= 28)
		{
			text = "normalFont5";
		}
		if (id == 16)
		{
			text = "normalFont3";
		}
		if (id == 34 || id == 35 || id == 37 || id == 38)
		{
			text = "normalFont1";
		}
		this.id = id;
		text = "res/x" + mGraphics.zoomLevel + "/" + text;
		myFont = (Font)Resources.Load(text);
		color1 = setColorFont(id);
		color2 = setColorFont(id);
		wO = getWidthExactOf("o");
	}

	public static void init()
	{
		gI = new mFont(0);
		tahoma_7b_red = new mFont(1);
		tahoma_7b_blue = new mFont(2);
		tahoma_7b_purple = new mFont(3);
		tahoma_7b_yellow = new mFont(4);
		tahoma_7b_green = new mFont(5);
		tahoma_7b_white = new mFont(7);
		tahoma_7 = new mFont(8);
		tahoma_7_blue1 = new mFont(9);
		tahoma_7_white = new mFont(10);
		tahoma_7_yellow = new mFont(11);
		tahoma_7_grey = new mFont(12);
		tahoma_7_red = new mFont(13);
		tahoma_7_blue = new mFont(14);
		tahoma_7_green = new mFont(15);
		tahoma_8b = new mFont(16);
		number_yellow = new mFont(17);
		number_red = new mFont(18);
		number_green = new mFont(19);
		number_white = new mFont(20);
		number_orange = new mFont(21);
		numberb_yellow = new mFont(22);
		numberb_red = new mFont(23);
		numberb_green = new mFont(24);
		numberb_white = new mFont(25);
		numberb_orange = new mFont(26);
		tahoma_7_white_b = new mFont(27);
		bigNumber_red = new mFont(28);
		bigNumber_While = new mFont(29);
		bigNumber_yellow = new mFont(30);
		bigNumber_green = new mFont(31);
		bigNumber_orange = new mFont(32);
		bigNumber_blue = new mFont(33);
		tahoma_7_green2 = new mFont(34);
		tahoma_7_brown = new mFont(35);
		bigNumber_brown = new mFont(36);
		tahoma_7_brown1 = new mFont(37);
		tahoma_7_silver = new mFont(38);
	}

	public Color setColor(int rgb)
	{
		int num = rgb & 0xFF;
		int num2 = (rgb >> 8) & 0xFF;
		int num3 = (rgb >> 16) & 0xFF;
		float b = (float)num / 256f;
		float g = (float)num2 / 256f;
		float r = (float)num3 / 256f;
		return new Color(r, g, b);
	}

	public void setTypePaint(mGraphics g, string st, int x, int y, int align, sbyte idFont)
	{
		sbyte b = id;
		if (idFont > 0)
		{
			b = idFont;
		}
		x--;
		if (mGraphics.zoomLevel == 4)
		{
			y += 2;
		}
		switch (b)
		{
		case 1:
			color1 = Color.red;
			color2 = Color.red;
			_drawString(g, st, x, y, align);
			break;
		case 2:
			color1 = setColor(0x5EC2FF);
			color2 = setColor(0x5EC2FF);
			_drawString(g, st, x, y, align);
			break;
		case 3:
			color1 = setColor(13500671);
			color2 = setColor(13500671);
			_drawString(g, st, x, y, align);
			break;
		case 4:
			color1 = setColor(16755200);
			color2 = setColor(16755200);
			_drawString(g, st, x, y, align);
			break;
		case 5:
			color1 = Color.green;
			color2 = Color.green;
			_drawString(g, st, x, y, align);
			break;
		case 6:
			color1 = setColor(16776960);
			color2 = setColor(16776960);
			_drawString(g, st, x, y, align);
			break;
		case 7:
		case 27:
			color1 = Color.white;
			color2 = Color.white;
			_drawString(g, st, x, y, align);
			break;
		case 8:
			color1 = Color.black;
			color2 = Color.black;
			_drawString(g, st, x, y, align);
			break;
		case 9:
			color1 = setColor(0x6CEEFF);
			color2 = setColor(0x6CEEFF);
			_drawString(g, st, x, y, align);
			break;
		case 10:
			color1 = Color.white;
			color2 = Color.white;
			_drawString(g, st, x, y, align);
			break;
		case 11:
			color1 = Color.yellow;
			color2 = Color.yellow;
			_drawString(g, st, x, y, align);
			break;
		case 12:
			color1 = setColor(5592405);
			color2 = setColor(5592405);
			_drawString(g, st, x, y, align);
			break;
		case 13:
			color1 = Color.red;
			color2 = Color.red;
			_drawString(g, st, x, y, align);
			break;
		case 14:
			color1 = setColor(0x5EC2FF);
			color2 = setColor(0x5EC2FF);
			_drawString(g, st, x, y, align);
			break;
		case 15:
			color1 = setColor(8701737);
			color2 = setColor(8701737);
			_drawString(g, st, x, y, align);
			break;
		case 16:
			color1 = setColor(15655191);
			color2 = setColor(15655191);
			_drawString(g, st, x, y, align);
			break;
		case 17:
			color1 = setColor(0);
			color2 = setColor(0);
			_drawString(g, st, x - 1, y - 3, align);
			color1 = Color.yellow;
			color2 = Color.yellow;
			_drawString(g, st, x - 2, y - 3, align);
			break;
		case 18:
			color1 = setColor(0);
			color2 = setColor(0);
			_drawString(g, st, x - 1, y - 3, align);
			color1 = Color.red;
			color2 = Color.red;
			_drawString(g, st, x - 2, y - 3, align);
			break;
		case 19:
			color1 = setColor(0);
			color2 = setColor(0);
			_drawString(g, st, x - 1, y - 3, align);
			color1 = Color.green;
			color2 = Color.green;
			_drawString(g, st, x - 2, y - 3, align);
			break;
		case 20:
			color1 = setColor(0);
			color2 = setColor(0);
			_drawString(g, st, x - 1, y - 3, align);
			color1 = Color.white;
			color2 = Color.white;
			_drawString(g, st, x - 2, y - 3, align);
			break;
		case 21:
			color1 = setColor(0);
			color2 = setColor(0);
			_drawString(g, st, x - 1, y - 3, align);
			color1 = setColor(16096312);
			color2 = setColor(16096312);
			_drawString(g, st, x - 2, y - 3, align);
			break;
		case 22:
			color1 = setColor(5592405);
			color2 = setColor(5592405);
			_drawString(g, st, x, y + 1, align);
			color1 = Color.yellow;
			color2 = Color.yellow;
			_drawString(g, st, x, y, align);
			break;
		case 30:
			color1 = Color.black;
			color2 = Color.black;
			_drawString(g, st, x, y + 1, align);
			color1 = Color.yellow;
			color2 = Color.yellow;
			_drawString(g, st, x, y, align);
			break;
		case 23:
		case 28:
			color1 = setColor(5592405);
			color2 = setColor(5592405);
			_drawString(g, st, x, y + 1, align);
			color1 = Color.red;
			color2 = Color.red;
			_drawString(g, st, x, y, align);
			break;
		case 24:
		case 31:
			color1 = setColor(5592405);
			color2 = setColor(5592405);
			_drawString(g, st, x, y + 1, align);
			color1 = Color.green;
			color2 = Color.green;
			_drawString(g, st, x, y, align);
			break;
		case 25:
		case 29:
			color1 = setColor(5592405);
			color1 = setColor(5592405);
			_drawString(g, st, x, y + 1, align);
			color1 = Color.white;
			color2 = Color.white;
			_drawString(g, st, x, y, align);
			break;
		case 26:
		case 32:
			color1 = setColor(5592405);
			color1 = setColor(5592405);
			_drawString(g, st, x, y + 1, align);
			color1 = setColor(16096312);
			color1 = setColor(16096312);
			_drawString(g, st, x, y, align);
			break;
		case 33:
			color1 = setColor(5592405);
			color2 = setColor(5592405);
			_drawString(g, st, x, y + 1, align);
			color1 = setColor(0x5EC2FF);
			color2 = setColor(0x5EC2FF);
			_drawString(g, st, x, y, align);
			break;
		case 34:
			color1 = setColor(4783872);
			color2 = setColor(4783872);
			_drawString(g, st, x, y, align);
			break;
		case 35:
			color1 = setColor(10187351); // Gray background
			color2 = setColor(10187351);
			_drawString(g, st, x, y + 1, align);
			color1 = setColor(9257984); // Brown text
			color2 = setColor(9257984);
			_drawString(g, st, x, y, align);
			break;
		case 36:
			color1 = setColor(5701632);
			color2 = setColor(5701632);
			_drawString(g, st, x, y, align);
			break;
		case 37:
			color1 = setColor(9257984); // Brown text
			color2 = setColor(9257984);
			_drawString(g, st, x, y, align);
			break;
		case 38:
			color1 = setColor(0xCBD5E1); // Soft silver-white for unchecked options on X6 Obsidian
			color2 = setColor(0xCBD5E1);
			_drawString(g, st, x, y, align);
			break;
		}
	}

	public Color setColorFont(sbyte id)
	{
		switch (id)
		{
		case 1:
			return Color.red;
		case 2:
			return setColor(0x5EC2FF);
		case 3:
			return setColor(13500671);
		case 4:
			return setColor(16755200);
		case 5:
			return Color.green;
		case 6:
			return setColor(16776960);
		case 7:
			return Color.white;
		case 8:
			return Color.black;
		case 9:
			return setColor(0x6CEEFF);
		case 10:
			return Color.white;
		case 11:
			return Color.yellow;
		case 12:
			return setColor(5592405);
		case 13:
			return Color.red;
		case 14:
			return setColor(0x5EC2FF);
		case 15:
			return setColor(8701737);
		case 16:
			return setColor(15655191);
		case 17:
			return setColor(0);
		case 18:
			return setColor(0);
		case 19:
			return setColor(0);
		case 20:
			return setColor(0);
		case 21:
			return setColor(0);
		case 22:
		case 30:
			return setColor(5592405);
		case 23:
		case 28:
			return setColor(5592405);
		case 24:
		case 31:
			return setColor(5592405);
		case 25:
		case 29:
			return setColor(5592405);
		case 26:
		case 32:
			return setColor(5592405);
		case 34:
			return setColor(4783872);
		case 35:
			return setColor(9257984);
		case 36:
			return setColor(5701632);
		case 38:
			return setColor(0xCBD5E1);
		default:
			return Color.white;
		}
	}

	public void drawString(mGraphics g, string st, int x, int y, int align)
	{
		setTypePaint(g, st, x, y, align, 0);
	}

	public void drawString(mGraphics g, string st, int x, int y, int align, mFont font)
	{
		setTypePaint(g, st, x, y + 1, align, font.id);
		setTypePaint(g, st, x, y, align, 0);
	}

	private Color resolveVCenterColors(sbyte fontId, out bool hasShadow, out Color shadowColor)
	{
		hasShadow = false;
		shadowColor = Color.black;
		switch (fontId)
		{
		case 1: case 13: return Color.red;
		case 2: return setColor(0x5EC2FF);
		case 3: return setColor(13500671);
		case 4: return setColor(16755200);
		case 5: return Color.green;
		case 6: return setColor(16776960);
		case 7: case 10: case 27: return Color.white;
		case 8: return Color.black;
		case 9: return setColor(0x6CEEFF);
		case 11: return Color.yellow;
		case 12: return setColor(5592405);
		case 14: return setColor(0x5EC2FF);
		case 15: return setColor(8701737);
		case 16: return setColor(15655191);
		case 17: hasShadow = true; shadowColor = Color.black; return Color.yellow;
		case 18: hasShadow = true; shadowColor = Color.black; return Color.red;
		case 19: hasShadow = true; shadowColor = Color.black; return Color.green;
		case 20: hasShadow = true; shadowColor = Color.black; return Color.white;
		case 21: hasShadow = true; shadowColor = Color.black; return setColor(16096312);
		case 22: hasShadow = true; shadowColor = setColor(5592405); return Color.yellow;
		case 30: hasShadow = true; shadowColor = Color.black; return Color.yellow;
		case 23: case 28: hasShadow = true; shadowColor = setColor(5592405); return Color.red;
		case 24: case 31: hasShadow = true; shadowColor = setColor(5592405); return Color.green;
		case 25: case 29: hasShadow = true; shadowColor = setColor(5592405); return Color.white;
		case 26: case 32: hasShadow = true; shadowColor = setColor(5592405); return setColor(16096312);
		case 33: hasShadow = true; shadowColor = setColor(5592405); return setColor(0x5EC2FF);
		case 34: return setColor(4783872);
		case 35: hasShadow = true; shadowColor = setColor(10187351); return setColor(9257984);
		case 36: return setColor(5701632);
		case 37: return setColor(9257984);
		case 38: return setColor(0xCBD5E1);
		default: return Color.white;
		}
	}

	private void _drawStringVCenter(mGraphics g, string st, int x, int boxY, int boxH, int align, Color textColor)
	{
		if (string.IsNullOrEmpty(st)) return;
		if (_vcenterStyle == null)
		{
			_vcenterStyle = new GUIStyle(GUI.skin.label);
			_vcenterStyle.font = myFont;
			_vcenterStyle.padding = new RectOffset(0, 0, 0, 0);
			_vcenterStyle.margin = new RectOffset(0, 0, 0, 0);
			_vcenterStyle.wordWrap = false;
			_vcenterStyle.clipping = TextClipping.Overflow;
			_vcenterStyleDefaultSize = _vcenterStyle.fontSize;
		}
		_vcenterStyle.font = myFont;
		int reqSize = (customSize > 0f) ? getDynamicSize() : _vcenterStyleDefaultSize;
		int boxW = 400;
		int bx = x;
		switch (align)
		{
		case 0:
			bx = x;
			_vcenterStyle.alignment = TextAnchor.MiddleLeft;
			break;
		case 1:
			bx = x - boxW;
			_vcenterStyle.alignment = TextAnchor.MiddleRight;
			break;
		default:
			bx = x - boxW / 2;
			_vcenterStyle.alignment = TextAnchor.MiddleCenter;
			break;
		}
		int z = (mGraphics.zoomLevel > 0) ? mGraphics.zoomLevel : 1;
		if (g.tryDrawBatchedText(myFont, st, reqSize, textColor, bx, boxY, boxW * z, align, true, boxH * z, 0f, 0f, 0f))
		{
			return;
		}
		_vcenterStyle.fontSize = reqSize;
		_vcenterStyle.normal.textColor = textColor;
		g.drawStringBox(st, bx, boxY, boxW, boxH, _vcenterStyle);
	}

	public void drawStringVCenter(mGraphics g, string st, int x, int boxY, int boxH, int align)
	{
		if (string.IsNullOrEmpty(st)) return;
		bool hasShadow;
		Color shadowCol;
		Color mainCol = resolveVCenterColors(id, out hasShadow, out shadowCol);
		if (hasShadow)
		{
			_drawStringVCenter(g, st, x, boxY + 1, boxH, align, shadowCol);
		}
		_drawStringVCenter(g, st, x, boxY, boxH, align, mainCol);
	}

	public void drawStringVCenter(mGraphics g, string st, int x, int boxY, int boxH, int align, mFont fontShadow)
	{
		if (string.IsNullOrEmpty(st)) return;
		if (fontShadow != null)
		{
			bool dummy;
			Color dummyCol;
			Color shCol = fontShadow.resolveVCenterColors(fontShadow.id, out dummy, out dummyCol);
			_drawStringVCenter(g, st, x, boxY + 1, boxH, align, shCol);
		}
		bool hasShadow;
		Color innerShadow;
		Color mainCol = resolveVCenterColors(id, out hasShadow, out innerShadow);
		_drawStringVCenter(g, st, x, boxY, boxH, align, mainCol);
	}

	public void drawStringVCenter2(mGraphics g, string st, int x, int boxY, int boxH, int align, float size)
	{
		this.customSize = size;
		drawStringVCenter(g, st, x, boxY, boxH, align);
		this.customSize = 0f;
	}

	public void drawStringVCenter2(mGraphics g, string st, int x, int boxY, int boxH, int align, mFont fontShadow, float size)
	{
		this.customSize = size;
		drawStringVCenter(g, st, x, boxY, boxH, align, fontShadow);
		this.customSize = 0f;
	}

	public void drawString2(mGraphics g, string st, int x, int y, int align, float size)
	{
		this.customSize = size;
		setTypePaint(g, st, x, y, align, 0);
		this.customSize = 0f;
	}

	public void drawString2(mGraphics g, string st, int x, int y, int align, mFont font, float size)
	{
		this.customSize = size;
		setTypePaint(g, st, x, y + 1, align, font.id);
		setTypePaint(g, st, x, y, align, 0);
		this.customSize = 0f;
	}

	public MyVector splitFontVector(string src, int lineWidth)
	{
		MyVector myVector = new MyVector();
		if (string.IsNullOrEmpty(src))
		{
			return myVector;
		}
		if (lineWidth <= 0)
		{
			myVector.addElement(src);
			return myVector;
		}
		// Fast path: 90%+ of option/UI lines contain no newline and fit on a single line!
		if (src.IndexOf('\n') < 0 && getWidth(src) <= lineWidth)
		{
			myVector.addElement(src);
			return myVector;
		}

		int len = src.Length;
		int lineStart = 0;
		while (lineStart < len)
		{
			int nl = src.IndexOf('\n', lineStart);
			int segEnd = (nl >= 0) ? nl : len;

			if (segEnd == lineStart)
			{
				myVector.addElement(string.Empty);
				lineStart = segEnd + 1;
				continue;
			}

			string seg = (lineStart == 0 && segEnd == len) ? src : src.Substring(lineStart, segEnd - lineStart);
			if (getWidth(seg) <= lineWidth)
			{
				myVector.addElement(seg);
				lineStart = segEnd + 1;
				continue;
			}

			// Binary-search max characters fitting on this line -> O(log N) CalcSize calls instead of O(N)
			int pos = 0;
			int segLen = seg.Length;
			while (pos < segLen)
			{
				string rem = (pos == 0) ? seg : seg.Substring(pos);
				if (getWidth(rem) <= lineWidth)
				{
					if (!string.IsNullOrEmpty(rem.Trim()))
					{
						myVector.addElement(rem);
					}
					break;
				}
				int lo = 1;
				int hi = segLen - pos;
				int fit = 1;
				while (lo <= hi)
				{
					int mid = (lo + hi) >> 1;
					if (getWidth(seg.Substring(pos, mid)) <= lineWidth)
					{
						fit = mid;
						lo = mid + 1;
					}
					else
					{
						hi = mid - 1;
					}
				}
				int breakLen = fit;
				if (pos + fit < segLen && seg[pos + fit] != ' ')
				{
					int lastSpace = seg.LastIndexOf(' ', pos + fit - 1, fit);
					if (lastSpace > pos)
					{
						breakLen = lastSpace - pos;
					}
				}
				myVector.addElement(seg.Substring(pos, breakLen));
				pos += breakLen;
				while (pos < segLen && seg[pos] == ' ')
				{
					pos++;
				}
			}

			lineStart = segEnd + 1;
		}
		return myVector;
	}

	public string splitFirst(string str)
	{
		string text = string.Empty;
		bool flag = false;
		for (int i = 0; i < str.Length; i++)
		{
			if (!flag)
			{
				string text2 = str.Substring(i);
				text = ((!compare(text2, " ")) ? (text + text2) : (text + str[i] + "-"));
				flag = true;
			}
			else if (str[i] == ' ')
			{
				flag = false;
			}
		}
		return text;
	}

	public string[] splitStrInLine(string src, int lineWidth)
	{
		ArrayList arrayList = splitStrInLineA(src, lineWidth);
		string[] array = new string[arrayList.Count];
		for (int i = 0; i < arrayList.Count; i++)
		{
			array[i] = (string)arrayList[i];
		}
		return array;
	}

	public ArrayList splitStrInLineA(string src, int lineWidth)
	{
		ArrayList arrayList = new ArrayList();
		int i = 0;
		int num = 0;
		int length = src.Length;
		if (length < 5)
		{
			arrayList.Add(src);
			return arrayList;
		}
		string text = string.Empty;
		try
		{
			while (true)
			{
				if (getWidthNotExactOf(text) < lineWidth)
				{
					text += src[num];
					num++;
					if (src[num] != '\n')
					{
						if (num < length - 1)
						{
							continue;
						}
						num = length - 1;
					}
				}
				if (num != length - 1 && src[num + 1] != ' ')
				{
					int num2 = num;
					while (src[num + 1] != '\n' && (src[num + 1] != ' ' || src[num] == ' ') && num != i)
					{
						num--;
					}
					if (num == i)
					{
						num = num2;
					}
				}
				string text2 = src.Substring(i, num + 1 - i);
				if (text2[0] == '\n')
				{
					text2 = text2.Substring(1, text2.Length - 1);
				}
				if (text2[text2.Length - 1] == '\n')
				{
					text2 = text2.Substring(0, text2.Length - 1);
				}
				arrayList.Add(text2);
				if (num == length - 1)
				{
					break;
				}
				for (i = num + 1; i != length - 1 && src[i] == ' '; i++)
				{
				}
				if (i == length - 1)
				{
					break;
				}
				num = i;
				text = string.Empty;
			}
		}
		catch (Exception ex)
		{
			Out.LogWarning("EXCEPTION WHEN REAL SPLIT " + src + "\nend=" + num + "\n" + ex.Message + "\n" + ex.StackTrace);
			arrayList.Add(src);
		}
		return arrayList;
	}

	public string[] splitFontArray(string src, int lineWidth)
	{
		if (string.IsNullOrEmpty(src))
		{
			return EmptyStringArray;
		}
		bool canCache = customSize <= 0f
			&& (string.IsNullOrEmpty(global::Main.mainThreadName) || System.Threading.Thread.CurrentThread.Name == global::Main.mainThreadName);
		SplitCacheKey key = default(SplitCacheKey);
		if (canCache)
		{
			key = new SplitCacheKey(src, lineWidth, mGraphics.zoomLevel);
			if (_splitCache.TryGetValue(key, out string[] cached))
			{
				return cached;
			}
		}
		MyVector myVector = splitFontVector(src, lineWidth);
		string[] array = new string[myVector.size()];
		for (int i = 0; i < myVector.size(); i++)
		{
			array[i] = (string)myVector.elementAt(i);
		}
		if (canCache)
		{
			if (_splitCache.Count >= MAX_SPLIT_CACHE)
			{
				_splitCache.Clear();
			}
			_splitCache[key] = array;
		}
		return array;
	}

	public bool compare(string strSource, string str)
	{
		for (int i = 0; i < strSource.Length; i++)
		{
			if ((string.Empty + strSource[i]).Equals(str))
			{
				return true;
			}
		}
		return false;
	}

	public int getWidth(string s)
	{
		return getWidthExactOf(s);
	}

	public int getWidthExactOf(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return 0;
		}
		if (!string.IsNullOrEmpty(global::Main.mainThreadName) && System.Threading.Thread.CurrentThread.Name != global::Main.mainThreadName)
		{
			return (wO > 0) ? (s.Length * wO) : (s.Length * 6);
		}
		int z = (mGraphics.zoomLevel > 0) ? mGraphics.zoomLevel : 1;
		bool canCache = (customSize <= 0f);
		if (canCache)
		{
			if (_widthCacheZoom != z)
			{
				_widthCache.Clear();
				_widthCacheZoom = z;
			}
			if (_widthCache.TryGetValue(s, out int cachedW))
			{
				return cachedW;
			}
		}
		try
		{
			if (_measureStyle == null)
			{
				_measureStyle = new GUIStyle();
				_measureStyle.font = myFont;
				_measureStyleDefaultSize = _measureStyle.fontSize;
			}
			_measureStyle.font = myFont;
			_measureStyle.fontSize = (customSize > 0f) ? getDynamicSize() : _measureStyleDefaultSize;
			_measureContent.text = s;
			int result = (int)_measureStyle.CalcSize(_measureContent).x / z;
			if (canCache)
			{
				if (_widthCache.Count >= MAX_WIDTH_CACHE)
				{
					_widthCache.Clear();
				}
				_widthCache[s] = result;
			}
			return result;
		}
		catch (Exception ex)
		{
			Out.LogError("GET WIDTH OF " + s + " FAIL.\n" + ex.Message + "\n" + ex.StackTrace);
			return getWidthNotExactOf(s);
		}
	}

	public int getWidthNotExactOf(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return 0;
		}
		return s.Length * wO / mGraphics.zoomLevel;
	}

	public int getHeight()
	{
		if (height > 0)
		{
			return height / mGraphics.zoomLevel;
		}
		if (!string.IsNullOrEmpty(global::Main.mainThreadName) && System.Threading.Thread.CurrentThread.Name != global::Main.mainThreadName)
		{
			return 12;
		}
		if (_measureStyle == null)
		{
			_measureStyle = new GUIStyle();
			_measureStyle.font = myFont;
			_measureStyleDefaultSize = _measureStyle.fontSize;
		}
		_measureStyle.font = myFont;
		_measureStyle.fontSize = (customSize > 0f) ? getDynamicSize() : _measureStyleDefaultSize;
		try
		{
			_measureContent.text = "Adg";
			height = (int)_measureStyle.CalcSize(_measureContent).y + 2;
		}
		catch (Exception ex)
		{
			Out.LogError("FAIL GET HEIGHT " + ex.StackTrace);
			height = 20;
		}
		return height / mGraphics.zoomLevel;
	}

	public void _drawString(mGraphics g, string st, int x0, int y0, int align)
	{
		if (string.IsNullOrEmpty(st))
		{
			return;
		}
		if (_drawStyle == null)
		{
			_drawStyle = new GUIStyle(GUI.skin.label);
			_drawStyle.font = myFont;
			_drawStyleDefaultSize = _drawStyle.fontSize;
		}
		_drawStyle.font = myFont;
		int reqSize = (customSize > 0f) ? getDynamicSize() : _drawStyleDefaultSize;
		float num = 0f;
		float num2 = 0f;
		switch (align)
		{
		case 0:
			num = x0;
			num2 = y0;
			_drawStyle.alignment = TextAnchor.UpperLeft;
			break;
		case 1:
			num = x0 - GameCanvas.w;
			num2 = y0;
			_drawStyle.alignment = TextAnchor.UpperRight;
			break;
		case 2:
		case 3:
			num = x0 - GameCanvas.w / 2;
			num2 = y0;
			_drawStyle.alignment = TextAnchor.UpperCenter;
			break;
		}
		if (g.tryDrawBatchedText(myFont, st, reqSize, color1, num, num2, ScaleGUI.WIDTH, align, false, 0f,
			_drawStyle.padding.left, _drawStyle.padding.right, _drawStyle.padding.top))
		{
			return;
		}
		_drawStyle.fontSize = reqSize;
		_drawStyle.normal.textColor = color1;
		if (!g.isClipActive())
		{
			g.drawString(st, (int)num, (int)num2, _drawStyle);
			return;
		}
		int z = (mGraphics.zoomLevel > 0) ? mGraphics.zoomLevel : 1;
		int textW;
		if (customSize <= 0f && _widthCacheZoom == z && _widthCache.TryGetValue(st, out int cachedW))
		{
			textW = cachedW;
		}
		else
		{
			int estCharW = (customSize > 0f) ? (int)(customSize * 2f + 4f) : ((wO > 0) ? (wO * 2) : 12);
			textW = st.Length * estCharW + 6;
		}
		int boxLeft = x0 - 2;
		if (align == 1)
		{
			boxLeft = x0 - textW - 4;
		}
		else if (align == 2 || align == 3)
		{
			boxLeft = x0 - textW / 2 - 4;
		}
		int lineH = (customSize > 0f)
			? System.Math.Max(24, (int)(customSize * 2f) + 8)
			: ((height > 0) ? System.Math.Max(16, height / z + 4) : 18);
		g.drawStringSmart(st, (int)num, (int)num2, boxLeft, textW + 8, lineH, _drawStyle);
	}

	public static string[] splitStringSv(string _text, string _searchStr)
	{
		int num = 0;
		int startIndex = 0;
		int length = _searchStr.Length;
		int num2 = _text.IndexOf(_searchStr, startIndex);
		while (num2 != -1)
		{
			startIndex = num2 + length;
			num2 = _text.IndexOf(_searchStr, startIndex);
			num++;
		}
		string[] array = new string[num + 1];
		int num3 = _text.IndexOf(_searchStr);
		int num4 = 0;
		int num5 = 0;
		while (num3 != -1)
		{
			array[num5] = _text.Substring(num4, num3 - num4);
			num4 = num3 + length;
			num3 = _text.IndexOf(_searchStr, num4);
			num5++;
		}
		array[num5] = _text.Substring(num4, _text.Length - num4);
		return array;
	}

	public void reloadImage()
	{
	}

	public void freeImage()
	{
	}

	private int getDynamicSize()
	{
		float num = 1f;
		switch (mGraphics.zoomLevel)
		{
		case 1:
			num = 1f;
			break;
		case 2:
			num = 2.622f; // ~ 15 / 5.72
			break;
		case 3:
			num = 4.8f; // ~ 27.46 / 5.72
			break;
		case 4:
			num = 5.6f; // ~ 32.03 / 5.72
			break;
		}
		return (int)(customSize * num);
	}
}
