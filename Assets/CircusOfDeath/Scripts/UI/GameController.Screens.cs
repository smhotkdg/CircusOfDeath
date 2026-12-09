using System;
using System.Collections.Generic;
using CircusOfDeath.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CircusOfDeath.UI
{
    /// <summary>보상(3개 중 1개), 상인 마차, 분장실, 가방 화면.</summary>
    public partial class GameController
    {
        private List<int> _rewardChoices;
        private string _rewardTitle, _rewardSummary;

        private static Color RarityColor(Rarity r)
        {
            switch (r)
            {
                case Rarity.Rare: return new Color(0.55f, 0.75f, 1f);
                case Rarity.Legendary: return Palette.Mustard;
                case Rarity.Cursed: return new Color(0.8f, 0.4f, 0.9f);
                default: return Palette.Ink;
            }
        }

        /// <summary>빈 칸이 있으면 바로 장착한다. 장착했으면 true.</summary>
        private bool AutoEquip(int id)
        {
            var def = ItemDatabase.Get(id);
            if (def == null) return false;
            bool free = def.Slot == ItemSlot.Head ? P.Head < 0
                : def.Slot == ItemSlot.Amulet ? (P.Amulet1 < 0 || P.Amulet2 < 0)
                : false;
            return free && P.Equip(id);
        }

        /// <summary>
        /// 아이템 카드. ui_ticket 그림(크림색 종이)이 있으면 어두운 글자를 쓰고,
        /// 위쪽 장식·아래쪽 절취선을 피해 안쪽에 배치한다.
        /// </summary>
        private void ItemCard(Transform parent, int itemId, float x, float y, float w, float h, string buttonText, bool buttonEnabled, Action onButton)
        {
            var def = itemId >= 0 ? ItemDatabase.Get(itemId) : null;
            var card = UIKit.PanelAt(parent, "Card", x, y, w, h, Palette.Panel, "ui_ticket");
            card.raycastTarget = false;
            bool paper = card.sprite != null;
            Color title = paper ? Palette.PaperInk : Palette.Ink;
            Color body = paper ? Palette.PaperMuted : Palette.Muted;
            Color rarityColor = def != null ? (paper ? RarityColorOnPaper(def.Rarity) : RarityColor(def.Rarity)) : Palette.Good;

            // ui_ticket(680x960)의 크림색 종이 영역: 위 천막 장식 아래(20%) ~ 아래 장식 위(84%), 좌우 붉은 테두리 안(17%).
            float top = paper ? h * 0.2f : 16f;
            float bottom = paper ? h * 0.84f : h - 12f;
            float pad = paper ? w * 0.17f : 16f;
            float inner = w - pad * 2;
            bool narrow = inner < 220f;

            const float rarityH = 28f, nameH = 36f, descH = 50f, buttonH = 54f;
            float icon = Mathf.Clamp(bottom - top - (rarityH + nameH + descH + buttonH + 14f), 60f, 140f);

            string rarity = def != null ? ItemDatabase.RarityName(def.Rarity) + " · " + ItemDatabase.SlotName(def.Slot) : "소모품";
            UIKit.LabelAt(card.transform, rarity, pad, top, inner, rarityH, 20, rarityColor, TextAnchor.MiddleCenter, FontStyle.Bold);
            string art = def != null ? def.ArtKey : "item_tonic";
            float cy = top + rarityH + 2;
            UIKit.ArtSlot(card.transform, art, (w - icon) / 2f, cy, icon, icon, new Color(0.3f, 0.25f, 0.22f), def != null ? def.Name : "토닉");
            cy += icon + 2;
            UIKit.LabelAt(card.transform, def != null ? def.Name : "회복 토닉", pad, cy, inner, nameH, narrow ? 24 : 28, title, TextAnchor.MiddleCenter, FontStyle.Bold);
            cy += nameH;
            UIKit.LabelAt(card.transform, def != null ? def.Description : "HP +" + Balance.TonicHeal, pad, cy, inner, descH, 20, body, TextAnchor.UpperCenter);
            var b = UIKit.ButtonAt(card.transform, buttonText, pad, bottom - buttonH, inner, buttonH, onButton, Palette.Crimson, "ui_button", 22);
            b.interactable = buttonEnabled;
        }

        private static Color RarityColorOnPaper(Rarity r)
        {
            switch (r)
            {
                case Rarity.Rare: return new Color(0.12f, 0.28f, 0.58f);
                case Rarity.Legendary: return new Color(0.55f, 0.36f, 0.02f);
                case Rarity.Cursed: return new Color(0.42f, 0.12f, 0.5f);
                default: return new Color(0.38f, 0.26f, 0.2f);
            }
        }

        // ------------------------------------------------------------------ reward

        private void ShowReward(string title, string summary, Rarity rarity)
        {
            _rewardTitle = title;
            _rewardSummary = summary;
            _rewardChoices = _run.RollRewards(rarity, 3);
            ShowRewardScreen();
        }

        private void ShowRewardScreen()
        {
            var s = NewScreen("bg_reward", new Color(0.09f, 0.06f, 0.08f));
            BuildHud(s, FloorText(_run.Current));
            BagButton(s, true, false, ShowRewardScreen);
            UIKit.Readable(UIKit.LabelAt(s, _rewardTitle, 460, 196, 1000, 70, 54, Palette.Mustard, TextAnchor.MiddleCenter, FontStyle.Bold), 3f);
            UIKit.Readable(UIKit.LabelAt(s, _rewardSummary + " · 하나를 고르세요.", 460, 266, 1000, 44, 28, Palette.Ink, TextAnchor.MiddleCenter));

            for (int i = 0; i < _rewardChoices.Count; i++)
            {
                int id = _rewardChoices[i];
                bool full = P.InventoryFull;
                ItemCard(s, id, 330 + i * 440, 330, 380, 540, full ? "가방이 가득 참" : "선택", !full, () => TakeReward(id));
            }
            UIKit.ButtonAt(s, "넘어가기", 810, 900, 300, 80, ShowMap, Palette.Wood, "ui_button", 28);
        }

        private void TakeReward(int id)
        {
            if (!_run.TakeReward(id)) { Toast("가방이 가득 찼다.", Palette.Crimson); return; }
            var def = ItemDatabase.Get(id);
            Toast(AutoEquip(id) ? def.Name + " 장착!" : def.Name + " → 가방", Palette.Mustard);
            ShowMap();
        }

        // ------------------------------------------------------------------ shop

        private void ShowShop()
        {
            var s = NewScreen("bg_shop", new Color(0.08f, 0.1f, 0.1f));
            BuildHud(s, FloorText(_run.Current));
            var merchant = NewArtView(s, 60, 250, 380, 560, new Color(0.2f, 0.28f, 0.3f));
            merchant.Set("char_merchant", "점술가 상인");
            UIKit.Readable(UIKit.LabelAt(s, "상인 마차", 1120, 196, 700, 64, 50, Palette.Mustard, TextAnchor.MiddleRight, FontStyle.Bold), 3f);
            UIKit.Readable(UIKit.LabelAt(s, "\"구경은 공짜, 목숨은 아니지.\"", 1120, 258, 700, 40, 26, Palette.Ink, TextAnchor.MiddleRight));

            for (int i = 0; i < _run.ShopOffers.Count; i++)
            {
                var offer = _run.ShopOffers[i];
                string label = offer.Sold ? "판매됨" : "구매 " + offer.Price + "G";
                ItemCard(s, offer.ItemId, 480 + i * 285, 310, 270, 480, label, _run.CanBuy(offer), () => Buy(offer));
            }

            var reroll = UIKit.ButtonAt(s, "다시 진열 · " + Balance.ShopRerollCost + "G", 480, 810, 320, 80, () =>
            {
                if (_run.Reroll()) ShowShop();
            }, Palette.Wood, "ui_button", 28);
            reroll.interactable = P.Gold >= Balance.ShopRerollCost;
            UIKit.ButtonAt(s, "가방 (판매)", 820, 810, 320, 80, () => ShowBag(true, true, ShowShop), Palette.Wood, "ui_button", 28);
            UIKit.ButtonAt(s, "떠나기", 1540, 810, 320, 80, ShowMap, Palette.Crimson, "ui_button", 30);
        }

        private void Buy(ShopOffer offer)
        {
            if (!_run.Buy(offer)) return;
            if (offer.ItemId >= 0)
            {
                var def = ItemDatabase.Get(offer.ItemId);
                Toast(AutoEquip(offer.ItemId) ? def.Name + " 구매·장착!" : def.Name + " 구매 → 가방", Palette.Mustard);
            }
            else Toast("토닉을 마셨다. HP +" + Balance.TonicHeal, Palette.Good);
            ShowShop();
        }

        // ------------------------------------------------------------------ rest

        private void ShowRest()
        {
            var s = NewScreen("bg_rest", new Color(0.08f, 0.07f, 0.05f));
            BuildHud(s, FloorText(_run.Current));
            BagButton(s, true, false, ShowRest);
            var knight = NewArtView(s, 160, 250, 460, 600, new Color(0.25f, 0.22f, 0.2f));
            knight.Set("char_knight_rest", "분장실의 기사");
            UIKit.Readable(UIKit.LabelAt(s, "분장실", 820, 200, 900, 70, 54, Palette.Mustard, TextAnchor.MiddleLeft, FontStyle.Bold), 3f);
            UIKit.Readable(UIKit.LabelAt(s, "다음 무대까지 잠깐의 휴식. 하나를 고르세요.", 820, 270, 900, 40, 28, Palette.Ink));

            int heal = Mathf.Min(P.Stats.MaxHp - P.Hp, (int)(P.Stats.MaxHp * Balance.RestHealPercent));
            UIKit.ButtonAt(s, "휴식\n<size=26>HP +" + heal + "</size>", 760, 360, 460, 200, () =>
            {
                _run.RestHeal();
                Toast("푹 쉬었다. HP +" + heal, Palette.Good);
                ShowMap();
            }, Palette.Teal, "ui_button", 44);
            UIKit.ButtonAt(s, "연습\n<size=26>최대 HP +" + Balance.RestMaxHpBonus + "</size>", 1260, 360, 460, 200, () =>
            {
                _run.RestTrain();
                Toast("묘기를 연습했다. 최대 HP +" + Balance.RestMaxHpBonus, Palette.Mustard);
                ShowMap();
            }, Palette.Crimson, "ui_button", 44);
        }

        // ------------------------------------------------------------------ bag

        /// <param name="canEquip">지도·보상·분장실·상점에서만 장착을 바꿀 수 있다 (테이블 중에는 보기만).</param>
        /// <param name="canSell">상점에서만 판다.</param>
        /// <param name="onClose">닫은 뒤 다시 그릴 화면. null이면 덮개만 닫는다.</param>
        private void ShowBag(bool canEquip, bool canSell, Action onClose)
        {
            const float mw = 1500f, mh = 880f, pad = UIKit.PanelPad;
            var m = OpenModal(210, 100, mw, mh);
            UIKit.LabelAt(m, "가방", pad, 30, 300, 56, 44, Palette.Mustard, TextAnchor.MiddleLeft, FontStyle.Bold);
            var st = P.Stats;
            UIKit.LabelAt(m, string.Format("회피 {0:0}% · 불발 {1:0}% · 피해 보정 {2} · 약실 {3}칸 · 골드 x{4:0.##} · EXP x{5:0.##}",
                st.Dodge * 100f, st.Misfire * 100f, st.DamageMod, st.Chambers, st.GoldMult, st.ExpMult),
                pad, 88, 1100, 34, 24, Palette.Ink);
            if (!canEquip) UIKit.LabelAt(m, "공연 중에는 장비를 바꿀 수 없다", 640, 30, 590, 56, 24, Palette.Muted, TextAnchor.MiddleRight);
            UIKit.ButtonAt(m, "닫기", mw - pad - 180, 30, 180, 60, () =>
            {
                ClearOverlay();
                if (onClose != null) onClose();
                else { RefreshHud(); if (_table != null || _duel != null) RefreshTable(); }
            }, Palette.Wood, "ui_button", 28);

            // 장착 중
            UIKit.LabelAt(m, "장착 중", pad, 132, 500, 40, 28, Palette.Mustard, TextAnchor.MiddleLeft, FontStyle.Bold);
            EquipRow(m, 0, "머리", P.Head, canEquip ? (Action)(() => { P.Unequip(ItemSlot.Head); ShowBag(canEquip, canSell, onClose); }) : null);
            EquipRow(m, 1, "장신구 1", P.Amulet1, canEquip ? (Action)(() => { P.Unequip(ItemSlot.Amulet, 0); ShowBag(canEquip, canSell, onClose); }) : null);
            EquipRow(m, 2, "장신구 2", P.Amulet2, canEquip ? (Action)(() => { P.Unequip(ItemSlot.Amulet, 1); ShowBag(canEquip, canSell, onClose); }) : null);
            EquipRow(m, 3, "총", P.Gun, null);

            // 가방 속 (2열 x 6행). ui_slot 틀의 나무 바닥(가로 8~92%, 세로 18~82%) 안에 쓴다.
            const float bagX = 570f, slotW = 432f, slotH = 100f;
            UIKit.LabelAt(m, string.Format("가방 {0} / {1}", P.Inventory.Count, Balance.MaxInventory), bagX, 132, 600, 40, 28, Palette.Mustard, TextAnchor.MiddleLeft, FontStyle.Bold);
            var items = new List<int>(P.Inventory);
            for (int i = 0; i < Balance.MaxInventory; i++)
            {
                float x = bagX + (i / 6) * (slotW + 10f), y = 180 + (i % 6) * 106;
                var slot = UIKit.PanelAt(m, "Slot", x, y, slotW, slotH, new Color(0, 0, 0, 0.35f), "ui_slot");
                slot.raycastTarget = false;
                if (i >= items.Count) continue;
                int id = items[i];
                var def = ItemDatabase.Get(id);
                // 윗줄: 이름 + 작은 버튼 두 개, 아랫줄: 설명(버튼 아래까지 넓게 써서 두 줄 안에 들어가게)
                var inner = UIKit.Inner(slot.transform, slotW, slotH, 0.06f, 0.12f, 0.07f, 0.1f);
                float iw = inner.sizeDelta.x, ih = inner.sizeDelta.y; // 약 384 x 78
                UIKit.ArtSlot(inner, def.ArtKey, 0, 2, ih - 4, ih - 4, new Color(0.3f, 0.25f, 0.22f), "");
                float tx = ih + 6f, tw = iw - tx;
                const float bw = 72f, bh = 30f;
                int buttons = (canEquip ? 1 : 0) + (canSell || canEquip ? 1 : 0);
                float nameW = tw - buttons * (bw + 4f);
                UIKit.LabelAt(inner, def.Name, tx, 0, nameW, bh, def.Name.Length > 6 ? 20 : 22, RarityColor(def.Rarity), TextAnchor.MiddleLeft, FontStyle.Bold);
                UIKit.LabelAt(inner, def.Description, tx, bh + 2, tw, ih - bh - 2, 20, Palette.Ink, TextAnchor.UpperLeft);
                float bx = iw - bw;
                if (canSell)
                {
                    UIKit.ButtonAt(inner, P.SellPrice(id) + "G", bx, 0, bw, bh, () => { P.Sell(id); RefreshHud(); ShowBag(canEquip, canSell, onClose); }, Palette.Crimson, "ui_button", 20);
                    bx -= bw + 4f;
                }
                else if (canEquip)
                {
                    UIKit.ButtonAt(inner, "버리기", bx, 0, bw, bh, () => { P.Inventory.Remove(id); ShowBag(canEquip, canSell, onClose); }, Palette.Wood, "ui_button", 20);
                    bx -= bw + 4f;
                }
                if (canEquip)
                    UIKit.ButtonAt(inner, "장착", bx, 0, bw, bh, () => { P.Equip(id); ShowBag(canEquip, canSell, onClose); }, Palette.Teal, "ui_button", 20);
            }
        }

        private void EquipRow(Transform m, int row, string slotName, int itemId, Action onUnequip)
        {
            const float rowW = 490f, rowH = 136f;
            float y = 180 + row * 150;
            var bg = UIKit.PanelAt(m, "EquipRow", UIKit.PanelPad, y, rowW, rowH, new Color(0, 0, 0, 0.35f), "ui_slot");
            bg.raycastTarget = false;
            // 틀의 나무 바닥 안쪽
            var inner = UIKit.Inner(bg.transform, rowW, rowH, 0.07f, 0.2f, 0.06f, 0.18f);
            float iw = inner.sizeDelta.x, ih = inner.sizeDelta.y; // 약 435 x 84
            UIKit.LabelAt(inner, slotName, 0, 0, 84, ih, 20, Palette.Muted, TextAnchor.MiddleLeft);
            var def = itemId >= 0 ? ItemDatabase.Get(itemId) : null;
            if (def == null)
            {
                UIKit.LabelAt(inner, "비어 있음", 90, 0, iw - 90, ih, 24, Palette.Muted);
                return;
            }
            UIKit.ArtSlot(inner, def.ArtKey, 84, 2, ih - 4, ih - 4, new Color(0.3f, 0.25f, 0.22f), "");
            float tx = 84 + ih + 6, bw = onUnequip != null ? 84f : 0f, tw = iw - tx - bw;
            UIKit.LabelAt(inner, def.Name, tx, 0, tw, 32, 24, RarityColor(def.Rarity), TextAnchor.MiddleLeft, FontStyle.Bold);
            UIKit.LabelAt(inner, def.Description, tx, 32, tw, ih - 32, 20, Palette.Ink, TextAnchor.UpperLeft);
            if (onUnequip != null)
            {
                var b = UIKit.ButtonAt(inner, "해제", iw - 80, (ih - 46) / 2f, 80, 46, onUnequip, Palette.Wood, "ui_button", 22);
                b.interactable = !P.InventoryFull;
            }
        }
    }
}
