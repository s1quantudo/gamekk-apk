using System;

public static class TinNhanMail
{

    public sealed class __TabState
    {
        public MyVector _mails;
    }

    private static void _InitTabState(__TabState s)
    {
        s._mails = new MyVector();
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_TinNhanMail;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_TinNhanMail = s;
                _InitTabState(s);
            }
            return s;
        }
    }
    private static MyVector _mails => _S._mails;

    public class MailData
    {
        public int id;
        public string title;
        public bool isRead;
        public bool hasAttachment;
        public bool attachmentReceived;
        public long receivedAt;
        public long expireAt;
        public string sender;
        public string content;
        public MyVector attachments = new MyVector();
        public bool claimed;
    }

    public class MailAttachment
    {
        public bool isCurrency;
        public int iconId;
        public string label;
        public Item item;
        public long amount;
    }

    public static MyVector GetMails()
    {
        RemoveExpired();
        return _mails;
    }

    public static int GetUnreadMailCount()
    {
        RemoveExpired();
        int count = 0;
        for (int i = 0; i < _mails.size(); i++)
        {
            MailData mail = (MailData)_mails.elementAt(i);
            if (mail != null && !mail.isRead) count++;
        }
        return count;
    }

    public static void MarkMailRead(int id)
    {
        MailData mail = FindMail(id);
        if (mail != null) mail.isRead = true;
    }

    public static void MarkMailClaimed(int id)
    {
        MailData mail = FindMail(id);
        if (mail == null) return;
        mail.claimed = true;
        mail.attachmentReceived = true;
        mail.isRead = true;
    }

    public static void DeleteMail(int id)
    {
        // Client-side cache delete until MAIL delete subcommands are defined server-side.
        for (int i = 0; i < _mails.size(); i++)
        {
            MailData mail = (MailData)_mails.elementAt(i);
            if (mail != null && mail.id == id)
            {
                _mails.removeElementAt(i);
                break;
            }
        }
    }

    public static void DeleteAllMails()
    {
        _mails.removeAllElements();
    }

    public static int DeleteClaimedMails()
    {
        int deletedCount = 0;
        for (int i = _mails.size() - 1; i >= 0; i--)
        {
            MailData mail = (MailData)_mails.elementAt(i);
            if (mail != null && (mail.claimed || mail.attachmentReceived || (!mail.hasAttachment && mail.isRead)))
            {
                _mails.removeElementAt(i);
                deletedCount++;
            }
        }
        return deletedCount;
    }

    public static int GetRemainDays(MailData mail)
    {
        if (mail == null) return 0;
        long remain = mail.expireAt - mSystem.currentTimeMillis();
        if (remain <= 0) return 0;
        long dayMs = 86400000L;
        return (int)((remain + dayMs - 1) / dayMs);
    }

    public static string GetAttachmentStatus(MailData mail)
    {
        if (mail == null || !mail.hasAttachment) return string.Empty;
        return mail.attachmentReceived ? "Đã nhận đính kèm" : "Có đính kèm chưa nhận";
    }

    public static void onMessage(Message msg)
    {
        try
        {
            sbyte sub = msg.reader().readByte();
            switch (sub)
            {
                case 1:
                    ReadMailList(msg);
                    break;
                case 2:
                    MarkMailRead(msg.reader().readInt());
                    break;
                case 3:
                    MarkMailClaimed(msg.reader().readInt());
                    break;
            }
        }
        catch (Exception ex)
        {
            Out.println("TinNhanMail.onMessage: " + ex.Message);
        }
    }

    private static void ReadMailList(Message msg)
    {
        _mails.removeAllElements();
        int count = msg.reader().readUnsignedByte();
        for (int i = 0; i < count; i++)
        {
            MailData mail = new MailData();
            mail.id = msg.reader().readInt();
            mail.title = msg.reader().readUTF();
            mail.isRead = msg.reader().readBoolean();
            mail.hasAttachment = msg.reader().readBoolean();
            mail.attachmentReceived = msg.reader().readBoolean();
            mail.claimed = mail.attachmentReceived;
            mail.receivedAt = msg.reader().readLong();
            mail.expireAt = msg.reader().readLong();
            mail.sender = msg.reader().available() > 0 ? msg.reader().readUTF() : "Hệ thống";
            mail.content = msg.reader().available() > 0 ? msg.reader().readUTF() : string.Empty;
            if (msg.reader().available() > 0)
            {
                ReadPhucLoiStyleAttachments(msg, mail);
                mail.hasAttachment = mail.attachments.size() > 0;
            }
            TinNhan.FormatMailContentWithAttachments(mail);
            _mails.addElement(mail);
        }
    }

    private static void ReadPhucLoiStyleAttachments(Message msg, MailData mail)
    {
        try
        {
            int currencyCount = msg.reader().readUnsignedByte();
            for (int i = 0; i < currencyCount; i++)
            {
                int iconId = msg.reader().readInt();
                long amount = msg.reader().readLong();
                if (amount > 0L) mail.attachments.addElement(CreateCurrencyAttachment(iconId, amount));
            }

            if (msg.reader().available() <= 0) return;
            int itemCount = msg.reader().readUnsignedByte();
            for (int i = 0; i < itemCount; i++)
            {
                MailAttachment att = ReadPhucLoiStyleItemAttachment(msg);
                if (att != null) mail.attachments.addElement(att);
            }
        }
        catch (Exception ex)
        {
            Out.println("TinNhanMail.ReadAttachments: " + ex.Message);
        }
    }

    private static MailAttachment ReadPhucLoiStyleItemAttachment(Message msg)
    {
        short tpl = msg.reader().readShort();
        int upgrade = msg.reader().readByte();
        bool isLock = msg.reader().readBoolean();
        long expires = msg.reader().readLong();
        int sys = msg.reader().readByte();
        int optionCount = msg.reader().readUnsignedByte();
        MyVector options = new MyVector();
        for (int i = 0; i < optionCount; i++)
        {
            int optionId = msg.reader().readUnsignedByte();
            int param = msg.reader().readInt();
            ItemOption option = CreateItemOption(optionId, param);
            if (option != null) options.addElement(option);
        }
        int quantity = msg.reader().readInt();
        return CreateItemAttachment(tpl, quantity, upgrade, sys, isLock, expires, 0, options);
    }

    private static ItemOption CreateItemOption(int optionId, int param)
    {
        if (GameScr.iOptionTemplates == null || optionId < 0 || optionId >= GameScr.iOptionTemplates.Length) return null;
        ItemOption option = new ItemOption();
        option.optionTemplate = GameScr.iOptionTemplates[optionId];
        option.param = param;
        return option.optionTemplate != null ? option : null;
    }

    private static MailAttachment CreateCurrencyAttachment(int iconId, long amount)
    {
        return new MailAttachment
        {
            isCurrency = true,
            iconId = iconId,
            label = mSystem.FormatCompactMoney(amount),
            amount = amount
        };
    }

    private static MailAttachment CreateItemAttachment(short templateId, int quantity, int upgrade, int sys, bool isLock,
        long expires, int saleCoinLock, MyVector options)
    {
        ItemTemplate template = ItemTemplates.get(templateId);
        if (template == null)
        {
            return new MailAttachment
            {
                iconId = templateId,
                label = quantity > 1 ? quantity.ToString() : string.Empty
            };
        }

        Item item = new Item();
        item.template = template;
        item.itemId = templateId;
        item.typeUI = 3;
        item.quantity = System.Math.Max(1, quantity);
        item.upgrade = upgrade;
        item.sys = sys;
        item.isLock = isLock;
        item.expires = expires == 0L ? -1L : expires;
        item.saleCoinLock = saleCoinLock;
        item.options = options != null && options.size() > 0 ? options : null;

        return new MailAttachment
        {
            iconId = template.iconID,
            label = item.quantity > 1 ? item.quantity.ToString() : string.Empty,
            item = item
        };
    }

    private static MailData FindMail(int id)
    {
        for (int i = 0; i < _mails.size(); i++)
        {
            MailData mail = (MailData)_mails.elementAt(i);
            if (mail != null && mail.id == id) return mail;
        }
        return null;
    }

    private static void RemoveExpired()
    {
        long now = mSystem.currentTimeMillis();
        for (int i = _mails.size() - 1; i >= 0; i--)
        {
            MailData mail = (MailData)_mails.elementAt(i);
            if (mail != null && mail.expireAt <= now)
            {
                _mails.removeElementAt(i);
            }
        }
    }
}
