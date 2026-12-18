using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	public void actionPerform(int idAction, object p)
	{
		Item item = null;
		string empty = string.Empty;
		MyVector myVector = null;
		switch (idAction)
		{
		
		case 99901: // Làm mới danh sách gia tộc
			ClanList.refresh();
			break;
		case 99902: // Xin vào gia tộc đã chọn
			UnityEngine.Debug.LogError("[GameScr] actionPerform: 99902 (Xin vào)");
			ClanList.requestJoinSelected();
			break;
		case 99903:
			ClanList.clearJoinRequests();
			break;
		case 99904:
			ClanList.showJoinRequestMenu();
			break;
		case 99905:
			ClanList.answerSelectedJoinRequest(true);
			break;
		case 99906:
			ClanList.answerSelectedJoinRequest(false);
			break;
		case 20252:
			GameCanvas.endDlg();
			break;
		case 20251:
			GameCanvas.startOKDlg(mResources.textxoa);
			break;
		case 2025:
			GameCanvas.startYesNoDlg(mResources.hoixoa, new Command("yes", 20251), new Command("no", 20252));
			break;
		case 2003:
			if (indextabTrangbi == 0)
			{
				indextabTrangbi = 16;
				cmdTrangbi2.caption = mResources.tbi1;
				break;
			}
			indextabTrangbi = 0;
			cmdTrangbi2.caption = mResources.tbi2;
			if (!GameCanvas.isTouch)
			{
				left = new Command(mResources.SELECT, 11082);
			}
			break;
		case 2002:
			GameCanvas.endDlg();
			break;
		case 2001:
			GameCanvas.endDlg();
			Service.gI().throwItem(indexSelect);
			break;
		case 1100181:
			GameCanvas.startYesNoDlg(mResources.noti_reg, new Command(mResources.COUNTINUE, 1100182), new Command(mResources.NO, GameCanvas.instance, 8882, null));
			break;
		case 1100182:
			GameCanvas.currentDialog = null;
			GameCanvas.loginScr.switchToMe(true);
			break;
		case 110021:
                {
                    MyVector var0 = new MyVector();
                    var0.addElement(new Command("Lật Hình", 11000800));
                    var0.addElement(new Command("Set Time Lật", 11000802));
                    GameCanvas.menu.startAt(var0, 0);
                }
                break;
            case 11000800:
                GameCanvas.inputDlg.show("Nhập số phiếu cần lật", new Command("OK", 11000801), TField.INPUT_TYPE_NUMERIC);
                break;
            case 11000801:
                {
                    int lap = 0;
                    try
                    {
                        lap = int.Parse(GameCanvas.inputDlg.tfInput.getText());
                    }
                    catch (Exception) { }
                    GameCanvas.endDlg();
                    AutoLatHinh.Start(lap);
                    if (AutoLatHinh.bat)
                    {
                        Handle.Paint("Auto Lật " + lap + " Phiếu");
                    }
                }
                break;
            case 11000802:
                GameCanvas.inputDlg.show("Tốc Độ Lật Hình (ms)", new Command("OK", 11000803), TField.INPUT_TYPE_NUMERIC);
                break;
            case 11000803:
                {
                    long timeVal = AutoLatHinh.MIN_SAFE_DELAY_MS;
                    try
                    {
                        timeVal = long.Parse(GameCanvas.inputDlg.tfInput.getText());
                    }
                    catch (Exception) { }
                    if (timeVal < AutoLatHinh.MIN_SAFE_DELAY_MS)
                    {
                        timeVal = AutoLatHinh.MIN_SAFE_DELAY_MS;
                    }
                    AutoLatHinh.time = timeVal;
                    Handle.Paint("Tốc độ lật hình: " + AutoLatHinh.time + "ms");
                    GameCanvas.endDlg();
                }
                break;
        case 110022:
                gI().doOpenUI(4);
                break;
            case 110023:
                {
                    Char myCharDie = Char.getMyChar();
                    if (myCharDie != null && myCharDie.cHP > 0 && myCharDie.statusMe != 14 && myCharDie.statusMe != 5)
                    {
                        ChatPopup.addChatPopupMultiLine("[NSO] Tự sát", 1000, myCharDie);
                        Service.gI().requestSelfDie();
                    }
                    break;
                }
            case 110024:
                {
                    if (!Char.HasChangeZoneItem())
                    {
                        Npc npc2 = Char.FindNpc(13);
                        if (npc2 == null)
                        {
                            InfoMe.addInfo("Không thể chuyển khu tại đây");
                            break;
                        }
                        if (Math.abs(Char.getMyChar().cx - npc2.cx) > 22 || Math.abs(Char.getMyChar().cy - npc2.cy) > 22)
                        {
                            Char.Move(npc2.cx, npc2.cy);
                        }
                    }
                    Service.gI().openUIZone();
                    break;
                }	
		case 909090:
			doOpenUI(38);
			break;
		case 1:
			GameCanvas.endDlg();
			break;
		case 2:
			GameCanvas.endDlg();
			left = (center = null);
			updateCommandForUI();
			break;
		case 3:
			doCloseAlert();
			break;
		case 1000:
			Service.gI().rewardPB();
			resetButton();
			break;
		case 2000:
			Service.gI().rewardCT();
			resetButton();
			break;
		case 11000:
			actMenu();
			break;
		case 110001:
			doMenuInforMe();
			break;
		case 1100011:
			doBag();
			break;
		case 1100012:
			doskill();
			break;
		case 1100013:
			doTiemnangMe();
			break;
		case 1100014:
			doInfo();
			break;
		case 1100015:
			doTrangbi();
			break;
		case 1100016:
			doThucuoi();
			break;
		case 1100017:
			doBiJuu();
			break;
		case 110002:
			doShowMap();
			break;
		case 110003:
			doMenusynthesis();
			break;
		case 1100032:
			doShowTaskUI();
			break;
		case 1100033:
			if (Char.getMyChar().cClanName.Equals(string.Empty))
			{
				doClanList();
			}
			else
			{
				domenuClan();
			}
			break;
		case 1100034:
			domenuLucky_Draw();
			break;
		case 1100035:
			DCTK.open();
			break;
		case 110004:
			actMenu4();
			break;
		case 1100041:
			actMenu41();
			break;
		case 110005:
			doOpenUI(14);
			break;
		case 110006:
			actOrder();
			break;
		case 1100061:
			doShowFindTeamUI();
			break;
		case 1100062:
			doShowTeamUI();
			break;
		case 1100063:
			doShowFriendUI();
			break;
		case 1100064:
			doShowEnemiesUI();
			break;
		case 1100065:
			actsubMenuOrder();
			break;
		case 11000651:
			actsubMenuOrder_PK(1);
			break;
		case 11000652:
			actsubMenuOrder_PK(2);
			break;
		case 11000653:
			actsubMenuOrder_PK(3);
			break;
		case 1100067:
			domenuPrivateLock();
			break;
		case 11000671:
			GameCanvas.startYesNoDlg(mResources.ACTIVE_PROTECT_ACC, 88836, null, 8882, null);
			break;
		case 11000672:
			GameCanvas.inputDlg.tfInput.setMaxTextLenght(6);
			GameCanvas.inputDlg.show(mResources.INPUT_PRIVATE_PASS, new Command(mResources.ACCEPT, GameCanvas.instance, 88837, null), TField.INPUT_TYPE_NUMERIC);
			break;
		case 11000673:
			GameCanvas.input2Dlg.setTitle(mResources.OLD_PASS, mResources.NEW_PASS);
			GameCanvas.input2Dlg.tfInput.setMaxTextLenght(6);
			GameCanvas.input2Dlg.tfInput2.setMaxTextLenght(6);
			GameCanvas.input2Dlg.show(mResources.INPUT_PRIVATE_PASS, new Command(mResources.CLOSE, GameCanvas.instance, 8882, null), new Command(mResources.ACCEPT, GameCanvas.instance, 88838, null), TField.INPUT_TYPE_NUMERIC, TField.INPUT_TYPE_NUMERIC);
			break;
		case 11000674:
			GameCanvas.inputDlg.tfInput.setMaxTextLenght(6);
			GameCanvas.inputDlg.show(mResources.INPUT_PRIVATE_PASS, new Command(mResources.ACCEPT, GameCanvas.instance, 88839, null), TField.INPUT_TYPE_NUMERIC);
			break;
		case 1100068:
			doOpenUI(40);
			break;
		case 11000661:
			indexMenu = 0;
			doShowClan();
			break;
		case 11000662:
			indexMenu = 1;
			doShowClan();
			Service.gI().requestClanMember();
			break;
		case 11000663:
			indexMenu = 2;
			doShowClan();
			Service.gI().requestClanItem();
			break;
		case 11000664:
			indexMenu = 3;
			doShowClan();
			Service.gI().requestClanLog();
			break;
		case 11000665:
			isViewClanInvite = !isViewClanInvite;
			if (isViewClanInvite)
			{
				RMS.saveRMSInt(Char.getMyChar().cName + "vci", 1);
			}
			else
			{
				RMS.saveRMSInt(Char.getMyChar().cName + "vci", 0);
			}
			break;
		case 11000666:
			indexMenu = 4;
			doShowClan();
			Service.gI().requestClanItem();
			break;
		case 110007:
			doOpenUI(7);
			break;
		case 110008:
			doOpenUI(6);
			break;
		case 110009:
			doOpenUI(9);
			break;
		case 110010:
			doOpenUI(8);
			break;
		case 110011:
			doOpenUI(10);
			break;
		case 110012:
			doOpenUI(11);
			break;
		case 110013:
			doOpenUI(12);
			break;
		case 110014:
			doOpenUI(4);
			break;
		case 110015:
			doOpenUI(13);
			break;
		case 110016:
			Service.gI().openUIZone();
			break;
		case 110017:
			openUITrade();
			break;
		case 110018:
			doTinNhan();
			break;
		case 110019:
			changeTaskInfo();
			break;
		case 11001:
			Char.getMyChar().findNextFocusByKey();
			break;
		case 11002:
			actAddFriendAccept();
			break;
		case 11003:
			actSkillUpPoint();
			break;
		case 11004:
			actView(25);
			break;
		case 11005:
			actGangTayNuBuy();
			break;
		case 110051:
			actBuy(25);
			break;
		case 110052:
			actBuys(25);
			break;
		case 11006:
			actAddPotential();
			break;
		case 11007:
			actView(24);
			break;
		case 11008:
			actGangTayNamBuy();
			break;
		case 110081:
			actBuy(24);
			break;
		case 110082:
			actBuys(24);
			break;
		case 11009:
			actView(23);
			break;
		case 11010:
			actAoNuBuy();
			break;
		case 110101:
			actBuy(23);
			break;
		case 110102:
			actBuys(23);
			break;
		case 11011:
			actView(22);
			break;
		case 11012:
			actAoNamBuy();
			break;
		case 110121:
			actBuy(22);
			break;
		case 110122:
			actBuys(22);
			break;
		case 11013:
			actView(21);
			break;
		case 11014:
			actNonNuBuy();
			break;
		case 110141:
			actBuy(21);
			break;
		case 110142:
			actBuys(21);
			break;
		case 11015:
			actView(20);
			break;
		case 11016:
			actNonNamBuy();
			break;
		case 110161:
			actBuy(20);
			break;
		case 110162:
			actBuys(20);
			break;
		case 11017:
			actView(15);
			break;
		case 11018:
			actStoreLockBuy();
			break;
		case 110181:
			actBuy(15);
			break;
		case 110182:
			actBuys(15);
			break;
		case 11019:
			actView(14);
			break;
		case 11020:
			actStoreBuy();
			break;
		case 110201:
			actBuy(14);
			break;
		case 110202:
			actBuys(14);
			break;
		case 11021:
			svTitle = string.Empty;
			svAction = string.Empty;
			resetButton();
			break;
		case 11022:
			actBagSelectItem();
			break;
		case 110221:
			actBagSortItem();
			break;
		case 11023:
			actBagViewItemInfo();
			break;
		case 11024:
			actBagThrowItem();
			break;
		case 110244:
			actBagSplitItem();
			break;
		case 11025:
			doCloseItemInfo();
			break;
		case 11026:
			actBagUseItem();
			break;
		 case 110261:
                actBagUseAllItem();
                break;
            case 110262:
                Item var9;
                if ((var9 = getItemFocus(3)) != null)
                {
                    addAutoUse((int)var9.template.id);
                }

                return;
            case 110263:
                Item var10;
                if ((var10 = getItemFocus(3)) != null)
                {
                    removeAutoUse(var10.template.id);
                }



                return;	
		case 11027:
			actTradeSelectInList();
			break;
		case 11028:
			actTradeSelectInBag();
			break;
		case 11029:
			actTradeSelectItem();
			break;
		case 11030:
			actTradeViewItemInfo();
			break;
		case 11032:
			actTradeLock();
			break;
		case 11033:
			actTradeAccept();
			break;
		case 11034:
			actUpgradeMoveOut();
			break;
		case 11035:
			actSplitMoveOut();
			break;
		case 11036:
			actionCoinTrade();
			break;
		case 110361:
			actionCoinTradeAccept();
			break;
		case 11037:
			actTradeMoveOut();
			break;
		case 11038:
			actDead();
			GameCanvas.isPointerJustRelease = false;
			break;
		case 110382:
			Service.gI().returnTownFromDead();
			break;
		case 110383:
			Service.gI().wakeUpFromDead();
			break;
		case 110391:
			actmenuAttack(1);
			break;
		case 110392:
			actmenuAttack(2);
			break;
		case 110393:
			actmenuAttack(3);
			break;
		case 110394:
			actmenuAttack(4);
			break;
		case 110395:
			actmenuAttack(5);
			break;
		case 110396:
			actmenuAttack(6);
			break;
		case 110397:
			actmenuAttack(7);
			break;
		case 110398:
			actmenuAttack(8);
			break;
		case 110399:
			actmenuAttack(9);
			break;
		case 1103991:
			actmenuAttack(10);
			break;
		case 11040:
			actleftItemInfo();
			break;
		case 11041:
			actrightItemInfo();
			break;
		case 11042:
			actCoinOut();
			break;
		case 11043:
			actCoinIn();
			break;
		case 11044:
			domenuFriendLeft();
			break;
		case 110441:
			doAddFriend();
			break;
		case 11045:
			domenuFindTeam();
			break;
		case 110451:
			actInputTeam();
			break;
		case 110452:
			actRefreshFindTeam();
			break;
		case 11046:
			domenuFindTeamCenter();
			break;
		case 11047:
			domenuTeamLeft();
			break;
		case 110471:
			actCreateTeam();
			break;
		case 11048:
			actBoxSort();
			break;
		case 11049:
			actionCoinOut();
			break;
		case 11050:
			actionCoinIn();
			break;
		case 11051:
			actUseItem();
			break;
		case 11052:
		{
			Item item13 = (Item)p;
			Service.gI().useItemChangeMap(item13.indexUI, GameCanvas.menu.menuSelectedItem);
			break;
		}
		case 11053:
		{
			Item itemBag = (Item)p;
			doItemChangeMap(itemBag);
			break;
		}
		case 110531:
		{
			Item item12 = (Item)p;
			Service.gI().useItemChangeMap(item12.indexUI, GameCanvas.menu.menuSelectedItem + 3);
			break;
		}
		case 11054:
			doOpenUIZone();
			break;
		case 11055:
		{
			Item item11 = (Item)p;
			doActionBuy(item11);
			break;
		}
		case 110561:
			GameCanvas.endDlg();
			updateCommandForUI();
			break;
		case 110562:
		{
			Item item10 = (Item)p;
			doActionSaleOk(item10);
			break;
		}
		case 11057:
		{
			Npc npc3 = (Npc)p;
			Service.gI().getTask(npc3.template.npcTemplateId, GameCanvas.menu.menuSelectedItem, -1);
			break;
		}
		case 11058:
		{
			Item item9 = p as Item;
			GameCanvas.endDlg();
			int qtySale;
			if (item9 != null && !item9.isdontSale() && int.TryParse(GameCanvas.inputDlg.tfInput.getText(), out qtySale) && qtySale > 0 && qtySale <= item9.quantity)
			{
				Service.gI().saleItem(item9.indexUI, qtySale);
			}
			break;
		}
		case 11059:
			actdoChooseSkill();
			break;
		case 11060:
			actdoMiniInfo();
			break;
		case 11061:
		{
			Item item8 = (Item)p;
			actSaleConfirm(item8);
			break;
		}
		case 11062:
			upPearl();
			break;
		case 11063:
			actConfirmUpgrade();
			break;
		case 11064:
			Service.gI().upPotential(indexMenu == 1 ? indexTiemNang - 1 : indexTitle - 1, 1);
			setLCR();
			break;
		case 11065:
			doUpPotential();
			break;
		case 11066:
			doCloseAlert();
				ChatTextField.gI().center = null;
			break;
		case 11067:
			if (TileMap.zoneID != indexSelect)
			{
				Service.gI().requestChangeZone(indexSelect, indexItemUse);
			}
			else
			{
				InfoMe.addInfo(mResources.ZONE_HERE);
			}
			break;
		case 11068:
			empty = (string)p;
			actOpenWeb(empty);
			break;
		case 11069:
			actOpenWebCancel();
			break;
		case 11070:
		{
			Party pt = (Party)p;
			actRefresh_TeamLeader(pt);
			break;
		}
		case 110701:
			Service.gI().outParty();
			break;
		case 110702:
			Service.gI().lockParty(true);
			break;
		case 110703:
			Service.gI().lockParty(false);
			break;
		case 110704:
			isAutoAcceptPartyRequest = !isAutoAcceptPartyRequest;
			SaveAutoSettings();
			autoAcceptPendingPartyRequests();
			refreshTeam();
			actPartyAutoAcceptConfig();
			break;
		case 110705:
			actPartyAutoAcceptClassMenu();
			break;
		case 110706:
			GameCanvas.inputDlg.show("Duyệt từ level", new Command(mResources.OK, 110709), TField.INPUT_TYPE_NUMERIC);
			break;
		case 110707:
			GameCanvas.inputDlg.show("Duyệt đến level", new Command(mResources.OK, 110710), TField.INPUT_TYPE_NUMERIC);
			break;
		case 110708:
			autoAcceptPartySameClan = !autoAcceptPartySameClan;
			SaveAutoSettings();
			autoAcceptPendingPartyRequests();
			refreshTeam();
			actPartyAutoAcceptConfig();
			break;
		case 110709:
			actSetPartyAutoAcceptLevel(true);
			break;
		case 110710:
			actSetPartyAutoAcceptLevel(false);
			break;
		case 110711:
			actPartyAutoAcceptConfig();
			break;
		case 110714:
			autoAcceptPartyClass = (int)p;
			SaveAutoSettings();
			autoAcceptPendingPartyRequests();
			refreshTeam();
			actPartyAutoAcceptConfig();
			break;
		case 11071:
			Service.gI().outParty();
			break;
		case 11072:
			actSaleItem();
			break;
		case 110721:
		{
			Item sale1 = (Char.getMyChar() != null && Char.getMyChar().arrItemBag != null && indexSelect >= 0 && indexSelect < Char.getMyChar().arrItemBag.Length) ? Char.getMyChar().arrItemBag[indexSelect] : null;
			if (sale1 != null && !sale1.isdontSale())
			{
				Service.gI().saleItem(sale1.indexUI, 1);
			}
			break;
		}
		case 110722:
		{
			Item sale2 = (Char.getMyChar() != null && Char.getMyChar().arrItemBag != null && indexSelect >= 0 && indexSelect < Char.getMyChar().arrItemBag.Length) ? Char.getMyChar().arrItemBag[indexSelect] : null;
			if (sale2 != null && !sale2.isdontSale())
			{
				actionSale(sale2);
			}
			break;
		}
		case 110723:
		{
			Item saleAll = (Char.getMyChar() != null && Char.getMyChar().arrItemBag != null && indexSelect >= 0 && indexSelect < Char.getMyChar().arrItemBag.Length) ? Char.getMyChar().arrItemBag[indexSelect] : null;
			if (saleAll != null && !saleAll.isdontSale() && saleAll.quantity > 0)
			{
				Service.gI().saleItem(saleAll.indexUI, saleAll.quantity);
			}
			break;
		}
		case 11073:
		{
			Item saleSingle = (Char.getMyChar() != null && Char.getMyChar().arrItemBag != null && indexSelect >= 0 && indexSelect < Char.getMyChar().arrItemBag.Length) ? Char.getMyChar().arrItemBag[indexSelect] : null;
			if (saleSingle != null && !saleSingle.isdontSale())
			{
				actionSale(saleSingle);
			}
			break;
		}
		case 11074:
		{
			MyVector myVector4 = (MyVector)p;
			short port = short.Parse(string.Empty + myVector4.elementAt(0));
			string syntax = string.Empty + myVector4.elementAt(1);
			actSendSMSLeft(port, syntax);
			break;
		}
		case 11075:
			actSendSMSRight();
			break;
		case 11076:
			empty = (string)p;
			Service.gI().addParty(empty);
			break;
		case 11077:
			empty = (string)p;
			actConfirmRemoveFriend(empty);
			break;
		case 110771:
			empty = (string)p;
			GameCanvas.endDlg();
			Service.gI().removeFriend(empty);
			break;
		case 11078:
			actSetEnemiesCommand();
			break;
		case 11079:
			actSetFriendCommand();
			break;
		case 110791:
			empty = (string)p;
			Service.gI().addParty(empty);
			break;
		case 110792:
			empty = (string)p;
			actSetDeleteFriend(empty);
			break;
		case 1107921:
			empty = (string)p;
			GameCanvas.endDlg();
			Service.gI().removeFriend(empty);
			actRemoveWaitAcceptFriend(empty);
			break;
		case 1107931:
			empty = (string)p;
			Service.gI().addFriend(empty);
			break;
		case 1107932:
			empty = (string)p;
			actRemoveWaitAcceptFriend(empty);
			break;
		case 11080:
			empty = (string)p;
			actSetPartyCommand(empty);
			break;
		case 110801:
			Service.gI().moveMember(indexRow);
			break;
		case 110802:
			Service.gI().changeTeamLeader(indexRow);
			break;
		case 110803:
			empty = (string)p;
			Service.gI().addFriend(empty);
			break;
		case 110804:
			viewMemberInfo();
			break;
		case 1108041:
			empty = (string)p;
			Service.gI().viewInfo(empty);
			gI().resetButton();
			break;
		case 110806:
			actAcceptPartyRequest();
			break;
		case 110807:
			actRejectPartyRequest();
			break;
		case 110808:
			actSetPartyRequestCommand();
			break;
		case 110809:
			actClearPartyRequestList();
			break;
		case 110805:
			viewMemberClanInfo();
			break;
		case 11081:
		{
			SkillTemplate skillTplGan = resolveSelectedSkillTemplate(p);
			actdoGan(skillTplGan);
			break;
		}
		case 110811:
		{
			SkillTemplate skillTemplate2 = resolveSelectedSkillTemplate(p);
			if (skillTemplate2 != null)
			{
				doSetKeySkill(skillTemplate2);
			}
			break;
		}
		case 110812:
		{
			SkillTemplate skillTemplate = resolveSelectedSkillTemplate(p);
			if (skillTemplate != null)
			{
				doSetOnScreenSkill(skillTemplate);
			}
			break;
		}
		case 11082:
			actTrangBiSelect();
			break;
		case 110821:
			Service.gI().itemBodyToBag(indexSelect + indextabTrangbi);
			break;
		case 11083:
			actView(5);
			break;
		case 11084:
			actdoUpPoint();
			break;
		case 110841:
			Service.gI().upPotential(indexMenu == 1 ? indexTiemNang - 1 : indexTitle - 1, 1);
			setLCR();
			break;
		case 110842:
			doUpPotential();
			break;
		case 11085:
		{
			Item item7 = (Item)p;
			actBuyQuanNam(item7);
			break;
		}
		case 110851:
		{
			Item item6 = (Item)p;
			Service.gI().buyItem(item6.typeUI, item6.indexUI, 1);
			break;
		}
		case 110852:
		{
			Item item5 = (Item)p;
			actionBuy(item5);
			break;
		}
		case 110854:
			actTrangBiCenter();
			break;
		case 11086:
			actTrangBiRight();
			break;
		case 11087:
		{
			Item item4 = (Item)p;
			GameCanvas.endDlg();
			Service.gI().splitItem(item4);
			break;
		}
		case 11088:
			actView(26);
			break;
		case 11089:
			actView(27);
			break;
		case 11090:
			actView(28);
			break;
		case 11091:
			actView(29);
			break;
		case 11092:
		{
			Item itemBuy = (Item)p;
			actBuyLeft(itemBuy);
			break;
		}
		case 110921:
		{
			Item item3 = (Item)p;
			Service.gI().buyItem(item3.typeUI, item3.indexUI, 1);
			break;
		}
		case 110922:
		{
			Item item2 = (Item)p;
			actionBuy(item2);
			break;
		}
		case 110923:
			actView(16);
			break;
		case 110924:
			actView(17);
			break;
		case 110925:
			actView(18);
			break;
		case 110926:
			actView(19);
			break;
		case 11093:
			actView(2);
			break;
		case 11094:
			actView(6);
			break;
		case 11095:
			actView(7);
			break;
		case 11096:
			actView(8);
			break;
		case 11097:
			actView(9);
			break;
		case 11098:
			actUpgradeLeft();
			break;
		case 110981:
			upGrade();
			break;
		case 11099:
			isViewNext = false;
			updateItemInfo(3, itemUpGrade);
			break;
		case 110991:
			isViewNext = true;
			updateItemInfo(3, itemUpGrade);
			break;
		case 11100:
			actUpgradeBag();
			break;
		case 111001:
			actItemUpgradeMoveOut();
			break;
		case 11101:
			item = getItemFocus(10);
			updateItemInfo(3, item);
			break;
		case 11102:
			actUpgrade_HanhTrang();
			break;
		case 111021:
			actUpgrade_HanhTrang_Manual();
			break;
		case 111022:
			AutoUpgrade.PromptTargetLevel(p as Item);
			break;
		case 111023:
			AutoUpgrade.OnTargetLevelInput(p as Item);
			break;
		case 111024:
			AutoUpgrade.ConfirmStartUnlocked();
			break;
		case 111025:
			AutoUpgrade.Stop("Đã dừng Auto nâng cấp.");
			break;
		case 11103:
			actSplitItem();
			break;
		case 111031:
			if (isPaintTinhluyen)
			{
				Service.gI().tinhluyen(itemSplit, arrItemSplit);
			}
			else if (isPaintDichChuyen)
			{
				Service.gI().dichchuyen(itemSplit, arrItemSplit);
			}
			else if (isPaintLuyenNgoc)
			{
				Service.gI().ngockham(1, null, itemSplit, arrItemSplit);
			}
			else if (isPaintGotNgoc)
			{
				Service.gI().ngockham(2, null, itemSplit, null);
			}
			else if (isPaintThaoNgoc)
			{
				Service.gI().ngockham(3, null, itemSplit, null);
			}
			break;
		case 11104:
			updateItemInfo(3, (Item)p);
			break;
		case 311104:
			DauGiaScr.onCmdViewInfo();
			break;
		case 11105:
			split();
			break;
		case 11106:
			actSplitItemBag();
			break;
		case 11107:
			actUpPearlSelect();
			break;
		case 111071:
			actUpPearlMoveOut();
			break;
		case 11108:
			actView(3);
			break;
		case 11109:
			actUpPearlItems();
			break;
		case 11110:
			item = arrItemTradeOrder[indexSelect];
			updateItemInfo(30, item);
			break;
		case 111101:
			item = getItemFocus(4);
			Service.gI().itemBoxToBag(item.indexUI);
			break;
		case 11111:
			item = getItemFocus(4);
			updateItemInfo(4, item);
			break;
		case 11112:
			Service.gI().boxSort();
			break;
		case 11113:
			Service.gI().itemBagToBox(Char.getMyChar().arrItemBag[indexSelect].indexUI);
			break;
		case 1234567:
			if (indexSelect >= 0 && indexSelect < Char.getMyChar().arrItemBag.Length && Char.getMyChar().arrItemBag[indexSelect] != null)
			{
				addItemDellLocal(Char.getMyChar().arrItemBag[indexSelect].template.id);
			}
			break;
		case 1234568:
			if (indexSelect >= 0 && indexSelect < cfgArrItemDell.Length)
			{
				removeItemDellLocal(cfgArrItemDell[indexSelect]);
			}
			break;
		case 1234578:
			sortItemDellLocal();
			break;	
		case 11114:
			updateItemInfo(3, Char.getMyChar().arrItemBag[indexSelect]);
			break;
		case 11115:
			actBuyItemUILeft();
			break;
		case 11116:
			actBuyItemLeft2();
			break;
		case 11120:
		{
			object[] array2 = (object[])p;
			Skill skill2 = (Skill)array2[0];
			int num4 = int.Parse((string)array2[1]);
			onScreenSkill[num4] = skill2;
			saveOnScreenSkillToRMS();
			break;
		}
		case 11121:
		{
			object[] array = (object[])p;
			Skill skill = (Skill)array[0];
			int num3 = int.Parse((string)array[1]);
			keySkill[num3] = skill;
			saveKeySkillToRMS();
			break;
		}
		case 12000:
			actOpenAlertURL();
			break;
		case 12001:
		{
			int index = (int)p;
			ChatTab ct = (ChatTab)ChatManager.gI().chatTabs.elementAt(index);
			TinNhan.Show(ct.type, (ct.type == 2) ? ct : null);
			break;
		}
		case 12002:
		case 12004:
		{
			empty = (string)p;
			ChatTab chatTab = ChatManager.gI().findTab(empty);
			if (chatTab == null)
			{
				chatTab = ChatManager.gI().addNewTab(empty);
			}
			TinNhan.Show(2, chatTab);
			isPaintTeam = (isPaintFriend = (isPaintEnemies = (isPaintClan = (isPaintFindTeam = false))));
			isDauGia = false;
			ChatTextField.gI().center = null;
			break;
		}
		case 12003:
			doShowFriendUI();
			break;
		case 12005:
			break;
		case 120051:
		{
			ChatTab o = (ChatTab)p;
			ChatManager.gI().chatTabs.removeElement(o);
			if (ChatManager.gI().currentTabIndex > ChatManager.gI().chatTabs.size() - 1)
			{
				ChatManager.gI().switchToPreviousTab();
			}
			o = ChatManager.gI().getCurrentChatTab();
			if (o != null)
			{
				TinNhan.Show(o.type, o);
				break;
			}
			ChatTextField.gI().isShow = false;
			resetButton();
			break;
		}
		case 12006:
			doShowBlockMessageMenu();
			break;
		case 120061:
			ChatManager.blockGlobalChat = !ChatManager.blockGlobalChat;
			GameCanvas.startOKDlg(mResources.BLOCK_GLOBAL_CHAT + ((!ChatManager.blockGlobalChat) ? mResources.OFF : mResources.ON));
			break;
		case 120062:
			ChatManager.blockPrivateChat = !ChatManager.blockPrivateChat;
			GameCanvas.startOKDlg(mResources.BLOCK_PRIVATE_CHAT + ((!ChatManager.blockPrivateChat) ? mResources.OFF : mResources.ON));
			break;
		case 12007:
			step = 1;
			strErrCard = string.Empty;
			doShowErrorInput();
			break;
		case 120071:
			step = 2;
			if (GameCanvas.input2Dlg.tfInput.getText().Equals(string.Empty))
			{
				GameCanvas.startOKDlg(mResources.NOT_INPUT_CARDINFO);
				break;
			}
			if (GameCanvas.input2Dlg.tfInput2.getText().Equals(string.Empty))
			{
				GameCanvas.startOKDlg(mResources.NOT_INPUT_CARDMONEY);
				break;
			}
			strErrCard = "Loại thẻ: " + GameCanvas.input2Dlg.tfInput.getText();
			strErrCard = strErrCard + ", Mệnh giá: " + GameCanvas.input2Dlg.tfInput2.getText();
			GameCanvas.endDlg();
			doShowErrorInput();
			break;
		case 120072:
			if (GameCanvas.input2Dlg.tfInput.getText().Equals(string.Empty))
			{
				GameCanvas.startOKDlg(mResources.NOT_INPUT_CARDSERI);
				break;
			}
			if (GameCanvas.input2Dlg.tfInput2.getText().Equals(string.Empty))
			{
				GameCanvas.startOKDlg(mResources.NOT_INPUT_CARDTIME);
				break;
			}
			strErrCard = strErrCard + ", Số seri: " + GameCanvas.input2Dlg.tfInput.getText();
			strErrCard = strErrCard + ", Khoảng thời gian nạp: " + GameCanvas.input2Dlg.tfInput2.getText();
			Service.gI().adminChat(strErrCard);
			Out.println("strERRCard: " + strErrCard);
			GameCanvas.endDlg();
			break;
		case 12008:
			domenuErrorAdim();
			break;
		case 120081:
			GameCanvas.inputDlg.tfInput.setMaxTextLenght(11);
			GameCanvas.inputDlg.show(mResources.INPUT_REG_NUMPHONE, new Command("OK", null, 120082, null), TField.INPUT_TYPE_NUMERIC);
			break;
		case 120082:
			empty = GameCanvas.inputDlg.tfInput.getText();
			if (empty.Equals(string.Empty))
			{
				GameCanvas.startOKDlg(mResources.NOT_INPUT_NUMPHONE);
				break;
			}
			Service.gI().adminChat("Số điện thoại đăng ký: " + empty);
			GameCanvas.endDlg();
			break;
		case 12009:
		{
			empty = (string)p;
			MyVector myVector3 = new MyVector();
			myVector3.addElement(new Command(mResources.CHAR_ORDER[7], 12002, empty));
			myVector3.addElement(new Command(mResources.TEAMLEADER_SELECT[2], 110803, empty));
			if (isPaintTeam)
			{
				myVector3.addElement(new Command(mResources.CHAR_ORDER[6], 110804));
			}
			if (isPaintTinNhan)
			{
				myVector3.addElement(new Command(mResources.MOVETO, 14020, empty));
				myVector3.addElement(new Command(mResources.CHAR_ORDER[6], 1108041, empty));
			}
			GameCanvas.menu.startAt(myVector3, 0);
			break;
		}
		case 130011:
		{
			Npc npc2 = (Npc)p;
			Service.gI().getTask(npc2.template.npcTemplateId, 0, -1);
			npc2.chatPopup = null;
			resetButton();
			break;
		}
		case 130012:
		{
			Npc npc = (Npc)p;
			npc.chatPopup = null;
			resetButton();
			break;
		}
		case 13001:
			actView(32);
			break;
		case 13002:
			actStoreFashionBuy();
			break;
		case 130021:
			actBuy(32);
			break;
		case 130022:
			actBuys(32);
			break;
		case 14001:
			actdoKyNang();
			break;
		case 140011:
			Service.gI().upSkill(Char.getMyChar().nClass.skillTemplates[indexSelect].id, 1);
			setLCR();
			break;
		case 140012:
			doUpSkill();
			break;
		case 14002:
			doUnfocusChar();
			break;
		case 14003:
			doCharFocusList();
			break;
		case 14004:
			domenuClanNotice();
			break;
		case 140041:
			GameCanvas.inputDlg.tfInput.setMaxTextLenght(180);
			GameCanvas.inputDlg.show(mResources.INPUT_CLAN_TEXT, new Command(mResources.ACCEPT, GameCanvas.instance, 88832, null), TField.INPUT_TYPE_ANY);
			break;
		case 140042:
			Service.gI().clanUpLevel();
			break;
		case 140043:
			GameCanvas.inputDlg.show(mResources.INPUT_CLAN_MONEY, new Command(mResources.ACCEPT, GameCanvas.instance, 88834, null), TField.INPUT_TYPE_ANY);
			break;
		case 140044:
			Service.gI().unlockClanItem();
			break;
		case 14005:
			domenuClanLeader();
			break;
		case 14006:
			empty = (string)p;
			actSetClanCommand(empty);
			break;
		case 14007:
			domenuClanConfig();
			break;
		case 140071:
			indexRow = 0;
			indexSelect = 0;
			scrMain.clear();
			isViewClanMemOnline = !isViewClanMemOnline;
			sortClan();
			break;
		case 140072:
			indexRow = 0;
			indexSelect = 0;
			scrMain.clear();
			isSortClanByPointWeek = !isSortClanByPointWeek;
			sortClan();
			break;
		case 140073:
			doClanList();
			break;
		case 140074:
			if (Char.getMyChar().ctypeClan != 2 && Char.getMyChar().ctypeClan != 3 && Char.getMyChar().ctypeClan != 4)
			{
				InfoMe.addInfo("Chỉ có chức vụ mới dùng chức năng này.", 20, mFont.tahoma_7_yellow);
				break;
			}
			doClanJoinRequestList();
			break;
		case 14008:
			GameCanvas.startYesNoDlg(mResources.MOVE_OUT_CLAN1, new Command(mResources.YES, 140081), new Command(mResources.NO, 1));
			break;
		case 140081:
			Service.gI().outClan();
			GameCanvas.endDlg();
			break;
		case 14009:
			domenuClanPermission();
			break;
		case 140091:
			Service.gI().changeClanType(((Member)vClan.elementAt(indexRow)).name, 3);
			break;
		case 140092:
			Service.gI().changeClanType(((Member)vClan.elementAt(indexRow)).name, 2);
			break;
		case 140093:
			GameCanvas.startYesNoDlg(mResources.CLEAR_CLAN_TYPE, new Command(mResources.YES, 1400931), new Command(mResources.NO, 1));
			break;
		case 140094:
			GameCanvas.startYesNoDlg(mResources.MOVE_OUT_CLAN, new Command(mResources.YES, 1400941), new Command(mResources.NO, 1));
			break;
		case 1400931:
			Service.gI().changeClanType(((Member)vClan.elementAt(indexRow)).name, 0);
			GameCanvas.endDlg();
			break;
		case 1400941:
			Service.gI().moveOutClan(((Member)vClan.elementAt(indexRow)).name);
			GameCanvas.endDlg();
			break;
		case 140095:
		{
			Member member2 = (Member)vClan.elementAt(indexRow);
			Service.gI().inviteClanDun(member2.name);
			break;
		}
		case 140096:
			myVector = new MyVector();
			myVector.addElement(new Command(mResources.INVITE_THIS_PERSON, 1400961));
			myVector.addElement(new Command(mResources.INVITE_ALL, 1400962));
			GameCanvas.menu.startAt(myVector, 0);
			break;
		case 1400961:
		{
			Member member = (Member)vClan.elementAt(indexRow);
			Service.gI().inviteClanBattlefield(member.name);
			break;
		}
		case 1400962:
			Service.gI().inviteClanBattlefieldAll();
			break;
		case 14010:
			GameCanvas.inputDlg.show(mResources.INPUT_CLAN_CONTRIBUTE, new Command(mResources.ACCEPT, GameCanvas.instance, 88833, null), TField.INPUT_TYPE_NUMERIC);
			break;
		case 140101:
		{
			item = new Item();
			item.template = ItemTemplates.get(0);
			item.expires = -1L;
			if (item.template != null)
			{
				updateItemInfo(39, item);
			}
			break;
		}
		case 14011:
				break;
		case 14012:
			actConvert_HanhTrang();
			break;
		case 14013:
			actConvertLeft();
			break;
		case 140131:
			GameCanvas.startYesNoDlg(mResources.CONFIRMCONVERT, new Command(mResources.YES, 140132), new Command(mResources.NO, 1));
			break;
		case 140132:
			Convert();
			break;
		case 14014:
			actConvertMoveOut();
			break;
		case 14015:
			actItemConvertMoveOut();
			break;
		case 140151:
			actItemConvertMoveOut2();
			break;
		case 14016:
			updateItemInfo(3, arrItemConvert[indexSelect]);
			break;
		case 140161:
			updateItemInfo(3, arrItemConvert[2]);
			break;
		case 14017:
			domenuEnemieLeft();
			break;
		case 14018:
			actView(34);
			break;
		case 14019:
			actClanStoreBuy();
			break;
		case 140191:
			actBuy(34);
			break;
		case 140192:
			actBuys(34);
			break;
		case 14020:
			if (isHaveVanBienLenh())
			{
				empty = (string)p;
				Service.gI().textBoxId(1, empty);
			}
			else
			{
				GameCanvas.startOKDlg(mResources.ALERT_MOVETO);
			}
			break;
		case 14021:
			actSetDunListCommand();
			break;
		case 14022:
			actEliteShopBuy();
			break;
		case 140221:
			actBuy(35);
			break;
		case 140222:
			actBuys(35);
			break;
		case 14023:
			actView(35);
			break;
		case 14024:
			actSetRankedListCommand(1);
			break;
		case 14025:
			actSetRankedListCommand(0);
			break;
		case 1500:
			myVector = new MyVector();
			myVector.addElement(new Command(mResources.MOVEOUT, 15001));
			if (Char.getMyChar().xu >= 1000)
			{
				myVector.addElement(new Command(mResources.SALE, 15002));
			}
			GameCanvas.menu.startAt(myVector, 1);
			break;
		case 15001:
			doStandToBag();
			break;
		case 15002:
			try
			{
				string rawSale = (tfText.getText() ?? string.Empty).Replace(".", string.Empty).Replace(",", string.Empty).Trim();
				long value = 0L;
				if (!long.TryParse(rawSale, out value) || value <= 0L || value > 1000000000000L)
				{
					GameCanvas.startOKDlg((value > 1000000000000L) ? "Giá bán tối đa 1.000.000.000.000 Xu!" : mResources.INVALID_NUM);
					break;
				}
				GameCanvas.startYesNoDlg(mResources.replace(mResources.SALE_ASK, NinjaUtil.numberToString(value + string.Empty)), new Command(mResources.YES, 150021), new Command(mResources.NO, 1));
				break;
			}
			catch (Exception)
			{
				GameCanvas.startOKDlg(mResources.INVALID_NUM);
				break;
			}
		case 150021:
		{
			GameCanvas.startWaitDlg();
			long value = 0L;
			try
			{
				string rawSale = (tfText.getText() ?? string.Empty).Replace(".", string.Empty).Replace(",", string.Empty).Trim();
				long.TryParse(rawSale, out value);
			}
			catch (Exception)
			{
			}
			Service.gI().sendToSaleItem(itemSell, value);
			break;
		}
		case 1501:
			updateItemInfo(3, itemSell);
			break;
		case 1502:
			tfText.isFocus = true;
			break;
		case 1503:
			doBagToStand();
			break;
		case 1504:
			domenuItemStand();
			break;
		case 15041:
			domenuSortItemStand();
			break;
		case 150411:
			typeSortLevel = 0;
			typeSortName = 0;
			if (typeSortPrice == 0)
			{
				typeSortPrice = 1;
			}
			else if (typeSortPrice == 1)
			{
				typeSortPrice = 2;
			}
			else if (typeSortPrice == 2)
			{
				typeSortPrice = 1;
			}
			sortItemStand();
			break;
		case 150412:
			typeSortLevel = 0;
			typeSortPrice = 0;
			if (typeSortName == 0)
			{
				typeSortName = 1;
			}
			else if (typeSortName == 1)
			{
				typeSortName = 2;
			}
			else if (typeSortName == 2)
			{
				typeSortName = 1;
			}
			sortItemStand();
			break;
		case 150413:
			typeSortPrice = 0;
			typeSortName = 0;
			if (typeSortLevel == 0)
			{
				typeSortLevel = 1;
			}
			else if (typeSortLevel == 1)
			{
				typeSortLevel = 2;
			}
			else if (typeSortLevel == 2)
			{
				typeSortLevel = 1;
			}
			sortItemStand();
			break;
		case 15042:
			GameCanvas.startYesNoDlg(mResources.replace(mResources.BUY_ASK, NinjaUtil.numberToString(arrItemStands[indexSelect].price + string.Empty)), new Command(mResources.YES, 150421), new Command(mResources.NO, 1));
			break;
		case 150421:
			GameCanvas.endDlg();
			Service.gI().buyItemAuction(arrItemStands[indexSelect].item.itemId);
			break;
		case 1505:
			updateItemInfo(3, arrItemStands[indexSelect].item);
			break;
		case 1506:
			if (arrItemSprin != null)
			{
				yenTemp = 0;
				isPaintItemInfo = false;
				indexCard = -1;
				arrItemSprin = null;
				gI().left = new Command(mResources.SELECT, 1506);
			}
			else
			{
				indexCard = indexSelect;
				Service.gI().selectCard();
				GameCanvas.startWaitDlgWithoutCancel();
			}
			break;
		case 1507:
			doviewCardsInfo();
			break;
		case 1508:
		{
			MyVector myVector2 = new MyVector();
			item = Char.clan.items[indexSelect];
			if (item.template.id == 281)
			{
				myVector2.addElement(new Command(mResources.USE, 15081));
			}
			else
			{
				myVector2.addElement(new Command(mResources.CLAN_BOX, 15082));
			}
			GameCanvas.menu.startAt(myVector2, 0);
			break;
		}
		case 15081:
			Service.gI().useClanItem();
			break;
		case 15082:
			GameCanvas.inputDlg.show(mResources.INPUT_MEM_NAME, new Command(mResources.OK, GameCanvas.instance, 88843, indexSelect), TField.INPUT_TYPE_ANY);
			break;
		case 1509:
			if (indexSelect >= 0 && Char.clan != null)
			{
				updateItemInfo(39, Char.clan.items[indexSelect]);
			}
			else
			{
				isPaintItemInfo = false;
			}
			break;
		case 1510:
			doAutoSelect();
			break;
		case 1100075:
			empty = GameCanvas.inputDlg.tfInput.getText();
			GameCanvas.endDlg();
			try
			{
				if (empty.Equals(string.Empty))
				{
					GameCanvas.startOKDlg(mResources.INVALID_NUM);
					break;
				}
				int numSp2 = int.Parse(empty);
				if (numSp2 <= 0)
				{
					GameCanvas.startOKDlg(mResources.INVALID_NUM);
					break;
				}
				spNextMap = numSp2;
				SaveAutoSettings();
				break;
			}
			catch (Exception)
			{
				GameCanvas.startOKDlg(mResources.INVALID_NUM);
				break;
			}
		case 15150:
			empty = GameCanvas.inputDlg.tfInput.getText();
			GameCanvas.endDlg();
			try
			{
				if (empty.Equals(string.Empty))
				{
					GameCanvas.startOKDlg(mResources.INVALID_NUM);
					break;
				}
				int numSp = int.Parse(empty);
				if (numSp <= 0 || numSp > 20)
				{
					GameCanvas.startOKDlg(mResources.INVALID_NUM);
				}
				else
				{
					gameSpeedValue = numSp;
					isGameSpeed = true;
					UnityEngine.Time.timeScale = (gameSpeedValue == 1) ? 1f : (1f + (float)gameSpeedValue / 10f);
				}
				SaveAutoSettings();
				break;
			}
			catch (Exception)
			{
				GameCanvas.startOKDlg(mResources.INVALID_NUM);
				break;
			}
		case 15160:
		{
			string rawIds = GameCanvas.inputDlg.tfInput.getText();
			GameCanvas.endDlg();
			ItemAutoUse.removeAllElements();
			if (!string.IsNullOrEmpty(rawIds))
			{
				string[] tokens = rawIds.Split(new char[] { ' ', ',', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries);
				for (int ti = 0; ti < tokens.Length; ti++)
				{
					string cleaned = tokens[ti].Trim().Trim('"', '\'');
					short parsedId;
					if (short.TryParse(cleaned, out parsedId) && parsedId > 0 && !ItemAutoUse.contains((int)parsedId))
					{
						ItemAutoUse.addElement((int)parsedId);
					}
				}
			}
			if (ItemAutoUse.size() > 0)
			{
				isAutoUseItem = true;
			}
			SaveAutoSettings();
			break;
		}
		case 15164:
		{
			string rawLootIds = GameCanvas.inputDlg.tfInput.getText();
			GameCanvas.endDlg();
			string normalized = string.Empty;
			if (!string.IsNullOrEmpty(rawLootIds))
			{
				string[] toks = rawLootIds.Split(new char[] { ' ', ',', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries);
				MyVector uniq = new MyVector();
				for (int ti = 0; ti < toks.Length && uniq.size() < 64; ti++)
				{
					int parsed;
					if (int.TryParse(toks[ti].Trim(), out parsed) && parsed >= 0 && !uniq.contains(parsed))
					{
						uniq.addElement(parsed);
					}
				}
				for (int ti = 0; ti < uniq.size(); ti++)
				{
					if (ti > 0) normalized += ",";
					normalized += uniq.elementAt(ti).ToString();
				}
			}
			Char.cfgLootItemIds = normalized;
			if (!string.IsNullOrEmpty(normalized))
			{
				Char.isANoPick = false;
				Char.cfgLootById = true;
			}
			SaveAutoSettings();
			InfoMe.addInfo("Đã lưu danh sách ID nhặt đồ!", 20, mFont.tahoma_7_yellow);
			break;
		}
		case 15161:
			isPaintAutoUseConfig = false;
			doOpenUI(40);
			_autoTabIndex = 1;
			scrMain.clear();
			break;
		case 15162:
			openAutoUseIdInputDlg();
			break;
		case 15163:
		{
			MyVector npcsMove = getUniqueNpcsInMap();
			if (indexRow >= 0 && indexRow < npcsMove.size())
			{
				selectAndFlyToNpc((Npc)npcsMove.elementAt(indexRow));
			}
			break;
		}
		case 19901:
			if (p is string modLbl)
			{
				handleCustomMenuClick(modLbl);
			}
			break;
		case 1511:
			empty = GameCanvas.inputDlg.tfInput.getText();
			GameCanvas.endDlg();
			try
			{
				if (empty.Equals(string.Empty))
				{
					GameCanvas.startOKDlg(mResources.INVALID_NUM);
					break;
				}
				int num2 = int.Parse(empty);
				if (num2 < 10 || num2 > 90)
				{
					GameCanvas.startOKDlg(mResources.INVALID_NUM);
				}
				else
				{
					Char.aHpValue = num2;
					SaveAutoSettings();
				}
				break;
			}
			catch (Exception)
			{
				GameCanvas.startOKDlg(mResources.INVALID_NUM);
				break;
			}
		case 1512:
			empty = GameCanvas.inputDlg.tfInput.getText();
			GameCanvas.endDlg();
			try
			{
				if (empty.Equals(string.Empty))
				{
					GameCanvas.startOKDlg(mResources.INVALID_NUM);
					break;
				}
				int num = int.Parse(empty);
				if (num < 10 || num > 90)
				{
					GameCanvas.startOKDlg(mResources.INVALID_NUM);
				}
				else
				{
					Char.aMpValue = num;
					SaveAutoSettings();
				}
				break;
			}
			catch (Exception)
			{
				GameCanvas.startOKDlg(mResources.INVALID_NUM);
				break;
			}
		case 151301:
			Service.gI().sendCatkeo(Char.getMyChar().mobFocus.getTemplate().mobTemplateId);
			break;
		case 15130:
			Char.aFoodValue = 1;
			SaveAutoSettings();
			break;
		case 15131:
			Char.aFoodValue = 10;
			SaveAutoSettings();
			break;
		case 15132:
			Char.aFoodValue = 20;
			SaveAutoSettings();
			break;
		case 15133:
			Char.aFoodValue = 30;
			SaveAutoSettings();
			break;
		case 15134:
			Char.aFoodValue = 40;
			SaveAutoSettings();
			break;
		case 15135:
			Char.aFoodValue = 50;
			SaveAutoSettings();
			break;
		case 15136:
			Char.aFoodValue = 60;
			SaveAutoSettings();
			break;
		case 15137:
			Char.aFoodValue = 70;
			SaveAutoSettings();
			break;
		case 1515:
			updateItemInfo(41, currentCharViewInfo.arrItemMounts[indexSelect]);
			break;
		case 1516:
			Service.gI().itemMonToBag(indexSelect);
			break;
		case 1600:
			doLuyenThach();
			break;
		case 1601:
			actLuyenThachSelect();
			break;
		case 1602:
			item = getItemFocus(43);
			updateItemInfo(3, item);
			break;
		case 1603:
			actgetLuyenThachItems();
			break;
		case 1604:
		{
			MyVector myVector2 = new MyVector();
			if (arrItemSplit[indexSelect] != null)
			{
				myVector2.addElement(new Command(mResources.MOVEOUT, 1605));
			}
			myVector2.addElement(new Command(mResources.BEGIN, 11105));
			GameCanvas.menu.startAt(myVector2, 0);
			break;
		}
		case 1605:
			actTinhLuyenMoveOut();
			break;
		case 1606:
			actDichChuyenTrangBiLeft();
			break;
		case 999:
			doOpenUI(35);
			break;
		case 1700:
			luckyDraw_refresh();
			break;
		case 1701:
				luckyDraw_Tf();
			break;
		case 1702:
			doCloseLucky_Draw();
			break;
		case 222:
			actSplitItemBag_luyenngoc();
			break;
		case 333:
			doOpenUI(47);
			break;
		case 334:
			actUpgrade_HanhTrang();
			break;
		case 335:
			isViewNext = false;
			updateItemInfo(3, itemSplit);
			break;
		case 336:
			isViewNext = false;
			updateItemInfo(3, itemUpGrade);
			break;
		case 337:
			act_update_khamngoc();
			break;
		case 338:
			setCMD_act_KhamNgoc(0);
			break;
		case 344:
			setCMD_act_KhamNgoc(1);
			break;
		case 345:
			setCMD_act_KhamNgoc(2);
			break;
		case 339:
			actKhamNgocMoveOut(0);
			break;
		case 340:
			actKhamNgocMoveOut(1);
			break;
		case 343:
			actKhamNgocMoveOut(2);
			break;
		case 341:
			khamngoc();
			break;
		case 342:
			actConfirmKhamNgoc();
			break;
		case 400:
			act_update_giaodo();
			break;
		case 401:
			setCMD_act_GiaoDo();
			break;
		case 402:
			actGiaoDoMoveOut();
			break;
		case 403:
			sendGiaoDo();
			break;
		case 405:
			actSplitItemBag_gotngoc();
			break;
		case 508:
			Service.gI().doRemoveVithu(indexSelect);
			break;
		case 500:
			actBijuuSelect();
			break;
		case 501:
			Service.gI().itemMonToBag(indexSelect);
			break;
		case 502:
			doBiJuu();
			break;
		case 5021:
			doBiJuu_Point();
			break;
		case 5022:
			doBiJuu_Skill();
			break;
		case 503:
			updateItemInfo(51, currentCharViewInfo.arrItemViThu[indexSelect]);
			break;
		case 504:
			actBijuuMenuPoint();
			break;
		case 5041:
			Service.gI().upPotential(indexTitle - 1, 1);
			setLCR();
			break;
		case 5042:
			doBijuuUpPoint();
			break;
		case 5043:
			actBijuuUpPoint();
			break;
		case 505:
			actBijuuKyNang();
			break;
		case 5051:
			Service.gI().upSkill(Char.getMyChar().nClass.skillTemplates[indexSelect].id, 1);
			setLCR();
			break;
		case 5052:
			doBijuuUpSkill();
			break;
		case 5053:
			actBijSkillUpPoint();
			break;
		}
	}

	private void actOpenWebCancel()
	{
		isPaintAlert = false;
		textsTitle = null;
		texts = null;
		center = null;
		resetButton();
	}

	private void actOpenWeb(string url)
	{
		NinjaUtil.downloadGame(url);
		isPaintAlert = false;
		textsTitle = null;
		texts = null;
		center = null;
		resetButton();
	}

	private void actConfirmUpgrade()
	{
		GameCanvas.endDlg();
		Service.gI().upgradeItem(itemUpGrade, arrItemUpGrade, isPaintUpGradeGold);
	}

	private void actSaleConfirm(Item item)
	{
		GameCanvas.endDlg();
		Service.gI().saleItem(item.indexUI, 1);
	}

	private void actdoMiniInfo()
	{
		indexMenu = 0;
		isPaintInfoMe = false;
		resetButton();
		// if (currentCharViewInfo.charID == Char.getMyChar().charID)
		// {
		// 	doMenuInforMe();
		// }
	}

	private void actdoChooseSkill()
	{
		if (selectedIndexSkill >= 0 && selectedIndexSkill < onScreenSkill.Length)
		{
			Skill skill = onScreenSkill[selectedIndexSkill];
			doUseSkill(skill, false, true);
		}
	}

	private void doActionSaleOk(Item item)
	{
		string text = GameCanvas.inputDlg.tfInput.getText();
		if (!text.Trim().Equals(string.Empty))
		{
			int num = 0;
			try
			{
				num = int.Parse(text);
			}
			catch (Exception)
			{
				GameCanvas.inputDlg.hide();
				return;
			}
			if (num <= 0)
			{
				GameCanvas.inputDlg.hide();
				return;
			}
			if (num > item.quantity)
			{
				GameCanvas.startOKDlg(mResources.NOT_ENOUGH_QUANTITY);
				return;
			}
			GameCanvas.inputDlg.hide();
			GameCanvas.startYesNoDlg(mResources.CONFIRMSALEITEM, new Command(mResources.YES, 11058, item), new Command(mResources.NO, 1));
		}
	}

	private void doActionBuy(Item item)
	{
		string text = GameCanvas.inputDlg.tfInput.getText();
		if (text.Trim().Equals(string.Empty))
		{
			GameCanvas.msgdlg.setInfo(mResources.NOT_INPUT_QUANTITY, null, new Command(mResources.CLOSE, 1), null);
			GameCanvas.msgdlg.show();
			return;
		}
		int num = 0;
		try
		{
			num = int.Parse(text);
		}
		catch (Exception)
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		if (num <= 0)
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		Service.gI().buyItem(item.typeUI, item.indexUI, num);
		GameCanvas.inputDlg.hide();
	}

	private void doOpenUIZone()
	{
		int num = indexSelect;
		resetButton();
		indexItemUse = num;
		Service.gI().openUIZone();
	}

	private void doItemChangeMap(Item itemBag)
	{
		MyVector myVector = new MyVector();
		for (int i = 1; i < mResources.TELEPORT[3].Length; i++)
		{
			myVector.addElement(new Command(mResources.TELEPORT[3][i], 110531, itemBag));
		}
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void doShowBlockMessageMenu()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.BLOCK_GLOBAL_CHAT + ((!ChatManager.blockGlobalChat) ? mResources.OFF : mResources.ON), 120061));
		myVector.addElement(new Command(mResources.BLOCK_PRIVATE_CHAT + ((!ChatManager.blockPrivateChat) ? mResources.OFF : mResources.ON), 120062));
		GameCanvas.menu.startAt(myVector, 0);
	}




	private void actOpenAlertURL()
	{
		GameMidlet.flatForm(alertURL);
	}

	private void actUseItem()
	{
		GameCanvas.endDlg();
		Service.gI().useItem(indexSelect);
	}

	private void actBoxSort()
	{
		Service.gI().boxSort();
	}

	private void actCreateTeam()
	{
		Service.gI().createParty();
	}

	private void actRefreshFindTeam()
	{
		Service.gI().openFindParty();
	}

	private void actInputTeam()
	{
		if (indexRow >= 0 && indexRow < vPtMap.size())
		{
			Party party = (Party)vPtMap.elementAt(indexRow);
			if (party != null)
			{
				Service.gI().pleaseInputParty(party.name);
			}
		}
	}

	private void actsubMenuOrder_PK(int type)
	{
		switch (type)
		{
		case 1:
			Service.gI().changePk(0);
			break;
		case 2:
			Service.gI().changePk(Char.PK_NHOM);
			break;
		case 3:
			Service.gI().changePk(3);
			break;
		}
	}

	private void actCoinIn()
	{
		string text = (GameCanvas.inputDlg.tfInput.getText() ?? string.Empty).Replace(".", string.Empty).Replace(",", string.Empty).Trim();
		if (text.Equals(string.Empty))
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		long num = 0L;
		if (!long.TryParse(text, out num) || num <= 0L)
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		if (num > 10000000000000L)
		{
			num = 10000000000000L;
		}
		if (Char.getMyChar().xu <= 0L || num > Char.getMyChar().xu)
		{
			GameCanvas.startOKDlg(mResources.NOT_ENOUGH_COIN_IN);
			return;
		}
		Service.gI().boxCoinIn(num);
		GameCanvas.inputDlg.hide();
	}

	private void actionCoinTradeAccept()
	{
		string text = (GameCanvas.inputDlg.tfInput.getText() ?? string.Empty).Replace(".", string.Empty).Replace(",", string.Empty).Trim();
		if (text.Equals(string.Empty))
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		long num = 0L;
		if (!long.TryParse(text, out num) || num <= 0L)
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		if (coinTrade + num > 1000000000000L)
		{
			GameCanvas.startOKDlg("Số Xu giao dịch tối đa 1.000.000.000.000 Xu!");
			return;
		}
		if (Char.getMyChar().xu <= 0L || num > Char.getMyChar().xu)
		{
			GameCanvas.startOKDlg(mResources.NOT_ENOUGH_COIN_IN1);
			return;
		}
		coinTrade += num;
		Char.getMyChar().xu -= num;
		GameCanvas.inputDlg.hide();
	}

	private void actCoinOut()
	{
		string text = (GameCanvas.inputDlg.tfInput.getText() ?? string.Empty).Replace(".", string.Empty).Replace(",", string.Empty).Trim();
		if (text.Equals(string.Empty))
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		long num = 0L;
		if (!long.TryParse(text, out num) || num <= 0L)
		{
			GameCanvas.inputDlg.hide();
			return;
		}
		if (num > 10000000000000L)
		{
			num = 10000000000000L;
		}
		if (Char.getMyChar().xuInBox <= 0L || num > Char.getMyChar().xuInBox)
		{
			GameCanvas.startOKDlg(mResources.NOT_ENOUGH_COIN_OUT);
			return;
		}
		Service.gI().boxCoinOut(num);
		GameCanvas.inputDlg.hide();
	}

	private void actsubMenuOrder()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.PKS[0], 11000651));
		myVector.addElement(new Command(mResources.PKS[1], 11000652));
		myVector.addElement(new Command(mResources.PKS[3], 11000653));
		GameCanvas.menu.startAt(myVector, 3);
	}

	private void actOrder()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.ACTIONS[6], 1100067));
		myVector.addElement(new Command(mResources.ACTIONS[3], 1100062));
		myVector.addElement(new Command(mResources.ACTIONS[1], 1100063));
		myVector.addElement(new Command(mResources.ACTIONS[2], 1100064));
		myVector.addElement(new Command(mResources.ACTIONS[0], 1100065));
		myVector.addElement(new Command(mResources.ACTIONS[7], 1100068));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actrightItemInfo()
	{
		doCloseItemInfo();
		if (right != null)
		{
			right.performAction();
		}
	}

	private void actleftItemInfo()
	{
		doCloseItemInfo();
		if (left != null)
		{
			left.performAction();
		}
	}

	private void actmenuAttack(int idAction)
	{
		if (Char.getMyChar().charFocus != null && !Char.getMyChar().charFocus.isNhanbanz())
		{
			switch (idAction)
			{
			case 1:
				Service.gI().addParty(Char.getMyChar().charFocus.cName);
				break;
			case 2:
				Service.gI().tradeInvite(Char.getMyChar().charFocus.charID);
				break;
			case 3:
				Service.gI().testInvite(Char.getMyChar().charFocus.charID);
				break;
			case 4:
				Service.gI().addCuuSat(Char.getMyChar().charFocus.charID);
				break;
			case 5:
				doRescuedOtherChar(Char.getMyChar().charFocus.charID);
				break;
			case 6:
				Service.gI().addFriend(Char.getMyChar().charFocus.cName);
				break;
			case 7:
				Service.gI().viewInfo(Char.getMyChar().charFocus.cName);
				gI().resetButton();
				break;
			case 8:
				Service.gI().clanInvite(Char.getMyChar().charFocus.charID);
				break;
			case 9:
				Service.gI().clanPlease(Char.getMyChar().charFocus.charID);
				break;
			case 10:
				Char.isAResuscitate = !Char.isAResuscitate;
				Char.aCID = Char.getMyChar().charFocus.charID;
				break;
			}
		}
	}

	public void doRescuedOtherChar(int charID)
	{
		if (mSystem.currentTimeMillis() - timeLastBuff > 500)
		{
			Service.gI().buffLive(charID);
			timeLastBuff = mSystem.currentTimeMillis();
		}
		if ((TileMap.tileTypeAtPixel(Char.getMyChar().cx, Char.getMyChar().cy) & TileMap.T_TOP) == TileMap.T_TOP)
		{
			Char.getMyChar().setSkillPaint(sks[49], 0);
		}
		else
		{
			Char.getMyChar().setSkillPaint(sks[49], 1);
		}
	}

	private void actMenu41()
	{
		GameCanvas.startWaitDlg();
		ChatManager.gI().clear();
		Session_ME.gI().close();
		Timer.setTimer(null, 9999, 1000L);
	}

	private void actMenu4()
	{
		GameCanvas.startYesNoDlg(mResources.DOYOUWANTEXIT2, new Command(mResources.YES, 1100041), new Command(mResources.NO, 1));
	}

	private void actDead()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.DIES[1], 110381));
		myVector.addElement(new Command(mResources.DIES[2], 110382));
		myVector.addElement(new Command((TileMap.mapID == 185 || TileMap.mapID == 186) ? "Hồi sinh tại chỗ (100 lượng)" : "Hồi sinh tại chỗ (5 lượng)", 110383)); // GKK-PATCH
		GameCanvas.menu.startAt(myVector, 3);
	}
}
