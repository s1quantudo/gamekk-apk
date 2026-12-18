using System;
using UnityEngine;

public static partial class TinNhan
{

private static MyVector WrapString(string srcLine, mFont font, int wrapW, int emojiScale, Item lineItem = null)
{
    MyVector outLines = new MyVector();
    System.Text.StringBuilder lineBuilder = new System.Text.StringBuilder(srcLine.Length);
    int currentWidth = 0;
    int tokenIndex = 0;

    while (tokenIndex < srcLine.Length)
    {
        string token = ReadWrapToken(srcLine, ref tokenIndex);
        if (token.Length == 0) continue;

        int tokenWidth = GetTextWidthWithEmoji(token, font, emojiScale, true, lineItem);
        if (IsCoordTextToken(token) && currentWidth + tokenWidth > wrapW && lineBuilder.Length > 0)
        {
            outLines.addElement(lineBuilder.ToString().TrimEnd(' '));
            lineBuilder.Length = 0;
            currentWidth = 0;
        }

        if (tokenWidth > wrapW && lineBuilder.Length == 0)
        {
            System.Collections.Generic.List<string> atoms = TokenizeAtomic(token);
            for (int atomIndex = 0; atomIndex < atoms.Count; atomIndex++)
            {
                string atom = atoms[atomIndex];
                int atomWidth = GetTextWidthWithEmoji(atom, font, emojiScale, true, lineItem);
                if (currentWidth + atomWidth > wrapW && lineBuilder.Length > 0)
                {
                    outLines.addElement(lineBuilder.ToString().TrimEnd(' '));
                    lineBuilder.Length = 0;
                    currentWidth = 0;
                }
                lineBuilder.Append(atom);
                currentWidth += atomWidth;
            }
            continue;
        }

        if (currentWidth + tokenWidth > wrapW && lineBuilder.Length > 0)
        {
            outLines.addElement(lineBuilder.ToString().TrimEnd(' '));
            lineBuilder.Length = 0;
            currentWidth = 0;
        }

        lineBuilder.Append(token);
        currentWidth += tokenWidth;
    }

    if (lineBuilder.Length > 0) outLines.addElement(lineBuilder.ToString().TrimEnd(' '));
    return outLines;
}


private static string ReadWrapToken(string srcLine, ref int idx)
{
    if (idx >= srcLine.Length) return string.Empty;

    if (srcLine[idx] == '<')
    {
        int blockEnd = FindBracketBlockEnd(srcLine, idx);
        if (blockEnd > idx)
        {
            int tokenEnd = blockEnd;
            if (tokenEnd < srcLine.Length && srcLine[tokenEnd] == ' ') tokenEnd++;
            string token = srcLine.Substring(idx, tokenEnd - idx);
            idx = tokenEnd;
            return token;
        }
    }

    int spaceIdx = srcLine.IndexOf(' ', idx);
    int end = spaceIdx >= 0 ? spaceIdx : srcLine.Length;
    bool hasSpace = spaceIdx >= 0;
    string word = srcLine.Substring(idx, end - idx);
    string normalToken = hasSpace ? word + " " : word;
    idx = end + (hasSpace ? 1 : 0);
    return normalToken;
}

private static int FindBracketBlockEnd(string text, int startIdx, string requiredContent = null)
{
    if (string.IsNullOrEmpty(text) || startIdx < 0 || startIdx >= text.Length || text[startIdx] != '<')
        return -1;
    int endIdx = text.IndexOf('>', startIdx + 1);
    if (endIdx <= startIdx) return -1;
    if (requiredContent != null)
    {
        string seg = text.Substring(startIdx, endIdx - startIdx + 1);
        if (!seg.Contains(requiredContent)) return -1;
    }
    return endIdx + 1;
}

private static int FindCoordBlockEnd(string text, int startIdx)
{
    return FindBracketBlockEnd(text, startIdx, " - Khu ");
}

private static System.Collections.Generic.List<string> TokenizeAtomic(string s)
{
    _tokenizeBuffer.Clear();
    int i = 0;
    while (i < s.Length)
    {
        if (s[i] == '#' && i + 1 < s.Length && char.IsDigit(s[i + 1]))
        {
            int j = i + 1;
            while (j < s.Length && char.IsDigit(s[j])) j++;
            _tokenizeBuffer.Add(s.Substring(i, j - i));
            i = j; continue;
        }
        _tokenizeBuffer.Add(s[i].ToString());
        i++;
    }
    return _tokenizeBuffer;
}

private static bool IsCoordTextToken(string token)
{
    return FindCoordBlockEnd(token, 0) == token.TrimEnd(' ').Length;
}

    private static string StripLegacyChatPrefix(string s)
    {
        if (string.IsNullOrEmpty(s)) return string.Empty;
        if (s.StartsWith("c3@")) return "@" + s.Substring(3);
        if (s.StartsWith("c0")) return s.Substring(2);
        return s;
    }

    private static bool ParseHeader(string raw, out string name)
    {
        name = string.Empty;
        if (string.IsNullOrEmpty(raw)) return false;
        string clean = StripLegacyChatPrefix(raw);
        if (string.IsNullOrEmpty(clean) || clean[0] != '@') return false;
        name = clean.Substring(1).Trim();
        if (name.EndsWith(":")) name = name.Substring(0, name.Length - 1).Trim();
        return name.Length > 0;
    }

