using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;
using System;

[CustomPropertyDrawer(typeof(BossClassDropdownAttribute))]
public class BossClassDropdownDraw : PropertyDrawer
{
    private string[] _classNames;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (property.propertyType != SerializedPropertyType.String)
        {
            EditorGUI.LabelField(position, label.text, "String 타입에만 사용할 수 있습니다.");
            return;
        }

        if (_classNames == null)
        {
            List<string> types = new List<string> { "" }; // 빈 값 선택용 기본값
            
            var allTypes = Assembly.GetAssembly(typeof(BossBase))
                .GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(BossBase)));

            foreach (var type in allTypes)
            {
                types.Add(type.Name);
            }
            _classNames = types.ToArray();
        }

        // 현재 선택된 값의 인덱스 찾기
        int currentIndex = Mathf.Max(0, Array.IndexOf(_classNames, property.stringValue));

        // 인펙터에 드롭다운(Popup) 그리기
        int selectedIndex = EditorGUI.Popup(position, label.text, currentIndex, _classNames);

        // 변경된 값이 있다면 프로퍼티에 저장
        if (selectedIndex >= 0 && selectedIndex < _classNames.Length)
        {
            property.stringValue = _classNames[selectedIndex];
        }
    }
}