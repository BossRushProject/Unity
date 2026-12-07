using TMPro;
using UnityEngine;

public class PlayerStatusBoard : MonoBehaviour
{
    [SerializeField] private TMP_Text maxHp;
    [SerializeField] private TMP_Text baseDamage;
    [SerializeField] private TMP_Text baseDefnse;
    [SerializeField] private TMP_Text equipWeapon;
    [SerializeField] private TMP_Text equipArmor;
    [SerializeField] private TMP_Text eqiupGear;
    [SerializeField] private TMP_Text damageMulti;
    [SerializeField] private TMP_Text defnseMulti;
    [SerializeField] private TMP_Text totalDamage;
    [SerializeField] private TMP_Text totalDefnse;

    public bool isDirty = true;

    private void OnEnable()
    {
        StatusUpdate();
    }

    public void StatusUpdate()
    {
        if(!isDirty) return;
        PlayerStatus status = PlayerStatusUI.status;
        maxHp.text = $"최대체력 : {status.maxHp}";
        baseDamage.text = $"기본 공격력 : {status.baseDamage}";
        baseDefnse.text = $"기본 방어력 : {status.baseDefense}";
        equipWeapon.text = status.GetEquipbyType(ItemType.WEAPON) is ItemSO weapon ? $"장착 무기 : {weapon.itemName}" : "장착 무기 : 없음";
        equipArmor.text = status.GetEquipbyType(ItemType.ARMOR) is ItemSO armor ? $"장착 방어구 : {armor.itemName}" : "장착 방어구 : 없음";
        eqiupGear.text = status.GetEquipbyType(ItemType.GEAR) is ItemSO gear ? $"장착 기어 : {gear.itemName}" : "장착 기어 : 없음";

        damageMulti.text = $"공격력 배수 : {status.damageMulti:0.##}";
        defnseMulti.text = $"방어력 배수 : {status.defenseMulti:0.##}";
        totalDamage.text = $"총 공격력 : {status.Damage:0.##}";
        totalDefnse.text = $"총 방어력 : {status.Defense:0.##}";
        isDirty = false;
    }
}