    // Keep bubble header construction in one place so BuildBubbles only drives the stream state.
    private static Bubble CreateBubbleFromHeader(string cleanHeader)
    {
        Bubble bubble = new Bubble();
        string name = string.Empty;
        if (ParseHeader(cleanHeader, out name))
        {
            bubble.rawName = name;
            CharMeta meta;
            if (_charMeta.TryGetValue(name, out meta))
            {
                bubble.level = meta.level;
                bubble.headPart = meta.headPart;
            }
            else
            {
                Char myChar = Char.getMyChar();
                Char matchedChar = (myChar != null && name.Equals(myChar.cName))
                    ? myChar
                    : FindCharByName(name);
                if (matchedChar != null)
                {
                    bubble.level = matchedChar.clevel;
                    bubble.headPart = matchedChar.head;
                    SetCharMeta(name, matchedChar.clevel, matchedChar.head);
                }
                else
                {
                    bubble.headPart = -1;
                }
            }
        }
        else
        {
            bubble.rawName = cleanHeader.TrimStart('@').TrimEnd(':').Trim();
        }

        string serverAlert = mResources.SERVER_ALERT;
        bool isServerName = !string.IsNullOrEmpty(serverAlert) &&
                            bubble.rawName.Equals(serverAlert, StringComparison.OrdinalIgnoreCase);
        if (isServerName)
        {
            bubble.rawName = string.Empty;
            bubble.isSystemStyle = true;
        }
        else
        {
            bubble.isSystemStyle = selectedTabIndex == 0;
        }

        Char me = Char.getMyChar();
        bubble.isMe = me != null && bubble.rawName.Equals(me.cName, StringComparison.OrdinalIgnoreCase);
        return bubble;
    }

    private static void BuildBubbles(ChatTab tab, int contentPaneW)
    {
        if (tab == null)
        {
            vBubbles.removeAllElements();
            lastProcessedMsgIdx = -1;
            currentBubY = 0;
            return;
        }

        if (lastSelectedTab != selectedTabIndex)
        {
            vBubbles.removeAllElements();
            lastProcessedMsgIdx = -1;
            currentBubY         = 0;
            lastSelectedTab     = selectedTabIndex;
        }

        if (tab.contents.size() <= lastProcessedMsgIdx + 1) return;

        int normalWrapW = contentPaneW - AVATAR_SZ - 15;
        if (normalWrapW < 40) normalWrapW = 40;
        int sysWrapW = contentPaneW - 4; // Tăng độ rộng để sát mép phải nhất có thể
        if (sysWrapW < 40) sysWrapW = 40;

        Bubble cur = null;

        for (int i = lastProcessedMsgIdx + 1; i < tab.contents.size(); i++)
        {
            string raw   = (string)tab.contents.elementAt(i);
            string clean = StripLegacyChatPrefix(raw);
            Item lineItem = tab.getItemAt(i);
            VoiceChatData lineVoice = tab.getVoiceAt(i);

            if (selectedTabIndex == 0 && clean == "@") continue;

            bool isNameLine = (selectedTabIndex != 0) &&
                              !string.IsNullOrEmpty(clean) &&
                              (clean.Length > 0 && clean[0] == '@') && clean.EndsWith(":");

            if (isNameLine)
            {
                // If it's a name line and it's the very last line in the tab, 
                // wait for the content lines before creating a bubble.
                if (i == tab.contents.size() - 1) break;

                if (cur != null) FlushBubble(cur);
                cur = CreateBubbleFromHeader(clean);
            }
            else
            {
                if (cur == null)
                    cur = new Bubble { rawName = "", isMe = false, isSystemStyle = true };
                if (lineItem != null && cur.chatItem == null)
                    cur.chatItem = lineItem.clone();
                if (lineVoice != null && cur.voice == null)
                    cur.voice = lineVoice;

                bool noAvatar = cur.isSystemStyle || string.IsNullOrEmpty(cur.rawName);
                int  wrapW    = noAvatar ? sysWrapW : normalWrapW;
                if (lineVoice != null)
                    cur.lines.addElement(clean);
                else
                    WrapAndAppend(cur, raw, wrapW, lineItem);
            }
            lastProcessedMsgIdx = i;
        }

        if (cur != null) FlushBubble(cur);
    }

    public static MyVector ParseToParts(string text, mFont font, int emojiScale, bool useCoordColor = true, Item chatItem = null)
    {
        var result = new MyVector();
        if (string.IsNullOrEmpty(text)) return result;

        string itemToken = FormatChatItemText(chatItem);
        int i = 0, lastPos = 0;
        while (i < text.Length)
        {
            if (i == 0 && text.StartsWith("@"))
            {
                int spaceIdx = text.IndexOf(' ', i);
                int tagLen = spaceIdx > i ? spaceIdx - i : text.Length - i;
                if (tagLen > 1)
                {
                    string tagStr = text.Substring(i, tagLen);
                    result.addElement(new MessagePart { type = PartType.Mention, text = tagStr, font = mFont.tahoma_7_brown1, w = mFont.tahoma_7_brown1.getWidth(tagStr) });
                    i += tagLen;
                    lastPos = i;
                    continue;
                }
            }

            if (!string.IsNullOrEmpty(itemToken) &&
                i + itemToken.Length <= text.Length &&
                string.CompareOrdinal(text, i, itemToken, 0, itemToken.Length) == 0)
            {
                if (i > lastPos)
                {
                    string seg = text.Substring(lastPos, i - lastPos);
                    result.addElement(new MessagePart
                        { type = PartType.Text, text = seg, font = font, w = font.getWidth(seg) });
                }

                int iconW = (chatItem != null && chatItem.template != null) ? 21 : 0;
                result.addElement(new MessagePart
                {
                    type = PartType.Text,
                    text = itemToken,
                    font = mFont.tahoma_7_red,
                    w = mFont.tahoma_7_red.getWidth(itemToken) + iconW
                });
                i += itemToken.Length;
                lastPos = i;
                continue;
            }

            if (text[i] == '<')
            {
                int coordEnd = FindCoordBlockEnd(text, i);
                if (coordEnd > i)
                {
                    if (i > lastPos)
                    {
                        string seg = text.Substring(lastPos, i - lastPos);
                        result.addElement(new MessagePart
                            { type = PartType.Text, text = seg, font = font, w = font.getWidth(seg) });
                    }

                    string coordSeg = text.Substring(i, coordEnd - i);
                    mFont coordFont = useCoordColor ? mFont.tahoma_7_green2 : font;
                    result.addElement(new MessagePart
                    {
                        type = PartType.Text,
                        text = coordSeg,
                        font = coordFont,
                        w = coordFont.getWidth(coordSeg)
                    });
                    i = coordEnd;
                    lastPos = i;
                    continue;
                }
            }
            if (text[i] == '#' && i + 1 < text.Length && char.IsDigit(text[i + 1]))
            {
                if (i > lastPos)
                {
                    string seg = text.Substring(lastPos, i - lastPos);
                    result.addElement(new MessagePart
                        { type = PartType.Text, text = seg, font = font, w = font.getWidth(seg) });
                    lastPos = i;
                }

                int start = i + 1, j = start;
                while (j < text.Length && char.IsDigit(text[j])) j++;
                int id = int.Parse(text.Substring(start, j - start));

                EmojiInfo em = FindEmoji(id);
                int unitW = (em != null) ? (emojiScale / 2 + 1) : font.getWidth("#" + id);
                result.addElement(new MessagePart
                {
                    type  = PartType.Emoji,
                    emoji = em,
                    text  = (em == null) ? ("#" + id) : null,
                    w     = unitW,
                    font  = font
                });
                i = j; lastPos = i;
            }
            else i++;
        }

        if (lastPos < text.Length)
        {
            string seg = text.Substring(lastPos);
            result.addElement(new MessagePart
                { type = PartType.Text, text = seg, font = font, w = font.getWidth(seg) });
        }
        return result;
    }

