using System;
namespace W2.TanSatLocal
{
    // This instance belongs to the owning GameScr, never the root Handle worker.
    internal sealed class Handle
    {
        private readonly TanSat farm = new TanSat();
        private Char actor;
        private int actorRevision;
        private long nextTick, manualUntil;
        internal bool Active => actor != null;
        internal TanSat CaveJob() => Active ? farm : null;
        internal static long Now => (long)(global::System.Diagnostics.Stopwatch.GetTimestamp() * (1000.0 / global::System.Diagnostics.Stopwatch.Frequency));

        internal bool Start(int templateId = -1, int mobId = -1)
        {
            if (!Session_ME.connected || !(GameCanvas.currentScreen is GameScr) || GameCanvas.isLoading || Char.ischangingMap) return false;
            Char me = Char.getMyChar();
            if (me == null || !me.isHuman) return false;
            actor = me;
            actorRevision = Session_ME.CombatActorRevision;
            nextTick = manualUntil = 0;
            farm.update(templateId, mobId);
            return true;
        }

        private bool Owner() => Active && Session_ME.connected &&
            Session_ME.CombatActorRevision == actorRevision &&
            global::System.Object.ReferenceEquals(actor, Char.getMyChar());

        internal void Stop()
        {
            actor = null;
            farm.ResetPending();
        }

        internal void ManualOverride()
        {
            if (!Active) return;
            manualUntil = Now + 650L;
            farm.ManualOverride(manualUntil + 2000L);
        }

        internal void LeavingMap()
        {
            if (Owner()) farm.LeavingMap();
        }

        internal void LoadedMap()
        {
            if (Owner()) farm.LoadedMap();
        }

        internal void CancelZone()
        {
            if (Owner()) farm.ResetPending();
        }

        internal bool AcceptZones(int[] zones) => Owner() && farm.AcceptZones(zones);

        internal void Tick()
        {
            if (!Owner()) { Stop(); return; }
            if (!(GameCanvas.currentScreen is GameScr) || GameCanvas.isLoading || Char.ischangingMap) return;
            GameScr screen = GameScr.gI();
            if (screen == null) return;
            screen.TabFarmUiState(out bool gameOwnsInput, out bool uiOwnsInput, out bool blocksFarm);
            bool dead = Auto.isDie(actor);
            bool nativeKeyLock = Char.isLockKey || actor.isLockAttack;
            bool hardBlock = blocksFarm || actor.isCaptcha || InfoDlg.isLock;
            long now = Now;
            if (screen.TabFarmManualZoneUi() || (gameOwnsInput && !hardBlock && !nativeKeyLock && ManualKeys()))
            {
                ManualOverride();
                return;
            }
            if (now < nextTick || now < manualUntil) return;
            nextTick = now + 100;
            if (farm.AdvancePending(!hardBlock && !nativeKeyLock && !dead)) return;
            if (hardBlock || (!dead && nativeKeyLock) || (dead && uiOwnsInput)) return;
            farm.Run();
        }

        private static bool ManualKeys()
        {
            return GameCanvas.isPointerDown || GameCanvas.isPointerJustRelease ||
                GameCanvas.keyHold[Key.NUM2] || GameCanvas.keyHold[Key.NUM4] || GameCanvas.keyHold[Key.NUM6] ||
                GameCanvas.keyHold[22] || GameCanvas.keyHold[23] || GameCanvas.keyHold[24] ||
                GameCanvas.keyPressedz[5] || GameCanvas.keyPressedz[20] ||
                GameCanvas.keyPressedz[14] || GameCanvas.keyPressedz[15];
        }

        // The same leading token and optional unsigned decimal as root ChatMod.
        internal static bool ParseChat(string text, out bool stop, out int templateId, out string feedback)
        {
            stop = false;
            templateId = -1;
            feedback = null;
            if (global::System.String.IsNullOrEmpty(text)) return false;
            string raw = text.Trim();
            int i = 0;
            while (i < raw.Length && raw[i] != ' ' && !(raw[i] >= '0' && raw[i] <= '9')) i++;
            string command = raw.Substring(0, i).ToLower();
            if (command != "ts" && command != "tsa" && command != "tsx" && command != "e" && command != "pe") return false;
            if (command == "e" || command == "pe")
            {
                stop = true;
                feedback = "End Auto";
                return true;
            }
            while (i < raw.Length && raw[i] == ' ') i++;
            int start = i;
            while (i < raw.Length && raw[i] >= '0' && raw[i] <= '9') i++;
            int n = -1;
            bool hasNum = i > start && int.TryParse(raw.Substring(start, i - start), out n);
            if (command != "tsa" && hasNum && Mob.MobContain(n))
            {
                templateId = n;
                feedback = command == "tsx" ? "Tàn sát id " + n + ": " + Mob.MobName(n) : "Tàn sát: " + Mob.MobName(n);
            }
            else if (command == "ts" && hasNum && n > 0)
            {
                for (int index = 0; index < GameScr.vMob.size(); index++)
                {
                    Mob mob = GameScr.vMob.elementAt(index) as Mob;
                    if (mob == null || mob.level != n) continue;
                    templateId = mob.templateId;
                    feedback = "Tàn sát lv " + n + ": " + Mob.MobName(templateId);
                    break;
                }
            }
            if (feedback == null) feedback = "Tàn sát: all";
            return true;
        }
    }
}
