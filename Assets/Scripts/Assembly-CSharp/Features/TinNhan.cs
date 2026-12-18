using System;
using UnityEngine;

public static partial class TinNhan
{

    public sealed class __TabState
    {
        public Image imgClose;
        public Image imgCloseFocus;
        public bool isPointerDownClose;
        public int selectedTabIndex;
        public string[] tabNames;
        public ChatTab activePrivateTab;
        public Image imgKhungAvatar;
        public Image imgChatBubble;
        public Image imgMail;
        public Image imgMailFocus;
        public Image imgThuOn;
        public Image imgThuEnd;
        public Image imgRedNode;
        public TField _tf;
        public bool _micDown;
        public bool _plusDown;
        public bool _sendDown;
        public long _sendCooldownUntil;
        public bool isShowPlusMenu;
        public int selectedPlusIdx;
        public int selectedItemTabIdx;
        public int selectedItemSlot;
        public bool _requestedItemBox;
        public sbyte _pendingChatItemSource;
        public int _pendingChatItemIndex;
        public string _pendingChatText;
        public string _pendingAvatarMenuName;
        public TinNhanMail.MailData _openMail;
        public bool _mailPopupClaimDown;
        public bool _mailPopupCloseDown;
        public int _mailPopupItemDown;
        public int _mailPopupSelectedItem;
        public IActionListener _mailListener;
        public int selectedEmojiIdx;
        public MyVector vEmojis;
        public Image[] imgEmojis;
        public bool isLoadedEmojis;
        public Scroll _emojiScroll;
        public Scroll _contentScroll;
        public Scroll _itemScroll;
        public Scroll _mailPopupScroll;
        public bool _contentScrollDragTracking;
        public bool _contentScrollDragActive;
        public int _contentScrollDragStartX;
        public int _contentScrollDragStartY;
        public System.Collections.Generic.Dictionary<string, CharMeta> _charMeta;
        public LruImageCache _avtCache;
        public int lastMsgCount;
        public int lastSelectedTab;
        public long lastTabMsgTime;
        public MyVector vBubbles;
        public int lastProcessedMsgIdx;
        public int currentBubY;
        public System.Collections.Generic.List<string> _tokenizeBuffer;
    }