    public static int GetTextWidthWithEmoji(string text, mFont font, int emojiScale, bool useCoordColor = true, Item chatItem = null)
    {
        if (string.IsNullOrEmpty(text)) return 0;
        MyVector parts  = ParseToParts(text, font, emojiScale, useCoordColor, chatItem);
        int      totalW = 0;
        for (int i = 0; i < parts.size(); i++)
            totalW += ((MessagePart)parts.elementAt(i)).w;
        return totalW;
    }

    public static void DrawTextWithEmoji(mGraphics g, string text, int x, int y,
                                          int align, mFont font, int emojiScale, bool useCoordColor = true, Item chatItem = null, bool iconFirst = true)
    {
        if (string.IsNullOrEmpty(text)) return;
        MyVector parts  = ParseToParts(text, font, emojiScale, useCoordColor, chatItem);
        int      totalW = 0;
        for (int i = 0; i < parts.size(); i++)
            totalW += ((MessagePart)parts.elementAt(i)).w;

        int curX = x;
        if (align == mFont.CENTER) curX -= totalW / 2;
        else if (align == mFont.RIGHT) curX -= totalW;

        string itemToken = FormatChatItemText(chatItem);
        for (int i = 0; i < parts.size(); i++)
        {
            MessagePart p = (MessagePart)parts.elementAt(i);
            if (p.type == PartType.Emoji)
            {
                var em = p.emoji;
                if (em != null && imgEmojis != null && em.imgIdx >= 0 &&
                    em.imgIdx < imgEmojis.Length && imgEmojis[em.imgIdx] != null &&
                    em.frames.size() > 0)
                {
                    int fIdx = (int)((GameCanvas.gameTick / em.fps) % em.frames.size());
                    var f    = (EmojiFrame)em.frames.elementAt(fIdx);
                    int dw   = emojiScale / 2;
                    int dh   = emojiScale / 2;
                    g.drawRegion(imgEmojis[em.imgIdx], f.x, f.y, f.w, f.h, 0,
                        curX + dw / 2 + 1, y + font.getHeight() / 2 + 1,
                        mGraphics.VCENTER | mGraphics.HCENTER, dw, dh);
                }
                else if (p.text != null)
                {
                    font.drawString(g, p.text, curX, y, 0);
                }
            }
            else if (!string.IsNullOrEmpty(itemToken) && p.text == itemToken && p.font == mFont.tahoma_7_red)
            {
                // Item token: draw icon + text based on iconFirst
                bool hasIcon = chatItem != null && chatItem.template != null;
                if (hasIcon && iconFirst)
                {
                    SmallImage.drawSmallImageNew(g, chatItem.template.iconID, curX + 1, y + font.getHeight() / 2, 0, mGraphics.LEFT | mGraphics.VCENTER, 0);
                    curX += 21;
                }
                mFont.tahoma_7_red.drawString(g, itemToken, curX, y, 0);
                curX += mFont.tahoma_7_red.getWidth(itemToken);
                if (hasIcon && !iconFirst)
                {
                    SmallImage.drawSmallImageNew(g, chatItem.template.iconID, curX + 3, y + font.getHeight() / 2, 0, mGraphics.LEFT | mGraphics.VCENTER, 0);
                    curX += 21;
                }
                continue; // skip curX += p.w at the bottom
            }
            else
            {
                p.font.drawString(g, p.text, curX, y, 0);
            }
            curX += p.w;
        }
    }

    public static string[] SplitWithEmoji(string src, mFont font, int lineWidth, int emojiScale)
    {
        if (string.IsNullOrEmpty(src)) return new string[] { string.Empty };
        if (font == null) font = mFont.tahoma_7;
        if (lineWidth <= 0) return new string[] { src };

        MyVector outLines = new MyVector();
        string[] rawLines = Res.split(src, "\n", 0);

        for (int li = 0; li < rawLines.Length; li++)
        {
            string lineSrc = rawLines[li] ?? string.Empty;
            if (lineSrc.Length == 0)
            {
                outLines.addElement(string.Empty);
                continue;
            }

            var wrapped = WrapString(lineSrc, font, lineWidth, emojiScale);
            for (int i = 0; i < wrapped.size(); i++)
                outLines.addElement(wrapped.elementAt(i));
        }

        string[] result = new string[outLines.size()];
        for (int i = 0; i < outLines.size(); i++)
        {
            result[i] = (string)outLines.elementAt(i);
        }
        return result;
    }

