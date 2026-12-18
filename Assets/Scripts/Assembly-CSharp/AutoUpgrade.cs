using System;

public static class AutoUpgrade
{

    public sealed class __TabState
    {
        public bool isRunning;
        public int targetLevel;
        public int attemptCount;
        public int successCount;
        public bool waitingResponse;
        public long lastActionMs;
        public long waitStartMs;
        public Item pendingUnlockItem;
        public int pendingTargetLevel;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_AutoUpgrade;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_AutoUpgrade = s;
            }
            return s;
        }
    }
    public const int AUTO_UPGRADE_GOLD_FEE = 2000;
    public const int MAX_TARGET_LEVEL = 16;
    public const long STEP_DELAY_MS = 380L;
    public const long RESPONSE_TIMEOUT_MS = 5000L;

    private const int NO_INSURANCE_NEEDED = -2;

    // Ưu tiên từ bậc thấp nhất hợp lệ lên bậc cao hơn nếu hết bậc thấp (theo đúng quy tắc Server Char.upgradeItem)
    private static readonly int[] BH_FOR_LV5_TO_7 = new int[5] { 242, 284, 285, 475, 1393 };
    private static readonly int[] BH_FOR_LV9_TO_11 = new int[4] { 284, 285, 475, 1393 };
    private static readonly int[] BH_FOR_LV13 = new int[3] { 285, 475, 1393 };
    private static readonly int[] BH_FOR_LV15 = new int[2] { 475, 1393 };
    public static ref bool isRunning => ref _S.isRunning;
    public static ref int targetLevel => ref _S.targetLevel;
    public static ref int attemptCount => ref _S.attemptCount;
    public static ref int successCount => ref _S.successCount;
    private static ref bool waitingResponse => ref _S.waitingResponse;
    private static ref long lastActionMs => ref _S.lastActionMs;
    private static ref long waitStartMs => ref _S.waitStartMs;
    private static ref Item pendingUnlockItem => ref _S.pendingUnlockItem;
    private static ref int pendingTargetLevel => ref _S.pendingTargetLevel;

    public static int GetEffectiveUpMax(Item item)
    {
        if (item == null || item.template == null)
        {
            return 0;
        }
        int id = item.template.id;
        if (id == 712 || id == 713 || (id >= 746 && id <= 752) || id == 715 || id == 716 || (id >= 753 && id <= 759))
        {
            return MAX_TARGET_LEVEL;
        }
        if (id == 711)
        {
            return 12;
        }
        int lvl = item.template.level;
        if (lvl < 10)
        {
            return 0;
        }
        if (lvl < 20)
        {
            return 4;
        }
        if (lvl < 40)
        {
            return 8;
        }
        if (lvl < 50)
        {
            return 12;
        }
        if (lvl < 60)
        {
            return 14;
        }
        return MAX_TARGET_LEVEL;
    }

    public static bool CanAutoUpgradeItem(Item item)
    {
        if (item == null || item.template == null)
        {
            return false;
        }
        bool isClothe = item.isTypeClothe() || item.template.id == 711;
        bool isValidKind = isClothe || item.isTypeAdorn() || item.isTypeWeapon();
        if (!isValidKind)
        {
            return false;
        }
        if (item.template.id != 711 && (item.template.level < 10 || item.template.type >= 10))
        {
            return false;
        }
        int upMax = GetEffectiveUpMax(item);
        return upMax > 0 && item.upgrade < upMax;
    }

    public static void PromptTargetLevel(Item item)
    {
        Stop(null);
        if (!CanAutoUpgradeItem(item))
        {
            GameCanvas.msgdlg.setInfo(mResources.BODY_NOTUPGRADE, null, new Command(mResources.CLOSE, 2), null);
            GameCanvas.msgdlg.show();
            return;
        }
        int maxTarget = System.Math.Min(MAX_TARGET_LEVEL, GetEffectiveUpMax(item));
        if (item.upgrade >= maxTarget)
        {
            GameCanvas.msgdlg.setInfo(mResources.BODY_MAXUPGRADE, null, new Command(mResources.CLOSE, 2), null);
            GameCanvas.msgdlg.show();
            return;
        }
        string title = "Cấp mục tiêu (" + (item.upgrade + 1) + "-" + maxTarget + ", phí 2k lượng/lần)";
        Command ok = new Command(mResources.OK, 111023, item);
        GameCanvas.inputDlg.show(title, ok, TField.INPUT_TYPE_NUMERIC);
        GameCanvas.inputDlg.tfInput.setText(maxTarget + string.Empty);
    }

    public static void OnTargetLevelInput(Item item)
    {
        string raw = (GameCanvas.inputDlg != null && GameCanvas.inputDlg.tfInput != null)
            ? GameCanvas.inputDlg.tfInput.getText().Trim()
            : string.Empty;
        GameCanvas.endDlg();
        if (!CanAutoUpgradeItem(item))
        {
            return;
        }
        int maxTarget = System.Math.Min(MAX_TARGET_LEVEL, GetEffectiveUpMax(item));
        int parsed;
        if (!int.TryParse(raw, out parsed) || parsed <= item.upgrade || parsed > maxTarget)
        {
            GameCanvas.startOKDlg("Vui lòng nhập cấp hợp lệ từ " + (item.upgrade + 1) + " đến " + maxTarget + ".");
            return;
        }
        if (!item.isLock)
        {
            pendingUnlockItem = item;
            pendingTargetLevel = parsed;
            GameCanvas.startYesNoDlg(
                "Trang bị sẽ bị khóa khi nâng cấp. Bắt đầu Auto lên +" + parsed + " (phí 2.000 lượng/lần)?",
                new Command(mResources.YES, 111024),
                new Command(mResources.NO, 1));
            return;
        }
        BeginAuto(item, parsed);
    }

    public static void ConfirmStartUnlocked()
    {
        Item item = pendingUnlockItem;
        int target = pendingTargetLevel;
        pendingUnlockItem = null;
        pendingTargetLevel = 0;
        GameCanvas.endDlg();
        if (item == null || target <= 0)
        {
            return;
        }
        BeginAuto(item, target);
    }

    public static void BeginAuto(Item item, int target)
    {
        Char me = Char.getMyChar();
        if (!GameScr.isPaintUpGrade || me == null || me.arrItemBag == null || item == null)
        {
            return;
        }
        if (GameScr.arrItemUpGrade == null)
        {
            GameScr.arrItemUpGrade = new Item[18];
        }
        ReturnTrayMaterialsToBag();
        if (GameScr.itemUpGrade != null && GameScr.itemUpGrade != item)
        {
            int oldIdx = GameScr.itemUpGrade.indexUI;
            if (oldIdx >= 0 && oldIdx < me.arrItemBag.Length)
            {
                me.arrItemBag[oldIdx] = GameScr.itemUpGrade;
            }
            GameScr.itemUpGrade = null;
        }
        if (item.indexUI >= 0 && item.indexUI < me.arrItemBag.Length && me.arrItemBag[item.indexUI] == item)
        {
            me.arrItemBag[item.indexUI] = null;
        }
        GameScr.itemUpGrade = item;
        GameScr.indexMenu = 0;
        GameScr.indexTitle = 1;
        GameScr.indexSelect = 0;
        GameScr.isPaintItemInfo = false;

        isRunning = true;
        targetLevel = target;
        attemptCount = 0;
        successCount = 0;
        waitingResponse = false;
        lastActionMs = 0L;
        waitStartMs = 0L;

        GameScr.gI().updateCommandForUI();
        InfoMe.addInfo("Bắt đầu Auto đập lên +" + target + " (2.000 lượng/lần)...", 20, mFont.tahoma_7_yellow);
    }

    public static void Stop(string reason)
    {
        bool wasRunning = isRunning;
        isRunning = false;
        waitingResponse = false;
        pendingUnlockItem = null;
        pendingTargetLevel = 0;
        ReturnTrayMaterialsToBag();
        if (wasRunning && GameScr.isPaintUpGrade && GameScr.gI() != null)
        {
            GameScr.gI().updateCommandForUI();
        }
        if (!string.IsNullOrEmpty(reason))
        {
            InfoMe.addInfo(reason, 25, mFont.tahoma_7_yellow);
        }
    }

    public static void OnUpgradeResponse(bool isSuccess)
    {
        if (!isRunning)
        {
            return;
        }
        waitingResponse = false;
        lastActionMs = mSystem.currentTimeMillis();
        if (isSuccess)
        {
            successCount++;
        }
        Item eq = GameScr.itemUpGrade;
        if (eq == null)
        {
            Stop("Đã dừng Auto nâng cấp.");
            return;
        }
        int maxCap = System.Math.Min(MAX_TARGET_LEVEL, GetEffectiveUpMax(eq));
        if (eq.upgrade >= targetLevel || eq.upgrade >= maxCap)
        {
            Stop("Auto nâng cấp hoàn tất! Đạt +" + eq.upgrade + " sau " + attemptCount + " lần đập.");
            return;
        }
        if (GameScr.isPaintUpGrade && GameScr.gI() != null)
        {
            GameScr.gI().updateCommandForUI();
        }
    }

    public static void OnServerError(string message)
    {
        if (!isRunning)
        {
            return;
        }
        string msg = !string.IsNullOrEmpty(message) ? ("Dừng Auto: " + message) : "Đã dừng Auto nâng cấp.";
        Stop(msg);
    }

    public static void Update()
    {
        if (!isRunning)
        {
            return;
        }
        try
        {
            Char me = Char.getMyChar();
            if (!GameScr.isPaintUpGrade || GameScr.itemUpGrade == null || GameScr.arrItemUpGrade == null || me == null || me.arrItemBag == null)
            {
                Stop(null);
                return;
            }
            if (me.cHP <= 0 || me.statusMe == 14 || me.statusMe == 5)
            {
                Stop("Dừng Auto: nhân vật không ở trạng thái nâng cấp.");
                return;
            }
            Item eq = GameScr.itemUpGrade;
            int u = eq.upgrade;
            int maxCap = System.Math.Min(MAX_TARGET_LEVEL, GetEffectiveUpMax(eq));
            if (u >= targetLevel || u >= maxCap)
            {
                Stop("Auto nâng cấp hoàn tất! Đạt +" + u + " sau " + attemptCount + " lần đập.");
                return;
            }

            long now = mSystem.currentTimeMillis();
            if (waitingResponse)
            {
                if (now - waitStartMs >= RESPONSE_TIMEOUT_MS)
                {
                    Stop("Dừng Auto: quá thời gian chờ phản hồi máy chủ.");
                }
                return;
            }
            if (lastActionMs > 0L && now - lastActionMs < STEP_DELAY_MS)
            {
                return;
            }

            ReturnTrayMaterialsToBag();

            long denom;
            long coinNeed;
            int maxPct;
            long goldNeed;
            if (!ResolveUpgradeRequirements(eq, u, GameScr.isPaintUpGradeGold, out denom, out coinNeed, out maxPct, out goldNeed))
            {
                Stop("Dừng Auto: không thể tính dữ liệu nâng cấp cho cấp +" + u + ".");
                return;
            }

            if (coinNeed > me.xu + me.yen)
            {
                Stop("Dừng Auto: không đủ Yên/Xu để nâng cấp!");
                return;
            }
            if (goldNeed > me.luong)
            {
                Stop("Dừng Auto: không đủ Lượng (cần " + NinjaUtil.numberToString(goldNeed + string.Empty) + " lượng)!");
                return;
            }

            int bhBagIdx = FindInsuranceForUpgrade(me.arrItemBag, eq.indexUI, u);
            if (bhBagIdx == -1)
            {
                Stop("Dừng Auto: đã hết bảo hiểm phù hợp cho cấp +" + u + "!");
                return;
            }

            int trayLen = GameScr.arrItemUpGrade.Length;
            int maxCrystalSlots = (bhBagIdx >= 0) ? (trayLen - 1) : trayLen;
            int[] crystalIndices = PickCrystalsForMaxPercent(me.arrItemBag, eq.indexUI, bhBagIdx, denom, maxPct, maxCrystalSlots);
            if (crystalIndices == null || crystalIndices.Length == 0)
            {
                Stop("Dừng Auto: không đủ đá đạt tỷ lệ tối đa (" + maxPct + "%) cho cấp +" + u + "!");
                return;
            }

            int slot = 0;
            if (bhBagIdx >= 0)
            {
                GameScr.arrItemUpGrade[slot++] = me.arrItemBag[bhBagIdx];
                me.arrItemBag[bhBagIdx] = null;
            }
            for (int i = 0; i < crystalIndices.Length && slot < trayLen; i++)
            {
                int idx = crystalIndices[i];
                GameScr.arrItemUpGrade[slot++] = me.arrItemBag[idx];
                me.arrItemBag[idx] = null;
            }

            attemptCount++;
            waitingResponse = true;
            waitStartMs = now;
            Service.gI().upgradeItemAuto(eq, GameScr.arrItemUpGrade, GameScr.isPaintUpGradeGold);
        }
        catch (Exception ex)
        {
            Out.println("[AutoUpgrade] Update err: " + ex.Message);
            Stop("Dừng Auto: xảy ra lỗi nội bộ.");
        }
    }

    public static void PaintStatus(mGraphics g, int x, int y)
    {
        if (!isRunning || GameScr.itemUpGrade == null)
        {
            return;
        }
        string txt = "Auto: +" + GameScr.itemUpGrade.upgrade + " -> +" + targetLevel + " (" + attemptCount + " lần | 2k Lượng)";
        mFont.tahoma_7_green.drawString(g, txt, x, y, mFont.LEFT);
    }

    public static void ReturnTrayMaterialsToBag()
    {
        Char me = Char.getMyChar();
        if (me == null || me.arrItemBag == null || GameScr.arrItemUpGrade == null)
        {
            return;
        }
        for (int i = 0; i < GameScr.arrItemUpGrade.Length; i++)
        {
            Item it = GameScr.arrItemUpGrade[i];
            if (it != null)
            {
                if (it.indexUI >= 0 && it.indexUI < me.arrItemBag.Length && me.arrItemBag[it.indexUI] == null)
                {
                    me.arrItemBag[it.indexUI] = it;
                }
                GameScr.arrItemUpGrade[i] = null;
            }
        }
    }

    public static bool ResolveUpgradeRequirements(Item eq, int u, bool isGold, out long denom, out long coinNeed, out int maxPct, out long goldNeed)
    {
        denom = 0L;
        coinNeed = 0L;
        maxPct = 0;
        goldNeed = 0L;
        if (eq == null || eq.template == null || u < 0)
        {
            return false;
        }
        if (GameScr.maxPercents == null || u >= GameScr.maxPercents.Length)
        {
            return false;
        }
        maxPct = GameScr.maxPercents[u];
        if (eq.isTypeClothe() || eq.template.id == 711)
        {
            if (GameScr.upClothe == null || u >= GameScr.upClothe.Length || GameScr.coinUpClothes == null || u >= GameScr.coinUpClothes.Length)
            {
                return false;
            }
            denom = GameScr.upClothe[u];
            coinNeed = GameScr.coinUpClothes[u];
        }
        else if (eq.isTypeAdorn())
        {
            if (GameScr.upAdorn == null || u >= GameScr.upAdorn.Length || GameScr.coinUpAdorns == null || u >= GameScr.coinUpAdorns.Length)
            {
                return false;
            }
            denom = GameScr.upAdorn[u];
            coinNeed = GameScr.coinUpAdorns[u];
        }
        else if (eq.isTypeWeapon())
        {
            if (GameScr.upWeapon == null || u >= GameScr.upWeapon.Length || GameScr.coinUpWeapons == null || u >= GameScr.coinUpWeapons.Length)
            {
                return false;
            }
            denom = GameScr.upWeapon[u];
            coinNeed = GameScr.coinUpWeapons[u];
        }
        else
        {
            return false;
        }
        long baseGold = 0L;
        if (isGold)
        {
            if (GameScr.goldUps == null || u >= GameScr.goldUps.Length)
            {
                return false;
            }
            baseGold = GameScr.goldUps[u];
        }
        goldNeed = baseGold + AUTO_UPGRADE_GOLD_FEE;
        return denom > 0L && maxPct > 0;
    }

    public static int FindInsuranceForUpgrade(Item[] bag, int excludeEquipIdx, int curUpgrade)
    {
        // Các mốc an toàn (+0..+4, +8, +12, +14): đập xịt không bị tụt cấp -> không bỏ bảo hiểm
        if (curUpgrade <= 4 || curUpgrade == 8 || curUpgrade == 12 || curUpgrade == 14 || curUpgrade >= 16)
        {
            return NO_INSURANCE_NEEDED;
        }
        int[] candidates;
        if (curUpgrade < 8)
        {
            candidates = BH_FOR_LV5_TO_7;
        }
        else if (curUpgrade < 12)
        {
            candidates = BH_FOR_LV9_TO_11;
        }
        else if (curUpgrade < 14)
        {
            candidates = BH_FOR_LV13;
        }
        else
        {
            candidates = BH_FOR_LV15;
        }
        if (bag == null)
        {
            return -1;
        }
        for (int c = 0; c < candidates.Length; c++)
        {
            int targetId = candidates[c];
            for (int i = 0; i < bag.Length; i++)
            {
                if (i == excludeEquipIdx)
                {
                    continue;
                }
                Item it = bag[i];
                if (it != null && it.template != null && it.template.type == 28 && it.template.id == targetId && it.quantity == 1)
                {
                    return i;
                }
            }
        }
        return -1;
    }

    public static int[] PickCrystalsForMaxPercent(Item[] bag, int excludeEquipIdx, int excludeBhIdx, long denom, int maxPct, int maxSlots)
    {
        if (bag == null || denom <= 0L || maxPct <= 0 || maxSlots <= 0)
        {
            return null;
        }
        long needPoints = (maxPct * denom + 99L) / 100L;
        if (needPoints < 1L)
        {
            needPoints = 1L;
        }

        // Gom chỉ số từng cấp đá (0..11) đang có trong hành trang
        int[][] buckets = new int[12][];
        int[] counts = new int[12];
        for (int i = 0; i < bag.Length; i++)
        {
            if (i == excludeEquipIdx || i == excludeBhIdx)
            {
                continue;
            }
            Item it = bag[i];
            if (it != null && it.template != null && it.template.type == 26 && it.template.id >= 0 && it.template.id <= 11 && it.quantity == 1)
            {
                counts[it.template.id]++;
            }
        }
        for (int id = 0; id < 12; id++)
        {
            buckets[id] = new int[counts[id]];
            counts[id] = 0;
        }
        for (int i = 0; i < bag.Length; i++)
        {
            if (i == excludeEquipIdx || i == excludeBhIdx)
            {
                continue;
            }
            Item it = bag[i];
            if (it != null && it.template != null && it.template.type == 26 && it.template.id >= 0 && it.template.id <= 11 && it.quantity == 1)
            {
                int id = it.template.id;
                buckets[id][counts[id]++] = i;
            }
        }

        int[] cursor = new int[12];
        long[] pts = new long[12];
        for (int id = 0; id < 12; id++)
        {
            pts[id] = (GameScr.crystals != null && id < GameScr.crystals.Length && GameScr.crystals[id] > 0)
                ? (long)GameScr.crystals[id]
                : (1L << (2 * id));
        }

        int[] chosen = new int[maxSlots];
        int chosenLen = 0;
        long totalPts = 0L;

        // Bước 1: Tham lam từ đá lớn nhất <= phần còn thiếu xuống nhỏ (tiết kiệm ô & không lố điểm)
        while (totalPts < needPoints && chosenLen < maxSlots)
        {
            long rem = needPoints - totalPts;
            int pickId = -1;
            for (int id = 11; id >= 0; id--)
            {
                if (cursor[id] < counts[id] && pts[id] <= rem)
                {
                    pickId = id;
                    break;
                }
            }
            if (pickId < 0)
            {
                break;
            }
            chosen[chosenLen++] = buckets[pickId][cursor[pickId]++];
            totalPts += pts[pickId];
        }

        // Bước 2: Bù phần dư bằng viên nhỏ nhất đang có >= phần còn thiếu (lãng phí ít nhất)
        if (totalPts < needPoints && chosenLen < maxSlots)
        {
            long rem = needPoints - totalPts;
            int pickId = -1;
            for (int id = 0; id <= 11; id++)
            {
                if (cursor[id] < counts[id] && pts[id] >= rem)
                {
                    pickId = id;
                    break;
                }
            }
            if (pickId >= 0)
            {
                chosen[chosenLen++] = buckets[pickId][cursor[pickId]++];
                totalPts += pts[pickId];
            }
        }

        // Bước 3: Dự phòng nếu không có viên đơn >= phần dư -> tiếp tục lấy từ lớn nhất đang có
        while (totalPts < needPoints && chosenLen < maxSlots)
        {
            int pickId = -1;
            for (int id = 11; id >= 0; id--)
            {
                if (cursor[id] < counts[id])
                {
                    pickId = id;
                    break;
                }
            }
            if (pickId < 0)
            {
                break;
            }
            chosen[chosenLen++] = buckets[pickId][cursor[pickId]++];
            totalPts += pts[pickId];
        }

        // Tối ưu chống lãng phí: nếu có 1 viên đá đơn >= needPoints mà tổng điểm <= phương án ghép nhiều viên -> dùng đúng 1 viên đó
        int bestSingleId = -1;
        for (int id = 0; id <= 11; id++)
        {
            if (counts[id] > 0 && pts[id] >= needPoints)
            {
                bestSingleId = id;
                break;
            }
        }
        if (bestSingleId >= 0)
        {
            long singlePts = pts[bestSingleId];
            if (chosenLen == 0 || totalPts < needPoints || singlePts < totalPts || (singlePts == totalPts && chosenLen > 1))
            {
                return new int[1] { buckets[bestSingleId][0] };
            }
        }

        if (chosenLen == 0 || (totalPts * 100L) / denom < maxPct)
        {
            return null;
        }
        if (chosenLen == chosen.Length)
        {
            return chosen;
        }
        int[] result = new int[chosenLen];
        Array.Copy(chosen, result, chosenLen);
        return result;
    }
}
