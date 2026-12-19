using System;
using UnityEngine;

public static partial class TinNhan
{

    public static void paint(mGraphics g)
    {
        if (!GameScr.isPaintTinNhan) return;

        bool portTin = GameCanvas.isPortraitUI();
        int tabPaneW = 82;

        // Outer X6 Obsidian rounded frame (fill + shadow + bronze-gold border)
        GameCanvas.paintz.paintFrame(GameScr.popupX, GameScr.popupY, GameScr.popupW, GameScr.popupH, g);

        int numTabs, tabTopY, tabH;
        GetLeftTabLayout(out numTabs, out tabTopY, out tabH);

        if (!portTin)
        {
            // Left channel sidebar backdrop
            g.fillRoundRectAlpha(GameScr.popupX + 2, GameScr.popupY + 2, tabPaneW - 3, GameScr.popupH - 43, 12, Paint.OBSIDIAN_SUB_BG, 0.78f);
        }

        // Top channel header inside chat frame
        int hdrX = portTin ? (GameScr.popupX + 2) : (GameScr.popupX + tabPaneW);
        int hdrY = GameScr.popupY + 2;
        int hdrW = portTin ? (GameScr.popupW - 4) : (GameScr.popupW - tabPaneW - 2);
        int hdrH = CHAT_HEADER_H - 2;
        g.fillRoundRectAlpha(hdrX, hdrY, hdrW, hdrH, 10, Paint.OBSIDIAN_HEADER_BG, 0.95f);
        Paint.PaintOrganicCardOverlay(g, hdrX + 2, hdrY + 2, hdrW - 4, hdrH - 4, 0.17f, selectedTabIndex * 23 + 11);
        int hdrRightReserve = portTin ? 56 : 28;
        string hdrTitle = FitTextWidth(GetCurrentHeaderTitle(), mFont.tahoma_7b_yellow, System.Math.Max(40, hdrW - 8 - hdrRightReserve));
        mFont.tahoma_7b_yellow.drawStringVCenter(g, hdrTitle, hdrX + 8, GameScr.popupY, CHAT_HEADER_H, mFont.LEFT);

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
            bool isSel = (i == selectedTabIndex);
            bool isHeld = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(bx, by, bw, bh);

            // Drop shadow
            g.fillRoundRectAlpha(bx, by + 1, bw, bh, 8, 0x000000, 0.34f);
            if (isSel)
            {
                g.fillRoundRectAlpha(bx, by, bw, bh, 8, 0x4A3214, 0.98f);
                Paint.PaintTabCardDecor(g, bx, by, bw, bh, true, i * 19 + 3, true, 3);
                g.fillRoundRectAlpha(bx + 1, by + 1, bw - 2, System.Math.Max(2, bh / 2 - 1), 6, 0xFFE599, 0.14f);
                g.setColor(0xF2C65E);
                g.drawRoundRect(bx, by, bw, bh, 8, 8);
                if (!portTin)
                {
                    g.fillRoundRectAlpha(bx + 2, by + 3, 2, System.Math.Max(4, bh - 6), 2, 0xFFDC72, 0.96f);
                }
            }
            else
            {
                g.fillRoundRectAlpha(bx, by, bw, bh, 8, isHeld ? 0x2A3447 : 0x1E2534, 0.95f);
                Paint.PaintTabCardDecor(g, bx, by, bw, bh, isHeld, i * 19 + 3, true, 0);
                g.fillRoundRectAlpha(bx + 1, by + 1, bw - 2, System.Math.Max(2, bh / 2 - 2), 6, 0xFFFFFF, 0.06f);
                g.setColor(isHeld ? 0xC8A458 : 0x4D5B74);
                g.drawRoundRect(bx, by, bw, bh, 8, 8);
            }

            string tname = i < 6 ? tabNames[i] : activePrivateTab.ownerName;
            mFont tabFont = isSel ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white;
            tname = FitTextWidth(tname, tabFont, bw - 6);
            if (portTin && bw < 68)
            {
                tabFont.drawString2(g, tname, bx + bw / 2, by + (bh - 9) / 2, mFont.CENTER, 5.6f);
            }
            else
            {
                tabFont.drawStringVCenter(g, tname, bx + bw / 2, by, bh, mFont.CENTER);
            }
        }
        PaintMailButton(g);

        // X6 Obsidian footer bar
        g.fillRoundRectAlpha(GameScr.popupX + 2, GameScr.popupY + GameScr.popupH - 40, GameScr.popupW - 4, 38, 12, Paint.OBSIDIAN_HEADER_BG, 0.96f);
        g.setColor(0x2B364D);
        g.fillRect(GameScr.popupX + 4, GameScr.popupY + GameScr.popupH - 40, GameScr.popupW - 8, 1);

        int footerY = GameScr.popupY + GameScr.popupH - 27;
        if (selectedTabIndex == MAIL_TAB_INDEX)
        {
            PaintMailFooter(g);
        }
        else if (selectedTabIndex == 5)
        {
            PaintPrivateFooter(g);
        }
        else if (IsInputBlocked(out string blockMsg))
        {
            if (!string.IsNullOrEmpty(blockMsg))
                mFont.tahoma_7_white.drawString(g, blockMsg,
                    GameScr.popupX + GameScr.popupW / 2, footerY, mFont.CENTER);
        }
        else PaintFooterActive(g);

        ContentPaneLayout cp = GetContentPaneLayout();
        g.setColor(16432793);
        g.fillRoundRect(cp.x, cp.y, cp.w, cp.h, 8, 8);
        g.setColor(Paint.OBSIDIAN_GOLD_BORDER);
        g.drawRoundRectThickness(cp.x, cp.y, cp.w, cp.h, 8, 8, 1f);

        g.setClip(cp.x + 1, cp.y + 1, cp.w - 2, cp.h - 2);
        g.translate(0, -_contentScroll.cmy);
        PaintContent(g, cp.x, cp.y, cp.w, cp.h);
        _contentScroll.paintScrollbar(g, cp.x + 1, cp.y + 1, cp.w - 2, cp.h - 2);
        GameCanvas.resetTrans(g);
        VoiceChat.PaintRecordingOverlay(g, cp.x, cp.y, cp.w, cp.h);

        // Redraw outer X6 Obsidian bronze-gold rounded border cleanly on top + unified soft 'X' close button
        GameCanvas.paintz.paintFrameBorder(GameScr.popupX, GameScr.popupY, GameScr.popupW, GameScr.popupH, g);
        Paint.paintCloseButtonX(g, GameScr.popupX, GameScr.popupY, GameScr.popupW, isPointerDownClose);