    private static void FlushBubble(Bubble b)
    {
        if (b.lines.size() == 0) return;
        b.yLine = currentBubY;
        UpdateBubblePos(b);
        currentBubY += b.h + (b.isSystemStyle ? GAP_SYS : GAP_CHAT);
        vBubbles.addElement(b);
    }

    private static void UpdateBubblePos(Bubble b)
    {
        mFont fnt  = mFont.tahoma_7_blue;
        int   maxW = 2;
        for (int i = 0; i < b.lines.size(); i++)
        {
            string line = (string)b.lines.elementAt(i);
            int    lw   = GetTextWidthWithEmoji(line, fnt, E_SCALE, true, b.chatItem);
            if (lw > maxW) maxW = lw;
        }
        if (b.voice != null)
        {
            maxW = System.Math.Max(maxW + VoiceChat.SPEAKER_GAP + VoiceChat.SPEAKER_VISUAL_W,
                VoiceChat.BUBBLE_MIN_CONTENT_W);
        }
        bool noNameStyle = b.isSystemStyle || string.IsNullOrEmpty(b.rawName);
        b.bubW = maxW + (noNameStyle ? 0 : (PAD_X_TAIL + PAD_X_FLAT));
        if (!noNameStyle && b.bubW < 15) b.bubW = 15;
        b.bubH = b.lines.size() * LINE_H + (noNameStyle ? 0 : PAD_Y * 2);
        if (!noNameStyle && b.lines.size() == 1) b.bubH = 20;

        int nameH = (b.isSystemStyle || string.IsNullOrEmpty(b.rawName)) ? 0 : NAME_H;
        b.w = b.bubW;
        b.h = nameH + b.bubH;
    }

    private static int GetBubbleX(Bubble b, int x, int w)
    {
        const int bXGap    = 1;

        if (b.isSystemStyle) return x + 4;

        if (b.isMe)
        {
            int bX = x + w - AVATAR_PAD_X - AVATAR_SZ - bXGap - b.bubW;
            return (bX < x + 2) ? (x + 2) : bX;
        }

        return x + AVATAR_PAD_X + AVATAR_SZ + bXGap;
    }

    private static void Draw9Slice(mGraphics g, int bX, int bY, int bW, int bH, bool isMe)
    {
        if (imgChatBubble == null) return;
        int imgW = mGraphics.getImageWidth(imgChatBubble);
        int imgH = mGraphics.getImageHeight(imgChatBubble);
        int sL   = (int)(imgW * SLICE_L), sR = (int)(imgW * SLICE_R), sMW = imgW - sL - sR;
        int sT   = (int)(imgH * SLICE_T), sB = (int)(imgH * SLICE_B), sMH = imgH - sT - sB;
        int dL   = sL, dR = sR, dMW = bW - dL - dR;
        int dT   = sT, dB = sB, dMH = bH - dT - dB;
        int trans = isMe ? 0 : mGraphics.TRANS_MIRROR;
        int xL    = isMe ? bX : (bX + bW - dL);
        int xR    = isMe ? (bX + bW - dR) : bX;
        int xM    = isMe ? (bX + dL) : (bX + dR);
        int y0    = bY, y1 = bY + dT, y2 = bY + bH - dB;

        g.drawRegion(imgChatBubble, 0,       0,      sL, sT, trans, xL, y0, 0);
        g.drawRegion(imgChatBubble, sL + sMW, 0,      sR, sT, trans, xR, y0, 0);
        g.drawRegion(imgChatBubble, 0,       sT+sMH, sL, sB, trans, xL, y2, 0);
        g.drawRegion(imgChatBubble, sL + sMW, sT+sMH, sR, sB, trans, xR, y2, 0);

        for (int dx = 0; dx < dMW; dx += sMW)
        {
            int rw = System.Math.Min(sMW, dMW - dx);
            int tx = xM + (isMe ? dx : (dMW - dx - rw));
            g.drawRegion(imgChatBubble, sL, 0,       rw, sT, trans, tx, y0, 0);
            g.drawRegion(imgChatBubble, sL, sT + sMH, rw, sB, trans, tx, y2, 0);
            for (int dy = 0; dy < dMH; dy += sMH)
            {
                int rh = System.Math.Min(sMH, dMH - dy);
                g.drawRegion(imgChatBubble, sL, sT, rw, rh, trans, tx, y1 + dy, 0);
            }
        }
        for (int dy = 0; dy < dMH; dy += sMH)
        {
            int rh = System.Math.Min(sMH, dMH - dy);
            g.drawRegion(imgChatBubble, 0,       sT, sL, rh, trans, xL, y1 + dy, 0);
            g.drawRegion(imgChatBubble, sL + sMW, sT, sR, rh, trans, xR, y1 + dy, 0);
        }
    }

    private static void ClearPointer()
    {
        GameCanvas.isPointerDown        = false;
        GameCanvas.isPointerClick       = false;
        GameCanvas.isPointerJustRelease = false;
    }

    private static void ConsumeClick()
    {
        GameCanvas.isPointerClick       = false;
        GameCanvas.isPointerJustRelease = false;
    }

