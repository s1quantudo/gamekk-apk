using System;

public class BuNhin
{
	public short x;

	public short y;

	public string name;

	public bool isInjure;

	public BuNhin(string name, short x, short y)
	{
		this.x = x;
		this.y = y;
		this.name = name;
	}

	public void doInjure()
	{
		isInjure = true;
	}

	public bool isPaint()
	{
		if (x < GameScr.cmx)
		{
			return false;
		}
		if (x > GameScr.cmx + GameScr.gW)
		{
			return false;
		}
		if (y < GameScr.cmy)
		{
			return false;
		}
		if (y > GameScr.cmy + GameScr.gH + 30)
		{
			return false;
		}
		return true;
	}

	public void paint(mGraphics g)
	{
		if (isPaint())
		{
			mFont.tahoma_7_yellow.drawString(g, name, x, y - 32, 2, mFont.tahoma_7_grey);
			SmallImage.drawSmallImage(g, 1180, x, y, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
			if (isInjure)
			{
				SmallImage.drawSmallImage(g, 288, x, y, 0, mGraphics.BOTTOM | mGraphics.HCENTER);
				isInjure = false;
			}
		}
	}
}

/// <summary>
/// Giao diện `BẢNG LOG` 30 đòn thử Dame tại NPC Bù Nhìn Làng Tone (Khung Bảng Chuẩn Size L: 355 x 215 px).
/// Hiển thị cân đối 3 cột x 10 dòng (`Đòn 01..30`), dòng nổi bật `Dame trung bình: xxx.xxx`
/// và hai nút menu chuẩn ở ngoài bảng: `Gửi` (trái) và `Đóng` (phải).
/// </summary>
public class DameLogScr : IActionListener
{

    public sealed class __TabState
    {
        public DameLogScr _listener;
        public bool _hasData;
        public long _avgDame;
        public long _bestTopDame;
        public long[] _hits;
        public string[] _hitFormatted;
        public int _maxHitIdx;
        public string _avgFormatted;
        public string _bestFormatted;
        public string _statusNote;
        public bool _statusOk;
        public bool _submitting;
        public Command _cmdSubmit;
    }