        if (isShowPlusMenu) PaintPlusMenu(g);
        if (_openMail != null) PaintMailPopup(g);
        GameCanvas.resetTrans(g);
    }

    private static void JumpToNextUnclaimedMail()
    {
        MyVector mails = TinNhanMail.GetMails();
        if (mails == null || mails.size() == 0 || _openMail == null) return;
        
        int currentIndex = -1;
        for (int i = 0; i < mails.size(); i++)
        {
            if (((TinNhanMail.MailData)mails.elementAt(i)).id == _openMail.id)
            {
                currentIndex = i;
                break;
            }
        }
        
        for (int i = 1; i <= mails.size(); i++)
        {
            int nextIdx = (currentIndex + i) % mails.size();
            TinNhanMail.MailData m = (TinNhanMail.MailData)mails.elementAt(nextIdx);
            if (m != null && m.hasAttachment && !m.claimed && !m.attachmentReceived)
            {
                Service.gI().requestMailOpen(m.id);
                _openMail = m;
                _mailPopupScroll.clear();
                return;
            }
        }
        _openMail = null;
    }

    private static void PaintMailButton(mGraphics g)
    {
        int x, y, w, h;
        GetMailButtonLayout(out x, out y, out w, out h);
        bool isFocus = selectedTabIndex == MAIL_TAB_INDEX ||
                       (GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(x - 4, y - 4, w + 8, h + 8));
        Image btn = isFocus && imgMailFocus != null ? imgMailFocus : imgMail;
        if (btn != null)
        {
            if (GameCanvas.isPortraitUI())
            {
                g.drawRegion(btn, 0, 0, mGraphics.getImageWidth(btn), mGraphics.getImageHeight(btn), 0, x + w / 2, y + h / 2, mGraphics.HCENTER | mGraphics.VCENTER, w, h);
            }
            else
            {
                g.drawImage(btn, x, y, 0);
            }
        }
        
        int unreadCount = TinNhanMail.GetUnreadMailCount();
        if (unreadCount > 0 && imgRedNode != null)
        {
            int nodeW = mGraphics.getImageWidth(imgRedNode);
            int nodeH = mGraphics.getImageHeight(imgRedNode);
            int dw = nodeW * 11 / 10; // Phóng to 10%
            int dh = nodeH * 11 / 10;
            int nodeX = x + w - nodeW / 2 - 12; 
            int nodeY = y - nodeH / 2; // Hạ thấp xuống 1px (bỏ -1)
            // Vẽ bằng drawRegion để có thể scale kích thước dw, dh
            g.drawRegion(imgRedNode, 0, 0, nodeW, nodeH, 0, nodeX + dw / 2, nodeY + dh / 2, mGraphics.HCENTER | mGraphics.VCENTER, dw, dh);
            
            string countStr = unreadCount.ToString();
            // 1 số -> xOff=3, 2 số -> xOff=2 (lùi trái 1px)
            int xOff = (countStr.Length == 1) ? 3 : 2;
            mFont.tahoma_7_white.drawString2(g, countStr, nodeX + nodeW / 2 + xOff, nodeY + nodeH / 2 - 6, mFont.CENTER, 5f);
        }
    }

    private static void PaintContent(mGraphics g, int x, int y, int w, int h)
    {
        if (selectedTabIndex == MAIL_TAB_INDEX)
        {
            PaintMailContent(g, x, y, w, h);
            return;
        }
        if (selectedTabIndex == 5)
        {
            var ptrs = GetPrivateTabs();
            if (ptrs.size() == 0)
            {
                mFont.tahoma_7_white.drawString(g, "Không có tin nhắn riêng",
                    x + w / 2, y + h / 2, mFont.CENTER);
                return;
            }
            for (int i = 0; i < ptrs.size(); i++)
            {
                var t    = (ChatTab)ptrs.elementAt(i);
                int rowY = y + 12 + i * PRIVATE_ROW_H;
                if (rowY + PRIVATE_ROW_H < y + _contentScroll.cmy || rowY > y + h + _contentScroll.cmy) continue;
                bool isActive = t == activePrivateTab;
                g.setColor(isActive ? 6562304 : 12353881);
                g.fillRect(x + 3, rowY, w - 6, PRIVATE_ROW_H - 5);
                g.setColor(6710886);
                g.drawRect(x + 3, rowY, w - 6, PRIVATE_ROW_H - 5);
                CharMeta meta = GetPrivateChatMeta(t.ownerName);
                int avatarCenterX = x + 25;
                int avatarCenterY = rowY + (PRIVATE_ROW_H - 5) / 2;
                Image avt = GetAvtImage(meta.headPart);
                if (avt != null)
                    g.drawImage(avt, avatarCenterX, avatarCenterY, mGraphics.VCENTER | mGraphics.HCENTER);
                if (imgKhungAvatar != null)
                {
                    g.drawImage(imgKhungAvatar, avatarCenterX, avatarCenterY, mGraphics.VCENTER | mGraphics.HCENTER);
                }
                else
                {
                    g.setColor(6710886);
                    g.drawRect(avatarCenterX - AVATAR_SZ / 2, avatarCenterY - AVATAR_SZ / 2, AVATAR_SZ, AVATAR_SZ);
                    g.setColor(16777215);
                    g.drawRect(avatarCenterX - AVATAR_SZ / 2 + 1, avatarCenterY - AVATAR_SZ / 2 + 1, AVATAR_SZ - 2, AVATAR_SZ - 2);
                }
                if (meta.level > 0)
                {
                    int lvX = avatarCenterX + AVATAR_SZ / 2 + 3;
                    int lvY = avatarCenterY + AVATAR_SZ / 2 - mFont.bigNumber_brown.getHeight() + 4;
                    mFont.bigNumber_brown.drawString2(g, meta.level.ToString(), lvX, lvY, mFont.RIGHT, 7.5f);
                }
                int textX = x + 48;
                int textMaxW = w - 58;
                long   diff  = mSystem.currentTimeMillis() - t.lastMessageTime;
                string timeS = diff > 86400000 ? (diff / 86400000) + " ngày trước"
                             : diff > 3600000  ? (diff / 3600000)  + " giờ trước"
                             : diff > 60000    ? (diff / 60000)    + " phút trước"
                             : "Vừa xong";
                int timeW = mFont.tahoma_7_white.getWidth(timeS) + 4;
                mFont.tahoma_7_yellow.drawString(g, FitTextWidth(t.ownerName, mFont.tahoma_7_yellow, textMaxW - timeW), textX, rowY + 6, 0);
                mFont.tahoma_7_white.drawString(g, timeS, x + w - 8, rowY + 6, mFont.RIGHT);
                string preview = "Chưa có tin nhắn";
                if (t.contents.size() > 0)
                {
                    preview = StripLegacyChatPrefix((string)t.contents.lastElement());
                    int ci  = preview.IndexOf(": ");
                    if (ci > 0) preview = preview.Substring(ci + 2);
                }
                preview = FitTextWidth(preview, mFont.tahoma_7_white, textMaxW);
                mFont.tahoma_7_white.drawString(g, preview, textX, rowY + 24, 0);
            }
            return;
        }
        if (vBubbles.size() == 0)
        {
            mFont.tahoma_7_white.drawString(g, "Chưa có tin nhắn",
                x + w / 2, y + h / 2, mFont.CENTER);
            g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
            return;
        }
        for (int i = 0; i < vBubbles.size(); i++)
        {
            var b       = (Bubble)vBubbles.elementAt(i);
            int screenY = y + 12 + b.yLine;
            if (screenY + b.h < y + _contentScroll.cmy || screenY > y + h + _contentScroll.cmy) continue;
            BubbleLayout layout = GetBubbleLayout(b, x, w, screenY);
            if (!layout.noNameStyle)
                Draw9Slice(g, layout.bubbleX, layout.bubY, b.bubW, b.bubH, b.isMe);
            mFont fnt = mFont.tahoma_7_blue;
            if (b.voice != null)
            {
                string line = b.lines.size() > 0 ? (string)b.lines.elementAt(0) : (b.voice.DurationSeconds + "\"");
                int frame = VoiceChat.IsPlaying(b.voice) ? ((GameCanvas.gameTick / 4) % 4) : 3;
                Image speaker = VoiceChat.GetSpeakerImage(frame);
                int textW = GetTextWidthWithEmoji(line, fnt, E_SCALE, true, b.chatItem);
                if (!b.isMe && speaker != null)
                {
                    int iconX = layout.textX + VoiceChat.SPEAKER_VISUAL_W / 2;
                    int iconY = layout.textY + LINE_H / 2;
                    g.drawRegion(speaker, 0, 0, mGraphics.getImageWidth(speaker), mGraphics.getImageHeight(speaker),
                        0, iconX, iconY, mGraphics.VCENTER | mGraphics.HCENTER);
                    DrawTextWithEmoji(g, line, layout.textX + VoiceChat.SPEAKER_VISUAL_W + VoiceChat.SPEAKER_GAP,
                        layout.textY, 0, fnt, E_SCALE, true, b.chatItem, b.isMe);
                }
                else
                {
                    DrawTextWithEmoji(g, line, layout.textX, layout.textY, 0, fnt, E_SCALE, true, b.chatItem, b.isMe);
                    if (speaker != null)
                    {
                        int iconX = layout.textX + textW + VoiceChat.SPEAKER_GAP + VoiceChat.SPEAKER_VISUAL_W / 2;
                        int iconY = layout.textY + LINE_H / 2;
                        g.drawRegion(speaker, 0, 0, mGraphics.getImageWidth(speaker), mGraphics.getImageHeight(speaker),
                            mGraphics.TRANS_MIRROR, iconX, iconY, mGraphics.VCENTER | mGraphics.HCENTER);
                    }
                }
            }
            else for (int j = 0; j < b.lines.size(); j++)
            {
                string line = (string)b.lines.elementAt(j);
                DrawTextWithEmoji(g, line, layout.textX, layout.textY + j * LINE_H, 0, fnt, E_SCALE, true, b.chatItem, b.isMe);
            }
            if (layout.showIdentity)
            {
                Image avt = GetAvtImage(b.headPart);
                if (avt != null)
                    g.drawImage(avt, layout.avatarCenterX, layout.avatarCenterY, mGraphics.VCENTER | mGraphics.HCENTER);
                if (imgKhungAvatar != null)
                    g.drawImage(imgKhungAvatar, layout.avatarCenterX, layout.avatarCenterY, mGraphics.VCENTER | mGraphics.HCENTER);
                if (b.level > 0)
                {
                    int lvX = layout.avatarCenterX + AVATAR_SZ / 2 - 2 + 5;
                    int lvY = layout.avatarCenterY + AVATAR_SZ / 2 - mFont.bigNumber_brown.getHeight() + 4;
                    mFont.bigNumber_brown.drawString2(g, b.level.ToString(), lvX, lvY, mFont.RIGHT, 7.5f);
                }
                mFont.tahoma_7_brown.drawString(g, b.rawName, layout.nameX, screenY,
                    b.isMe ? mFont.RIGHT : 0);
            }
        }
        g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
    }

    private static void PaintMailContent(mGraphics g, int x, int y, int w, int h)
    {
        MyVector mails = TinNhanMail.GetMails();
        if (mails.size() == 0)
        {
            mFont.tahoma_7_white.drawString(g, "Không có thư", x + w / 2, y + h / 2, mFont.CENTER);
            return;
        }

        EnsureMailImages();
        for (int i = 0; i < mails.size(); i++)
        {
            TinNhanMail.MailData mail = (TinNhanMail.MailData)mails.elementAt(i);
            if (mail == null) continue;
            int rowY = y + 12 + i * MAIL_ROW_H;
            if (rowY + MAIL_ROW_H < y + _contentScroll.cmy || rowY > y + h + _contentScroll.cmy) continue;
            
            bool isActive = _openMail != null && mail.id == _openMail.id;
            g.setColor(isActive ? 6562304 : 12353881);
            g.fillRect(x + 3, rowY, w - 6, MAIL_ROW_H - 2);
            g.setColor(6710886);
            g.drawRect(x + 3, rowY, w - 6, MAIL_ROW_H - 2);

            Image icon = mail.isRead ? imgThuEnd : imgThuOn;
            if (icon == null) icon = imgMail;
            int iconX = x + 24;
            int iconY = rowY + (MAIL_ROW_H - 2) / 2;
            if (icon != null)
            {
                g.drawImage(icon, iconX, iconY, mGraphics.VCENTER | mGraphics.HCENTER);
            }

            string remain = "Còn " + TinNhanMail.GetRemainDays(mail) + " ngày";
            int remainW = mFont.tahoma_7_white.getWidth(remain) + 4;
            int textX = x + 48;
            int titleMaxW = w - 58;
            int statusMaxW = w - 62 - remainW;
            mFont.tahoma_7_white.drawString(g, FitTextWidth(mail.title, mFont.tahoma_7_white, titleMaxW), textX, rowY + 4, 0);
            mFont.tahoma_7_white.drawString2(g, remain, x + w - 8, rowY + 20, mFont.RIGHT, 6.2f);

            string status = TinNhanMail.GetAttachmentStatus(mail);
            if (!string.IsNullOrEmpty(status))
            {
                mFont.tahoma_7_yellow.drawString2(g, FitTextWidth(status, mFont.tahoma_7_yellow, statusMaxW), textX, rowY + 20, 0, 6.2f);
            }
        }
    }

    private static void PaintMailPopup(mGraphics g)
    {
        if (_openMail == null) return;

        // The content pane sets a clip before calling PaintContent and may not reset it
        // (e.g. when selectedTabIndex == MAIL_TAB_INDEX the clip leaks here).
        // Always reset to full screen before drawing the popup overlay.
        g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
        GameCanvas.resetTrans(g);

        MailPopupLayout layout = GetMailPopupLayout();
        GameCanvas.paintz.paintFrame(layout.x, layout.y, layout.w, layout.h, g);

        PaintRectFrame(g, layout.titleX, layout.titleY, MAIL_POPUP_TITLE_W, MAIL_POPUP_TITLE_H, 3937280, 15159040);
        mFont.tahoma_8b.drawString(g,
            FitTextWidth(_openMail.title, mFont.tahoma_8b, MAIL_POPUP_TITLE_W - 8),
            layout.titleX + MAIL_POPUP_TITLE_W / 2 + 1, layout.titleY + 4, mFont.CENTER);

        PaintMailPopupBody(g, layout);
        PaintMailPopupMeta(g, layout);
        PaintMailPopupItems(g, layout);

        bool canClaim = _openMail.hasAttachment && !_openMail.claimed && !_openMail.attachmentReceived;
        if (canClaim)
            PaintMailPopupButton(g, layout.claimX, layout.btnY, layout.btnW, layout.btnH, "Nhận", true);
        PaintMailPopupButton(g, layout.closeX, layout.btnY, layout.btnW, layout.btnH, "Xóa", true);
    }

    private static mFont GetFontFromColorTag(mFont current, string raw, out string stripped)
    {
        stripped = raw;
        if (string.IsNullOrEmpty(raw) || !raw.StartsWith("c") || raw.Length < 2) return current;
        string prefix = raw.Substring(0, 2);
        switch (prefix)
        {
            case "c0": stripped = raw.Substring(2); return mFont.tahoma_7_white;
            case "c1": stripped = raw.Substring(2); return mFont.tahoma_7b_yellow;
            case "c2": stripped = raw.Substring(2); return mFont.tahoma_7b_white;
            case "c3": stripped = raw.Substring(2); return mFont.tahoma_7_yellow;
            case "c4": stripped = raw.Substring(2); return mFont.tahoma_7b_red;
            case "c5": stripped = raw.Substring(2); return mFont.tahoma_7_red;
            case "c6": stripped = raw.Substring(2); return mFont.tahoma_7_grey;
            case "c7": stripped = raw.Substring(2); return mFont.tahoma_7b_blue;
            case "c8": stripped = raw.Substring(2); return mFont.tahoma_7_blue;
            case "c9": stripped = raw.Substring(2); return mFont.tahoma_7_green;
        }
        return current;
    }

    private static void PaintMailPopupBody(mGraphics g, MailPopupLayout layout)
    {
        string content = _openMail.content ?? string.Empty;
        string[] rawLines = content.Replace("\r", string.Empty).Split('\n');
        
        g.setClip(layout.bodyX, layout.bodyY, layout.bodyW, layout.bodyH);
        g.translate(0, -_mailPopupScroll.cmy);

        int lineY = layout.bodyY;
        mFont currentFont = mFont.tahoma_7_white;
        for (int i = 0; i < rawLines.Length; i++)
        {
            string raw = rawLines[i];
            if (string.IsNullOrEmpty(raw))
            {
                lineY += 10;
                continue;
            }

            string stripped;
            currentFont = GetFontFromColorTag(currentFont, raw, out stripped);
            string[] lines = currentFont.splitFontArray(stripped, layout.bodyW - 4);
            for (int j = 0; j < lines.Length; j++)
            {
                if (lineY + 12 >= layout.bodyY + _mailPopupScroll.cmy && lineY <= layout.bodyY + layout.bodyH + _mailPopupScroll.cmy)
                {
                    currentFont.drawString(g, lines[j], layout.bodyX + 2, lineY, 0);
                }
                lineY += 12;
            }
        }
        _mailPopupScroll.paintScrollbar(g, layout.bodyX, layout.bodyY, layout.bodyW, layout.bodyH);
        GameCanvas.resetTrans(g);
    }

    private static int GetMailPopupBodyContentHeight(MailPopupLayout layout)
    {
        if (_openMail == null) return 0;
        string content = _openMail.content ?? string.Empty;
        string[] rawLines = content.Replace("\r", string.Empty).Split('\n');
        int totalH = 0;
        mFont currentFont = mFont.tahoma_7_white;
        for (int i = 0; i < rawLines.Length; i++)
        {
            string raw = rawLines[i];
            if (string.IsNullOrEmpty(raw))
            {
                totalH += 10;
                continue;
            }

            string stripped;
            currentFont = GetFontFromColorTag(currentFont, raw, out stripped);
            string[] lines = currentFont.splitFontArray(stripped, layout.bodyW - 4);
            totalH += Math.Max(1, lines.Length) * 12;
        }
        return totalH;
    }

    private static void PaintMailPopupMeta(mGraphics g, MailPopupLayout layout)
    {
        string sender = string.IsNullOrEmpty(_openMail.sender) ? "Hệ thống" : _openMail.sender;
        string expire = FormatMailExpireTime(_openMail.expireAt);
        int metaY = ShouldPaintMailPopupItems()
            ? layout.metaY
            : layout.btnY - mFont.tahoma_7_yellow.getHeight() - 8;
        int maxSenderW = System.Math.Max(36, layout.w - mFont.tahoma_7_white.getWidth(expire) - 24);
        mFont.tahoma_7_yellow.drawString(g, FitTextWidth(sender, mFont.tahoma_7_yellow, maxSenderW),
            layout.claimX, metaY, 0);
        mFont.tahoma_7_white.drawString(g, expire, layout.x + layout.w - 4, metaY, mFont.RIGHT);
    }

    private static string FormatMailExpireTime(long millis)
    {
        if (millis <= 0) return string.Empty;
        DateTime dt = mSystem.MillisToLocal(millis);
        return string.Format("{0:D2}:{1:D2}:{2:D2} {3:D2}/{4:D2}/{5}",
            dt.Hour, dt.Minute, dt.Second, dt.Day, dt.Month, dt.Year);
    }

    private static void PaintMailPopupItems(mGraphics g, MailPopupLayout layout)
    {
        if (!ShouldPaintMailPopupItems()) return;

        const int slotW = MAIL_REWARD_SLOT_W;
        const int gap = MAIL_REWARD_SLOT_GAP;
        int maxSlots = System.Math.Min(MAIL_REWARD_MAX_SLOTS, _openMail.attachments.size());
        int itemsX = layout.claimX;
        for (int i = 0; i < maxSlots; i++)
        {
            TinNhanMail.MailAttachment att = (TinNhanMail.MailAttachment)_openMail.attachments.elementAt(i);
            PaintMailRewardSlot(g, att, itemsX + i * (slotW + gap), layout.itemsY, slotW, i == _mailPopupSelectedItem);
        }
    }

    private static int GetMailPopupItemIndexAt(MailPopupLayout layout, int px, int py)
    {
        if (!ShouldPaintMailPopupItems()) return -1;

        const int slotW = MAIL_REWARD_SLOT_W;
        const int gap = MAIL_REWARD_SLOT_GAP;
        int maxSlots = System.Math.Min(MAIL_REWARD_MAX_SLOTS, _openMail.attachments.size());
        int itemsX = layout.claimX;
        for (int i = 0; i < maxSlots; i++)
        {
            int x = itemsX + i * (slotW + gap);
            if (IsPointInRect(px, py, x, layout.itemsY, slotW, slotW)) return i;
        }
        return -1;
    }

    private static Item GetMailPopupItemAt(MailPopupLayout layout, int itemIndex, int px, int py)
    {
        if (itemIndex < 0 || !ShouldPaintMailPopupItems()) return null;

        const int slotW = MAIL_REWARD_SLOT_W;
        const int gap = MAIL_REWARD_SLOT_GAP;
        int maxSlots = System.Math.Min(MAIL_REWARD_MAX_SLOTS, _openMail.attachments.size());
        if (itemIndex >= maxSlots) return null;

        int x = layout.claimX + itemIndex * (slotW + gap);
        if (!IsPointInRect(px, py, x, layout.itemsY, slotW, slotW)) return null;
        TinNhanMail.MailAttachment att = (TinNhanMail.MailAttachment)_openMail.attachments.elementAt(itemIndex);
        return att != null ? att.item : null;
    }

    private static bool ShouldPaintMailPopupItems()
    {
        return _openMail != null && !_openMail.claimed && !_openMail.attachmentReceived &&
               _openMail.attachments != null && _openMail.attachments.size() > 0;
    }

    private static void PaintMailRewardSlot(mGraphics g, TinNhanMail.MailAttachment att, int x, int y, int slotW, bool selected)
    {
        if (att == null) return;

        Item item = att.item;
        bool isItem = item != null && item.template != null;
        bool unlocked = isItem && !item.isLock;
        int iconId = att.iconId;
        string label = att.label;

        if (isItem)
        {
            iconId = ItemTemplates.getIcon(item.template.id);
            label = item.quantity > 1 ? item.quantity.ToString() : label;
        }

        Paint.PaintObsidianSlot(g, x, y, slotW, slotW, false, unlocked, 4);
        if (isItem && item.upgrade >= 4)
        {
            int inSz = System.Math.Max(2, slotW - 2);
            g.fillRoundRectAlpha(x + 1, y + 1, inSz, inSz, 6, GetItemUpgradeColor(item.upgrade), 0.26f);
        }

        if (iconId > 0)
        {
            if (isItem && GameCanvas.gameTick % 6 == 0) item.indexFrame = (item.indexFrame + 1) % 3;
            if (isItem && item.isNewitem()) g.drawImage(GameCanvas.backitem, x + slotW / 2, y + slotW / 2, 3);
            if (isItem) SmallImage.drawSmallImageNew(g, iconId, x + slotW / 2, y + slotW / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER, item.indexFrame);
            else SmallImage.drawSmallImage(g, iconId, x + slotW / 2, y + slotW / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
        }

        if (isItem && item.upgrade > 0)
            GameScr.gI().paintUpgradeEffect(x + slotW / 2, y + slotW / 2, item.upgrade, g);

        if (selected)
        {
            Paint.PaintObsidianSlotFocus(g, x, y, slotW, slotW, 4);
        }
        else
        {
            Paint.PaintObsidianSlotBorder(g, x, y, slotW, slotW, unlocked, 4);
        }

        if (isItem && item.isLock)
        {
            Paint.PaintObsidianLockBadge(g, x, y);
        }

        if (!string.IsNullOrEmpty(label))
        {
            mFont.number_yellow.drawString(g, label, x + slotW - mFont.number_yellow.getWidth(label) + 2,
                y + slotW - mFont.number_yellow.getHeight() + 2, 0);
        }
    }

    private static void PaintMailPopupButton(mGraphics g, int x, int y, int w, int h, string text, bool enabled)
    {
        bool focus = enabled && GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(x, y, w, h);
        Paint.PaintObsidianButton(g, x, y, w, h, focus, 6, enabled);
        mFont font = enabled ? mFont.tahoma_7b_yellow : mFont.tahoma_7_grey;
        font.drawStringVCenter(g, text, x + w / 2, y, h, mFont.CENTER);
    }

    private static void PaintPrivateFooter(mGraphics g)
    {
        PrivateFooterLayout layout = GetPrivateFooterLayout();
        bool hasPrivate = GetPrivateTabs().size() > 0;
        bool hasSelected = activePrivateTab != null && activePrivateTab.type == 2 && ChatManager.gI().findTab(activePrivateTab.ownerName) == activePrivateTab;
        PaintPrivateFooterButton(g, layout.clearAllX, layout.y, layout.w, layout.h, "Xóa tất cả", hasPrivate);
        PaintPrivateFooterButton(g, layout.clearSelectedX, layout.y, layout.w, layout.h, "Xóa đã chọn", hasSelected);
    }

    private static void PaintPrivateFooterButton(mGraphics g, int x, int y, int w, int h, string text, bool enabled)
    {
        bool down = enabled && GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(x, y, w, h);
        Paint.PaintObsidianButton(g, x, y, w, h, down, 5, enabled);
        mFont font = enabled ? mFont.tahoma_7_yellow : mFont.tahoma_7_grey;
        font.drawStringVCenter(g, text, x + w / 2, y, h, mFont.CENTER);
    }

    private static bool HandleMailFooterInput()
    {
        if (selectedTabIndex != MAIL_TAB_INDEX) return false;
        
        PrivateFooterLayout layout = GetPrivateFooterLayout();
        // Consume any pointer event in the footer area to prevent bleed-through to the list
        bool inFooter = GameCanvas.isPointerHoldIn(GameScr.popupX, layout.y - 9, GameScr.popupW, GameCanvas.h - (layout.y - 9));
        
        if (!GameCanvas.isPointerClick || !GameCanvas.isPointerJustRelease) 
        {
            return inFooter;
        }

        if (GameCanvas.isPointerHoldIn(layout.clearAllX, layout.y, layout.w, layout.h))
        {
            Command yes = new Command("Xác nhận", _mailListener, CMD_DELETE_ALL, null);
            Command no = new Command("Hủy", GameCanvas.instance, 8882, null);
            GameCanvas.msgdlg.setInfo("Bạn có chắc muốn xóa TẤT CẢ thư?", yes, null, no);
            GameCanvas.msgdlg.show();
            ClearPointer();
            return true;
        }
        if (GameCanvas.isPointerHoldIn(layout.clearSelectedX, layout.y, layout.w, layout.h))
        {
            Service.gI().requestMailDeleteClaimed();
            ClearPointer();
            return true;
        }
        return inFooter;
    }

    private static void PaintMailFooter(mGraphics g)
    {
        PrivateFooterLayout layout = GetPrivateFooterLayout();
        PaintMailFooterButton(g, layout.clearAllX, layout.y, layout.w, layout.h, "Xóa hết", true);
        PaintMailFooterButton(g, layout.clearSelectedX, layout.y, layout.w, layout.h, "Xóa đã nhận", true);
    }

    private static void PaintMailFooterButton(mGraphics g, int x, int y, int w, int h, string text, bool enabled)
    {
        PaintPrivateFooterButton(g, x, y, w, h, text, enabled);
    }

    private static bool HandlePrivateFooterInput()
    {
        if (selectedTabIndex != 5) return false;

        PrivateFooterLayout layout = GetPrivateFooterLayout();
        // Consume any pointer event in the footer area to prevent bleed-through to the list
        bool inFooter = GameCanvas.isPointerHoldIn(GameScr.popupX, layout.y - 9, GameScr.popupW, GameCanvas.h - (layout.y - 9));

        if (!GameCanvas.isPointerClick || !GameCanvas.isPointerJustRelease)
        {
            return inFooter;
        }

        if (GameCanvas.isPointerHoldIn(layout.clearAllX, layout.y, layout.w, layout.h))
        {
            DeleteAllPrivateChats();
            ClearPointer();
            return true;
        }
        if (GameCanvas.isPointerHoldIn(layout.clearSelectedX, layout.y, layout.w, layout.h))
        {
            DeleteSelectedPrivateChat();
            ClearPointer();
            return true;
        }
        return inFooter;
    }

    private static void DeleteSelectedPrivateChat()
    {
        if (activePrivateTab == null || activePrivateTab.type != 2)
        {
            return;
        }
        ChatManager.gI().removePrivateTab(activePrivateTab);
        activePrivateTab = null;
        selectedTabIndex = 5;
        lastMsgCount = -1;
        _contentScroll.clear();
        ResetContentScrollDragGate();
    }

    private static void DeleteAllPrivateChats()
    {
        ChatManager.gI().removeAllPrivateTabs();
        activePrivateTab = null;
        selectedTabIndex = 5;
        lastMsgCount = -1;
        _contentScroll.clear();
        ResetContentScrollDragGate();
    }

    private static EmojiInfo FindEmoji(int id)
    {
        if (!isLoadedEmojis) LoadEmojis();
        for (int i = 0; i < vEmojis.size(); i++)
        {
            var em = (EmojiInfo)vEmojis.elementAt(i);
            if (em.id == id) return em;
        }
        return null;
    }

    private static void PaintFooterActive(mGraphics g)
    {
        FooterLayout layout = GetFooterLayout();
        Image micImg = VoiceChat.isMode
            ? (_micDown ? VoiceChat.imgKeyBoardf : VoiceChat.imgKeyBoard)
            : (_micDown ? VoiceChat.imgVoicef   : VoiceChat.imgVoice);
        if (micImg != null)
            g.drawImage(micImg, layout.micX + layout.micW / 2, layout.footerTop + 19,
                mGraphics.VCENTER | mGraphics.HCENTER);
        if (!VoiceChat.isMode) _tf?.paint(g);
        g.setClip(0, -200, GameCanvas.w, 200 + GameCanvas.h);

        // "+" tactile rounded button with mathematically centered cross
        int pX = layout.plusX, pY = layout.inputY, pS = layout.inputH;
        g.fillRoundRectAlpha(pX, pY + 1, pS, pS, 8, 0x000000, 0.36f);
        g.fillRoundRectAlpha(pX, pY, pS, pS, 8, _plusDown ? 0x1A2130 : 0x273144, 0.96f);
        if (!_plusDown)
        {
            g.fillRoundRectAlpha(pX + 1, pY + 1, pS - 2, pS / 2 - 1, 6, 0xFFFFFF, 0.08f);
        }
        g.setColor(_plusDown ? 0xE6B954 : 0xC8A355);
        g.drawRoundRect(pX, pY, pS, pS, 8, 8);
        if (Event.current != null && Event.current.type == EventType.Repaint)
        {
            int z = System.Math.Max(1, mGraphics.zoomLevel);
            float fcx = (pX + pS * 0.5f) * z;
            float fcy = (pY + pS * 0.5f) * z;
            float armLen = 10f * z;
            float thick = Mathf.Max(2f, 2.0f * z);
            float rad = thick * 0.5f;
            Color plusCol = new Color(1f, 0.96f, 0.80f, 1f);
            GkkQuadBatcher.Flush();
            GUI.DrawTexture(new Rect(fcx - armLen * 0.5f, fcy - thick * 0.5f, armLen, thick),
                Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, plusCol, Vector4.zero, rad);
            GUI.DrawTexture(new Rect(fcx - thick * 0.5f, fcy - armLen * 0.5f, thick, armLen),
                Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, plusCol, Vector4.zero, rad);
        }

        bool isSendCooldown = !VoiceChat.isMode && IsSendOnCooldown();
        string sendLabel = isSendCooldown ? GetSendCooldownRemainingSeconds() + "s" : (VoiceChat.isMode ? "Nhấn nói" : "Gửi");

        bool isVoiceActive = VoiceChat.isMode && (_sendDown || VoiceChat.IsActive);

        // "Gửi" X6 Obsidian button with exact horizontal & vertical centering
        int sX = layout.sendX, sY = layout.inputY, sW = layout.sendW, sH = layout.inputH;
        if (isVoiceActive)
        {
            g.fillRoundRectAlpha(sX, sY + 1, sW, sH, 10, 0x000000, 0.36f);
            g.fillRoundRectAlpha(sX, sY, sW, sH, 10, 0x1D6A46, 0.98f);
            g.setColor(Paint.OBSIDIAN_OUTER_BORDER, 0.90f);
            g.drawRoundRectThickness(sX - 1, sY - 1, sW + 2, sH + 2, 12, 12, 1f);
            g.setColor(0x4BE09A);
            g.drawRoundRect(sX, sY, sW, sH, 10, 10);
        }
        else
        {
            Paint.PaintObsidianButton(g, sX, sY, sW, sH, _sendDown && !isSendCooldown, 5, !isSendCooldown);
        }

        if (VoiceChat.isMode && (isVoiceActive || VoiceChat.IsRecording))
        {
            string rightLabel = "Giữ";
            if (VoiceChat.IsRecording)
            {
                int remainingMs = VoiceChat.VOICE_RECORD_MAX_MS - (int)(mSystem.currentTimeMillis() - VoiceChat.RecordStartMs);
                if (remainingMs < 0) remainingMs = 0;
                rightLabel = ((remainingMs + 999) / 1000) + "s";
            }
            else if (VoiceChat.IsPendingStart)
            {
                rightLabel = "...";
            }
            mFont.tahoma_7b_white.drawStringVCenter(g, rightLabel, sX + sW - 18, sY, sH, mFont.CENTER);
        }
        else
        {
            mFont lblFont = isSendCooldown ? mFont.tahoma_7_grey : mFont.tahoma_7b_yellow;
            lblFont.drawStringVCenter(g, sendLabel, sX + sW / 2, sY, sH, mFont.CENTER);
        }
    }

    // Reuse frame drawing for plus-menu cells and right-side panels to reduce repeated UI paint code.
    private static void PaintPlusMenu(mGraphics g)
    {
        PlusMenuLayout layout = GetPlusMenuLayout();
        g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
        GameCanvas.paintz.paintFrame(layout.menuX, layout.menuY, layout.menuW, layout.menuH, g);
        g.setColor(PANEL_BORDER);
        g.drawRect(layout.gridX, layout.innerY, layout.gridSide, layout.emVisH);
        int      cellH = 41, margin = 4, midGap = 5;
        int      cellW = layout.gridSide - margin * 2;
        string[] labels = { "Biểu cảm", "Vật phẩm", "Tọa độ" };
        for (int row = 0; row < 3; row++)
        {
            int  cX  = layout.gridX + margin;
            int  cY  = layout.innerY + margin + row * (cellH + midGap);
            bool sel = (row == selectedPlusIdx);
            PaintRectFrame(g, cX, cY, cellW, cellH, sel ? 9384448 : 3937280, sel ? 16777215 : 12215825);
            string lb = labels[row];
            int    tx = cX + cellW / 2;
            int    ty = cY + (cellH - mFont.tahoma_7_white.getHeight()) / 2;
            mFont.tahoma_7_white.drawString(g, lb, tx, ty, mFont.CENTER);
        }
        if (layout.rightW <= 20) return;
        PaintRectFrame(g, layout.rightX, layout.innerY, layout.rightW, layout.emVisH,
            selectedPlusIdx == 0 ? 5315328 : BUTTON_BG_NORMAL, PANEL_BORDER);
        if (selectedPlusIdx == 0)
        {
            EmojiPanelLayout emojiLayout = GetEmojiPanelLayout(layout);
            g.setClip(layout.rightX, layout.innerY + EMOJI_TOP_CLIP_OFFSET,
                layout.rightW, layout.emVisH - EMOJI_TOP_CLIP_OFFSET);
            for (int i = 0; i < vEmojis.size(); i++)
            {
                int col  = i % emojiLayout.cols;
                int row  = i / emojiLayout.cols;
                int relY = row * EM_CELL - _emojiScroll.cmy;
                if (relY + EM_CELL < 0 || relY > layout.emVisH) continue;
                int cellX = emojiLayout.startX + col * EM_CELL;
                int cellY = layout.innerY + relY;
                if (i == selectedEmojiIdx)
                {
                    g.setColor(16777215);
                    g.drawRect(cellX + 1, cellY + 1, EM_CELL - 2, EM_CELL - 2);
                }
                var em = (EmojiInfo)vEmojis.elementAt(i);
                if (imgEmojis[em.imgIdx] == null || em.frames.size() == 0) continue;
                int        fIdx = (int)((GameCanvas.gameTick / em.fps) % em.frames.size());
                EmojiFrame f    = (EmojiFrame)em.frames.elementAt(fIdx);
                int        dw   = 20;
                int        dh   = 20;
                g.drawRegion(imgEmojis[em.imgIdx], f.x, f.y, f.w, f.h, 0,
                    cellX + EM_CELL / 2, cellY + EM_CELL / 2,
                    mGraphics.VCENTER | mGraphics.HCENTER, dw, dh);
            }
            g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
            GameScr.resetTranslate(g);
        }
        else if (selectedPlusIdx == 1)
        {
            PaintItemPanel(g, layout);
        }
    }

    private static bool UpdateEmojiPanel(PlusMenuLayout layout)
    {
        EnsureTf();
        EmojiPanelLayout emojiLayout = GetEmojiPanelLayout(layout);
        bool isPointerClick = GameCanvas.isPointerClick;
        bool wasPointerDown = GameCanvas.isPointerDown;
        bool wasPointerJustRelease = GameCanvas.isPointerJustRelease;
        ScrollResult scrollResult = null;
        int releaseX = GameCanvas.px;
        int releaseY = GameCanvas.py;

        // Match GameScr pattern: setStyle every frame to keep bounds current.
        _emojiScroll.setStyle(emojiLayout.rows, EM_CELL, layout.rightX, layout.innerY, layout.rightW, layout.emVisH, true, emojiLayout.cols);

        // Guard updateKey exactly like GameScr.scrMain: only call when pointer is
        // inside the panel OR a drag is already in progress.
        if (GameCanvas.isPointerHoldIn(layout.rightX, layout.innerY, layout.rightW, layout.emVisH)
            || _emojiScroll.pointerIsDowning)
        {
            scrollResult = _emojiScroll.updateKey();
        }
        _emojiScroll.updatecm();
        bool isCleanTapRelease = wasPointerJustRelease && !wasPointerDown;
        if (scrollResult != null && scrollResult.isFinish && isPointerClick && isCleanTapRelease &&
            IsStrictTap(releaseX, releaseY))
        {
            int idx = GetEmojiIndexAt(layout, emojiLayout, releaseX, releaseY);
            if (idx >= 0 && idx < vEmojis.size())
            {
                EmojiInfo emoji = (EmojiInfo)vEmojis.elementAt(idx);
                _tf.setText(_tf.getText() + "#" + emoji.id);
                selectedEmojiIdx = idx;
                ClearPointer();
                return true;
            }
        }
        return false;
    }

    private static void UpdateItemPanel(PlusMenuLayout layout)
    {
        const int tabCount = 3;
        if (layout.itemContentW <= 0 || layout.itemContentH <= 0) return;

        // Tab click must be checked BEFORE scroll so a quick tap on the tab row
        // is not swallowed by the scroll handler.
        int tabW = layout.itemContentW / tabCount;
        if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick &&
            GameCanvas.isPointerHoldIn(layout.itemTabX, layout.itemTabY, layout.itemContentW, layout.itemTabH))
        {
            int idx = (GameCanvas.px - layout.itemTabX) / System.Math.Max(1, tabW);
            if (idx >= 0 && idx < tabCount)
            {
                SelectItemTab(idx);
                ClearPointer();
                return;
            }
        }

        EnsureBoxDataLoadedIfNeeded();

        int rows = GetItemPanelRowCount(layout);
        int rowH = GetItemPanelRowHeight();
        int cols = GetItemGridCols(layout.itemContentW);
        bool isPointerClick = GameCanvas.isPointerClick;
        bool wasPointerDown = GameCanvas.isPointerDown;
        bool wasPointerJustRelease = GameCanvas.isPointerJustRelease;
        ScrollResult scrollResult = null;
        int releaseX = GameCanvas.px;
        int releaseY = GameCanvas.py;

        // Match GameScr pattern: setStyle each frame, then guard updateKey.
        _itemScroll.setStyle(rows, rowH, layout.itemContentX, layout.itemContentY, layout.itemContentW, layout.itemContentH, true, cols);

        if (GameCanvas.isPointerHoldIn(layout.itemContentX, layout.itemContentY, layout.itemContentW, layout.itemContentH)
            || _itemScroll.pointerIsDowning)
        {
            scrollResult = _itemScroll.updateKey();
        }
        _itemScroll.updatecm();
        bool isCleanTapRelease = wasPointerJustRelease && !wasPointerDown;
        if (scrollResult != null && scrollResult.isFinish && isPointerClick && isCleanTapRelease &&
            IsStrictTap(releaseX, releaseY))
        {
            int selected = GetItemPanelIndexAt(layout, releaseX, releaseY);
            if (selected >= 0)
            {
                Item item = GetPanelItemBySelectedIndex(selected);
                if (item != null)
                {
                    selectedItemSlot = selected;
                    string text = FormatChatItemText(item);
                    _tf.setText(text);
                    SetPendingChatItemRef(item, text);
                    ClearPointer();
                }
            }
        }
    }

    private static int GetItemPanelRowHeight()
    {
        return GameScr.indexSize;
    }

    private static int GetItemPanelRowCount(PlusMenuLayout layout)
    {
        int cols = GetItemGridCols(layout.itemContentW);
        Item[] items = GetCurrentItemPanelItems();
        return System.Math.Max(EMPTY_ITEM_ROWS, GetGridRowCount(GetCurrentItemPanelSlotCount(items), cols));
    }

    private static int GetItemGridCols(int width)
    {
        return System.Math.Max(1, (width - 8) / GameScr.indexSize);
    }

    private static Item[] GetCurrentItemTabSource()
    {
        Char me = Char.getMyChar();
        if (me == null) return new Item[0];
        if (selectedItemTabIdx == 1) return me.arrItemBox ?? new Item[0];
        return me.arrItemBag ?? new Item[0];
    }

    private static Item GetPanelItemBySelectedIndex(int selectedIdx)
    {
        if (selectedIdx < 0) return null;

        if (selectedItemTabIdx == 2)
        {
            Item[] equips = GetEquipItemsAsArray();
            return (equips != null && selectedIdx < equips.Length) ? equips[selectedIdx] : null;
        }

        Item[] items = GetCurrentItemPanelItems();
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] != null && items[i].indexUI == selectedIdx) return items[i];
        }
        return null;
    }

    private static void EnsureBoxDataLoadedIfNeeded()
    {
        Char me = Char.getMyChar();
        if (selectedItemTabIdx != 1 || me == null) return;
        if (me.arrItemBox != null)
        {
            _requestedItemBox = false;
            return;
        }
        if (_requestedItemBox) return;
        _requestedItemBox = true;
        Service.gI().requestItem(4);
    }

    private static MyVector GetEquippedItems()
    {
        MyVector list = new MyVector();
        Char me = Char.getMyChar();
        if (me == null || me.arrItemBody == null) return list;

        for (int i = 0; i < me.arrItemBody.Length; i++)
        {
            Item item = me.arrItemBody[i];
            if (item != null) list.addElement(item);
        }
        return list;
    }

    private static Item[] GetCurrentItemPanelItems()
    {
        return selectedItemTabIdx == 2 ? GetEquipItemsAsArray() : GetCurrentItemTabSource();
    }

    private static int GetCurrentItemPanelSlotCount(Item[] items)
    {
        if (items == null || items.Length == 0) return 0;
        if (selectedItemTabIdx == 2) return items.Length;

        int maxSlotIndex = -1;
        for (int i = 0; i < items.Length; i++)
        {
            Item item = items[i];
            if (item != null && item.indexUI > maxSlotIndex) maxSlotIndex = item.indexUI;
        }
        return System.Math.Max(items.Length, maxSlotIndex + 1);
    }

    private static bool UseIndexUIForCurrentItemPanel()
    {
        return selectedItemTabIdx != 2;
    }

    private static string GetItemPanelEmptyMessage()
    {
        switch (selectedItemTabIdx)
        {
            case 1: return "Đang tải rương đồ";
            case 2: return "Chưa có trang bị";
            default: return "Chưa có dữ liệu";
        }
    }

    private static void PaintItemPanel(mGraphics g, PlusMenuLayout layout)
    {
        string[] itemTabs = { "Hành trang", "Rương đồ", "Trang bị" };
        int tabW = layout.itemContentW / itemTabs.Length;
        for (int i = 0; i < itemTabs.Length; i++)
        {
            int tx = layout.itemTabX + i * tabW;
            int tw = (i == itemTabs.Length - 1) ? layout.itemContentW - i * tabW : tabW - 2;
            g.setColor(i == selectedItemTabIdx ? 9449984 : 3937280);
            g.fillRect(tx, layout.itemTabY, tw, layout.itemTabH);
            g.setColor(13342771);
            g.drawRect(tx, layout.itemTabY, tw, layout.itemTabH);
            mFont.tahoma_7_white.drawString(g, itemTabs[i], tx + tw / 2, layout.itemTabY + 3, mFont.CENTER);
        }

        PaintRectFrame(g, layout.itemContentX, layout.itemContentY, layout.itemContentW, layout.itemContentH, 5315328, PANEL_BORDER);
        g.setClip(layout.itemContentX + 1, layout.itemContentY + 1, layout.itemContentW - 2, layout.itemContentH - 2);
        g.translate(0, -_itemScroll.cmy);
        PaintItemGrid(g, layout);
        _itemScroll.paintScrollbar(g, layout.itemContentX + 1, layout.itemContentY + 1, layout.itemContentW - 2, layout.itemContentH - 2);
        GameCanvas.resetTrans(g);
        g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
    }

    private static void PaintItemGrid(mGraphics g, PlusMenuLayout layout)
    {
        int cell = GameScr.indexSize;
        int cols = GetItemGridCols(layout.itemContentW);
        int startX = layout.itemContentX + 4;
        int startY = layout.itemContentY + 4;
        int rows = GetItemPanelRowCount(layout);
        Item[] items = GetCurrentItemPanelItems();
        bool useIndexUI = UseIndexUIForCurrentItemPanel();

        // g.translate(0, -_itemScroll.cmy) is already applied by the caller.
        // Cull in translated (screen) space: visible window is [contentY, contentY+contentH].
        // rowY is in world space so visible if: rowY - cmy is in that window.
        for (int row = 0; row < rows; row++)
        {
            int rowY = startY + row * cell;
            int screenRowY = rowY - _itemScroll.cmy;
            if (screenRowY + cell < layout.itemContentY || screenRowY > layout.itemContentY + layout.itemContentH) continue;

            for (int col = 0; col < cols; col++)
            {
                int cellX = startX + col * cell;
                Paint.PaintObsidianSlot(g, cellX + 1, rowY + 1, cell - 2, cell - 2, false, false, 4);
            }
        }

        PaintGridItems(g, layout, items, startX, startY, cell, cols, useIndexUI);
    }

    private static Item[] GetEquipItemsAsArray()
    {
        MyVector items = GetEquippedItems();
        Item[] arr = new Item[items.size()];
        for (int i = 0; i < items.size(); i++) arr[i] = (Item)items.elementAt(i);
        return arr;
    }

    private static void PaintGridItems(mGraphics g, PlusMenuLayout layout, Item[] items, int startX, int startY, int cell, int cols, bool useIndexUI)
    {
        if (items == null || items.Length == 0)
        {
            mFont.tahoma_7_white.drawString(g, GetItemPanelEmptyMessage(),
                layout.itemContentX + layout.itemContentW / 2,
                layout.itemContentY + layout.itemContentH / 2 - 6, mFont.CENTER);
            return;
        }

        for (int i = 0; i < items.Length; i++)
        {
            Item item = items[i];
            if (item == null || item.template == null) continue;

            int idx = useIndexUI ? item.indexUI : i;
            int row = idx / cols;
            int col = idx - row * cols;
            int x = startX + col * cell;
            int y = startY + row * cell;
            int screenY = y - _itemScroll.cmy;
            if (screenY + cell < layout.itemContentY || screenY > layout.itemContentY + layout.itemContentH) continue;
            PaintGridItem(g, item, x, y, cell);
            if (item.isLock)
            {
                Paint.PaintObsidianLockBadge(g, x + 1, y + 1);
            }
            if (item.quantity > 1)
            {
                mFont.number_yellow.drawString(g, item.quantity.ToString(),
                    x + cell - 1, y + cell - mFont.number_yellow.getHeight() + 1, 1);
            }
            if (idx == selectedItemSlot)
            {
                Paint.PaintObsidianSlotFocus(g, x + 1, y + 1, cell - 2, cell - 2, 4);
            }
        }
    }

    // Item cell paint in X6 Obsidian style: wine-red for unlocked, dark obsidian + lock badge for locked.
    private static void PaintGridItem(mGraphics g, Item item, int x, int y, int cell)
    {
        if (item == null || item.template == null) return;
        int upgrade = !item.isTypeMounts() ? item.upgrade : 0;
        Paint.PaintObsidianSlot(g, x + 1, y + 1, cell - 2, cell - 2, false, !item.isLock, 4);
        if (upgrade >= 4)
        {
            int inSz = System.Math.Max(2, cell - 4);
            g.fillRoundRectAlpha(x + 2, y + 2, inSz, inSz, 6, GetItemUpgradeColor(upgrade), 0.26f);
        }
        if (upgrade > 0)
            GameScr.gI().paintUpgradeEffect(x + cell / 2, y + cell / 2, upgrade, g);

        if (GameCanvas.gameTick % 6 == 0) item.indexFrame = (item.indexFrame + 1) % 3;
        if (item.isNewitem()) g.drawImage(GameCanvas.backitem, x + cell / 2, y + cell / 2, 3);
        SmallImage.drawSmallImageNew(g, item.template.iconID, x + cell / 2, y + cell / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER, item.indexFrame);
        Paint.PaintObsidianSlotBorder(g, x + 1, y + 1, cell - 2, cell - 2, !item.isLock, 4);
    }

    private static int GetItemUpgradeColor(int upgrade)
    {
        int[] colors =
        {
            0, 0, 0, 0, 600841, 600841, 667658, 667658, 3346944, 3346688,
            4199680, 5052928, 3276851, 3932211, 4587571, 5046280, 6684682, 3359744
        };
        if (upgrade < 0) upgrade = 0;
        if (upgrade >= colors.Length) upgrade = colors.Length - 1;
        return colors[upgrade];
    }

    // Reuse the visible-bubble scan for both message hit-tests and avatar hit-tests.
    private static bool TryGetPointerBubble(int contentX, int contentY, int contentW, int contentH, bool avatarOnly,
        out Bubble bubble, out BubbleLayout layout)
    {
        bubble = null;
        layout = new BubbleLayout();
        for (int i = 0; i < vBubbles.size(); i++)
        {
            Bubble currentBubble = (Bubble)vBubbles.elementAt(i);
            int screenY = contentY + 12 + currentBubble.yLine - _contentScroll.cmy;
            if (screenY + currentBubble.h < contentY || screenY > contentY + contentH) continue;

            BubbleLayout currentLayout = GetBubbleLayout(currentBubble, contentX, contentW, screenY);
            bool isHit = avatarOnly
                ? (currentLayout.showIdentity &&
                   GameCanvas.isPointerHoldIn(currentLayout.avatarX, screenY + 2, AVATAR_SZ, AVATAR_SZ))
                : GameCanvas.isPointerHoldIn(currentLayout.hitX, currentLayout.hitY, currentLayout.hitW, currentLayout.hitH);
            if (!isHit) continue;

            bubble = currentBubble;
            layout = currentLayout;
            return true;
        }
        return false;
    }

    private static bool UpdateMessageClicks(int x, int y, int w, int h, bool isPointerClick, bool isPointerJustRelease)
    {
        if (!isPointerJustRelease || !isPointerClick) return false;
        if (!IsContentTapRelease()) return false;
        if (!GameCanvas.isPointerHoldIn(x, y, w, h))   return false;

        Bubble bubble;
        BubbleLayout bubbleLayout;
        if (!TryGetPointerBubble(x, y, w, h, false, out bubble, out bubbleLayout)) return false;

        // Hit-test for @mentions inside text lines - Prioritize specific segment clicks
        int clickedLineIdx = (GameCanvas.py + _contentScroll.cmy - bubbleLayout.hitY) / LINE_H;
        if (clickedLineIdx >= 0 && clickedLineIdx < bubble.lines.size())
        {
            string lineText = (string)bubble.lines.elementAt(clickedLineIdx);
            MyVector parts = ParseToParts(lineText, mFont.tahoma_7_blue, E_SCALE, true, bubble.chatItem);
            int curX = bubbleLayout.textX;
            int pointerX = GameCanvas.px;
            for (int k = 0; k < parts.size(); k++)
            {
                MessagePart p = (MessagePart)parts.elementAt(k);
                if (pointerX >= curX && pointerX < curX + p.w)
                {
                    if (p.type == PartType.Mention)
                    {
                        string name = p.text.Substring(1).TrimEnd(':').Trim();
                        PerformAvatarAction(name);
                        ConsumeClick();
                        return true;
                    }
                    break;
                }
                curX += p.w;
            }
        }

        if (bubble.voice != null)
        {
            VoiceChat.TogglePlayback(bubble.voice);
            ConsumeClick();
            return true;
        }

        if (bubble.chatItem != null)
        {
            OpenChatItemInfo(bubble.chatItem);
            ConsumeClick();
            return true;
        }

        if (bubble.coordLink.isValid)
        {
            GoToCoordLink(bubble.coordLink);
            ConsumeClick();
            return true;
        }

        return false;
    }

    private static bool TryParseCoordLink(string line, out CoordLink coordLink)
    {
        coordLink = new CoordLink();
        try
        {
            string clean = StripLegacyChatPrefix(line);
            int lt = clean.IndexOf('<');
            int gt = clean.IndexOf('>', lt + 1);
            if (lt == -1 || gt == -1) return false;

            string coord = clean.Substring(lt + 1, gt - lt - 1).Trim();
            int khuIdx = coord.LastIndexOf(" - Khu ");
            if (khuIdx == -1) return false;

            string mapPart = coord.Substring(0, khuIdx).Trim();
            string rest = coord.Substring(khuIdx + 7).Trim();

            int zoneSep = rest.IndexOf(':');
            if (zoneSep == -1) return false;

            int zoneId;
            if (!int.TryParse(rest.Substring(0, zoneSep).Trim(), out zoneId))
                return false;

            int mapId = -1;
            int idStart = mapPart.LastIndexOf('[');
            int idEnd = mapPart.LastIndexOf(']');
            if (idStart >= 0 && idEnd > idStart)
            {
                int.TryParse(mapPart.Substring(idStart + 1, idEnd - idStart - 1), out mapId);
                mapPart = mapPart.Substring(0, idStart).Trim();
            }
            if (mapId < 0)
            {
                mapId = ResolveMapIdByName(mapPart);
                if (mapId < 0) return false;
            }

            string[] coords = rest.Substring(zoneSep + 1).Trim().Split(',');
            if (coords.Length < 2) return false;

            int targetX;
            int targetY;
            if (!int.TryParse(coords[0].Trim(), out targetX) ||
                !int.TryParse(coords[1].Trim(), out targetY))
                return false;

            coordLink = new CoordLink
            {
                isValid = true,
                mapName = mapPart,
                mapId = mapId,
                zoneId = zoneId,
                targetX = targetX,
                targetY = targetY
            };
            return true;
        }
        catch (Exception ex)
        {
            Out.LogError("TryParseCoordLink Error: " + ex.Message);
        }
        return false;
    }

    private static void GoToCoordLink(CoordLink coordLink)
    {
        if (!coordLink.isValid) return;
        Functions.Auto.Handle.S(new Functions.Auto.GoAuto(
            coordLink.mapId,
            coordLink.zoneId,
            coordLink.targetX,
            coordLink.targetY));
    }

    private static int ResolveMapIdByName(string mapName)
    {
        if (string.IsNullOrEmpty(mapName) || TileMap.mapNames == null) return -1;
        for (int i = 0; i < TileMap.mapNames.Length; i++)
        {
            string s = TileMap.mapNames[i];
            if (!string.IsNullOrEmpty(s) && s.Equals(mapName, StringComparison.OrdinalIgnoreCase))
                return i;
        }
        return -1;
    }


    private static bool UpdateAvatarClicks(int x, int y, int w, int h, bool isPointerClick, bool isPointerJustRelease)
    {
        if (!isPointerJustRelease || !isPointerClick) return false;
        if (!GameCanvas.isPointerHoldIn(x, y, w, h))   return false;

        Bubble bubble;
        BubbleLayout bubbleLayout;
        if (!TryGetPointerBubble(x, y, w, h, true, out bubble, out bubbleLayout)) return false;

        PerformAvatarAction(bubble.rawName);
        ConsumeClick();
        return true;
    }

    private static void PerformAvatarAction(string name)
    {
        if (string.IsNullOrEmpty(name)) return;

        var me = Char.getMyChar();
        if ((me != null && name.Equals(me.cName))) return;

        string alert = mResources.SERVER_ALERT;
        if (!string.IsNullOrEmpty(alert) &&
            (name.Equals(alert) ||
             (alert.Length >= 5 && name.StartsWith(alert.Substring(0, 5))))) return;

        _pendingAvatarMenuName = name;
    }

    private static bool TryOpenPendingAvatarMenu()
    {
        if (string.IsNullOrEmpty(_pendingAvatarMenuName)) return false;

        string name = _pendingAvatarMenuName;
        _pendingAvatarMenuName = null;

        MyVector commands = new MyVector();
        commands.addElement(new Command(mResources.CHAR_ORDER[7], 12002, name));
        commands.addElement(new Command(mResources.TEAMLEADER_SELECT[2], 110803, name));
        commands.addElement(new Command(mResources.MOVETO, 14020, name));
        commands.addElement(new Command(mResources.CHAR_ORDER[6], 1108041, name));

        if (commands.size() == 0) return false;

        GameCanvas.menu.startAt(commands, 0);
        GameCanvas.menu.wait = 10;
        ClearPointer();
        return true;
    }
}