    private static bool HandleMailPopupInput()
    {
        if (_openMail == null) return false;

        MailPopupLayout layout = GetMailPopupLayout();
        int totalH = GetMailPopupBodyContentHeight(layout);
        _mailPopupScroll.setStyle(totalH, 1, layout.bodyX, layout.bodyY, layout.bodyW, layout.bodyH, true, 1);
        if (GameCanvas.isPointerHoldIn(layout.bodyX, layout.bodyY, layout.bodyW, layout.bodyH) || _mailPopupScroll.pointerIsDowning)
        {
            _mailPopupScroll.updateKey();
        }
        _mailPopupScroll.updatecm();

        bool canClaim = _openMail.hasAttachment && !_openMail.claimed && !_openMail.attachmentReceived;
        int pointerX = GameCanvas.px;
        int pointerY = GameCanvas.py;
        bool isRelease = GameCanvas.isPointerJustRelease;
        BlockUnderlyingScrollInput();

        if (GameCanvas.isPointerDown)
        {
            _mailPopupClaimDown = canClaim && IsPointInRect(pointerX, pointerY, layout.claimX, layout.btnY, layout.btnW, layout.btnH);
            _mailPopupCloseDown = IsPointInRect(pointerX, pointerY, layout.closeX, layout.btnY, layout.btnW, layout.btnH);
            _mailPopupItemDown = GetMailPopupItemIndexAt(layout, pointerX, pointerY);
            return true;
        }

        if (isRelease)
        {
            if (!IsPointInRect(pointerX, pointerY, layout.x, layout.y, layout.w, layout.h))
            {
                _openMail = null;
                ResetMailPopupPressState();
                _mailPopupSelectedItem = -1;
                ConsumeClick();
                return true;
            }
            if (_mailPopupClaimDown && canClaim && IsPointInRect(pointerX, pointerY, layout.claimX, layout.btnY, layout.btnW, layout.btnH))
            {
                Service.gI().requestMailClaim(_openMail.id);
                JumpToNextUnclaimedMail();
                _mailPopupSelectedItem = -1;
                ResetMailPopupPressState();
                ConsumeClick();
                return true;
            }
            if (_mailPopupCloseDown && IsPointInRect(pointerX, pointerY, layout.closeX, layout.btnY, layout.btnW, layout.btnH))
            {
                bool needsConfirm = _openMail.hasAttachment && !_openMail.claimed && !_openMail.attachmentReceived;
                if (needsConfirm)
                {
                    Command yes = new Command("Xóa", _mailListener, CMD_DELETE_MAIL, _openMail.id);
                    Command no = new Command("Hủy", GameCanvas.instance, 8882, null);
                    GameCanvas.msgdlg.setInfo("Bạn có chắc muốn xóa thư này?", yes, null, no);
                    GameCanvas.msgdlg.show();
                }
                else
                {
                    Service.gI().requestMailDelete(_openMail.id);
                    _openMail = null;
                }
                ResetMailPopupPressState();
                ConsumeClick();
                return true;
            }

            Item mailItem = GetMailPopupItemAt(layout, _mailPopupItemDown, pointerX, pointerY);
            if (mailItem != null)
            {
                _mailPopupSelectedItem = _mailPopupItemDown;
                OpenChatItemInfo(mailItem);
            }
            ResetMailPopupPressState();
            ConsumeClick();
            return true;
        }

        return true;
    }

    private static void BlockUnderlyingScrollInput()
    {
        _contentScroll.pointerIsDowning = false;
        _emojiScroll.pointerIsDowning = false;
        _itemScroll.pointerIsDowning = false;
        ResetContentScrollDragGate();
    }

    private static void ResetMailPopupPressState()
    {
        _mailPopupClaimDown = false;
        _mailPopupCloseDown = false;
        _mailPopupItemDown = -1;
    }

    private static bool IsPointInRect(int px, int py, int x, int y, int w, int h)
    {
        return px >= x && px < x + w && py >= y && py < y + h;
    }

    private static void ResetContentScrollDragGate()
    {
        _contentScrollDragTracking = false;
        _contentScrollDragActive = false;
        _contentScrollDragStartX = 0;
        _contentScrollDragStartY = 0;
    }

    private static bool ShouldUpdateContentScrollInput(ContentPaneLayout cp)
    {
        if (_contentScroll.pointerIsDowning)
        {
            _contentScrollDragActive = true;
            return true;
        }

        if (!GameCanvas.isPointerDown)
        {
            ResetContentScrollDragGate();
            return false;
        }

        if (!GameCanvas.isPointerHoldIn(cp.x, cp.y, cp.w, cp.h))
        {
            ResetContentScrollDragGate();
            return false;
        }

        if (!_contentScrollDragTracking)
        {
            _contentScrollDragTracking = true;
            _contentScrollDragActive = false;
            _contentScrollDragStartX = GameCanvas.px;
            _contentScrollDragStartY = GameCanvas.py;
            return false;
        }

        int dx = Res.abs(GameCanvas.px - _contentScrollDragStartX);
        int dy = Res.abs(GameCanvas.py - _contentScrollDragStartY);
        if (!_contentScrollDragActive)
        {
            if (dy < CONTENT_SCROLL_START_THRESHOLD || dy <= dx)
                return false;
            _contentScrollDragActive = true;
        }
        return true;
    }

    private static bool IsContentTapRelease()
    {
        if (_contentScrollDragActive || _contentScroll.pointerIsDowning) return false;
        if (!_contentScrollDragTracking) return true;
        int dx = Res.abs(GameCanvas.px - _contentScrollDragStartX);
        int dy = Res.abs(GameCanvas.py - _contentScrollDragStartY);
        return dx < CONTENT_SCROLL_START_THRESHOLD && dy < CONTENT_SCROLL_START_THRESHOLD;
    }

