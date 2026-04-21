using UnityEditor;
using UnityEditor.UI;
using UnityEngine.UI;

namespace Quantum.Editor
{
    public class UISelectableBaseEditor : SelectableEditor
    {
        SerializedProperty m_Script;
        SerializedProperty m_InteractableProperty;
        SerializedProperty m_TargetGraphicProperty;
        SerializedProperty m_TransitionProperty;
        SerializedProperty m_ColorBlockProperty;
        SerializedProperty m_SpriteStateProperty;
        SerializedProperty m_AnimTriggerProperty;
        SerializedProperty m_NavigationProperty;

        private string[] m_PropertyPathToExcludeForChildClasses2;

        protected override void OnEnable()
        {
            base.OnEnable();

            m_Script = serializedObject.FindProperty("m_Script");
            m_InteractableProperty = serializedObject.FindProperty("m_Interactable");
            m_TargetGraphicProperty = serializedObject.FindProperty("m_TargetGraphic");
            m_TransitionProperty = serializedObject.FindProperty("m_Transition");
            m_ColorBlockProperty = serializedObject.FindProperty("m_Colors");
            m_SpriteStateProperty = serializedObject.FindProperty("m_SpriteState");
            m_AnimTriggerProperty = serializedObject.FindProperty("m_AnimationTriggers");
            m_NavigationProperty = serializedObject.FindProperty("m_Navigation");

            m_PropertyPathToExcludeForChildClasses2 = new[]
            {
                m_Script.propertyPath,
                m_NavigationProperty.propertyPath,
                m_TransitionProperty.propertyPath,
                m_ColorBlockProperty.propertyPath,
                m_SpriteStateProperty.propertyPath,
                m_AnimTriggerProperty.propertyPath,
                m_InteractableProperty.propertyPath,
                m_TargetGraphicProperty.propertyPath,
            };
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            EditorGUI.BeginChangeCheck();
            serializedObject.UpdateIfRequiredOrScript();
            //Taken from SelectableEditor.ChildClassPropertiesGUI()
            DrawPropertiesExcluding(serializedObject, m_PropertyPathToExcludeForChildClasses2);

            serializedObject.ApplyModifiedProperties();
            EditorGUI.EndChangeCheck();
        }
    }
}
