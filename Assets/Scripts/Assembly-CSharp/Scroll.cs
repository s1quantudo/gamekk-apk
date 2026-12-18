using UnityEngine;

public class Scroll
{

    public sealed class __TabState
    {
        public Scroll me;
        public Scroll s_pendingScrollbar;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_Scroll;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_Scroll = s;
            }
            return s;
        }
    }
	public int cmtoX;

	public int cmtoY;

	public int cmx;

	public int cmy;

	public int cmvx;

	public int cmvy;

	public int cmdx;

	public int cmdy;

	public int xPos;

	public int yPos;

	public int width;

	public int height;

	public int cmxLim;

	public int cmyLim;
    public static ref Scroll me => ref _S.me;

	private int pointerDownTime;

	private int pointerDownFirstX;

	private int _lastPointerCoord;

	public bool pointerIsDowning;

	public bool isDownWhenRunning;

	public int selectedItem;

	public int ITEM_SIZE;

	public int nITEM;

	public int ITEM_PER_LINE;

	public bool styleUPDOWN = true;

	public bool suppressScrollbar;

	// ─── Native Mobile Sub-pixel Physics & Scrollbar State ──────────────────
	private const float MAX_FLING_SPEED = 40f;
	private const float INERTIA_DECAY = 0.92f;
	private const float STOP_VEL_EPS = 0.25f;
	private const float RUNNING_TAP_GUARD_VEL = 2.5f;
	private const float RUBBER_RESISTANCE = 0.35f;
	private const float MAX_OVERSCROLL = 40f;
	private const float SPRING_RETURN_FACTOR = 0.22f;
	private const float SNAP_POS_EPS = 0.5f;
	private const int TAP_SLOP_PX = 12;

	private float _fPosX;
	private float _fPosY;
	private float _fVelX;
	private float _fVelY;
	private float _emaVel;
	private float _preTouchVel;
	private readonly float[] _velWindow = new float[5];
	private int _velSamples;
	private int _stillFrames;

	private bool _hasTargetX;
	private bool _hasTargetY;
	private float _fTargetX;
	private float _fTargetY;
	private int _lastSyncedCmx;
	private int _lastSyncedCmy;
	private int _lastSyncedCmtoX;
	private int _lastSyncedCmtoY;

	private float _scrollbarAlpha = 0.18f;
	private int _activeHoldTicks;

	private int _lastClipX;
	private int _lastClipY;
	private int _lastClipW;
	private int _lastClipH;
    private static ref Scroll s_pendingScrollbar => ref _S.s_pendingScrollbar;

	public void clear()
	{
		cmtoX = 0;
		cmtoY = 0;
		cmx = 0;
		cmy = 0;
		cmvx = 0;
		cmvy = 0;
		cmdx = 0;
		cmdy = 0;
		cmxLim = 0;
		cmyLim = 0;
		width = 0;
		height = 0;
		pointerIsDowning = false;
		isDownWhenRunning = false;
		pointerDownTime = 0;
		selectedItem = -1;
		_fPosX = 0f;
		_fPosY = 0f;
		_fVelX = 0f;
		_fVelY = 0f;
		_emaVel = 0f;
		_preTouchVel = 0f;
		ResetVelocityWindow();
		_hasTargetX = false;
		_hasTargetY = false;
		_fTargetX = 0f;
		_fTargetY = 0f;
		_lastSyncedCmx = 0;
		_lastSyncedCmy = 0;
		_lastSyncedCmtoX = 0;
		_lastSyncedCmtoY = 0;
		_scrollbarAlpha = 0.18f;
		_activeHoldTicks = 0;
		if (s_pendingScrollbar == this)
		{
			s_pendingScrollbar = null;
		}
	}

	private void ResetVelocityWindow()
	{
		for (int i = 0; i < _velWindow.Length; i++)
		{
			_velWindow[i] = 0f;
		}
		_velSamples = 0;
		_stillFrames = 0;
	}

	private void PushVelocitySample(float scrollDelta)
	{
		for (int i = _velWindow.Length - 1; i > 0; i--)
		{
			_velWindow[i] = _velWindow[i - 1];
		}
		_velWindow[0] = scrollDelta;
		if (Mathf.Abs(scrollDelta) > 0.01f)
		{
			_emaVel = (_velSamples == 0) ? scrollDelta : (_emaVel * 0.42f + scrollDelta * 0.58f);
			_velSamples++;
			_stillFrames = 0;
		}
		else
		{
			_stillFrames++;
			_emaVel *= 0.65f;
		}
	}

	private float ComputeReleaseVelocity()
	{
		if (_stillFrames > 4 || _velSamples == 0)
		{
			return 0f;
		}
		float weighted = _velWindow[0] * 0.35f
			+ _velWindow[1] * 0.28f
			+ _velWindow[2] * 0.20f
			+ _velWindow[3] * 0.11f
			+ _velWindow[4] * 0.06f;
		float v = (Mathf.Abs(_emaVel) > Mathf.Abs(weighted))
			? (_emaVel * 0.65f + weighted * 0.35f)
			: weighted;
		v *= 1.15f;
		// Fling Chaining: cộng hưởng đà mượt khi người chơi vuốt bồi cùng chiều
		if (isDownWhenRunning && v * _preTouchVel > 0f && Mathf.Abs(v) > 2.5f && pointerDownTime < 22)
		{
			v += _preTouchVel * 0.35f;
		}
		v = Mathf.Clamp(v, -MAX_FLING_SPEED, MAX_FLING_SPEED);
		return (Mathf.Abs(v) >= STOP_VEL_EPS) ? v : 0f;
	}

	private static float ApplyRubberDrag(float pos, float scrollDelta, int lim)
	{
		if (Mathf.Abs(scrollDelta) < 0.001f)
		{
			return pos;
		}
		float maxOver = (lim > 0) ? MAX_OVERSCROLL : 16f;
		float next;
		if (pos < 0f)
		{
			if (scrollDelta < 0f)
			{
				float t = Mathf.Clamp01(-pos / maxOver);
				next = pos + scrollDelta * (RUBBER_RESISTANCE * (1f - 0.65f * t));
			}
			else
			{
				next = pos + scrollDelta;
			}
		}
		else if (pos > lim)
		{
			if (scrollDelta > 0f)
			{
				float t = Mathf.Clamp01((pos - lim) / maxOver);
				next = pos + scrollDelta * (RUBBER_RESISTANCE * (1f - 0.65f * t));
			}
			else
			{
				next = pos + scrollDelta;
			}
		}
		else
		{
			float raw = pos + scrollDelta;
			if (raw < 0f)
			{
				next = raw * RUBBER_RESISTANCE;
			}
			else if (raw > lim)
			{
				next = lim + (raw - lim) * RUBBER_RESISTANCE;
			}
			else
			{
				next = raw;
			}
		}
		return Mathf.Clamp(next, -maxOver, lim + maxOver);
	}

	private void SyncFromExternalInts()
	{
		if (cmx != _lastSyncedCmx)
		{
			_fPosX = cmx;
			_fVelX = 0f;
			_hasTargetX = false;
			_lastSyncedCmx = cmx;
		}
		if (cmy != _lastSyncedCmy)
		{
			_fPosY = cmy;
			_fVelY = 0f;
			_hasTargetY = false;
			_lastSyncedCmy = cmy;
		}
		if (cmtoX != _lastSyncedCmtoX)
		{
			_fTargetX = Mathf.Clamp(cmtoX, 0, cmxLim);
			_fVelX = 0f;
			_hasTargetX = Mathf.Abs(_fTargetX - _fPosX) >= SNAP_POS_EPS;
			if (!_hasTargetX)
			{
				_fPosX = _fTargetX;
			}
			_lastSyncedCmtoX = cmtoX;
		}
		if (cmtoY != _lastSyncedCmtoY)
		{
			_fTargetY = Mathf.Clamp(cmtoY, 0, cmyLim);
			_fVelY = 0f;
			_hasTargetY = Mathf.Abs(_fTargetY - _fPosY) >= SNAP_POS_EPS;
			if (!_hasTargetY)
			{
				_fPosY = _fTargetY;
			}
			_lastSyncedCmtoY = cmtoY;
		}
	}

	private void SyncToPublicInts()
	{
		cmx = Mathf.RoundToInt(_fPosX);
		cmy = Mathf.RoundToInt(_fPosY);
		if (!_hasTargetX)
		{
			cmtoX = Mathf.Clamp(cmx, 0, cmxLim);
			_lastSyncedCmtoX = cmtoX;
		}
		if (!_hasTargetY)
		{
			cmtoY = Mathf.Clamp(cmy, 0, cmyLim);
			_lastSyncedCmtoY = cmtoY;
		}
		_lastSyncedCmx = cmx;
		_lastSyncedCmy = cmy;
	}

	public static void FlushPendingScrollbar(mGraphics g)
	{
		if (s_pendingScrollbar == null)
		{
			return;
		}
		Scroll pending = s_pendingScrollbar;
		s_pendingScrollbar = null;
		if (g != null && !pending.suppressScrollbar && pending.styleUPDOWN && pending.cmyLim > 0)
		{
			pending.paintScrollbar(g, pending._lastClipX, pending._lastClipY, pending._lastClipW, pending._lastClipH);
		}
	}

	public void paintScrollbar(mGraphics g, int clipX, int clipY, int clipW, int clipH)
	{
		if (!styleUPDOWN || cmyLim <= 0 || clipW < 6 || clipH < 12)
		{
			return;
		}
		float alpha = Mathf.Clamp(_scrollbarAlpha, 0.18f, 0.60f);
		int prevTx = g.getTranslateX();
		int prevTy = g.getTranslateY();
		if (prevTx != 0 || prevTy != 0)
		{
			g.translate(-prevTx, -prevTy);
		}
		g.setClip(clipX, clipY, clipW, clipH);

		int trackY = clipY + 2;
		int trackH = clipH - 4;
		float contentH = Mathf.Max(clipH + cmyLim, 1f);
		float overscroll = (_fPosY < 0f) ? (-_fPosY) : ((_fPosY > cmyLim) ? (_fPosY - cmyLim) : 0f);
		int thumbH = Mathf.RoundToInt(Mathf.Clamp(trackH * (float)clipH / (contentH + overscroll * 2.2f), 8f, Mathf.Max(8f, trackH - 2f)));
		float ratio = Mathf.Clamp01(_fPosY / (float)cmyLim);
		int thumbY = trackY + Mathf.RoundToInt((trackH - thumbH) * ratio);
		const int barW = 2;
		int barX = clipX + clipW - barW - 1;
		g.fillRoundRectAlpha(barX, thumbY, barW, thumbH, 3, Paint.OBSIDIAN_GOLD_BORDER, alpha);
	}

	public void setClip(mGraphics g, int x, int y, int w, int h)
	{
		FlushPendingScrollbar(g);
		int clipH = h - 1;
		g.setClip(x, y, w, clipH);
		g.translate(-g.getTranslateX(), -g.getTranslateY());
		g.translate(-cmx, -cmy);
		_lastClipX = x;
		_lastClipY = y;
		_lastClipW = w;
		_lastClipH = clipH;
		if (!suppressScrollbar && styleUPDOWN && cmyLim > 0)
		{
			s_pendingScrollbar = this;
		}
	}

	public void setClip(mGraphics g)
	{
		setClip(g, xPos, yPos, width, height);
	}

	public ScrollResult updateKey()
	{
		SyncFromExternalInts();
		if (styleUPDOWN)
		{
			return updateKeyScrollUpDown();
		}
		return updateKeyScrollLeftRight();
	}

	private int ComputeSelectedUpDown(int px, int py)
	{
		int itemSz = (ITEM_SIZE > 0) ? ITEM_SIZE : 1;
		int effY = Mathf.Clamp(cmy, 0, cmyLim);
		int effX = Mathf.Clamp(cmx, 0, cmxLim);
		if (ITEM_PER_LINE > 1)
		{
			int row = (effY + py - yPos) / itemSz;
			int col = (effX + px - xPos) / itemSz;
			if (row < 0 || col < 0 || col >= ITEM_PER_LINE)
			{
				return -1;
			}
			return row * ITEM_PER_LINE + col;
		}
		int r = (effY + py - yPos) / itemSz;
		return (r >= 0) ? r : -1;
	}

	private int ComputeSelectedLeftRight(int px)
	{
		int itemSz = (ITEM_SIZE > 0) ? ITEM_SIZE : 1;
		int effX = Mathf.Clamp(cmx, 0, cmxLim);
		int c = (effX + px - xPos) / itemSz;
		return (c >= 0) ? c : -1;
	}

	private ScrollResult updateKeyScrollUpDown()
	{
		int num = xPos;
		int num2 = yPos;
		int w = width;
		int h = height;
		if (GameCanvas.isPointerDown)
		{
			if (!pointerIsDowning && GameCanvas.isPointer(num, num2, w, h))
			{
				pointerDownFirstX = GameCanvas.py;
				_lastPointerCoord = GameCanvas.py;
				pointerIsDowning = true;
				pointerDownTime = 0;
				selectedItem = -1;
				// Chỉ chặn tap chọn nhầm khi đang trôi nhanh > 2.5px/frame
				isDownWhenRunning = Mathf.Abs(_fVelY) > RUNNING_TAP_GUARD_VEL;
				_preTouchVel = _fVelY;
				_fVelY = 0f;
				_emaVel = 0f;
				_hasTargetY = false;
				ResetVelocityWindow();
				_activeHoldTicks = 18;
			}
			else if (pointerIsDowning)
			{
				pointerDownTime++;
				int dy = GameCanvas.py - _lastPointerCoord;
				_lastPointerCoord = GameCanvas.py;
				float scrollDelta = -dy;
				PushVelocitySample(scrollDelta);

				if (pointerDownTime > 5 && Res.abs(GameCanvas.py - pointerDownFirstX) <= 3 && !isDownWhenRunning && selectedItem == -1)
				{
					selectedItem = ComputeSelectedUpDown(GameCanvas.px, GameCanvas.py);
				}
				if (Res.abs(GameCanvas.py - pointerDownFirstX) > TAP_SLOP_PX && selectedItem != -1)
				{
					selectedItem = -1;
				}
				if (dy != 0)
				{
					_fPosY = ApplyRubberDrag(_fPosY, scrollDelta, cmyLim);
					SyncToPublicInts();
				}
				_activeHoldTicks = 18;
			}
		}
		bool isFinish = false;
		if (GameCanvas.isPointerJustRelease && pointerIsDowning)
		{
			int totalDisp = Res.abs(GameCanvas.py - pointerDownFirstX);
			int lastStep = GameCanvas.py - _lastPointerCoord;
			if (lastStep != 0)
			{
				PushVelocitySample(-lastStep);
			}
			GameCanvas.isPointerJustRelease = false;

			if (totalDisp < TAP_SLOP_PX && Mathf.Abs(_emaVel) < 8f && !isDownWhenRunning)
			{
				_fVelY = 0f;
				selectedItem = ComputeSelectedUpDown(GameCanvas.px, GameCanvas.py);
				SyncToPublicInts();
				pointerDownTime = 0;
				isFinish = true;
			}
			else if (selectedItem != -1 && pointerDownTime > 5 && totalDisp < TAP_SLOP_PX && !isDownWhenRunning)
			{
				_fVelY = 0f;
				SyncToPublicInts();
				pointerDownTime = 0;
				isFinish = true;
			}
			else
			{
				selectedItem = -1;
				// Cho phép vuốt bồi liên tiếp (Fling Chaining) kể cả khi isDownWhenRunning == true
				if (_fPosY >= 0f && _fPosY <= cmyLim)
				{
					_fVelY = ComputeReleaseVelocity();
				}
				else
				{
					_fVelY = 0f;
				}
				SyncToPublicInts();
			}
			pointerIsDowning = false;
			pointerDownTime = 0;
			GameCanvas.isPointerJustRelease = false;
		}
		else if (GameCanvas.isPointerJustRelease && !pointerIsDowning && GameCanvas.isPointerClick
			&& GameCanvas.isPointer(num, num2, w, h) && Mathf.Abs(_fVelY) <= RUNNING_TAP_GUARD_VEL)
		{
			_fVelY = 0f;
			selectedItem = ComputeSelectedUpDown(GameCanvas.px, GameCanvas.py);
			SyncToPublicInts();
			pointerDownTime = 0;
			isFinish = true;
			GameCanvas.isPointerJustRelease = false;
		}
		ScrollResult scrollResult = new ScrollResult();
		scrollResult.selected = selectedItem;
		scrollResult.isFinish = isFinish;
		scrollResult.isDowning = pointerIsDowning;
		return scrollResult;
	}

	private ScrollResult updateKeyScrollLeftRight()
	{
		int num = xPos;
		int y = yPos;
		int w = width;
		int h = height;
		if (GameCanvas.isPointerDown)
		{
			if (!pointerIsDowning && GameCanvas.isPointer(num, y, w, h))
			{
				pointerDownFirstX = GameCanvas.px;
				_lastPointerCoord = GameCanvas.px;
				pointerIsDowning = true;
				pointerDownTime = 0;
				selectedItem = -1;
				isDownWhenRunning = Mathf.Abs(_fVelX) > RUNNING_TAP_GUARD_VEL;
				_preTouchVel = _fVelX;
				_fVelX = 0f;
				_emaVel = 0f;
				_hasTargetX = false;
				ResetVelocityWindow();
			}
			else if (pointerIsDowning)
			{
				pointerDownTime++;
				int dx = GameCanvas.px - _lastPointerCoord;
				_lastPointerCoord = GameCanvas.px;
				float scrollDelta = -dx;
				PushVelocitySample(scrollDelta);

				if (pointerDownTime > 5 && Res.abs(GameCanvas.px - pointerDownFirstX) <= 3 && !isDownWhenRunning && selectedItem == -1)
				{
					selectedItem = ComputeSelectedLeftRight(GameCanvas.px);
				}
				if (Res.abs(GameCanvas.px - pointerDownFirstX) > TAP_SLOP_PX && selectedItem != -1)
				{
					selectedItem = -1;
				}
				if (dx != 0)
				{
					_fPosX = ApplyRubberDrag(_fPosX, scrollDelta, cmxLim);
					SyncToPublicInts();
				}
			}
		}
		bool isFinish = false;
		if (GameCanvas.isPointerJustRelease && pointerIsDowning)
		{
			int totalDisp = Res.abs(GameCanvas.px - pointerDownFirstX);
			int lastStep = GameCanvas.px - _lastPointerCoord;
			if (lastStep != 0)
			{
				PushVelocitySample(-lastStep);
			}
			GameCanvas.isPointerJustRelease = false;

			if (totalDisp < TAP_SLOP_PX && Mathf.Abs(_emaVel) < 8f && !isDownWhenRunning)
			{
				_fVelX = 0f;
				selectedItem = ComputeSelectedLeftRight(GameCanvas.px);
				SyncToPublicInts();
				pointerDownTime = 0;
				isFinish = true;
			}
			else if (selectedItem != -1 && pointerDownTime > 5 && totalDisp < TAP_SLOP_PX && !isDownWhenRunning)
			{
				_fVelX = 0f;
				SyncToPublicInts();
				pointerDownTime = 0;
				isFinish = true;
			}
			else
			{
				selectedItem = -1;
				if (_fPosX >= 0f && _fPosX <= cmxLim)
				{
					_fVelX = ComputeReleaseVelocity();
				}
				else
				{
					_fVelX = 0f;
				}
				SyncToPublicInts();
			}
			pointerIsDowning = false;
			pointerDownTime = 0;
			GameCanvas.isPointerJustRelease = false;
		}
		else if (GameCanvas.isPointerJustRelease && !pointerIsDowning && GameCanvas.isPointerClick
			&& GameCanvas.isPointer(num, y, w, h) && Mathf.Abs(_fVelX) <= RUNNING_TAP_GUARD_VEL)
		{
			_fVelX = 0f;
			selectedItem = ComputeSelectedLeftRight(GameCanvas.px);
			SyncToPublicInts();
			pointerDownTime = 0;
			isFinish = true;
			GameCanvas.isPointerJustRelease = false;
		}
		ScrollResult scrollResult = new ScrollResult();
		scrollResult.selected = selectedItem;
		scrollResult.isFinish = isFinish;
		scrollResult.isDowning = pointerIsDowning;
		return scrollResult;
	}

	public void updatecm()
	{
		SyncFromExternalInts();

		if (!pointerIsDowning)
		{
			// ── Vertical physics ──
			if (_hasTargetY)
			{
				_fPosY += (_fTargetY - _fPosY) * 0.25f;
				if (Mathf.Abs(_fTargetY - _fPosY) < SNAP_POS_EPS)
				{
					_fPosY = _fTargetY;
					_hasTargetY = false;
				}
			}
			else
			{
				if (Mathf.Abs(_fVelY) >= STOP_VEL_EPS)
				{
					_fPosY += _fVelY;
					_fVelY *= INERTIA_DECAY;
					if (_fPosY < 0f || _fPosY > cmyLim)
					{
						float maxOver = (cmyLim > 0) ? MAX_OVERSCROLL : 16f;
						_fPosY = Mathf.Clamp(_fPosY, -maxOver, cmyLim + maxOver);
						_fVelY *= 0.45f;
						if (Mathf.Abs(_fVelY) < 0.75f)
						{
							_fVelY = 0f;
						}
					}
					if (Mathf.Abs(_fVelY) < STOP_VEL_EPS)
					{
						_fVelY = 0f;
					}
				}
				else
				{
					_fVelY = 0f;
				}

				if (_fPosY < 0f)
				{
					_fPosY += (0f - _fPosY) * SPRING_RETURN_FACTOR;
					if (Mathf.Abs(_fPosY) < SNAP_POS_EPS && Mathf.Abs(_fVelY) < 0.5f)
					{
						_fPosY = 0f;
						_fVelY = 0f;
					}
				}
				else if (_fPosY > cmyLim)
				{
					_fPosY += (cmyLim - _fPosY) * SPRING_RETURN_FACTOR;
					if (Mathf.Abs(cmyLim - _fPosY) < SNAP_POS_EPS && Mathf.Abs(_fVelY) < 0.5f)
					{
						_fPosY = cmyLim;
						_fVelY = 0f;
					}
				}
			}

			// ── Horizontal physics ──
			if (_hasTargetX)
			{
				_fPosX += (_fTargetX - _fPosX) * 0.25f;
				if (Mathf.Abs(_fTargetX - _fPosX) < SNAP_POS_EPS)
				{
					_fPosX = _fTargetX;
					_hasTargetX = false;
				}
			}
			else
			{
				if (Mathf.Abs(_fVelX) >= STOP_VEL_EPS)
				{
					_fPosX += _fVelX;
					_fVelX *= INERTIA_DECAY;
					if (_fPosX < 0f || _fPosX > cmxLim)
					{
						float maxOver = (cmxLim > 0) ? MAX_OVERSCROLL : 16f;
						_fPosX = Mathf.Clamp(_fPosX, -maxOver, cmxLim + maxOver);
						_fVelX *= 0.45f;
						if (Mathf.Abs(_fVelX) < 0.75f)
						{
							_fVelX = 0f;
						}
					}
					if (Mathf.Abs(_fVelX) < STOP_VEL_EPS)
					{
						_fVelX = 0f;
					}
				}
				else
				{
					_fVelX = 0f;
				}

				if (_fPosX < 0f)
				{
					_fPosX += (0f - _fPosX) * SPRING_RETURN_FACTOR;
					if (Mathf.Abs(_fPosX) < SNAP_POS_EPS && Mathf.Abs(_fVelX) < 0.5f)
					{
						_fPosX = 0f;
						_fVelX = 0f;
					}
				}
				else if (_fPosX > cmxLim)
				{
					_fPosX += (cmxLim - _fPosX) * SPRING_RETURN_FACTOR;
					if (Mathf.Abs(cmxLim - _fPosX) < SNAP_POS_EPS && Mathf.Abs(_fVelX) < 0.5f)
					{
						_fPosX = cmxLim;
						_fVelX = 0f;
					}
				}
			}

			SyncToPublicInts();
		}

		// ── Scrollbar fade animation ──
		bool moving = pointerIsDowning
			|| Mathf.Abs(_fVelY) >= STOP_VEL_EPS
			|| _hasTargetY
			|| _fPosY < -SNAP_POS_EPS
			|| _fPosY > cmyLim + SNAP_POS_EPS;
		if (moving)
		{
			_activeHoldTicks = 18;
			_scrollbarAlpha += (0.56f - _scrollbarAlpha) * 0.35f;
		}
		else if (_activeHoldTicks > 0)
		{
			_activeHoldTicks--;
		}
		else
		{
			_scrollbarAlpha += (0.18f - _scrollbarAlpha) * 0.08f;
		}
	}

	public void setStyle(int nItem, int ITEM_SIZE, int xPos, int yPos, int width, int height, bool styleUPDOWN, int ITEM_PER_LINE)
	{
		this.xPos = xPos;
		this.yPos = yPos;
		this.ITEM_SIZE = ITEM_SIZE;
		nITEM = nItem;
		this.width = width;
		this.height = height;
		this.styleUPDOWN = styleUPDOWN;
		this.ITEM_PER_LINE = ITEM_PER_LINE;
		if (styleUPDOWN)
		{
			cmyLim = nItem * ITEM_SIZE - height;
		}
		else
		{
			cmxLim = nItem * ITEM_SIZE - width;
		}
		if (cmyLim < 0)
		{
			cmyLim = 0;
		}
		if (cmxLim < 0)
		{
			cmxLim = 0;
		}
		if (!pointerIsDowning)
		{
			if (_fPosY > cmyLim + MAX_OVERSCROLL)
			{
				_fPosY = cmyLim;
				_fVelY = 0f;
				SyncToPublicInts();
			}
			if (_fPosX > cmxLim + MAX_OVERSCROLL)
			{
				_fPosX = cmxLim;
				_fVelX = 0f;
				SyncToPublicInts();
			}
		}
	}

	public void moveTo(int to)
	{
		if (styleUPDOWN)
		{
			to -= (height - ITEM_SIZE) / 2;
			cmtoY = Mathf.Clamp(to, 0, cmyLim);
			_fTargetY = cmtoY;
			_fVelY = 0f;
			_hasTargetY = Mathf.Abs(_fTargetY - _fPosY) >= SNAP_POS_EPS;
			_lastSyncedCmtoY = cmtoY;
			_activeHoldTicks = 18;
		}
		else
		{
			to -= (width - ITEM_SIZE) / 2;
			cmtoX = Mathf.Clamp(to, 0, cmxLim);
			_fTargetX = cmtoX;
			_fVelX = 0f;
			_hasTargetX = Mathf.Abs(_fTargetX - _fPosX) >= SNAP_POS_EPS;
			_lastSyncedCmtoX = cmtoX;
		}
	}

	public static Scroll gI()
	{
		if (me == null)
		{
			me = new Scroll();
		}
		return me;
	}
}