    private static void UpdateBubblesIfNeeded(ContentPaneLayout cp)
    {
        var tab = GetCurrentTab();
        if (tab == null) return;
        bool hadNewMsgs = (lastMsgCount == -1 ||
                           lastSelectedTab != selectedTabIndex ||
                           tab.contents.size() != lastMsgCount ||
                           tab.lastMessageTime != lastTabMsgTime);
        if (hadNewMsgs)
        {
            // If the size didn't increase linearly, or we switch tabs, 
            // the list might have shifted (clear/wrap-around). Force a full rebuild.
            if (lastSelectedTab != selectedTabIndex || tab.contents.size() <= lastMsgCount)
            {
                vBubbles.removeAllElements();
                lastProcessedMsgIdx = -1;
                currentBubY = 0;
            }

            bool wasAtBottom = (_contentScroll.cmy >= _contentScroll.cmyLim - 5) || (_contentScroll.cmyLim <= 0);
            BuildBubbles(tab, cp.w);
            lastMsgCount = tab.contents.size();
            lastTabMsgTime = tab.lastMessageTime;
            _contentScroll.setStyle(currentBubY + 32, 1, cp.x, cp.y, cp.w, cp.h, true, 1);
            if (wasAtBottom) _contentScroll.cmtoY = _contentScroll.cmyLim;
        }
    }