    private static void _InitTabState(__TabState s)
    {
        s.selectedTabIndex = 2;
        s.tabNames = new string[] {
        "Hệ Thống", "Công cộng", "Kênh thế giới",
        "Gia tộc",  "Chung nhóm", "Tin nhắn riêng"
    };
        s.activePrivateTab = null;
        s._micDown = false;
        s._plusDown = false;
        s._sendDown = false;
        s.isShowPlusMenu = false;
        s.selectedPlusIdx = 0;
        s.selectedItemTabIdx = 0;
        s.selectedItemSlot = -1;
        s._pendingChatItemSource = -1;
        s._pendingChatItemIndex = -1;
        s._mailPopupItemDown = -1;
        s._mailPopupSelectedItem = -1;
        s._mailListener = new MailListener();
        s.selectedEmojiIdx = -1;
        s.vEmojis = new MyVector();
        s.imgEmojis = new Image[2];
        s.isLoadedEmojis = false;
        s._emojiScroll = new Scroll();
        s._contentScroll = new Scroll();
        s._itemScroll = new Scroll();
        s._mailPopupScroll = new Scroll();
        s._charMeta = new System.Collections.Generic.Dictionary<string, CharMeta>();
        s._avtCache = new LruImageCache(16);
        s.lastMsgCount = -1;
        s.lastSelectedTab = -1;
        s.lastTabMsgTime = -1;
        s.vBubbles = new MyVector();
        s.lastProcessedMsgIdx = -1;
        s.currentBubY = 0;
        s._tokenizeBuffer = new System.Collections.Generic.List<string>(32);
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_TinNhan;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_TinNhan = s;
                _InitTabState(s);
            }
            return s;
        }
    }
    public static ref Image imgClose => ref _S.imgClose;
    public static ref Image imgCloseFocus => ref _S.imgCloseFocus;
    public static ref bool isPointerDownClose => ref _S.isPointerDownClose;
    public static ref int selectedTabIndex => ref _S.selectedTabIndex;
    public static ref string[] tabNames => ref _S.tabNames;
    public static ref ChatTab activePrivateTab => ref _S.activePrivateTab;
    public static ref Image imgKhungAvatar => ref _S.imgKhungAvatar;
    public static ref Image imgChatBubble => ref _S.imgChatBubble;
    public static ref Image imgMail => ref _S.imgMail;
    public static ref Image imgMailFocus => ref _S.imgMailFocus;
    public static ref Image imgThuOn => ref _S.imgThuOn;
    public static ref Image imgThuEnd => ref _S.imgThuEnd;
    public static ref Image imgRedNode => ref _S.imgRedNode;
    public static ref TField _tf => ref _S._tf;
    public static ref bool _micDown => ref _S._micDown;
    public static ref bool _plusDown => ref _S._plusDown;
    public static ref bool _sendDown => ref _S._sendDown;
    private const int SEND_COOLDOWN_MS = 3000;
    private static ref long _sendCooldownUntil => ref _S._sendCooldownUntil;
    public static ref bool isShowPlusMenu => ref _S.isShowPlusMenu;
    public static ref int selectedPlusIdx => ref _S.selectedPlusIdx;
    public static ref int selectedItemTabIdx => ref _S.selectedItemTabIdx;
    public const sbyte CHAT_ITEM_SOURCE_BAG = 0;
    public const sbyte CHAT_ITEM_SOURCE_BOX = 1;
    public const sbyte CHAT_ITEM_SOURCE_BODY = 2;
    private static ref int selectedItemSlot => ref _S.selectedItemSlot;
    private static ref bool _requestedItemBox => ref _S._requestedItemBox;
    private static ref sbyte _pendingChatItemSource => ref _S._pendingChatItemSource;
    private static ref int _pendingChatItemIndex => ref _S._pendingChatItemIndex;
    private static ref string _pendingChatText => ref _S._pendingChatText;
    private static ref string _pendingAvatarMenuName => ref _S._pendingAvatarMenuName;
    private static ref TinNhanMail.MailData _openMail => ref _S._openMail;
    private static ref bool _mailPopupClaimDown => ref _S._mailPopupClaimDown;
    private static ref bool _mailPopupCloseDown => ref _S._mailPopupCloseDown;
    private static ref int _mailPopupItemDown => ref _S._mailPopupItemDown;
    private static ref int _mailPopupSelectedItem => ref _S._mailPopupSelectedItem;
    
    private const int CMD_DELETE_MAIL = 11001;
    private const int CMD_DELETE_CLAIMED = 11002;
    private const int CMD_DELETE_ALL = 11003;
    private const int CMD_SEND_CHAT = 11004;

    private class MailListener : IActionListener
    {
        public void perform(int id, object obj)
        {
            switch (id)
            {
                case CMD_DELETE_MAIL:
                    Service.gI().requestMailDelete((int)obj);
                    _openMail = null;
                    GameCanvas.endDlg();
                    break;
                case CMD_DELETE_CLAIMED:
                    Service.gI().requestMailDeleteClaimed();
                    GameCanvas.endDlg();
                    break;
                case CMD_DELETE_ALL:
                    Service.gI().requestMailDeleteAll();
                    _openMail = null;
                    GameCanvas.endDlg();
                    break;
                case CMD_SEND_CHAT:
                    TrySendMessage();
                    break;
            }
        }
    }
    private static IActionListener _mailListener => _S._mailListener;
    private static ref int selectedEmojiIdx => ref _S.selectedEmojiIdx;
    public class EmojiFrame { public int x, y, w, h; }
    public class EmojiInfo
    {
        public int      id;
        public MyVector frames = new MyVector();
        public int      imgIdx;
        public int      fps = 5;
    }
    public static ref MyVector vEmojis => ref _S.vEmojis;
    public static ref Image[] imgEmojis => ref _S.imgEmojis;
    public static ref bool isLoadedEmojis => ref _S.isLoadedEmojis;
    private static ref Scroll _emojiScroll => ref _S._emojiScroll;
    private static ref Scroll _contentScroll => ref _S._contentScroll;
    private static ref Scroll _itemScroll => ref _S._itemScroll;
    private static ref Scroll _mailPopupScroll => ref _S._mailPopupScroll;
    private const int CONTENT_SCROLL_START_THRESHOLD = 8;
    private static ref bool _contentScrollDragTracking => ref _S._contentScrollDragTracking;
    private static ref bool _contentScrollDragActive => ref _S._contentScrollDragActive;
    private static ref int _contentScrollDragStartX => ref _S._contentScrollDragStartX;
    private static ref int _contentScrollDragStartY => ref _S._contentScrollDragStartY;

    public class LruImageCache
    {
        private readonly int[]   _keys;
        private readonly Image[] _vals;
        private int              _count;
        private readonly int     _cap;

        public LruImageCache(int cap)
        {
            _cap  = cap;
            _keys = new int[cap];
            _vals = new Image[cap];
        }

        public Image Get(int key)
        {
            for (int i = 0; i < _count; i++)
            {
                if (_keys[i] != key) continue;
                if (i > 0) MoveToFront(i);
                return _vals[0];
            }
            return null;
        }

        public void Put(int key, Image val)
        {
            if (val == null) return;
            if (_count == _cap) { _vals[_cap - 1] = null; _count--; }
            System.Array.Copy(_keys, 0, _keys, 1, _count);
            System.Array.Copy(_vals, 0, _vals, 1, _count);
            _keys[0] = key;
            _vals[0] = val;
            _count++;
        }

        private void MoveToFront(int i)
        {
            int   k = _keys[i];
            Image v = _vals[i];
            System.Array.Copy(_keys, 0, _keys, 1, i);
            System.Array.Copy(_vals, 0, _vals, 1, i);
            _keys[0] = k;
            _vals[0] = v;
        }
    }

    public struct CharMeta
    {
        public int level;
        public int headPart;
    }
    private static ref System.Collections.Generic.Dictionary<string, CharMeta> _charMeta => ref _S._charMeta;
    private static ref LruImageCache _avtCache => ref _S._avtCache;

    public static void SetCharMeta(string charName, int level, int headPart)
    {
        if (string.IsNullOrEmpty(charName)) return;
        CharMeta meta;
        if (!_charMeta.TryGetValue(charName, out meta))
            meta = new CharMeta { headPart = -1 };
        if (level    >  0) meta.level    = level;
        if (headPart >= 0) meta.headPart = headPart;
        _charMeta[charName] = meta;
    }

    private static Char FindCharByName(string name)
    {
        if (string.IsNullOrEmpty(name)) return null;
        for (int i = 0; i < GameScr.vCharInMap.size(); i++)
        {
            Char ch = (Char)GameScr.vCharInMap.elementAt(i);
            if (ch != null && ch.cName != null && ch.cName.Equals(name)) return ch;
        }
        return null;
    }

    private static Image GetAvtImage(int headPart)
    {
        const int DEFAULT_ICON_ID = 2;
        int iconId = headPart;
        if (headPart < 0) iconId = DEFAULT_ICON_ID;
        if (GameScr.parts != null && headPart >= 0 && headPart < GameScr.parts.Length)
        {
            var p = GameScr.parts[headPart];
            if (p != null && p.pi != null && p.pi.Length > 0)
                iconId = p.pi[0].id;
        }
        Image cached = _avtCache.Get(iconId);
        if (cached != null) return cached;

        Image img = GameCanvas.loadImage("/hd/avt_chat/" + iconId);
        if (img != null)
        {
            _avtCache.Put(iconId, img);
            return img;
        }

        if (iconId == DEFAULT_ICON_ID) return null;
        Image defCached = _avtCache.Get(DEFAULT_ICON_ID);
        if (defCached != null) return defCached;
        Image defImg = GameCanvas.loadImage("/hd/avt_chat/" + DEFAULT_ICON_ID);
        if (defImg != null) _avtCache.Put(DEFAULT_ICON_ID, defImg);
        return defImg;
    }

    private static CharMeta GetPrivateChatMeta(string name)
    {
        CharMeta meta = new CharMeta { headPart = -1 };
        if (string.IsNullOrEmpty(name)) return meta;
        if (_charMeta.TryGetValue(name, out meta)) return meta;

        Char matchedChar = FindCharByName(name);
        if (matchedChar != null)
        {
            meta.level = matchedChar.clevel;
            meta.headPart = matchedChar.head;
            SetCharMeta(name, matchedChar.clevel, matchedChar.head);
        }
        return meta;
    }

    private static string FitTextWidth(string text, mFont font, int maxW)
    {
        if (maxW <= 0) return string.Empty;
        if (string.IsNullOrEmpty(text)) return string.Empty;
        if (font.getWidth(text) <= maxW) return text;
        string suffix = "...";
        int limit = text.Length;
        while (limit > 0 && font.getWidth(text.Substring(0, limit) + suffix) > maxW)
        {
            limit--;
        }
        return limit > 0 ? text.Substring(0, limit) + suffix : suffix;
    }
    private static ref int lastMsgCount => ref _S.lastMsgCount;
    private static ref int lastSelectedTab => ref _S.lastSelectedTab;
    private static ref long lastTabMsgTime => ref _S.lastTabMsgTime;

    public enum PartType { Text, Emoji, Mention }
    public class MessagePart
    {
        public PartType  type;
        public string    text;
        public EmojiInfo emoji;
        public mFont     font;
        public int       w;
    }

    private struct CoordLink
    {
        public bool   isValid;
        public string mapName;
        public int    mapId;
        public int    zoneId;
        public int    targetX;
        public int    targetY;
    }

    private class Bubble
    {
        public string   rawName;
        public int      level;
        public int      headPart = -1;
        public Item     chatItem;
        public VoiceChatData voice;
        public bool     isMe;
        public bool     isSystemStyle;
        public int      yLine;
        public int      w, h;
        public int      bubW, bubH;
        public CoordLink coordLink;
        public MyVector lines = new MyVector();
    }
    private static ref MyVector vBubbles => ref _S.vBubbles;
    private static ref int lastProcessedMsgIdx => ref _S.lastProcessedMsgIdx;
    private static ref int currentBubY => ref _S.currentBubY;

    private const int   PAD_X_TAIL = 9;
    private const int   PAD_X_FLAT = 4;
    private const int   PAD_Y      = 2;
    private const int   LINE_H     = 15;
    private const int   NAME_H     = 14;
    private const int   GAP_CHAT   = 4;
    private const int   GAP_SYS    = 2;
    private const float SLICE_T    = 0.25f;
    private const float SLICE_B    = 0.25f;
    private const float SLICE_L    = 0.13f;
    private const float SLICE_R    = 0.13f;
    private const int   EM_CELL    = 26;
    private const int   E_SCALE    = 28;
    private const int   AVATAR_SZ  = 32;
    private const int   AVATAR_PAD_X = 4;
    private const int   AVATAR_GAP = 1;
    private const int   PRIVATE_ROW_H = 52;
    private const int   MAIL_TAB_INDEX = 7;
    private const int   MAIL_ROW_H = 37;
    private const int   MAIL_POPUP_W = 225;
    private const int   MAIL_POPUP_H = 270;
    private const int   MAIL_POPUP_TITLE_W = 104;
    private const int   MAIL_POPUP_TITLE_H = 23;
    private const int   MAIL_POPUP_SIDE_PAD = 11;
    private const int   MAIL_REWARD_SLOT_W = 28;
    private const int   MAIL_REWARD_SLOT_GAP = 2;
    private const int   MAIL_REWARD_MAX_SLOTS = 6;
    private const int   BUTTON_BG_NORMAL = 6562304;
    private const int   BUTTON_BG_PRESSED = 4210752;
    private const int   BUTTON_BG_VOICE_ACTIVE = 9449984;
    private const int   BUTTON_BG_DISABLED = 8421504;
    private const int   BUTTON_BORDER = 13222324;
    private const int   BUTTON_BORDER_DISABLED = 10526880;
    private const int   PANEL_BORDER = 13342771;
    private const int   SLOT_BORDER = 12281361;
    private const int   GRID_BG_ICON = 154;
    private const int   EMPTY_ITEM_ROWS = 2;
    private const int   EMOJI_TOP_CLIP_OFFSET = 2;
    private static System.Collections.Generic.List<string> _tokenizeBuffer => _S._tokenizeBuffer;

    private struct PlusMenuLayout
    {
        public int menuX, menuY, menuW, menuH;
        public int gridX, innerY, gridSide;
        public int rightX, rightW, emVisH;
        public int itemTabX, itemTabY, itemTabH;
        public int itemContentX, itemContentY, itemContentW, itemContentH;
    }

    private struct FooterLayout
    {
        public int footerTop;
        public int inputY;
        public int inputH;
        public int sendX;
        public int sendW;
        public int plusX;
        public int micX;
        public int micW;
    }

    private struct PrivateFooterLayout
    {
        public int clearAllX, clearSelectedX, y, w, h;
    }

    private struct EmojiPanelLayout
    {
        public int cols;
        public int rows;
        public int startX;
    }

    private struct BubbleLayout
    {
        public bool showIdentity;
        public bool noNameStyle;
        public int  screenY;
        public int  bubY;
        public int  bubbleX;
        public int  textX;
        public int  textY;
        public int  hitX;
        public int  hitY;
        public int  hitW;
        public int  hitH;
        public int  avatarX;
        public int  avatarCenterX;
        public int  avatarCenterY; 
        public int  nameX;
    }

    private struct ContentPaneLayout
    {
        public int x, y, w, h;
    }

    private struct MailPopupLayout
    {
        public int x, y, w, h;
        public int titleX, titleY;
        public int bodyX, bodyY, bodyW, bodyH;
        public int metaY;
        public int itemsY;
        public int claimX, closeX, btnY, btnW, btnH;
    }

    private static bool IsStrictTap(int releaseX, int releaseY)
    {
        return Res.abs(releaseX - GameCanvas.pxFirst) <= 3 &&
               Res.abs(releaseY - GameCanvas.pyFirst) <= 3;
    }

    private const int   CHAT_HEADER_H = 27;

    private const int PORTRAIT_TAB_BAR_H = 40;

    private static void GetPortraitChannelTabRect(int i, int numTabs, out int bx, out int by, out int bw, out int bh)
    {
        int x0 = GameScr.popupX + 4;
        int availW = GameScr.popupW - 8;
        int y0 = GameScr.popupY + CHAT_HEADER_H + 2;
        int cols = (numTabs <= 3) ? System.Math.Max(1, numTabs) : ((numTabs + 1) / 2);
        int gap = 2;
        bw = System.Math.Max(36, (availW - (cols - 1) * gap) / cols);
        bh = 17;
        int r = i / cols;
        int c = i % cols;
        bx = x0 + c * (bw + gap);
        by = y0 + r * (bh + 2);
    }

    private static ContentPaneLayout GetContentPaneLayout()
    {
        if (GameCanvas.isPortraitUI())
        {
            int topY = GameScr.popupY + CHAT_HEADER_H + PORTRAIT_TAB_BAR_H;
            return new ContentPaneLayout
            {
                x = GameScr.popupX + 4,
                y = topY,
                w = GameScr.popupW - 8,
                h = System.Math.Max(60, (GameScr.popupY + GameScr.popupH - 41) - topY)
            };
        }
        int tabPaneW = 82;
        return new ContentPaneLayout
        {
            x = GameScr.popupX + tabPaneW,
            y = GameScr.popupY + CHAT_HEADER_H,
            w = GameScr.popupW - tabPaneW - 2,
            h = GameScr.popupH - 41 - CHAT_HEADER_H
        };
    }

    private static string GetCurrentHeaderTitle()
    {
        if (selectedTabIndex == MAIL_TAB_INDEX) return "Hộp thư";
        if (selectedTabIndex == 5) return "Tin nhắn riêng";
        if (selectedTabIndex == 6 && activePrivateTab != null) return "Chat: " + activePrivateTab.ownerName;
        if (selectedTabIndex >= 0 && selectedTabIndex < tabNames.Length) return "Kênh " + tabNames[selectedTabIndex];
        return "Trò chuyện";
    }

    private static MailPopupLayout GetMailPopupLayout()
    {
        MailPopupLayout layout = new MailPopupLayout();
        layout.w = System.Math.Min(MAIL_POPUP_W, GameCanvas.w - 16);
        layout.h = System.Math.Min(MAIL_POPUP_H, GameCanvas.h - 8);
        layout.x = (GameCanvas.w - layout.w) / 2;
        layout.y = System.Math.Max(4, (GameCanvas.h - layout.h) / 2);
        layout.titleX = layout.x + (layout.w - MAIL_POPUP_TITLE_W) / 2;
        layout.titleY = layout.y + 5;
        layout.bodyX = layout.x + 12;
        layout.bodyY = layout.titleY + MAIL_POPUP_TITLE_H + 10;
        layout.bodyW = layout.w - 24;
        layout.itemsY = layout.y + layout.h - 69;
        layout.metaY = layout.itemsY - 18;
        layout.bodyH = System.Math.Max(28, layout.metaY - layout.bodyY - 8);
        layout.btnW = 72;
        layout.btnH = 24;
        layout.btnY = layout.y + layout.h - 32;
        layout.claimX = layout.x + MAIL_POPUP_SIDE_PAD;
        layout.closeX = layout.x + layout.w - MAIL_POPUP_SIDE_PAD - layout.btnW;
        return layout;
    }

    private static PlusMenuLayout GetPlusMenuLayout()
    {
        PlusMenuLayout layout = new PlusMenuLayout();
        layout.menuH   = System.Math.Min(155, System.Math.Max(110, GameScr.popupH - 52));
        layout.menuW   = GameScr.popupW;
        layout.menuX   = GameScr.popupX;
        layout.menuY   = GameScr.popupY + GameScr.popupH - 40 - layout.menuH;
        int pad = 5;
        layout.gridSide = GameCanvas.isPortraitUI() ? 56 : 74;
        layout.gridX    = layout.menuX + pad;
        layout.innerY   = layout.menuY + pad;
        layout.rightX   = layout.gridX + layout.gridSide + pad;
        layout.rightW   = (layout.menuX + layout.menuW - pad) - layout.rightX;
        layout.emVisH   = 142;
        layout.itemTabX = layout.rightX + 3;
        layout.itemTabY = layout.innerY + 3;
        layout.itemTabH = 20;
        layout.itemContentX = layout.rightX + 3;
        layout.itemContentY = layout.itemTabY + layout.itemTabH + 4;
        layout.itemContentW = layout.rightW - 6;
        layout.itemContentH = layout.emVisH - (layout.itemContentY - layout.innerY) - 3;
        return layout;
    }

    private static FooterLayout GetFooterLayout()
    {
        FooterLayout layout = new FooterLayout();
        layout.footerTop = GameScr.popupY + GameScr.popupH - 40;
        layout.inputH    = 26;
        layout.inputY    = layout.footerTop + 7;
        layout.micX      = GameScr.popupX + 8;
        layout.micW      = 26;

        if (VoiceChat.isMode)
        {
            layout.plusX = GameScr.popupX + GameScr.popupW - 8 - layout.inputH;
            layout.sendW = 140;
            layout.sendX = layout.plusX - 6 - layout.sendW;
        }
        else
        {
            layout.sendW = 52;
            layout.sendX = GameScr.popupX + GameScr.popupW - 8 - layout.sendW;
            layout.plusX = layout.sendX - 6 - layout.inputH;
        }
        return layout;
    }

    private static void GetLeftTabLayout(out int numTabs, out int tabTopY, out int tabH)
    {
        numTabs = tabNames.Length + (activePrivateTab != null ? 1 : 0);
        int mailX, mailY, mailW, mailH;
        GetMailButtonLayout(out mailX, out mailY, out mailW, out mailH);
        tabTopY = GameScr.popupY + 4;
        int availH = System.Math.Max(numTabs * 18, (mailY - 4) - tabTopY);
        tabH = (numTabs > 0) ? System.Math.Min(26, availH / numTabs) : 25;
        if (tabH < 18) tabH = 18;
    }

    private static PrivateFooterLayout GetPrivateFooterLayout()
    {
        PrivateFooterLayout layout = new PrivateFooterLayout();
        layout.y = GameScr.popupY + GameScr.popupH - 31;
        layout.h = 18;
        layout.w = 75;
        int totalW = (layout.w * 2) + 10;
        layout.clearAllX = GameScr.popupX + (GameScr.popupW - totalW) / 2;
        layout.clearSelectedX = layout.clearAllX + layout.w + 10;
        return layout;
    }

    private static void EnsureMailImages()
    {
        if (imgMail == null) imgMail = GameCanvas.loadImage("/hd/mail");
        if (imgMailFocus == null) imgMailFocus = GameCanvas.loadImage("/hd/mailf");
        if (imgThuOn == null) imgThuOn = GameCanvas.loadImage("/hd/thu_on");
        if (imgThuEnd == null) imgThuEnd = GameCanvas.loadImage("/hd/thu_end");
        if (imgRedNode == null) imgRedNode = GameCanvas.loadImage("/hd/red-node");
    }

    private static void GetMailButtonLayout(out int x, out int y, out int w, out int h)
    {
        EnsureMailImages();
        if (GameCanvas.isPortraitUI())
        {
            w = 20;
            h = 20;
            x = GameScr.popupX + GameScr.popupW - 50;
            y = GameScr.popupY + 3;
            return;
        }
        int tabPaneW = 82;
        Image btn = imgMail != null ? imgMail : imgMailFocus;
        w = btn != null ? mGraphics.getImageWidth(btn) : 24;
        h = btn != null ? mGraphics.getImageHeight(btn) : 24;
        x = GameScr.popupX + (tabPaneW - w) / 2;
        y = GameScr.popupY + GameScr.popupH - 40 - 5 - h;
    }

    // Group bubble/layout calculations so paint and hit-test share the same geometry.
    private static bool ShouldShowBubbleIdentity(Bubble b)
    {
        return selectedTabIndex != 0 && !string.IsNullOrEmpty(b.rawName);
    }

    private static bool IsNoNameBubble(Bubble b)
    {
        return b.isSystemStyle || string.IsNullOrEmpty(b.rawName);
    }

    private static BubbleLayout GetBubbleLayout(Bubble b, int contentX, int contentW, int screenY)
    {
        BubbleLayout layout = new BubbleLayout();
        layout.showIdentity = ShouldShowBubbleIdentity(b);
        layout.noNameStyle  = IsNoNameBubble(b);
        layout.screenY      = screenY;
        layout.bubY         = screenY + (layout.showIdentity ? NAME_H : 0);
        layout.bubbleX      = GetBubbleX(b, contentX, contentW);

        int textPad = b.isMe ? PAD_X_FLAT : PAD_X_TAIL;
        if (b.voice != null && !b.isMe) textPad = 5;
        layout.textX = layout.bubbleX + (layout.noNameStyle ? 0 : textPad);
        layout.textY = layout.bubY + (layout.noNameStyle ? 0 : PAD_Y);
        layout.hitX  = layout.noNameStyle ? layout.bubbleX : layout.bubbleX + textPad;
        layout.hitY  = layout.textY;
        layout.hitW  = layout.noNameStyle ? b.bubW : b.bubW - (PAD_X_TAIL + PAD_X_FLAT);
        layout.hitH  = b.lines.size() * LINE_H;

        layout.avatarX = b.isMe
            ? (contentX + contentW - AVATAR_PAD_X - AVATAR_SZ)
            : (contentX + AVATAR_PAD_X);
        layout.avatarCenterX = layout.avatarX + AVATAR_SZ / 2;
        layout.avatarCenterY = screenY + 2 + AVATAR_SZ / 2;
        layout.nameX = b.isMe
            ? (contentX + contentW - AVATAR_PAD_X - AVATAR_SZ - AVATAR_GAP)
            : (contentX + AVATAR_PAD_X + AVATAR_SZ + AVATAR_GAP + 4);
        return layout;
    }

    // Centralize common filled-rect + border drawing used by footer, plus-menu and item panel.
    private static void PaintRectFrame(mGraphics g, int x, int y, int w, int h, int fillColor, int borderColor)
    {
        g.setColor(fillColor);
        g.fillRect(x, y, w, h);
        g.setColor(borderColor);
        g.drawRect(x, y, w, h);
    }

    private static void RecreatePlusScrolls()
    {
        _emojiScroll = new Scroll();
        _itemScroll = new Scroll();
    }

    private static void ClosePlusMenu()
    {
        isShowPlusMenu = false;
        VoiceChat.ResetPressState();
        RecreatePlusScrolls();
    }

    private static int GetGridRowCount(int slotCount, int cols)
    {
        if (cols <= 0) cols = 1;
        return System.Math.Max(1, (slotCount + cols - 1) / cols);
    }

    private static void SelectPlusTab(int plusTabIndex)
    {
        if (selectedPlusIdx == plusTabIndex) return;
        selectedPlusIdx = plusTabIndex;
        selectedEmojiIdx = -1;
        RecreatePlusScrolls();
    }

    private static void SelectItemTab(int itemTabIndex)
    {
        if (selectedItemTabIdx == itemTabIndex) return;
        selectedItemTabIdx = itemTabIndex;
        selectedItemSlot = -1;
        if (selectedItemTabIdx != 1) _requestedItemBox = false;
        _itemScroll = new Scroll();
        EnsureBoxDataLoadedIfNeeded();
    }

    public static void FormatMailContentWithAttachments(TinNhanMail.MailData mail)
    {
        if (mail == null || mail.attachments == null || mail.attachments.size() == 0) return;
        if (mail.content == null) mail.content = string.Empty;
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.Append(mail.content);
        if (mail.content.Length > 0 && !mail.content.EndsWith("\n")) sb.Append("\n");
        sb.Append("\nVật phẩm đính kèm bao gồm:\n");
        
        for (int i = 0; i < mail.attachments.size(); i++)
        {
            TinNhanMail.MailAttachment att = (TinNhanMail.MailAttachment)mail.attachments.elementAt(i);
            if (att.isCurrency)
            {
                string name = "";
                if (att.iconId == 300009) name = " lượng";
                else if (att.iconId == 493) name = " yên";
                else if (att.iconId == 492) name = " xu";
                else if (att.iconId == 3225) name = " Coin";
                else if (att.iconId == 3376) name = " CoinGKK";
                else name = " (Loại: " + att.iconId + ")";
                
                sb.Append("- ").Append(NinjaUtil.numberToString(att.amount.ToString())).Append(name).Append("\n");
            }
            else if (att.item != null && att.item.template != null)
            {
                sb.Append("- ");
                if (att.item.quantity > 1) sb.Append("x").Append(NinjaUtil.numberToString(att.item.quantity.ToString())).Append(" ");
                sb.Append(att.item.template.name);
                if (att.item.upgrade > 0) sb.Append(" +").Append(att.item.upgrade);
                
                string txtLock = att.item.isLock ? "Khóa" : "Không khóa";
                sb.Append(" (").Append(txtLock).Append(")\n");
            }
            else
            {
                sb.Append("- x").Append(att.label).Append(" Vật phẩm (ID: ").Append(att.iconId).Append(")\n");
            }
        }
        sb.Append("\nHãy nhận vật phẩm trong thư này!");
        mail.content = sb.ToString();
    }

    private static void EnsureTf()
    {
        if (_tf != null) return;
        _tf = new TField();
        _tf.setIputType(TField.INPUT_TYPE_ANY);
        _tf.setText(string.Empty);
        _tf.cmdDoneAction = new Command(string.Empty, _mailListener, CMD_SEND_CHAT, null);
        if (Main.isPC)
        {
            _tf.isFocus = true;
        }
    }

    public static TField GetActivePcTField()
    {
        if (!GameScr.isPaintTinNhan || _openMail != null || GameScr.isPaintItemInfo || isShowPlusMenu || VoiceChat.isMode)
            return null;
        if (IsInputBlocked(out _))
            return null;
        EnsureTf();
        if (_tf != null && !_tf.isFocus)
            _tf.isFocus = true;
        return _tf;
    }

    private static bool IsPointerInPlusDetailArea(PlusMenuLayout layout)
    {
        if (selectedPlusIdx == 0)
        {
            return GameCanvas.isPointerHoldIn(layout.rightX, layout.innerY, layout.rightW, layout.emVisH);
        }
        if (selectedPlusIdx == 1)
        {
            return GameCanvas.isPointerHoldIn(layout.itemTabX, layout.itemTabY, layout.itemContentW, layout.itemTabH) ||
                   GameCanvas.isPointerHoldIn(layout.itemContentX, layout.itemContentY, layout.itemContentW, layout.itemContentH);
        }
        return false;
    }

    private static EmojiPanelLayout GetEmojiPanelLayout(PlusMenuLayout layout)
    {
        EmojiPanelLayout emojiLayout = new EmojiPanelLayout();
        emojiLayout.cols = System.Math.Max(1, System.Math.Min(13, layout.rightW / EM_CELL));
        emojiLayout.rows = GetGridRowCount(vEmojis.size(), emojiLayout.cols);
        emojiLayout.startX = layout.rightX + (layout.rightW - emojiLayout.cols * EM_CELL) / 2;
        return emojiLayout;
    }

    private static int GetPlusGridIndexAt(PlusMenuLayout layout, int px, int py)
    {
        const int cellH = 41;
        const int margin = 4;
        const int midGap = 5;
        int cellW = layout.gridSide - margin * 2;
        for (int row = 0; row < 3; row++)
        {
            int cellX = layout.gridX + margin;
            int cellY = layout.innerY + margin + row * (cellH + midGap);
            if (IsPointInRect(px, py, cellX, cellY, cellW, cellH))
                return row;
        }
        return -1;
    }

    private static int GetEmojiIndexAt(PlusMenuLayout layout, EmojiPanelLayout emojiLayout, int px, int py)
    {
        int localX = px - emojiLayout.startX;
        int localY = py + _emojiScroll.cmy - layout.innerY;
        if (localX < 0 || localY < 0) return -1;
        int col = localX / EM_CELL;
        int row = localY / EM_CELL;
        if (col < 0 || col >= emojiLayout.cols || row < 0) return -1;
        int idx = row * emojiLayout.cols + col;
        return idx >= 0 && idx < vEmojis.size() ? idx : -1;
    }

    private static int GetItemPanelIndexAt(PlusMenuLayout layout, int px, int py)
    {
        int cell = GameScr.indexSize;
        int cols = GetItemGridCols(layout.itemContentW);
        int startX = layout.itemContentX + 4;
        int startY = layout.itemContentY + 4;
        int localX = px - startX;
        int localY = py + _itemScroll.cmy - startY;
        if (localX < 0 || localY < 0) return -1;
        int col = localX / cell;
        int row = localY / cell;
        if (col < 0 || col >= cols || row < 0) return -1;
        return row * cols + col;
    }

    private static void SetPendingChatItemRef(Item item, string text)
    {
        _pendingChatItemSource = -1;
        _pendingChatItemIndex = -1;
        if (item != null)
        {
            _pendingChatItemSource = GetChatItemSource(item);
            _pendingChatItemIndex = item.indexUI;
        }
        _pendingChatText = text;
    }

    private static bool ConsumePendingChatItemRef(string text, out sbyte source, out int index)
    {
        bool isValid = _pendingChatItemSource >= 0 &&
                       _pendingChatItemIndex >= 0 &&
                       !string.IsNullOrEmpty(_pendingChatText) &&
                       !string.IsNullOrEmpty(text) &&
                       text.IndexOf(_pendingChatText, StringComparison.Ordinal) >= 0;
        source = isValid ? _pendingChatItemSource : (sbyte)(-1);
        index = isValid ? _pendingChatItemIndex : -1;
        _pendingChatItemSource = -1;
        _pendingChatItemIndex = -1;
        _pendingChatText = null;
        return isValid;
    }

    public static bool TryTakePendingChatItemRef(string text, out sbyte source, out int index)
    {
        return ConsumePendingChatItemRef(text, out source, out index);
    }

    public static Item GetChatItemPreview(sbyte source, int index)
    {
        if (index < 0) return null;
        Char me = Char.getMyChar();
        if (me == null) return null;
        Item item = null;
        switch (source)
        {
            case CHAT_ITEM_SOURCE_BAG:
                if (me.arrItemBag != null && index < me.arrItemBag.Length) item = me.arrItemBag[index];
                break;
            case CHAT_ITEM_SOURCE_BOX:
                if (me.arrItemBox != null && index < me.arrItemBox.Length) item = me.arrItemBox[index];
                break;
            case CHAT_ITEM_SOURCE_BODY:
                if (me.arrItemBody != null && index < me.arrItemBody.Length) item = me.arrItemBody[index];
                break;
        }
        return item != null ? item.clone() : null;
    }

    private static sbyte GetChatItemSource(Item item)
    {
        if (item == null) return -1;
        switch (selectedItemTabIdx)
        {
            case 1: return CHAT_ITEM_SOURCE_BOX;
            case 2: return CHAT_ITEM_SOURCE_BODY;
            default: return CHAT_ITEM_SOURCE_BAG;
        }
    }

    private static string FormatChatItemText(Item item)
    {
        if (item == null || item.template == null) return string.Empty;
        if (item.isTypeBody() || item.isTypeMounts() || item.isTypeNgocKham())
        {
            return "<" + item.template.name + (item.upgrade > 0 ? " +" + item.upgrade : string.Empty) + ">";
        }
        return item.isLock
            ? "<" + item.template.name + " (Khóa x" + item.quantity + ")>"
            : "<" + item.template.name + " (x" + item.quantity + ")>";
    }

    private static void OpenChatItemInfo(Item item)
    {
        if (item == null) return;
        Item infoItem = item.clone();
        if (infoItem.expires == 0L) infoItem.expires = -1L;

        GameScr.isMailItemInfo = (_mailPopupSelectedItem != -1 && selectedTabIndex == MAIL_TAB_INDEX && _openMail != null);
        if (GameScr.isMailItemInfo)
        {
            MailPopupLayout layout = GetMailPopupLayout();
            int slotW = MAIL_REWARD_SLOT_W;
            int gap = MAIL_REWARD_SLOT_GAP;
            GameScr.mailItemRectX = layout.claimX + _mailPopupSelectedItem * (slotW + gap);
            GameScr.mailItemRectY = layout.itemsY;
            GameScr.mailItemRectW = slotW;
            GameScr.mailItemRectH = slotW;
        }

        GameScr.gI().updateItemInfo(infoItem.typeUI > 0 ? infoItem.typeUI : 3, infoItem);
    }

    private static void CloseChatItemInfo()
    {
        GameScr.isPaintItemInfo = false;
        GameScr.isMailItemInfo = false;
        GameScr.isViewNext = false;
        GameScr.scrInfo.clear();
        GameCanvas.clearKeyHold();
        GameCanvas.clearKeyPressed();
        // Clear selection highlight so the border disappears when ItemInfo closes.
        selectedItemSlot = -1;
        _mailPopupSelectedItem = -1;
    }

    private static bool HandleItemInfoInput()
    {
        if (!GameScr.isPaintItemInfo) return false;

        Item itemFocus = GameScr.gI().itemFocus;
        if (itemFocus == null || itemFocus.template == null)
        {
            CloseChatItemInfo();
            return true;
        }

        if (!GameScr.isMailItemInfo)
        {
            GameScr.inforW = 220;
            GameScr.inforH = 185;
            GameScr.inforX = GameCanvas.w / 2 - GameScr.inforW / 2;
            GameScr.inforY = GameCanvas.h / 2 - GameScr.inforH / 2;
        }

        bool tapOutside = GameCanvas.isPointerJustRelease &&
                          GameCanvas.isPointerClick &&
                          !GameCanvas.isPointerHoldIn(GameScr.inforX, GameScr.inforY, GameScr.inforW, GameScr.inforH);
        if (tapOutside)
        {
            CloseChatItemInfo();
            ClearPointer();
            return true;
        }

        if (GameCanvas.isPointerHoldIn(GameScr.inforX, GameScr.inforY, GameScr.inforW, GameScr.inforH) ||
            GameScr.scrInfo.pointerIsDowning)
        {
            GameScr.scrInfo.updateKey();
        }
        GameScr.scrInfo.updatecm();
        GameCanvas.clearKeyHold();
        GameCanvas.clearKeyPressed();
        return true;
    }

    public static void resetState()
    {
        VoiceChat.ResetState();
        lastMsgCount        = -1;
        lastSelectedTab     = -1;
        lastProcessedMsgIdx = -1;
        currentBubY         = 0;
        vBubbles.removeAllElements();
        ClosePlusMenu();
        selectedPlusIdx = 0;
        selectedItemTabIdx = 0;
        selectedItemSlot = -1;
        _requestedItemBox = false;
        _pendingChatItemSource = -1;
        _pendingChatItemIndex = -1;
        _pendingChatText = null;
        _pendingAvatarMenuName = null;
        _openMail = null;
        ResetMailPopupPressState();
        _mailPopupSelectedItem = -1;
        _sendCooldownUntil = 0L;
        if (_tf != null)
        {
            _tf.clearTextAndKb(!Main.isPC);
            if (Main.isPC)
            {
                _tf.isFocus = true;
            }
        }
        _contentScroll.clear();
        _mailPopupScroll.clear();
        LoadEmojis();
        Service.gI().requestMailList();

        var me = Char.getMyChar();
        if (me != null) SetCharMeta(me.cName, me.clevel, me.head);
    }

    public static void LoadEmojis()
    {
        if (isLoadedEmojis) return;
        int zoom = mGraphics.zoomLevel;
        int z    = zoom <= 0 ? 1 : zoom;
        try
        {
            string jsonPath = Main.res + "/x" + z + "/hd/icon/data";
            myReader reader;
            try { reader = new myReader(jsonPath); }
            catch { return; }
            if (reader?.buffer == null) return;

            string txt = System.Text.Encoding.UTF8.GetString(mSystem.convetToByte(reader.buffer));
            vEmojis.removeAllElements();
            imgEmojis = new Image[] { GameCanvas.loadImage("/hd/icon/emoji-0") };
            if (imgEmojis[0] == null) return;

            int tileW = int.Parse(ExtractValue(txt, "w"));
            int tileH = int.Parse(ExtractValue(txt, "h"));
            int cols  = imgEmojis[0].w / tileW;
            int pos   = 0;

            while (true)
            {
                int effKeyIdx = txt.IndexOf("\"effect_", pos);
                if (effKeyIdx < 0) break;

                int idStart = effKeyIdx + 8;
                int idEnd   = txt.IndexOf("\"", idStart);
                int id      = int.Parse(txt.Substring(idStart, idEnd - idStart));

                string fpsKey = "\"fps\":";
                int    fpsIdx = txt.IndexOf(fpsKey, idEnd);
                int    fpsVal = 6;
                if (fpsIdx >= 0 && fpsIdx < txt.IndexOf("}", idEnd))
                {
                    int s = fpsIdx + fpsKey.Length;
                    while (s < txt.Length && char.IsWhiteSpace(txt[s])) s++;
                    int e = s;
                    while (e < txt.Length && (char.IsDigit(txt[e]) || txt[e] == '.')) e++;
                    if (e > s) int.TryParse(txt.Substring(s, e - s).Split('.')[0], out fpsVal);
                }

                int      framesStart  = txt.IndexOf("[", idEnd);
                int      framesEnd    = txt.IndexOf("]", framesStart);
                string[] frameIndices = txt.Substring(framesStart + 1, framesEnd - framesStart - 1)
                                           .Split(new char[] { ',', ' ', '\n', '\r' },
                                                  StringSplitOptions.RemoveEmptyEntries);

                EmojiInfo curEmoji = new EmojiInfo
                {
                    id     = id,
                    imgIdx = 0,
                    fps    = (fpsVal > 0 ? (30 / fpsVal) : 5)
                };
                foreach (string fStr in frameIndices)
                {
                    int fIdx = int.Parse(fStr);
                    curEmoji.frames.addElement(new EmojiFrame
                    {
                        x = (fIdx % cols) * tileW / z,
                        y = (fIdx / cols) * tileH / z,
                        w = tileW / z,
                        h = tileH / z,
                    });
                }
                vEmojis.addElement(curEmoji);
                pos = framesEnd;
            }
            isLoadedEmojis = true;
        }
        catch (Exception ex) { UnityEngine.Debug.Log("LoadEmojis: " + ex); }
    }

    public static void ApplyFrameXLLayout()
    {
        int visW = GameCanvas.getVisibleWidth();
        int visH = GameCanvas.getVisibleHeight();
        int cmdY = GameCanvas.getCmdBarY();
        if (GameCanvas.isPortraitUI())
        {
            int pChatW = System.Math.Max(200, visW - 6);
            int pAvailH = System.Math.Max(200, cmdY - 6);
            int pChatH = System.Math.Min(390, pAvailH);
            GameScr.popupW = pChatW;
            GameScr.popupH = pChatH;
            GameScr.popupX = (visW - pChatW) / 2;
            GameScr.popupY = System.Math.Max(3, (cmdY - pChatH) / 2);
            return;
        }
        // Khung XL chuẩn OCD: 430 x 230 px (clamp an toàn theo visW & cmdY/chiều cao khả dụng, chừa chỗ nút đóng bên phải)
        int closePad = 24;
        int maxW = System.Math.Max(280, visW - closePad - 8);
        int chatW = System.Math.Min(430, maxW);
        int availH = System.Math.Max(195, System.Math.Min(visH - 8, cmdY + 12));
        int chatH = System.Math.Min(230, availH);

        GameScr.popupW = chatW;
        GameScr.popupH = chatH;
        GameScr.popupX = System.Math.Max(4, (visW - chatW - closePad / 2) / 2);
        GameScr.popupY = System.Math.Max(4, (visH - chatH) / 2);
    }

    public static void Show(int tabType, ChatTab targetTab = null)
    {
        GameScr gs = GameScr.gI();
        gs.resetButton();
        GameScr.isPaintTinNhan = true;
        gs.isLockKey = true;
        ApplyFrameXLLayout();
        resetState();
        if (tabType == 2 && targetTab != null)
        {
            activePrivateTab = targetTab;
        }
        selectedTabIndex = ResolveSelectedTabIndex(tabType, targetTab);
        lastMsgCount = -1;
        _contentScroll.clear();
        ClearPointer();
        gs.updateCommandForUI();
        gs.right = (gs.center = (gs.left = null));
    }

    private static int ResolveSelectedTabIndex(int tabType, ChatTab targetTab)
    {
        switch (tabType)
        {
            case 5: return 0;
            case 0: return 1;
            case 3: return 2;
            case 4: return 3;
            case 1: return 4;
            case 2: return targetTab != null ? 6 : 5;
            default: return tabType;
        }
    }

    private static string ExtractValue(string json, string key)
    {
        int kIdx = json.IndexOf("\"" + key + "\"");
        if (kIdx < 0) return "";
        int valStart = json.IndexOf(":", kIdx) + 1;
        while (valStart < json.Length &&
               (char.IsWhiteSpace(json[valStart]) || json[valStart] == '"')) valStart++;
        int valEnd = valStart;
        while (valEnd < json.Length &&
               !char.IsWhiteSpace(json[valEnd]) && json[valEnd] != '"' &&
               json[valEnd] != ',' && json[valEnd] != '}' && json[valEnd] != ']') valEnd++;
        return json.Substring(valStart, valEnd - valStart);
    }

    private static MyVector GetPrivateTabs()
    {
        var v = new MyVector();
        for (int i = 0; i < ChatManager.gI().chatTabs.size(); i++)
        {
            var t = (ChatTab)ChatManager.gI().chatTabs.elementAt(i);
            if (t.type == 2) v.addElement(t);
        }
        return v;
    }

    private static ChatTab GetTabByType(int type)
    {
        for (int i = 0; i < ChatManager.gI().chatTabs.size(); i++)
        {
            var t = (ChatTab)ChatManager.gI().chatTabs.elementAt(i);
            if (t.type == type) return t;
        }
        return null;
    }

    private static ChatTab GetCurrentTab()
    {
        int tabType = GetChatTabTypeFromSelectedIndex(selectedTabIndex);
        if (tabType >= 0) return GetTabByType(tabType);
        return selectedTabIndex == 6 ? activePrivateTab : null;
    }

    private static int GetChatTabTypeFromSelectedIndex(int index)
    {
        switch (index)
        {
            case 0: return 5;
            case 1: return 0;
            case 2: return 3;
            case 3: return 4;
            case 4: return 1;
            default: return -1;
        }
    }

    private static bool IsInputBlocked(out string msg)
    {
        msg = null;
        var me = Char.getMyChar();
        if (selectedTabIndex == 0)
            { msg = "! Kênh hiện không thể nhập hãy đổi kênh khác"; return true; }
        if (selectedTabIndex == 5) return true;
        if (selectedTabIndex == MAIL_TAB_INDEX) return true;
        if (selectedTabIndex == 3 && me != null && me.cClanName.Equals(string.Empty))
            { msg = "! Hiện không có gia tộc"; return true; }
        if (selectedTabIndex == 4 && (GameScr.vParty == null || GameScr.vParty.size() == 0))
            { msg = "! Hiện không có nhóm"; return true; }
        if (selectedTabIndex == 2 && me != null)
        {
            if (me.clevel < 10) { msg = "! Yêu cầu đạt cấp độ 10 để phát ngôn"; return true; }
            if (me.luong  < 5)  { msg = "! Yêu cầu có ít nhất 5 lượng";         return true; }
        }
        return false;
    }

// Use StringBuilder and reusable token buffer on the wrap path to cut repeated allocations.
private static void WrapAndAppend(Bubble b, string raw, int wrapW, Item lineItem)
{
    if (!isLoadedEmojis) LoadEmojis();
    mFont font = mFont.tahoma_7_blue;
    raw = StripLegacyChatPrefix(raw);

    if (!b.coordLink.isValid)
    {
        CoordLink coordLink;
        if (TryParseCoordLink(raw, out coordLink)) b.coordLink = coordLink;
    }

    string[] sourceLines = raw.Split('\n');
    for (int lineIndex = 0; lineIndex < sourceLines.Length; lineIndex++)
    {
        string srcLine = sourceLines[lineIndex];
        if (srcLine.Length == 0)
        {
            b.lines.addElement(string.Empty);
            continue;
        }

        var wrappedOut = WrapString(srcLine, font, wrapW, E_SCALE, lineItem);
        for (int i = 0; i < wrappedOut.size(); i++)
            b.lines.addElement(wrappedOut.elementAt(i));
    }
}
}