    private static void _InitTabState(__TabState s)
    {
        s._listener = new DameLogScr();
        s._hits = new long[TARGET_HITS];
        s._hitFormatted = new string[TARGET_HITS];
        s._maxHitIdx = -1;
        s._avgFormatted = "0";
        s._bestFormatted = "0";
        s._statusNote = string.Empty;
        s._statusOk = true;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_DameLogScr;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_DameLogScr = s;
                _InitTabState(s);
            }
            return s;
        }
    }
	private const int TARGET_HITS = 30;
	private const int ACT_CMD_SUBMIT = 98301;
    private static DameLogScr _listener => _S._listener;
    private static ref bool _hasData => ref _S._hasData;
    private static ref long _avgDame => ref _S._avgDame;
    private static ref long _bestTopDame => ref _S._bestTopDame;
    private static long[] _hits => _S._hits;
    private static string[] _hitFormatted => _S._hitFormatted;
    private static ref int _maxHitIdx => ref _S._maxHitIdx;
    private static ref string _avgFormatted => ref _S._avgFormatted;
    private static ref string _bestFormatted => ref _S._bestFormatted;
    private static ref string _statusNote => ref _S._statusNote;
    private static ref bool _statusOk => ref _S._statusOk;
    private static ref bool _submitting => ref _S._submitting;
    private static ref Command _cmdSubmit => ref _S._cmdSubmit;

	public static void clear()
	{
		_submitting = false;
		GameScr gs = GameScr.gI();
		if (gs != null && gs.left == _cmdSubmit)
		{
			gs.left = null;
		}
	}

	public static void syncCommandBar()
	{
		GameScr gs = GameScr.gI();
		if (gs == null || !GameScr.isPaintDameLog)
		{
			return;
		}
		if (_cmdSubmit == null)
		{
			_cmdSubmit = new Command("Gửi", _listener, ACT_CMD_SUBMIT, null);
		}
		gs.left = _cmdSubmit;
		gs.center = null;
		gs.right = gs.cmdCloseAll;
	}

	public static void onMessage(Message msg)
	{
		try
		{
			sbyte sub = msg.reader().readByte();
			if (sub == 0) // SUB_OPEN_LOG
			{
				_hasData = msg.reader().readBoolean();
				_avgDame = msg.reader().readLong();
				_bestTopDame = msg.reader().readLong();
				int count = msg.reader().readUnsignedByte();
				_maxHitIdx = -1;
				long maxVal = -1L;
				for (int i = 0; i < TARGET_HITS; i++)
				{
					long h = (_hasData && i < count && msg.reader().available() >= 8) ? msg.reader().readLong() : 0L;
					_hits[i] = h;
					_hitFormatted[i] = FormatLong(h);
					if (_hasData && h > maxVal)
					{
						maxVal = h;
						_maxHitIdx = i;
					}
				}
				_avgFormatted = FormatLong(_avgDame);
				_bestFormatted = FormatLong(_bestTopDame);
				_submitting = false;
				_statusOk = true;
				if (!_hasData)
				{
					_statusNote = "Chưa có phiên 30 đòn nào hoàn tất. Hãy bấm «Đấm TAO Đi» tại NPC Bù Nhìn!";
				}
				else if (_avgDame > _bestTopDame)
				{
					_statusNote = "Vượt kỷ lục cũ! Bấm nút «Gửi» bên dưới để ghi danh TOP Dame!";
				}
				else
				{
					_statusNote = "Bấm nút «Gửi» bên dưới để chốt kết quả lên BXH TOP Dame.";
				}

				if (GameScr.gI() != null)
				{
					GameScr.gI().doDameLog();
				}
			}
			else if (sub == 1) // SUB_SUBMIT_RESULT
			{
				bool ok = msg.reader().readBoolean();
				long newBest = msg.reader().readLong();
				string serverMsg = msg.reader().readUTF();
				_submitting = false;
				_statusOk = ok;
				_bestTopDame = newBest;
				_bestFormatted = FormatLong(_bestTopDame);
				if (!string.IsNullOrEmpty(serverMsg))
				{
					_statusNote = serverMsg;
					InfoMe.addInfo(serverMsg, 40, ok ? mFont.tahoma_7_yellow : mFont.tahoma_7_red);
				}
			}
		}
		catch (Exception ex)
		{
			Out.println("DameLogScr.onMessage: " + ex.Message);
		}
	}

	public static void updateKey()
	{
		if (!GameScr.isPaintDameLog)
		{
			return;
		}
		if (GameCanvas.currentDialog != null || GameCanvas.menu.showMenu)
		{
			GameCanvas.clearKeyHold();
			GameCanvas.clearKeyPressed();
			return;
		}
		syncCommandBar();
		if (GameCanvas.keyPressedz[5])
		{
			GameCanvas.clearKeyPressed();
			SubmitRecord();
		}
	}

	public static void paint(mGraphics g)
	{
		if (!GameScr.isPaintDameLog)
		{
			return;
		}

		int px = GameScr.popupX;
		int py = GameScr.popupY;
		int pw = GameScr.popupW;
		int ph = GameScr.popupH;

		GameScr.resetTranslate(g);
		GameCanvas.paintz.paintFrame(px, py, pw, ph, g);
		GameScr.paintTitle2(g, "BẢNG LOG 30 ĐÒN", px + pw / 2, py);

		bool portrait = GameCanvas.isPortraitUI();
		int padX = 7;
		int gridX = px + padX;
		int gridY = py + 13;
		int gridW = pw - padX * 2;
		int summaryH = portrait ? 52 : 38;
		int gridH = ph - 13 - summaryH - 8;

		// Nền vùng lưới (2 cột x 15 dòng ở màn dọc; 3 cột x 10 dòng ở màn ngang)
		g.fillRoundRectAlpha(gridX, gridY, gridW, gridH, 6, Paint.OBSIDIAN_SUB_BG, 0.94f);
		g.setColor(0x4D5B74);
		g.drawRoundRect(gridX, gridY, gridW, gridH, 6, 6);

		if (!_hasData)
		{
			string[] e1 = mFont.tahoma_7b_yellow.splitFontArray("CHƯA CÓ DỮ LIỆU THỬ DAME 30 ĐÒN", gridW - 12);
			string[] e2 = mFont.tahoma_7_white.splitFontArray("Hãy giao tiếp với NPC Bù Nhìn tại Làng Tone, chọn «Đấm TAO Đi» và đánh đủ 30 đòn trong 60 giây!", gridW - 12);
			int totalLines = e1.Length + e2.Length;
			int sy0 = gridY + (gridH - totalLines * 13 - 4) / 2;
			for (int i = 0; i < e1.Length; i++)
			{
				mFont.tahoma_7b_yellow.drawString(g, e1[i], px + pw / 2, sy0 + i * 13, mFont.CENTER);
			}
			int sy1 = sy0 + e1.Length * 13 + 4;
			for (int i = 0; i < e2.Length; i++)
			{
				mFont.tahoma_7_white.drawString(g, e2[i], px + pw / 2, sy1 + i * 13, mFont.CENTER);
			}
		}
		else
		{
			int cols = portrait ? 2 : 3;
			int rowsPerCol = 30 / cols;
			int colGap = 4;
			int colW = (gridW - 8 - colGap * (cols - 1)) / cols;
			int rowH = (gridH - 6) / rowsPerCol;

			for (int col = 0; col < cols; col++)
			{
				int cx = gridX + 4 + col * (colW + colGap);
				if (col > 0)
				{
					g.setColor(0x283548);
					g.fillRect(cx - colGap / 2 - 1, gridY + 4, 1, gridH - 8);
				}
				for (int r = 0; r < rowsPerCol; r++)
				{
					int hitIdx = col * rowsPerCol + r;
					int ry = gridY + 3 + r * rowH;
					bool isBestHit = (hitIdx == _maxHitIdx && _hits[hitIdx] > 0L);

					if (r % 2 == 1)
					{
						g.fillRoundRectAlpha(cx + 1, ry, colW - 2, rowH, 3, 0x162131, 0.75f);
					}
					if (isBestHit)
					{
						g.fillRoundRectAlpha(cx + 1, ry, colW - 2, rowH, 3, 0x4A3214, 0.90f);
					}

					string label = "Đòn " + (hitIdx + 1 < 10 ? ("0" + (hitIdx + 1)) : (hitIdx + 1).ToString()) + ":";
					mFont.tahoma_7_grey.drawStringVCenter(g, label, cx + 3, ry, rowH, mFont.LEFT);

					string val = _hitFormatted[hitIdx] ?? "0";
					mFont valFont = isBestHit ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white;
					valFont.drawStringVCenter(g, val, cx + colW - 3, ry, rowH, mFont.RIGHT);
				}
			}
		}

		// Thẻ nổi bật tổng kết Dame trung bình & Kỷ lục ở đáy bảng
		int sumY = gridY + gridH + 4;
		g.fillRoundRectAlpha(gridX, sumY, gridW, summaryH, 6, 0x261B0D, 0.96f);
		g.setColor(0xE8BC58);
		g.drawRoundRect(gridX, sumY, gridW, summaryH, 6, 6);

		string avgLine = "Dame trung bình: " + _avgFormatted;
		string recLine = "Kỷ lục TOP: " + _bestFormatted;
		if (portrait)
		{
			mFont.tahoma_7b_yellow.drawString(g, TrimToWidth(mFont.tahoma_7b_yellow, avgLine, gridW - 14), gridX + 7, sumY + 4, mFont.LEFT);
			mFont.tahoma_7_green.drawString(g, TrimToWidth(mFont.tahoma_7_green, recLine, gridW - 14), gridX + 7, sumY + 19, mFont.LEFT);
			if (!string.IsNullOrEmpty(_statusNote))
			{
				mFont noteFont = _statusOk ? mFont.tahoma_7_white : mFont.tahoma_7_yellow;
				noteFont.drawString(g, TrimToWidth(noteFont, _statusNote, gridW - 14), px + pw / 2, sumY + 35, mFont.CENTER);
			}
		}
		else
		{
			mFont.tahoma_7b_yellow.drawString(g, avgLine, gridX + 8, sumY + 5, mFont.LEFT);
			mFont.tahoma_7_green.drawString(g, recLine, gridX + gridW - 8, sumY + 5, mFont.RIGHT);
			if (!string.IsNullOrEmpty(_statusNote))
			{
				mFont noteFont = _statusOk ? mFont.tahoma_7_white : mFont.tahoma_7_yellow;
				noteFont.drawString(g, TrimToWidth(noteFont, _statusNote, gridW - 16), px + pw / 2, sumY + 21, mFont.CENTER);
			}
		}

		GameScr.resetTranslate(g);
	}

	private static void SubmitRecord()
	{
		if (!_hasData || _avgDame <= 0L)
		{
			InfoMe.addInfo("Chưa có dữ liệu 30 đòn để gửi! Hãy bấm «Đấm TAO Đi» tại NPC Bù Nhìn.", 35, mFont.tahoma_7_red);
			return;
		}
		if (_submitting)
		{
			return;
		}
		_submitting = true;
		_statusOk = true;
		_statusNote = "Đang gửi kết quả lên BXH TOP Dame...";
		Sound.play(Sound.MBClick, 0.5f);
		Service.gI().sendDameLogSubmit();
	}

	public void perform(int idAction, object p)
	{
		if (idAction == ACT_CMD_SUBMIT)
		{
			SubmitRecord();
		}
	}

	private static string FormatLong(long value)
	{
		if (value <= 0L)
		{
			return "0";
		}
		return NinjaUtil.numberToString(value.ToString());
	}

	private static string TrimToWidth(mFont font, string text, int maxW)
	{
		if (string.IsNullOrEmpty(text) || font.getWidth(text) <= maxW)
		{
			return text ?? string.Empty;
		}
		int len = text.Length;
		while (len > 1 && font.getWidth(text.Substring(0, len) + "..") > maxW)
		{
			len--;
		}
		return text.Substring(0, len) + "..";
	}
}