    public static void updateKey()
    {
        if (!GameScr.isPaintTinNhan) return;
        EnsureTf();
        VoiceChat.UpdatePlayback();

        if (TryOpenPendingAvatarMenu()) return;

        PlusMenuLayout plusLayout = GetPlusMenuLayout();
        FooterLayout footerLayout = GetFooterLayout();
        ContentPaneLayout cpLayout = GetContentPaneLayout();

        if (GameCanvas.keyPressedz[13])
        {
            GameCanvas.keyPressedz[13] = false;
            if (_openMail != null)
            {
                _openMail = null;
                ResetMailPopupPressState();
                return;
            }
            GameScr.gI().resetButton();
            ClearPointer();
            return;
        }

        if (_openMail == null)
        {
            bool holdClose = Paint.isHoldCloseButtonX(GameScr.popupX, GameScr.popupY, GameScr.popupW);
            isPointerDownClose = GameCanvas.isPointerDown && holdClose;
            if (holdClose && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
            {
                Sound.play(Sound.MBClick, 0.5f);
                GameScr.gI().resetButton();
                ClearPointer();
                return;
            }
        }
        else
        {
            isPointerDownClose = false;
        }

        if (HandleItemInfoInput()) return;
        if (HandleMailPopupInput()) return;
        if (HandleMailFooterInput()) return;
        if (HandlePrivateFooterInput()) return;

        // --- Footer buttons (always active regardless of plus menu) ---
        bool isBlock = IsInputBlocked(out _);
        bool isSendCooldown = !VoiceChat.isMode && IsSendOnCooldown();
        _micDown = _sendDown = _plusDown = false;
        if (!isBlock)
        {
            bool isVoiceInputHandled = VoiceChat.HandleHoldInput(footerLayout.sendX, footerLayout.inputY, footerLayout.sendW, footerLayout.inputH);
            if (isVoiceInputHandled)
            {
                VoiceChat.UpdateRecordingState();
                _contentScroll.updatecm();
                UpdateBubblesIfNeeded(cpLayout);
                return;
            }

            if (GameCanvas.isPointerDown)
            {
                if (GameCanvas.isPointerHoldIn(footerLayout.micX, footerLayout.footerTop + 6, footerLayout.micW, 26)) _micDown = true;
                if (!isSendCooldown && GameCanvas.isPointerHoldIn(footerLayout.sendX, footerLayout.inputY, footerLayout.sendW, footerLayout.inputH)) _sendDown = true;
                if (GameCanvas.isPointerHoldIn(footerLayout.plusX, footerLayout.inputY, footerLayout.inputH, footerLayout.inputH)) _plusDown = true;
            }

            if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
            {
                if (GameCanvas.isPointerHoldIn(footerLayout.micX, footerLayout.footerTop + 6, footerLayout.micW, 26))
                {
                    VoiceChat.ToggleMode(_tf);
                    ClearPointer(); return;
                }
                if (!VoiceChat.isMode && GameCanvas.isPointerHoldIn(footerLayout.sendX, footerLayout.inputY, footerLayout.sendW, footerLayout.inputH))
                {
                    if (isSendCooldown)
                    {
                        ClearPointer(); return;
                    }
                    TrySendMessage(); ClearPointer(); return;
                }
                if (GameCanvas.isPointerHoldIn(footerLayout.plusX, footerLayout.inputY, footerLayout.inputH, footerLayout.inputH))
                {
                    if (VoiceChat.isMode)
                    {
                        VoiceChat.ExitMode(_tf);
                    }

                    if (isShowPlusMenu) ClosePlusMenu();
                    else
                    {
                        RecreatePlusScrolls();
                        isShowPlusMenu = true;
                    }
                    ClearPointer(); return;
                }
            }

            if (!VoiceChat.isMode)
            {
                _tf.x      = footerLayout.micX + footerLayout.micW + 8;
                _tf.y      = footerLayout.inputY;
                _tf.width  = footerLayout.plusX - 4 - _tf.x;
                _tf.height = footerLayout.inputH;
                if (!isShowPlusMenu) _tf.update();
                if (Main.isPC && !isShowPlusMenu && (GameCanvas.keyPressedz[5] || GameCanvas.keyPressedz[12]))
                {
                    GameCanvas.keyPressedz[5] = false;
                    GameCanvas.keyPressedz[12] = false;
                    if (!isSendCooldown)
                    {
                        TrySendMessage();
                    }
                    return;
                }
                if (GameCanvas.keyAsciiPress != 0)
                {
                    _tf.keyPressed(GameCanvas.keyAsciiPress);
                    GameCanvas.keyAsciiPress = 0;
                    return;
                }
            }
        }

        VoiceChat.UpdateRecordingState();

        // --- Plus menu handling (blocks all content scroll when open) ---
        if (isShowPlusMenu)
        {
            if (selectedPlusIdx < 0 || selectedPlusIdx > 2) selectedPlusIdx = 0;
            if (selectedPlusIdx == 0)
            {
                if (UpdateEmojiPanel(plusLayout))
                {
                    ClearPointer();
                    return;
                }
            }
            else if (selectedPlusIdx == 1)
            {
                UpdateItemPanel(plusLayout);
            }

            if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
            {
                if (GameCanvas.isPointerHoldIn(plusLayout.gridX, plusLayout.innerY, plusLayout.gridSide, plusLayout.emVisH))
                {
                    int idx = GetPlusGridIndexAt(plusLayout, GameCanvas.px, GameCanvas.py);
                    if (idx >= 0)
                    {
                        SelectPlusTab(idx);
                        if (selectedPlusIdx == 2)
                        {
                            Char me = Char.getMyChar();
                            if (me != null)
                            {
                                string mapName = TileMap.mapName;
                                int zoneId = TileMap.zoneID;
                                int cx = me.cx;
                                int cy = me.cy;
                                string coordMsg = "<" + mapName + " - Khu " + zoneId + ": " + cx + "," + cy + "> ta đang ở đây!";
                                _tf.setText(coordMsg);
                            }
                        }
                    }
                    ClearPointer();
                    return;
                }
                else if (GameCanvas.isPointerHoldIn(plusLayout.menuX, plusLayout.menuY, plusLayout.menuW, plusLayout.menuH))
                {
                    if (IsPointerInPlusDetailArea(plusLayout)) return;
                    // Click inside plus menu but not on grid - consume
                    ClearPointer();
                    return;
                }
                else
                {
                    ClosePlusMenu();
                    ClearPointer();
                    return;
                }
            }

            // Plus menu is open: still update content scroll animation but block input
            _contentScroll.updatecm();

            UpdateBubblesIfNeeded(cpLayout);

            // Block fall-through to content scroll - do NOT call ClearPointer() here;
            // doing so would set isPointerDown=false every frame and break ongoing
            // scroll drags inside the emoji/item panels.
            return;
        }

        // --- Normal flow (plus menu closed) ---
        bool portTin = GameCanvas.isPortraitUI();
        int tabPaneW = 82;
        int numTabs, tabTopY, tabH;
        GetLeftTabLayout(out numTabs, out tabTopY, out tabH);

        if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
        {
            for (int i = 0; i < numTabs; i++)
            {
                int bx, by, bw, bh;
                if (portTin)
                {
                    GetPortraitChannelTabRect(i, numTabs, out bx, out by, out bw, out bh);
                }
                else
                {
                    bx = GameScr.popupX + 4;
                    by = tabTopY + i * tabH + 1;
                    bw = tabPaneW - 8;
                    bh = tabH - 3;
                }
                if (GameCanvas.isPointerHoldIn(bx, by, bw, bh))
                {
                    if (selectedTabIndex != i)
                    {
                        selectedTabIndex = i;
                        lastMsgCount     = -1;
                        _contentScroll.clear();
                        ResetContentScrollDragGate();
                        ClearPointer();
                        return;
                    }
                    ClearPointer(); return;
                }
            }

            int mailX, mailY, mailW, mailH;
            GetMailButtonLayout(out mailX, out mailY, out mailW, out mailH);
            if (GameCanvas.isPointerHoldIn(mailX - 4, mailY - 4, mailW + 8, mailH + 8))
            {
                if (selectedTabIndex != MAIL_TAB_INDEX)
                {
                    selectedTabIndex = MAIL_TAB_INDEX;
                    lastMsgCount     = -1;
                    _contentScroll.clear();
                    Service.gI().requestMailList();
                    ResetContentScrollDragGate();
                }
                ClearPointer();
                return;
            }
        }

        if (selectedTabIndex == 5)
        {
            var privateTabs = GetPrivateTabs();
            int nItems      = privateTabs.size();
            int totalH      = 12 + nItems * PRIVATE_ROW_H + 20;
            _contentScroll.setStyle(nItems, PRIVATE_ROW_H, cpLayout.x, cpLayout.y, cpLayout.w, cpLayout.h, true, 1);
            _contentScroll.cmyLim = Math.Max(0, totalH - cpLayout.h);
        }
        else if (selectedTabIndex == MAIL_TAB_INDEX)
        {
            MyVector mails = TinNhanMail.GetMails();
            int nItems = mails.size();
            int totalH = 12 + nItems * MAIL_ROW_H + 20;
            _contentScroll.setStyle(nItems, MAIL_ROW_H, cpLayout.x, cpLayout.y, cpLayout.w, cpLayout.h, true, 1);
            _contentScroll.cmyLim = Math.Max(0, totalH - cpLayout.h);
        }
        else
        {
            _contentScroll.setStyle(currentBubY + 32, 1, cpLayout.x, cpLayout.y, cpLayout.w, cpLayout.h, true, 1);
        }

        bool isPointerClick       = GameCanvas.isPointerClick;
        bool isPointerJustRelease = GameCanvas.isPointerJustRelease;

        if ((selectedTabIndex <= 4 || selectedTabIndex == 6) &&
            UpdateMessageClicks(cpLayout.x, cpLayout.y, cpLayout.w, cpLayout.h, isPointerClick, isPointerJustRelease))
        {
            return;
        }

        // Content scroll - only when plus menu is closed
        if (ShouldUpdateContentScrollInput(cpLayout))
        {
            _contentScroll.updateKey();
        }
        _contentScroll.updatecm();

        if (selectedTabIndex == 5)
        {
            var privateTabs = GetPrivateTabs();
            // Block any click within the private message list area that falls into the footer
            PrivateFooterLayout fLayout = GetPrivateFooterLayout();
            bool isClickInFooter = GameCanvas.isPointerHoldIn(GameScr.popupX, fLayout.y, GameScr.popupW, GameCanvas.h - fLayout.y);

            if (!isClickInFooter && isPointerClick && isPointerJustRelease && IsContentTapRelease() &&
                GameCanvas.isPointerHoldIn(cpLayout.x, cpLayout.y, cpLayout.w, cpLayout.h))
            {
                int row = (GameCanvas.py + _contentScroll.cmy - cpLayout.y - 12) / PRIVATE_ROW_H;
                if (row >= 0 && row < privateTabs.size())
                {
                    activePrivateTab = (ChatTab)privateTabs.elementAt(row);
                    selectedTabIndex = 6;
                    lastMsgCount     = -1;
                    _contentScroll.clear();
                    ResetContentScrollDragGate();
                    ClearPointer(); return;
                }
            }
        }
        else if (selectedTabIndex == MAIL_TAB_INDEX)
        {
            MyVector mails = TinNhanMail.GetMails();
            // Block any click within the mail list area that falls into the footer
            PrivateFooterLayout fLayout = GetPrivateFooterLayout();
            bool isClickInFooter = GameCanvas.isPointerHoldIn(GameScr.popupX, fLayout.y, GameScr.popupW, GameCanvas.h - fLayout.y);

            if (!isClickInFooter && isPointerClick && isPointerJustRelease && IsContentTapRelease() &&
                GameCanvas.isPointerHoldIn(cpLayout.x, cpLayout.y, cpLayout.w, cpLayout.h))
            {
                int relY = GameCanvas.py + _contentScroll.cmy - cpLayout.y - 12;
                if (relY >= 0)
                {
                    int row = relY / MAIL_ROW_H;
                    if (row >= 0 && row < mails.size())
                    {
                        TinNhanMail.MailData mail = (TinNhanMail.MailData)mails.elementAt(row);
                        if (mail != null)
                        {
                            Service.gI().requestMailOpen(mail.id);
                            _openMail = mail;
                            _mailPopupSelectedItem = -1;
                            _mailPopupScroll.clear();
                            ClosePlusMenu();
                        }
                        ClearPointer();
                        return;
                    }
                }
            }
        }
        else
        {
            UpdateBubblesIfNeeded(cpLayout);
        }

        if ((selectedTabIndex <= 4 || selectedTabIndex == 6) &&
            UpdateAvatarClicks(cpLayout.x, cpLayout.y, cpLayout.w, cpLayout.h, isPointerClick, isPointerJustRelease))
        {
            return;
        }

        // Chỉ xử lý "thả tay" khi không còn nhấn. Nếu isPointerJustRelease còn sót từ lần trước
        // trong khi isPointerDown=true (pointerPressed không xóa cờ), đoạn này gọi ClearPointer
        // và tắt isPointerDown ngay frame chạm - làm "Nhấn nói" bị nhả tay giả.
        if (!GameCanvas.isPointerDown && GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
        {
            if (!GameCanvas.isPointerHoldIn(
                    GameScr.popupX, GameScr.popupY, GameScr.popupW, GameScr.popupH))
                GameScr.gI().resetButton();
            ClearPointer();
        }
    }

    private static void TrySendMessage()
    {
        if (IsSendOnCooldown()) return;
        if (_tf == null) return;
        string txt = (_tf.getText() ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(txt)) return;
        string target = GetSendTarget();

        _tf.clearTextAndKb(!Main.isPC);
        if (Main.isPC)
        {
            _tf.isFocus = true;
        }

        var me = Char.getMyChar();
        if (me != null && IsTrackedChatTarget(target))
        {
            SetCharMeta(me.cName, me.clevel, me.head);
        }

        GameScr.gI().onChatFromMe(txt, target);
        lastMsgCount = -1;
        _sendCooldownUntil = mSystem.currentTimeMillis() + SEND_COOLDOWN_MS;
    }

    private static bool IsSendOnCooldown()
    {
        return GetSendCooldownRemaining() > 0;
    }

    // Keep one cooldown source of truth and optionally expose rounded seconds for UI.
    private static long GetSendCooldownRemaining(bool roundToSeconds = false)
    {
        long remaining = _sendCooldownUntil - mSystem.currentTimeMillis();
        if (remaining <= 0) return 0;
        return roundToSeconds ? ((remaining + 999) / 1000) : remaining;
    }

    private static int GetSendCooldownRemainingSeconds()
    {
        return (int)GetSendCooldownRemaining(true);
    }

    public static void StartSendCooldown()
    {
        _sendCooldownUntil = mSystem.currentTimeMillis() + SEND_COOLDOWN_MS;
    }

    public static void InvalidateMessageCache()
    {
        lastMsgCount = -1;
    }

    private static string GetSendTarget()
    {
        switch (selectedTabIndex)
        {
            case 2: return mResources.GLOBALCHAT[0];
            case 3: return mResources.CLANCHAT[0];
            case 4: return mResources.PARTYCHAT[0];
            case 6: return activePrivateTab != null ? activePrivateTab.ownerName : mResources.PUBLICCHAT[0];
            default: return mResources.PUBLICCHAT[0];
        }
    }

    private static bool IsTrackedChatTarget(string target)
    {
        return target.Equals(mResources.PUBLICCHAT[0]) ||
               target.Equals(mResources.GLOBALCHAT[0]) ||
               target.Equals(mResources.CLANCHAT[0]) ||
               target.Equals(mResources.PARTYCHAT[0]);
    }
}
